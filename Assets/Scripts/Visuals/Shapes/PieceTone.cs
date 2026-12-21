using UnityEngine;

namespace GraphNode.Visuals.Shapes
{
    /// <summary>
    /// Chuyển sắc tròn ba tông của mảnh vải (sáng, gốc, tối) như paintFlat của bản web: tâm sáng ở (0,32w; 0,28h) tính từ
    /// góc trên trái khung bao. Một chỗ dùng chung cho mảnh lúc đổ màu và bay (<c>PieceView</c>), mảnh trong ô Bộ vải ghép
    /// và ở màn may, để màu không đổi giữa các chỗ.
    /// </summary>
    public static class PieceTone
    {
        /// <summary>
        /// Nét viền của mảnh ở cỡ thật trên tấm vải (pt). Mảnh thu nhỏ (bay vào ô, nằm trong ô, ở màn may) thì viền thu cùng
        /// tỉ lệ, để mảnh nhỏ không bị viền dày thô.
        /// </summary>
        public const float OutlineWidthPt = 4.2f;

        /// <summary>Cỡ texture chuyển sắc cho UI (đủ mịn với mảnh nhỏ trong ô và trên màn may).</summary>
        public const int UiSize = 48;

        /// <summary>Điểm ảnh chuyển sắc size × size, hàng 0 là đáy khung bao (theo texture của Unity).</summary>
        public static Color32[] Build(int size, float w, float h, Color light, Color baseColor, Color dark)
        {
            var px = new Color32[size * size];
            Fill(px, size, size, w, h, light, baseColor, dark);
            return px;
        }

        /// <summary>
        /// Texture cho <c>UIShapeGraphic</c>: phần chuyển sắc rộng size cột, thêm 2 cột trắng bên phải để nét viền lấy màu
        /// trắng (nhân với màu viền) trên cùng texture, không cần graphic thứ hai.
        /// </summary>
        /// <param name="fillUv">Vùng UV của phần chuyển sắc (đã thu nửa điểm ảnh ở mép để không lấn sang cột trắng).</param>
        /// <param name="whiteUv">UV một điểm trắng cho nét viền.</param>
        public static Texture2D CreateUiTexture(float w, float h, Color light, Color baseColor, Color dark, out Rect fillUv, out Vector2 whiteUv)
        {
            const int size = UiSize, width = size + 2;
            var px = new Color32[width * size];
            Fill(px, width, size, w, h, light, baseColor, dark);
            for (int y = 0; y < size; y++)
            {
                px[y * width + size] = new Color32(255, 255, 255, 255);
                px[y * width + size + 1] = new Color32(255, 255, 255, 255);
            }
            // texture sRGB (mặc định): màu hex của vải giữ đúng trong Linear color space
            var tex = new Texture2D(width, size, TextureFormat.RGBA32, false)
            {
                wrapMode = TextureWrapMode.Clamp, filterMode = FilterMode.Bilinear, name = "PieceTone"
            };
            tex.SetPixels32(px);
            tex.Apply(false, true);
            fillUv = new Rect(0.5f / width, 0.5f / size, (size - 1f) / width, (size - 1f) / size);
            whiteUv = new Vector2((size + 1f) / width, 0.5f);
            return tex;
        }

        /// <summary>Cỡ khung bao của một đa giác (để chuyển sắc theo đúng tỉ lệ của mảnh).</summary>
        public static Vector2 BoundsSize(System.Collections.Generic.IReadOnlyList<Vector2> points)
        {
            if (points == null || points.Count == 0) return Vector2.one;
            Vector2 min = points[0], max = points[0];
            for (int i = 1; i < points.Count; i++)
            {
                min = Vector2.Min(min, points[i]);
                max = Vector2.Max(max, points[i]);
            }
            return Vector2.Max(max - min, new Vector2(1e-4f, 1e-4f));
        }

        private static void Fill(Color32[] px, int stride, int size, float w, float h, Color light, Color baseColor, Color dark)
        {
            float cx = 0.32f * w, cy = 0.28f * h, r = Mathf.Max(w, h) * 0.75f;
            for (int y = 0; y < size; y++)
            for (int x = 0; x < size; x++)
            {
                float ptX = (x + 0.5f) / size * w, ptY = (1f - (y + 0.5f) / size) * h;
                float t = Mathf.Clamp01(Mathf.Sqrt((ptX - cx) * (ptX - cx) + (ptY - cy) * (ptY - cy)) / r);
                Color c = t < 0.55f ? Color.Lerp(light, baseColor, t / 0.55f) : Color.Lerp(baseColor, dark, (t - 0.55f) / 0.45f);
                c.a = 1f;
                px[y * stride + x] = c;
            }
        }
    }
}
