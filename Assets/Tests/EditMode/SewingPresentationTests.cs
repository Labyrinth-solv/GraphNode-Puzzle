using System.Collections.Generic;
using System.IO;
using GraphNode.Core.Sewing;
using GraphNode.Data.Definitions;
using GraphNode.Foundation.Services;
using GraphNode.Meta.Sewing;
using GraphNode.UI.Common;
using NUnit.Framework;
using Newtonsoft.Json.Linq;
using UnityEditor;
using UnityEngine;
using UnityEngine.UI;

namespace GraphNode.Tests.EditMode
{
    public sealed class SewingPresentationTests
    {
        private const string PrefabPath = "Assets/Prefabs/UI/Sewing/SewingScreen.prefab";

        [Test]
        public void ArtAndContent_UseTheSameWebV2Snapshot()
        {
            var manifest = JObject.Parse(File.ReadAllText("Assets/Art/Sprites/SewingWebV2/manifest.json"));
            var expected = JObject.Parse(File.ReadAllText("Assets/Tests/EditMode/Fixtures/WebV2/expected.json"));
            foreach (var source in (JObject)manifest["hashes"])
                Assert.AreEqual((string)expected["hashes"][source.Key], (string)source.Value, source.Key + ": export both content and sewing art together");
        }

        [TestCase("Steam", 22)]
        [TestCase("ConfettiButtons", 47)]
        [TestCase("ConfettiThreads", 23)]
        public void NativeBurst_EmitsTheAuthoredParticleCount(string name, int count)
        {
            var root = Object.Instantiate(AssetDatabase.LoadAssetAtPath<GameObject>(PrefabPath));
            try
            {
                var ps = root.transform.Find("Content/Completion/Particles/" + name).GetComponent<ParticleSystem>();
                ps.Simulate(.05f, false, true, true);
                Assert.AreEqual(count, ps.particleCount);
            }
            finally { Object.DestroyImmediate(root); }
        }

        [Test]
        public void Prefab_ContainsNativeEffectsAndEveryCatalogProduct()
        {
            var prefab = AssetDatabase.LoadAssetAtPath<GameObject>(PrefabPath);
            Assert.NotNull(prefab.GetComponentInChildren<SafeFrameFitter>(true));
            // cú rung tính trong code theo thời gian của chuỗi, prefab không còn Animator
            Assert.IsNull(prefab.GetComponentInChildren<Animator>(true));
            var shakeRoot = new SerializedObject(prefab.GetComponentInChildren<SewingFinishPresentation>(true)).FindProperty("shakeRoot");
            Assert.NotNull(shakeRoot.objectReferenceValue, "shakeRoot is wired to Completion/Shake");
            var particles = prefab.GetComponentsInChildren<ParticleSystem>(true);
            Assert.AreEqual(5, particles.Length);
            foreach (var ps in particles)
            {
                Assert.IsFalse(ps.main.playOnAwake);
                Assert.IsFalse(ps.main.loop);
                Assert.NotNull(ps.GetComponent<ParticleSystemRenderer>().sharedMaterial);
            }
            var products = prefab.GetComponentsInChildren<ProductRevealView>(true);
            var catalog = AssetDatabase.LoadAssetAtPath<ProductCatalog>("Assets/Content/Products/ProductCatalog.asset");
            var ids = new HashSet<string>();
            foreach (var p in products)
            {
                Assert.IsTrue(ids.Add(p.ProductId));
                Assert.Greater(p.DecorationCount, 0);
                foreach (var image in p.GetComponentsInChildren<Image>(true)) Assert.NotNull(image.sprite, p.ProductId + "/" + image.name);
                var decorations = new SerializedObject(p).FindProperty("decorations");
                for (int i = 0; i < decorations.arraySize; i++)
                {
                    var frames = decorations.GetArrayElementAtIndex(i).FindPropertyRelative("frames");
                    Assert.AreEqual(10, frames.arraySize);
                    for (int f = 0; f < frames.arraySize; f++) Assert.NotNull(frames.GetArrayElementAtIndex(f).objectReferenceValue);
                }
            }
            // Tất cả asset sản phẩm đang có trong catalog phải được author sẵn, không sinh cây trang trí lúc chơi.
            var rows = new SerializedObject(catalog).FindProperty("products");
            Assert.AreEqual(rows.arraySize, ids.Count);
            for (int i = 0; i < rows.arraySize; i++) Assert.IsTrue(ids.Contains(((ProductDefinition)rows.GetArrayElementAtIndex(i).objectReferenceValue).Id));
        }

        [TestCase("icecream")]
        [TestCase("stocking")]
        [TestCase("catbox")]
        [TestCase("balloon")]
        public void Presentation_GatesNextAndCanBeReplayedWithoutCreatingObjects(string id)
        {
            var root = Object.Instantiate(AssetDatabase.LoadAssetAtPath<GameObject>(PrefabPath));
            try
            {
                var finish = root.GetComponentInChildren<SewingFinishPresentation>(true);
                var next = root.transform.Find("Content/Done/Next").gameObject;
                var audio = new AudioProbe();
                int count = root.GetComponentsInChildren<Transform>(true).Length;
                finish.Bind(id, audio, null); finish.StartFinish();
                Assert.IsFalse(next.activeSelf);
                Assert.AreEqual(Vector2.zero, finish.ShakeOffset, "still before the press hits");
                finish.Tick(.21f);
                Assert.Greater(finish.ShakeOffset.magnitude, 1f, "frame shakes right after the hit");
                finish.Tick(.40f);
                Assert.AreEqual(Vector2.zero, finish.ShakeOffset, "shake has settled");
                Assert.AreEqual(FinishPhase.Reveal, finish.Phase);
                Assert.IsFalse(next.activeSelf);
                finish.Tick(10);
                Assert.IsTrue(finish.Complete); Assert.IsTrue(next.activeSelf);
                Assert.AreEqual(1, audio.Done);
                finish.Tick(10); Assert.AreEqual(1, audio.Done);
                Assert.AreEqual(count, root.GetComponentsInChildren<Transform>(true).Length);
                finish.Bind(id, audio, null);
                Assert.IsFalse(next.activeSelf); Assert.IsFalse(finish.Complete);
                foreach (var ps in root.GetComponentsInChildren<ParticleSystem>(true)) Assert.AreEqual(0, ps.particleCount);
                finish.StartFinish(); finish.Tick(10);
                Assert.AreEqual(2, audio.Done);
            }
            finally { Object.DestroyImmediate(root); }
        }

        private sealed class AudioProbe : IAudioService
        {
            public int Done;
            public bool Muted { get; set; }
            public bool MusicMuted { get; set; }
            public void PlaySfx(string id, float volume = 1) { if (id == "product_done") Done++; }
            public void PlayNote(string id, int step, float volume = 1) { }
            public void SetLoop(string id, float volume, float pitch = 1, float lowpassHz = 0) { }
        }
    }
}
