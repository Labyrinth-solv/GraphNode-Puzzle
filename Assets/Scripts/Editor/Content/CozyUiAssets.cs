using System;
using System.IO;
using UnityEditor;
using UnityEngine;

namespace GraphNode.Editor.Content
{
    /// <summary>
    /// Sprite UI của panel Cài đặt và bảng chọn màn, vẽ bằng hàm khoảng cách (SDF) theo bảng màu cozy của game (kem, nâu
    /// mực, hồng đất, xanh xám, xanh lá dịu, vàng mù tạt). Ảnh 3x (1 pt = 3 px), PPU 3, 9-slice cho khung và nút. Mã này là
    /// nguồn gốc của ảnh (AGENTS.md mục 9): sửa hình thì sửa ở đây rồi chạy lại menu, không vẽ tay đè lên PNG.
    /// </summary>
    public static class CozyUiAssets
    {
        public const string Folder = "Assets/Art/Sprites/UI/Cozy";
        // tăng khi đổi hình để menu vẽ lại toàn bộ
        private const int Version = 2;
        private const int Scale = 3, Samples = 4;

        private static readonly Color Ink = Hex("#4A3B35");
        private static readonly Color Paper = Hex("#FFFDF8");
        private static readonly Color Cream = Hex("#F6EFE3");
        private static readonly Color Chip = Hex("#F1E1CF");
        private static readonly Color White = Color.white;

        [MenuItem("GraphNode/Art/Redraw Cozy UI Sprites")]
        public static void Redraw() => Ensure(true);

        public static void Ensure(bool force = false)
        {
            DefaultConfigCreatorFolders.Ensure(Folder);
            string stamp = $"{Folder}/.version";
            if (!force && File.Exists(stamp) && File.ReadAllText(stamp).Trim() == Version.ToString()) force = false;
            else force = true;

            // khung panel: nền giấy, viền mực, đáy dày như bìa vải
            Chunky("panel_card", 80, 80, 26, Paper, Hex("#E7D9C6"), 2.6f, 7f, false, force);
            Rounded("panel_inset", 48, 48, 16, Cream, Hex("#D9C7B3"), 1.6f, force);
            // nút nổi khối: thân màu, đáy sẫm, viền mực, vệt sáng góc trên
            Chunky("button_title", 80, 56, 22, Hex("#EBBE5E"), Hex("#C9963A"), 2.4f, 6f, true, force);
            Chunky("button_sage", 80, 60, 18, Hex("#86B57F"), Hex("#5F8F5A"), 2.4f, 6f, true, force);
            Chunky("button_rose", 80, 60, 18, Hex("#DF7F74"), Hex("#B65A51"), 2.4f, 6f, true, force);
            Chunky("toggle_on", 84, 84, 20, Hex("#86AED3"), Hex("#5B84A6"), 2.4f, 6f, true, force);
            Chunky("toggle_off", 84, 84, 20, Hex("#CFC5BA"), Hex("#A89C90"), 2.4f, 6f, true, force);
            ChunkyCircle("button_close", 48, Hex("#DF7F74"), Hex("#B65A51"), 2.4f, 4f, force);
            // hạt cúc nảy trên lớp phủ chuyển cảnh
            ChunkyCircle("loading_dot_sage", 18, Hex("#86B57F"), Hex("#5F8F5A"), 1.8f, 2.5f, force);
            ChunkyCircle("loading_dot_blue", 18, Hex("#86AED3"), Hex("#5B84A6"), 1.8f, 2.5f, force);
            ChunkyCircle("loading_dot_mustard", 18, Hex("#EBBE5E"), Hex("#C9963A"), 1.8f, 2.5f, force);
            // chip bảng chọn màn (bản web: giấy viền mờ; màn đang chơi nền chip viền đậm; màn khóa mờ)
            Rounded("menu_chip", 40, 30, 9, Paper, WithAlpha(Ink, 0.25f), 1.3f, force);
            Rounded("menu_chip_current", 40, 30, 9, Chip, Ink, 2f, force);
            Rounded("menu_chip_locked", 40, 30, 9, Hex("#EFE8DE"), WithAlpha(Ink, 0.14f), 1.3f, force);

            // biểu tượng trắng viền mực, khung 40 × 40 pt
            Icon("icon_music", 40, 40, Music, White, force);
            Icon("icon_sound", 40, 40, Speaker, White, force);
            Icon("icon_vibrate", 40, 40, Vibrate, White, force);
            Icon("icon_retry", 40, 40, Retry, White, force);
            Icon("icon_home", 40, 40, House, White, force);
            Icon("icon_close", 24, 24, Cross, White, force);
            Icon("icon_slash", 40, 40, (x, y) => Segment(x, y, 7, 7, 33, 33, 5.2f), Hex("#D8645A"), force);
            Icon("icon_lock", 12, 14, Lock, Ink, force, 0f);
            File.WriteAllText(stamp, Version.ToString());
            AssetDatabase.SaveAssets();
        }

