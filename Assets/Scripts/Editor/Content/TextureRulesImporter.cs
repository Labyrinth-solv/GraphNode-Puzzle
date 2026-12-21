using System.IO;
using UnityEditor;
using UnityEngine;

namespace GraphNode.Editor.Content
{
    /// <summary>
    /// Áp <see cref="TextureImportRules"/> mỗi khi Unity nhập ảnh. Thay cho các thiết lập ghi cứng trong code trước đây
    /// (WebDemoSpriteImporter). Thư mục chưa có quy tắc thì không đụng tới.
    /// </summary>
    public sealed class TextureRulesImporter : AssetPostprocessor
    {
        private void OnPreprocessTexture()
        {
            var rules = TextureImportRules.Load();
            var rule = rules != null ? rules.Find(assetPath) : null;
            if (rule == null) return;
            var ti = (TextureImporter)assetImporter;
            ti.textureType = TextureImporterType.Sprite;
            ti.spriteImportMode = SpriteImportMode.Single;
            ti.spritePixelsPerUnit = rule.pixelsPerUnit;
            ti.mipmapEnabled = rule.mipmaps;
            ti.alphaIsTransparency = true;
            ti.filterMode = rule.mipmaps ? rule.filterMode : (rule.filterMode == FilterMode.Trilinear ? FilterMode.Bilinear : rule.filterMode);
            ti.wrapMode = TextureWrapMode.Clamp;
            ti.textureCompression = TextureImporterCompression.Uncompressed;
            var settings = new TextureImporterSettings();
            ti.ReadTextureSettings(settings);
            settings.spriteMeshType = SpriteMeshType.FullRect;
            settings.spriteAlignment = (int)SpriteAlignment.Center;
            ti.SetTextureSettings(settings);
            ti.spriteBorder = rule.BorderFor(assetPath);
            foreach (var platform in new[] { "Android", "iPhone" })
            {
                var p = ti.GetPlatformTextureSettings(platform);
                p.overridden = true;
                p.format = rule.mobileFormat;
                p.maxTextureSize = 2048;
                ti.SetPlatformTextureSettings(p);
            }
        }

        // ---------- công cụ ----------

        /// <summary>
        /// Tạo asset quy tắc mặc định nếu chưa có: thư mục WebDemo giữ đúng thiết lập cũ (PPU 100 cho sprite Canvas, 3 cho
        /// sprite thế giới, viền cắt 9 phần) và thêm mipmap trilinear, lề trong suốt 4 px cho khung có thể bị xoay.
        /// </summary>
        [MenuItem("GraphNode/Content/Create Texture Import Rules")]
        public static void CreateDefault()
        {
            if (TextureImportRules.Load() != null) { Debug.Log("[GraphNode] Texture import rules already exist"); return; }
            var rules = ScriptableObject.CreateInstance<TextureImportRules>();
            var canvas = new TextureImportRules.Rule
            {
                name = "WebDemo UI (Canvas)",
                folder = "Assets/Art/Sprites/WebDemo/",
                namePrefixes = new[] { "ui_", "bar_", "slot_" },
                pixelsPerUnit = 100f,
                mobileFormat = TextureImporterFormat.ASTC_4x4,
                paddingPx = 4
            };
            canvas.paddedFiles.AddRange(new[] { "ui_card", "ui_card_outlined" });
            canvas.borders.Add(new TextureImportRules.NamedBorder { file = "bar_fill", border = new Vector4(24, 0, 24, 0) });
            canvas.borders.Add(new TextureImportRules.NamedBorder { file = "bar_back", border = new Vector4(39, 0, 39, 0) });
            canvas.borders.Add(new TextureImportRules.NamedBorder { file = "bar_frame", border = new Vector4(39, 0, 39, 0) });
            canvas.borders.Add(new TextureImportRules.NamedBorder { file = "ui_card", border = new Vector4(60, 60, 60, 60) });
            canvas.borders.Add(new TextureImportRules.NamedBorder { file = "ui_card_outlined", border = new Vector4(60, 60, 60, 60) });
            var world = new TextureImportRules.Rule
            {
                name = "WebDemo world sprites (1 unit = 1 pt)",
                folder = "Assets/Art/Sprites/WebDemo/",
                pixelsPerUnit = 3f,
                mobileFormat = TextureImporterFormat.ASTC_4x4
            };
            rules.rules.Add(canvas);
            rules.rules.Add(world);
            DefaultConfigCreatorFolders.Ensure(Path.GetDirectoryName(TextureImportRules.DefaultPath).Replace('\\', '/'));
            AssetDatabase.CreateAsset(rules, TextureImportRules.DefaultPath);
            AssetDatabase.SaveAssets();
            Debug.Log("[GraphNode] Texture import rules created at " + TextureImportRules.DefaultPath);
        }

        /// <summary>
        /// Thêm lề trong suốt cho các ảnh quy tắc yêu cầu (bỏ qua ảnh đã có lề), rồi nhập lại mọi ảnh thuộc thư mục có quy
        /// tắc. Lề giúp mép khung có điểm ảnh trong suốt để lọc ảnh làm mềm khi xoay hay thu nhỏ.
        /// </summary>
        [MenuItem("GraphNode/Content/Apply Texture Import Rules")]
        public static void Apply()
        {
            var rules = TextureImportRules.Load();
            if (rules == null) { Debug.LogError("[GraphNode] Run GraphNode/Content/Create Texture Import Rules first"); return; }
            int padded = 0, reimported = 0;
            foreach (string guid in AssetDatabase.FindAssets("t:Texture2D", new[] { "Assets/Art" }))
            {
                string path = AssetDatabase.GUIDToAssetPath(guid);
                var rule = rules.Find(path);
                if (rule == null) continue;
                if (rule.WantsPadding(path) && Pad(path, rule.paddingPx)) padded++;
                AssetDatabase.ImportAsset(path, ImportAssetOptions.ForceUpdate);
                reimported++;
            }
            AssetDatabase.SaveAssets();
            Debug.Log($"[GraphNode] Texture import rules applied: {reimported} reimported, {padded} padded");
        }

        // thêm lề trong suốt p px nếu mép ảnh chưa trong suốt hết
        private static bool Pad(string path, int p)
        {
            var bytes = File.ReadAllBytes(path);
            var src = new Texture2D(2, 2, TextureFormat.RGBA32, false);
            try
            {
                if (!src.LoadImage(bytes)) return false;
                if (EdgeIsClear(src, p)) return false;
                int w = src.width, h = src.height;
                var dst = new Texture2D(w + 2 * p, h + 2 * p, TextureFormat.RGBA32, false);
                try
                {
                    var clear = new Color32[dst.width * dst.height];
                    dst.SetPixels32(clear);
                    dst.SetPixels32(p, p, w, h, src.GetPixels32());
                    dst.Apply(false);
                    File.WriteAllBytes(path, dst.EncodeToPNG());
                }
                finally { Object.DestroyImmediate(dst); }
                return true;
            }
            finally { Object.DestroyImmediate(src); }
        }

        private static bool EdgeIsClear(Texture2D t, int p)
        {
            var px = t.GetPixels32();
            int w = t.width, h = t.height;
            for (int y = 0; y < h; y++)
            for (int x = 0; x < w; x++)
            {
                bool edge = x < p || y < p || x >= w - p || y >= h - p;
                if (edge && px[y * w + x].a > 0) return false;
            }
            return true;
        }
    }
}
