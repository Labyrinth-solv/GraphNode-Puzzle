using GraphNode.Core.Geometry;
using GraphNode.Core.Sewing;
using NUnit.Framework;

namespace GraphNode.Tests.EditMode
{
    /// <summary>
    /// Bước đặt mảnh của màn ghép: nhặt mảnh trong khay, thả gần ô thì hút vào, xa thì về khay; khớp sản phẩm quá cỡ vào
    /// vòng chỉ của vải nền bằng cách co đều (đặc tả mục Đặt mảnh và hoàn thiện sản phẩm).
    /// </summary>
    public sealed class SewingBoardTests
    {
        private static readonly SewingParams P = SewingParams.WebDemo;

        // một mảnh vuông 0,2…0,8 bề rộng vải, đặt ở (70, 210) tỉ lệ 250: ô có tâm (195, 335), nửa cạnh 75
        private static SewingBoard OneSquare(out Float2 target)
        {
            var place = new[] { new PiecePlacement(new Float2(70f, 210f), 250f) };
            target = new Float2(195f, 335f);
            return new SewingBoard(P, place, new[] { new Float2(0.2f, 0.2f) }, new[] { new Float2(0.8f, 0.8f) }, new[] { new Float2(195f, 704f) });
        }

        private static void Settle(SewingBoard b)
        {
            for (int i = 0; i < 60; i++) b.Tick(1f / 60f);
        }

        [Test]
        public void PieceStartsInTheTray_HalfSize()
        {
            var b = OneSquare(out _);
            Assert.AreEqual(new Float2(195f, 704f), b.Position(0));
            Assert.AreEqual(0.5f, b.Scale(0), 1e-6f);
            Assert.IsFalse(b.AllPlaced);
        }

        [Test]
        public void DropNearTheSlot_SnapsIn_AndGrowsToFullSize()
        {
            var b = OneSquare(out var target);
            Assert.AreEqual(0, b.Pick(new Float2(195f, 704f), new[] { 0 }));
            b.Drag(target + new Float2(30f, -20f)); // trong vùng hút 46 pt
            Assert.AreEqual(DropResult.Placed, b.Drop());
            Settle(b);
            Assert.IsTrue(b.AllPlaced);
            Assert.AreEqual(target, b.Position(0));
            Assert.AreEqual(1f, b.Scale(0), 1e-3f);
        }

        [Test]
        public void DropFarFromTheSlot_ReturnsToTheTray()
        {
            var b = OneSquare(out var target);
            b.Pick(new Float2(195f, 704f), new[] { 0 });
            b.Drag(target + new Float2(60f, 0f));
            Assert.AreEqual(DropResult.Returned, b.Drop());
            Settle(b);
            Assert.IsFalse(b.IsPlaced(0));
            Assert.AreEqual(new Float2(195f, 704f), b.Position(0));
            Assert.AreEqual(0.5f, b.Scale(0), 1e-3f);
        }

        [Test]
        public void Pick_MissesOutsideTheTouchArea_AndIgnoresPlacedPieces()
        {
            var b = OneSquare(out var target);
            // nửa cạnh trong khay 37,5 + nới 14
            Assert.AreEqual(-1, b.Pick(new Float2(195f + 52f, 704f), new[] { 0 }));
            Assert.AreEqual(0, b.Pick(new Float2(195f + 50f, 704f), new[] { 0 }));
            b.Drag(target);
            b.Drop();
            Settle(b);
            Assert.AreEqual(-1, b.Pick(target, new[] { 0 }), "a placed piece stays put");
        }

        [Test]
        public void Fit_LeavesASmallProduct_AndShrinksALargeOneUniformly()
        {
            var square = new Float2[] { new Float2(0.2f, 0.2f), new Float2(0.8f, 0.2f), new Float2(0.8f, 0.8f), new Float2(0.2f, 0.8f) };
            var small = new[] { new PiecePlacement(new Float2(70f, 270f), 250f) }; // tâm (195, 395), nửa đường chéo 106
            var outSmall = new PiecePlacement[1];
            ProductLayout.Fit(P, small, new[] { square }, outSmall);
            Assert.AreEqual(small[0].Origin, outSmall[0].Origin);
            Assert.AreEqual(250f, outSmall[0].Scale);

            // hai mảnh cạnh nhau quá vòng 150: co đều quanh tâm khung bao và đưa tâm về tâm vải nền
            var big = new[] { new PiecePlacement(new Float2(0f, 300f), 300f), new PiecePlacement(new Float2(180f, 300f), 300f) };
            var outBig = new PiecePlacement[2];
            ProductLayout.Fit(P, big, new[] { square, square }, outBig);
            Assert.AreEqual(outBig[0].Scale, outBig[1].Scale, 1e-4f, "same factor for every piece");
            Assert.Less(outBig[0].Scale, 300f);
            float maxR = 0f;
            for (int i = 0; i < 2; i++)
                foreach (var f in square) maxR = System.Math.Max(maxR, Float2.Distance(outBig[i].ToLayout(f), P.BaseCenter));
            Assert.AreEqual(150f, maxR, 0.5f, "the farthest corner lands on the fit circle");
        }
    }
}
