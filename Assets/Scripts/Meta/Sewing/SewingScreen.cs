using System;
using System.Collections.Generic;
using GraphNode.Core.Geometry;
using GraphNode.Core.Sewing;
using GraphNode.Data.Configs;
using GraphNode.Data.Definitions;
using GraphNode.Foundation.Services;
using GraphNode.Foundation.Validation;
using GraphNode.UI.Common;
using GraphNode.Visuals.Shapes;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace GraphNode.Meta.Sewing
{
    /// <summary>
    /// Màn ghép thành phẩm ở tiệm may (đặc tả mục Đặt mảnh và hoàn thiện sản phẩm, prefab SewingScreen): vải nền tròn,
    /// khay mảnh phía dưới, ô viền mờ của từng mảnh trên khung. Người chơi kéo từng mảnh lên khung, đủ gần thì hút vào;
    /// đủ mảnh thì chạm để hoàn thiện, nền sân khấu đổi màu theo sản phẩm, nhãn "Hoàn thành!" và nút sang sản phẩm sau.
    /// Luật đặt mảnh nằm ở <see cref="SewingBoard"/> (Core); lớp này chỉ vẽ và nhận chạm. Toạ độ bố cục pt 390 × 844,
    /// Canvas nhân 3.
    /// </summary>
    public sealed class SewingScreen : MonoBehaviour, IPointerDownHandler, IDragHandler, IPointerUpHandler
    {
        [Header("Lớp (con trong prefab)")]
        [Tooltip("Khung nội dung 390 × 844 pt canh giữa; gốc quy đổi chạm sang toạ độ bố cục")]
        [SerializeField, Required] private RectTransform content;
        [Tooltip("Nhóm alpha để mờ vào lúc mở màn")]
        [SerializeField, Required] private CanvasGroup fade;
        [Tooltip("Lớp chứa các mảnh đã đặt lên khung")]
        [SerializeField, Required] private RectTransform placedLayer;
        [Tooltip("Lớp chứa viền gợi ý chỗ đặt từng mảnh")]
        [SerializeField, Required] private RectTransform hintLayer;
        [Tooltip("Lớp chứa các mảnh trong khay và mảnh đang kéo")]
        [SerializeField, Required] private RectTransform floatingLayer;
        [Tooltip("Vòng nhắc chạm để hoàn thiện (phình ra và mờ dần)")]
        [SerializeField, Required] private Image tapPrompt;
        [Tooltip("Chấm nhấp nháy giữa vòng nhắc chạm")]
        [SerializeField, Required] private Image tapDot;
        [Tooltip("Nhóm nhãn \"Hoàn thành\" và nút sang sản phẩm sau, bật khi bắt đầu hoàn thiện")]
        [SerializeField, Required] private RectTransform doneGroup;
        [Tooltip("Nhãn Hoàn thành")]
        [SerializeField] private TMP_Text doneLabel;
        [Tooltip("Nút sang sản phẩm sau, mở khi trình diễn xong")]
        [SerializeField, Required] private Button nextButton;
        [Tooltip("Nhãn của nút sang sản phẩm sau")]
        [SerializeField] private TMP_Text nextLabel;
        [Tooltip("Chuỗi hoàn thiện sản phẩm (ép, loang, trang trí)")]
        [SerializeField, Required] private SewingFinishPresentation finishPresentation;

        [Header("Prefab")]
        [Tooltip("Hình mảnh vẽ bằng UIShapeGraphic, dùng cho cả mảnh kéo và viền gợi ý")]
        [SerializeField, Required] private UIShapeGraphic shapePrefab;

        [Header("Cấu hình")]
        [Tooltip("Kiểu viền gợi ý chỗ đặt mảnh (nét đứt chạy vòng, viền sáng, nhịp thở) và chuỗi hoàn thiện")]
        [SerializeField, Required] private SewingFinishConfig style;

        [Header("Chữ (khóa trong bảng chuỗi)")]
        [Tooltip("Khóa chuỗi của nhãn Hoàn thành")]
        [SerializeField] private string doneKey = "sew.done";
        [Tooltip("Khóa chuỗi của nút sang sản phẩm sau")]
        [SerializeField] private string nextKey = "sew.next";

        [Header("Màu (theo bản web)")]
        [Tooltip("Màu mực: viền mảnh khi chưa có vải, viền gợi ý, vòng nhắc chạm")]
        [SerializeField] private Color ink = new Color32(0x4A, 0x3B, 0x35, 0xFF);

        [Header("Khay mảnh (toạ độ pt bố cục 390 × 844)")]
        [Tooltip("Cao độ tâm hàng khay mảnh (pt, y xuống)")]
        [SerializeField] private float trayY = 704f;
        [Tooltip("Vị trí ngang tâm từng ô khay theo số mảnh của sản phẩm (1, 2, 3, 4 mảnh)")]
        [SerializeField] private TrayRow[] trayRows =
        {
            new TrayRow(195f), new TrayRow(118f, 292f), new TrayRow(78f, 195f, 312f), new TrayRow(72f, 154f, 234f, 314f)
        };
        [Tooltip("Sản phẩm nhiều hơn số mảnh này thì co mảnh theo ô khay; ít hơn thì dùng cỡ khay mặc định")]
        [SerializeField] private int trayFitFromCount = 3;
        [Tooltip("Cỡ khay mặc định cho sản phẩm ít mảnh (tỉ lệ so với cỡ trên khung)")]
        [SerializeField] private float trayDefaultScale = 0.5f;
        [Tooltip("Bề ngang ô khay khi co mảnh (pt)")]
        [SerializeField] private float trayCellWidth = 72f;
        [Tooltip("Bề cao ô khay khi co mảnh (pt)")]
        [SerializeField] private float trayCellHeight = 86f;
        [Tooltip("Cỡ khay nhỏ nhất khi co mảnh")]
        [SerializeField] private float trayMinScale = 0.28f;
        [Tooltip("Cỡ khay lớn nhất khi co mảnh")]
        [SerializeField] private float trayMaxScale = 0.72f;

        [Header("Nét viền mảnh (pt)")]
        [Tooltip("Nét viền mảnh khi đã ở cỡ đủ trên khung")]
        [SerializeField] private float pieceLineWidth = 3.6f;
        [Tooltip("Nét viền mảnh nhỏ nhất khi mảnh thu nhỏ trong khay")]
        [SerializeField] private float pieceLineMinWidth = 1.8f;

        [Header("Chuyển pha")]
        [Tooltip("Mờ vào lúc mở màn trong ngần này giây")]
        [SerializeField] private float enterSeconds = 0.6f;
        [Tooltip("Nút sang sản phẩm sau bật ra (nảy) trong ngần này giây")]
        [SerializeField] private float nextButtonPopSeconds = 0.4f;

        [Header("Chạm để hoàn thiện (toạ độ pt bố cục)")]
        [Tooltip("Tâm vòng nhắc chạm")]
        [SerializeField] private Vector2 tapPromptCenter = new Vector2(195f, 400f);
        [Tooltip("Tâm vùng nhận chạm để hoàn thiện")]
        [SerializeField] private Vector2 tapHitCenter = new Vector2(195f, 395f);
        [Tooltip("Bán kính vùng nhận chạm để hoàn thiện (pt)")]
        [SerializeField] private float tapRadius = 175f;
        [Tooltip("Một nhịp vòng nhắc chạm phình ra và mờ dần (giây)")]
        [SerializeField] private float tapPromptSeconds = 1.2f;
        [Tooltip("Bán kính vòng nhắc chạm lúc bắt đầu (pt)")]
        [SerializeField] private float tapPromptRadius = 52f;
        [Tooltip("Vòng nhắc chạm phình thêm bao nhiêu tới lúc tan (pt)")]
        [SerializeField] private float tapPromptSpan = 80f;
        [Tooltip("Phần ảnh vòng nhắc chạm thực sự vẽ so với cạnh sprite (sprite có viền trong suốt)")]
        [SerializeField] private float tapPromptSpriteFill = 0.85f;
        [Tooltip("Độ đậm vòng nhắc chạm lúc bắt đầu")]
        [SerializeField, Range(0f, 1f)] private float tapPromptAlpha = 0.5f;
        [Tooltip("Độ đậm chấm giữa khi xẹp")]
        [SerializeField, Range(0f, 1f)] private float tapDotAlpha = 0.25f;
        [Tooltip("Độ đậm chấm giữa cộng thêm khi sáng")]
        [SerializeField, Range(0f, 1f)] private float tapDotSwing = 0.15f;
        [Tooltip("Tốc độ nhấp nháy chấm giữa (rad mỗi giây)")]
        [SerializeField] private float tapDotRate = 5f;

        [Header("Âm lượng")]
        [Tooltip("Âm lượng nốt khi nhặt, đặt mảnh và khi đủ mảnh")]
        [SerializeField] private float noteVolume = 0.06f;
        [Tooltip("Âm lượng tiếng thả khi mảnh trở về khay (so với tiếng thả khi đặt đúng chỗ)")]
        [SerializeField] private float returnDropVolume = 0.6f;

        // khung bố cục chuẩn: 1 pt = 3 đơn vị Canvas, khung 390 × 844 pt (đặc tả mục Canvas)
        private const float Ui = 3f, LayoutW = 390f, LayoutH = 844f;

        /// <summary>Hàng vị trí ngang các ô khay của một sản phẩm (pt).</summary>
        [Serializable]
        private sealed class TrayRow
        {
            [Tooltip("Vị trí ngang tâm từng ô khay (pt)")]
            [SerializeField] private float[] x;

            public TrayRow() { }

            public TrayRow(params float[] xs) => x = xs;

            public IReadOnlyList<float> X => x;
        }

        private enum Phase { Idle, Enter, Place, TapReady, Finishing, Done }

        private SewingBoard _board;
        private ProductDefinition _product;
        private UIShapeGraphic[] _pieces, _hints;
        private Float2[] _size;
        private float[] _lineWidth;
        private int[] _drawOrder;
        private readonly List<int> _topToBottom = new List<int>();
        private IAudioService _audio;
        private Action _onNext;
        private Phase _phase;
        private float _t, _clock;
        private int _pointer = int.MinValue;

        /// <summary>Đang ở bước nào (để test và lớp nối biết).</summary>
        public string PhaseName => _phase.ToString();
        public SewingBoard Board => _board;

        private void Awake()
        {
            // Canvas Screen Space - Camera trong prefab không tham chiếu được camera của scene. Không xét renderMode:
            // khi chưa có camera Unity báo renderMode là Overlay, nên điều kiện cũ không bao giờ đúng và HUD chạy như Overlay
            // (toạ độ ô là pixel màn hình, mảnh bay ra ngoài khung hình)
            var canvas = GetComponentInParent<Canvas>();
            if (canvas != null && canvas.worldCamera == null) canvas.worldCamera = Camera.main;
        }

        public void Begin(ProductDefinition product, IAudioService audio, ILocalizer localizer, Action onNext, IHaptics haptics = null)
        {
            ClearPieces();
            _product = product;
            _audio = audio;
            _onNext = onNext;
            if (doneLabel != null && localizer != null) doneLabel.text = localizer.Get(doneKey);
            if (nextLabel != null && localizer != null) nextLabel.text = localizer.Get(nextKey);
            if (nextButton != null) { nextButton.onClick.RemoveListener(Next); nextButton.onClick.AddListener(Next); }
            placedLayer.gameObject.SetActive(true);
            placedLayer.localScale = Vector3.one;
            finishPresentation.Bind(product.Id, audio, haptics);
            doneGroup.gameObject.SetActive(false);
            tapPrompt.gameObject.SetActive(false);
            tapDot.gameObject.SetActive(false);

            BuildPieces(product);
            _phase = Phase.Enter;
            _t = 0f;
        }

        private void BuildPieces(ProductDefinition product)
        {
            int n = product.Pieces.Count;
            var places = new PiecePlacement[n];
            var outlines = new IReadOnlyList<Float2>[n];
            var min = new Float2[n];
            var max = new Float2[n];
            for (int i = 0; i < n; i++)
            {
                var p = product.Pieces[i];
                places[i] = new PiecePlacement(new Float2(p.origin.x, p.origin.y), p.scale);
                var pts = new Float2[p.outline.Length];
                float x0 = float.MaxValue, y0 = float.MaxValue, x1 = float.MinValue, y1 = float.MinValue;
                for (int k = 0; k < pts.Length; k++)
                {
                    pts[k] = new Float2(p.outline[k].x, p.outline[k].y);
                    x0 = Mathf.Min(x0, pts[k].X); x1 = Mathf.Max(x1, pts[k].X);
                    y0 = Mathf.Min(y0, pts[k].Y); y1 = Mathf.Max(y1, pts[k].Y);
                }
                outlines[i] = pts;
                min[i] = new Float2(x0, y0);
                max[i] = new Float2(x1, y1);
            }
            var fitted = new PiecePlacement[n];
            ProductLayout.Fit(SewingParams.WebDemo, places, outlines, fitted);
            var homes = trayRows[Mathf.Clamp(n, 1, trayRows.Length) - 1].X;
            var homeList = new Float2[n];
            var trayScales = new float[n];
            for (int i = 0; i < n; i++) homeList[i] = new Float2(i < homes.Count ? homes[i] : homes[homes.Count - 1], trayY);
            for (int i = 0; i < n; i++)
            {
                var size = (max[i] - min[i]) * fitted[i].Scale;
                trayScales[i] = n > trayFitFromCount
                    ? Mathf.Clamp(Mathf.Min(trayCellWidth / Mathf.Max(1f, size.X), trayCellHeight / Mathf.Max(1f, size.Y)), trayMinScale, trayMaxScale)
                    : trayDefaultScale;
            }
            _board = new SewingBoard(SewingParams.WebDemo, fitted, min, max, homeList, trayScales);

            _pieces = new UIShapeGraphic[n];
            _hints = new UIShapeGraphic[n];
            _size = new Float2[n];
            _lineWidth = new float[n];
            var shape = new List<Vector2>(256);
            for (int i = 0; i < n; i++)
            {
                var p = product.Pieces[i];
                shape.Clear();
                foreach (var v in p.outline) shape.Add(new Vector2(v.x, -v.y)); // Canvas: y hướng lên
                _size[i] = (max[i] - min[i]) * fitted[i].Scale;
                Color line = p.fabric != null ? p.fabric.Line : ink;

                var hint = Instantiate(shapePrefab, hintLayer);
                hint.name = "Hint " + p.levelId;
                // như drawSlotHint của web-v2: không tô, viền sáng trắng liền bên dưới, nét đứt màu mực chạy vòng
                hint.SetShape(shape, p.triangles, Color.clear, new Color(ink.r, ink.g, ink.b, style.HintInkAlpha));
                hint.SetLineStyle(style.HintLineWidthPt * Ui, style.HintDashPt * Ui, style.HintGapPt * Ui);
                hint.SetHalo(style.HintHaloWidthPt * Ui, new Color(1f, 1f, 1f, style.HintHaloAlpha));
                Place(hint.rectTransform, _board.Target(i), _size[i]);
                _hints[i] = hint;

                var piece = Instantiate(shapePrefab, floatingLayer);
                piece.name = "Piece " + p.levelId;
                // cùng chuyển sắc ba tông như mảnh lúc đổ màu trên tấm vải và trong ô Bộ vải ghép
                piece.SetShape(shape, p.triangles, Color.white, line);
                if (p.fabric != null)
                {
                    var bounds = PieceTone.BoundsSize(shape);
                    var tone = PieceTone.CreateUiTexture(bounds.x, bounds.y, p.fabric.Light, p.fabric.Base, p.fabric.Dark, out var fillUv, out var lineUv);
                    piece.SetFillTexture(tone, fillUv, lineUv, true);
                }
                _pieces[i] = piece;
            }
            // thứ tự vẽ khi đã ghép: theo dữ liệu sản phẩm, mảnh dưới trước
            _drawOrder = new int[n];
            int w = 0;
            foreach (string id in product.BackToFront)
                for (int i = 0; i < n; i++) if (product.Pieces[i].levelId == id) _drawOrder[w++] = i;
            for (int i = 0; i < n && w < n; i++) if (Array.IndexOf(_drawOrder, i, 0, w) < 0) _drawOrder[w++] = i;
        }


        // viền gợi ý của mảnh chưa đặt: vạch chạy vòng và cả viền thở theo nhịp (mảnh đã đặt thì viền đã tắt)
        private void AnimateHints()
        {
            if (_hints == null) return;
            float march = style.ReducedMotion ? 0f : -_clock * style.HintMarchPtPerSecond * Ui;
            float pulse = style.HintPulse(_clock);
            for (int i = 0; i < _hints.Length; i++)
            {
                var hint = _hints[i];
                if (hint == null || !hint.gameObject.activeSelf) continue;
                hint.DashOffset = march;
                hint.color = new Color(1f, 1f, 1f, pulse);
            }
        }

        public void Tick(float dt)
        {
            if (_board == null) return;
            _clock += dt;
            _t += dt;
            _board.Tick(dt);
            for (int i = 0; i < _pieces.Length; i++)
            {
                float s = _board.Scale(i);
                Place(_pieces[i].rectTransform, _board.Position(i), _size[i] * s);
                // nét viền theo cỡ mảnh như bản web (mảnh trong khay mảnh hơn); chỉ dựng lại mesh khi nét đổi
                float width = Mathf.Max(pieceLineMinWidth, pieceLineWidth * Mathf.Min(1f, s)) * Ui;
                if (Mathf.Abs(width - _lineWidth[i]) > 0.05f)
                {
                    _lineWidth[i] = width;
                    _pieces[i].SetLineStyle(width, 1f, 0f);
                }
            }
            AnimateHints();
            switch (_phase)
            {
                case Phase.Enter:
                    fade.alpha = Mathf.Clamp01(_t / enterSeconds);
                    if (_t >= enterSeconds) _phase = Phase.Place;
                    break;
                case Phase.Place:
                    if (_board.AllPlaced)
                    {
                        _phase = Phase.TapReady;
                        _t = 0f;
                        tapPrompt.gameObject.SetActive(true);
                        tapDot.gameObject.SetActive(true);
                        _audio?.PlayNote("note_pop", 4, noteVolume);
                    }
                    break;
                case Phase.TapReady:
                    // vòng nhắc chạm để hoàn thiện: phình ra và mờ dần theo nhịp tapPromptSeconds
                    float u = _clock % tapPromptSeconds / tapPromptSeconds;
                    Place(tapPrompt.rectTransform, new Float2(tapPromptCenter.x, tapPromptCenter.y),
                        new Float2(1f, 1f) * ((tapPromptRadius + tapPromptSpan * u) / tapPromptSpriteFill));
                    var promptInk = ink.linear;
                    tapPrompt.color = new Color(promptInk.r, promptInk.g, promptInk.b, tapPromptAlpha * (1 - u));
                    tapDot.color = new Color(promptInk.r, promptInk.g, promptInk.b, tapDotAlpha + tapDotSwing * Mathf.Sin(_clock * tapDotRate));
                    break;
                case Phase.Finishing:
                    finishPresentation.Tick(dt);
                    if (finishPresentation.RevealComplete) placedLayer.gameObject.SetActive(false);
                    if (finishPresentation.Complete) { _phase = Phase.Done; _t = 0; }
                    break;
                case Phase.Done:
                    float k = Mathf.Clamp01(_t / nextButtonPopSeconds);
                    nextButton.transform.localScale = Vector3.one * EaseBack(k);
                    break;
            }
        }

        public void OnPointerDown(PointerEventData e)
        {
            if (_board == null || _pointer != int.MinValue) return;
            var p = ToLayout(e);
            if (_phase == Phase.Place)
            {
                _topToBottom.Clear();
                for (int i = floatingLayer.childCount - 1; i >= 0; i--)
                {
                    // so transform với mảnh đã giữ sẵn, không GetComponent mỗi lần chạm
                    var child = floatingLayer.GetChild(i);
                    for (int j = 0; j < _pieces.Length; j++)
                        if (_pieces[j] != null && _pieces[j].transform == child) { _topToBottom.Add(j); break; }
                }
                int picked = _board.Pick(p, _topToBottom);
                if (picked < 0) return;
                _pointer = e.pointerId;
                _pieces[picked].rectTransform.SetAsLastSibling();
                _audio?.PlayNote("note_pop", 1, noteVolume);
            }
            else if (_phase == Phase.TapReady && Float2.Distance(p, new Float2(tapHitCenter.x, tapHitCenter.y)) < tapRadius)
            {
                Finish();
            }
        }

        public void OnDrag(PointerEventData e)
        {
            if (e.pointerId != _pointer) return;
            _board.Drag(ToLayout(e));
        }

        public void OnPointerUp(PointerEventData e)
        {
            if (e.pointerId != _pointer) return;
            _pointer = int.MinValue;
            int i = _board.Dragging;
            var r = _board.Drop();
            if (r == DropResult.Placed)
            {
                _pieces[i].rectTransform.SetParent(placedLayer, false);
                SortPlaced();
                _hints[i].gameObject.SetActive(false);
                _audio?.PlaySfx("drop");
                _audio?.PlayNote("note_pop", 5, noteVolume);
            }
            else if (r == DropResult.Returned) _audio?.PlaySfx("drop", returnDropVolume);
        }

        // Mất focus giữa lúc kéo: thả như nhấc tay (mảnh về khay nếu chưa tới ô)
        private void OnApplicationFocus(bool focus)
        {
            if (!focus && _pointer != int.MinValue && _board != null)
            {
                _pointer = int.MinValue;
                _board.Drop();
            }
        }

        /// <summary>Khóa đặt mảnh, phát chuỗi ép → loang → trang trí; chỉ mở nút tiếp khi trình diễn hoàn tất.</summary>
        public void Finish()
        {
            if (_phase != Phase.TapReady) return;
            _phase = Phase.Finishing;
            _t = 0f;
            tapPrompt.gameObject.SetActive(false);
            tapDot.gameObject.SetActive(false);
            doneGroup.gameObject.SetActive(true);
            doneGroup.localScale = Vector3.one;
            nextButton.transform.localScale = Vector3.zero;
            finishPresentation.StartFinish();
        }

        private void Next() { if (_phase == Phase.Done) _onNext?.Invoke(); }

        private void ClearPieces()
        {
            if (_pieces != null) foreach (var piece in _pieces) if (piece != null) Destroy(piece.gameObject);
            if (_hints != null) foreach (var hint in _hints) if (hint != null) Destroy(hint.gameObject);
            _pointer = int.MinValue;
        }

        private void OnDisable()
        {
            _pointer = int.MinValue;
            if (_board != null && _board.Dragging >= 0) _board.Drop();
            if (finishPresentation != null) finishPresentation.ResetPresentation();
            _phase = Phase.Idle;
        }

        private void SortPlaced()
        {
            int sibling = 0;
            foreach (int i in _drawOrder)
                if (_pieces[i].rectTransform.parent == placedLayer) _pieces[i].rectTransform.SetSiblingIndex(sibling++);
        }

        private Float2 ToLayout(PointerEventData e)
        {
            RectTransformUtility.ScreenPointToLocalPointInRectangle(content, e.position, e.pressEventCamera, out var local);
            return new Float2(local.x / Ui + LayoutW * 0.5f, LayoutH * 0.5f - local.y / Ui);
        }

        // đặt RectTransform theo tâm và cỡ (pt bố cục, y xuống) trong khung nội dung canh giữa
        private static void Place(RectTransform r, Float2 center, Float2 size)
        {
            r.anchorMin = r.anchorMax = new Vector2(0.5f, 0.5f);
            r.pivot = new Vector2(0.5f, 0.5f);
            r.anchoredPosition = new Vector2((center.X - LayoutW * 0.5f) * Ui, (LayoutH * 0.5f - center.Y) * Ui);
            r.sizeDelta = new Vector2(size.X * Ui, size.Y * Ui);
        }

        private static float EaseBack(float t)
        {
            const float c1 = 1.70158f, c3 = c1 + 1f;
            return 1f + c3 * Mathf.Pow(t - 1f, 3f) + c1 * Mathf.Pow(t - 1f, 2f);
        }
    }
}
