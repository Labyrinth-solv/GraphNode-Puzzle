using System;
using System.Collections.Generic;
using GraphNode.Core.Geometry;

namespace GraphNode.Core.Sewing
{
    /// <summary>Chỗ của một mảnh trên khung sản phẩm: góc trên trái khung vải của mảnh và tỉ lệ (pt mỗi bề rộng vải).</summary>
    public readonly struct PiecePlacement
    {
        public readonly Float2 Origin;
        public readonly float Scale;

        public PiecePlacement(Float2 origin, float scale)
        {
            Origin = origin;
            Scale = scale;
        }

        public Float2 ToLayout(Float2 fabric) => new Float2(Origin.X + fabric.X * Scale, Origin.Y + fabric.Y * Scale);
    }

    /// <summary>Thông số màn ghép (pt của bố cục 390 × 844, trục y hướng xuống). Số theo bản web, chỉnh trong cấu hình.</summary>
    public readonly struct SewingParams
    {
        public readonly Float2 BaseCenter;
        /// <summary>Cả sản phẩm phải nằm trong vòng tròn này quanh tâm vải nền, vượt thì co đều.</summary>
        public readonly float FitRadius;
        /// <summary>Tâm mảnh cách tâm ô dưới khoảng này lúc thả thì hút vào ô.</summary>
        public readonly float SnapRadius;
        /// <summary>Mảnh nằm trong khay thu nhỏ còn phần này.</summary>
        public readonly float TrayScale;
        /// <summary>Vùng chạm của mảnh nới thêm quanh khung bao, để mảnh nhỏ vẫn dễ nhặt.</summary>
        public readonly float HitMargin;
        public readonly float SnapTime, BackTime, ScaleRate;

        public SewingParams(Float2 baseCenter, float fitRadius, float snapRadius, float trayScale, float hitMargin,
            float snapTime, float backTime, float scaleRate)
        {
            BaseCenter = baseCenter;
            FitRadius = fitRadius;
            SnapRadius = snapRadius;
            TrayScale = trayScale;
            HitMargin = hitMargin;
            SnapTime = snapTime;
            BackTime = backTime;
            ScaleRate = scaleRate;
        }

        // bản web: vải nền tâm (195, 395) bán kính 165, khớp trong 150; hút 46 pt; khay 0,5; nới chạm 14 pt
        public static readonly SewingParams WebDemo = new SewingParams(new Float2(195f, 395f), 150f, 46f, 0.5f, 14f, 0.2f, 0.25f, 14f);
    }

    /// <summary>Kết quả thả một mảnh.</summary>
    public enum DropResult { None, Placed, Returned }

    /// <summary>
    /// Bước đặt mảnh lên khung sản phẩm (đặc tả mục Đặt mảnh và hoàn thiện sản phẩm): mảnh nằm trong khay thu nhỏ, người
    /// chơi kéo từng mảnh lên khung, thả gần đúng ô thì mảnh hút vào ô, xa quá thì trượt về khay. Không xoay, không chọn
    /// màu. Toạ độ là pt bố cục; vị trí mảnh là tâm khung bao của viền mảnh.
    /// </summary>
    public sealed class SewingBoard
    {
        private struct Piece
        {
            public Float2 Home, Target, Position, From;
            public float Scale, Anim;
            public bool Placed, Snapping, Returning;
        }

        private readonly SewingParams _params;
        private readonly Piece[] _pieces;
        private readonly Float2[] _halfSize;
        private readonly float[] _trayScales;
        private int _dragging = -1;
        private Float2 _grabOffset;

        public int Count => _pieces.Length;
        public int Dragging => _dragging;

        /// <param name="placements">Chỗ của từng mảnh trên khung (đã khớp vào vải nền).</param>
        /// <param name="boundsMin">Góc nhỏ của khung bao viền mảnh (bề rộng vải).</param>
        /// <param name="homes">Chỗ của từng mảnh trong khay.</param>
        public SewingBoard(SewingParams parameters, IReadOnlyList<PiecePlacement> placements, IReadOnlyList<Float2> boundsMin,
            IReadOnlyList<Float2> boundsMax, IReadOnlyList<Float2> homes, IReadOnlyList<float> trayScales = null)
        {
            _params = parameters;
            int n = placements.Count;
            _pieces = new Piece[n];
            _halfSize = new Float2[n];
            _trayScales = new float[n];
            for (int i = 0; i < n; i++)
            {
                var a = placements[i].ToLayout(boundsMin[i]);
                var b = placements[i].ToLayout(boundsMax[i]);
                _halfSize[i] = (b - a) * 0.5f;
                _trayScales[i] = trayScales != null ? trayScales[i] : parameters.TrayScale;
                _pieces[i] = new Piece { Home = homes[i], Target = (a + b) * 0.5f, Position = homes[i], Scale = _trayScales[i] };
            }
        }

