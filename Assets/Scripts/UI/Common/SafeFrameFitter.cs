using UnityEngine;

namespace GraphNode.UI.Common
{
    /// <summary>
    /// Gắn lên khung nội dung cỡ cố định (1170 × 2532, neo giữa) của một Canvas: thu và dời khung cho nằm trọn trong vùng
    /// an toàn, cùng phép tính với camera bàn chơi nên HUD và vải vẫn khớp nhau. Bố cục bên trong không đổi; chỉ tỉ lệ
    /// và vị trí của khung thay đổi, nên toạ độ chạm đổi qua RectTransform vẫn đúng.
    /// </summary>
    [RequireComponent(typeof(RectTransform))]
    [DisallowMultipleComponent]
    public sealed class SafeFrameFitter : MonoBehaviour
    {
        private RectTransform _rect;
        private RectTransform _canvasRect;
        private Rect _safe;
        private Vector2 _screen, _canvasSize;

        private void Awake()
        {
            _rect = (RectTransform)transform;
            var canvas = GetComponentInParent<Canvas>();
            if (canvas != null) _canvasRect = (RectTransform)canvas.rootCanvas.transform;
        }

        private void OnEnable() => Apply();

        // sau Update để Canvas Scaler đã đổi cỡ Canvas theo màn hình mới
        private void LateUpdate()
        {
            if (_canvasRect == null) return;
            if (SafeFrame.Area != _safe || Screen.width != _screen.x || Screen.height != _screen.y || _canvasRect.rect.size != _canvasSize) Apply();
        }

        private void Apply()
        {
            if (_rect == null || _canvasRect == null) return;
            _safe = SafeFrame.Area;
            _screen = new Vector2(Screen.width, Screen.height);
            _canvasSize = _canvasRect.rect.size;
            if (_canvasSize.y <= 0f || _screen.y <= 0f) return;

            // điểm ảnh trên một đơn vị Canvas; đo trực tiếp thay vì đọc scaleFactor để đúng cả lúc Scaler chưa chạy
            float k = _screen.y / _canvasSize.y;
            var fit = SafeFrame.Current(_rect.rect.size);
            float s = fit.Scale / k;
            _rect.localScale = new Vector3(s, s, 1f);
            _rect.anchoredPosition = new Vector2(fit.Center.X - _screen.x * 0.5f, fit.Center.Y - _screen.y * 0.5f) / k;
        }
    }
}
