using System;
using System.IO;
using TMPro;
using UnityEditor;
using UnityEngine;
using UnityEngine.TextCore.LowLevel;

namespace GraphNode.Editor.Content
{
    /// <summary>Sprite 3x và font SDF từ hình học/màu của drawTop() web-v2; không lấy ảnh chụp làm texture.</summary>
    public static class WebV2HeaderAssets
    {
        public const string Folder = "Assets/Art/Sprites/WebV2Header";
        public const string FontFolder = "Assets/Art/Fonts/Baloo2/TMP";
        private static readonly Color Ink = Hex("#4A3B35");
        private const int Scale = 3, Samples = 4;

        public static void Ensure()
        {
            DefaultConfigCreatorFolders.Ensure(Folder);
            Rounded("level_chip", 90, 32, 16, Hex("#F1E1CF"), 0);
            Rounded("tier_easy", 70, 26, 13, Hex("#589C69"), 1.6f);
            Rounded("tier_medium", 70, 26, 13, Hex("#5B84A6"), 1.6f);
            Rounded("tier_hard", 70, 26, 13, Hex("#D47420"), 1.6f);
            Rounded("tier_hell", 70, 26, 13, Hex("#C83226"), 1.6f);
            Rounded("settings_button", 44, 44, 14, Hex("#FFFDF8"), 2.2f);
            Rounded("menu_card", 60, 60, 16, Hex("#FFFDF8"), 2f);
            Paint("dropdown_arrow", 10, 6, Vector4.zero, (x, y) =>
                Mathf.Abs(x - 5f) <= 5f * (1f - y / 6f) ? Ink : Color.clear);
            Paint("gear", 20, 20, Vector4.zero, (x, y) =>
            {
                x -= 10; y -= 10;
                float angle = Mathf.Repeat(Mathf.Atan2(y, x), Mathf.PI * 2f);
                float radius = ((int)(angle / (Mathf.PI / 8f)) % 2 == 0) ? 10f : 7.8f;
                float distance = Mathf.Sqrt(x * x + y * y);
                return distance <= radius && distance >= 3.6f ? Ink : Color.clear;
            });
            Paint("sound_muted", 18, 18, Vector4.zero, (x, y) =>
            {
                if (Vector2.Distance(new Vector2(x, y), new Vector2(9, 9)) > 9) return Color.clear;
                if (Mathf.Abs(y - x) < 0.9f && x > 3 && x < 15) return Color.white;
                return Hex("#D4837C");
            });
            EnsureFont("ExtraBold");
            EnsureFont("SemiBold");
            AssetDatabase.SaveAssets();
        }

        public static TMP_FontAsset Font(string weight) => AssetDatabase.LoadAssetAtPath<TMP_FontAsset>($"{FontFolder}/WebV2Header-{weight} SDF.asset");
        public static Sprite Sprite(string name) => AssetDatabase.LoadAssetAtPath<Sprite>($"{Folder}/{name}.png");

        private static void EnsureFont(string weight)
        {
            string path = $"{FontFolder}/WebV2Header-{weight} SDF.asset";
            if (AssetDatabase.LoadAssetAtPath<TMP_FontAsset>(path) != null) return;
            var source = AssetDatabase.LoadAssetAtPath<UnityEngine.Font>($"Assets/Art/Fonts/Baloo2/static/Baloo2-{weight}.ttf");
            var font = TMP_FontAsset.CreateFontAsset(source, 90, 9, GlyphRenderMode.SDFAA, 1024, 1024, AtlasPopulationMode.Dynamic, true);
            font.name = $"WebV2Header-{weight} SDF";
            AssetDatabase.CreateAsset(font, path);
            font.atlasTextures[0].name = font.name + " Atlas";
            AssetDatabase.AddObjectToAsset(font.atlasTextures[0], font);
            font.material.name = font.name + " Material";
            AssetDatabase.AddObjectToAsset(font.material, font);
            font.TryAddCharacters("Màn 1234567890 ĐỊA NGỤC DỄ TRUNG BÌNH KHÓ Vừa Ghép thành phẩm Chiếc hộp Thân mèo Đầu mèo Kem ốc quế Cupcake Vịt vàng Nấm đỏ Hạt dẻ Hướng dương Bonsai Dâu tây sô-cô-la ·");
            EditorUtility.SetDirty(font);
        }

        private static void Rounded(string name, int width, int height, float radius, Color fill, float stroke)
        {
            var border = Vector4.one * (radius + 1f) * Scale;
            Paint(name, width, height, border, (x, y) =>
            {
                float d = RoundDistance(x, y, width, height, radius);
                if (d > 0) return Color.clear;
                return stroke > 0 && d > -stroke ? Ink : fill;
            });
        }

        private static float RoundDistance(float x, float y, float w, float h, float r)
        {
            float qx = Mathf.Abs(x - w * 0.5f) - (w * 0.5f - r);
            float qy = Mathf.Abs(y - h * 0.5f) - (h * 0.5f - r);
            return Mathf.Sqrt(Mathf.Max(qx, 0) * Mathf.Max(qx, 0) + Mathf.Max(qy, 0) * Mathf.Max(qy, 0)) + Mathf.Min(Mathf.Max(qx, qy), 0) - r;
        }

        private static void Paint(string name, int width, int height, Vector4 border, Func<float, float, Color> sample)
        {
            string path = $"{Folder}/{name}.png";
            if (File.Exists(path)) return;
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
            texture.SetPixels32(pixels); texture.Apply();
            File.WriteAllBytes(path, texture.EncodeToPNG());
            UnityEngine.Object.DestroyImmediate(texture);
            AssetDatabase.ImportAsset(path, ImportAssetOptions.ForceSynchronousImport);
            var importer = (TextureImporter)AssetImporter.GetAtPath(path);
            importer.textureType = TextureImporterType.Sprite;
            importer.spriteImportMode = SpriteImportMode.Single;
            importer.spritePixelsPerUnit = Scale;
            // Không để hai biên 9-slice chồng nhau ở pill thấp.
            border.x = border.z = Mathf.Min(border.x, width * Scale * 0.5f - 1f);
            border.y = border.w = Mathf.Min(border.y, height * Scale * 0.5f - 1f);
            importer.spriteBorder = border;
            importer.alphaIsTransparency = true;
            importer.mipmapEnabled = false;
            importer.filterMode = FilterMode.Bilinear;
            importer.textureCompression = TextureImporterCompression.Uncompressed;
            importer.SaveAndReimport();
        }

        private static Color Hex(string value) { ColorUtility.TryParseHtmlString(value, out var color); return color; }
    }
}
