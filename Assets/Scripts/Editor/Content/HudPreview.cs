using System.IO;
using GraphNode.Core.Levels;
using GraphNode.Data.Definitions;
using GraphNode.Foundation.Services;
using GraphNode.Gameplay.Hud;
using GraphNode.UI.Popups;
using TMPro;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

namespace GraphNode.Editor.Content
{
    /// <summary>
    /// Chụp prefab GameplayHud ở khung 1170 × 2532 (không cần Play Mode) ra Temp/HudPreview_*.png: HUD thường, mở bảng
    /// chọn màn, mở Cài đặt. Dùng để xem bố cục và sprite sau khi chạy scaffold.
    /// </summary>
    public static class HudPreview
    {
        private const string HudPath = "Assets/Prefabs/UI/Gameplay/GameplayHud.prefab";
        private const string CatalogPath = "Assets/Content/Levels/LevelCatalog.asset";

        [MenuItem("GraphNode/Preview/Capture Gameplay HUD")]
        public static void CaptureAll()
        {
            Capture("hud", null);
            Capture("menu", "menu");
            Capture("settings", "settings");
        }

        private static void Capture(string fileName, string open)
        {
            var scene = EditorSceneManager.NewPreviewScene();
            RenderTexture target = null;
            Texture2D image = null;
            var previous = RenderTexture.active;
            try
            {
                var hud = (GameObject)PrefabUtility.InstantiatePrefab(AssetDatabase.LoadAssetAtPath<GameObject>(HudPath), scene);
                foreach (var fitter in hud.GetComponentsInChildren<GraphNode.UI.Common.SafeFrameFitter>(true)) fitter.enabled = false;
                var canvas = hud.GetComponent<Canvas>();
                var scaler = hud.GetComponent<UnityEngine.UI.CanvasScaler>();
                if (scaler != null) scaler.enabled = false;
                canvas.renderMode = RenderMode.WorldSpace;
                var rect = (RectTransform)hud.transform;
                rect.sizeDelta = new Vector2(1170, 2532);
                rect.localScale = Vector3.one;
                rect.position = Vector3.zero;
                var view = hud.GetComponentInChildren<HudView>(true);
                var catalog = AssetDatabase.LoadAssetAtPath<LevelCatalog>(CatalogPath);
                var progress = new PreviewProgress(catalog);
                var localizer = new GraphNode.Services.Localization.TableLocalizer(
                    AssetDatabase.LoadAssetAtPath<GraphNode.Services.Localization.StringTable>("Assets/Content/Strings/Strings_vi.asset"));
                const string current = "tote_bag";
                if (view.Header != null && catalog != null && catalog.TryLoad(current, out var level))
                    view.Header.SetLevel(LevelMenuModel.Format(localizer, LevelMenuModel.LevelKey, LevelMenuModel.ProductNumber(catalog, current)),
                        level.Difficulty, LevelMenuModel.TierName(localizer, level.Difficulty).ToUpperInvariant());
                if (open == "menu") ShowMenu(view.LevelMenu, LevelMenuModel.Build(catalog, progress, localizer, current, false));
                if (open == "settings")
                {
                    var panel = view.SettingsPanel;
                    panel.gameObject.SetActive(true);
                    panel.SetTexts(localizer);
                    panel.SetStates(true, true, false);
                    ShowGroup(panel.gameObject);
                }

                var cameraObject = new GameObject("HUD preview camera", typeof(Camera));
                UnityEngine.SceneManagement.SceneManager.MoveGameObjectToScene(cameraObject, scene);
                var camera = cameraObject.GetComponent<Camera>();
                camera.scene = scene;
                camera.overrideSceneCullingMask = EditorSceneManager.GetSceneCullingMask(scene);
                camera.orthographic = true;
                camera.orthographicSize = 2532 * 0.5f;
                camera.transform.position = new Vector3(0, 0, -1000);
                camera.nearClipPlane = 0.1f; camera.farClipPlane = 2000;
                camera.clearFlags = CameraClearFlags.SolidColor;
                camera.backgroundColor = new Color32(246, 239, 227, 255);
                camera.cullingMask = 1 << 31;
                foreach (var t in hud.GetComponentsInChildren<Transform>(true)) t.gameObject.layer = 31;
                target = new RenderTexture(1170, 2532, 24, RenderTextureFormat.ARGB32) { antiAliasing = 4 };
                camera.targetTexture = target;
                canvas.worldCamera = camera;
                Canvas.ForceUpdateCanvases();
                foreach (var text in hud.GetComponentsInChildren<TMP_Text>()) text.ForceMeshUpdate();
                Canvas.ForceUpdateCanvases();
                camera.Render();
                RenderTexture.active = target;
                image = new Texture2D(target.width, target.height, TextureFormat.RGB24, false);
                image.ReadPixels(new Rect(0, 0, target.width, target.height), 0, 0);
                image.Apply();
                camera.targetTexture = null;
                Directory.CreateDirectory("Temp");
                File.WriteAllBytes($"Temp/HudPreview_{fileName}.png", image.EncodeToPNG());
                Debug.Log($"[GraphNode] HUD preview written to Temp/HudPreview_{fileName}.png");
            }
            finally
            {
                RenderTexture.active = previous;
                if (target != null) Object.DestroyImmediate(target);
                if (image != null) Object.DestroyImmediate(image);
                EditorSceneManager.ClosePreviewScene(scene);
            }
        }

        // dựng nội dung bảng như lúc chạy nhưng không chạy hoạt ảnh (Editor không có vòng lặp người chơi)
        private static void ShowMenu(LevelMenuView menu, System.Collections.Generic.List<LevelMenuSection> sections)
        {
            menu.gameObject.SetActive(true);
            var build = typeof(LevelMenuView).GetMethod("Rebuild", System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.NonPublic);
            build.Invoke(menu, new object[] { sections });
            var titles = (System.Collections.Generic.List<TMP_Text>)typeof(LevelMenuView)
                .GetField("_titles", System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.NonPublic).GetValue(menu);
            var chips = (System.Collections.Generic.List<System.Collections.Generic.List<LevelMenuChip>>)typeof(LevelMenuView)
                .GetField("_chips", System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.NonPublic).GetValue(menu);
            for (int s = 0; s < sections.Count; s++)
            {
                titles[s].text = sections[s].Title;
                for (int i = 0; i < sections[s].Items.Count; i++) chips[s][i].Show(sections[s].Items[i]);
            }
            ShowGroup(menu.gameObject);
        }

        private static void ShowGroup(GameObject root)
        {
            var group = root.GetComponent<CanvasGroup>();
            if (group != null) { group.alpha = 1f; group.interactable = true; }
        }

        // tiến trình giả: xong 5 màn đầu, để thấy đủ ba kiểu chip
        private sealed class PreviewProgress : IProgression
        {
            private readonly LevelCatalog _catalog;
            public PreviewProgress(LevelCatalog catalog) => _catalog = catalog;
            private int Index(string id)
            {
                for (int i = 0; i < _catalog.Levels.Count; i++) if (_catalog.Levels[i].id == id) return i;
                return -1;
            }
            public bool IsCompleted(string levelId) { int i = Index(levelId); return i >= 0 && i < 5; }
            public bool IsUnlocked(string levelId) { int i = Index(levelId); return i >= 0 && i <= 5; }
            public string ResumeLevelId => null;
        }
    }
}
