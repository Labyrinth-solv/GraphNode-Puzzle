using System;
using System.Threading;
using Cysharp.Threading.Tasks;
using GraphNode.Core.Geometry;
using GraphNode.Gameplay.Presentation;
using GraphNode.Core.Input;
using GraphNode.Core.Runner;
using GraphNode.Core.Session;
using GraphNode.Data.Configs;
using GraphNode.Data.Definitions;
using GraphNode.Foundation.Services;
using GraphNode.Foundation.Validation;
using GraphNode.Gameplay.Hud;
using GraphNode.Gameplay.Input;
using GraphNode.Gameplay.View;
using GraphNode.Visuals.Shapes;
using UnityEngine;

namespace GraphNode.Gameplay.Session
{
    /// <summary>
    /// Nối chạm với luật: đọc PointerInput mỗi khung, chọn node, dây hay kim bằng TouchArbiter, gửi lệnh kéo và thả cho
    /// PuzzleState rồi cho PuzzleView vẽ. Kéo tương đối (node giữ khoảng lệch lúc chạm) và nâng node khỏi ngón tay với
    /// cảm ứng. Luật nằm trong lõi; lớp này chỉ quy đổi toạ độ và quãng trượt.
    /// </summary>
    public sealed class PuzzleController : MonoBehaviour
    {
        [Tooltip("Nguồn chạm một ngón (Input System) của màn chơi")]
        [SerializeField, Required] private PointerInput pointer;
        [Tooltip("Camera của bàn chơi, quy đổi toạ độ màn hình sang toạ độ vải")]
        [SerializeField, Required] private CameraFit cameraFit;
        [Tooltip("Phần hiển thị bàn chơi (prefab PuzzleBoard)")]
        [SerializeField, Required] private PuzzleView view;
        [Tooltip("HUD màn chơi; có thể bỏ trống khi dựng cảnh thử không có giao diện")]
        [SerializeField] private HudView hud;
        [Tooltip("Gợi ý hiện trên vải trong khoảng này (giây)")]
        [SerializeField] private float hintSeconds = 3f;

        private enum GrabKind { None, Node, Edge, Needle }

        private PuzzleState _state;
        private TouchArbiter _arbiter;
        private InputConfig _input;
        private Action _onWon;
        private Camera _camera;
        private GrabKind _grab;
        private Float2 _grabOffset;
        private bool _moved;
        private RunnerSimulator _runner;
        private ConstantSpeedRule _runnerRule;
        private readonly int[] _passed = new int[16];
        private WinSequenceParams _win;
        private PresentationContext _presentation;
        private CancellationTokenSource _levelLifetime;
        private IAudioService _audio;
        private int _lastMagnetPin = -1;
        private float _lastActionTime = -99f, _lastNodeReleaseTime = -99f;
        // giây game cộng dồn từ Tick, để mốc "để yên" dừng cùng đồng hồ game khi tạm dừng
        private float _time;
        private IClock _clock;
        // số cảm giác (âm lượng, mốc, bước trượt) lấy từ cấu hình cân bằng, nhận ở Begin
        private PlayFeelTuning _feel;

        // tên clip và âm lượng theo bản web (âm lượng tuyệt đối như WebAudio)
        private const string NotePop = "note_pop", PinSnap = "pin_snap", PinSnapLast = "pin_snap_last", PinHover = "pin_hover";
        private const string CurveSnap = "curve_snap", Drop = "drop", LockedTap = "locked_tap", WinChord = "win_chord";
        private const string Grab = "grab", Soft = "soft", ReadyPluck = "ready_pluck";

        // nhịp rung (ms, rung/nghỉ/rung) theo vib() của bản web
        private static readonly int[] VibGrab = { 6 }, VibLocked = { 18 }, VibMagnet = { 5 }, VibEdgeTick = { 2 }, VibEdgeMagnet = { 3 };
        private static readonly int[] VibDropNode = { 5 }, VibDropEdge = { 4 }, VibDropNeedle = { 6 }, VibNeedleTick = { 3 };
        private static readonly int[] VibPinSnap = { 8, 14, 10 }, VibCurveSnap = { 6, 12, 8 }, VibMilestone = { 8 };
        private static readonly int[] VibReady = { 10, 22, 10 }, VibHint = { 10 }, VibNoHint = { 20 }, VibWin = { 30 };
        // vừa ra khỏi vùng hút: chạm rất nhẹ, để biết đã tuột khỏi chốt hay khỏi đích độ uốn
        private static readonly int[] VibMagnetExit = { 2 };
        private const int PentatonicSteps = 5;

