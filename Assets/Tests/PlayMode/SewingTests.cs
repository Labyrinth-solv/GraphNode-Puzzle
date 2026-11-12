using System;
using System.Collections;
using Cysharp.Threading.Tasks;
using GraphNode.App.Scopes;
using GraphNode.Core.Geometry;
using GraphNode.Foundation.Services;
using GraphNode.Meta.Sewing;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;
using UnityEngine.UI;
using Object = UnityEngine.Object;

namespace GraphNode.Tests.PlayMode
{
    /// <summary>
    /// Màn ghép thành phẩm ở tiệm may: sản phẩm đủ mảnh thì về Home, kéo từng mảnh từ khay vào ô (qua đúng các sự kiện chạm
    /// của uGUI), chạm hoàn thiện, bấm nút sang mảnh đầu của sản phẩm sau.
    /// </summary>
    public sealed class SewingTests
    {
        [UnityTest]
        public IEnumerator Sew_PlaceEveryPiece_Finish_ThenNextProduct() => UniTask.ToCoroutine(async () =>
        {
            HomeScope.SuppressDevAutoStart = true;
            await SceneManager.LoadSceneAsync(SceneIds.Gameplay);
            await UniTask.Yield();
            var app = AppScope.Current;
            await app.Flow.SewProductAsync("cupcake", app.LifetimeToken);
            Assert.AreEqual(SceneIds.Home, SceneManager.GetActiveScene().name);
            await UniTask.Yield();

            var screen = Object.FindObjectOfType<SewingScreen>();
            Assert.IsNotNull(screen, "Home hosts the sewing screen");
            Assert.AreEqual(3, screen.Board.Count);
            await UniTask.Delay(TimeSpan.FromSeconds(0.8f), DelayType.DeltaTime);
            Assert.AreEqual("Place", screen.PhaseName);

            var raycaster = screen.GetComponentInParent<GraphicRaycaster>();
            var cam = screen.GetComponentInParent<Canvas>().worldCamera;
            var content = (RectTransform)screen.transform;
            PointerEventData Event(Float2 layout)
            {
                var local = new Vector3((layout.X - 195f) * 3f, (422f - layout.Y) * 3f, 0f);
                var screenPos = RectTransformUtility.WorldToScreenPoint(cam, content.TransformPoint(local));
                return new PointerEventData(EventSystem.current)
                {
                    pointerId = 0, position = screenPos,
                    pointerPressRaycast = new RaycastResult { module = raycaster }
                };
            }

            for (int i = 0; i < screen.Board.Count; i++)
            {
                screen.OnPointerDown(Event(screen.Board.Position(i)));
                Assert.AreEqual(i, screen.Board.Dragging, $"piece {i} picked from the tray");
                screen.OnDrag(Event(screen.Board.Target(i) + new Float2(10f, -8f)));
                screen.OnPointerUp(Event(screen.Board.Target(i) + new Float2(10f, -8f)));
                Assert.IsTrue(screen.Board.IsPlaced(i), $"piece {i} snaps into its slot");
                await UniTask.Delay(TimeSpan.FromSeconds(0.3f), DelayType.DeltaTime);
            }
            await UniTask.Yield();
            Assert.AreEqual("TapReady", screen.PhaseName);

            screen.OnPointerDown(Event(new Float2(195f, 395f)));
            Assert.AreEqual("Done", screen.PhaseName);
            await UniTask.Delay(TimeSpan.FromSeconds(0.4f), DelayType.DeltaTime);

            var next = screen.GetComponentInChildren<Button>();
            Assert.IsNotNull(next);
            next.onClick.Invoke();
            float until = Time.realtimeSinceStartup + 10f;
            while (SceneManager.GetActiveScene().name != SceneIds.Gameplay && Time.realtimeSinceStartup < until) await UniTask.Yield();
            await UniTask.Yield();
            var gameplay = Object.FindObjectOfType<GameplayScope>();
            Assert.IsNotNull(gameplay);
            Assert.AreEqual("duck_body", gameplay.Request.LevelId, "next product starts at its first piece");
        });

        [UnityTearDown]
        public IEnumerator TearDown() => PlayModeCleanup.Run();
    }
}
