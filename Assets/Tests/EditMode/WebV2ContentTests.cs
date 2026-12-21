using System;
using System.Collections.Generic;
using System.IO;
using System.Security.Cryptography;
using GraphNode.Core.Geometry;
using GraphNode.Core.Levels;
using GraphNode.Core.Session;
using GraphNode.Core.Sewing;
using GraphNode.Data.Configs;
using GraphNode.Data.Definitions;
using GraphNode.Visuals.Shapes;
using Newtonsoft.Json.Linq;
using NUnit.Framework;
using UnityEditor;
using UnityEngine;

namespace GraphNode.Tests.EditMode
{
    public sealed class WebV2ContentTests
    {
        private static IEnumerable<string> Levels()
        {
            foreach (var path in Directory.GetFiles(WebDemoFixtures.CurrentFolder, "*.level.json"))
                yield return "web-v2/" + System.IO.Path.GetFileName(path).Replace(".level.json", "");
        }

        private static PuzzleState State(string id)
        {
            var level = WebDemoFixtures.Load(id);
            var balance = AssetDatabase.LoadAssetAtPath<GameplayBalanceConfig>("Assets/Content/Configs/GameplayBalanceConfig.asset");
            return new PuzzleState(level, balance.ToPuzzleConfig(level));
        }

        [Test]
        public void ReferenceHashes_MatchCurrentWebV2Source()
        {
            using var sha = SHA256.Create();
            foreach (var entry in (JObject)WebDemoFixtures.CurrentExpected["hashes"])
            {
                var bytes = File.ReadAllBytes(System.IO.Path.Combine(Application.dataPath, "../Prototype/web-v2", entry.Key));
                string hash = BitConverter.ToString(sha.ComputeHash(bytes)).Replace("-", "").ToLowerInvariant();
                Assert.AreEqual((string)entry.Value, hash, $"{entry.Key}: run Tools/WebV2/export-unity.js after changing source");
            }
        }

        [Test]
        public void ImportedCatalogs_ContainExactlyCurrentLevelsFabricsAndLayers()
        {
            var levels = AssetDatabase.LoadAssetAtPath<LevelCatalog>("Assets/Content/Levels/LevelCatalog.asset");
            var fabrics = AssetDatabase.LoadAssetAtPath<FabricCatalog>("Assets/Content/Fabrics/FabricCatalog.asset");
            var products = AssetDatabase.LoadAssetAtPath<ProductCatalog>("Assets/Content/Products/ProductCatalog.asset");
            // thứ tự chương 1.0 và nguồn từng sản phẩm (Tools/ProductsV1/chapters.js → chapter-order.json)
            var orderJson = JObject.Parse(File.ReadAllText("Assets/Content/Products/chapter-order.json"));
            var order = (JArray)orderJson["chapters"];
            // phân bổ độ khó bộ 1.0 (TIER_OVERRIDES trong Tools/ProductsV1/chapters.js) đổi tier của cả mảnh web-v2 (Kem)
            var overridden = new HashSet<string>();
            foreach (var o in (JArray)orderJson["tierOverrides"]) overridden.Add((string)o["levelId"]);
            var sources = new Dictionary<string, JObject>();
            foreach (var file in new[] { "Assets/Content/Products/web-products.json", "Assets/Content/Products/products-v1.json", "Assets/Content/Products/products-hell-v1.json" })
            {
                var data = JObject.Parse(File.ReadAllText(file));
                foreach (JObject item in (JArray)data["products"]) sources[(string)item["id"]] = item;
            }
            Assert.AreEqual(30, levels.Levels.Count);
            Assert.AreEqual(10, products.Products.Count);
            Assert.AreEqual(10, order.Count);
            int count = 0, easy = 0, medium = 0, hard = 0, hell = 0;
            for (int c = 0; c < order.Count; c++)
            {
                string productId = (string)order[c]["productId"];
                bool webV2 = (string)order[c]["source"] == "Prototype/web-v2";
                var p = sources[productId];
                Assert.AreEqual(productId, products.Products[c].Id, "catalog follows chapter order");
                Assert.IsTrue(products.TryGet(productId, out var product));
                Assert.AreEqual(((JArray)p["pieces"]).Count, product.Pieces.Count);
                CollectionAssert.AreEqual(p["backToFront"].ToObject<string[]>(), product.BackToFront);
                for (int i = 0; i < product.Pieces.Count; i++, count++)
                {
                    var piece = product.Pieces[i];
                    Assert.AreEqual((string)p["pieces"][i]["levelId"], levels.Levels[count].id);
                    Assert.AreEqual(piece.levelId, levels.Levels[count].id);
                    Assert.IsTrue(levels.TryLoad(piece.levelId, out var level));
                    Assert.AreEqual(LevelRuleset.WebV2, level.Ruleset);
                    Assert.IsTrue(fabrics.TryGet(piece.levelId, out var fabric));
                    Assert.AreSame(fabric, piece.fabric);
                    var points = new List<Vector2>(); var triangles = new List<int>();
                    PieceOutline.Build(level, points, triangles);
                    Assert.AreEqual(points.Count, piece.outline.Length);
                    CollectionAssert.AreEqual(triangles, piece.triangles);
                    for (int k = 0; k < points.Count; k++)
                        Assert.Less(Vector2.Distance(new Vector2(points[k].x, -points[k].y), piece.outline[k]), 1e-6f);
                    if (level.Difficulty == Difficulty.Easy) easy++;
                    if (level.Difficulty == Difficulty.Medium) medium++;
                    if (level.Difficulty == Difficulty.Hard) hard++;
                    if (level.Difficulty == Difficulty.Hell) hell++;
                    Assert.AreEqual((string)order[c]["chapterId"], levels.Levels[count].chapterId);
                    // mảnh web-v2 giữ đúng bản xuất đối chiếu; mảnh products-v1 có kiểm tra riêng trong ProductsV1ContentTests.
                    // Mảnh đổi tier chỉ khác ở tier, ngưỡng và vị trí đầu do trình sinh Unity sinh lại.
                    if (webV2)
                    {
                        string fixture = File.ReadAllText(System.IO.Path.Combine(WebDemoFixtures.CurrentFolder, piece.levelId + ".level.json"));
                        string imported = File.ReadAllText($"Assets/Content/Levels/Chapter01/{piece.levelId}.json");
                        if (!overridden.Contains(piece.levelId)) Assert.AreEqual(fixture, imported);
                        else Assert.IsTrue(JToken.DeepEquals(WithoutTierFields(fixture), WithoutTierFields(imported)), piece.levelId);
                    }
                }
            }
            Assert.AreEqual(30, count);
            Assert.AreEqual(2, easy); Assert.AreEqual(3, medium); Assert.AreEqual(19, hard); Assert.AreEqual(6, hell);
        }