        private int _slotIndex;
        private int _hints;
        private float _lastScore;
        private bool _wasReady;
        private IHaptics _haptics;
        private DragAudio _dragAudio;
        private Vector2 _lastPointer;
        private float _lastSoundU, _lastNeedleTick;
        private bool _edgeInMagnet, _needleInMagnet;
        private readonly ReleaseRewind _trail = new ReleaseRewind();
        private static readonly FeelInput Presenting = new FeelInput { RunnerEdge = -1, DragEdge = -1 };

        public PuzzleState State => _state;
        public HudView Hud => hud;

        /// <summary>Số gợi ý người chơi đã dùng trong màn (báo trong LevelResult).</summary>
        public int HintsUsed { get; private set; }

        /// <param name="runnerSpeed">Tốc độ điểm sáng, bề rộng vải mỗi giây (cấu hình cân bằng).</param>
        /// <param name="onWon">Gọi khi chuỗi thắng chạy xong.</param>
        /// <param name="hints">Số booster gợi ý người chơi đang có (từ LevelRequest).</param>
        /// <param name="startCue">Màn đầu tiên: vòng nhắc chạm quanh node cần kéo, tới khi người chơi chạm lần đầu.</param>
        /// <param name="donePieces">Các mảnh cùng sản phẩm đã xong, vẽ lại vào ô của chúng.</param>
        public void Begin(PuzzleState state, InputConfig input, float runnerSpeed, WinSequenceParams win, Action onWon,
            IAudioService audio, ILocalizer localizer, FabricDefinition fabric, int slotIndex, int pieceSlots, int hints,
            bool startCue = false, IHaptics haptics = null, System.Collections.Generic.IReadOnlyList<DonePiece> donePieces = null,
            IClock clock = null, PlayFeelTuning feel = null)
        {
            // màn kế dựng ngay trong scene này: dọn màn cũ (đăng ký nút, tiếng kéo, chuỗi thắng, phần hiển thị)
            if (_state != null) ResetForNextLevel();
            _audio = audio;
            _haptics = haptics;
            _clock = clock;
            _feel = feel ?? new PlayFeelTuning();
            _dragAudio = new DragAudio(audio, _feel.DragAudio);
            _slotIndex = slotIndex;
            _hints = hints;
            if (fabric != null) view.SetPiece(fabric.Base, fabric.Light, fabric.Dark, fabric.Line);
            _state = state ?? throw new ArgumentNullException(nameof(state));
            _levelLifetime = CancellationTokenSource.CreateLinkedTokenSource(this.GetCancellationTokenOnDestroy());
            _input = input;
            _win = win;
            _onWon = onWon;
            _camera = cameraFit.GetComponent<Camera>();
            _arbiter = new TouchArbiter(state.Level, state.Topology, state.Shape, input.ToTouchParams(FabricLayout.FabricSize));
            _runner = new RunnerSimulator(state.Topology, state.Shape);
            _runnerRule = new ConstantSpeedRule(runnerSpeed);
            view.Bind(state);
            view.Feel.ShowStartCue = startCue;
            _lastScore = state.Score;
            if (hud != null)
            {
                // hình mẫu nhỏ trên HUD: cùng viền lời giải, đổi sang Vector2
                var shape = new System.Collections.Generic.List<Vector2>(view.Outline.Count);
                foreach (var p in view.Outline) shape.Add(p);
                hud.Bind(localizer, shape, view.OutlineTriangles, fabric != null ? fabric.Base : Color.white, pieceSlots, _feel);
                hud.SetHints(_hints);
                ShowDonePieces(donePieces);
                hud.HintPressed += OnHint;
            }
        }

