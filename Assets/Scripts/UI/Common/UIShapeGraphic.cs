using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace GraphNode.UI.Common
{
    /// <summary>
    /// Vẽ một hình đa giác (tô và viền liền hoặc nét đứt) trong Canvas, giữ đúng tỉ lệ, canh giữa trong RectTransform. Dùng
    /// cho hình mẫu nhỏ trên HUD, mảnh trong ô Bộ vải ghép, mảnh và gợi ý ở màn may. Hình đặt một lần bằng
    /// <see cref="SetShape"/>; mesh UI chỉ dựng lại khi hình, nét hay cỡ khung đổi.
    /// Mép được làm mềm khoảng một điểm ảnh màn hình (dải mờ dần ở hai bên nét, ở đầu vạch và quanh vùng tô), như trình
    /// duyệt làm với nét vẽ: không cần shader riêng, không phụ thuộc MSAA, nét mảnh không bị răng cưa hay "vụn".
    /// </summary>
    [RequireComponent(typeof(CanvasRenderer))]
    public sealed class UIShapeGraphic : MaskableGraphic
    {
        [Tooltip("Màu tô hình")]
        [SerializeField] private Color fillColor = new Color(1f, 0.6f, 0.7f, 0.45f);
        [Tooltip("Màu nét viền")]
        [SerializeField] private Color lineColor = new Color32(0x4A, 0x3B, 0x35, 0xFF);
        [Tooltip("Đơn vị Canvas (1 pt = 3)")]
        [SerializeField] private float lineWidth = 2f;
        [Tooltip("Độ dài một nét đứt (đơn vị Canvas)")]
        [SerializeField] private float dash = 5f;
        [Tooltip("Khoảng trống giữa hai nét đứt (đơn vị Canvas)")]
        [SerializeField] private float gap = 4f;
        [Tooltip("Đầu vạch bo tròn (mềm hơn); tắt là đầu vuông như bản web")]
        [SerializeField] private bool roundCaps;
        [Tooltip("Độ rộng dải mờ ở mép, tính bằng điểm ảnh màn hình; 0 là mép cứng")]
        [SerializeField, Range(0f, 3f)] private float featherPixels = 1f;
        [Tooltip("Viền liền vẽ dưới nét chính (viền sáng của gợi ý chỗ đặt); dày 0 là không có")]
        [SerializeField] private float haloWidth;
        [Tooltip("Màu viền liền dưới nét chính")]
        [SerializeField] private Color haloColor = Color.white;

        private readonly List<Vector2> _points = new List<Vector2>();
        private readonly List<int> _triangles = new List<int>();
        // điểm của viền sau khi đặt vào khung, và điểm của một vạch nét đứt đang dựng (dùng lại, không cấp phát mỗi lần)
        private readonly List<Vector2> _placed = new List<Vector2>();
        private readonly List<Vector2> _run = new List<Vector2>();
        private Texture _fillTexture;
        private bool _ownsTexture;
        private Rect _fillUv;
        private Vector2 _lineUv;
        private float _feather;
        private float _dashOffset;

        private const int CapSegments = 8;
        private const float MiterLimit = 3f;

        public override Texture mainTexture => _fillTexture != null ? _fillTexture : s_WhiteTexture;

        /// <summary>
        /// Tô bằng texture trải theo khung bao của hình (mảnh vải chuyển sắc ba tông); nét viền lấy màu ở lineUv (một điểm
        /// trắng của cùng texture). owned: graphic tự hủy texture khi bị hủy. null là quay về tô màu phẳng.
        /// </summary>
        public void SetFillTexture(Texture texture, Rect fillUv, Vector2 lineUv, bool owned)
        {
            ReleaseTexture();
            _fillTexture = texture;
            _ownsTexture = owned && texture != null;
            _fillUv = fillUv;
            _lineUv = lineUv;
            SetMaterialDirty();
            SetVerticesDirty();
        }

        protected override void OnDestroy()
        {
            ReleaseTexture();
            base.OnDestroy();
        }

        private void ReleaseTexture()
        {
            if (_ownsTexture && _fillTexture != null) Destroy(_fillTexture);
            _fillTexture = null;
            _ownsTexture = false;
        }

        /// <param name="points">Đỉnh đa giác (đơn vị bất kỳ, y hướng lên), khép kín, không lặp điểm đầu.</param>
        /// <param name="triangles">Tam giác hóa sẵn của đa giác.</param>
        public void SetShape(IReadOnlyList<Vector2> points, IReadOnlyList<int> triangles, Color fill)
        {
            _points.Clear();
            _triangles.Clear();
            for (int i = 0; i < points.Count; i++) _points.Add(points[i]);
            for (int i = 0; i < triangles.Count; i++) _triangles.Add(triangles[i]);
            fillColor = fill;
            SetVerticesDirty();
        }

        /// <summary>Nét viền (đơn vị Canvas): dày, vạch, khoảng trống (0 là nét liền).</summary>
        public void SetLineStyle(float width, float dashLength, float gapLength)
        {
            lineWidth = width;
            dash = Mathf.Max(0.01f, dashLength);
            gap = Mathf.Max(0f, gapLength);
            SetVerticesDirty();
        }

        /// <summary>
        /// Dời mẫu nét đứt dọc đường viền (đơn vị Canvas), như lineDashOffset của canvas web: giảm dần theo thời gian thì
        /// vạch chạy vòng theo chiều đường viền. Chỉ dựng lại mesh khi số đổi.
        /// </summary>
        public float DashOffset
        {
            get => _dashOffset;
            set
            {
                if (Mathf.Approximately(value, _dashOffset)) return;
                _dashOffset = value;
                if (gap > 0f) SetVerticesDirty();
            }
        }

        /// <summary>Viền liền phía dưới nét chính (đơn vị Canvas); dày 0 là tắt.</summary>
        public void SetHalo(float width, Color color)
        {
            haloWidth = width;
            haloColor = color;
            SetVerticesDirty();
        }

        /// <summary>Như trên, kèm màu viền riêng (mảnh vải dùng nét mực đồng tông của chính nó).</summary>
        public void SetShape(IReadOnlyList<Vector2> points, IReadOnlyList<int> triangles, Color fill, Color line)
        {
            lineColor = line;
            SetShape(points, triangles, fill);
        }

        // khung bị co giãn (SafeFrameFitter) hay Canvas đổi tỉ lệ thì độ rộng một điểm ảnh đổi theo: dựng lại mesh
        protected override void OnRectTransformDimensionsChange()
        {
            base.OnRectTransformDimensionsChange();
            SetVerticesDirty();
        }

        protected override void OnCanvasHierarchyChanged()
        {
            base.OnCanvasHierarchyChanged();
            SetVerticesDirty();
        }

        // một điểm ảnh màn hình tính theo đơn vị cục bộ của graphic này
        private float PixelInLocalUnits()
        {
            var c = canvas;
            if (c == null) return 1f;
            float ratio = transform.lossyScale.x / Mathf.Max(1e-6f, c.transform.lossyScale.x);
            float pixelsPerUnit = c.scaleFactor * ratio;
            return pixelsPerUnit > 1e-4f ? 1f / pixelsPerUnit : 1f;
        }

        protected override void OnPopulateMesh(VertexHelper vh)
        {
            vh.Clear();
            if (_points.Count < 3) return;
            _feather = featherPixels * PixelInLocalUnits();
            var rect = GetPixelAdjustedRect();
            Vector2 min = _points[0], max = _points[0];
            foreach (var p in _points) { min = Vector2.Min(min, p); max = Vector2.Max(max, p); }
            var size = max - min;
            float scale = Mathf.Min(rect.width / Mathf.Max(1e-4f, size.x), rect.height / Mathf.Max(1e-4f, size.y));
            var offset = rect.center - (min + size * 0.5f) * scale;
            _placed.Clear();
            for (int i = 0; i < _points.Count; i++) _placed.Add(_points[i] * scale + offset);

            AddFill(vh, min, size);

            var lineUv = _fillTexture != null ? _lineUv : Vector2.zero;
            if (haloWidth > 0f)
            {
                // viền sáng liền dưới nét chính; dùng tạm độ dày của nó cho dải rồi trả lại
                float keep = lineWidth;
                lineWidth = haloWidth;
                AddStrip(vh, _placed, true, (Color32)(haloColor * color), lineUv);
                lineWidth = keep;
            }
            var line = (Color32)(lineColor * color);
            if (lineWidth <= 0f) return;
            // viền liền: một dải nối góc quanh hình, mép mượt như nét viền của mảnh vẽ trên tấm vải
            if (gap <= 0f) AddStrip(vh, _placed, true, line, lineUv);
            else AddDashedLoop(vh, _placed, line, lineUv);
        }

        // ---------- vùng tô ----------

        private void AddFill(VertexHelper vh, Vector2 min, Vector2 size)
        {
            var fill = (Color32)(fillColor * color);
            if (fill.a == 0 && _fillTexture == null) return;
            bool textured = _fillTexture != null;
            int n = _placed.Count, start = vh.currentVertCount;
            for (int i = 0; i < n; i++) vh.AddVert(_placed[i], fill, FillUv(i, min, size, textured));
            for (int i = 0; i + 2 < _triangles.Count; i += 3)
                vh.AddTriangle(start + _triangles[i], start + _triangles[i + 1], start + _triangles[i + 2]);
            if (_feather <= 0f) return;

            // dải mờ quanh mép vùng tô, hướng ra ngoài theo chiều của đa giác
            float area = 0f;
            for (int i = 0; i < n; i++) { Vector2 a = _placed[i], b = _placed[(i + 1) % n]; area += a.x * b.y - b.x * a.y; }
            float outward = area > 0f ? 1f : -1f;
            var clear = fill;
            clear.a = 0;
            int ring = vh.currentVertCount;
            for (int i = 0; i < n; i++)
            {
                Vector2 miter = MiterNormal(_placed[(i + n - 1) % n], _placed[i], _placed[(i + 1) % n], out float k);
                // pháp tuyến trái của chiều đi; đa giác ngược chiều kim đồng hồ thì phía ngoài là bên phải
                vh.AddVert(_placed[i] - miter * (outward * _feather * k), clear, FillUv(i, min, size, textured));
            }
            for (int i = 0; i < n; i++)
            {
                int j = (i + 1) % n;
                vh.AddTriangle(start + i, ring + i, start + j);
                vh.AddTriangle(start + j, ring + i, ring + j);
            }
        }

        private Vector2 FillUv(int i, Vector2 min, Vector2 size, bool textured)
        {
            if (!textured) return Vector2.zero;
            var n01 = new Vector2((_points[i].x - min.x) / Mathf.Max(1e-4f, size.x), (_points[i].y - min.y) / Mathf.Max(1e-4f, size.y));
            return _fillUv.min + Vector2.Scale(n01, _fillUv.size);
        }

        // ---------- nét ----------

        /// <summary>Pháp tuyến trái trung bình tại đỉnh b (nối góc miter) và hệ số kéo dài k, giới hạn ở góc nhọn.</summary>
        private static Vector2 MiterNormal(Vector2 a, Vector2 b, Vector2 c, out float k)
        {
            Vector2 dIn = (b - a).normalized, dOut = (c - b).normalized;
            if (dIn == Vector2.zero) dIn = dOut;
            if (dOut == Vector2.zero) dOut = dIn;
            Vector2 nIn = new Vector2(-dIn.y, dIn.x), nOut = new Vector2(-dOut.y, dOut.x);
            Vector2 miter = nIn + nOut;
            float len = miter.magnitude;
            miter = len > 1e-4f ? miter / len : nOut;
            k = Mathf.Min(MiterLimit, 1f / Mathf.Max(0.2f, Vector2.Dot(miter, nOut)));
            return miter;
        }

        /// <summary>
        /// Một dải nét theo đường gấp khúc, nối góc kiểu miter. Mỗi điểm có bốn đỉnh: lõi đặc ở giữa, hai mép mờ dần ra
        /// trong suốt. Độ dày nhìn thấy bằng lineWidth (mép mềm nằm nửa trong nửa ngoài, như khử răng cưa của trình duyệt).
        /// Đường mở (một vạch nét đứt) có thêm nắp ở hai đầu.
        /// </summary>
        private void AddStrip(VertexHelper vh, List<Vector2> pts, bool closed, Color32 line, Vector2 uv)
        {
            int n = pts.Count;
            if (n < 2) return;
            float f = _feather;
            float core = Mathf.Max(0.01f, lineWidth * 0.5f - f * 0.5f), outer = lineWidth * 0.5f + f * 0.5f;
            // tắt mép mềm: dải mép trùng lõi, giữ màu nét
            var clear = line;
            if (f > 0f) clear.a = 0;
            int start = vh.currentVertCount;
            for (int i = 0; i < n; i++)
            {
                Vector2 p = pts[i];
                Vector2 prev = i > 0 ? pts[i - 1] : (closed ? pts[n - 1] : p);
                Vector2 next = i < n - 1 ? pts[i + 1] : (closed ? pts[0] : p);
                Vector2 m = MiterNormal(prev, p, next, out float k);
                vh.AddVert(p + m * (outer * k), clear, uv);
                vh.AddVert(p + m * (core * k), line, uv);
                vh.AddVert(p - m * (core * k), line, uv);
                vh.AddVert(p - m * (outer * k), clear, uv);
            }
            int segs = closed ? n : n - 1;
            for (int s = 0; s < segs; s++)
            {
                int a = start + 4 * s, b = start + 4 * ((s + 1) % n);
                for (int lane = 0; lane < 3; lane++)
                {
                    vh.AddTriangle(a + lane, b + lane, a + lane + 1);
                    vh.AddTriangle(a + lane + 1, b + lane, b + lane + 1);
                }
            }
            if (closed) return;
            AddCap(vh, pts[0], (pts[0] - pts[1]).normalized, start, core, outer, line, clear, uv);
            AddCap(vh, pts[n - 1], (pts[n - 1] - pts[n - 2]).normalized, start + 4 * (n - 1), core, outer, line, clear, uv);
        }

        /// <param name="dir">Hướng ra ngoài của đầu vạch.</param>
        /// <param name="edge">Chỉ số đỉnh đầu tiên trong bốn đỉnh của điểm đầu mút.</param>
        private void AddCap(VertexHelper vh, Vector2 p, Vector2 dir, int edge, float core, float outer, Color32 line, Color32 clear, Vector2 uv)
        {
            if (dir == Vector2.zero) return;
            // pháp tuyến cùng phía với đỉnh edge + 0 (miter ở đầu mút là pháp tuyến trái của chiều đi)
            Vector2 side = (Vector2)VertexPosition(vh, edge) - p;
            Vector2 nrm = side.sqrMagnitude > 1e-12f ? side.normalized : new Vector2(-dir.y, dir.x);
            if (!roundCaps)
            {
                // đầu vuông: một dải mờ dài một điểm ảnh ra phía trước
                float f = _feather;
                if (f <= 0f) return;
                int v = vh.currentVertCount;
                vh.AddVert(p + dir * f + nrm * outer, clear, uv);
                vh.AddVert(p + dir * f + nrm * core, clear, uv);
                vh.AddVert(p + dir * f - nrm * core, clear, uv);
                vh.AddVert(p + dir * f - nrm * outer, clear, uv);
                for (int lane = 0; lane < 3; lane++)
                {
                    vh.AddTriangle(edge + lane, v + lane, edge + lane + 1);
                    vh.AddTriangle(edge + lane + 1, v + lane, v + lane + 1);
                }
                return;
            }
            // đầu tròn: nửa hình tròn bán kính bằng nửa nét, lõi đặc và vành mờ, nối khít với hai mép của dải
            int center = vh.currentVertCount;
            vh.AddVert(p, line, uv);
            int prevCore = edge + 1, prevOuter = edge;
            for (int j = 1; j <= CapSegments; j++)
            {
                float t = Mathf.PI * j / CapSegments;
                // quay từ phía nrm qua dir tới phía -nrm
                Vector2 d = nrm * Mathf.Cos(t) + dir * Mathf.Sin(t);
                int c, o;
                if (j == CapSegments) { c = edge + 2; o = edge + 3; }
                else
                {
                    c = vh.currentVertCount;
                    vh.AddVert(p + d * core, line, uv);
                    o = vh.currentVertCount;
                    vh.AddVert(p + d * outer, clear, uv);
                }
                vh.AddTriangle(center, prevCore, c);
                vh.AddTriangle(prevCore, prevOuter, c);
                vh.AddTriangle(c, prevOuter, o);
                prevCore = c;
                prevOuter = o;
            }
        }

        private static Vector3 VertexPosition(VertexHelper vh, int index)
        {
            var v = new UIVertex();
            vh.PopulateUIVertex(ref v, index);
            return v.position;
        }

        /// <summary>
        /// Nét đứt quanh vòng khép: mỗi vạch là một dải liền đi qua các đỉnh nằm trong nó. Chu kỳ vạch + khoảng trống được
        /// co giãn nhẹ để vòng chia đều số vạch, không còn vạch cụt ở chỗ nối đầu cuối.
        /// </summary>
        private void AddDashedLoop(VertexHelper vh, List<Vector2> pts, Color32 line, Vector2 uv)
        {
            int n = pts.Count;
            float total = 0f;
            for (int i = 0; i < n; i++) total += Vector2.Distance(pts[i], pts[(i + 1) % n]);
            float period = dash + gap;
            if (total < 1e-3f || period < 1e-3f) return;
            int count = Mathf.Max(1, Mathf.RoundToInt(total / period));
            float k = total / (count * period), dashLen = dash * k, gapLen = gap * k;
            // đầu tròn hay mép mềm ở đầu vạch làm vạch dài thêm: bớt lại để khoảng trống nhìn đúng như thiết kế
            float capGrow = roundCaps ? lineWidth : _feather;
            dashLen = Mathf.Max(0.01f, dashLen - capGrow);
            gapLen += capGrow;

            // trạng thái lúc bắt đầu theo độ dời mẫu (như lineDashOffset): pha tại điểm đầu = độ dời mod chu kỳ
            float periodLen = dashLen + gapLen;
            float phase = ((_dashOffset % periodLen) + periodLen) % periodLen;
            _run.Clear();
            bool inDash = phase < dashLen;
            float left = inDash ? dashLen - phase : periodLen - phase;
            if (inDash) _run.Add(pts[0]);
            for (int i = 0; i < n; i++)
            {
                Vector2 a = pts[i], b = pts[(i + 1) % n];
                float len = Vector2.Distance(a, b);
                if (len < 1e-4f) continue;
                float t = 0f;
                while (len - t > 1e-5f)
                {
                    float step = Mathf.Min(left, len - t);
                    t += step;
                    left -= step;
                    var p = Vector2.Lerp(a, b, t / len);
                    if (inDash) _run.Add(p);
                    if (left > 1e-5f) continue;
                    if (inDash)
                    {
                        AddStrip(vh, _run, false, line, uv);
                        _run.Clear();
                        inDash = false;
                        left = gapLen;
                    }
                    else
                    {
                        inDash = true;
                        left = dashLen;
                        _run.Add(p);
                    }
                }
            }
            if (inDash && _run.Count > 1) AddStrip(vh, _run, false, line, uv);
            _run.Clear();
        }
    }
}
