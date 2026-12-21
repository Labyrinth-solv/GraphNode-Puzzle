using UnityEngine;
using GraphNode.Foundation.Validation;

namespace GraphNode.Gameplay.View
{
    /// <summary>
    /// Miếng vải vừa cắt (prefab Piece): bốn lớp mesh dựng sẵn renderer, material và thứ tự vẽ trong Editor (bóng, nền kem,
    /// lớp màu, viền mực). PieceView đổ hình của level vào các MeshFilter này.
    /// </summary>
    public sealed class PieceRig : MonoBehaviour
    {
        [Tooltip("Mesh bóng đổ dưới mảnh")]
        [SerializeField, Required] private MeshFilter shadow;
        [Tooltip("Mesh lớp kem lót")]
        [SerializeField, Required] private MeshFilter cream;
        [Tooltip("Mesh lớp màu vải (lộ dần từ dưới lên)")]
        [SerializeField, Required] private MeshFilter color;
        [Tooltip("Mesh viền mực")]
        [SerializeField, Required] private MeshFilter outline;

        public MeshFilter Shadow => shadow;
        public MeshFilter Cream => cream;
        public MeshFilter Color => color;
        public MeshFilter Outline => outline;
    }
}
