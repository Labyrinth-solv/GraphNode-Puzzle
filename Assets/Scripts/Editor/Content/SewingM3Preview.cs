using System.IO;
using System.Linq;
using GraphNode.Data.Configs;
using GraphNode.Meta.Sewing;
using GraphNode.UI.Common;
using TMPro;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.UI;

namespace GraphNode.Editor.Content
{
    /// <summary>Render prefab thật trong preview scene cô lập; không đổi scene đang mở hoặc vào Play Mode.</summary>
    public static class SewingM3Preview
    {
        [MenuItem("GraphNode/Preview/Capture Sewing M3")]
        public static void Capture()
        {
            Directory.CreateDirectory("Temp/SewingM3");
            foreach (string id in ProductContentOrder.ProductIds())
                Render(id, 5, id);
            foreach (float t in new[] { .10f, .24f, .40f, .9f, 1.5f }) Render("icecream", t, "icecream_" + Mathf.RoundToInt(t * 100));
            Debug.Log("[GraphNode] M3 previews saved to Temp/SewingM3 (all products in chapter order + press/reveal timeline)");
        }

        private static void Render(string id, float seconds, string file)
        {
            var scene = EditorSceneManager.NewPreviewScene();
            var previous = RenderTexture.active;
            RenderTexture target = null; Texture2D image = null; Camera camera = null;
            try
            {
                var root = (GameObject)PrefabUtility.InstantiatePrefab(AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Prefabs/UI/Sewing/SewingScreen.prefab"), scene);
                root.GetComponentInChildren<SewingScreen>(true).enabled = false;
                foreach (var fitter in root.GetComponentsInChildren<SafeFrameFitter>(true)) fitter.enabled = false;
                root.GetComponent<CanvasScaler>().enabled = false;
                var canvas = root.GetComponent<Canvas>(); canvas.renderMode = RenderMode.WorldSpace;
                var rect = (RectTransform)root.transform; rect.sizeDelta = new Vector2(1170, 2532); rect.localScale = Vector3.one / 3; rect.position = Vector3.zero;
                var content = root.transform.Find("Content"); content.GetComponent<CanvasGroup>().alpha = 1;
                content.Find("TapPrompt").gameObject.SetActive(false); content.Find("TapDot").gameObject.SetActive(false);
                content.Find("Done").gameObject.SetActive(true);
                content.Find("Done/Label/Text").GetComponent<TMP_Text>().text = "Hoàn thành!";
                content.Find("Done/Next/Text").GetComponent<TMP_Text>().text = "Màn tiếp";
                var finish = root.GetComponentInChildren<SewingFinishPresentation>(true); finish.Bind(id, null, null); finish.StartFinish();
                Canvas.ForceUpdateCanvases();
                var particles = root.GetComponentsInChildren<ParticleSystem>(true);
                float elapsed = 0;
                while (elapsed < seconds)
                {
                    float dt = Mathf.Min(1f / 60, seconds - elapsed);
                    finish.Tick(dt);
                    foreach (var ps in particles) if (ps.isPlaying || ps.particleCount > 0) ps.Simulate(dt, false, false, true);
                    elapsed += dt;
                }
                if (finish.Complete) content.Find("Done/Next").localScale = Vector3.one;
                if (seconds > .3f && seconds < 1.5f) content.Find("Completion/Particles/Steam").GetComponent<ParticleSystem>().Simulate(seconds - .3f, false, true, true);
                var config = AssetDatabase.LoadAssetAtPath<SewingFinishConfig>("Assets/Content/Configs/SewingFinishConfig.asset");
                var product = root.GetComponentsInChildren<ProductRevealView>(true).First(p => p.ProductId == id);
                float doneAt = config.Timing.DecorAt + product.DecorationCount * config.Timing.DecorInterval + config.Timing.DecorTail;
                if (seconds >= doneAt)
                    foreach (string particle in new[] { "ConfettiButtons", "ConfettiThreads" }) content.Find("Completion/Particles/" + particle).GetComponent<ParticleSystem>().Simulate(seconds - doneAt, false, true, true);
                var cameraGo = new GameObject("Sewing preview camera", typeof(Camera));
                UnityEngine.SceneManagement.SceneManager.MoveGameObjectToScene(cameraGo, scene);
                camera = cameraGo.GetComponent<Camera>(); camera.scene = scene;
                camera.overrideSceneCullingMask = EditorSceneManager.GetSceneCullingMask(scene);
                camera.orthographic = true; camera.orthographicSize = 422; camera.transform.position = new Vector3(0, 0, -1000);
                camera.nearClipPlane = .1f; camera.farClipPlane = 2000; camera.clearFlags = CameraClearFlags.SolidColor;
                camera.backgroundColor = new Color32(246, 239, 227, 255); camera.cullingMask = 1 << 31;
                foreach (var t in root.GetComponentsInChildren<Transform>(true)) t.gameObject.layer = 31;
                target = new RenderTexture(780, 1688, 24, RenderTextureFormat.ARGB32) { antiAliasing = 1 };
                camera.targetTexture = target; canvas.worldCamera = camera;
                Canvas.ForceUpdateCanvases(); foreach (var t in root.GetComponentsInChildren<TMP_Text>()) t.ForceMeshUpdate();
                camera.Render(); RenderTexture.active = target;
                image = new Texture2D(target.width, target.height, TextureFormat.RGB24, false);
                image.ReadPixels(new Rect(0, 0, target.width, target.height), 0, 0); image.Apply();
                File.WriteAllBytes("Temp/SewingM3/" + file + ".png", image.EncodeToPNG());
            }
            finally
            {
                RenderTexture.active = previous;
                if (camera != null) camera.targetTexture = null;
                if (image != null) Object.DestroyImmediate(image);
                if (target != null) { target.Release(); Object.DestroyImmediate(target); }
                EditorSceneManager.ClosePreviewScene(scene);
            }
        }
    }
}
