using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using GraphNode.Core.Geometry;
using GraphNode.Core.Levels;
using GraphNode.Core.Session;
using GraphNode.Data.Configs;
using GraphNode.Data.Definitions;
using GraphNode.Meta.Sewing;
using Newtonsoft.Json.Linq;
using NUnit.Framework;
using UnityEditor;
using UnityEngine;

namespace GraphNode.Tests.EditMode
{
    /// <summary>
    /// 25 mảnh của các nguồn tự thiết kế nhập bằng Tools/ProductsV1 (7 sản phẩm products-v1, Khinh khí cầu của
    /// products-hell-v1; H2 bị từ chối): qua cổng nội dung mới trong lõi Unity, khớp số đo lúc thiết kế (shapes.json) và có
    /// prefab màn may đủ lớp decor như manifest art.
    /// </summary>
    public sealed class ProductsV1ContentTests
    {
        // nguồn → thư mục art màn may (SOURCES trong Tools/ProductsV1/chapters.js)
        private static readonly (string source, string art)[] Sources =
        {
            ("products-v1", "SewingProductsV1"),
            ("products-hell-v1", "SewingProductsHellV1"),
        };

        // Sản phẩm đã nhập: có trong nguồn và trong thứ tự chương (H2 của products-hell-v1 bị từ chối nên không có).
        private static List<(JObject product, string art)> Shipped()
        {
            var order = ((JArray)JObject.Parse(File.ReadAllText("Assets/Content/Products/chapter-order.json"))["chapters"])
                .Select(c => (string)c["productId"]).ToHashSet();
            var list = new List<(JObject, string)>();
            foreach (var (source, art) in Sources)
                foreach (JObject p in (JArray)JObject.Parse(File.ReadAllText(Path.Combine(Application.dataPath, $"../Prototype/{source}/shapes.json")))["products"])
                    if (order.Contains((string)p["id"])) list.Add((p, art));
            return list;
        }

        private static IEnumerable<string> Pieces() => Shipped().SelectMany(s => (JArray)s.product["pieces"]).Select(pc => (string)pc["id"]);

        private static IEnumerable<string> Products() => Shipped().Select(s => (string)s.product["id"]);

        private static JObject Piece(string id) =>
            Shipped().SelectMany(s => (JArray)s.product["pieces"]).Cast<JObject>().First(pc => (string)pc["id"] == id);

        private static JObject Override(string id) =>
            ((JArray)JObject.Parse(File.ReadAllText("Assets/Content/Products/chapter-order.json"))["tierOverrides"])
                .Cast<JObject>().FirstOrDefault(o => (string)o["levelId"] == id);

        private static PuzzleState State(string id)
        {
            var catalog = AssetDatabase.LoadAssetAtPath<LevelCatalog>("Assets/Content/Levels/LevelCatalog.asset");
            Assert.IsTrue(catalog.TryLoad(id, out LevelModel level), id + " is in the level catalog");
            var balance = AssetDatabase.LoadAssetAtPath<GameplayBalanceConfig>("Assets/Content/Configs/GameplayBalanceConfig.asset");
            return new PuzzleState(level, balance.ToPuzzleConfig(level));
        }

        [TestCaseSource(nameof(Pieces))]
        public void Level_PassesValidator_AndMatchesDesignMetrics(string id)
        {
            var s = State(id);
            var report = LevelValidator.Validate(s.Level, ValidatorParams.ForLevel(s.Level));
            Assert.IsFalse(report.HasErrors, string.Join("\n", report.Issues));
            var metrics = Piece(id)["metrics"];
            Assert.Less(s.Score, s.Level.WinThreshold, "start must not already win");
            // mảnh hard/hell đã duyệt giữ đúng vị trí đầu lúc duyệt (cùng luật tier); mảnh medium và mảnh đổi tier được trình
            // sinh Unity sinh lại theo luật tier trong đặc tả, validator ở trên đã kiểm khoảng điểm của tier đó
            var o = Override(id);
            if (o == null && (s.Level.Difficulty == Difficulty.Hard || s.Level.Difficulty == Difficulty.Hell))
                Assert.AreEqual((float)metrics["startIou"], s.Score, 0.02f, id + ": start score");
            Assert.AreEqual(o != null ? (float)o["winThreshold"] : (float)Piece(id)["winThreshold"], s.Level.WinThreshold, 1e-6f);
        }

