using System;
using UnityEngine;

namespace GraphNode.Gameplay.View
{
    /// <summary>
    /// Kiểu của sóng tỏa ở chốt trống: một bộ cho lúc kéo node, một bộ cho lúc để yên lâu. Cùng một công thức vẽ, khác số.
    /// Thời gian của sóng là giây của đồng hồ phản hồi (kéo) hoặc giây kể từ lúc bắt đầu để yên (để yên).
    /// </summary>
    [Serializable]
    public sealed class PinWaveStyle
    {
        [Tooltip("Số vòng sóng mỗi giây")]
        [SerializeField] private float waveRate = 1f;
        [Tooltip("Lệch pha giữa các chốt (theo chỉ số chốt) để sóng không nổ cùng lúc")]
        [SerializeField] private float wavePhasePerPin = 0.16f;
        [Tooltip("Chu kỳ một vòng sóng, tính theo đơn vị pha (1 là một vòng trọn)")]
        [SerializeField] private float wavePeriod = 1f;
        [Tooltip("Bán kính vòng sóng lúc bắt đầu (pt)")]
        [SerializeField] private float radiusStart = 8.5f;
        [Tooltip("Vòng sóng nở thêm bao nhiêu bán kính tới lúc tan (pt)")]
        [SerializeField] private float radiusSpan = 24f;
        [Tooltip("Độ đậm lớn nhất của vòng sóng (mờ dần về 0)")]
        [SerializeField, Range(0f, 1f)] private float alphaMax = 0.78f;
        [Tooltip("Màu vòng sóng chính")]
        [SerializeField] private Color ringColor = new Color32(0xFF, 0xE7, 0xA8, 0xFF);
        [Tooltip("Nét vòng sóng chính (pt)")]
        [SerializeField] private float ringWidth = 2f;
        [Tooltip("Nét bóng mực mờ dưới vòng sóng chính (pt)")]
        [SerializeField] private float shadowWidth = 3.6f;
        [Tooltip("Độ đậm của bóng mực so với vòng sóng chính")]
        [SerializeField, Range(0f, 1f)] private float shadowAlpha = 0.16f;
        [Tooltip("Vòng sóng thứ hai (mảnh, màu tơ) chỉ hiện sau pha này")]
        [SerializeField, Range(0f, 1f)] private float echoStart = 0.38f;
        [Tooltip("Nét vòng sóng thứ hai (pt)")]
        [SerializeField] private float echoWidth = 1.6f;
        [Tooltip("Độ đậm lớn nhất của vòng sóng thứ hai")]
        [SerializeField, Range(0f, 1f)] private float echoAlpha = 0.5f;
        [Tooltip("Tốc độ nhịp thở của quầng sáng ở chốt (rad mỗi giây)")]
        [SerializeField] private float haloRate = 7.5f;
        [Tooltip("Lệch pha nhịp thở giữa các chốt (rad mỗi chốt)")]
        [SerializeField] private float haloPhasePerPin = 1f;
        [Tooltip("Bán kính quầng sáng khi xẹp (pt)")]
        [SerializeField] private float haloRadius = 10.5f;
        [Tooltip("Quầng sáng phồng thêm bao nhiêu khi thở (pt)")]
        [SerializeField] private float haloRadiusSwing = 3f;
        [Tooltip("Màu quầng sáng")]
        [SerializeField] private Color haloColor = new Color32(0xE8, 0xB8, 0x68, 0xFF);
        [Tooltip("Độ đậm quầng sáng khi xẹp")]
        [SerializeField, Range(0f, 1f)] private float haloAlphaBase = 0.28f;
        [Tooltip("Độ đậm quầng sáng cộng thêm khi phồng")]
        [SerializeField, Range(0f, 1f)] private float haloAlphaSwing = 0.18f;

