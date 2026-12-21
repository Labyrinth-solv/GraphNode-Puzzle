using GraphNode.Data.Configs;
using NUnit.Framework;
using UnityEngine;

namespace GraphNode.Tests.EditMode
{
    /// <summary>
    /// Đường cong mặc định của chuỗi hoàn thiện lấy mẫu từ hàm ease của web-v2: chuyển từ công thức viết tay sang
    /// AnimationCurve không được làm đổi chuyển động.
    /// </summary>
    public sealed class SewingFinishConfigTests
    {
        private static void AssertMatches(AnimationCurve curve, System.Func<float, float> f, string name)
        {
            for (int i = 0; i <= 200; i++)
            {
                float t = i / 200f;
                Assert.AreEqual(f(t), curve.Evaluate(t), 0.002f, $"{name} at {t}");
            }
        }

        [Test]
        public void DefaultCurves_MatchTheWebEasing()
        {
            var c = ScriptableObject.CreateInstance<SewingFinishConfig>();
            try
            {
                AssertMatches(c.PressDownCurve, u => u * u, "press down");
                AssertMatches(c.LiftCurve, u => 1f - Mathf.Pow(1f - u, 3f), "lift");
                AssertMatches(c.WaveCurve, u => 1f - Mathf.Pow(1f - u, 3f), "wave");
                AssertMatches(c.RevealCurve, u => u < 0.5f ? 2f * u * u : 1f - Mathf.Pow(-2f * u + 2f, 2f) / 2f, "reveal");
                const float k = 1.70158f;
                AssertMatches(c.LabelCurve, u => 1f + (k + 1f) * Mathf.Pow(u - 1f, 3f) + k * Mathf.Pow(u - 1f, 2f), "label");
            }
            finally { Object.DestroyImmediate(c); }
        }

        [Test]
        public void ShippedAsset_KeepsTheWebDefaults()
        {
            var asset = UnityEditor.AssetDatabase.LoadAssetAtPath<SewingFinishConfig>("Assets/Content/Configs/SewingFinishConfig.asset");
            Assert.NotNull(asset);
            Assert.AreEqual(0.2f, asset.ShakeSeconds, 1e-6f);
            Assert.AreEqual(3f, asset.ShakeAmplitudePt, 1e-6f);
            Assert.AreEqual(18, asset.RevealSparkles);
            CollectionAssert.AreEqual(new[] { 40 }, asset.HitVibration);
            Assert.Greater(asset.LabelCurve.length, 2);
        }
    }
}
