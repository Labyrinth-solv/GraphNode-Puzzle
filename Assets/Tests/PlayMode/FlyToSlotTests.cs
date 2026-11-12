using System.Collections;
using Cysharp.Threading.Tasks;
using GraphNode.App.Scopes;
using GraphNode.Core.Geometry;
using GraphNode.Foundation.Services;
using GraphNode.Gameplay.Session;
using GraphNode.Gameplay.View;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;

namespace GraphNode.Tests.PlayMode
{
    /// <summary>
    /// Bước bay của chuỗi thắng: miếng vải đáp đúng vào ô của nó trong hàng Bộ vải ghép, vẽ trên HUD, nằm trong khung
    /// camera và còn hiện (không bị tắt) khi chuỗi thắng kết thúc.
    /// </summary>
    public sealed class FlyToSlotTests
    {
        [UnityTest]
        public IEnumerator WonPiece_LandsInItsSlot_AboveTheHud() => UniTask.ToCoroutine(async () =>
        {
            HomeScope.SuppressDevAutoStart = true;
            await SceneManager.LoadSceneAsync(SceneIds.Gameplay);
            await UniTask.Yield();
            var controller = Object.FindObjectOfType<PuzzleController>();
            var s = Object.FindObjectOfType<GameplayScope>().State;
            for (int i = 0; i < s.Level.NodeCount; i++)
            {
                if (s.Level.Locked[i]) continue;
                s.BeginNodeDrag(i);
                s.DragNode(s.Level.Solution[i] + new Float2(0.01f, 0f));
                s.EndNodeDrag(false, true);
            }
            foreach (int k in s.Level.BendFree)
            {
                s.Pins.TryGetEdgeTarget(k, s.Positions, s.FoldLine, out float h);
                int n = s.Topology.RingLength;
                var a = s.Positions[s.Topology.RingNode(k)];
                var b = s.Positions[s.Topology.RingNode((k + 1) % n)];
                var mid = Float2.Lerp(a, b, 0.5f);
                var t = (b - a).Normalized();
                s.BeginEdgeDrag(k, mid, 0.5f);
                s.DragEdge(mid + new Float2(-t.Y, t.X) * (h - s.Bends[k]));
                s.EndEdgeDrag(false, true);
            }
            Assert.IsTrue(s.Won);
            await controller.PlayWinSequenceAsync();

            var piece = Object.FindObjectOfType<PieceRig>();
            Assert.IsNotNull(piece, "the cut piece exists after the sequence");
            var slot = GameObject.Find("SlotRow").transform.GetChild(0) as RectTransform;
            var corners = new Vector3[4];
            slot.GetWorldCorners(corners);
            var p = piece.transform.position;
            Assert.That(p.x, Is.InRange(corners[0].x, corners[2].x), "piece x inside slot 0");
            Assert.That(p.y, Is.InRange(corners[0].y, corners[2].y), "piece y inside slot 0");

            var cam = Camera.main;
            var hud = GameObject.Find("GameplayHud").GetComponent<Canvas>();
            var vp = cam.WorldToViewportPoint(p);
            Assert.That(vp.x, Is.InRange(0f, 1f));
            Assert.That(vp.y, Is.InRange(0f, 1f));
            Assert.That(vp.z, Is.GreaterThan(cam.nearClipPlane), "in front of the camera");

            foreach (var r in piece.GetComponentsInChildren<MeshRenderer>())
            {
                if (r.name == "Shadow") continue;
                Assert.IsTrue(r.enabled && r.gameObject.activeInHierarchy, $"{r.name} visible");
                Assert.AreEqual(hud.sortingLayerID, r.sortingLayerID, $"{r.name} on the HUD sorting layer");
                Assert.Greater(r.sortingOrder, hud.sortingOrder, $"{r.name} drawn above the HUD");
                var mesh = r.GetComponent<MeshFilter>().sharedMesh;
                Assert.IsNotNull(mesh);
                Assert.Greater(mesh.vertexCount, 0, $"{r.name} has geometry");
            }
        });

        [UnityTearDown]
        public IEnumerator TearDown() => PlayModeCleanup.Run();
    }
}
