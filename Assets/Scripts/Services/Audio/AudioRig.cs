using System;
using UnityEngine;

namespace GraphNode.Services.Audio
{
    /// <summary>
    /// Các nguồn âm dựng sẵn trong prefab AppRoot: pool giọng cho nốt và SFX, mỗi âm lặp một đối tượng con riêng có bộ
    /// lọc. Dịch vụ âm thanh chỉ dùng lại các nguồn này, không tạo AudioSource lúc chạy (AGENTS.md mục 6.2).
    /// </summary>
    [DisallowMultipleComponent]
    public sealed class AudioRig : MonoBehaviour
    {
        [Tooltip("Pool giọng 2D cho nốt và SFX; hết giọng thì thay giọng cũ nhất. Số giọng = độ dài mảng.")]
        [SerializeField] private AudioSource[] voices = Array.Empty<AudioSource>();

        [Tooltip("Âm lặp (tiếng chỉ căng, sột soạt vải): mỗi âm một đối tượng con, vì bộ lọc của Unity áp lên mọi nguồn cùng đối tượng.")]
        [SerializeField] private AudioLoopSlot[] loops = Array.Empty<AudioLoopSlot>();

        public AudioSource[] Voices => voices;
        public AudioLoopSlot[] Loops => loops;
    }

    /// <summary>Một âm lặp: id trùng id clip trong AudioLibrary, nguồn lặp và bộ lọc thông thấp của nó.</summary>
    [Serializable]
    public sealed class AudioLoopSlot
    {
        [Tooltip("Id clip trong AudioLibrary, ví dụ hum_loop.")]
        [SerializeField] private string id;
        [Tooltip("Nguồn phát lặp, nằm trên đối tượng con riêng.")]
        [SerializeField] private AudioSource source;
        [Tooltip("Bộ lọc thông thấp cùng đối tượng với nguồn; tắt khi không truyền tần số cắt.")]
        [SerializeField] private AudioLowPassFilter filter;

        public string Id => id;
        public AudioSource Source => source;
        public AudioLowPassFilter Filter => filter;

        public AudioLoopSlot() { }

        public AudioLoopSlot(string id, AudioSource source, AudioLowPassFilter filter)
        {
            this.id = id;
            this.source = source;
            this.filter = filter;
        }
    }
}
