using System.Collections.Generic;
using System.IO;
using GraphNode.Core.Session;
using GraphNode.Visuals.Shapes;
using NUnit.Framework;
using UnityEngine;

namespace GraphNode.Tests.EditMode
{
    /// <summary>
    /// Vùng tô theo đa giác sợi chỉ: phủ kín đa giác đơn (cùng vùng với mặt nạ chấm điểm), trả false khi viền tự cắt để
    /// View tô bằng mặt nạ.
    /// </summary>
    public sealed class FillPolygonTests
    {
        private static float Area(List<Vector3> p)
        {
            float s = 0f;
            for (int i = 0; i < p.Count; i++)
            {
                Vector3 a = p[i], b = p[(i + 1) % p.Count];
                s += a.x * b.y - b.x * a.y;
            }
            return Mathf.Abs(s) * 0.5f;
        }

        private static float Covered(FillPolygon f)
        {
            float c = 0f;
            var p = f.Points;
            var t = f.Triangles;
            for (int i = 0; i < t.Count; i += 3)
            {
                Vector3 a = p[t[i]], b = p[t[i + 1]], d = p[t[i + 2]];
                c += Mathf.Abs((b.x - a.x) * (d.y - a.y) - (b.y - a.y) * (d.x - a.x)) * 0.5f;
            }
            return c;
        }

        private static IEnumerable<string> V2Levels()
        {
            foreach (var path in Directory.GetFiles(WebDemoFixtures.FolderV2, "*.level.json"))
                yield return "v2/" + Path.GetFileName(path).Replace(".level.json", "");
        }

        // đường sợi chỉ ở lời giải, theo pt như View (24 điểm mỗi cạnh)
        private static List<Vector3> SolutionPath(string id)
        {
            var s = new PuzzleState(WebDemoFixtures.Load(id), PuzzleConfig.WebDemo);
            var path = new List<Vector3>();
            var buffer = new GraphNode.Core.Geometry.Float2[25];
            var bends = s.SolutionBends.ToArray();
            int n = s.Topology.RingLength;
            for (int k = 0; k < n; k++)
            {
                int count = s.Shape.Sample(s.Level.Solution, bends, s.Topology.RingNode(k), s.Topology.RingNode((k + 1) % n), 24, false, buffer);
                for (int j = path.Count > 0 ? 1 : 0; j < count; j++) path.Add(new Vector3(buffer[j].X * 362f, -buffer[j].Y * 362f, 0f));
            }
            if ((path[0] - path[path.Count - 1]).sqrMagnitude < 1e-6f) path.RemoveAt(path.Count - 1);
            return path;
        }

        [TestCaseSource(nameof(V2Levels))]
        public void SolutionOutline_IsFilledCompletely(string id)
        {
            var f = new FillPolygon();
            Assert.IsTrue(f.Build(SolutionPath(id), 3), $"{id}: simple outline gets a polygon fill");
            Assert.AreEqual(Area(f.Points), Covered(f), Area(f.Points) * 0.002f, id);
        }

        [Test]
        public void FigureEight_FallsBackToTheMask()
        {
            var eight = new List<Vector3>
            {
                new Vector3(0f, 0f), new Vector3(100f, 100f), new Vector3(100f, 0f), new Vector3(0f, 100f)
            };
            var f = new FillPolygon();
            Assert.IsFalse(f.Build(eight, 1));
            Assert.AreEqual(0, f.Triangles.Count);
        }
    }
}
