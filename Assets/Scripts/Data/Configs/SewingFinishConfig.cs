using System;
using GraphNode.Core.Sewing;
using UnityEngine;

namespace GraphNode.Data.Configs
{
    /// <summary>
    /// Thông số chuỗi hoàn thiện sản phẩm ở màn may (bàn ép → lộ hình → trang trí). Mặc định là số của web-v2; chỉnh ở
    /// Inspector. Đường cong chuyển động là <see cref="AnimationCurve"/> (trục ngang 0–1 là tiến độ của bước, trục dọc
    /// 0–1 là mức chuyển động), mặc định lấy mẫu từ hàm ease của web-v2 nên hình không đổi so với bản viết tay.
    /// Bố cục (kích thước, vị trí) nằm trên component của prefab, không nằm ở đây.
    /// </summary>
    [CreateAssetMenu(menuName = "GraphNode/Config/Sewing Finish", fileName = "SewingFinishConfig")]
    public sealed class SewingFinishConfig : ScriptableObject
    {
        [Header("Thời gian từ web-v2 (giây)")]
        [Tooltip("Thời gian bàn ép hạ xuống, giữ yên, nhấc lên, lộ hình (giây)")]
        [SerializeField] private float down = 0.2f, hold = 0.1f, lift = 0.3f, reveal = 0.6f;
        [Tooltip("Khoảng cách giữa hai món trang trí hiện ra, thời gian đuôi và thời gian nảy mỗi món (giây)")]
        [SerializeField] private float decorInterval = 0.24f, decorTail = 0.4f, decorPop = 0.3f;
        [Tooltip("Nhãn Hoàn thành nảy, vòng sáng hiện, chớp sáng và vệt bóng loáng (giây)")]
        [SerializeField] private float labelPop = 0.35f, ringAppear = 0.25f, flashSeconds = 0.18f, sheenSeconds = 0.5f;
        [Tooltip("Sóng tỏa lúc nhấc bàn ép: thời lượng nở, và quãng mờ dần ở cuối")]
        [SerializeField] private float waveSeconds = 0.55f, waveFadeSeconds = 0.4f;

        [Header("Bàn ép")]
        [Tooltip("Bàn ép to bao nhiêu lần lúc bắt đầu hạ, và lúc nhấc hết")]
        [SerializeField] private float downScale = 1.35f, liftScale = 1.4f;
        [Tooltip("Bàn ép nén lại bao nhiêu (phần cỡ) lúc dập")]
        [SerializeField] private float compression = 0.03f;
        [Tooltip("Độ đậm của bàn ép lúc bắt đầu hạ")]
        [SerializeField, Range(0f, 1f)] private float plateStartAlpha = 0.3f;
        [Tooltip("Bóng bàn ép: to bao nhiêu lần khi ở xa và khi chạm vải")]
        [SerializeField] private float shadowScaleFar = 1.12f, shadowScaleNear = 1.01f;
        [Tooltip("Độ đậm lớn nhất của bóng bàn ép")]
        [SerializeField, Range(0f, 1f)] private float shadowMaxAlpha = 0.24f;
        [Tooltip("Bóng tụt xuống ngần này pt khi bàn ép ở xa")]
        [SerializeField] private float shadowDropPt = 14f;
        [Tooltip("Độ sáng lớn nhất của chớp sáng lúc dập")]
        [SerializeField, Range(0f, 1f)] private float flashPeak = 0.6f;

        [Header("Rung khung khi dập")]
        [Tooltip("Thời gian rung khung khi dập (giây)")]
        [SerializeField] private float shakeSeconds = 0.2f;
        [Tooltip("Biên độ lúc đầu (pt), giảm tuyến tính về 0 hết thời gian rung")]
        [SerializeField] private float shakeAmplitudePt = 3f;
        [Tooltip("Tần số góc theo trục ngang và dọc (rad/s); hai số khác nhau để rung không theo một đường thẳng")]
        [SerializeField] private float shakeFrequencyX = 90f, shakeFrequencyY = 77f;

        [Header("Lộ hình")]
        [Tooltip("Viền sáng mờ dần nhanh hơn vòng lộ bao nhiêu lần")]
        [SerializeField] private float rimFadeGain = 1.4f;
        [Tooltip("Độ sáng lớn nhất của quầng sáng khi lộ hình")]
        [SerializeField, Range(0f, 1f)] private float glowPeak = 0.55f;

        [Header("Đường cong chuyển động (0–1)")]
        [Tooltip("Đường cong chuyển động của bàn ép khi hạ")]
        [SerializeField] private AnimationCurve pressDownCurve = Sampled(u => u * u);
        [Tooltip("Đường cong chuyển động của bàn ép khi nhấc")]
        [SerializeField] private AnimationCurve liftCurve = Sampled(u => 1f - Mathf.Pow(1f - u, 3f));
        [Tooltip("Đường cong chuyển động của vòng lộ hình")]
        [SerializeField] private AnimationCurve revealCurve = Sampled(u => u < 0.5f ? 2f * u * u : 1f - Mathf.Pow(-2f * u + 2f, 2f) / 2f);
        [Tooltip("Đường cong chuyển động của sóng tỏa lúc nhấc bàn ép")]
        [SerializeField] private AnimationCurve waveCurve = Sampled(u => 1f - Mathf.Pow(1f - u, 3f));
        [Tooltip("Nhãn Hoàn thành nảy vượt rồi về (ease back)")]
        [SerializeField] private AnimationCurve labelCurve = Sampled(EaseBack);

