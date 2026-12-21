using System.Collections.Generic;
using System.Reflection;
using GraphNode.UI.Common;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.UI;

namespace GraphNode.Tests.EditMode
{
    /// <summary>
    /// Mesh của UIShapeGraphic: mép nét và vùng tô có dải mờ (đỉnh trong suốt) để không răng cưa, không có đỉnh lỗi, và
    /// viền nét đứt chia đều số vạch quanh vòng.
    /// </summary>
    public sealed class UIShapeGraphicTests
    {
        private static List<UIVertex> Build(UIShapeGraphic g)
        {
            using var vh = new VertexHelper();
            typeof(UIShapeGraphic).GetMethod("OnPopulateMesh", BindingFlags.NonPublic | BindingFlags.Instance, null,
                new[] { typeof(VertexHelper) }, null).Invoke(g, new object[] { vh });
            var verts = new List<UIVertex>();
            vh.GetUIVertexStream(verts);
            return verts;
        }

        private static UIShapeGraphic Make(out GameObject go)
        {
            go = new GameObject("shape", typeof(RectTransform), typeof(CanvasRenderer), typeof(UIShapeGraphic));
            ((RectTransform)go.transform).sizeDelta = new Vector2(300f, 300f);
            var g = go.GetComponent<UIShapeGraphic>();
            // đường tròn 96 điểm, như một hình mẫu cong
            var pts = new List<Vector2>();
            for (int i = 0; i < 96; i++) { float a = i * Mathf.PI * 2f / 96f; pts.Add(new Vector2(Mathf.Cos(a), Mathf.Sin(a)) * 100f); }
            var tris = new List<int>();
            for (int i = 1; i + 1 < pts.Count; i++) { tris.Add(0); tris.Add(i); tris.Add(i + 1); }
            g.SetShape(pts, tris, new Color(1f, 0.6f, 0.7f, 0.45f), Color.black);
            return g;
        }

        [Test]
        public void DashedOutline_HasSoftEdges_AndNoBrokenVertices()
        {
            var g = Make(out var go);
            try
            {
                g.SetLineStyle(6f, 15f, 12f);
                var verts = Build(g);
                Assert.Greater(verts.Count, 0);
                int clear = 0, solid = 0;
                foreach (var v in verts)
                {
                    Assert.IsFalse(float.IsNaN(v.position.x) || float.IsNaN(v.position.y), "no NaN vertex");
                    Assert.Less(v.position.magnitude, 200f, "no vertex shoots far out of the shape");
                    if (v.color.a == 0) clear++; else if (v.color.a == 255) solid++;
                }
                Assert.Greater(clear, 0, "soft edges fade to transparent");
                Assert.Greater(solid, 0, "line core stays solid");
            }
            finally { Object.DestroyImmediate(go); }
        }

        [Test]
        public void FeatherOff_GivesHardEdges()
        {
            var g = Make(out var go);
            try
            {
                typeof(UIShapeGraphic).GetField("featherPixels", BindingFlags.NonPublic | BindingFlags.Instance).SetValue(g, 0f);
                g.SetLineStyle(6f, 1f, 0f);
                foreach (var v in Build(g)) Assert.AreNotEqual(0, v.color.a, "no transparent fringe when feather is off");
            }
            finally { Object.DestroyImmediate(go); }
        }
    }
}
