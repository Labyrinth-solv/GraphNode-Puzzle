using System;
using System.Collections.Generic;
using GraphNode.Data.Configs;
using GraphNode.Foundation.Services;
using GraphNode.Foundation.Validation;
using GraphNode.UI.Common;
using GraphNode.Visuals.Shapes;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace GraphNode.Gameplay.Hud
{
    /// <summary>
    /// HUD màn chơi trên Canvas (prefab GameplayHud, tài liệu kiến trúc mục 5.13): thẻ Hình mẫu, hàng Bộ vải ghép (ô từ
    /// Slot.prefab), thanh khớp, nút Gợi ý (Booster.prefab). Bố cục, art và chữ nằm trong prefab, người dùng chỉnh trong
    /// Editor; lớp này chỉ đổ dữ liệu vào. Chữ lấy từ bảng chuỗi theo khóa.
    /// </summary>
    public sealed class HudView : MonoBehaviour
    {
        [Header("Chữ (khóa trong bảng chuỗi)")]
        [Tooltip("Nhãn tiêu đề thẻ Hình mẫu")]
        [SerializeField] private TMP_Text patternLabel;
        [Tooltip("Khóa chuỗi của nhãn Hình mẫu")]
        [SerializeField] private string patternKey = "hud.pattern";
        [Tooltip("Nhãn tiêu đề hàng Bộ vải ghép")]
        [SerializeField] private TMP_Text piecesLabel;
        [Tooltip("Khóa chuỗi của nhãn Bộ vải ghép")]
        [SerializeField] private string piecesKey = "hud.pieces";
        [Tooltip("Nhãn tiêu đề thanh Độ khớp")]
        [SerializeField] private TMP_Text matchLabel;
        [Tooltip("Khóa chuỗi của nhãn Độ khớp")]
        [SerializeField] private string matchKey = "hud.match";

        [Header("Hình mẫu")]
        [Tooltip("Hình mẫu thu nhỏ trên thẻ Hình mẫu")]
        [SerializeField] private UIShapeGraphic miniShape;
        [Tooltip("Độ đậm màu tô của hình mẫu nhỏ")]
        [SerializeField, Range(0f, 1f)] private float miniFillAlpha = 0.45f;

        [Header("Bộ vải ghép")]
        [Tooltip("Hàng chứa các ô mảnh (có HorizontalLayoutGroup)")]
        [SerializeField] private RectTransform slotRow;
        [Tooltip("Prefab một ô mảnh, instantiate theo số mảnh của sản phẩm")]
        [SerializeField] private GameObject slotPrefab;
        [Tooltip("Hình mảnh đã xong vẽ trong ô (UIShapeGraphic)")]
        [SerializeField] private UIShapeGraphic slotPiecePrefab;
        [Tooltip("Mảnh chiếm phần này của cạnh ô (bản web: 34 trên 46 pt)")]
        [SerializeField, Range(0.3f, 1f)] private float slotPieceFit = 0.74f;

        [Header("Thanh khớp")]
        [Tooltip("Vùng trong của thanh (phần đổ chạy trong bề rộng này)")]
        [SerializeField] private RectTransform barTrack;
        [Tooltip("Phần đổ chạy của thanh khớp")]
        [SerializeField] private RectTransform barFill;
        [Tooltip("Ảnh của phần đổ, để đổi màu theo mốc")]
        [SerializeField] private Image barFillImage;
        [Tooltip("Vạch mốc thấp trên thanh")]
        [SerializeField] private RectTransform markerLow;
        [Tooltip("Vạch mốc cao trên thanh")]
        [SerializeField] private RectTransform markerHigh;
        [Tooltip("Bề rộng tối thiểu của phần đổ (đơn vị Canvas) để đầu tròn không bị méo")]
        [SerializeField] private float barMinFill = 14f;
        [Tooltip("Màu phần đổ khi độ khớp dưới mốc thấp")]
        [SerializeField] private Color barFar = new Color32(0xEE, 0xB8, 0xB0, 0xFF);
        [Tooltip("Màu phần đổ khi độ khớp qua mốc thấp")]
        [SerializeField] private Color barMid = new Color32(0xD8, 0x8A, 0x74, 0xFF);
        [Tooltip("Màu phần đổ khi độ khớp qua mốc cao")]
        [SerializeField] private Color barNear = new Color32(0x5D, 0xB5, 0x82, 0xFF);
        [Tooltip("Thanh chạy tới giá trị mới nhanh cỡ này (lần mỗi giây; lớn là bám sát)")]
        [SerializeField] private float barFollowRate = 12f;
        [Tooltip("Lớp chớp trắng tắt dần nhanh cỡ này (lần mỗi giây; 3 là hết sau khoảng 1/3 giây)")]
        [SerializeField] private float flashDecayRate = 3f;
        [Tooltip("Lớp trắng phủ lên phần đổ, chớp khi vượt mốc hoặc vừa đạt ngưỡng")]
        [SerializeField] private Image barFlash;
        [Tooltip("Độ đậm lớp chớp trắng lúc sáng nhất")]
        [SerializeField, Range(0f, 1f)] private float barFlashAlpha = 0.6f;

        [Header("Gợi ý")]
        [Tooltip("Nút Gợi ý")]
        [SerializeField] private Button hintButton;
        [Tooltip("Số gợi ý còn lại")]
        [SerializeField] private TMP_Text hintCount;
        [Tooltip("Nhãn của nút Gợi ý")]
        [SerializeField] private TMP_Text hintLabel;
        [Tooltip("Khóa chuỗi của nhãn Gợi ý")]
        [SerializeField] private string hintKey = "booster.hint";
        [Tooltip("Độ mờ của nút Gợi ý khi hết gợi ý")]
        [SerializeField, Range(0f, 1f)] private float hintDisabledAlpha = 0.4f;
        [Tooltip("Nhóm alpha của nút Gợi ý")]
        [SerializeField] private CanvasGroup hintGroup;

        [Header("Header và popup")]
        [Tooltip("Header: pill số màn, nhãn độ khó, nút Cài đặt")]
        [SerializeField, Required] private LevelHeaderView header;
        [Tooltip("Bảng chọn màn mở từ pill")]
        [SerializeField, Required] private LevelMenuView levelMenu;
        [Tooltip("Panel Cài đặt mở từ nút bánh răng")]
        [SerializeField, Required] private GraphNode.UI.Popups.SettingsPanelView settingsPanel;

        public LevelHeaderView Header => header;
        public LevelMenuView LevelMenu => levelMenu;
        public GraphNode.UI.Popups.SettingsPanelView SettingsPanel => settingsPanel;

        private readonly List<RectTransform> _slots = new List<RectTransform>();
        // Canvas chuẩn 1170 × 2532 cho khung 390 × 844 pt
        private const float CanvasPerPt = 3f;
        private float _barValue;
        // mốc màu của thanh dùng chung công thức với âm báo vượt mốc ở PuzzleController
        private PlayFeelTuning _feel = new PlayFeelTuning();

        /// <summary>Người chơi bấm nút Gợi ý.</summary>
        public event Action HintPressed;

        private void Awake()
        {
            // Canvas Screen Space - Camera trong prefab không tham chiếu được camera của scene. Không xét renderMode:
            // khi chưa có camera Unity báo renderMode là Overlay, nên điều kiện cũ không bao giờ đúng và HUD chạy như Overlay
            // (toạ độ ô là pixel màn hình, mảnh bay ra ngoài khung hình)
            var canvas = GetComponentInParent<Canvas>();
            if (canvas != null && canvas.worldCamera == null) canvas.worldCamera = Camera.main;
            if (hintButton != null) hintButton.onClick.AddListener(() => HintPressed?.Invoke());
        }

        /// <param name="shape">Viền hình mẫu (y hướng lên) và tam giác hóa sẵn.</param>
        public void Bind(ILocalizer localizer, IReadOnlyList<Vector2> shape, IReadOnlyList<int> triangles, Color pieceColor, int pieceSlots,
            PlayFeelTuning feel = null)
        {
            if (feel != null) _feel = feel;
            // màn kế dựng trong cùng scene: thanh khớp bắt đầu lại từ trống
            _barValue = 0f;
            _flash = 0f;
            SetText(patternLabel, localizer, patternKey);
            SetText(piecesLabel, localizer, piecesKey);
            SetText(matchLabel, localizer, matchKey);
            SetText(hintLabel, localizer, hintKey);
            if (miniShape != null) miniShape.SetShape(shape, triangles, new Color(pieceColor.r, pieceColor.g, pieceColor.b, miniFillAlpha));

            // ô mảnh: phần tử lặp theo dữ liệu, instantiate từ prefab ô của người dùng
            foreach (var s in _slots) if (s != null) Destroy(s.gameObject);
            _slots.Clear();
            if (slotRow != null && slotPrefab != null)
            {
                // ô vuông theo chiều cao hàng: đổi cỡ ô bằng cách đổi chiều cao SlotRow trong prefab HUD
                float side = slotRow.rect.height;
                var layout = slotRow.GetComponent<UnityEngine.UI.HorizontalLayoutGroup>();
                float gap = layout != null ? layout.spacing : 0f;
                float padding = layout != null ? layout.padding.horizontal : 0f;
                // Giữ nguyên vị trí và khung hàng của Unity; chỉ thu ô khi số mảnh không còn vừa hàng.
                if (pieceSlots > 0) side = Mathf.Min(side, (slotRow.rect.width - padding - gap * (pieceSlots - 1)) / pieceSlots);
                side = Mathf.Max(1f, side);
                for (int i = 0; i < pieceSlots; i++)
                {
                    var slot = (RectTransform)Instantiate(slotPrefab, slotRow).transform;
                    slot.sizeDelta = new Vector2(side, side);
                    _slots.Add(slot);
                }
            }
        }

        /// <summary>
        /// Vẽ một mảnh đã xong vào ô của nó: hình viền lời giải, chuyển sắc ba tông của vải như lúc đổ màu và bay
        /// (<see cref="PieceTone"/>), nét viền của mảnh.
        /// </summary>
        public void ShowDonePiece(int slot, IReadOnlyList<Vector2> shape, IReadOnlyList<int> triangles, Color light, Color baseColor,
            Color dark, Color line)
        {
            if (slotPiecePrefab == null || slot < 0 || slot >= _slots.Count || _slots[slot] == null) return;
            var piece = Instantiate(slotPiecePrefab, _slots[slot]);
            var rt = piece.rectTransform;
            float inset = (1f - slotPieceFit) * 0.5f;
            rt.anchorMin = new Vector2(inset, inset);
            rt.anchorMax = new Vector2(1f - inset, 1f - inset);
            rt.offsetMin = rt.offsetMax = Vector2.zero;
            var bounds = PieceTone.BoundsSize(shape);
            var tone = PieceTone.CreateUiTexture(bounds.x, bounds.y, light, baseColor, dark, out var fillUv, out var lineUv);
            piece.SetShape(shape, triangles, Color.white, line);
            piece.SetFillTexture(tone, fillUv, lineUv, true);
            // viền thu cùng tỉ lệ với mảnh như lúc mảnh bay vào ô (hình tính theo khung vải 0–1, ô theo đơn vị Canvas)
            float side = _slots[slot].sizeDelta.x * slotPieceFit;
            float pieceCanvas = Mathf.Max(bounds.x, bounds.y) * Gameplay.View.FabricLayout.FabricSize * CanvasPerPt;
            piece.SetLineStyle(PieceTone.OutlineWidthPt * CanvasPerPt * side / Mathf.Max(1e-3f, pieceCanvas), 1f, 0f);
        }

        public void SetHints(int count)
        {
            if (hintCount != null) hintCount.text = count.ToString();
            if (hintButton != null) hintButton.interactable = count > 0;
            if (hintGroup != null) hintGroup.alpha = count > 0 ? 1f : hintDisabledAlpha;
        }

        /// <summary>Thanh khớp: độ khớp quy về thang 0,5…ngưỡng; màu theo hai mốc như bản web; chạy mượt tới giá trị mới.</summary>
        public void SetMatch(float score, float threshold, float dt)
        {
            if (barTrack == null || barFill == null) return;
            float target = BarValue(score, threshold);
            _barValue += (target - _barValue) * Mathf.Min(1f, dt * barFollowRate);
            float m1 = _feel.MilestoneLow(threshold), m2 = _feel.MilestoneHigh(threshold);
            if (barFillImage != null)
            {
                barFillImage.color = score >= m2 ? barNear : (score >= m1 ? barMid : barFar);
                barFillImage.enabled = _barValue * barTrack.rect.width > 1f;
            }
            float inner = barTrack.rect.width;
            barFill.sizeDelta = new Vector2(Mathf.Max(barMinFill, inner * _barValue), barFill.sizeDelta.y);
            _flash = Mathf.Max(0f, _flash - dt * flashDecayRate);
            if (barFlash != null)
            {
                barFlash.enabled = _flash > 0f && barFillImage != null && barFillImage.enabled;
                barFlash.rectTransform.sizeDelta = barFill.sizeDelta;
                barFlash.color = new Color(1f, 1f, 1f, barFlashAlpha * _flash);
            }
            if (markerLow != null) markerLow.anchoredPosition = new Vector2(inner * BarValue(m1, threshold), markerLow.anchoredPosition.y);
            if (markerHigh != null) markerHigh.anchoredPosition = new Vector2(inner * BarValue(m2, threshold), markerHigh.anchoredPosition.y);
        }

        /// <summary>Phần đổ chớp trắng rồi tắt trong khoảng 1/3 giây.</summary>
        public void Flash() => _flash = 1f;

        private float _flash;

        /// <summary>Thanh khớp dạng 0–1 đang hiển thị (sợi chỉ căng dần theo số này).</summary>
        public float BarDisplay => _barValue;

        /// <summary>Tâm và cỡ (đơn vị thế giới) của ô mảnh thứ i, để mảnh vừa cắt bay vào.</summary>
        public bool TryGetSlot(int index, out Vector3 worldCenter, out float worldSize)
        {
            worldCenter = default;
            worldSize = 0f;
            if (index < 0 || index >= _slots.Count || _slots[index] == null) return false;
            var corners = new Vector3[4];
            _slots[index].GetWorldCorners(corners);
            worldCenter = (corners[0] + corners[2]) * 0.5f;
            worldCenter.z = 0f;
            worldSize = Mathf.Min(corners[2].x - corners[0].x, corners[2].y - corners[0].y);
            return true;
        }

        private static float BarValue(float v, float thr) => Mathf.Clamp01((v - 0.5f) / (thr - 0.5f));

        private static void SetText(TMP_Text text, ILocalizer localizer, string key)
        {
            if (text != null && localizer != null && !string.IsNullOrEmpty(key)) text.text = localizer.Get(key);
        }
    }
}