        public float WaveRate => waveRate;
        public float WavePhasePerPin => wavePhasePerPin;
        public float WavePeriod => wavePeriod;
        public float RadiusStart => radiusStart;
        public float RadiusSpan => radiusSpan;
        public float AlphaMax => alphaMax;
        public Color RingColor => ringColor;
        public float RingWidth => ringWidth;
        public float ShadowWidth => shadowWidth;
        public float ShadowAlpha => shadowAlpha;
        public float EchoStart => echoStart;
        public float EchoWidth => echoWidth;
        public float EchoAlpha => echoAlpha;
        public float HaloRate => haloRate;
        public float HaloPhasePerPin => haloPhasePerPin;
        public float HaloRadius => haloRadius;
        public float HaloRadiusSwing => haloRadiusSwing;
        public Color HaloColor => haloColor;
        public float HaloAlphaBase => haloAlphaBase;
        public float HaloAlphaSwing => haloAlphaSwing;

        /// <summary>Số khi đang kéo node: sóng nhanh, một vòng mỗi chu kỳ.</summary>
        public static PinWaveStyle Drag() => new PinWaveStyle { waveRate = 1.8f };

        /// <summary>Số khi để yên lâu: sóng chậm hơn, chu kỳ 1,4, rộng và đậm hơn một chút.</summary>
        public static PinWaveStyle Idle() => new PinWaveStyle
        {
            waveRate = 0.85f, wavePhasePerPin = 0.18f, wavePeriod = 1.4f, radiusSpan = 26f, alphaMax = 0.82f,
            ringColor = new Color32(0xFF, 0xD2, 0x69, 0xFF), ringWidth = 2.2f, echoStart = 0.35f, echoAlpha = 0.55f,
            haloRate = 4.5f, haloPhasePerPin = 0.7f, haloRadius = 11f, haloRadiusSwing = 3.5f,
            haloColor = new Color32(0xD8, 0x98, 0x38, 0xFF), haloAlphaBase = 0.32f, haloAlphaSwing = 0.22f
        };
    }

    /// <summary>
    /// Mọi số trình bày của lớp phản hồi khớp (<see cref="FeedbackView"/>): màu, thời gian, nét vẽ (pt), độ đậm. Trước đây ghi
    /// cứng đầu file FeedbackView; mặc định giữ đúng số cũ (bản web chính, đã duyệt cảm giác). Giữ trên PuzzleView (prefab
    /// PuzzleBoard). Toạ độ và cỡ tính theo pt của khung vải 390 × 844.
    /// </summary>
    [Serializable]
    public sealed class FeedbackStyle
    {
        [Header("Màu")]
        [Tooltip("Vàng mật: vệt chỉ lóe, hào quang tơ, sóng trôi")]
        [SerializeField] private Color honey = new Color32(0xFF, 0xD2, 0x69, 0xFF);
        [Tooltip("Vàng mật đậm: cung đích nét đứt")]
        [SerializeField] private Color honeyDeep = new Color32(0xDF, 0xB1, 0x5B, 0xFF);
        [Tooltip("Màu bơ: mảng trăng khuyết giữa dây và cung đích")]
        [SerializeField] private Color butter = new Color32(0xFF, 0xF2, 0xCF, 0xFF);
        [Tooltip("Màu tơ: lõi hào quang quanh dây, vòng sóng thứ hai")]
        [SerializeField] private Color silk = new Color32(0xFF, 0xF8, 0xE8, 0xFF);
        [Tooltip("Trắng ấm: lõi vệt chỉ lóe và hạt kim cương ở đầu vệt")]
        [SerializeField] private Color spark = new Color32(0xFF, 0xFD, 0xF5, 0xFF);
        [Tooltip("Mực nhạt: bóng mờ dưới vòng sóng ở chốt")]
        [SerializeField] private Color inkSoft = new Color32(0x6B, 0x5B, 0x53, 0xFF);
        [Tooltip("Hồng đậm: nét đứt của gợi ý (booster)")]
        [SerializeField] private Color roseDeep = new Color32(0xD4, 0x83, 0x7C, 0xFF);
        [Tooltip("Vàng nghệ: vòng nhấp nháy ở đích của gợi ý (booster)")]
        [SerializeField] private Color mustard = new Color32(0xE9, 0xC4, 0x6A, 0xFF);