        public static Sprite Sprite(string name)
        {
            var sprite = AssetDatabase.LoadAssetAtPath<Sprite>($"{Folder}/{name}.png");
            if (sprite == null) throw new InvalidOperationException($"missing cozy UI sprite '{name}' (run GraphNode/Art/Redraw Cozy UI Sprites)");
            return sprite;
        }

        // ---------- hình biểu tượng (SDF, toạ độ pt, gốc trên trái, y hướng xuống) ----------

        private static float Music(float x, float y)
        {
            float heads = Mathf.Min(Ellipse(x, y, 13f, 30.5f, 5.6f, 4.4f, -0.35f), Ellipse(x, y, 28.5f, 27.5f, 5.6f, 4.4f, -0.35f));
            float stems = Mathf.Min(Segment(x, y, 17.6f, 29f, 17.6f, 10.5f, 3.2f), Segment(x, y, 33.1f, 26f, 33.1f, 7f, 3.2f));
            float beam = Segment(x, y, 17.6f, 10.8f, 33.1f, 7.3f, 5.2f);
            return Mathf.Min(heads, Mathf.Min(stems, beam));
        }

        private static float Speaker(float x, float y)
        {
            float body = Box(x, y, 9.5f, 20f, 4f, 5.6f, 1.2f);
            float cone = Polygon(x, y, new Vector2(12f, 14.4f), new Vector2(21f, 7f), new Vector2(21f, 33f), new Vector2(12f, 25.6f));
            float wave1 = Arc(x, y, 22f, 20f, 6.5f, -50f, 50f, 3f);
            float wave2 = Arc(x, y, 22f, 20f, 12.5f, -50f, 50f, 3f);
            return Mathf.Min(Mathf.Min(body, cone), Mathf.Min(wave1, wave2));
        }

        private static float Vibrate(float x, float y)
        {
            float phone = Mathf.Max(Box(x, y, 20f, 20f, 7.5f, 12.5f, 3f), -Box(x, y, 20f, 18.6f, 4.4f, 8.2f, 1f));
            float button = Circle(x, y, 20f, 29.4f, 1.3f);
            float left = Mathf.Min(Segment(x, y, 7f, 13f, 4f, 16.5f, 2.4f), Mathf.Min(Segment(x, y, 4f, 16.5f, 7f, 20f, 2.4f),
                Mathf.Min(Segment(x, y, 7f, 20f, 4f, 23.5f, 2.4f), Segment(x, y, 4f, 23.5f, 7f, 27f, 2.4f))));
            float right = Mathf.Min(Segment(x, y, 33f, 13f, 36f, 16.5f, 2.4f), Mathf.Min(Segment(x, y, 36f, 16.5f, 33f, 20f, 2.4f),
                Mathf.Min(Segment(x, y, 33f, 20f, 36f, 23.5f, 2.4f), Segment(x, y, 36f, 23.5f, 33f, 27f, 2.4f))));
            return Mathf.Min(Mathf.Max(phone, -button), Mathf.Min(left, right));
        }

        private static float Retry(float x, float y)
        {
            float arc = Arc(x, y, 20f, 21f, 11f, -60f, 220f, 5f);
            // đầu mũi tên ở đầu cung (góc -60°, phía trên phải), chỉ theo chiều kim đồng hồ ngược
            float head = Polygon(x, y, new Vector2(21.5f, 4.5f), new Vector2(33.5f, 8f), new Vector2(25.5f, 17.5f));
            return Mathf.Min(arc, head);
        }

        private static float House(float x, float y)
        {
            float roof = Polygon(x, y, new Vector2(20f, 5f), new Vector2(36.5f, 19.5f), new Vector2(3.5f, 19.5f));
            float walls = Box(x, y, 20f, 26f, 11f, 9f, 2f);
            float door = Box(x, y, 20f, 30f, 3.6f, 5.5f, 1.2f);
            float chimney = Box(x, y, 29f, 9.5f, 2.2f, 4.5f, 0.6f);
            return Mathf.Max(Mathf.Min(Mathf.Min(roof, walls), chimney), -door);
        }

        private static float Cross(float x, float y) =>
            Mathf.Min(Segment(x, y, 6.5f, 6.5f, 17.5f, 17.5f, 4.6f), Segment(x, y, 17.5f, 6.5f, 6.5f, 17.5f, 4.6f));

