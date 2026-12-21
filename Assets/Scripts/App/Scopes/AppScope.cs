using System;
using System.IO;
using System.Threading;
using GraphNode.App.Flow;
using GraphNode.Foundation.Messaging;
using GraphNode.Foundation.Services;
using GraphNode.Services;
using GraphNode.App.Bootstrap;
using GraphNode.Services.Audio;
using GraphNode.Services.Localization;
using GraphNode.Services.Save;
using GraphNode.Services.Settings;
using GraphNode.Meta.Progression;
using UnityEngine;

namespace GraphNode.App.Scopes
{
    /// <summary>
    /// Phạm vi App: dịch vụ sống suốt phiên, dựng một lần, không bị hủy khi đổi scene. Đây là nơi duy nhất khởi tạo
    /// dịch vụ (nối thủ công qua hàm khởi tạo). Chỉ các lớp nối trong App đọc <see cref="Current"/>; module tính năng
    /// nhận dịch vụ qua tham số, không tự tìm.
    /// </summary>
    public sealed class AppScope
    {
        /// <summary>Khóa cứng 60 fps (đặc tả mục Nền tảng; mặc định Unity trên mobile là 30).</summary>
        public const int TargetFrameRate = 60;

        public static AppScope Current { get; private set; }

        public IMessageBus Bus { get; }
        public IAudioService Audio { get; }
        public IHaptics Haptics { get; }
        public ISaveService Save { get; }
        public IPlayerSettings Settings { get; }
        public IProgression Progression { get; }
        public IAnalytics Analytics { get; }
        public ILocalizer Localizer { get; }
        public IClock Clock { get; }
        public ISceneTransition Transition { get; }
        public IGameFlow Flow { get; }

        /// <summary>Hủy khi thoát game; mọi tác vụ sống theo phạm vi App gắn token này.</summary>
        public CancellationToken LifetimeToken => _host.destroyCancellationToken;

        private readonly AppScopeHost _host;

        private AppScope(AppScopeHost host, AppAssets assets)
        {
            _host = host;
            Bus = new MessageBus();
            var audioLibrary = assets != null ? assets.AudioLibrary : null;
            var rig = host.AudioRig;
            Audio = audioLibrary != null && rig != null ? new AudioService(audioLibrary, rig.Voices, rig.Loops) : new NullAudioService();
#if UNITY_ANDROID && !UNITY_EDITOR
            Haptics = new Services.Haptics.AndroidHaptics();
#else
            // iOS làm khi bắt đầu build iOS (tài liệu kiến trúc mục 8)
            Haptics = new NullHaptics();
#endif
            var save = new FileSaveService(Path.Combine(Application.persistentDataPath, SaveFileName));
            save.Load();
            Save = save;
            Settings = new PlayerSettingsService(Save, Audio, Haptics, host.destroyCancellationToken);
            var levels = assets != null ? assets.Levels : null;
            Progression = levels != null ? new ProgressionService(levels, Save, Bus, host.destroyCancellationToken) : new OpenProgression();
            Analytics = new NullAnalytics();
            Localizer = assets != null && assets.Strings != null ? new TableLocalizer(assets.Strings) : new KeyLocalizer();
            Clock = new UnityClock();
            Transition = new SceneTransition(host.TransitionCover);
            Flow = new GameFlow(Transition);
        }

        /// <summary>
        /// Dựng phạm vi App nếu chưa có. Boot gọi đầu tiên; Home và Gameplay cũng gọi để bấm Play thẳng từ scene đó
        /// trong Editor vẫn chạy được.
        /// </summary>
        /// <param name="assets">Prefab AppRoot, clip âm thanh và bảng chuỗi (scene đầu tiên dựng phạm vi đưa vào). Bắt buộc
        /// có prefab AppRoot: thiếu thì báo lỗi ngay thay vì tự dựng đối tượng lúc chạy.</param>
        public static AppScope EnsureCreated(AppAssets assets)
        {
            // phạm vi cũ đã bị hủy (host là null theo Unity) thì dựng lại, không trả về dịch vụ đã chết
            if (Current != null && Current._host != null) return Current;
            var prefab = assets != null ? assets.AppRoot : null;
            if (prefab == null)
                throw new InvalidOperationException("[App] AppAssets thiếu prefab AppRoot (chạy menu GraphNode/Setup/Build App Root)");
            Application.targetFrameRate = TargetFrameRate;
            var host = UnityEngine.Object.Instantiate(prefab);
            host.name = "[AppScope]";
            UnityEngine.Object.DontDestroyOnLoad(host.gameObject);
            Current = new AppScope(host, assets);
            return Current;
        }

        /// <summary>Ghi save ngay; host gọi khi ứng dụng vào nền hoặc thoát (hệ điều hành có thể giết tiến trình không báo).</summary>
        internal void FlushNow()
        {
            if (Save is FileSaveService file) file.Flush();
        }

        // Editor và bản build dùng file riêng để chơi thử trong Editor không ghi đè tiến trình thật trên cùng máy
#if UNITY_EDITOR
        private const string SaveFileName = "save_editor.json";
#else
        private const string SaveFileName = "save.json";
#endif

        internal static void Release(AppScopeHost host)
        {
            if (Current != null && Current._host == host) Current = null;
        }
    }
}