        private void ResetForNextLevel()
        {
            _levelLifetime?.Cancel();
            _levelLifetime?.Dispose();
            _levelLifetime = null;
            if (hud != null) hud.HintPressed -= OnHint;
            _dragAudio?.Stop();
            view.Unbind();
            _presentation = null;
            _grab = GrabKind.None;
            _moved = false;
            _lastMagnetPin = -1;
            _wasReady = _edgeInMagnet = _needleInMagnet = false;
            _trail.Clear();
            HintsUsed = 0;
            _lastActionTime = _lastNodeReleaseTime = -99f;
            _state = null;
        }

        private void ShowDonePieces(System.Collections.Generic.IReadOnlyList<DonePiece> pieces)
        {
            if (pieces == null) return;
            var points = new System.Collections.Generic.List<Vector2>(256);
            var triangles = new System.Collections.Generic.List<int>(768);
            foreach (var p in pieces)
            {
                if (p.Level == null) continue;
                PieceOutline.Build(p.Level, points, triangles);
                hud.ShowDonePiece(p.Slot, points, triangles, p.Light, p.Base, p.Dark, p.Line);
            }
        }

        private void OnDestroy()
        {
            _levelLifetime?.Cancel();
            _levelLifetime?.Dispose();
            _dragAudio?.Stop();
            if (hud != null) hud.HintPressed -= OnHint;
        }

        private void OnHint()
        {
            if (_state.Won || _presentation != null) return;
            if (_hints <= 0)
            {
                _audio?.PlaySfx(LockedTap);
                Vibrate(VibNoHint);
                return;
            }
            var hint = _state.PickHint();
            if (hint.Kind == Core.Rules.HintKind.None) return;
            _hints--;
            HintsUsed++;
            Vibrate(VibHint);
            hud.SetHints(_hints);
            view.ShowHint(hint, hintSeconds);
            _audio?.PlaySfx(WinChord, _feel.HintChordVolume);
        }

        /// <summary>Gọi mỗi khung từ vòng lặp chính của scope Gameplay với thời gian của đồng hồ game (0 khi tạm dừng).</summary>
        public void Tick(float dt)
        {
            if (_state == null) return;
            _time += dt;
            _state.Advance(dt);
            var phase = pointer.Poll();
            if (_presentation != null)
            {
                // chạm trong chuỗi thắng thì tua nhanh cố định, không tăng thêm
                if (phase == PointerPhase.Began) _presentation.Speed = _win.FastForward;
                hud?.SetMatch(1f, _state.Level.WinThreshold, dt);
                view.Render(dt, -1, 1f, Presenting);
                // lớp gợi ý (cung uốn, nút cúc len, sóng chốt) phải được vẽ ở chế độ ẩn để tự xóa, không thì đọng lại khung cuối
                view.RenderFeedback(dt, default);
                return;
            }
            // chạm trúng HUD (nút Gợi ý…) thì để uGUI xử lý, không bắt node hay dây bên dưới
            if (phase == PointerPhase.Began && UnityEngine.EventSystems.EventSystem.current != null &&
                UnityEngine.EventSystems.EventSystem.current.IsPointerOverGameObject())
                phase = PointerPhase.None;
            switch (phase)
            {
                case PointerPhase.Began: OnBegan(); break;
                case PointerPhase.Moved: OnMoved(); break;
                case PointerPhase.Ended: OnEnded(false); break;
                case PointerPhase.Cancelled: OnEnded(true); break;
            }
            if (_presentation != null) return;
            if (phase != PointerPhase.None) _lastActionTime = _time;
            // vết ngón tay cả khi đứng yên, để lúc thả biết ngón tay đã dừng trước cú trượt hay chưa
            if (_grab != GrabKind.None) RecordTrail();
            _state.Refresh();
            // điểm sáng chạy đều cả khi đang kéo; dừng khi đã thắng (chuỗi thắng ở M3)
            if (!_state.Won)
            {
                int count = _runner.Step(dt, _runnerRule, _grab != GrabKind.None, _state.Positions, _state.Bends, _passed);
                // mỗi node một nốt cố định theo chỗ của nó trên vòng; khớp cao thì to hơn, đang kéo thì nhỏ lại
                float match = Mathf.Clamp01((_state.Score - 0.5f) / (_state.Level.WinThreshold - 0.5f));
                float vol = (_feel.RunnerNoteVolume + _feel.RunnerNoteMatchBoost * match) * (_grab != GrabKind.None ? _feel.RunnerNoteDragScale : 1f);
                for (int i = 0; i < count; i++)
                {
                    view.Pulse(_passed[i]);
                    _audio?.PlayNote(NotePop, _state.Topology.RingIndexOf(_passed[i]), vol);
                }
            }
            hud?.SetMatch(_state.Score, _state.Level.WinThreshold, dt);
            FlashOnMilestones();
            float speedPt = dt > 0f ? (pointer.Position - _lastPointer).magnitude * cameraFit.PointsPerPixel / Mathf.Max(dt, 0.008f) : 0f;
            _lastPointer = pointer.Position;
            _dragAudio.Tick(dt, hud != null ? hud.BarDisplay : 0f, _wasReady, _grab != GrabKind.None ? speedPt : 0f);
            view.Render(dt, _grab == GrabKind.Node ? _state.DraggingNode : -1, hud != null ? hud.BarDisplay : 0f, BuildFeelInput());
            view.RenderRunner(dt, _runner.Edge, _runner.T);
            view.RenderFeedback(dt, new FeedbackInput
            {
                DraggingNode = _grab == GrabKind.Node,
                DraggingEdge = _grab == GrabKind.Edge ? _state.DraggingEdge : -1,
                SinceAction = _time - _lastActionTime,
                SinceNodeRelease = _time - _lastNodeReleaseTime
            });
        }

