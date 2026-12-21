using System;
using System.IO;
using GraphNode.Core.Geometry;
using GraphNode.Core.Levels;
using GraphNode.Core.Session;
using GraphNode.Data.Configs;
using NUnit.Framework;
using UnityEditor;
using UnityEngine;

namespace GraphNode.Tests.EditMode
{
    /// <summary>
    /// Snap của bộ luật web-v2 (chủ dự án chốt 2026-12-21: giống web, mọi tier chung một bộ số, Khó và Địa ngục không
    /// hút chặt hơn). Số đối chiếu lấy từ Prototype/web-v2/game.js; các ca thả tay theo bảng mô phỏng của báo cáo
    /// Assets/Docs/Audit/Web-v2-Parity-2026-12-20.md mục 6.3.
    /// </summary>
    public sealed class WebV2SnapTests
    {
        private const string AssetPath = "Assets/Content/Configs/WebV2BalanceConfig.asset";
        private static readonly Difficulty[] Tiers = { Difficulty.Easy, Difficulty.Medium, Difficulty.Hard, Difficulty.Hell };

        private static PuzzleConfig Apply(WebV2BalanceConfig balance, Difficulty difficulty)
        {
            var config = new PuzzleConfig();
            balance.Apply(config, difficulty);
            return config;
        }

        private static PuzzleConfig Defaults(Difficulty difficulty)
        {
            var balance = ScriptableObject.CreateInstance<WebV2BalanceConfig>();
            try { return Apply(balance, difficulty); }
            finally { UnityEngine.Object.DestroyImmediate(balance); }
        }

        private static void AssertWebNumbers(PuzzleConfig c, string where)
        {
            const float eps = 1e-6f;
            Assert.AreEqual(0.046f, c.Pins.OnRadius, eps, where + " PIN_ON_R");
            Assert.AreEqual(0.06f, c.Pins.MagnetRadius, eps, where + " PIN_MAG_R");
            Assert.AreEqual(0.075f, c.Pins.MagnetExitRadius, eps, where + " PIN_MAG_EXIT_R");
            Assert.AreEqual(0.075f, c.Pins.ReleaseSnapRadius, eps, where + " PIN_RELEASE_SNAP_R");
            Assert.AreEqual(0.5f, c.Pins.MagnetPull, eps, where + " PIN_MAG_PULL");
            Assert.IsTrue(c.Pins.SoftPull, where + " PIN_SOFT_PULL");
            Assert.AreEqual(0.05f, c.Bend.MagnetRadius, eps, where + " MAG_R");
            Assert.AreEqual(0.06f, c.Bend.MagnetExitRadius, eps, where + " BEND_MAG_EXIT_R");
            Assert.AreEqual(0.06f, c.Bend.ReleaseSnapRadius, eps, where + " BEND_RELEASE_SNAP_R");
            Assert.AreEqual(0.5f, c.Bend.MagnetPull, eps, where + " MAG_PULL");
            Assert.IsTrue(c.Bend.SoftPull, where + " BEND_SOFT_PULL");
            Assert.AreEqual(0.018f, c.Bend.SnapStraight, eps, where + " BEND_SNAP_0");
            Assert.AreEqual(0.022f, c.Bend.SnapStraightAtStraightTarget, eps, where + " BEND_SNAP_0_TARGET");
            Assert.AreEqual(0.025f, c.Needle.MagnetRadius, eps, where + " NEEDLE_MAG_R");
            Assert.AreEqual(0.6f, c.Needle.MagnetPull, eps, where + " NEEDLE_MAG_PULL");
            Assert.AreEqual(0.1f, c.ReadyLatch.MinHoldSeconds, eps, where + " READY_LATCH_MIN_HOLD");
            Assert.AreEqual(0.15f, c.ReadyLatch.GraceSeconds, eps, where + " READY_LATCH_GRACE");
        }

        [Test]
        public void CodeDefaults_EveryTier_UsesTheWebV2SnapNumbers()
        {
            foreach (var d in Tiers) AssertWebNumbers(Defaults(d), "default " + d);
        }

        [Test]
        public void Asset_EveryTier_UsesTheWebV2SnapNumbers()
        {
            var balance = AssetDatabase.LoadAssetAtPath<WebV2BalanceConfig>(AssetPath);
            Assert.IsNotNull(balance, AssetPath);
            foreach (var d in Tiers) AssertWebNumbers(Apply(balance, d), "asset " + d);
        }

        [Test]
        public void ShippedLevelsBalance_PointsAtTheWebV2Asset()
        {
            var balance = AssetDatabase.LoadAssetAtPath<GameplayBalanceConfig>("Assets/Content/Configs/GameplayBalanceConfig.asset");
            var webV2 = new SerializedObject(balance).FindProperty("webV2").objectReferenceValue;
            Assert.AreEqual(AssetDatabase.LoadAssetAtPath<WebV2BalanceConfig>(AssetPath), webV2);
        }

        // ---------- thả tay (bảng A, B, D của mục 6.3) ----------

