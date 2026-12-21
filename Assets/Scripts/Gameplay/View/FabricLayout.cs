using GraphNode.Core.Geometry;
using UnityEngine;

namespace GraphNode.Gameplay.View
{
    /// <summary>
    /// Bố cục màn chơi trong khung dọc 390×844 pt. Phương án A (2026-12-21): tấm vải vuông 380 pt đặt ở (5, 239), viền
    /// trắng 3 pt sát hàng thẻ (thẻ 386 pt ở (2, 236)); bản web cũ là 362 pt ở (14, 256). Luật tính theo bề rộng vải nên
    /// chỉ cỡ hiển thị đổi; số đo bằng pt (nâng node, vùng chạm) quy đổi theo <see cref="FabricSize"/>. Trong scene 1 unit = 1 pt, gốc ở tâm khung, trục y hướng lên; toạ độ vải (0–1, y hướng xuống như dữ liệu level)
    /// đổi ở đây, lõi không biết gì về Unity.
    /// </summary>
    public static class FabricLayout
    {
        public const float ScreenWidth = 390f;
        public const float ScreenHeight = 844f;
        public const float FabricX = 5f;
        public const float FabricY = 239f;
        public const float FabricSize = 380f;
        /// <summary>Viền trắng của thẻ vải (ảnh <c>fabric_card_wide</c>) quanh tấm vải, đo bằng pt.</summary>
        public const float CardBorder = 3f;

        /// <summary>Điểm theo pt của bố cục (gốc trên trái, y xuống) sang toạ độ scene.</summary>
        public static Vector3 LayoutToWorld(float x, float y) => new Vector3(x - ScreenWidth / 2f, ScreenHeight / 2f - y, 0f);

        public static Vector3 FabricToWorld(Float2 p) => LayoutToWorld(FabricX + p.X * FabricSize, FabricY + p.Y * FabricSize);

        public static Float2 WorldToFabric(Vector3 w) =>
            new Float2((w.x + ScreenWidth / 2f - FabricX) / FabricSize, (ScreenHeight / 2f - w.y - FabricY) / FabricSize);
    }
}
