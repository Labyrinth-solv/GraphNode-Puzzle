using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace GraphNode.UI.Common
{
    /// <summary>
    /// Xếp con từ trái sang phải, hết bề rộng thì xuống dòng (chip chọn màn như bản web). Bề rộng mỗi con lấy theo
    /// preferred width của nó; mọi hàng cao bằng nhau. Chiều cao nhóm theo số hàng để ContentSizeFitter và layout cha đọc.
    /// </summary>
    [AddComponentMenu("Layout/Flow Layout Group (GraphNode)")]
    public sealed class FlowLayoutGroup : LayoutGroup
    {
        [Tooltip("Khoảng cách ngang giữa hai con (đơn vị Canvas)")]
        [SerializeField] private float spacingX = 12f;
        [Tooltip("Khoảng cách giữa hai hàng (đơn vị Canvas)")]
        [SerializeField] private float spacingY = 12f;
        [Tooltip("Chiều cao mỗi hàng (đơn vị Canvas); 0 thì lấy preferred height lớn nhất của các con")]
        [SerializeField] private float rowHeight = 90f;

        private readonly List<float> _rowY = new List<float>();
        private float _contentHeight;

        public override void CalculateLayoutInputHorizontal()
        {
            base.CalculateLayoutInputHorizontal();
            float min = padding.horizontal;
            for (int i = 0; i < rectChildren.Count; i++) min = Mathf.Max(min, padding.horizontal + LayoutUtility.GetMinWidth(rectChildren[i]));
            SetLayoutInputForAxis(min, min, -1f, 0);
        }

        public override void CalculateLayoutInputVertical()
        {
            _contentHeight = Arrange(rectTransform.rect.width, false);
            float height = padding.vertical + _contentHeight;
            SetLayoutInputForAxis(height, height, -1f, 1);
        }

        public override void SetLayoutHorizontal() => Arrange(rectTransform.rect.width, true);

        public override void SetLayoutVertical() => Arrange(rectTransform.rect.width, true);

        /// <returns>Chiều cao các hàng (không gồm padding).</returns>
        private float Arrange(float width, bool apply)
        {
            float inner = Mathf.Max(0f, width - padding.horizontal);
            float row = RowHeight();
            float x = 0f, y = 0f;
            bool any = false;
            for (int i = 0; i < rectChildren.Count; i++)
            {
                var child = rectChildren[i];
                float w = Mathf.Min(inner, Mathf.Max(LayoutUtility.GetMinWidth(child), LayoutUtility.GetPreferredWidth(child)));
                if (any && x + w > inner + 0.01f) { x = 0f; y += row + spacingY; }
                if (apply)
                {
                    SetChildAlongAxis(child, 0, padding.left + x, w);
                    SetChildAlongAxis(child, 1, padding.top + y, row);
                }
                x += w + spacingX;
                any = true;
            }
            return any ? y + row : 0f;
        }

        private float RowHeight()
        {
            if (rowHeight > 0f) return rowHeight;
            float h = 0f;
            for (int i = 0; i < rectChildren.Count; i++) h = Mathf.Max(h, LayoutUtility.GetPreferredHeight(rectChildren[i]));
            return h;
        }
    }
}
