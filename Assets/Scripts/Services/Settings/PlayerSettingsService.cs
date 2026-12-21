using System;
using System.Threading;
using Cysharp.Threading.Tasks;
using GraphNode.Foundation.Services;

namespace GraphNode.Services.Settings
{
    /// <summary>Mục save "settings". Trường công khai để Newtonsoft đọc ghi; thêm trường mới thì tăng version.</summary>
    [Serializable]
    public sealed class SettingsData
    {
        public const string Key = "settings";
        public int version = 1;
        public bool music = true;
        public bool sound = true;
        public bool vibration = true;
    }

    /// <summary>
    /// Cài đặt người chơi: đọc từ save lúc dựng, áp vào âm thanh và rung, mỗi lần đổi thì ghi save ngay (ít khi đổi nên
    /// không cần gom lần ghi).
    /// </summary>
    public sealed class PlayerSettingsService : IPlayerSettings
    {
        private readonly ISaveService _save;
        private readonly IAudioService _audio;
        private readonly IHaptics _haptics;
        private readonly CancellationToken _lifetime;
        private readonly SettingsData _data;

        public event Action Changed;

        public PlayerSettingsService(ISaveService save, IAudioService audio, IHaptics haptics, CancellationToken lifetime = default)
        {
            _save = save ?? throw new ArgumentNullException(nameof(save));
            _audio = audio;
            _haptics = haptics;
            _lifetime = lifetime;
            _data = save.TryGet<SettingsData>(SettingsData.Key, out var saved) && saved != null ? saved : new SettingsData();
            Apply();
        }

        public bool Music { get => _data.music; set => Set(ref _data.music, value); }
        public bool Sound { get => _data.sound; set => Set(ref _data.sound, value); }
        public bool Vibration { get => _data.vibration; set => Set(ref _data.vibration, value); }

        private void Set(ref bool field, bool value)
        {
            if (field == value) return;
            field = value;
            Apply();
            _save.Set(SettingsData.Key, _data);
            _save.FlushAsync(_lifetime).Forget();
            Changed?.Invoke();
        }

        private void Apply()
        {
            if (_audio != null)
            {
                _audio.Muted = !_data.sound;
                _audio.MusicMuted = !_data.music;
            }
            if (_haptics != null) _haptics.Enabled = _data.vibration;
        }
    }
}