        private static JObject WithoutTierFields(string json)
        {
            var o = JObject.Parse(json);
            o.Remove("difficulty"); o.Remove("winThreshold"); o.Remove("startBend");
            foreach (JObject node in (JArray)o["nodes"]) node.Remove("startPos");
            return o;
        }

        [TestCaseSource(nameof(Levels))]
        public void CurrentLevel_WinsThroughPinAndBendInput_WithImportedTierConfig(string id)
        {
            var s = State(id);
            Assert.Less(s.Score, s.Level.WinThreshold);
            for (int i = 0; i < s.Level.NodeCount && !s.Won; i++)
            {
                if (s.Level.Locked[i]) continue;
                s.BeginNodeDrag(i);
                // 2026-12-21: mọi tier hút như web-v2, kể cả Địa ngục
                s.DragNode(s.Level.Solution[i] + new Float2(0.006f, -0.004f));
                Assert.IsTrue(s.EndNodeDrag(false, true).Snapped, $"{id}: node {i}");
            }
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
            Assert.IsTrue(s.Pins.AllFilled);
        }

        [TestCase(true)]
        [TestCase(false)]
        public void CancelOrUnmovedEdge_RestoresOriginalBend(bool cancelled)
        {
            var s = State("web-v2/strawberry_berry");
            int k = s.Level.BendFree[0]; float original = s.Bends[k];
            var a = s.Positions[s.Topology.RingNode(k)];
            var b = s.Positions[s.Topology.RingNode((k + 1) % s.Topology.RingLength)];
            var mid = Float2.Lerp(a, b, 0.5f); var t = (b - a).Normalized();
            s.BeginEdgeDrag(k, mid, 0.5f);
            s.DragEdge(mid + new Float2(-t.Y, t.X) * 0.07f);
            s.EndEdgeDrag(cancelled, !cancelled ? false : true);
            Assert.AreEqual(original, s.Bends[k]);
        }

        // 2026-12-21: chủ dự án chốt giống web-v2, Khó không hút chặt hơn Dễ (trước đây bonsai_pot thả ở 4% thì trượt)
        [TestCase("web-v2/scoop")]
        [TestCase("web-v2/bonsai_pot")]
        public void ReleaseAtFourPercent_SnapsOnEveryTier(string id)
        {
            var s = State(id);
            int node = Array.FindIndex(s.Level.Locked, locked => !locked);
            s.BeginNodeDrag(node);
            s.DragNode(s.Level.Solution[node] + new Float2(0.04f, 0f));
            Assert.IsTrue(s.EndNodeDrag(false, true).Snapped);
        }

