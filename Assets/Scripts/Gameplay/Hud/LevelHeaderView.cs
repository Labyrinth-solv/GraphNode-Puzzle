using System;
using GraphNode.Core.Levels;
using GraphNode.Foundation.Validation;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace GraphNode.Gameplay.Hud
{
    /// <summary>
    /// Header màn chơi theo bản web: pill "Màn N" có mũi tên mở bảng chọn màn, nhãn độ khó, nút bánh răng mở Cài đặt và
    /// dấu loa tắt khi Âm thanh đang tắt. Bề rộng pill và nhãn do layout trong prefab tự co theo chữ.
    /// </summary>
    public sealed class LevelHeaderView : MonoBehaviour
    {
        [Tooltip("Pill số màn, bấm để mở bảng chọn màn")]
        [SerializeField, Required] private Button levelPill;
        [Tooltip("Chữ trên pill")]
        [SerializeField, Required] private TMP_Text levelLabel;
        [Tooltip("Nhãn độ khó cạnh pill")]
        [SerializeField, Required] private Image tierBadge;
        [Tooltip("Chữ của nhãn độ khó")]
        [SerializeField, Required] private TMP_Text tierLabel;
        [Tooltip("Ảnh nhãn theo độ khó: Dễ, Trung bình, Khó, Địa ngục")]
        [SerializeField] private Sprite[] tierSprites = new Sprite[4];
        [Tooltip("Nút bánh răng mở Cài đặt")]
        [SerializeField, Required] private Button settingsButton;
        [Tooltip("Dấu loa tắt cạnh bánh răng")]
        [SerializeField, Required] private GameObject mutedBadge;

        public event Action MenuClicked;
        public event Action SettingsClicked;

        private void Awake()
        {
            levelPill.onClick.AddListener(() => MenuClicked?.Invoke());
            settingsButton.onClick.AddListener(() => SettingsClicked?.Invoke());
        }

        public void SetLevel(string pillText, Difficulty tier, string tierText)
        {
            levelLabel.text = pillText;
            tierLabel.text = tierText;
            int index = (int)tier;
            if (tierSprites != null && index < tierSprites.Length && tierSprites[index] != null) tierBadge.sprite = tierSprites[index];
        }

        public void SetMuted(bool muted) => mutedBadge.SetActive(muted);
    }
}
