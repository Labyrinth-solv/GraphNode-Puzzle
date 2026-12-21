using GraphNode.UI.Common;
using UnityEngine;

namespace GraphNode.Gameplay.View
{
    /// <summary>
    /// Giữ trọn bố cục 390×844 pt trong vùng an toàn của màn hình ở mọi tỉ lệ: camera trực giao thu khung cho vừa và
    /// dời để tâm khung trùng tâm vùng an toàn (cùng phép tính với SafeFrameFitter trên Canvas). Vùng thừa là nền.
    /// </summary>
    [RequireComponent(typeof(Camera))]
    public sealed class CameraFit : MonoBehaviour
    {
        [Tooltip("Màu nền camera (vùng thừa quanh khung bố cục)")]
        [SerializeField] private Color background = new Color32(0xF6, 0xEF, 0xE3, 0xFF);

        private Camera _camera;
        private int _w, _h;
        private Rect _safe;

        private void Awake()
        {
            _camera = GetComponent<Camera>();
            _camera.orthographic = true;
            _camera.clearFlags = CameraClearFlags.SolidColor;
            _camera.backgroundColor = background;
            Fit();
        }

        private void Update()
        {
            if (Screen.width != _w || Screen.height != _h || SafeFrame.Area != _safe) Fit();
        }

        private void Fit()
        {
            _w = Screen.width;
            _h = Screen.height;
            _safe = SafeFrame.Area;
            if (_w <= 0 || _h <= 0) return;
            var fit = SafeFrame.Current(new Vector2(FabricLayout.ScreenWidth, FabricLayout.ScreenHeight));
            // gốc thế giới là tâm khung: dời camera ngược với độ lệch của tâm vùng an toàn so với tâm màn hình
            _camera.orthographicSize = _h / (2f * fit.Scale);
            transform.position = new Vector3((_w * 0.5f - fit.Center.X) / fit.Scale, (_h * 0.5f - fit.Center.Y) / fit.Scale, -10f);
        }

        /// <summary>Số pt của bố cục ứng với một điểm ảnh màn hình (để quy đổi quãng trượt ngón tay).</summary>
        public float PointsPerPixel => _h > 0 ? 2f * _camera.orthographicSize / _h : 1f;
    }
}