        /// <summary>
        /// Thanh khớp chớp sáng khi độ khớp vượt lên qua hai mốc màu, và khi vừa kéo lọt vào vùng thắng (đủ ngưỡng và đủ
        /// chốt) lúc còn giữ tay, như bản web.
        /// </summary>
        private void FlashOnMilestones()
        {
            float thr = _state.Level.WinThreshold, score = _state.Score;
            float m1 = _feel.MilestoneLow(thr), m2 = _feel.MilestoneHigh(thr);
            // vượt mốc: nốt mềm bậc 2 (mốc dưới) hay bậc 4 (mốc trên) của quãng thấp
            int crossed = _lastScore < m2 && score >= m2 ? 4 : (_lastScore < m1 && score >= m1 ? 2 : -1);
            if (crossed >= 0)
            {
                hud?.Flash();
                _audio?.PlayNote(Soft, crossed, _feel.MilestoneNoteVolume);
                Vibrate(VibMilestone);
            }
            bool ready = _state.Ready;
            if (ready && !_wasReady && _grab != GrabKind.None)
            {
                hud?.Flash();
                _audio?.PlaySfx(ReadyPluck);
                Vibrate(VibReady);
            }
            _wasReady = ready;
            _lastScore = score;
        }

        private FeelInput BuildFeelInput()
        {
            var input = new FeelInput
            {
                Dragging = _grab != GrabKind.None,
                DragEdge = _grab == GrabKind.Edge ? _state.DraggingEdge : -1,
                Ready = _state.Ready,
                SinceAction = _time - _lastActionTime,
                RunnerEdge = _state.Won ? -1 : _runner.Edge,
                RunnerT = _runner.T
            };
            // dây nối mờ từ ngón tay tới thứ đang kéo (node đã nâng khỏi ngón tay nên cần thấy chúng nối nhau)
            if (_grab == GrabKind.Node && _state.DraggingNode >= 0)
            {
                input.HasFinger = true;
                input.Finger = PointerWorld();
                input.Grabbed = FabricLayout.FabricToWorld(_state.Positions[_state.DraggingNode]);
            }
            else if (_grab == GrabKind.Edge && _state.DraggingEdge >= 0)
            {
                input.HasFinger = true;
                input.Finger = PointerWorld();
                input.Grabbed = view.EdgePoint(_state.DraggingEdge, _edgeU);
            }
            return input;
        }

        private Vector3 PointerWorld()
        {
            var w = _camera.ScreenToWorldPoint(new Vector3(pointer.Position.x, pointer.Position.y, 0f));
            w.z = 0f;
            return w;
        }