        private static float Lock(float x, float y)
        {
            float body = Box(x, y, 6f, 10f, 5.2f, 3.8f, 1.2f);
            float shackle = Mathf.Min(Arc(x, y, 6f, 5.6f, 3.2f, 180f, 360f, 1.7f),
                Mathf.Min(Segment(x, y, 2.8f, 5.6f, 2.8f, 7f, 1.7f), Segment(x, y, 9.2f, 5.6f, 9.2f, 7f, 1.7f)));
            return Mathf.Min(body, shackle);
        }

        // ---------- hàm khoảng cách ----------

        private static float Circle(float x, float y, float cx, float cy, float r) => Mathf.Sqrt((x - cx) * (x - cx) + (y - cy) * (y - cy)) - r;

        private static float Ellipse(float x, float y, float cx, float cy, float rx, float ry, float angle)
        {
            float c = Mathf.Cos(angle), s = Mathf.Sin(angle);
            float dx = x - cx, dy = y - cy;
            float u = (dx * c + dy * s) / rx, v = (-dx * s + dy * c) / ry;
            return (Mathf.Sqrt(u * u + v * v) - 1f) * Mathf.Min(rx, ry);
        }

        private static float Box(float x, float y, float cx, float cy, float hx, float hy, float r)
        {
            float qx = Mathf.Abs(x - cx) - (hx - r), qy = Mathf.Abs(y - cy) - (hy - r);
            float ox = Mathf.Max(qx, 0f), oy = Mathf.Max(qy, 0f);
            return Mathf.Sqrt(ox * ox + oy * oy) + Mathf.Min(Mathf.Max(qx, qy), 0f) - r;
        }

        private static float Segment(float x, float y, float ax, float ay, float bx, float by, float thickness)
        {
            float px = x - ax, py = y - ay, dx = bx - ax, dy = by - ay;
            float h = Mathf.Clamp01((px * dx + py * dy) / Mathf.Max(1e-6f, dx * dx + dy * dy));
            float ex = px - dx * h, ey = py - dy * h;
            return Mathf.Sqrt(ex * ex + ey * ey) - thickness * 0.5f;
        }

        // cung tròn dày, đầu bo tròn; góc tính theo độ, 0° hướng phải, tăng theo chiều kim đồng hồ (y hướng xuống)
        private static float Arc(float x, float y, float cx, float cy, float r, float fromDeg, float toDeg, float thickness)
        {
            float angle = Mathf.Atan2(y - cy, x - cx) * Mathf.Rad2Deg;
            float a = Mathf.Repeat(angle - fromDeg, 360f), span = toDeg - fromDeg;
            if (a <= span) return Mathf.Abs(Mathf.Sqrt((x - cx) * (x - cx) + (y - cy) * (y - cy)) - r) - thickness * 0.5f;
            float f = fromDeg * Mathf.Deg2Rad, t = toDeg * Mathf.Deg2Rad;
            return Mathf.Min(Circle(x, y, cx + Mathf.Cos(f) * r, cy + Mathf.Sin(f) * r, thickness * 0.5f),
                Circle(x, y, cx + Mathf.Cos(t) * r, cy + Mathf.Sin(t) * r, thickness * 0.5f));
        }

        // đa giác lồi theo chiều kim đồng hồ hay ngược đều được (lấy max khoảng cách tới các cạnh)
        private static float Polygon(float x, float y, params Vector2[] points)
        {
            float area = 0f;
            for (int i = 0; i < points.Length; i++)
            {
                var a = points[i]; var b = points[(i + 1) % points.Length];
                area += a.x * b.y - b.x * a.y;
            }
            float sign = area > 0f ? 1f : -1f, d = float.MinValue;
            for (int i = 0; i < points.Length; i++)
            {
                var a = points[i]; var b = points[(i + 1) % points.Length];
                var n = new Vector2(b.y - a.y, a.x - b.x).normalized * sign;
                d = Mathf.Max(d, Vector2.Dot(new Vector2(x, y) - a, n));
            }
            return d;
        }

        // ---------- dựng ảnh ----------

        private static void Icon(string name, int w, int h, Func<float, float, float> shape, Color fill, bool force, float stroke = 1.6f)
        {
            Paint(name, w, h, Vector4.zero, force, (x, y) =>
            {
                float d = shape(x, y);
                if (d <= 0f) return fill;
                return stroke > 0f && d <= stroke ? Ink : Color.clear;
            });
        }

        private static void Rounded(string name, int w, int h, float r, Color fill, Color stroke, float strokeWidth, bool force)
        {
            var border = Vector4.one * (r + strokeWidth + 1f) * Scale;
            Paint(name, w, h, border, force, (x, y) =>
            {
                float d = Box(x, y, w * 0.5f, h * 0.5f, w * 0.5f, h * 0.5f, r);
                if (d > 0f) return Color.clear;
                return d > -strokeWidth ? Over(stroke, fill) : fill;
            });
        }