        [TestCaseSource(nameof(Pieces))]
        public void Level_WinsThroughPinAndBendInput_ButNotOnPinsAlone(string id)
        {
            var s = State(id);
            for (int i = 0; i < s.Level.NodeCount; i++)
            {
                if (s.Level.Locked[i]) continue;
                s.BeginNodeDrag(i);
                s.DragNode(s.Level.Solution[i] + new Float2(0.006f, -0.004f));
                Assert.IsTrue(s.EndNodeDrag(false, true).Snapped, $"{id}: node {i}");
            }
            Assert.IsTrue(s.Pins.AllFilled);
            if (s.Level.BendFree.Length > 0) Assert.IsFalse(s.Won, $"{id}: pins alone reach {s.Score:P2}, threshold {s.Level.WinThreshold:P0}");
            foreach (int k in s.Level.BendFree)
            {
                if (s.Won) break;
                Assert.IsTrue(s.Pins.TryGetEdgeTarget(k, s.Positions, s.FoldLine, out float h));
                var a = s.Positions[s.Topology.RingNode(k)];
                var b = s.Positions[s.Topology.RingNode((k + 1) % s.Topology.RingLength)];
                var mid = Float2.Lerp(a, b, 0.5f); var t = (b - a).Normalized();
                s.BeginEdgeDrag(k, mid, 0.5f);
                s.DragEdge(mid + new Float2(-t.Y, t.X) * (h - s.Bends[k]));
                s.EndEdgeDrag(false, true);
            }
            Assert.IsTrue(s.Won, $"{id}: score {s.Score:P2}, threshold {s.Level.WinThreshold:P0}");
        }

        // Phân bổ độ khó bộ 1.0 (chốt 2026-12-21): mảnh đổi tier mang đúng tier/ngưỡng mới và qua cả cổng của tier mới
        // (validator không còn cảnh báo nào, kể cả khoảng điểm đầu của tier).
        [Test]
        public void TierOverrides_AreAppliedAndPassNewTierGate()
        {
            var catalog = AssetDatabase.LoadAssetAtPath<LevelCatalog>("Assets/Content/Levels/LevelCatalog.asset");
            var overrides = ((JArray)JObject.Parse(File.ReadAllText("Assets/Content/Products/chapter-order.json"))["tierOverrides"]).Cast<JObject>().ToList();
            CollectionAssert.AreEquivalent(new[] { "scoop", "cone", "tote_bag", "tote_handle", "tote_pear", "cloud_body", "cloud_moon",
                "cloud_star", "cozy_dome", "cozy_spout", "cozy_bud" }, overrides.Select(o => (string)o["levelId"]));
            foreach (var o in overrides)
            {
                string id = (string)o["levelId"];
                Assert.IsTrue(catalog.TryLoad(id, out LevelModel level), id);
                Assert.AreEqual((string)o["difficulty"], level.Difficulty.ToString().ToLowerInvariant(), id);
                Assert.AreEqual((float)o["winThreshold"], level.WinThreshold, 1e-6f, id);
                var report = LevelValidator.Validate(level, ValidatorParams.ForLevel(level));
                Assert.IsEmpty(report.Issues, id + ": " + string.Join("\n", report.Issues));
            }
            Assert.AreEqual(new[] { 2, 3, 19, 6 }, new[] { Difficulty.Easy, Difficulty.Medium, Difficulty.Hard, Difficulty.Hell }
                .Select(d => catalog.Levels.Count(e => catalog.TryLoad(e.id, out LevelModel l) && l.Difficulty == d)).ToArray());
        }

