namespace GraphNode.Core.Geometry
{
    /// <summary>
    /// Đặt khung bố cục cố định (390 × 844 pt) lên màn hình sao cho phần có nội dung của khung nằm trọn trong vùng an
    /// toàn, với tỉ lệ lớn nhất có thể. Lề trống của khung (dải trên chừa cho thanh trạng thái, dải dưới) được lấn vào
    /// tai thỏ hay thanh home, nên khung chỉ thu khi nội dung thật sự không vừa. Camera bàn chơi và Canvas cùng dùng một
    /// kết quả nên vải, HUD và màn may luôn khớp nhau.
    /// </summary>
    public readonly struct FrameFit
    {
        /// <summary>Số điểm ảnh ứng với một đơn vị của khung.</summary>
        public readonly float Scale;

        /// <summary>Tâm khung theo điểm ảnh màn hình (gốc dưới trái như Screen.safeArea).</summary>
        public readonly Float2 Center;

        public FrameFit(float scale, Float2 center)
        {
            Scale = scale;
            Center = center;
        }

        /// <summary>Cả khung là nội dung.</summary>
        public static FrameFit Fit(Float2 frame, Float2 safeMin, Float2 safeSize) =>
            Fit(frame, new Float2(0f, 0f), new Float2(1f, 1f), safeMin, safeSize);

        /// <param name="frame">Cỡ khung theo đơn vị của nó.</param>
        /// <param name="contentMin">Góc dưới trái vùng nội dung, theo phần của khung (0–1, y hướng lên).</param>
        /// <param name="contentMax">Góc trên phải vùng nội dung, theo phần của khung.</param>
        /// <param name="safeMin">Góc dưới trái vùng an toàn, điểm ảnh.</param>
        /// <param name="safeSize">Cỡ vùng an toàn, điểm ảnh.</param>
        public static FrameFit Fit(Float2 frame, Float2 contentMin, Float2 contentMax, Float2 safeMin, Float2 safeSize)
        {
            var safeCenter = safeMin + safeSize * 0.5f;
            float cw = (contentMax.X - contentMin.X) * frame.X, ch = (contentMax.Y - contentMin.Y) * frame.Y;
            // khung hay vùng rỗng (cửa sổ thu nhỏ, lúc khởi động) thì giữ tỉ lệ 1 để không chia cho 0 ở nơi dùng
            if (cw <= 0f || ch <= 0f || safeSize.X <= 0f || safeSize.Y <= 0f) return new FrameFit(1f, safeCenter);
            float sx = safeSize.X / cw, sy = safeSize.Y / ch;
            float s = sx < sy ? sx : sy;
            // tâm nội dung trùng tâm vùng an toàn; tâm khung lệch theo độ lệch của tâm nội dung so với tâm khung
            var contentCenter = new Float2(((contentMin.X + contentMax.X) * 0.5f - 0.5f) * frame.X,
                ((contentMin.Y + contentMax.Y) * 0.5f - 0.5f) * frame.Y);
            return new FrameFit(s, safeCenter - contentCenter * s);
        }
    }
}
