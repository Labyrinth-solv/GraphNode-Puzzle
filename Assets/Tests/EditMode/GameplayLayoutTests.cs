using GraphNode.Core.Geometry;
using GraphNode.Data.Configs;
using GraphNode.Gameplay.View;
using NUnit.Framework;
using UnityEditor;
using UnityEngine;

namespace GraphNode.Tests.EditMode
{
    /// <summary>
    /// Bố cục vùng chơi phương án A (2026-12-21): tấm vải vuông to hết bề ngang ngay dưới hàng thẻ, nút Gợi ý tròn nhỏ ở
    /// góc dưới, chừa dải trống cho ngón tay khi kéo node ở đáy vải. Số đo bằng pt của khung 390×844.
    /// </summary>
    public sealed class GameplayLayoutTests
    {
        private const string HudPath = "Assets/Prefabs/UI/Gameplay/GameplayHud.prefab";
        private const string BoardPath = "Assets/Prefabs/Gameplay/PuzzleBoard.prefab";
        private const string InputPath = "Assets/Content/Configs/InputConfig.asset";
        // Canvas HUD: 1 pt = 3 đơn vị (mục 5.13)
        private const float CanvasPerPt = 3f;
        private const float MinTouchPt = 44f;

        private static float CardTop => FabricLayout.FabricY - FabricLayout.CardBorder;
        private static float CardBottom => FabricLayout.FabricY + FabricLayout.FabricSize + FabricLayout.CardBorder;

        [Test]
        public void Fabric_IsSquareAndFillsTheWidth_InsideTheFrame()
        {
            Assert.GreaterOrEqual(FabricLayout.FabricSize, 380f, "fabric must use the full frame width (plan A: 380–386 pt)");
            Assert.GreaterOrEqual(FabricLayout.FabricX - FabricLayout.CardBorder, 0f, "card must not leave the frame on the left");
            Assert.LessOrEqual(FabricLayout.FabricX + FabricLayout.FabricSize + FabricLayout.CardBorder, FabricLayout.ScreenWidth,
                "card must not leave the frame on the right");
            // lề hai bên bằng nhau để tấm vải nằm giữa khung
            Assert.AreEqual(FabricLayout.ScreenWidth * 0.5f, FabricLayout.FabricX + FabricLayout.FabricSize * 0.5f, 0.01f);
            var tl = FabricLayout.FabricToWorld(new Float2(0f, 0f));
            var br = FabricLayout.FabricToWorld(new Float2(1f, 1f));
            Assert.AreEqual(FabricLayout.FabricSize, br.x - tl.x, 0.001f);
            Assert.AreEqual(FabricLayout.FabricSize, tl.y - br.y, 0.001f, "fabric stays square so level geometry is unchanged");
            var back = FabricLayout.WorldToFabric(FabricLayout.FabricToWorld(new Float2(0.3f, 0.8f)));
            Assert.AreEqual(0.3f, back.X, 1e-4f);
            Assert.AreEqual(0.8f, back.Y, 1e-4f);
        }

        [Test]
        public void BoardCard_WrapsTheFabricWithItsThinBorder()
        {
            var board = AssetDatabase.LoadAssetAtPath<GameObject>(BoardPath);
            var card = board.transform.Find("Fabric").GetComponent<SpriteRenderer>();
            Assert.AreEqual("fabric_card_wide", card.sprite.name);
            var size = card.sprite.bounds.size;
            float expected = FabricLayout.FabricSize + 2f * FabricLayout.CardBorder;
            Assert.AreEqual(expected, size.x, 0.5f);
            Assert.AreEqual(expected, size.y, 0.5f);
            var center = FabricLayout.FabricToWorld(new Float2(0.5f, 0.5f));
            var at = board.transform.position + card.transform.localPosition;
            Assert.AreEqual(center.x, at.x, 0.01f);
            Assert.AreEqual(center.y, at.y, 0.01f, "card must be centered on the fabric");
        }

        [Test]
        public void Fabric_SitsRightBelowTheCardRow()
        {
            var content = HudContent();
            foreach (string path in new[] { "PatternCard", "InfoCard" })
            {
                var r = LayoutRect(content, path);
                Assert.LessOrEqual(r.yMax, CardTop, path + " must not overlap the fabric card");
                Assert.LessOrEqual(CardTop - r.yMax, 12f, "fabric card must move up close to " + path);
            }
        }

