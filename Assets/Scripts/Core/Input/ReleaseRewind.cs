using GraphNode.Core.Geometry;

namespace GraphNode.Core.Input
{
    /// <summary>
    /// Bỏ qua cú trượt lúc nhấc ngón tay: giữ vết ngón tay vài khung gần nhất; khi thả, nếu ngón tay đã đứng yên rồi mới
    /// trượt một đoạn ngắn ngay trước lúc nhấc, trả về chỗ đứng yên đó để thả ở đấy. Cú vuốt dài là cố ý nên giữ nguyên.
    /// Đơn vị pt và giây; vòng đệm cố định, không cấp phát khi kéo.
    /// </summary>
    public sealed class ReleaseRewind
    {
        private const int Capacity = 48;
        private readonly float[] _t = new float[Capacity];
        private readonly Float2[] _p = new Float2[Capacity];
        private int _head, _count;

        public void Clear() => _head = _count = 0;

        public void Add(float time, Float2 pointPt)
        {
            _t[_head] = time;
            _p[_head] = pointPt;
            _head = (_head + 1) % Capacity;
            if (_count < Capacity) _count++;
        }

        /// <param name="rewind">Lùi bao nhiêu giây.</param>
        /// <param name="stillPt">Trong quãng trước đó ngón tay nhích dưới mức này thì coi là đứng yên.</param>
        /// <param name="maxSlipPt">Cú trượt cuối dài hơn mức này là vuốt cố ý.</param>
        public bool TryRewind(float rewind, float stillPt, float maxSlipPt, out Float2 settled)
        {
            settled = default;
            if (rewind <= 0f || _count < 3) return false;
            int last = Index(_count - 1);
            float end = _t[last];
            if (!TryAt(end - rewind, out var atRewind) || !TryAt(end - 2f * rewind, out var before)) return false;
            float slip = Float2.Distance(_p[last], atRewind);
            if (slip <= 0f || slip > maxSlipPt) return false;
            if (Float2.Distance(atRewind, before) > stillPt) return false;
            settled = atRewind;
            return true;
        }

        // vị trí lúc t: mẫu cuối cùng không muộn hơn t; vết chưa đủ dài thì không lùi
        private bool TryAt(float time, out Float2 point)
        {
            point = default;
            for (int i = _count - 1; i >= 0; i--)
            {
                int j = Index(i);
                if (_t[j] <= time)
                {
                    point = _p[j];
                    return true;
                }
            }
            return false;
        }

        private int Index(int i) => (_head - _count + i + Capacity) % Capacity;
    }
}