        [Header("Hạt và rung máy")]
        [Tooltip("Số hạt lấp lánh khi lộ hình, mỗi món trang trí, và số vòng sáng mỗi món")]
        [SerializeField] private int revealSparkles = 18, decorSparkles = 6, decorRings = 1;
        [Tooltip("Nhịp rung (ms, rung/nghỉ/rung) khi dập, khi lộ hình, mỗi món trang trí")]
        [SerializeField] private int[] hitVibration = { 40 }, revealVibration = { 12, 20, 12 }, decorVibration = { 8 };

        [Header("Viền gợi ý chỗ đặt mảnh (drawSlotHint của web-v2)")]
        [Tooltip("Nét đứt màu mực: dày, vạch, khoảng trống (pt)")]
        [SerializeField] private float hintLineWidthPt = 2.2f, hintDashPt = 7f, hintGapPt = 6f;
        [Tooltip("Vạch chạy vòng theo đường viền, pt mỗi giây")]
        [SerializeField] private float hintMarchPtPerSecond = 12f;
        [Tooltip("Độ đậm nét đứt màu mực của viền gợi ý")]
        [SerializeField, Range(0f, 1f)] private float hintInkAlpha = 0.65f;
        [Tooltip("Viền sáng trắng liền dưới nét đứt (pt) và độ đậm")]
        [SerializeField] private float hintHaloWidthPt = 5f;
        [Tooltip("Độ đậm viền sáng trắng dưới nét đứt gợi ý")]
        [SerializeField, Range(0f, 1f)] private float hintHaloAlpha = 0.85f;
        [Tooltip("Nhịp thở: độ đậm = tâm + biên độ × sin(tần số × t), tần số theo rad/s")]
        [SerializeField] private float hintPulseCenter = 0.75f, hintPulseAmplitude = 0.25f, hintPulseFrequency = 4f;

        [Header("Truy cập")]
        [Tooltip("Giảm chuyển động (không vạch chạy vòng, không chớp, không bóng loáng)")]
        [SerializeField] private bool reducedMotion;

        public FinishTiming Timing => new FinishTiming(down, hold, lift, reveal, decorInterval, decorTail);
        public float DecorPop => decorPop;
        public float LabelPop => labelPop;
        public float RingAppear => ringAppear;
        public float FlashSeconds => flashSeconds;
        public float SheenSeconds => sheenSeconds;
        public float WaveSeconds => waveSeconds;
        public float WaveFadeSeconds => waveFadeSeconds;
        public float DownScale => downScale;
        public float LiftScale => liftScale;
        public float Compression => compression;
        public float PlateStartAlpha => plateStartAlpha;
        public float ShadowScaleFar => shadowScaleFar;
        public float ShadowScaleNear => shadowScaleNear;
        public float ShadowMaxAlpha => shadowMaxAlpha;
        public float ShadowDropPt => shadowDropPt;
        public float FlashPeak => flashPeak;
        public float ShakeSeconds => shakeSeconds;
        public float ShakeAmplitudePt => shakeAmplitudePt;
        public float ShakeFrequencyX => shakeFrequencyX;
        public float ShakeFrequencyY => shakeFrequencyY;
        public float RimFadeGain => rimFadeGain;
        public float GlowPeak => glowPeak;
        public AnimationCurve PressDownCurve => pressDownCurve;
        public AnimationCurve LiftCurve => liftCurve;
        public AnimationCurve RevealCurve => revealCurve;
        public AnimationCurve WaveCurve => waveCurve;
        public AnimationCurve LabelCurve => labelCurve;
        public int RevealSparkles => revealSparkles;
        public int DecorSparkles => decorSparkles;
        public int DecorRings => decorRings;
        public int[] HitVibration => hitVibration;
        public int[] RevealVibration => revealVibration;
        public int[] DecorVibration => decorVibration;
        public bool ReducedMotion => reducedMotion;
        public float HintLineWidthPt => hintLineWidthPt;
        public float HintDashPt => hintDashPt;
        public float HintGapPt => hintGapPt;
        public float HintMarchPtPerSecond => hintMarchPtPerSecond;
        public float HintInkAlpha => hintInkAlpha;
        public float HintHaloWidthPt => hintHaloWidthPt;
        public float HintHaloAlpha => hintHaloAlpha;

        /// <summary>Hệ số độ đậm của viền gợi ý ở thời điểm t (giây); giảm chuyển động thì đứng ở mức tâm.</summary>
        public float HintPulse(float t) => reducedMotion ? hintPulseCenter : hintPulseCenter + hintPulseAmplitude * Mathf.Sin(t * hintPulseFrequency);

        private static float EaseBack(float t)
        {
            const float c = 1.70158f;
            return 1f + (c + 1f) * Mathf.Pow(t - 1f, 3f) + c * Mathf.Pow(t - 1f, 2f);
        }

        /// <summary>
        /// Đường cong lấy mẫu từ một hàm ease, tiếp tuyến tính bằng sai phân để nội suy bám sát hàm gốc (lệch dưới 0,1%).
        /// Chỉ dùng làm giá trị mặc định; sau đó đường cong là dữ liệu của asset.
        /// </summary>
        public static AnimationCurve Sampled(Func<float, float> f, int keys = 25)
        {
            var frames = new Keyframe[keys];
            const float h = 1e-3f;
            for (int i = 0; i < keys; i++)
            {
                float t = i / (keys - 1f);
                float a = Mathf.Max(0f, t - h), b = Mathf.Min(1f, t + h);
                float slope = (f(b) - f(a)) / (b - a);
                frames[i] = new Keyframe(t, f(t), slope, slope);
            }
            return new AnimationCurve(frames);
        }
    }
}
