using GraphNode.Editor.Content;
using NUnit.Framework;
using UnityEditor;
using UnityEngine;

namespace GraphNode.Tests.EditMode
{
    /// <summary>
    /// Ảnh UI nhập theo <see cref="TextureImportRules"/>: mipmap trilinear để thu nhỏ không răng cưa, khung có thể xoay có
    /// lề trong suốt và viền cắt 9 phần cộng đúng phần lề, ảnh không thêm lề giữ viền cũ.
    /// </summary>
    public sealed class TextureImportRulesTests
    {
        private const string Folder = "Assets/Art/Sprites/WebDemo/";

        private static TextureImporter Importer(string file) => (TextureImporter)AssetImporter.GetAtPath(Folder + file + ".png");

        [Test]
        public void RulesAsset_Exists()
        {
            Assert.NotNull(TextureImportRules.Load(), "run GraphNode/Content/Create Texture Import Rules");
        }

        [TestCase("ui_card_outlined", 100f, 64f)]
        [TestCase("ui_card", 100f, 64f)]
        [TestCase("bar_back", 100f, 39f)]
        [TestCase("slot_empty", 100f, 0f)]
        [TestCase("node_free", 3f, 0f)]
        public void Sprite_HasRuleSettings(string file, float ppu, float leftBorder)
        {
            var ti = Importer(file);
            Assert.NotNull(ti, file);
            Assert.IsTrue(ti.mipmapEnabled, $"{file}: mipmaps");
            Assert.AreEqual(FilterMode.Trilinear, ti.filterMode, $"{file}: trilinear");
            Assert.AreEqual(ppu, ti.spritePixelsPerUnit, 1e-4f, $"{file}: pixels per unit");
            Assert.AreEqual(leftBorder, ti.spriteBorder.x, 1e-4f, $"{file}: 9-slice border");
        }

        [TestCase("ui_card_outlined")]
        [TestCase("ui_card")]
        public void RotatableFrame_HasTransparentMargin(string file)
        {
            var tex = new Texture2D(2, 2);
            try
            {
                Assert.IsTrue(tex.LoadImage(System.IO.File.ReadAllBytes(Folder + file + ".png")));
                var px = tex.GetPixels32();
                int w = tex.width, h = tex.height;
                for (int y = 0; y < h; y++)
                for (int x = 0; x < w; x++)
                    if (x < 4 || y < 4 || x >= w - 4 || y >= h - 4)
                        Assert.AreEqual(0, px[y * w + x].a, $"{file}: edge pixel {x},{y} is transparent");
            }
            finally { Object.DestroyImmediate(tex); }
        }
    }
}
