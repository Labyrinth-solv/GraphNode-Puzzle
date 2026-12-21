using System;
using System.Collections.Generic;
using GraphNode.Core.Levels;
using GraphNode.Foundation.Validation;
using GraphNode.UI.Popups;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace GraphNode.Gameplay.Hud
{
    /// <summary>
    /// Bảng chọn màn thả xuống dưới pill (bố cục bản web): mỗi sản phẩm một nhóm có tiêu đề màu theo độ khó, chip mảnh
    /// xếp tự xuống dòng, chip "Ghép thành phẩm" cuối nhóm. Nhóm và chip instantiate từ mẫu trong prefab một lần, các lần
    /// mở sau chỉ cập nhật trạng thái.
    /// </summary>
    public sealed class LevelMenuView : PopupView
    {
        [Header("Nội dung")]
        [Tooltip("Cuộn danh sách khi dài hơn màn hình")]
        [SerializeField, Required] private ScrollRect scroll;
        [Tooltip("Gốc chứa các nhóm (có VerticalLayoutGroup)")]
        [SerializeField, Required] private RectTransform sectionsRoot;
        [Tooltip("Mẫu tiêu đề nhóm (ẩn trong prefab)")]
        [SerializeField, Required] private TMP_Text sectionTitleTemplate;
        [Tooltip("Mẫu hàng chip của một nhóm (FlowLayoutGroup, ẩn trong prefab)")]
        [SerializeField, Required] private RectTransform chipRowTemplate;
        [Tooltip("Mẫu một chip (ẩn trong prefab)")]
        [SerializeField, Required] private LevelMenuChip chipTemplate;
        [Tooltip("Màu tiêu đề nhóm theo độ khó: Dễ, Trung bình, Khó, Địa ngục (bản web TIER_STYLE.menu)")]
        [SerializeField] private Color[] tierTitleColors =
        {
            new Color32(0x41, 0x7D, 0x50, 0xFF), new Color32(0x46, 0x69, 0x88, 0xFF),
            new Color32(0xC2, 0x64, 0x18, 0xFF), new Color32(0xB8, 0x32, 0x26, 0xFF),
        };

        private readonly List<TMP_Text> _titles = new List<TMP_Text>();
        private readonly List<List<LevelMenuChip>> _chips = new List<List<LevelMenuChip>>();
        private List<LevelMenuSection> _sections;

        /// <summary>Bấm một chip đang mở.</summary>
        public event Action<LevelMenuItem> ItemClicked;

        protected override void Awake()
        {
            base.Awake();
            sectionTitleTemplate.gameObject.SetActive(false);
            chipRowTemplate.gameObject.SetActive(false);
            chipTemplate.gameObject.SetActive(false);
        }

        /// <summary>Hiện nội dung mới; lần đầu dựng các nhóm, các lần sau cập nhật nếu cùng cấu trúc.</summary>
        public void Show(List<LevelMenuSection> sections)
        {
            _sections = sections;
            if (!SameShape(sections)) Rebuild(sections);
            for (int s = 0; s < sections.Count; s++)
            {
                var section = sections[s];
                _titles[s].text = section.Title;
                int tier = (int)section.Tier;
                if (tierTitleColors != null && tier < tierTitleColors.Length) _titles[s].color = TextColor(tierTitleColors[tier]);
                for (int i = 0; i < section.Items.Count; i++) _chips[s][i].Show(section.Items[i]);
            }
            Show();
            ScrollToCurrent();
        }

        private bool SameShape(List<LevelMenuSection> sections)
        {
            if (_titles.Count != sections.Count) return false;
            for (int s = 0; s < sections.Count; s++)
                if (_chips[s].Count != sections[s].Items.Count) return false;
            return true;
        }

        private void Rebuild(List<LevelMenuSection> sections)
        {
            for (int i = sectionsRoot.childCount - 1; i >= 0; i--)
            {
                var child = sectionsRoot.GetChild(i);
                if (child != sectionTitleTemplate.transform && child != chipRowTemplate.transform) Destroy(child.gameObject);
            }
            _titles.Clear();
            _chips.Clear();
            for (int s = 0; s < sections.Count; s++)
            {
                var title = Instantiate(sectionTitleTemplate, sectionsRoot);
                title.gameObject.SetActive(true);
                _titles.Add(title);
                var row = Instantiate(chipRowTemplate, sectionsRoot);
                row.gameObject.SetActive(true);
                var chips = new List<LevelMenuChip>();
                for (int i = 0; i < sections[s].Items.Count; i++)
                {
                    var chip = Instantiate(chipTemplate, row);
                    chip.gameObject.SetActive(true);
                    int sectionIndex = s, itemIndex = i;
                    chip.Clicked += () => OnChip(sectionIndex, itemIndex);
                    chips.Add(chip);
                }
                _chips.Add(chips);
            }
        }

        private void OnChip(int section, int item)
        {
            if (_sections == null || section >= _sections.Count || item >= _sections[section].Items.Count) return;
            var entry = _sections[section].Items[item];
            if (!entry.Locked) ItemClicked?.Invoke(entry);
        }

        // đưa chip đang chơi vào giữa khung nhìn khi mở
        private void ScrollToCurrent()
        {
            Canvas.ForceUpdateCanvases();
            var content = scroll.content;
            var viewport = scroll.viewport != null ? scroll.viewport : (RectTransform)scroll.transform;
            float overflow = content.rect.height - viewport.rect.height;
            if (overflow <= 0f) { scroll.verticalNormalizedPosition = 1f; return; }
            for (int s = 0; s < _chips.Count; s++)
            for (int i = 0; i < _chips[s].Count; i++)
            {
                if (!_sections[s].Items[i].Current) continue;
                var chip = (RectTransform)_chips[s][i].transform;
                float y = -content.InverseTransformPoint(chip.TransformPoint(chip.rect.center)).y;
                float top = Mathf.Clamp(y - viewport.rect.height * 0.5f, 0f, overflow);
                scroll.verticalNormalizedPosition = 1f - top / overflow;
                return;
            }
            scroll.verticalNormalizedPosition = 1f;
        }

        // HUD bật vertexColorAlwaysGammaSpace; TMP cần màu tuyến tính để không bị bạc chữ trong project Linear
        private static Color TextColor(Color color) => QualitySettings.activeColorSpace == ColorSpace.Linear ? color.linear : color;
    }
}