        // H1 Khinh khí cầu (products-hell-v1, duyệt 2026-12-21): đủ cổng hell trong validator (≥8 node kéo, 2 ghim khóa cách
        // ≥0,25, ≥3 cạnh uốn, ngưỡng 98%), không còn cảnh báo, nền sân khấu theo STAGE_OVERRIDES; H2 bị từ chối không có mặt.
        [Test]
        public void HellBalloon_PassesHellGate_AndRejectedKnitsetIsAbsent()
        {
            var catalog = AssetDatabase.LoadAssetAtPath<LevelCatalog>("Assets/Content/Levels/LevelCatalog.asset");
            foreach (string id in new[] { "balloon_envelope", "balloon_basket", "balloon_bunting" })
            {
                Assert.IsTrue(catalog.TryLoad(id, out LevelModel level), id);
                Assert.AreEqual(Difficulty.Hell, level.Difficulty, id);
                Assert.AreEqual(0.98f, level.WinThreshold, 1e-6f, id);
                Assert.GreaterOrEqual(level.Locked.Count(l => !l), 8, id);
                Assert.GreaterOrEqual(level.Locked.Count(l => l), 2, id);
                Assert.GreaterOrEqual(level.BendFree.Length, 3, id);
                var report = LevelValidator.Validate(level, ValidatorParams.ForLevel(level));
                Assert.IsEmpty(report.Issues, id + ": " + string.Join("\n", report.Issues));
            }
            var products = AssetDatabase.LoadAssetAtPath<ProductCatalog>("Assets/Content/Products/ProductCatalog.asset");
            Assert.IsTrue(products.TryGet("balloon", out var balloon));
            Assert.AreEqual(new Color32(0xE6, 0xEC, 0xF5, 0xFF), (Color32)balloon.StageColor);
            Assert.IsFalse(products.TryGet("knitset", out _), "H2 was rejected");
            foreach (string id in new[] { "knit_sweater", "knit_mitten", "knit_beanie" })
                Assert.IsFalse(catalog.TryLoad(id, out LevelModel _), id);
            Assert.IsNull(AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Prefabs/UI/Sewing/Products/knitset.prefab"));
        }

        [TestCaseSource(nameof(Products))]
        public void Product_HasPrefabWithEveryBakedDecorLayer(string id)
        {
            string art = Shipped().First(s => (string)s.product["id"] == id).art;
            var manifest = JObject.Parse(File.ReadAllText($"Assets/Art/Sprites/{art}/manifest.json"));
            var baked = ((JArray)manifest["products"]).Cast<JObject>().First(p => (string)p["id"] == id);
            var prefab = AssetDatabase.LoadAssetAtPath<GameObject>($"Assets/Prefabs/UI/Sewing/Products/{id}.prefab");
            Assert.NotNull(prefab, id + " prefab");
            var view = prefab.GetComponent<ProductRevealView>();
            Assert.AreEqual(id, view.ProductId);
            Assert.AreEqual(((JArray)baked["decor"]).Count, view.DecorationCount);
            Assert.AreEqual((float)baked["top"], view.ProductTop, 1e-3f);
            var catalog = AssetDatabase.LoadAssetAtPath<ProductCatalog>("Assets/Content/Products/ProductCatalog.asset");
            Assert.IsTrue(catalog.TryGet(id, out var product));
            Assert.AreEqual(((JArray)Shipped().First(s => (string)s.product["id"] == id).product["pieces"]).Count, product.Pieces.Count);
        }

        [Test]
        public void ReplacedProducts_AreGoneFromContentAndSewingScreen()
        {
            string[] old = { "cupcake", "duck", "mushroom", "acorn", "sunflower", "bonsai", "strawberry" };
            var screen = AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Prefabs/UI/Sewing/SewingScreen.prefab");
            var shown = screen.GetComponentsInChildren<ProductRevealView>(true).Select(v => v.ProductId).ToList();
            CollectionAssert.AreEqual(new[] { "icecream", "snail", "peartote", "cloudpillow", "teacozy", "whale", "stocking", "owl", "catbox", "balloon" }, shown);
            foreach (string id in old)
            {
                Assert.IsNull(AssetDatabase.LoadAssetAtPath<GameObject>($"Assets/Prefabs/UI/Sewing/Products/{id}.prefab"), id);
                Assert.IsNull(AssetDatabase.LoadAssetAtPath<ProductDefinition>($"Assets/Content/Products/{id}.asset"), id);
                Assert.IsEmpty(Directory.GetFiles("Assets/Content/Levels", id + "_*.json", SearchOption.AllDirectories), id);
                Assert.IsEmpty(Directory.GetFiles("Assets/Art/Sprites", id + "_*.png", SearchOption.AllDirectories), id);
            }
            Assert.IsFalse(File.Exists("Assets/Content/Levels/Chapter01/oak_leaf.json"), "oak_leaf belonged to the acorn product");
        }
    }
}