        private static PuzzleState Solved(string id, Difficulty d, out int node)
        {
            var s = new PuzzleState(WebDemoFixtures.Load(id), Defaults(d));
            Array.Copy(s.Level.Solution, s.Positions, s.Positions.Length);
            var sol = s.SolutionBends;
            for (int k = 0; k < sol.Length; k++) s.Bends[k] = sol[k];
            node = 0;
            while (s.Level.Locked[node]) node++;
            return s;
        }

        private static Float2 Inward(PuzzleState s, int node) => (new Float2(0.5f, 0.5f) - s.Level.Solution[node]).Normalized();

        // A: kéo từ 15% vào tới khoảng cách d rồi thả. Web: thả dưới 7,5% thì cắm hẳn, ở 8% thì không.
        [TestCase(Difficulty.Easy, 0.04f, true)]
        [TestCase(Difficulty.Easy, 0.07f, true)]
        [TestCase(Difficulty.Easy, 0.08f, false)]
        [TestCase(Difficulty.Hard, 0.04f, true)]
        [TestCase(Difficulty.Hard, 0.07f, true)]
        [TestCase(Difficulty.Hard, 0.08f, false)]
        [TestCase(Difficulty.Hell, 0.05f, true)]
        [TestCase(Difficulty.Hell, 0.07f, true)]
        [TestCase(Difficulty.Hell, 0.08f, false)]
        public void NodeReleasedAtDistance_SnapsLikeWeb(Difficulty d, float distance, bool snaps)
        {
            var s = Solved("v2/scoop", d, out int i);
            var pin = s.Level.Solution[i];
            var dir = Inward(s, i);
            s.BeginNodeDrag(i);
            s.DragNode(pin + dir * 0.15f);
            s.DragNode(pin + dir * distance);
            var r = s.EndNodeDrag(false, true);
            Assert.AreEqual(snaps, r.Snapped, $"{d} at {distance}");
            if (snaps) Assert.AreEqual(pin, s.Positions[i]);
        }

        // B: đã vào sát 2% rồi lùi ra d mới thả: còn trong bán kính thoát 7,5% thì vẫn giữ chốt
        [TestCase(Difficulty.Medium, 0.07f, true)]
        [TestCase(Difficulty.Hard, 0.07f, true)]
        [TestCase(Difficulty.Hard, 0.08f, false)]
        public void NodeBackedOutAfterEntering_HeldUntilExitRadius(Difficulty d, float distance, bool held)
        {
            var s = Solved("v2/scoop", d, out int i);
            var pin = s.Level.Solution[i];
            var dir = Inward(s, i);
            s.BeginNodeDrag(i);
            s.DragNode(pin + dir * 0.15f);
            s.DragNode(pin + dir * 0.02f);
            s.DragNode(pin + dir * distance);
            Assert.AreEqual(held ? i : -1, s.NodeMagnetPin, $"{d} at {distance}");
            Assert.AreEqual(held, s.EndNodeDrag(false, true).Snapped);
        }

        // D: dây lệch đích e lúc thả. Web: dưới 6% thì bật hẳn về đích, quá 6% thì giữ nguyên.
        [TestCase(Difficulty.Easy, 0.055f, true)]
        [TestCase(Difficulty.Easy, 0.065f, false)]
        [TestCase(Difficulty.Hard, 0.04f, true)]
        [TestCase(Difficulty.Hard, 0.055f, true)]
        [TestCase(Difficulty.Hard, 0.065f, false)]
        [TestCase(Difficulty.Hell, 0.055f, true)]
        public void EdgeReleasedOffTarget_SnapsLikeWeb(Difficulty d, float error, bool snaps)
        {
            foreach (var path in Directory.GetFiles(WebDemoFixtures.FolderV2, "*.level.json"))
            {
                string id = "v2/" + Path.GetFileName(path).Replace(".level.json", "");
                var s = Solved(id, d, out _);
                if (s.Level.BendFree.Length == 0) continue;
                int k = s.Level.BendFree[0];
                float target = s.SolutionBends[k];
                s.Bends[k] = target + 0.2f;
                s.Refresh();
                int n = s.Topology.RingLength;
                var a = s.Positions[s.Topology.RingNode(k)];
                var b = s.Positions[s.Topology.RingNode((k + 1) % n)];
                var mid = Float2.Lerp(a, b, 0.5f);
                var t = (b - a).Normalized();
                s.BeginEdgeDrag(k, mid, 0.5f);
                s.DragEdge(mid + new Float2(-t.Y, t.X) * (target + error - s.Bends[k]));
                s.EndEdgeDrag(false, true);
                if (snaps) Assert.AreEqual(target, s.Bends[k], 1e-6f, $"{id} {d} error {error}");
                else Assert.Greater(Math.Abs(s.Bends[k] - target), 0.05f, $"{id} {d} error {error}");
                return;
            }
            Assert.Inconclusive("no level with a free bend");
        }
    }
}