        [Header("Thời gian")]
        [Tooltip("Để yên quá ngần này giây thì chốt trống tỏa sóng nhắc (giây)")]
        [SerializeField] private float idleForPinWaves = 2.8f;
        [Tooltip("Để yên quá ngần này giây thì gợi ý uốn hiện đậm hết cỡ (giây)")]
        [SerializeField] private float idleForDeepHint = 1.8f;
        [Tooltip("Sau khi thả node, chờ ngần này giây mới hiện gợi ý uốn (giây)")]
        [SerializeField] private float hintAfterRelease = 0.25f;
        [Tooltip("Gợi ý uốn hiện dần trong ngần này giây")]
        [SerializeField] private float hintFadeIn = 0.4f;
        [Tooltip("Dây lệch đích từ mức này (bề rộng vải) mới gợi ý uốn, như hintEdges của bản web")]
        [SerializeField] private float hintMinError = 0.012f;
        [Tooltip("Vệt chỉ vàng lóe dọc dây kéo dài ngần này giây")]
        [SerializeField] private float zipSeconds = 0.32f;

        [Header("Sóng ở chốt trống")]
        [Tooltip("Sóng khi đang kéo node")]
        [SerializeField] private PinWaveStyle dragWave = PinWaveStyle.Drag();
        [Tooltip("Sóng khi để yên lâu")]
        [SerializeField] private PinWaveStyle idleWave = PinWaveStyle.Idle();

        [Header("Gợi ý uốn dây (khi dây còn lệch đích)")]
        [Tooltip("Độ đậm của gợi ý ở dây phải uốn tự do (1 là hết cỡ)")]
        [SerializeField, Range(0f, 1f)] private float emphasisFree = 1f;
        [Tooltip("Độ đậm của gợi ý ở các dây khác")]
        [SerializeField, Range(0f, 1f)] private float emphasisOther = 0.75f;
        [Tooltip("Độ sâu nhịp thở ngay sau khi thả, trước khi để yên đủ lâu")]
        [SerializeField, Range(0f, 1f)] private float depthBeforeIdle = 0.85f;
        [Tooltip("Tốc độ nhịp thở của gợi ý (rad mỗi giây)")]
        [SerializeField] private float breathRate = 3.2f;
        [Tooltip("Lệch pha nhịp thở giữa các gợi ý (rad mỗi dây)")]
        [SerializeField] private float breathPhasePerHint = 0.8f;
        [Tooltip("Mảng trăng khuyết: độ đậm khi xẹp")]
        [SerializeField, Range(0f, 1f)] private float gapAlphaBase = 0.28f;
        [Tooltip("Mảng trăng khuyết: độ đậm cộng thêm khi thở")]
        [SerializeField, Range(0f, 1f)] private float gapAlphaBreath = 0.22f;
        [Tooltip("Hào quang tơ ngoài: nét (pt)")]
        [SerializeField] private float glowWidth = 12f;
        [Tooltip("Hào quang tơ ngoài: độ đậm khi xẹp")]
        [SerializeField, Range(0f, 1f)] private float glowAlphaBase = 0.26f;
        [Tooltip("Hào quang tơ ngoài: độ đậm cộng thêm khi thở")]
        [SerializeField, Range(0f, 1f)] private float glowAlphaBreath = 0.18f;
        [Tooltip("Lõi hào quang tơ: nét (pt)")]
        [SerializeField] private float coreWidth = 6f;
        [Tooltip("Lõi hào quang tơ: độ đậm khi xẹp")]
        [SerializeField, Range(0f, 1f)] private float coreAlphaBase = 0.44f;
        [Tooltip("Lõi hào quang tơ: độ đậm cộng thêm khi thở")]
        [SerializeField, Range(0f, 1f)] private float coreAlphaBreath = 0.28f;
        [Tooltip("Sóng nét đứt trôi từ dây về cung đích: số vòng trôi mỗi giây")]
        [SerializeField] private float driftRate = 0.95f;
        [Tooltip("Lệch pha sóng trôi giữa các gợi ý")]
        [SerializeField] private float driftPhasePerHint = 0.35f;
        [Tooltip("Sóng trôi: nét (pt)")]
        [SerializeField] private float driftWidth = 2f;
        [Tooltip("Sóng trôi: độ dài một nét đứt (pt)")]
        [SerializeField] private float driftDash = 4f;
        [Tooltip("Sóng trôi: khoảng trống giữa hai nét đứt (pt)")]
        [SerializeField] private float driftGap = 4f;
        [Tooltip("Sóng trôi: độ đậm cơ bản")]
        [SerializeField, Range(0f, 1f)] private float driftAlphaBase = 0.68f;
        [Tooltip("Sóng trôi: độ đậm cộng thêm theo độ sâu")]
        [SerializeField, Range(0f, 1f)] private float driftAlphaDepth = 0.22f;
        [Tooltip("Cung đích nét đứt: nét (pt)")]
        [SerializeField] private float targetWidth = 2.2f;
        [Tooltip("Cung đích nét đứt: độ dài một nét đứt (pt)")]
        [SerializeField] private float targetDash = 4f;
        [Tooltip("Cung đích nét đứt: khoảng trống (pt)")]
        [SerializeField] private float targetGap = 4f;
        [Tooltip("Cung đích: độ đậm khi xẹp")]
        [SerializeField, Range(0f, 1f)] private float targetAlphaBase = 0.58f;
        [Tooltip("Cung đích: độ đậm cộng thêm khi thở")]
        [SerializeField, Range(0f, 1f)] private float targetAlphaBreath = 0.35f;
        [Tooltip("Nút cúc len giữa dây: tốc độ nhịp thở (rad mỗi giây)")]
        [SerializeField] private float beadRate = 3.5f;
        [Tooltip("Nút cúc len: lệch pha giữa các dây")]
        [SerializeField] private float beadPhasePerHint = 0.9f;
        [Tooltip("Nút cúc len: bán kính khi xẹp (pt)")]
        [SerializeField] private float beadRadius = 5.2f;
        [Tooltip("Nút cúc len: phồng thêm bao nhiêu khi thở (pt)")]
        [SerializeField] private float beadRadiusSwing = 0.8f;
        [Tooltip("Nút cúc len: cỡ ban đầu khi gợi ý mới bắt đầu hiện (tỉ lệ so với đủ cỡ)")]
        [SerializeField, Range(0f, 1f)] private float beadMinScale = 0.4f;

