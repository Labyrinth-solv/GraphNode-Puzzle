using GraphNode.Core.Geometry;
using NUnit.Framework;

namespace GraphNode.Tests.EditMode
{
    public sealed class FrameFitTests
    {
        private static readonly Float2 Frame = new Float2(390f, 844f);

        [Test]
        public void FullScreenAtReferenceAspect_FillsExactly()
        {
            var fit = FrameFit.Fit(Frame, Float2.Zero, new Float2(1170f, 2532f));
            Assert.AreEqual(3f, fit.Scale, 1e-5f);
            Assert.AreEqual(585f, fit.Center.X, 1e-3f);
            Assert.AreEqual(1266f, fit.Center.Y, 1e-3f);
        }

        [Test]
        public void TallPhone_WidthLimited_InsetsFallInSpareHeight()
        {
            // máy 21:9 (1080 × 2520) khuyết 100 px trên, 60 px dưới: khung vẫn rộng trọn bề ngang
            var fit = FrameFit.Fit(Frame, new Float2(0f, 60f), new Float2(1080f, 2360f));
            Assert.AreEqual(1080f / 390f, fit.Scale, 1e-5f);
            Assert.AreEqual(540f, fit.Center.X, 1e-3f);
            Assert.AreEqual(60f + 1180f, fit.Center.Y, 1e-3f);
            Assert.LessOrEqual(844f * fit.Scale, 2360f + 1e-3f);
        }

        [Test]
        public void ReferenceAspectWithNotch_ShrinksAndStaysInsideSafeArea()
        {
            // máy cùng tỉ lệ bố cục, tai thỏ 141 px trên và thanh home 102 px dưới
            var min = new Float2(0f, 102f);
            var size = new Float2(1170f, 2532f - 141f - 102f);
            var fit = FrameFit.Fit(Frame, min, size);
            Assert.Less(fit.Scale, 3f);
            float top = fit.Center.Y + 422f * fit.Scale, bottom = fit.Center.Y - 422f * fit.Scale;
            Assert.LessOrEqual(top, min.Y + size.Y + 1e-3f);
            Assert.GreaterOrEqual(bottom, min.Y - 1e-3f);
            Assert.LessOrEqual(195f * fit.Scale * 2f, 1170f + 1e-3f);
        }

        [Test]
        public void Tablet_HeightLimited_CentersHorizontally()
        {
            var fit = FrameFit.Fit(Frame, Float2.Zero, new Float2(1536f, 2048f));
            Assert.AreEqual(2048f / 844f, fit.Scale, 1e-5f);
            Assert.AreEqual(768f, fit.Center.X, 1e-3f);
        }

        [Test]
        public void EmptySafeArea_ReturnsUnitScale()
        {
            var fit = FrameFit.Fit(Frame, Float2.Zero, Float2.Zero);
            Assert.AreEqual(1f, fit.Scale);
        }

        [Test]
        public void NotchedPhone_ContentBox_KeepsFullScaleAndUsesTheMargins()
        {
            // iPhone 1170 × 2532, tai thỏ 141 px, thanh home 102 px; nội dung là dải y 72–824 pt của khung
            var cMin = new Float2(0f, 1f - 824f / 844f);
            var cMax = new Float2(1f, 1f - 72f / 844f);
            var safeMin = new Float2(0f, 102f);
            var safeSize = new Float2(1170f, 2532f - 141f - 102f);
            var fit = FrameFit.Fit(Frame, cMin, cMax, safeMin, safeSize);
            Assert.AreEqual(3f, fit.Scale, 1e-5f, "no shrink: the content strip fits the safe height");
            float frameTop = fit.Center.Y + 422f * fit.Scale;
            float contentTop = frameTop - 72f * fit.Scale, contentBottom = frameTop - 824f * fit.Scale;
            Assert.LessOrEqual(contentTop, safeMin.Y + safeSize.Y + 1e-3f);
            Assert.GreaterOrEqual(contentBottom, safeMin.Y - 1e-3f);
        }

        [Test]
        public void ContentBox_TooTall_ShrinksToSafeHeight()
        {
            var cMin = new Float2(0f, 0.1f);
            var cMax = new Float2(1f, 0.9f);
            var fit = FrameFit.Fit(Frame, cMin, cMax, Float2.Zero, new Float2(1170f, 2000f));
            Assert.AreEqual(2000f / (844f * 0.8f), fit.Scale, 1e-4f);
            Assert.AreEqual(1000f, fit.Center.Y, 1e-3f, "symmetric content keeps the frame centred");
        }
    }
}
