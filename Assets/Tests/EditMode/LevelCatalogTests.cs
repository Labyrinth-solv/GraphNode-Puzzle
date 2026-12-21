using GraphNode.Data.Definitions;
using NUnit.Framework;
using UnityEditor;

namespace GraphNode.Tests.EditMode
{
    /// <summary>
    /// Catalog của bản 1.0: 10 sản phẩm (Kem và Mèo trong hộp từ web-v2, 7 sản phẩm products-v1, Khinh khí cầu của
    /// products-hell-v1), 30 mảnh theo thứ tự chương,
    /// mảnh nào cũng đọc được và có vải trong FabricCatalog; mảnh kế đi hết sản phẩm rồi sang sản phẩm sau, hết danh sách thì quay về đầu.
    /// </summary>
    public sealed class LevelCatalogTests
    {
        private static LevelCatalog Catalog => AssetDatabase.LoadAssetAtPath<LevelCatalog>("Assets/Content/Levels/LevelCatalog.asset");
        private static FabricCatalog Fabrics => AssetDatabase.LoadAssetAtPath<FabricCatalog>("Assets/Content/Fabrics/FabricCatalog.asset");

        [Test]
        public void Catalog_HasTheApprovedSet_InPlayOrder()
        {
            var c = Catalog;
            Assert.AreEqual(30, c.Levels.Count);
            Assert.AreEqual("scoop", c.Levels[0].id);
            Assert.AreEqual("snail_leaf", c.Levels[2].id);
            Assert.AreEqual("whale_fin", c.Levels[16].id);
            Assert.AreEqual("catbox_head", c.Levels[26].id);
            Assert.AreEqual("balloon_envelope", c.Levels[27].id);
            Assert.AreEqual("balloon_bunting", c.Levels[29].id);
            Assert.AreEqual(2, c.PieceCount("icecream"));
            foreach (var p in new[] { "snail", "peartote", "cloudpillow", "teacozy", "whale", "owl", "catbox", "balloon" }) Assert.AreEqual(3, c.PieceCount(p), p);
            Assert.AreEqual(4, c.PieceCount("stocking"));
            foreach (var old in new[] { "cupcake", "duck", "mushroom", "acorn", "sunflower", "bonsai", "strawberry" })
                Assert.AreEqual(0, c.PieceCount(old), "replaced product must not ship: " + old);
            Assert.AreEqual(0, c.PieceCount("knitset"), "H2 was rejected and must not ship");
        }

        [Test]
        public void NextLevel_WalksPiecesThenProducts_AndWraps()
        {
            var c = Catalog;
            Assert.AreEqual("cone", c.NextLevelId("scoop"));
            Assert.AreEqual("snail_leaf", c.NextLevelId("cone"));
            Assert.AreEqual("stocking_leg", c.NextLevelId("whale_fin"));
            Assert.AreEqual("owl_branch", c.NextLevelId("stocking_toe"));
            Assert.AreEqual("catbox_box", c.NextLevelId("owl_face"));
            Assert.AreEqual("balloon_envelope", c.NextLevelId("catbox_head"));
            Assert.AreEqual("scoop", c.NextLevelId("balloon_bunting"));
            Assert.AreEqual("scoop", c.NextLevelId("unknown"), "unknown id restarts from the first level");
        }

        [Test]
        public void EveryLevel_LoadsAndHasAFabric()
        {
            var c = Catalog;
            var f = Fabrics;
            foreach (var e in c.Levels)
            {
                Assert.IsTrue(c.TryLoad(e.id, out var level, out var info), e.id);
                Assert.AreEqual(e.productId, info.ProductId);
                Assert.AreEqual(e.slotIndex, info.SlotIndex);
                Assert.Greater(level.NodeCount, 2);
                Assert.IsTrue(f.TryGet(info.FabricId, out _), $"fabric for {e.id}");
            }
        }
    }
}