        [Header("Vệt chỉ vàng lóe khi dây khớp viền")]
        [Tooltip("Vệt lan ra hai đầu nhanh cỡ này (lần mỗi khoảng thời gian của vệt)")]
        [SerializeField] private float zipSpreadSpeed = 1.5f;
        [Tooltip("Vệt lan tới tối đa nửa chiều dài dây nhân hệ số này")]
        [SerializeField] private float zipReach = 0.55f;
        [Tooltip("Nét vầng sáng vàng lúc đầu (pt)")]
        [SerializeField] private float zipGlowWidth = 7.5f;
        [Tooltip("Vầng sáng thu thêm bao nhiêu nét (pt) theo thời gian")]
        [SerializeField] private float zipGlowWidthFade = 4f;
        [Tooltip("Độ đậm vầng sáng vàng")]
        [SerializeField, Range(0f, 1f)] private float zipGlowAlpha = 0.82f;
        [Tooltip("Nét lõi trắng lúc đầu (pt)")]
        [SerializeField] private float zipCoreWidth = 2.8f;
        [Tooltip("Lõi trắng thu thêm bao nhiêu nét (pt) theo thời gian")]
        [SerializeField] private float zipCoreWidthFade = 1.4f;
        [Tooltip("Độ đậm lõi trắng")]
        [SerializeField, Range(0f, 1f)] private float zipCoreAlpha = 0.98f;
        [Tooltip("Hạt kim cương ở hai đầu vệt tắt sau phần này của thời gian vệt")]
        [SerializeField, Range(0f, 1f)] private float zipGlintUntil = 0.75f;
        [Tooltip("Cỡ hạt kim cương ở hai đầu vệt (pt)")]
        [SerializeField] private float zipGlintSize = 4.2f;

