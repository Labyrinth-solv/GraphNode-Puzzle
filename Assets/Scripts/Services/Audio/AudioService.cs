using System.Collections.Generic;
using GraphNode.Foundation.Services;
using UnityEngine;

namespace GraphNode.Services.Audio
{
    /// <summary>
    /// Phát clip qua một pool AudioSource 2D có giới hạn giọng (nốt cũ nhất bị thay khi hết giọng). Âm lượng truyền vào là
    /// âm lượng tuyệt đối như bản web; chia cho âm lượng tham chiếu lúc kết xuất clip. Nhiều nốt trong cùng khung đều phát
    /// (đặc tả: không bỏ nốt). Không cấp phát khi phát.
    /// </summary>
    public sealed class AudioService : IAudioService
    {
        private readonly Dictionary<string, AudioClip> _clips = new Dictionary<string, AudioClip>();
        private readonly AudioSource[] _voices;
        private readonly float _reference;
        // âm sắc -> clip theo bậc, dựng một lần từ các id dạng "âm sắc_NN"
        private readonly Dictionary<string, List<AudioClip>> _notes = new Dictionary<string, List<AudioClip>>();
        private int _next;

        public bool Muted { get; set; }
        public bool MusicMuted { get; set; }

        /// <param name="voices">Pool giọng dựng sẵn trong prefab (<see cref="AudioRig"/>); dịch vụ chỉ đặt clip và phát.</param>
        /// <param name="loops">Âm lặp dựng sẵn; id không có trong danh sách thì SetLoop bỏ qua.</param>
        public AudioService(AudioLibrary library, IReadOnlyList<AudioSource> voices, IReadOnlyList<AudioLoopSlot> loops = null)
        {
            _reference = library != null ? Mathf.Max(1e-4f, library.ReferenceVolume) : 1f;
            if (library != null)
                foreach (var e in library.Clips)
                {
                    if (e == null || e.clip == null || string.IsNullOrEmpty(e.id)) continue;
                    _clips[e.id] = e.clip;
                    int us = e.id.LastIndexOf('_');
                    if (us <= 0 || !int.TryParse(e.id.Substring(us + 1), out int step)) continue;
                    string timbre = e.id.Substring(0, us);
                    if (!_notes.TryGetValue(timbre, out var list)) _notes[timbre] = list = new List<AudioClip>();
                    while (list.Count <= step) list.Add(null);
                    list[step] = e.clip;
                }
            var pool = new List<AudioSource>();
            if (voices != null)
                for (int i = 0; i < voices.Count; i++)
                    if (voices[i] != null) pool.Add(voices[i]);
            _voices = pool.ToArray();
            if (loops != null)
                for (int i = 0; i < loops.Count; i++)
                {
                    var s = loops[i];
                    if (s == null || s.Source == null || string.IsNullOrEmpty(s.Id)) continue;
                    _loops[s.Id] = s;
                }
        }

        public void PlaySfx(string sfxId, float volume = 1f)
        {
            if (!Muted && _clips.TryGetValue(sfxId, out var clip)) Play(clip, volume);
        }

        /// <summary>Nốt "âm sắc_bậc", âm lượng tuyệt đối như bản web (chia âm lượng tham chiếu của clip). Bậc vượt số clip
        /// thì dùng bậc cao nhất có.</summary>
        public void PlayNote(string timbreId, int step, float volume = 1f)
        {
            if (Muted || !_notes.TryGetValue(timbreId, out var list) || list.Count == 0) return;
            var clip = list[Mathf.Clamp(step, 0, list.Count - 1)];
            if (clip != null) Play(clip, volume / _reference);
        }

        public void SetLoop(string loopId, float volume, float pitch = 1f, float lowpassHz = 0f)
        {
            bool on = !Muted && volume > 1e-4f;
            // nguồn lặp dựng sẵn trong prefab; id lạ hoặc nguồn đã bị hủy cùng phạm vi App thì bỏ qua
            if (!_loops.TryGetValue(loopId, out var loop) || loop.Source == null) return;
            var src = loop.Source;
            if (!on)
            {
                if (src.isPlaying) src.Stop();
                return;
            }
            if (src.clip == null)
            {
                // clip lấy từ AudioLibrary theo id, để thay file âm thanh không phải sửa prefab
                if (!_clips.TryGetValue(loopId, out var clip)) return;
                src.clip = clip;
            }
            src.loop = true;
            src.volume = Mathf.Clamp01(volume / _reference);
            src.pitch = pitch;
            if (loop.Filter != null)
            {
                loop.Filter.enabled = lowpassHz > 0f;
                if (lowpassHz > 0f) loop.Filter.cutoffFrequency = lowpassHz;
            }
            if (!src.isPlaying) src.Play();
        }

        private readonly Dictionary<string, AudioLoopSlot> _loops = new Dictionary<string, AudioLoopSlot>();

        private void Play(AudioClip clip, float volume)
        {
            if (_voices.Length == 0) return;
            var v = _voices[_next];
            // nguồn âm bị hủy cùng phạm vi App (thoát game, test dọn dẹp) mà một scene còn gọi trong khung cuối: bỏ qua
            if (v == null) return;
            _next = (_next + 1) % _voices.Length;
            v.Stop();
            v.clip = clip;
            v.volume = Mathf.Clamp01(volume);
            v.Play();
        }
    }
}