        // vị trí ngón tay chiếu lên dây k (0 ở node đầu, 1 ở node cuối)
        private float EdgeU(int k, Float2 f)
        {
            var topo = _state.Topology;
            var a = _state.Positions[topo.RingNode(k)];
            var b = _state.Positions[topo.RingNode((k + 1) % topo.RingLength)];
            var ab = b - a;
            float l2 = ab.LengthSquared;
            return l2 > 1e-8f ? ((f.X - a.X) * ab.X + (f.Y - a.Y) * ab.Y) / l2 : 0.5f;
        }

        private float _edgeU = 0.5f;

        private void Vibrate(int[] pulses) => _haptics?.Play(pulses);

        private void RecordTrail()
        {
            var p = pointer.Position * cameraFit.PointsPerPixel;
            _trail.Add(Time.unscaledTime, new Float2(p.x, p.y));
        }

        /// <summary>
        /// Ngón tay đứng yên rồi trượt một đoạn ngắn ngay lúc nhấc lên: kéo lại tới chỗ đứng yên trước khi thả, để chỗ thả
        /// là chỗ người chơi nhìn thấy (đang lấp lánh, đang trong vùng hút) chứ không phải chỗ ngón tay lăn ra khi nhấc.
        /// </summary>
        private void RewindLiftSlip()
        {
            RecordTrail();
            if (!_trail.TryRewind(_input.ReleaseRewindSeconds, _input.ReleaseStillPt, _input.ReleaseMaxSlipPt, out var settledPt)) return;
            var screen = new Vector2(settledPt.X, settledPt.Y) / Mathf.Max(1e-5f, cameraFit.PointsPerPixel);
            var f = TouchFabric(screen);
            if (_grab == GrabKind.Node)
            {
                float slidPt = (screen - pointer.StartPosition).magnitude * cameraFit.PointsPerPixel;
                float lift = pointer.IsTouch ? _input.LiftPt * Mathf.Clamp01(slidPt / _input.LiftRampPt) : 0f;
                _state.DragNode(f + _grabOffset - new Float2(0f, lift / FabricLayout.FabricSize));
            }
            else _state.DragEdge(f);
        }

        private Float2 TouchFabric(Vector2 screen) => FabricLayout.WorldToFabric(_camera.ScreenToWorldPoint(new Vector3(screen.x, screen.y, 0f)));

        private void OnBegan()
        {
            if (_state.Won) return;
            _moved = false;
            _trail.Clear();
            RecordTrail();
            var f = TouchFabric(pointer.Position);
            var hit = _arbiter.Pick(f, _state.Positions, _state.Bends, _state.FoldLine);
            switch (hit.Kind)
            {
                case TouchTargetKind.Node:
                    _grab = GrabKind.Node;
                    _grabOffset = _state.Positions[hit.Index] - f;
                    _state.BeginNodeDrag(hit.Index);
                    OnGrab(0);
                    break;
                case TouchTargetKind.Edge:
                    _grab = GrabKind.Edge;
                    _state.BeginEdgeDrag(hit.Index, f, hit.EdgeU);
                    _edgeU = _lastSoundU = hit.EdgeU;
                    _edgeInMagnet = false;
                    view.Feel.BeginWave(hit.Index, hit.EdgeU);
                    OnGrab(1);
                    break;
                case TouchTargetKind.Needle:
                    _grab = GrabKind.Needle;
                    _state.BeginNeedleDrag(f);
                    _lastNeedleTick = _state.FoldLine;
                    _needleInMagnet = false;
                    OnGrab(1);
                    break;
                case TouchTargetKind.LockedNode:
                    _grab = GrabKind.None;
                    _audio?.PlaySfx(LockedTap);
                    Vibrate(VibLocked);
                    break;
                default:
                    _grab = GrabKind.None;
                    break;
            }
        }

        // nắm node: nốt Mi 4 thấp; nắm dây hay kim: Sol 4 thấp; tiếng ngân bắt đầu theo tay
        private void OnGrab(int step)
        {
            _audio?.PlayNote(Grab, step, _feel.GrabNoteVolume);
            Vibrate(VibGrab);
            _lastPointer = pointer.Position;
            _dragAudio.Begin();
        }

