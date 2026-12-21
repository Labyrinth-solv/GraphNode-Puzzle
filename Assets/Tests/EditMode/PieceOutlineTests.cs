using System.Collections.Generic;
using System.IO;
using GraphNode.Visuals.Shapes;
using NUnit.Framework;
using UnityEngine;

namespace GraphNode.Tests.EditMode
{
    /// <summary>
    /// Mảnh trong ô Bộ vải ghép và ở màn may dựng từ <see cref="PieceOutline"/> (toạ độ khung vải 0–1): tam giác hóa phải
    /// phủ kín đa giác, không được bỏ dở làm mảnh thủng.
    /// </summary>
    public sealed class PieceOutlineTests
    {
        private static IEnumerable<string> V2Levels()
        {
            foreach (var path in Directory.GetFiles(WebDemoFixtures.FolderV2, "*.level.json"))
                yield return "v2/" + Path.GetFileName(path).Replace(".level.json", "");
        }

        [TestCaseSource(nameof(V2Levels))]
        public void Triangles_CoverTheWholeOutline(string id)
        {
            var points = new List<Vector2>();
            var tris = new List<int>();
            PieceOutline.Build(WebDemoFixtures.Load(id), points, tris);
            Assert.Greater(points.Count, 2);
            Assert.AreEqual(0, tris.Count % 3);
            float poly = 0f;
            for (int i = 0; i < points.Count; i++)
            {
                var a = points[i];
                var b = points[(i + 1) % points.Count];
                poly += a.x * b.y - b.x * a.y;
            }
            poly = Mathf.Abs(poly) * 0.5f;
            float covered = 0f;
            for (int t = 0; t < tris.Count; t += 3)
            {
                Vector2 a = points[tris[t]], b = points[tris[t + 1]], c = points[tris[t + 2]];
                covered += Mathf.Abs((b.x - a.x) * (c.y - a.y) - (b.y - a.y) * (c.x - a.x)) * 0.5f;
            }
            Assert.AreEqual(poly, covered, poly * 0.002f, $"{id}: triangles cover the outline area");
        }

        [Test]
        public void Triangulator_TinyPolygonWithCollinearPoints_IsFullyCovered()
        {
            // hình vuông cạnh 0,01 với mỗi cạnh lấy 24 điểm thẳng hàng, như cạnh thẳng của mảnh ở toạ độ khung vải
            var poly = new List<Vector3>();
            Vector3[] corners = { new Vector3(0f, 0f), new Vector3(0.01f, 0f), new Vector3(0.01f, 0.01f), new Vector3(0f, 0.01f) };
            for (int c = 0; c < 4; c++)
                for (int s = 0; s < 24; s++)
                    poly.Add(Vector3.Lerp(corners[c], corners[(c + 1) % 4], s / 24f));
            var tris = new List<int>();
            PolygonTriangulator.Triangulate(poly, tris);
            float covered = 0f;
            for (int t = 0; t < tris.Count; t += 3)
            {
                Vector3 a = poly[tris[t]], b = poly[tris[t + 1]], c = poly[tris[t + 2]];
                covered += Mathf.Abs((b.x - a.x) * (c.y - a.y) - (b.y - a.y) * (c.x - a.x)) * 0.5f;
            }
            Assert.AreEqual(1e-4f, covered, 1e-7f);
        }
    }
}
