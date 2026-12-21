using System;
using GraphNode.Foundation.Services;

namespace GraphNode.UI.Popups
{
    /// <summary>
    /// Nối panel Cài đặt với cài đặt người chơi: mở thì tạm dừng đồng hồ game, công tắc ghi thẳng vào
    /// <see cref="IPlayerSettings"/>, Chơi lại và Về nhà gọi hành động scope truyền vào. Lớp C# thường, test không cần scene.
    /// </summary>
    public sealed class SettingsPresenter : IDisposable
    {
        private readonly SettingsPanelView _view;
        private readonly IPlayerSettings _settings;
        private readonly IClock _clock;
        private readonly IAudioService _audio;
        private readonly Action _retry;
        private readonly Action _home;
        private bool _pausedByMe;

        /// <param name="retry">Chơi lại màn hiện tại; null thì ẩn nút.</param>
        /// <param name="home">Về nhà; null thì ẩn nút.</param>
        public SettingsPresenter(SettingsPanelView view, IPlayerSettings settings, IClock clock, ILocalizer localizer,
            IAudioService audio, Action retry, Action home)
        {
            _view = view ? view : throw new ArgumentNullException(nameof(view));
            _settings = settings ?? throw new ArgumentNullException(nameof(settings));
            _clock = clock;
            _audio = audio;
            _retry = retry;
            _home = home;
            _view.SetTexts(localizer);
            _view.SetActions(retry != null, home != null);
            _view.MusicClicked += OnMusic;
            _view.SoundClicked += OnSound;
            _view.VibrationClicked += OnVibration;
            _view.CloseClicked += Close;
            _view.RetryClicked += OnRetry;
            _view.HomeClicked += OnHome;
            _settings.Changed += Refresh;
            Refresh();
        }

        public bool IsOpen => _view != null && _view.IsOpen;

        public void Open()
        {
            if (IsOpen) return;
            Refresh();
            // chỉ nhả tạm dừng nếu chính panel này đặt, để không mở khóa một lần tạm dừng của nơi khác
            if (_clock != null && !_clock.Paused) { _clock.Paused = true; _pausedByMe = true; }
            Click();
            _view.Show();
        }

        public void Close()
        {
            if (!IsOpen) return;
            Resume();
            Click();
            _view.Hide();
        }

        public void Dispose()
        {
            Resume();
            _settings.Changed -= Refresh;
            if (_view == null) return;
            _view.MusicClicked -= OnMusic;
            _view.SoundClicked -= OnSound;
            _view.VibrationClicked -= OnVibration;
            _view.CloseClicked -= Close;
            _view.RetryClicked -= OnRetry;
            _view.HomeClicked -= OnHome;
        }

        private void OnMusic() { _settings.Music = !_settings.Music; Click(); }
        private void OnSound() { _settings.Sound = !_settings.Sound; Click(); }
        private void OnVibration() { _settings.Vibration = !_settings.Vibration; Click(); }

        private void OnRetry()
        {
            Click();
            Resume();
            _view.HideImmediate();
            _retry?.Invoke();
        }

        private void OnHome()
        {
            Click();
            Resume();
            _view.HideImmediate();
            _home?.Invoke();
        }

        private void Refresh() => _view.SetStates(_settings.Music, _settings.Sound, _settings.Vibration);

        private void Resume()
        {
            if (!_pausedByMe) return;
            _pausedByMe = false;
            if (_clock != null) _clock.Paused = false;
        }

        // tiếng bấm dùng nốt "pop" như lúc chọn màn ở bản web; tắt Âm thanh thì AudioService tự im
        private void Click() => _audio?.PlayNote(_view.ClickTimbre, _view.ClickStep, _view.ClickVolume);
    }
}