        private void OnMoved()
        {
            if (_grab == GrabKind.None) return;
            float slidPt = (pointer.Position - pointer.StartPosition).magnitude * cameraFit.PointsPerPixel;
            if (slidPt > _input.MoveThresholdPt) _moved = true;
            var f = TouchFabric(pointer.Position);
            switch (_grab)
            {
                case GrabKind.Node:
                    // cảm ứng: node nâng dần lên trên ngón tay để không bị che; vị trí chấm điểm là vị trí nhìn thấy
                    float lift = pointer.IsTouch ? _input.LiftPt * Mathf.Clamp01(slidPt / _input.LiftRampPt) : 0f;
                    _state.DragNode(f + _grabOffset - new Float2(0f, lift / FabricLayout.FabricSize));
                    // vừa lọt vào vùng hút của một chốt: tiếng chạm nhẹ theo cao độ của chốt
                    int pin = _state.NodeMagnetPin;
                    if (pin >= 0 && pin != _lastMagnetPin)
                    {
                        _audio?.PlayNote(PinHover, pin % PentatonicSteps, _feel.PinHoverVolume);
                        Vibrate(VibMagnet);
                        view.PinHover(pin);
                    }
                    else if (pin < 0 && _lastMagnetPin >= 0) Vibrate(VibMagnetExit);
                    _lastMagnetPin = pin;
                    break;
                case GrabKind.Edge:
                    _state.DragEdge(f);
                    int k = _state.DraggingEdge;
                    if (k >= 0)
                    {
                        _edgeU = Mathf.Clamp(EdgeU(k, f), _feel.EdgeSlideMinU, _feel.EdgeSlideMaxU);
                        view.Feel.MoveWave(_edgeU, _state.Bends[k], _state.EdgeInMagnet);
                        // trượt dọc dây: nốt mềm theo chỗ ngón tay, mỗi gần 1/10 dây một nốt
                        if (Mathf.Abs(_edgeU - _lastSoundU) > _feel.EdgeSlideNoteStep)
                        {
                            _lastSoundU = _edgeU;
                            _audio?.PlayNote(Soft, Mathf.Min(4, Mathf.FloorToInt(_edgeU * 5f)), _feel.EdgeSlideNoteVolume);
                            Vibrate(VibEdgeTick);
                        }
                        if (_state.EdgeInMagnet && !_edgeInMagnet) Vibrate(VibEdgeMagnet);
                        else if (!_state.EdgeInMagnet && _edgeInMagnet) Vibrate(VibMagnetExit);
                        _edgeInMagnet = _state.EdgeInMagnet;
                    }
                    break;
                case GrabKind.Needle:
                    _state.DragNeedle(f);
                    if (_state.NeedleInMagnet && !_needleInMagnet)
                    {
                        _audio?.PlayNote(Soft, 2, _feel.NeedleMagnetVolume);
                        Vibrate(VibGrab);
                    }
                    _needleInMagnet = _state.NeedleInMagnet;
                    // kim dời đủ một bước (mặc định 2,5% bề rộng vải): tiếng tích nhỏ
                    if (Mathf.Abs(_state.FoldLine - _lastNeedleTick) > _feel.NeedleTickStep)
                    {
                        _lastNeedleTick = _state.FoldLine;
                        _audio?.PlayNote(Soft, 0, _feel.NeedleTickVolume);
                        Vibrate(VibNeedleTick);
                    }
                    break;
            }
        }

