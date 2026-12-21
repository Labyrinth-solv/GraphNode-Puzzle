using GraphNode.Data.Configs;
using GraphNode.Foundation.Services;
using UnityEngine;

namespace GraphNode.Gameplay.Session
{
    /// <summary>
    /// Tiếng khi đang kéo như bản web (humStart/humUpdate/humStop): một dây trầm đứng ở một nốt ngũ cung, bước lên nốt kế
    /// khi độ khớp tăng, chạm ngưỡng thì về Đô một quãng tám trên; chỉ ngân theo nhịp tay di chuyển, tay đứng yên thì
    /// gần như lặng. Kèm tiếng sột soạt vải nhỏ, nhỏ dần khi dây căng. Thả tay thì tắt mềm.
    /// </summary>
    public sealed class DragAudio
    {
        private const string Hum = "hum_loop", Rustle = "rustle_loop";
        private const int Steps = 5;
        private static readonly int[] Penta = { 0, 2, 4, 7, 9 };

        private readonly IAudioService _audio;
        private readonly DragAudioTuning _tuning;
        private bool _active;
        private float _motion, _humVolume, _rustleVolume, _pitch = 1f, _cutoff;

        /// <param name="tuning">Số tiếng ngân; null thì dùng mặc định (test, cảnh chưa nối cấu hình).</param>
        public DragAudio(IAudioService audio, DragAudioTuning tuning = null)
        {
            _audio = audio;
            _tuning = tuning ?? new DragAudioTuning();
            _cutoff = _tuning.CutoffBaseHz;
        }

        public void Begin() => _active = true;

        public void End() => _active = false;

        /// <param name="tension">Thanh khớp đang hiển thị (0–1).</param>
        /// <param name="ready">Đủ ngưỡng và đủ chốt.</param>
        /// <param name="speedPt">Tốc độ ngón tay, pt mỗi giây.</param>
        public void Tick(float dt, float tension, bool ready, float speedPt)
        {
            if (_audio == null) return;
            var t = _tuning;
            float humTarget = 0f, rustleTarget = 0f, humTau = t.HumReleaseSeconds, rustleTau = t.RustleReleaseSeconds;
            if (_active)
            {
                _motion += (Mathf.Min(1f, speedPt / t.FullMotionSpeedPt) - _motion) * Mathf.Min(1f, dt * t.MotionFollowRate);
                int step = ready ? Steps : Mathf.Min(Steps - 1, Mathf.FloorToInt(tension * Steps));
                // cao độ so với Đô 3 của clip: bậc 5 là Đô 4
                _pitch = Mathf.Pow(2f, step / Steps + Penta[step % Steps] / 12f);
                _cutoff += (t.CutoffBaseHz + t.CutoffTensionRangeHz * tension - _cutoff) * Mathf.Min(1f, dt / t.CutoffSeconds);
                humTarget = t.HumBaseVolume + t.HumMotionVolume * _motion;
                rustleTarget = t.RustleBaseVolume + t.RustleMotionVolume * _motion * (1f - t.RustleTensionDamp * tension);
                humTau = rustleTau = t.ActiveSeconds;
            }
            _humVolume += (humTarget - _humVolume) * Mathf.Min(1f, dt / humTau);
            _rustleVolume += (rustleTarget - _rustleVolume) * Mathf.Min(1f, dt / rustleTau);
            if (!_active && _humVolume < t.SilenceVolume) _humVolume = 0f;
            if (!_active && _rustleVolume < t.SilenceVolume) _rustleVolume = 0f;
            if (!_active) _motion = 0f;
            _audio.SetLoop(Hum, _humVolume, _pitch, _cutoff);
            _audio.SetLoop(Rustle, _rustleVolume);
        }

        /// <summary>Tắt ngay (rời màn, vào chuỗi thắng).</summary>
        public void Stop()
        {
            _active = false;
            _humVolume = _rustleVolume = 0f;
            _audio?.SetLoop(Hum, 0f);
            _audio?.SetLoop(Rustle, 0f);
        }
    }
}
