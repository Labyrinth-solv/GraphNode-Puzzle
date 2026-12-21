using System.Collections.Generic;
using Cysharp.Threading.Tasks;
using GraphNode.Core.Session;
using GraphNode.Data.Configs;
using GraphNode.Data.Definitions;
using GraphNode.Foundation.Contracts;
using GraphNode.Foundation.Logging;
using GraphNode.Gameplay.Hud;
using GraphNode.Gameplay.Session;
using GraphNode.UI.Popups;
using UnityEngine;
using GraphNode.Foundation.Validation;

namespace GraphNode.App.Scopes
{
    /// <summary>
    /// Lớp nối của scene Gameplay, dựng phạm vi riêng cho một màn; thoát màn là hủy phạm vi, mọi tác vụ dừng theo token.
    /// Đọc level theo LevelRequest từ LevelCatalog, dựng PuzzleState với cấu hình cân bằng và giao cho PuzzleController.
    /// </summary>
    public sealed class GameplayScope : MonoBehaviour
    {
        [Tooltip("Danh sách level đưa vào bản build")]
        [SerializeField, Required] private LevelCatalog catalog;
        [Tooltip("Danh sách vải; thiếu thì mảnh dùng màu tạm")]
        [SerializeField] private FabricCatalog fabrics;
        [Tooltip("Dùng khi bấm Play thẳng từ Gameplay trong Editor (phạm vi App chưa có)")]
        [SerializeField] private Bootstrap.AppAssets appAssets;
        [Tooltip("Cấu hình cân bằng của phần chơi")]
        [SerializeField, Required] private GameplayBalanceConfig balance;
        [Tooltip("Cấu hình chạm (vùng chọn, nâng node)")]
        [SerializeField, Required] private InputConfig input;
        [Tooltip("Bộ điều khiển màn chơi (nối chạm với luật)")]
        [SerializeField, Required] private PuzzleController controller;
        [Tooltip("Level dùng khi mở thẳng scene Gameplay trong Editor (không có LevelRequest)")]
        [SerializeField] private string editorFallbackLevel = "scoop";
        [Tooltip("Số gợi ý khi LevelRequest không mang booster (chưa có Meta). Số tạm cho bản thử.")]
        [SerializeField] private int devHints = 3;
        [Tooltip("Số ô trong hàng Bộ vải ghép khi level không thuộc sản phẩm nào trong catalog")]
        [SerializeField] private int devPieceSlots = 2;
        [Tooltip("Chưa có Meta: chuỗi thắng xong thì chờ ngần này rồi sang mảnh kế theo thứ tự catalog")]
        [SerializeField] private float replayDelaySeconds = 0.3f;
        [Tooltip("Chỉ trong Editor: bảng chọn màn mở mọi màn để thử nhanh (bản build luôn khóa theo tiến trình)")]
        [SerializeField] private bool editorUnlockAllLevels = true;
        [Tooltip("Âm sắc nốt khi mở bảng chọn màn hay chọn màn (bản web jumpTo: note_pop)")]
        [SerializeField] private string menuTimbre = "note_pop";
        [Tooltip("Bậc ngũ cung của nốt chọn màn (bản web: 2)")]
        [SerializeField] private int menuStep = 2;
        [Tooltip("Âm lượng nốt chọn màn (bản web: 0,05)")]
        [SerializeField, Range(0f, 1f)] private float menuVolume = 0.05f;

        private AppScope _app;
        private float _startTime;
        private int _loadVersion;
        private int _startingHints;
        private LevelHeaderView _header;
        private LevelMenuView _menu;
        private SettingsPresenter _settings;

        public LevelRequest Request { get; private set; }
        public LevelCatalog Catalog => catalog;
        public PuzzleState State { get; private set; }

        private void Awake()
        {
            _app = AppScope.EnsureCreated(appAssets);
            var request = _app.Flow.CurrentRequest;
            if (request == null)
            {
                // mở thẳng scene trong Editor là cách thử bình thường, không phải lỗi
                Log.Info($"[Gameplay] no LevelRequest, scene was opened directly; using '{editorFallbackLevel}'");
                request = new LevelRequest(editorFallbackLevel);
            }
            BindHud();
            LoadLevel(request);
            // màn kế dựng ngay trong scene này thay vì nạp lại scene (GameFlow gọi khi Gameplay đang mở)
            if (_app.Flow is Flow.GameFlow flow) flow.InPlaceLevelLoader = LoadLevel;
        }

        // vòng lặp chính của scene Gameplay: một chỗ gọi Tick theo đồng hồ game (0 khi tạm dừng), thứ tự cố định
        private void Update()
        {
            if (_app != null && controller != null) controller.Tick(_app.Clock.DeltaTime);
        }

        private void OnDestroy()
        {
            UnbindHud();
            if (_app != null && _app.Flow is Flow.GameFlow flow && flow.InPlaceLevelLoader == (System.Func<LevelRequest, bool>)LoadLevel)
                flow.InPlaceLevelLoader = null;
        }

