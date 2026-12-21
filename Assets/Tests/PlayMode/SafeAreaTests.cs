using System.Collections;
using Cysharp.Threading.Tasks;
using GraphNode.App.Scopes;
using GraphNode.Foundation.Services;
using GraphNode.Gameplay.View;
using GraphNode.UI.Common;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;

namespace GraphNode.Tests.PlayMode
{
    /// <summary>
    /// Có tai thỏ và thanh home: HUD, tấm vải và nút Gợi ý nằm trọn trong vùng an toàn, và khung HUD vẫn trùng khung thế
    /// giới (thu cùng tỉ lệ, cùng tâm) để mảnh bay vào ô đúng chỗ.
    /// </summary>
    public sealed class SafeAreaTests
    {
        [UnityTest]
        public IEnumerator Notch_KeepsHudAndFabricInsideSafeArea() => UniTask.ToCoroutine(async () =>
        {
            float w = Screen.width, h = Screen.height;
            // tỉ lệ khuyết của iPhone 1170 × 2532: tai thỏ 141 px, thanh home 102 px
            var safe = new Rect(0f, h * 102f / 2532f, w, h * (2532f - 141f - 102f) / 2532f);
            SafeFrame.Override = safe;
            HomeScope.SuppressAutoResume = true;
            await SceneManager.LoadSceneAsync(SceneIds.Gameplay);
            await UniTask.Yield();
            await UniTask.Yield();

            var cam = Camera.main;
            AssertInside(cam, safe, Corners("PatternCard"), "PatternCard");
            AssertInside(cam, safe, Corners("InfoCard"), "InfoCard");
            AssertInside(cam, safe, Corners("HintBooster"), "HintBooster");
            AssertInside(cam, safe, new[]
            {
                FabricLayout.LayoutToWorld(FabricLayout.FabricX, FabricLayout.FabricY),
                FabricLayout.LayoutToWorld(FabricLayout.FabricX + FabricLayout.FabricSize, FabricLayout.FabricY + FabricLayout.FabricSize)
            }, "fabric");

            // góc trên trái khung HUD trùng góc trên trái khung thế giới
            var content = (RectTransform)GameObject.Find("GameplayHud").transform.Find("Content");
            var c = new Vector3[4];
            content.GetWorldCorners(c);
            var hudTopLeft = cam.WorldToScreenPoint(c[1]);
            var worldTopLeft = cam.WorldToScreenPoint(FabricLayout.LayoutToWorld(0f, 0f));
            Assert.That(Vector2.Distance(hudTopLeft, worldTopLeft), Is.LessThan(1f), "HUD frame matches the world frame");
        });

        private static Vector3[] Corners(string name)
        {
            var go = GameObject.Find(name);
            Assert.IsNotNull(go, name);
            var c = new Vector3[4];
            ((RectTransform)go.transform).GetWorldCorners(c);
            return c;
        }

        private static void AssertInside(Camera cam, Rect safe, Vector3[] worldPoints, string what)
        {
            foreach (var p in worldPoints)
            {
                var s = cam.WorldToScreenPoint(p);
                Assert.That(s.x, Is.InRange(safe.xMin - 0.5f, safe.xMax + 0.5f), $"{what} x inside safe area");
                Assert.That(s.y, Is.InRange(safe.yMin - 0.5f, safe.yMax + 0.5f), $"{what} y inside safe area");
            }
        }

        [UnityTearDown]
        public IEnumerator TearDown()
        {
            SafeFrame.Override = null;
            return PlayModeCleanup.Run();
        }
    }
}
