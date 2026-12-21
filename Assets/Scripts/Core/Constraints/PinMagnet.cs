using GraphNode.Core.Geometry;
using GraphNode.Core.Levels;
using GraphNode.Core.Pins;

namespace GraphNode.Core.Constraints
{
    /// <summary>
    /// Hút node đang kéo về chốt trống gần nhất trong bán kính hút. Node mép gấp chỉ hút về chốt mép gấp; node thường
    /// không hút về chốt nằm bên kia kim. Chốt có node khác đã cắm thì bỏ qua. Đã vào vùng hút của một chốt thì giữ chốt
    /// đó tới khi ra quá bán kính thoát (độ trễ). Kết quả lần áp gần nhất (đang trong vùng hút, chốt nào) để Gameplay phát
    /// tiếng, rung và đặt hẳn khi thả.
    /// </summary>
    public sealed class PinMagnet : INodeConstraint
    {
        private readonly LevelModel _level;
        private readonly PinBoard _board;
        private readonly bool[] _occupied;

        public bool InMagnet { get; private set; }
        public int MagnetPin { get; private set; } = -1;

        public PinMagnet(LevelModel level, PinBoard board)
        {
            _level = level;
            _board = board;
            _occupied = new bool[level.NodeCount];
        }

        /// <summary>Bắt đầu một lần kéo mới: quên chốt đang giữ của lần trước.</summary>
        public void Reset()
        {
            InMagnet = false;
            MagnetPin = -1;
        }

        public Float2 Apply(in NodeDragContext context, Float2 proposed)
        {
            var p = _board.Params;
            var sol = _level.Solution;
            int best = Nearest(context, proposed, out float bestD);
            // chốt đang giữ còn trong bán kính thoát thì giữ nó, dù chốt khác vừa gần hơn một chút
            if (InMagnet && MagnetPin >= 0 && Eligible(context, MagnetPin))
            {
                float held = Float2.Distance(proposed, sol[MagnetPin]);
                if (held < p.MagnetExitRadius && (best == MagnetPin || bestD >= p.MagnetRadius || held <= bestD))
                {
                    best = MagnetPin;
                    bestD = held;
                }
            }
            float radius = InMagnet && best == MagnetPin ? p.MagnetExitRadius : p.MagnetRadius;
            InMagnet = best >= 0 && bestD < radius;
            MagnetPin = InMagnet ? best : -1;
            if (!InMagnet) return proposed;
            // lực đo theo bán kính hút; dải trễ ngoài bán kính hút chỉ giữ chốt, không kéo thêm
            float w = p.MagnetPull * MagnetCurve.Weight(1f - bestD / p.MagnetRadius, p.SoftPull);
            return Float2.Lerp(proposed, sol[best], w);
        }

        /// <summary>Chốt trống hợp lệ gần <paramref name="point"/> nhất trong bán kính, hoặc −1.</summary>
        public int NearestWithin(in NodeDragContext context, Float2 point, float radius)
        {
            int best = Nearest(context, point, out float d);
            return best >= 0 && d < radius ? best : -1;
        }

        private int Nearest(in NodeDragContext context, Float2 point, out float bestD)
        {
            MarkOccupied(context);
            var sol = _level.Solution;
            bestD = float.MaxValue;
            int best = -1;
            for (int j = 0; j < _level.NodeCount; j++)
            {
                if (!EligibleMarked(context, j)) continue;
                float d = Float2.Distance(point, sol[j]);
                if (d < bestD)
                {
                    bestD = d;
                    best = j;
                }
            }
            return best;
        }

        private bool Eligible(in NodeDragContext context, int pin)
        {
            MarkOccupied(context);
            return EligibleMarked(context, pin);
        }

        private void MarkOccupied(in NodeDragContext context)
        {
            var p = _board.Params;
            int n = _level.NodeCount;
            var sol = _level.Solution;
            for (int j = 0; j < n; j++) _occupied[j] = false;
            for (int k = 0; k < context.Positions.Length; k++)
            {
                if (k == context.Node) continue;
                for (int j = 0; j < n; j++)
                    if (Float2.Distance(context.Positions[k], sol[j]) <= p.OnRadius) _occupied[j] = true;
            }
        }

        private bool EligibleMarked(in NodeDragContext context, int j)
        {
            if (_occupied[j]) return false;
            var fold = _level.Fold;
            if (fold == null) return true;
            bool nodeOnFold = _board.OnFold(context.Node);
            if (nodeOnFold && !_board.OnFold(j)) return false;
            float across = fold.Axis == FoldAxis.Y ? _level.Solution[j].Y : _level.Solution[j].X;
            return nodeOnFold || across <= context.FoldLine + 1e-6f;
        }
    }
}
