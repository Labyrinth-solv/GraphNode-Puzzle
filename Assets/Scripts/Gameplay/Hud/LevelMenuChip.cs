using System;
using GraphNode.Foundation.Validation;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace GraphNode.Gameplay.Hud
{
    /// <summary>Chip một màn trong bảng chọn màn: thường, đang chơi (viền đậm) hoặc khóa (mờ, có ổ khóa).</summary>
    public sealed class LevelMenuChip : MonoBehaviour
    {
        [Tooltip("Nút của chip")]
        [SerializeField, Required] private Button button;
        [Tooltip("Nền chip")]
        [SerializeField, Required] private Image background;
        [Tooltip("Tên màn")]
        [SerializeField, Required] private TMP_Text label;
        [Tooltip("Ổ khóa hiện khi màn chưa mở")]
        [SerializeField, Required] private GameObject lockIcon;
        [Tooltip("Nền chip thường")]
        [SerializeField, Required] private Sprite normalSprite;
        [Tooltip("Nền chip của màn đang chơi")]
        [SerializeField, Required] private Sprite currentSprite;
        [Tooltip("Nền chip màn chưa mở")]
        [SerializeField, Required] private Sprite lockedSprite;
        [Tooltip("Độ đậm chữ của chip khóa")]
        [SerializeField, Range(0f, 1f)] private float lockedTextAlpha = 0.45f;

        public event Action Clicked;

        private void Awake() => button.onClick.AddListener(() => Clicked?.Invoke());

        public void Show(LevelMenuItem item)
        {
            label.text = item.Label;
            label.fontStyle = item.IsSew ? FontStyles.Bold : FontStyles.Normal;
            var c = label.color;
            c.a = item.Locked ? lockedTextAlpha : 1f;
            label.color = c;
            lockIcon.SetActive(item.Locked);
            background.sprite = item.Locked ? lockedSprite : item.Current ? currentSprite : normalSprite;
            button.interactable = !item.Locked;
        }
    }
}