        [Test]
        public void HintButton_IsASmallCornerButton_WithBadge_AndLeavesAFingerBand()
        {
            var content = HudContent();
            var hint = LayoutRect(content, "HintBooster");
            Assert.GreaterOrEqual(hint.width, MinTouchPt, "hint touch area width");
            Assert.GreaterOrEqual(hint.height, MinTouchPt, "hint touch area height");
            Assert.LessOrEqual(hint.width, 72f, "hint button must stay small");
            Assert.AreEqual(hint.width, hint.height, 0.01f, "hint button is round");
            Assert.LessOrEqual(hint.xMin, 24f, "hint button sits in the bottom corner");
            Assert.LessOrEqual(hint.yMax, 824f - 8f + 0.01f, "hint button stays inside the safe content strip");

            var image = content.Find("HintBooster").GetComponent<UnityEngine.UI.Image>();
            Assert.AreEqual("ui_round_button", image.sprite.name);
            Assert.IsTrue(image.raycastTarget);
            var badge = content.Find("HintBooster/CountBadge");
            Assert.IsNotNull(badge);
            Assert.IsTrue(badge.gameObject.activeSelf, "hint count badge stays visible");
            Assert.IsNotNull(badge.GetComponentInChildren<TMPro.TMP_Text>(true));

            // node nâng lên trên ngón tay: kéo node ở đáy vải thì ngón tay nằm dưới thẻ vải, cần chỗ trống trước nút
            var input = AssetDatabase.LoadAssetAtPath<InputConfig>(InputPath);
            float band = hint.yMin - CardBottom;
            Assert.GreaterOrEqual(band, input.LiftPt + MinTouchPt, "finger band below the fabric");
        }

        [Test]
        public void TouchNumbersInPt_StayTheSameOnTheLargerFabric()
        {
            var input = AssetDatabase.LoadAssetAtPath<InputConfig>(InputPath);
            var so = new SerializedObject(input);
            var got = input.ToTouchParams(FabricLayout.FabricSize);
            Assert.AreEqual(so.FindProperty("nodePriorityPt").floatValue, got.NodePriority * FabricLayout.FabricSize, 0.01f);
            Assert.AreEqual(so.FindProperty("endpointBubblePt").floatValue, got.EndpointBubble * FabricLayout.FabricSize, 0.01f);
            Assert.GreaterOrEqual(got.NeedleHit * 2f * FabricLayout.FabricSize, MinTouchPt - 0.01f, "needle touch area");
            Assert.GreaterOrEqual(got.PickMin * 2f * FabricLayout.FabricSize, MinTouchPt, "smallest node pick area");
        }

        private static RectTransform HudContent()
        {
            var prefab = AssetDatabase.LoadAssetAtPath<GameObject>(HudPath);
            return (RectTransform)prefab.transform.Find("Content");
        }

        // khung riêng của phần tử (không gồm con như badge nhô ra) theo pt của bố cục 390×844 (gốc trên trái, y xuống)
        private static Rect LayoutRect(RectTransform content, string path)
        {
            var target = (RectTransform)content.Find(path);
            Assert.IsNotNull(target, path);
            // ghép biến đổi cục bộ lên tới Content: Canvas gốc của prefab asset chưa dựng nên toạ độ thế giới không dùng được
            var m = Matrix4x4.identity;
            for (Transform t = target; t != content; t = t.parent) m = Matrix4x4.TRS(t.localPosition, t.localRotation, t.localScale) * m;
            var r = target.rect;
            var a = m.MultiplyPoint3x4(r.min);
            var c = m.MultiplyPoint3x4(r.max);
            var size = content.rect.size;
            float x0 = (Mathf.Min(a.x, c.x) + size.x * 0.5f) / CanvasPerPt, x1 = (Mathf.Max(a.x, c.x) + size.x * 0.5f) / CanvasPerPt;
            float y0 = (size.y * 0.5f - Mathf.Max(a.y, c.y)) / CanvasPerPt, y1 = (size.y * 0.5f - Mathf.Min(a.y, c.y)) / CanvasPerPt;
            return Rect.MinMaxRect(x0, y0, x1, y1);
        }
    }
}
