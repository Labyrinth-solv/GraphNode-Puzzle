using System.Collections.Generic;
using UnityEngine;

namespace GraphNode.Visuals.Shapes
{
    /// <summary>
    /// Vùng tô theo đa giác của sợi chỉ (mép sắc như bản web), dựng lại mỗi khung khi đang kéo. Lấy mẫu thưa đường chỉ
    /// (stride), bỏ khi viền tự cắt (lúc đó vùng tô theo đa giác khác phần được chấm điểm, View tô bằng mặt nạ), rồi tam
    /// giác hóa bằng cắt tai. Bộ đệm dựng một lần, không cấp phát khi kéo.
    /// </summary>
    public sealed class FillPolygon
    {
        private readonly List<Vector3> _points = new List<Vector3>(128);
        private readonly List<int> _triangles = new List<int>(384);
        private readonly List<int> _ring = new List<int>(128);

        public List<Vector3> Points => _points;
        public List<int> Triangles => _triangles;

        /// <returns>false khi đa giác tự cắt hay suy biến: không có tam giác, View tô bằng mặt nạ.</returns>
        public bool Build(List<Vector3> path, int stride)
        {
            _points.Clear();
            _triangles.Clear();
            if (path == null || path.Count < 3) return false;
            stride = Mathf.Max(1, stride);
            int count = path.Count;
            // điểm trùng điểm đầu ở cuối đường khép thì bỏ
            if (count > 1 && (path[count - 1] - path[0]).sqrMagnitude < 1e-6f) count--;
            int sinceKept = stride;
            for (int i = 0; i < count; i++)
            {
                // giữ mọi điểm góc (cạnh thẳng chỉ có hai đầu mút), chỉ thưa bớt ở đoạn cong nhiều điểm
                if (sinceKept >= stride || IsCorner(path, i, count))
                {
                    _points.Add(path[i]);
                    sinceKept = 1;
                }
                else sinceKept++;
            }
            if (_points.Count < 3 || SelfIntersects()) return false;
            return Triangulate();
        }

        // đổi hướng quá ~6° tại điểm này (góc của hình, chỗ nối hai cạnh)
        private static bool IsCorner(List<Vector3> path, int i, int count)
        {
            Vector2 a = path[(i + count - 1) % count], b = path[i], c = path[(i + 1) % count];
            Vector2 u = b - a, v = c - b;
            float lu = u.magnitude, lv = v.magnitude;
            if (lu < 1e-6f || lv < 1e-6f) return false;
            return Vector2.Dot(u, v) < 0.995f * lu * lv;
        }

        // hai đoạn không kề nhau cắt nhau thật sự (chạm đầu mút không tính)
        private bool SelfIntersects()
        {
            int n = _points.Count;
            for (int i = 0; i < n; i++)
            {
                Vector2 a = _points[i], b = _points[(i + 1) % n];
                for (int j = i + 2; j < n; j++)
                {
                    if (i == 0 && j == n - 1) continue;
                    Vector2 c = _points[j], d = _points[(j + 1) % n];
                    // sai số làm tròn: hai đoạn nằm trên cùng một cạnh thẳng không được tính là cắt nhau
                    float tol = 1e-4f * (b - a).magnitude * (d - c).magnitude + 1e-9f;
                    float d1 = Cross(c, d, a), d2 = Cross(c, d, b), d3 = Cross(a, b, c), d4 = Cross(a, b, d);
                    if (((d1 > tol && d2 < -tol) || (d1 < -tol && d2 > tol)) && ((d3 > tol && d4 < -tol) || (d3 < -tol && d4 > tol))) return true;
                }
            }
            return false;
        }

        private bool Triangulate()
        {
            int n = _points.Count;
            _ring.Clear();
            bool ccw = SignedArea() > 0f;
            for (int i = 0; i < n; i++) _ring.Add(ccw ? i : n - 1 - i);
            int start = 0, guard = 0;
            while (_ring.Count > 3 && guard++ < n * 4)
            {
                int count = _ring.Count;
                bool clipped = false;
                for (int step = 0; step < count; step++)
                {
                    int i = (start + step) % count;
                    int a = _ring[(i + count - 1) % count], b = _ring[i], c = _ring[(i + 1) % count];
                    float cross = Cross(_points[a], _points[b], _points[c]);
                    // điểm thẳng hàng (cạnh thẳng lấy nhiều điểm): bỏ đỉnh, không thêm tam giác. Ngưỡng theo góc (sin dưới
                    // 1e-4) chứ không theo diện tích, vì sai số làm tròn ở toạ độ hàng trăm pt lớn hơn ngưỡng diện tích
                    float lab = (_points[b] - _points[a]).magnitude, lbc = (_points[c] - _points[b]).magnitude;
                    if (Mathf.Abs(cross) <= 1e-4f * lab * lbc + 1e-9f)
                    {
                        _ring.RemoveAt(i);
                        start = i;
                        clipped = true;
                        break;
                    }
                    if (cross < 0f || AnyInside(a, b, c)) continue;
                    _triangles.Add(a);
                    _triangles.Add(b);
                    _triangles.Add(c);
                    _ring.RemoveAt(i);
                    start = i;
                    clipped = true;
                    break;
                }
                if (!clipped)
                {
                    _triangles.Clear();
                    return false;
                }
            }
            if (_ring.Count == 3)
            {
                _triangles.Add(_ring[0]);
                _triangles.Add(_ring[1]);
                _triangles.Add(_ring[2]);
            }
            return _triangles.Count > 0;
        }

        private bool AnyInside(int a, int b, int c)
        {
            Vector2 pa = _points[a], pb = _points[b], pc = _points[c];
            for (int k = 0; k < _ring.Count; k++)
            {
                int v = _ring[k];
                if (v == a || v == b || v == c) continue;
                Vector2 q = _points[v];
                if (Cross(pa, pb, q) >= 0f && Cross(pb, pc, q) >= 0f && Cross(pc, pa, q) >= 0f) return true;
            }
            return false;
        }

        private float SignedArea()
        {
            float s = 0f;
            for (int i = 0; i < _points.Count; i++)
            {
                Vector3 a = _points[i], b = _points[(i + 1) % _points.Count];
                s += a.x * b.y - b.x * a.y;
            }
            return s * 0.5f;
        }

        private static float Cross(Vector2 a, Vector2 b, Vector2 c) => (b.x - a.x) * (c.y - a.y) - (b.y - a.y) * (c.x - a.x);
    }
}