        /// <summary>Dựng một màn trong scene này: lần đầu lúc mở scene, các lần sau khi sang màn kế (không nạp lại scene).</summary>
        /// <returns>false khi thiếu tham chiếu hay level không có trong catalog (GameFlow sẽ nạp scene như thường).</returns>
        private bool LoadLevel(LevelRequest request)
        {
            if (catalog == null || balance == null || input == null || controller == null)
            {
                Log.Error("[Gameplay] scope is missing catalog, configs or controller references");
                return false;
            }
            if (!catalog.TryLoad(request.LevelId, out var level, out var info))
            {
                Log.Error($"[Gameplay] level '{request.LevelId}' is not in the catalog");
                return false;
            }
            Request = request;
            _loadVersion++;
            _startTime = Time.realtimeSinceStartup;
            // vải người chơi tự chọn (LevelRequest) đè lên vải mặc định của level
            string fabricId = Request.FabricId ?? info.FabricId;
            FabricDefinition fabric = null;
            if (fabrics == null || !fabrics.TryGet(fabricId, out fabric))
                Log.Warn($"[Gameplay] fabric '{fabricId}' is not in the fabric catalog");
            State = new PuzzleState(level, balance.ToPuzzleConfig(level));
            int hints = Request.Boosters.TryGetValue(HintBooster, out int owned) ? owned :
                level.Difficulty == GraphNode.Core.Levels.Difficulty.Hell ? 1 : devHints;
            _startingHints = hints;
            controller.Begin(State, input, balance.RunnerSpeed, balance.WinSequence, OnWon, _app.Audio, _app.Localizer,
                fabric, info.SlotIndex, PieceSlots(info.ProductId), hints, IsFirstLevel(Request.LevelId), _app.Haptics,
                DonePieces(info.ProductId), _app.Clock, balance.Feel);
            Log.Info($"[Gameplay] level {Request.LevelId}");
            if (_menu != null) _menu.HideImmediate();
            if (_header != null)
            {
                int number = LevelMenuModel.ProductNumber(catalog, Request.LevelId);
                string tier = LevelMenuModel.TierName(_app.Localizer, level.Difficulty).ToUpperInvariant();
                _header.SetLevel(LevelMenuModel.Format(_app.Localizer, LevelMenuModel.LevelKey, number), level.Difficulty, tier);
            }
            return true;
        }

        // Header, bảng chọn màn và panel Cài đặt nằm sẵn trong GameplayHud; scope nối chúng với dịch vụ và luồng màn
        private void BindHud()
        {
            var hud = controller != null ? controller.Hud : null;
            if (hud == null) return;
            _header = hud.Header;
            _menu = hud.LevelMenu;
            if (_header != null)
            {
                _header.MenuClicked += OpenMenu;
                _header.SettingsClicked += OpenSettings;
            }
            if (_menu != null)
            {
                _menu.ItemClicked += OnMenuItem;
                _menu.BackdropClicked += CloseMenu;
            }
            if (hud.SettingsPanel != null)
                _settings = new SettingsPresenter(hud.SettingsPanel, _app.Settings, _app.Clock, _app.Localizer, _app.Audio, Retry, GoHome);
            _app.Settings.Changed += RefreshMuted;
            RefreshMuted();
        }

        private void UnbindHud()
        {
            if (_header != null)
            {
                _header.MenuClicked -= OpenMenu;
                _header.SettingsClicked -= OpenSettings;
            }
            if (_menu != null)
            {
                _menu.ItemClicked -= OnMenuItem;
                _menu.BackdropClicked -= CloseMenu;
            }
            _settings?.Dispose();
            _settings = null;
            if (_app != null) _app.Settings.Changed -= RefreshMuted;
        }

        private void RefreshMuted()
        {
            if (_header != null) _header.SetMuted(!_app.Settings.Sound);
        }

        private bool UnlockAll =>
#if UNITY_EDITOR
            editorUnlockAllLevels;
#else
            false;
#endif

        private void OpenMenu()
        {
            if (_menu == null || Request == null || (_settings != null && _settings.IsOpen)) return;
            if (_menu.IsOpen) { CloseMenu(); return; }
            _app.Audio.PlayNote(menuTimbre, menuStep, menuVolume);
            _menu.Show(LevelMenuModel.Build(catalog, _app.Progression, _app.Localizer, Request.LevelId, UnlockAll));
        }

        private void CloseMenu()
        {
            if (_menu != null) _menu.Hide();
        }

        private void OpenSettings()
        {
            if (_menu != null && _menu.IsOpen) _menu.HideImmediate();
            _settings?.Open();
        }

