using System;
using UnityEngine;
using UnityEngine.UI;
using GraphNode.Foundation.Validation;

namespace GraphNode.Meta.Sewing
{
    /// <summary>Các lớp đã bake từ nguồn web, đặt và cắt lớp sẵn trong prefab; không tạo hình bằng code lúc chơi.</summary>
    public sealed class ProductRevealView : MonoBehaviour
    {
        [Serializable] public sealed class Decoration
        {
            public Image image;
            public Sprite[] frames;
            public Vector2 point;
        }
        [Tooltip("Id sản phẩm mà lớp trình diễn này thuộc về")]
        [SerializeField] private string productId;
        [Tooltip("Mép trên của sản phẩm trong khung bố cục (pt), để đặt nhãn Hoàn thành")]
        [SerializeField] private float productTop;
        [Tooltip("Các món trang trí hiện lần lượt sau khi lộ hình")]
        [SerializeField, Required] private Decoration[] decorations;
        [Tooltip("Nhóm alpha của vệt bóng loáng")]
        [SerializeField, Required] private CanvasGroup sheen;
        [Tooltip("Ảnh phủ vệt bóng loáng (nhận bản sao material)")]
        [SerializeField, Required] private Image sheenImage;
        [Tooltip("Material mẫu của vệt bóng loáng")]
        [SerializeField, Required] private Material sheenTemplate;
        private Material _sheenMaterial;
        public string ProductId => productId;
        public float ProductTop => productTop;
        public int DecorationCount => decorations.Length;
        public Vector2 DecorationPoint(int index) => decorations[index].point;

        public void ResetView()
        {
            foreach (var d in decorations) d.image.gameObject.SetActive(false);
            sheen.alpha = 0;
            if (_sheenMaterial == null) { _sheenMaterial = new Material(sheenTemplate); sheenImage.material = _sheenMaterial; }
        }

        public void Render(float decorationTime, float interval, float popSeconds, float sheenProgress, bool reduced, Vector3 center, float layoutScale)
        {
            for (int i = 0; i < decorations.Length; i++)
            {
                var d = decorations[i];
                float age = decorationTime - i * interval;
                bool visible = decorationTime >= 0 && age >= 0;
                d.image.gameObject.SetActive(visible);
                if (!visible) continue;
                int frame = reduced ? d.frames.Length - 1 : Mathf.Clamp((int)(age / popSeconds * d.frames.Length), 0, d.frames.Length - 1);
                if (d.image.sprite != d.frames[frame]) d.image.sprite = d.frames[frame];
            }
            bool show = !reduced && sheenProgress >= 0 && sheenProgress < 1;
            sheen.alpha = show ? 1 : 0f;
            if (show)
            {
                _sheenMaterial.SetFloat(SheenProgress, sheenProgress);
                _sheenMaterial.SetVector(RevealCenter, center);
                _sheenMaterial.SetFloat(LayoutScale, layoutScale);
            }
        }

        private void OnDestroy()
        {
            if (_sheenMaterial == null) return;
            if (Application.isPlaying) Destroy(_sheenMaterial); else DestroyImmediate(_sheenMaterial);
        }
        private static readonly int SheenProgress = Shader.PropertyToID("_SheenProgress"), RevealCenter = Shader.PropertyToID("_RevealCenter"), LayoutScale = Shader.PropertyToID("_LayoutScale");
    }
}