        [Header("Gợi ý (booster)")]
        [Tooltip("Nét đứt hồng từ chỗ hiện tại tới đích: nét (pt)")]
        [SerializeField] private float hintDashWidth = 2f;
        [Tooltip("Nét đứt gợi ý: độ dài một nét (pt)")]
        [SerializeField] private float hintDashLength = 4f;
        [Tooltip("Nét đứt gợi ý: khoảng trống (pt)")]
        [SerializeField] private float hintDashGap = 5f;
        [Tooltip("Vòng ở đích: bán kính khi xẹp (pt)")]
        [SerializeField] private float hintRingRadius = 15f;
        [Tooltip("Vòng ở đích: phồng thêm bao nhiêu khi nhấp nháy (pt)")]
        [SerializeField] private float hintRingSwing = 4f;
        [Tooltip("Vòng ở đích: nét (pt)")]
        [SerializeField] private float hintRingWidth = 3f;
        [Tooltip("Vòng ở đích: tốc độ nhấp nháy (rad mỗi giây)")]
        [SerializeField] private float hintPulseRate = 8f;
        [Tooltip("Gợi ý mờ dần trong ngần này giây cuối")]
        [SerializeField] private float hintFadeOutSeconds = 0.5f;

        public Color Honey => honey;
        public Color HoneyDeep => honeyDeep;
        public Color Butter => butter;
        public Color Silk => silk;
        public Color Spark => spark;
        public Color InkSoft => inkSoft;
        public Color RoseDeep => roseDeep;
        public Color Mustard => mustard;
        public float IdleForPinWaves => idleForPinWaves;
        public float IdleForDeepHint => idleForDeepHint;
        public float HintAfterRelease => hintAfterRelease;
        public float HintFadeIn => hintFadeIn;
        public float HintMinError => hintMinError;
        public float ZipSeconds => zipSeconds;
        public PinWaveStyle DragWave => dragWave;
        public PinWaveStyle IdleWave => idleWave;
        public float EmphasisFree => emphasisFree;
        public float EmphasisOther => emphasisOther;
        public float DepthBeforeIdle => depthBeforeIdle;
        public float BreathRate => breathRate;
        public float BreathPhasePerHint => breathPhasePerHint;
        public float GapAlphaBase => gapAlphaBase;
        public float GapAlphaBreath => gapAlphaBreath;
        public float GlowWidth => glowWidth;
        public float GlowAlphaBase => glowAlphaBase;
        public float GlowAlphaBreath => glowAlphaBreath;
        public float CoreWidth => coreWidth;
        public float CoreAlphaBase => coreAlphaBase;
        public float CoreAlphaBreath => coreAlphaBreath;
        public float DriftRate => driftRate;
        public float DriftPhasePerHint => driftPhasePerHint;
        public float DriftWidth => driftWidth;
        public float DriftDash => driftDash;
        public float DriftGap => driftGap;
        public float DriftAlphaBase => driftAlphaBase;
        public float DriftAlphaDepth => driftAlphaDepth;
        public float TargetWidth => targetWidth;
        public float TargetDash => targetDash;
        public float TargetGap => targetGap;
        public float TargetAlphaBase => targetAlphaBase;
        public float TargetAlphaBreath => targetAlphaBreath;
        public float BeadRate => beadRate;
        public float BeadPhasePerHint => beadPhasePerHint;
        public float BeadRadius => beadRadius;
        public float BeadRadiusSwing => beadRadiusSwing;
        public float BeadMinScale => beadMinScale;
        public float ZipSpreadSpeed => zipSpreadSpeed;
        public float ZipReach => zipReach;
        public float ZipGlowWidth => zipGlowWidth;
        public float ZipGlowWidthFade => zipGlowWidthFade;
        public float ZipGlowAlpha => zipGlowAlpha;
        public float ZipCoreWidth => zipCoreWidth;
        public float ZipCoreWidthFade => zipCoreWidthFade;
        public float ZipCoreAlpha => zipCoreAlpha;
        public float ZipGlintUntil => zipGlintUntil;
        public float ZipGlintSize => zipGlintSize;
        public float HintDashWidth => hintDashWidth;
        public float HintDashLength => hintDashLength;
        public float HintDashGap => hintDashGap;
        public float HintRingRadius => hintRingRadius;
        public float HintRingSwing => hintRingSwing;
        public float HintRingWidth => hintRingWidth;
        public float HintPulseRate => hintPulseRate;
        public float HintFadeOutSeconds => hintFadeOutSeconds;
    }
}
