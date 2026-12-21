using GraphNode.Core.Geometry;
using GraphNode.Core.Levels;
using GraphNode.Core.Session;
using GraphNode.Data.Configs;
using NUnit.Framework;
using UnityEngine;

namespace GraphNode.Tests.EditMode
{
    /// <summary>
    /// Luật hiển thị theo mức khó của web-v2: Khó và Địa ngục giấu hình mẫu, không nhắc chốt khi để yên,
    /// gợi ý uốn chỉ bật khi mọi chốt đã cắm theo đúng vòng nối.
    /// </summary>
    public sealed class TierDisplayRulesTests
    {
        private static PuzzleConfig Apply(Difficulty difficulty)
        {
            var balance = ScriptableObject.CreateInstance<WebV2BalanceConfig>();
            try
            {
                var config = new PuzzleConfig();
                balance.Apply(config, difficulty);
                return config;
            }
            finally { Object.DestroyImmediate(balance); }
        }

        private static void PlaceNode(PuzzleState s, int node, int pin)
        {
            s.BeginNodeDrag(node);
            s.DragNode(s.Level.Solution[pin] + new Float2(0.01f, -0.008f));
            s.EndNodeDrag(false, true);
        }

        [TestCase(Difficulty.Easy)]
        [TestCase(Difficulty.Medium)]
        public void EasyAndMedium_ShowBlueprint_AndKeepIdleHints(Difficulty difficulty)
        {
            var c = Apply(difficulty);
            Assert.IsTrue(c.ShowBlueprint);
            Assert.IsTrue(c.IdlePinWaves);
            Assert.IsFalse(c.CurveGuideNeedsPins);
        }

        [TestCase(Difficulty.Hard)]
        [TestCase(Difficulty.Hell)]
        public void HardAndHell_HideBlueprint_AndGateHints(Difficulty difficulty)
        {
            var c = Apply(difficulty);
            Assert.IsFalse(c.ShowBlueprint);
            Assert.IsFalse(c.IdlePinWaves);
            Assert.IsTrue(c.CurveGuideNeedsPins);
        }

        [Test]
        public void ChainedSnaps_StayOffOnlyInHell()
        {
            Assert.IsTrue(Apply(Difficulty.Hard).ChainedSnaps);
            Assert.IsFalse(Apply(Difficulty.Hell).ChainedSnaps);
        }

        [Test]
        public void CurveGuide_WithoutGate_IsReadyFromTheStart()
        {
            var s = new PuzzleState(WebDemoFixtures.Load("v2/mushroom_grass"), PuzzleConfig.WebDemo);
            Assert.IsFalse(s.Pins.AllFilled);
            Assert.IsTrue(s.CurveGuideReady);
        }

        [Test]
        public void CurveGuide_WithGate_WaitsUntilEveryPinIsFilledInRingOrder()
        {
            var s = new PuzzleState(WebDemoFixtures.Load("v2/mushroom_grass"), new PuzzleConfig { CurveGuideNeedsPins = true });
            Assert.IsFalse(s.CurveGuideReady);
            for (int i = 0; i < s.Level.NodeCount; i++)
                if (!s.Level.Locked[i]) PlaceNode(s, i, i);
            Assert.IsTrue(s.Pins.AllFilled);
            Assert.IsTrue(s.CurveGuideReady);
        }

        [Test]
        public void CurveGuide_WithGate_StaysOffWhenPinsAreFilledOutOfOrder()
        {
            var s = new PuzzleState(WebDemoFixtures.Load("v2/mushroom_grass"), new PuzzleConfig { CurveGuideNeedsPins = true });
            var topo = s.Topology;
            int n = topo.RingLength;
            Assert.GreaterOrEqual(n, 4, "cần vòng từ 4 node để đổi chỗ hai node kề nhau thành chéo dây");
            int a = -1, b = -1;
            for (int k = 0; k < n && a < 0; k++)
            {
                int x = topo.RingNode(k), y = topo.RingNode((k + 1) % n);
                if (!s.Level.Locked[x] && !s.Level.Locked[y]) { a = x; b = y; }
            }
            Assert.GreaterOrEqual(a, 0, "cần hai node kề nhau không khóa");
            for (int i = 0; i < s.Level.NodeCount; i++)
            {
                if (s.Level.Locked[i]) continue;
                PlaceNode(s, i, i == a ? b : i == b ? a : i);
            }
            Assert.IsTrue(s.Pins.AllFilled);
            Assert.IsFalse(s.CurveGuideReady);
        }
    }
}