        private void OnEnded(bool cancelled)
        {
            if (!cancelled && (_grab == GrabKind.Node || _grab == GrabKind.Edge)) RewindLiftSlip();
            ReleaseResult result = default;
            // cạnh đang kéo phải đọc trước khi thả, vì thả xong lõi xóa nó
            int edge = _state.DraggingEdge;
            switch (_grab)
            {
                case GrabKind.Node: result = _state.EndNodeDrag(cancelled, _moved); break;
                case GrabKind.Edge: result = _state.EndEdgeDrag(cancelled, _moved); break;
                case GrabKind.Needle: result = _state.EndNeedleDrag(cancelled, _moved); break;
            }
            var grab = _grab;
            _grab = GrabKind.None;
            if (grab == GrabKind.Edge) view.Feel.EndWave();
            _dragAudio.End();
            _lastMagnetPin = -1;
            if (grab == GrabKind.Node) _lastNodeReleaseTime = _time;
            if (result.Relabeled) view.Permute(_state.LastPermutation);
            PlayReleaseSound(grab, result);
            if (grab == GrabKind.Edge && result.ContourSnap && edge >= 0)
            {
                view.Zip(edge);
                view.SnapEdge(edge, _state.Bends[edge] >= 0f ? 1f : -1f, 0f, 5, false);
            }
            if (grab == GrabKind.Node && result.Snapped)
            {
                view.PinRipple(result.Pin);
                ZipChainedEdges(result.Pin);
            }
            if (result.Won)
            {
                _dragAudio.Stop();
                Vibrate(VibWin);
                view.Feel.WinFlash();
                _audio?.PlaySfx(WinChord);
                PlayWinAsync().Forget();
            }
        }

        /// <summary>
        /// Node vừa cắm vào chốt làm một dây kề nó khớp đúng viền (dây đã đúng độ uốn từ trước): vệt chỉ vàng lóe trên dây đó
        /// và tiếng gảy, trễ 50 ms sau tiếng chốt như bản web.
        /// </summary>
        private void ZipChainedEdges(int pin)
        {
            if (!_state.ChainedSnaps) return;
            var topo = _state.Topology;
            int n = topo.RingLength, node = _state.Pins.PinToNode[pin], zipped = 0;
            if (node < 0) return;
            for (int k = 0; k < n; k++)
            {
                if (topo.RingNode(k) != node && topo.RingNode((k + 1) % n) != node) continue;
                if (!_state.Pins.TryGetEdgeTarget(k, _state.Positions, _state.FoldLine, out float h)) continue;
                if (Mathf.Abs(_state.Bends[k] - h) >= _feel.ChainedSnapBend) continue;
                view.Zip(k, 0.05f);
                view.SnapEdge(k, 1f, 0.05f, 4, true);
                zipped++;
            }
            if (zipped > 0)
            {
                _audio?.PlaySfx(CurveSnap);
                Vibrate(VibCurveSnap);
            }
        }

        private void PlayReleaseSound(GrabKind grab, ReleaseResult result)
        {
            if (_audio == null || grab == GrabKind.None) return;
            if (grab == GrabKind.Node && result.Snapped)
            {
                // tiếng chốt gỗ leo dần theo số chốt đã lấp; chốt cuối có thêm quãng 5 ngân
                _state.Refresh();
                int step = Mathf.Clamp(_state.Pins.FilledCount - 1, 0, 5);
                _audio.PlayNote(_state.Pins.AllFilled ? PinSnapLast : PinSnap, step, _feel.PinSnapVolume);
                Vibrate(VibPinSnap);
            }
            else if (grab == GrabKind.Edge && result.ContourSnap)
            {
                _audio.PlaySfx(CurveSnap);
                Vibrate(VibCurveSnap);
            }
            else
            {
                // clip "drop" kết xuất ở 0,07 (thả node); thả dây của bản web nhỏ hơn (0,06)
                _audio.PlaySfx(Drop, grab == GrabKind.Edge ? _feel.DropEdgeVolumeScale : 1f);
                Vibrate(grab == GrabKind.Node ? VibDropNode : grab == GrabKind.Edge ? VibDropEdge : VibDropNeedle);
            }
        }

        private async UniTaskVoid PlayWinAsync() => await PlayWinSequenceAsync();

        /// <summary>Chạy chuỗi thắng rồi báo cho lớp nối. Test PlayMode gọi thẳng sau khi giải màn qua PuzzleState.</summary>
        internal async UniTask PlayWinSequenceAsync()
        {
            if (_presentation != null) return;
            _presentation = new PresentationContext(view, _win, _audio, hud, _slotIndex, _clock, _feel);
            var token = _levelLifetime.Token;
            var onWon = _onWon;
            try
            {
                await WinSequence.Default().PlayAsync(_presentation, token);
                if (!token.IsCancellationRequested) onWon?.Invoke();
            }
            catch (OperationCanceledException) when (token.IsCancellationRequested) { }
        }
    }
}
