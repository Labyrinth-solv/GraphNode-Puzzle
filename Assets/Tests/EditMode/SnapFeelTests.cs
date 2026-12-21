using System;
using System.IO;
using GraphNode.Core.Geometry;
using GraphNode.Core.Input;
using GraphNode.Core.Pins;
using GraphNode.Core.Session;
using NUnit.Framework;

namespace GraphNode.Tests.EditMode
{
    /// <summary>
    /// Snap khi thả tay (đặc tả mục Snap khi thả tay): vùng hút có độ trễ, thả trong tầm snap thì cắm hẳn, viền chỉ lấp
    /// lánh khi thả là thắng, và cú trượt ngắn lúc nhấc tay không làm mất chiến thắng. Dùng bộ số tạm của asset.
    /// </summary>
    public sealed class SnapFeelTests
    {
        private const float Mag = 0.06f, Exit = 0.075f, PinSnap = 0.075f, BendMag = 0.05f, BendSnap = 0.06f;

        private static PuzzleConfig Feel() => new PuzzleConfig
        {
            Pins = new PinParams(0.046f, Mag, 0.5f, 0.025f, Exit, PinSnap, true),
            Bend = new BendParams(0.35f, BendMag, 0.5f, 0.018f, 0.022f, magnetExitRadius: 0.06f, releaseSnapRadius: BendSnap, softPull: true),
            ReadyLatch = new ReadyLatchParams(0.1f, 0.15f)
        };

        private const string Level = "v2/scoop";

        // mọi node ở lời giải, mọi dây đúng độ uốn, rồi nhấc một node ra xa
        private static PuzzleState Solved(string id, out int node)
        {
            var s = new PuzzleState(WebDemoFixtures.Load(id), Feel());
            Array.Copy(s.Level.Solution, s.Positions, s.Positions.Length);
            var sol = s.SolutionBends;
            for (int k = 0; k < sol.Length; k++) s.Bends[k] = sol[k];
            node = 0;
            while (s.Level.Locked[node]) node++;
            return s;
        }

        // hướng từ chốt vào giữa vải, để điểm thử không bị khung vải kẹp lại
        private static Float2 Inward(PuzzleState s, int node) => (new Float2(0.5f, 0.5f) - s.Level.Solution[node]).Normalized();

        [Test]
        public void PinMagnet_HoldsUntilExitRadius_ThenNeedsTheSmallerRadiusAgain()
        {
            var s = Solved(Level, out int i);
            var pin = s.Level.Solution[i];
            var dir = Inward(s, i);
            s.BeginNodeDrag(i);
            s.DragNode(pin + dir * (Mag * 0.9f));
            Assert.AreEqual(i, s.NodeMagnetPin, "enters inside the magnet radius");
            s.DragNode(pin + dir * ((Mag + Exit) * 0.5f));
            Assert.AreEqual(i, s.NodeMagnetPin, "held between the magnet and exit radii");
            s.DragNode(pin + dir * (Exit * 1.1f));
            Assert.AreEqual(-1, s.NodeMagnetPin, "leaves past the exit radius");
            s.DragNode(pin + dir * ((Mag + Exit) * 0.5f));
            Assert.AreEqual(-1, s.NodeMagnetPin, "re-entering needs the magnet radius");
        }

        [Test]
        public void NodeReleasedInsideSnapRadius_OutsideMagnet_CutsIntoPinAndWins()
        {
            var s = Solved(Level, out int i);
            var pin = s.Level.Solution[i];
            s.BeginNodeDrag(i);
            s.DragNode(pin + Inward(s, i) * ((Mag + PinSnap) * 0.5f));
            s.Refresh();
            Assert.AreEqual(-1, s.NodeMagnetPin, "outside the magnet");
            Assert.IsTrue(s.Ready, "glow promises the release win");
            var r = s.EndNodeDrag(false, true);
            Assert.IsTrue(r.Snapped);
            Assert.IsTrue(r.Won);
            Assert.AreEqual(pin, s.Positions[i]);
        }

        [Test]
        public void GlowThenLiftSlip_WithinGrace_StillWins()
        {
            var s = Solved(Level, out int i);
            var pin = s.Level.Solution[i];
            s.BeginNodeDrag(i);
            s.DragNode(pin);
            s.Refresh();
            Assert.IsTrue(s.Ready);
            s.Advance(0.2f);
            // ngón tay lăn ra xa khi nhấc: ra khỏi cả vùng hút lẫn tầm snap
            s.DragNode(pin + Inward(s, i) * 0.15f);
            s.Refresh();
            Assert.IsFalse(s.Ready);
            s.Advance(0.05f);
            Assert.IsTrue(s.EndNodeDrag(false, true).Won);
        }

        [Test]
        public void GlowThenSlip_AfterGrace_DoesNotWin()
        {
            var s = Solved(Level, out int i);
            var pin = s.Level.Solution[i];
            s.BeginNodeDrag(i);
            s.DragNode(pin);
            s.Refresh();
            s.Advance(0.2f);
            s.DragNode(pin + Inward(s, i) * 0.15f);
            s.Refresh();
            s.Advance(0.4f);
            Assert.IsFalse(s.EndNodeDrag(false, true).Won);
        }

