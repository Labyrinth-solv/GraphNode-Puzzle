namespace GraphNode.Core.Pins
{
    /// <summary>
    /// Thông số chốt và nam châm (đặc tả mục Chốt trên viền mẫu và Uốn cạnh; số của bản web chính, là số tạm). Đơn vị
    /// là bề rộng khung vải. Giá trị thật đọc từ cấu hình cân bằng ở Data.
    /// </summary>
    public readonly struct PinParams
    {
        /// <summary>Một bán kính duy nhất để coi node là đã cắm vào chốt (bộ đếm, điều kiện thắng, đích độ uốn).</summary>
        public readonly float OnRadius;
        /// <summary>Bán kính hút node đang kéo về chốt trống.</summary>
        public readonly float MagnetRadius;
        /// <summary>Lực hút tối đa (phần quãng tới chốt) khi node ở sát chốt; giảm tuyến tính về 0 ở mép vùng hút.</summary>
        public readonly float MagnetPull;
        /// <summary>Node mép gấp chỉ tính là đã cắm khi kim lệch trục lời giải không quá ngần này.</summary>
        public readonly float FoldLineTolerance;
        /// <summary>
        /// Đã lọt vào vùng hút của một chốt thì phải ra xa hơn ngần này mới thoát (độ trễ, không nhỏ hơn MagnetRadius):
        /// mép vùng hút không giật ra vào, và ngón tay trượt nhẹ lúc nhấc lên không làm mất chốt.
        /// </summary>
        public readonly float MagnetExitRadius;
        /// <summary>Thả tay cách một chốt trống dưới ngần này thì node cắm hẳn vào chốt, kể cả khi đã ra khỏi vùng hút.</summary>
        public readonly float ReleaseSnapRadius;
        /// <summary>Lực hút theo đường cong mềm (smoothstep, "dính" rõ ở gần chốt) thay cho đường thẳng của bản web.</summary>
        public readonly bool SoftPull;

        public PinParams(float onRadius, float magnetRadius, float magnetPull, float foldLineTolerance,
            float magnetExitRadius = -1f, float releaseSnapRadius = -1f, bool softPull = false)
        {
            OnRadius = onRadius;
            MagnetRadius = magnetRadius;
            MagnetPull = magnetPull;
            FoldLineTolerance = foldLineTolerance;
            // số âm là tắt: bằng bán kính hút như bản web
            MagnetExitRadius = magnetExitRadius < magnetRadius ? magnetRadius : magnetExitRadius;
            ReleaseSnapRadius = releaseSnapRadius < 0f ? magnetRadius : releaseSnapRadius;
            SoftPull = softPull;
        }

        public static readonly PinParams WebDemo = new PinParams(0.046f, 0.048f, 0.5f, 0.025f);
    }

    /// <summary>Đường cong lực hút dùng chung cho chốt, độ uốn: x là độ gần đích 0 (mép vùng) tới 1 (đúng đích).</summary>
    public static class MagnetCurve
    {
        public static float Weight(float closeness, bool soft)
        {
            float x = closeness < 0f ? 0f : (closeness > 1f ? 1f : closeness);
            return soft ? x * x * (3f - 2f * x) : x;
        }
    }

    /// <summary>Thông số hút độ uốn khi kéo dây (đặc tả mục Uốn cạnh; số tạm của bản web chính).</summary>
    public readonly struct BendParams
    {
        /// <summary>Độ uốn bị kẹp trong ±Limit.</summary>
        public readonly float Limit;
        /// <summary>Bán kính hút về đích độ uốn.</summary>
        public readonly float MagnetRadius;
        public readonly float MagnetPull;
        /// <summary>Không có đích (hoặc ngoài vùng hút): gần thẳng hơn ngần này thì bật về thẳng.</summary>
        public readonly float SnapStraight;
        /// <summary>Đích là cạnh thẳng: trong vùng hút và gần thẳng hơn ngần này thì bật về thẳng.</summary>
        public readonly float SnapStraightAtStraightTarget;
        /// <summary>Bù điểm bắt chỉ áp cho dây gần thẳng lúc bắt (|độ uốn| dưới ngưỡng này).</summary>
        public readonly float GrabBiasMaxBend;
        /// <summary>Quãng ngón tay trượt (bề rộng vải) trước khi bắt đầu bù, và quãng để bù hết.</summary>
        public readonly float GrabBiasStart, GrabBiasSpan;
        /// <summary>Đã vào vùng hút độ uốn thì phải lệch đích hơn ngần này mới thoát (độ trễ).</summary>
        public readonly float MagnetExitRadius;
        /// <summary>Thả tay khi độ uốn lệch đích dưới ngần này thì dây bật hẳn về đúng độ uốn mẫu.</summary>
        public readonly float ReleaseSnapRadius;
        /// <summary>Lực hút theo đường cong mềm thay cho đường thẳng.</summary>
        public readonly bool SoftPull;

        public BendParams(float limit, float magnetRadius, float magnetPull, float snapStraight, float snapStraightAtStraightTarget,
            float grabBiasMaxBend = 0.02f, float grabBiasStart = 8f / 362f, float grabBiasSpan = 24f / 362f,
            float magnetExitRadius = -1f, float releaseSnapRadius = -1f, bool softPull = false)
        {
            MagnetExitRadius = magnetExitRadius < magnetRadius ? magnetRadius : magnetExitRadius;
            ReleaseSnapRadius = releaseSnapRadius < 0f ? magnetRadius : releaseSnapRadius;
            SoftPull = softPull;
            Limit = limit;
            MagnetRadius = magnetRadius;
            MagnetPull = magnetPull;
            SnapStraight = snapStraight;
            SnapStraightAtStraightTarget = snapStraightAtStraightTarget;
            GrabBiasMaxBend = grabBiasMaxBend;
            GrabBiasStart = grabBiasStart;
            GrabBiasSpan = grabBiasSpan;
        }

        // bản web 2 đã duyệt (2026-11-12): kẹp ±0,35 cho cung võng sâu; bù điểm bắt 8–32 pt trên khung vải 362 pt
        public static readonly BendParams WebDemo = new BendParams(0.35f, 0.035f, 0.5f, 0.018f, 0.022f);
    }
}