        private static void Chunky(string name, int w, int h, float r, Color fill, Color depthColor, float strokeWidth, float depth,
            bool shine, bool force)
        {
            // biên dưới gồm cả phần đáy dày; biên trên gồm góc và vệt sáng
            var border = new Vector4(r + strokeWidth + 1f, r + depth + strokeWidth + 1f, r + strokeWidth + 1f, r + strokeWidth + 1f) * Scale;
            Paint(name, w, h, border, force, (x, y) =>
            {
                float d = Box(x, y, w * 0.5f, h * 0.5f, w * 0.5f, h * 0.5f, r);
                if (d > 0f) return Color.clear;
                if (d > -strokeWidth) return Ink;
                // thân sáng là hình bo tròn nhỏ hơn, nằm trên phần đáy sẫm
                float top = Box(x, y, w * 0.5f, (h - depth) * 0.5f, w * 0.5f - strokeWidth, (h - depth) * 0.5f - strokeWidth, r - strokeWidth);
                var c = top <= 0f ? fill : depthColor;
                if (shine && top <= 0f && Segment(x, y, r * 0.55f, strokeWidth + 4.5f, r * 1.15f, strokeWidth + 4.5f, 3.4f) <= 0f)
                    c = Color.Lerp(c, White, 0.55f);
                return c;
            });
        }

        private static void ChunkyCircle(string name, int size, Color fill, Color depthColor, float strokeWidth, float depth, bool force)
        {
            float r = size * 0.5f;
            Paint(name, size, size, Vector4.zero, force, (x, y) =>
            {
                float d = Circle(x, y, r, r, r);
                if (d > 0f) return Color.clear;
                if (d > -strokeWidth) return Ink;
                float top = Circle(x, y, r, r - depth * 0.5f, r - strokeWidth - depth * 0.5f);
                var c = top <= 0f ? fill : depthColor;
                if (top <= 0f && Segment(x, y, r * 0.55f, r * 0.42f, r * 0.8f, r * 0.3f, 3f) <= 0f) c = Color.Lerp(c, White, 0.55f);
                return c;
            });
        }

        private static void Paint(string name, int width, int height, Vector4 border, bool force, Func<float, float, Color> sample)
        {
            string path = $"{Folder}/{name}.png";
            if (!force && File.Exists(path)) return;
            var texture = new Texture2D(width * Scale, height * Scale, TextureFormat.RGBA32, false);
            var pixels = new Color32[texture.width * texture.height];
            for (int y = 0; y < texture.height; y++)
            for (int x = 0; x < texture.width; x++)
            {
                var sum = Color.clear;
                for (int sy = 0; sy < Samples; sy++)
                for (int sx = 0; sx < Samples; sx++)
                {
                    var color = sample((x + (sx + 0.5f) / Samples) / Scale, (y + (sy + 0.5f) / Samples) / Scale);
                    sum.r += color.r * color.a; sum.g += color.g * color.a; sum.b += color.b * color.a; sum.a += color.a;
                }
                float alpha = sum.a / (Samples * Samples);
                pixels[(texture.height - y - 1) * texture.width + x] = sum.a > 0 ? new Color(sum.r / sum.a, sum.g / sum.a, sum.b / sum.a, alpha) : Color.clear;
            }
            texture.SetPixels32(pixels);
            texture.Apply();
            File.WriteAllBytes(path, texture.EncodeToPNG());
            UnityEngine.Object.DestroyImmediate(texture);
            AssetDatabase.ImportAsset(path, ImportAssetOptions.ForceSynchronousImport);
            var importer = (TextureImporter)AssetImporter.GetAtPath(path);
            importer.textureType = TextureImporterType.Sprite;
            importer.spriteImportMode = SpriteImportMode.Single;
            importer.spritePixelsPerUnit = Scale;
            border.x = Mathf.Min(border.x, width * Scale * 0.5f - 1f);
            border.z = Mathf.Min(border.z, width * Scale * 0.5f - 1f);
            border.y = Mathf.Min(border.y, height * Scale - border.w - 2f);
            border.w = Mathf.Min(border.w, height * Scale - border.y - 2f);
            importer.spriteBorder = border;
            importer.alphaIsTransparency = true;
            importer.mipmapEnabled = false;
            importer.filterMode = FilterMode.Bilinear;
            importer.textureCompression = TextureImporterCompression.Uncompressed;
            importer.SaveAndReimport();
        }

        private static Color Over(Color top, Color bottom)
        {
            float a = top.a + bottom.a * (1f - top.a);
            if (a <= 0f) return Color.clear;
            var c = (top * top.a + bottom * bottom.a * (1f - top.a)) / a;
            c.a = a;
            return c;
        }

        private static Color WithAlpha(Color c, float a) { c.a = a; return c; }

        private static Color Hex(string value) { ColorUtility.TryParseHtmlString(value, out var color); return color; }
    }
}