        [Test]
        public void TapWithoutMoving_OnAFilledPin_DoesNothing()
        {
            var s = Solved(Level, out int i);
            s.Positions[(i + 1) % s.Level.NodeCount] += new Float2(0.2f, 0f);
            s.Refresh();
            s.BeginNodeDrag(i);
            var r = s.EndNodeDrag(false, false);
            Assert.IsFalse(r.Applied);
            Assert.IsFalse(r.Snapped);
        }

        [Test]
        public void EdgeReleasedInsideSnapRadius_BendsToTargetAndWins()
        {
            foreach (var path in Directory.GetFiles(WebDemoFixtures.FolderV2, "*.level.json"))
            {
                string id = "v2/" + Path.GetFileName(path).Replace(".level.json", "");
                var s = Solved(id, out _);
                if (s.Level.BendFree.Length == 0) continue;
                int k = s.Level.BendFree[0];
                float target = s.SolutionBends[k];
                s.Bends[k] = target + 0.2f;
                s.Refresh();
                Assert.IsFalse(s.Ready);
                int n = s.Topology.RingLength;
                var a = s.Positions[s.Topology.RingNode(k)];
                var b = s.Positions[s.Topology.RingNode((k + 1) % n)];
                var mid = Float2.Lerp(a, b, 0.5f);
                var t = (b - a).Normalized();
                s.BeginEdgeDrag(k, mid, 0.5f);
                s.DragEdge(mid + new Float2(-t.Y, t.X) * (target + (BendMag + BendSnap) * 0.5f - s.Bends[k]));
                s.Refresh();
                Assert.IsFalse(s.EdgeInMagnet, $"{id}: outside the bend magnet");
                Assert.IsTrue(s.Ready, $"{id}: glow promises the release win");
                var r = s.EndEdgeDrag(false, true);
                Assert.IsTrue(r.Won, id);
                Assert.AreEqual(target, s.Bends[k], 1e-6f, id);
                return;
            }
            Assert.Inconclusive("no level with a free bend");
        }

        [Test]
        public void ReadyWhileDragging_AlwaysWinsOnRelease_OnEveryLevel()
        {
            var rnd = new Random(11);
            int ready = 0;
            foreach (var path in Directory.GetFiles(WebDemoFixtures.FolderV2, "*.level.json"))
            {
                string id = "v2/" + Path.GetFileName(path).Replace(".level.json", "");
                for (int trial = 0; trial < 120; trial++)
                {
                    var s = Solved(id, out _);
                    int i;
                    do i = rnd.Next(s.Level.NodeCount); while (s.Level.Locked[i]);
                    s.Positions[i] = s.Level.Solution[i] + Inward(s, i) * 0.2f;
                    s.Refresh();
                    s.BeginNodeDrag(i);
                    float ang = (float)(rnd.NextDouble() * Math.PI * 2), r = (float)rnd.NextDouble() * 0.12f;
                    s.DragNode(s.Level.Solution[i] + new Float2(MathF.Cos(ang), MathF.Sin(ang)) * r);
                    s.Refresh();
                    if (!s.Ready) continue;
                    ready++;
                    Assert.IsTrue(s.EndNodeDrag(false, true).Won, $"{id} node {i} r {r:F3}: glowed but did not win");
                }
            }
            Assert.Greater(ready, 0);
        }

        [Test]
        public void ReleaseRewind_StillThenShortSlip_ReturnsTheSettledPoint()
        {
            var trail = new ReleaseRewind();
            for (int f = 0; f <= 20; f++) trail.Add(f / 60f, new Float2(100f, 100f));
            trail.Add(21 / 60f, new Float2(104f, 100f));
            trail.Add(22 / 60f, new Float2(112f, 100f));
            Assert.IsTrue(trail.TryRewind(0.08f, 6f, 40f, out var settled));
            Assert.AreEqual(new Float2(100f, 100f), settled);
        }

        [Test]
        public void ReleaseRewind_KeepsDeliberateMovesAndLongFlicks()
        {
            var moving = new ReleaseRewind();
            for (int f = 0; f <= 24; f++) moving.Add(f / 60f, new Float2(100f + f * 3f, 100f));
            Assert.IsFalse(moving.TryRewind(0.08f, 6f, 40f, out _), "finger was still moving: not a lift slip");

            var flick = new ReleaseRewind();
            for (int f = 0; f <= 20; f++) flick.Add(f / 60f, new Float2(100f, 100f));
            flick.Add(21 / 60f, new Float2(160f, 100f));
            Assert.IsFalse(flick.TryRewind(0.08f, 6f, 40f, out _), "long flick is deliberate");

            var still = new ReleaseRewind();
            for (int f = 0; f <= 20; f++) still.Add(f / 60f, new Float2(100f, 100f));
            Assert.IsFalse(still.TryRewind(0.08f, 6f, 40f, out _), "no slip, nothing to undo");
        }
    }
}