        [Test]
        public void FourPieceTray_KeepsIndependentHomeScalesAfterReturn()
        {
            var placements = new PiecePlacement[4]; var min = new Float2[4]; var max = new Float2[4];
            var homes = new[] { new Float2(72, 704), new Float2(154, 704), new Float2(234, 704), new Float2(314, 704) };
            var scales = new[] { 0.28f, 0.4f, 0.6f, 0.72f };
            for (int i = 0; i < 4; i++) { placements[i] = new PiecePlacement(new Float2(100, 250), 100); max[i] = new Float2(1, 1); }
            var board = new SewingBoard(SewingParams.WebDemo, placements, min, max, homes, scales);
            for (int i = 0; i < 4; i++)
            {
                Assert.AreEqual(i, board.Pick(homes[i], new[] { i }));
                board.Drag(new Float2(350, 600));
                Assert.AreEqual(DropResult.Returned, board.Drop());
                for (int t = 0; t < 60; t++) board.Tick(1f / 60f);
                Assert.AreEqual(scales[i], board.Scale(i), 1e-5f);
                Assert.Less(Float2.Distance(homes[i], board.Position(i)), 1e-4f);
            }
        }

        [Test]
        public void Hud_HasProductionHeaderLevelMenuAndSettings()
        {
            var prefab = AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Prefabs/UI/Gameplay/GameplayHud.prefab");
            var view = prefab.GetComponentInChildren<GraphNode.Gameplay.Hud.HudView>(true);
            Assert.IsNotNull(view);
            Assert.IsNotNull(view.Header, "header is saved in the HUD prefab, not built at runtime");
            Assert.AreEqual("Content", view.Header.transform.parent.name);
            Assert.IsNotNull(view.Header.GetComponentInParent<GraphNode.UI.Common.SafeFrameFitter>(true));
            Assert.IsFalse(view.Header.CompareTag("EditorOnly"), "header ships in the player build");
            foreach (var t in view.Header.GetComponentsInChildren<Transform>(true)) Assert.IsFalse(t.CompareTag("EditorOnly"), t.name);
            Assert.IsNotNull(view.LevelMenu);
            Assert.IsNotNull(view.SettingsPanel);
            Assert.IsFalse(view.LevelMenu.gameObject.activeSelf, "popups are saved hidden");
            Assert.IsFalse(view.SettingsPanel.gameObject.activeSelf, "popups are saved hidden");
            Assert.IsNotNull(view.LevelMenu.GetComponentInChildren<GraphNode.UI.Common.SafeFrameFitter>(true));
            Assert.IsNotNull(view.SettingsPanel.GetComponentInChildren<GraphNode.UI.Common.SafeFrameFitter>(true));
            var pill = (RectTransform)view.Header.transform.Find("Left/LevelPill");
            Assert.GreaterOrEqual(pill.rect.height, 44f * 3f - 0.5f, "pill touch area must be at least 44 pt");
        }

        [TestCase(1170f, 2532f, 141f, 102f)]
        [TestCase(1080f, 1920f, 100f, 60f)]
        [TestCase(1536f, 2048f, 100f, 40f)]
        public void SavedHeaderAndHud_FitNotchedSafeAreaTogether(float width, float height, float top, float bottom)
        {
            var prefab = AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Prefabs/UI/Gameplay/GameplayHud.prefab");
            var content = (RectTransform)prefab.transform.Find("Content");
            var previous = GraphNode.UI.Common.SafeFrame.Override;
            var safe = new Rect(0, bottom, width, height - top - bottom);
            try
            {
                GraphNode.UI.Common.SafeFrame.Override = safe;
                var fit = GraphNode.UI.Common.SafeFrame.Current(content.rect.size);
                foreach (string path in new[] { "LevelHeader/Left/LevelPill", "LevelHeader/Left/TierBadge", "LevelHeader/Settings", "PatternCard", "InfoCard", "HintBooster" })
                {
                    var target = (RectTransform)content.Find(path);
                    Assert.IsNotNull(target, path);
                    var bounds = RectTransformUtility.CalculateRelativeRectTransformBounds(content, target);
                    float x0 = fit.Center.X + bounds.min.x * fit.Scale, x1 = fit.Center.X + bounds.max.x * fit.Scale;
                    float y0 = fit.Center.Y + bounds.min.y * fit.Scale, y1 = fit.Center.Y + bounds.max.y * fit.Scale;
                    Assert.That(x0, Is.GreaterThanOrEqualTo(safe.xMin - 0.5f), path);
                    Assert.That(x1, Is.LessThanOrEqualTo(safe.xMax + 0.5f), path);
                    Assert.That(y0, Is.GreaterThanOrEqualTo(safe.yMin - 0.5f), path);
                    Assert.That(y1, Is.LessThanOrEqualTo(safe.yMax + 0.5f), path);
                }
            }
            finally { GraphNode.UI.Common.SafeFrame.Override = previous; }
        }
    }
}