        public Float2 Position(int i) => _pieces[i].Position;
        /// <summary>Tỉ lệ so với cỡ trên khung (khay 0,5, cầm hay đã đặt 1).</summary>
        public float Scale(int i) => _pieces[i].Scale;
        public bool IsPlaced(int i) => _pieces[i].Placed;
        public Float2 Target(int i) => _pieces[i].Target;

        /// <summary>Mọi mảnh đã vào ô và đã hút xong.</summary>
        public bool AllPlaced
        {
            get
            {
                foreach (var p in _pieces) if (!p.Placed || p.Snapping) return false;
                return true;
            }
        }

        /// <summary>Nhặt mảnh chưa đặt nằm trên cùng dưới ngón tay (mảnh sau trong danh sách nằm trên); −1 nếu không trúng.</summary>
        public int Pick(Float2 point, IReadOnlyList<int> topToBottom)
        {
            if (_dragging >= 0) return -1;
            foreach (int i in topToBottom)
            {
                ref var p = ref _pieces[i];
                if (p.Placed) continue;
                var h = _halfSize[i] * p.Scale;
                var d = point - p.Position;
                if (Math.Abs(d.X) > h.X + _params.HitMargin || Math.Abs(d.Y) > h.Y + _params.HitMargin) continue;
                _dragging = i;
                _grabOffset = p.Position - point;
                p.Returning = false;
                return i;
            }
            return -1;
        }

        public void Drag(Float2 point)
        {
            if (_dragging < 0) return;
            _pieces[_dragging].Position = point + _grabOffset;
        }

        public DropResult Drop()
        {
            if (_dragging < 0) return DropResult.None;
            ref var p = ref _pieces[_dragging];
            _dragging = -1;
            p.From = p.Position;
            p.Anim = 0f;
            if (Float2.Distance(p.Position, p.Target) < _params.SnapRadius)
            {
                p.Placed = true;
                p.Snapping = true;
                return DropResult.Placed;
            }
            p.Returning = true;
            return DropResult.Returned;
        }

        public void Tick(float dt)
        {
            for (int i = 0; i < _pieces.Length; i++)
            {
                ref var p = ref _pieces[i];
                float scaleTarget = p.Placed || i == _dragging ? 1f : _trayScales[i];
                p.Scale += (scaleTarget - p.Scale) * Math.Min(1f, dt * _params.ScaleRate);
                if (p.Snapping)
                {
                    p.Anim += dt / _params.SnapTime;
                    p.Position = Float2.Lerp(p.From, p.Target, EaseOut(p.Anim));
                    if (p.Anim >= 1f) { p.Snapping = false; p.Position = p.Target; }
                }
                else if (p.Returning)
                {
                    p.Anim += dt / _params.BackTime;
                    p.Position = Float2.Lerp(p.From, p.Home, EaseOut(p.Anim));
                    if (p.Anim >= 1f) { p.Returning = false; p.Position = p.Home; }
                }
            }
        }

        private static float EaseOut(float t)
        {
            t = Math.Max(0f, Math.Min(1f, t));
            float u = 1f - t;
            return 1f - u * u * u;
        }
    }

    /// <summary>
    /// Khớp cả sản phẩm vào vòng chỉ của vải nền: nếu có điểm viền nào ra ngoài vòng FitRadius quanh tâm vải nền thì co đều
    /// cả sản phẩm quanh tâm khung bao của nó và đặt tâm đó vào tâm vải nền; không phóng riêng một mảnh (đặc tả: khớp tỉ lệ
    /// mảnh). Sản phẩm vừa vòng thì giữ nguyên.
    /// </summary>
    public static class ProductLayout
    {
        public static void Fit(SewingParams parameters, IReadOnlyList<PiecePlacement> placements, IReadOnlyList<IReadOnlyList<Float2>> outlines,
            PiecePlacement[] output)
        {
            int n = placements.Count;
            float maxR = 0f, minX = float.MaxValue, minY = float.MaxValue, maxX = float.MinValue, maxY = float.MinValue;
            for (int i = 0; i < n; i++)
            {
                output[i] = placements[i];
                foreach (var f in outlines[i])
                {
                    var q = placements[i].ToLayout(f);
                    minX = Math.Min(minX, q.X); maxX = Math.Max(maxX, q.X);
                    minY = Math.Min(minY, q.Y); maxY = Math.Max(maxY, q.Y);
                    maxR = Math.Max(maxR, Float2.Distance(q, parameters.BaseCenter));
                }
            }
            if (maxR <= parameters.FitRadius + 1f) return;
            var center = new Float2((minX + maxX) * 0.5f, (minY + maxY) * 0.5f);
            float fromCenter = 0f;
            for (int i = 0; i < n; i++)
                foreach (var f in outlines[i]) fromCenter = Math.Max(fromCenter, Float2.Distance(placements[i].ToLayout(f), center));
            float k = parameters.FitRadius / Math.Max(1f, fromCenter);
            for (int i = 0; i < n; i++)
            {
                var o = placements[i].Origin;
                output[i] = new PiecePlacement(parameters.BaseCenter + (o - center) * k, placements[i].Scale * k);
            }
        }
    }
}
