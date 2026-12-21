using GraphNode.Core.Geometry;
using UnityEngine;

namespace GraphNode.UI.Common
{
    /// <summary>Khung bố cục cố định đặt vào vùng an toàn hiện tại của màn hình (xem <see cref="FrameFit"/>).</summary>
    public static class SafeFrame
    {
        // Header (pill số màn, nút Cài đặt) bắt đầu ở y 16 cả trong bản build, nên dải nội dung tính từ y 8 (chừa 8 pt).
        // Camera và Canvas luôn dùng cùng một phép fit.
        private const float LayoutH = 844f, ContentBottom = 824f, ContentTop = 8f;
        private static readonly Float2 ContentMin = new Float2(0f, 1f - ContentBottom / LayoutH);
        private static readonly Float2 ContentMax = new Float2(1f, 1f - ContentTop / LayoutH);

        /// <summary>
        /// Vùng an toàn giả (điểm ảnh) thay cho Screen.safeArea, để test và xem trước tai thỏ trong Editor; null là dùng
        /// màn hình thật.
        /// </summary>
        public static Rect? Override { get; set; }

        /// <summary>Vùng an toàn đang dùng (điểm ảnh, gốc dưới trái).</summary>
        public static Rect Area => Override ?? Screen.safeArea;

        public static FrameFit Current(Vector2 frame)
        {
            var a = Area;
            // vài nền tảng trả vùng rỗng lúc khởi động hay khi chạy không màn hình: coi cả màn hình là an toàn
            if (a.width <= 0f || a.height <= 0f) a = new Rect(0f, 0f, Screen.width, Screen.height);
            return FrameFit.Fit(new Float2(frame.x, frame.y), ContentMin, ContentMax, new Float2(a.x, a.y), new Float2(a.width, a.height));
        }
    }
}