        private void OnMenuItem(LevelMenuItem item)
        {
            _menu.Hide();
            _app.Audio.PlayNote(menuTimbre, menuStep, menuVolume);
            if (item.Current) return;
            Publish(LevelOutcome.Abandoned);
            if (item.IsSew)
            {
                _app.Flow.SewProductAsync(item.ProductId, _app.LifetimeToken).Forget();
                return;
            }
            // mảnh trước trong cùng sản phẩm coi như đã xong để hàng Bộ vải ghép vẽ đúng (bản web: jumpTo)
            var done = new List<string>();
            if (catalog.TryGetEntry(item.LevelId, out var selected))
                foreach (var entry in catalog.Levels)
                    if (entry.productId == selected.productId && entry.slotIndex < selected.slotIndex) done.Add(entry.id);
            _app.Flow.StartLevelAsync(new LevelRequest(item.LevelId, donePieces: done), _app.LifetimeToken).Forget();
        }

        /// <summary>Chơi lại màn đang chơi từ đầu (panel Cài đặt): tính là bỏ màn, giữ nguyên các mảnh đã xong.</summary>
        public void Retry()
        {
            if (Request == null) return;
            Publish(LevelOutcome.Abandoned);
            var again = new LevelRequest(Request.LevelId, Request.FabricId, Request.Boosters, Request.Modifiers, Request.DonePieces);
            _app.Flow.StartLevelAsync(again, _app.LifetimeToken).Forget();
        }

        private void GoHome() => AbandonAsync().Forget();


        // màn đầu của catalog có vòng nhắc chạm đầu như bản web
        private bool IsFirstLevel(string levelId) => catalog.Levels.Count > 0 && catalog.Levels[0].id == levelId;

        // mảnh đã xong của sản phẩm (từ LevelRequest): đọc level và vải để màn chơi vẽ lại vào ô
        private List<DonePiece> DonePieces(string productId)
        {
            var list = new List<DonePiece>();
            foreach (string id in Request.DonePieces)
            {
                if (!catalog.TryLoad(id, out var level, out var info) || info.ProductId != productId) continue;
                Color light = Color.white, fill = Color.white, dark = Color.white, line = Color.black;
                if (fabrics != null && fabrics.TryGet(info.FabricId, out var f)) { light = f.Light; fill = f.Base; dark = f.Dark; line = f.Line; }
                list.Add(new DonePiece(level, info.SlotIndex, light, fill, dark, line));
            }
            return list;
        }

        private int PieceSlots(string productId)
        {
            int count = string.IsNullOrEmpty(productId) ? 0 : catalog.PieceCount(productId);
            return count > 0 ? count : devPieceSlots;
        }

        private void OnWon() => WonAsync().Forget();

        private async UniTaskVoid WonAsync()
        {
            int version = _loadVersion;
            Publish(LevelOutcome.Won);
            // chờ theo vòng đời scene này; đổi scene theo token phạm vi App (xem HomeScope.StartLevelAsync)
            await UniTask.Delay(System.TimeSpan.FromSeconds(replayDelaySeconds), cancellationToken: this.GetCancellationTokenOnDestroy());
            if (version != _loadVersion) return;
            // chưa có Meta chọn màn kế: tạm đi lần lượt theo thứ tự catalog. Còn mảnh của sản phẩm thì sang mảnh kế;
            // xong mảnh cuối thì về tiệm may để đặt mảnh lên khung và hoàn thiện sản phẩm.
            var next = Flow.DevLevelChain.Next(catalog, Request);
            if (next.DonePieces.Count > 0)
            {
                var boosters = new Dictionary<string, int>(next.Boosters) { [HintBooster] = Mathf.Max(0, _startingHints - controller.HintsUsed) };
                next = new LevelRequest(next.LevelId, next.FabricId, boosters, next.Modifiers, next.DonePieces);
            }
            string product = catalog.TryGetEntry(Request.LevelId, out var entry) ? entry.productId : null;
            if (next.DonePieces.Count == 0 && !string.IsNullOrEmpty(product)) await _app.Flow.SewProductAsync(product, _app.LifetimeToken);
            else await _app.Flow.StartLevelAsync(next, _app.LifetimeToken);
        }

        /// <summary>Thoát giữa màn: vẫn phát LevelResult (bỏ) để Meta trừ booster đã dùng, rồi về Home.</summary>
        public UniTask AbandonAsync()
        {
            Publish(LevelOutcome.Abandoned);
            return _app.Flow.ReturnHomeAsync(_app.LifetimeToken);
        }

        private void Publish(LevelOutcome outcome)
        {
            if (Request == null) return;
            var stats = new LevelStats(Time.realtimeSinceStartup - _startTime, 0, 0, 0, 0);
            var used = new Dictionary<string, int> { [HintBooster] = controller != null ? controller.HintsUsed : 0 };
            _app.Bus.Publish(new LevelResult(Request.LevelId, Request.FabricId, outcome, used, stats));
        }

        private const string HintBooster = "hint";
    }
}
