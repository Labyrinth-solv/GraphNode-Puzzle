using GraphNode.Core.Pins;
using GraphNode.Core.Scoring;

namespace GraphNode.Core.Session
{
    /// <summary>Thông số kim của màn gấp (số tạm của bản web chính, theo bề rộng vải).</summary>
    public readonly struct NeedleParams
    {
        /// <summary>Kim đi được trong [Min, Max], thu hẹp thêm theo vị trí node để bản soi gương còn trong khung.</summary>
        public readonly float Min, Max;
        public readonly float MagnetRadius;
        public readonly float MagnetPull;

        public NeedleParams(float min, float max, float magnetRadius, float magnetPull)
        {
            Min = min;
            Max = max;
            MagnetRadius = magnetRadius;
            MagnetPull = magnetPull;
        }

        public static readonly NeedleParams WebDemo = new NeedleParams(0.25f, 0.5f, 0.025f, 0.6f);
    }

    /// <summary>
    /// Giữ trạng thái sẵn sàng thắng qua cú trượt lúc nhấc tay: đã sẵn sàng liền ít nhất MinHoldSeconds và chỉ vừa mất
    /// trong GraceSeconds trước lúc thả thì thả vẫn tính ở chỗ lúc còn sẵn sàng. GraceSeconds 0 là tắt (như bản web).
    /// </summary>
    public readonly struct ReadyLatchParams
    {
        public readonly float MinHoldSeconds;
        public readonly float GraceSeconds;

        public ReadyLatchParams(float minHoldSeconds, float graceSeconds)
        {
            MinHoldSeconds = minHoldSeconds;
            GraceSeconds = graceSeconds;
        }

        public static readonly ReadyLatchParams Off = new ReadyLatchParams(0f, 0f);
    }

    /// <summary>
    /// Mọi thông số cân bằng mà phiên chơi cần, gom một chỗ. Data dựng từ ScriptableObject cấu hình; <see cref="WebDemo"/>
    /// là số của bản web chính để test.
    /// </summary>
    public sealed class PuzzleConfig
    {
        public BendPenaltyParams Penalty { get; set; } = BendPenaltyParams.WebDemo;
        public PinParams Pins { get; set; } = PinParams.WebDemo;
        public BendParams Bend { get; set; } = BendParams.WebDemo;
        public NeedleParams Needle { get; set; } = NeedleParams.WebDemo;
        public ReadyLatchParams ReadyLatch { get; set; } = ReadyLatchParams.Off;
        /// <summary>Node cách mép khung vải ít nhất ngần này.</summary>
        public float FabricMargin { get; set; } = 0.04f;
        /// <summary>Bản soi gương của node phải nằm trong khung vải: node thường không xa kim quá (Edge − kim).</summary>
        public float FabricEdge { get; set; } = 0.98f;
        /// <summary>Dây bắt đầu kéo đã lệch đích từ ngần này thì lần thả vào đích tính là khớp viền (hiệu ứng snap).</summary>
        public float EdgeWasOff { get; set; } = 0.012f;
        public bool IdleBendCue { get; set; } = true;
        /// <summary>Hiện hình mẫu (vùng tô, nét đứt) lúc chơi; tắt thì hình mẫu chỉ hiện lại khi thắng.</summary>
        public bool ShowBlueprint { get; set; } = true;
        /// <summary>Sóng nhắc ở chốt trống khi người chơi để yên.</summary>
        public bool IdlePinWaves { get; set; } = true;
        /// <summary>Gợi ý uốn (vầng sáng, cúc len) chỉ bật khi mọi chốt đã cắm theo đúng vòng nối.</summary>
        public bool CurveGuideNeedsPins { get; set; }
        public bool ChainedSnaps { get; set; } = true;
        public bool CanonicalizeOnEdgeRelease { get; set; }

        public static PuzzleConfig WebDemo => new PuzzleConfig();
    }
}
