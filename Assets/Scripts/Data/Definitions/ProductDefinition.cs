using System;
using System.Collections.Generic;
using UnityEngine;

namespace GraphNode.Data.Definitions
{
    /// <summary>
    /// Sản phẩm khách đặt (đặc tả mục Đặt mảnh và hoàn thiện sản phẩm): các mảnh theo thứ tự chơi, chỗ và tỉ lệ của từng
    /// mảnh trên khung (người thiết kế đặt, pt bố cục 390 × 844), thứ tự vẽ từ sau ra trước và màu nền sân khấu lúc hoàn
    /// thiện. Viền mảnh tính sẵn từ level lúc nhập (bề rộng vải, trục y hướng xuống) để màn ghép không phải đọc lại level.
    /// </summary>
    [CreateAssetMenu(menuName = "GraphNode/Product", fileName = "Product")]
    public sealed class ProductDefinition : ScriptableObject
    {
        [Serializable]
        public sealed class Piece
        {
            public string levelId;
            [Tooltip("Góc trên trái khung vải của mảnh trên khung sản phẩm (pt)")]
            public Vector2 origin;
            [Tooltip("pt mỗi bề rộng vải")]
            public float scale = 250f;
            public FabricDefinition fabric;
            [Tooltip("Viền lời giải của mảnh (bề rộng vải, y xuống), sinh lại khi nhập")]
            public Vector2[] outline;
            public int[] triangles;
        }

        [Tooltip("Id sản phẩm, level và catalog trỏ tới bằng id này")]
        [SerializeField] private string id;
        [Tooltip("Các mảnh của sản phẩm: level, vị trí đặt, vải, viền")]
        [SerializeField] private List<Piece> pieces = new List<Piece>();
        [Tooltip("Id level từ mảnh nằm dưới cùng tới mảnh nằm trên cùng")]
        [SerializeField] private List<string> backToFront = new List<string>();
        [Tooltip("Màu nền sân khấu khi hoàn thiện sản phẩm")]
        [SerializeField] private Color stageColor = new Color32(0xF0, 0xCF, 0x83, 0xFF);

        public string Id => id;
        public IReadOnlyList<Piece> Pieces => pieces;
        public IReadOnlyList<string> BackToFront => backToFront;
        public Color StageColor => stageColor;
    }
}
