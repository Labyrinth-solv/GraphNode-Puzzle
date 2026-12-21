using System;
using GraphNode.Foundation.Validation;
using UnityEngine;
using UnityEngine.UI;

namespace GraphNode.UI.Common
{
    /// <summary>Nút vuông bật tắt có biểu tượng (Nhạc, Âm thanh, Rung): tắt thì đổi nền xám và hiện gạch chéo.</summary>
    [RequireComponent(typeof(Button))]
    public sealed class ToggleIconButton : MonoBehaviour
    {
        [Tooltip("Nút bấm của công tắc")]
        [SerializeField, Required] private Button button;
        [Tooltip("Ảnh nền đổi theo trạng thái")]
        [SerializeField, Required] private Image background;
        [Tooltip("Nền khi đang bật")]
        [SerializeField, Required] private Sprite onSprite;
        [Tooltip("Nền khi đang tắt")]
        [SerializeField, Required] private Sprite offSprite;
        [Tooltip("Biểu tượng chính (mờ đi khi tắt)")]
        [SerializeField, Required] private Image icon;
        [Tooltip("Gạch chéo hiện khi tắt")]
        [SerializeField, Required] private GameObject offSlash;
        [Tooltip("Độ đậm của biểu tượng khi tắt")]
        [SerializeField, Range(0f, 1f)] private float offIconAlpha = 0.55f;

        public bool IsOn { get; private set; } = true;

        public event Action Clicked;

        private void Awake()
        {
            if (button != null) button.onClick.AddListener(() => Clicked?.Invoke());
        }

        public void SetOn(bool on)
        {
            IsOn = on;
            if (background != null) background.sprite = on ? onSprite : offSprite;
            if (icon != null)
            {
                var c = icon.color;
                c.a = on ? 1f : offIconAlpha;
                icon.color = c;
            }
            if (offSlash != null) offSlash.SetActive(!on);
        }
    }
}
