using System;
using UnityEngine;

namespace GraphNode.Gameplay.View
{
    /// <summary>
    /// Số trình bày của miếng vải vừa cắt trong chuỗi thắng (<see cref="PieceView"/>): màu bóng và lớp kem, độ nhấc, cung bay
    /// về ô, độ lắc, vệt sáng ở mép loang. Trước đây ghi cứng trong PieceView và PuzzleView; mặc định giữ đúng số cũ. Giữ trên
    /// PuzzleView (prefab PuzzleBoard). Khoảng cách theo pt của khung vải 390 × 844.
    /// </summary>
    [Serializable]
    public sealed class PieceStyle
    {
        [Header("Màu")]
        [Tooltip("Bóng đổ dưới miếng vải khi nhấc lên")]
        [SerializeField] private Color shadowColor = new Color(0.29f, 0.23f, 0.21f, 0.18f);
        [Tooltip("Lớp kem lót dưới màu vải (lộ ra ở phần chưa loang)")]
        [SerializeField] private Color creamColor = new Color32(0xFF, 0xF7, 0xE8, 0xFF);
        [Tooltip("Vệt sáng ở mép màu đang loang: pha về trắng bao nhiêu (0 là không sáng)")]
        [SerializeField, Range(0f, 1f)] private float rimBrighten = 0.55f;
        [Tooltip("Bề dày vệt sáng ở mép loang (số hàng điểm ảnh của texture 128)")]
        [SerializeField] private int rimRows = 2;

        [Header("Lỗ để lại trên vải")]
        [Tooltip("Nét viền chỉ đứt quanh lỗ (pt)")]
        [SerializeField] private float holeDashWidth = 1.6f;
        [Tooltip("Độ dài một nét đứt quanh lỗ (pt)")]
        [SerializeField] private float holeDashLength = 5f;
        [Tooltip("Khoảng trống giữa hai nét đứt quanh lỗ (pt)")]
        [SerializeField] private float holeDashGap = 4f;

        [Header("Nhấc và lắc")]
        [Tooltip("Miếng vải nhấc lên bao nhiêu khi nhấc đủ (pt)")]
        [SerializeField] private float liftHeight = 12f;
        [Tooltip("Miếng vải phóng to thêm bao nhiêu khi nhấc đủ (0,04 là to thêm 4%)")]
        [SerializeField] private float liftScale = 0.04f;
        [Tooltip("Biên độ lắc nhẹ khi nhấc (radian)")]
        [SerializeField] private float swayAmplitude = 0.022f;
        [Tooltip("Tốc độ lắc (rad mỗi giây)")]
        [SerializeField] private float swayRate = 4.5f;

        [Header("Bay về ô Bộ vải ghép")]
        [Tooltip("Cung vồng lúc bay cao nhất so với đường thẳng (pt)")]
        [SerializeField] private float flyArcHeight = 70f;
        [Tooltip("Miếng vải thu về phần này của cạnh ô khi tới nơi (bản web: 34 trên 46 pt)")]
        [SerializeField, Range(0.3f, 1f)] private float flySlotFit = 0.74f;
        [Tooltip("Bóng đổ tắt sau phần này của chuyến bay (0–1)")]
        [SerializeField, Range(0f, 1f)] private float shadowHideAt = 0.8f;
        [Tooltip("Thứ tự vẽ cộng thêm khi bay về ô, để nằm trên HUD Canvas")]
        [SerializeField] private int aboveHudOrder = 40;

        public Color ShadowColor => shadowColor;
        public Color CreamColor => creamColor;
        public float RimBrighten => rimBrighten;
        public int RimRows => rimRows;
        public float HoleDashWidth => holeDashWidth;
        public float HoleDashLength => holeDashLength;
        public float HoleDashGap => holeDashGap;
        public float LiftHeight => liftHeight;
        public float LiftScale => liftScale;
        public float SwayAmplitude => swayAmplitude;
        public float SwayRate => swayRate;
        public float FlyArcHeight => flyArcHeight;
        public float FlySlotFit => flySlotFit;
        public float ShadowHideAt => shadowHideAt;
        public int AboveHudOrder => aboveHudOrder;
    }
}
