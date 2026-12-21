using System;
using System.IO;
using GraphNode.Services.Audio;
using UnityEditor;
using UnityEngine;

namespace GraphNode.Editor.Content
{
    /// <summary>
    /// Dựng prefab AppRoot (gốc phạm vi App: AudioListener, pool giọng, âm lặp có bộ lọc) và gán vào AppAssets. Chạy lại an
    /// toàn: prefab đã có thì giữ nguyên (người dùng có thể đã chỉnh trong Editor), chỉ gán lại vào AppAssets nếu thiếu.
    /// </summary>
    public static class AppRootScaffold
    {
        private const string ProductCatalogPath = "Assets/Content/Products/ProductCatalog.asset";
        private const float Ui = 3f;

        /// <summary>
        /// Thêm lớp phủ chuyển cảnh vào AppRoot đã có (Canvas Overlay riêng, trên mọi Canvas của scene) và gán vào host.
        /// Có rồi thì dựng lại theo mã này.
        /// </summary>
        [MenuItem("GraphNode/Setup/Build Transition Cover")]
        public static void BuildTransitionCover()
        {
            var hostType = Type.GetType("GraphNode.App.Scopes.AppScopeHost, GraphNode.App");
            if (hostType == null) { Debug.LogError("[GraphNode] AppScopeHost type not found"); return; }
            EnsureTransitionCover(hostType);
        }

        private static void EnsureTransitionCover(Type hostType)
        {
            CozyUiAssets.Ensure();
            var root = PrefabUtility.LoadPrefabContents(PrefabPath);
            try
            {
                var old = root.transform.Find("TransitionCover");
                if (old != null) UnityEngine.Object.DestroyImmediate(old.gameObject);
                var go = new GameObject("TransitionCover", typeof(RectTransform));
                go.transform.SetParent(root.transform, false);
                var canvas = go.AddComponent<Canvas>();
                canvas.renderMode = RenderMode.ScreenSpaceOverlay;
                canvas.sortingOrder = 1000;
                var scaler = go.AddComponent<UnityEngine.UI.CanvasScaler>();
                scaler.uiScaleMode = UnityEngine.UI.CanvasScaler.ScaleMode.ScaleWithScreenSize;
                scaler.referenceResolution = new Vector2(1170, 2532);
                scaler.screenMatchMode = UnityEngine.UI.CanvasScaler.ScreenMatchMode.Expand;
                go.AddComponent<UnityEngine.UI.GraphicRaycaster>();
                var group = go.AddComponent<CanvasGroup>();
                group.alpha = 0f;
                group.blocksRaycasts = false;
                group.interactable = false;

                var bg = new GameObject("Background", typeof(RectTransform));
                bg.transform.SetParent(go.transform, false);
                var bgRect = (RectTransform)bg.transform;
                bgRect.anchorMin = Vector2.zero; bgRect.anchorMax = Vector2.one; bgRect.offsetMin = bgRect.offsetMax = Vector2.zero;
                // màu nền bàn may (#F6EFE3) như Home và Gameplay để chuyển cảnh không chớp
                bg.AddComponent<UnityEngine.UI.Image>().color = new Color32(0xF6, 0xEF, 0xE3, 0xFF);

                string[] sprites = { "loading_dot_sage", "loading_dot_blue", "loading_dot_mustard" };
                var dots = new RectTransform[sprites.Length];
                for (int i = 0; i < sprites.Length; i++)
                {
                    var dot = new GameObject("Dot" + (i + 1), typeof(RectTransform));
                    dot.transform.SetParent(go.transform, false);
                    var rect = (RectTransform)dot.transform;
                    rect.anchorMin = rect.anchorMax = rect.pivot = new Vector2(0.5f, 0.5f);
                    rect.sizeDelta = new Vector2(18, 18) * Ui;
                    rect.anchoredPosition = new Vector2((i - 1) * 28f * Ui, 0f);
                    var image = dot.AddComponent<UnityEngine.UI.Image>();
                    image.sprite = CozyUiAssets.Sprite(sprites[i]);
                    image.raycastTarget = false;
                    dot.SetActive(false);
                    dots[i] = rect;
                }

                var cover = go.AddComponent<GraphNode.UI.Common.TransitionCover>();
                var coverSo = new SerializedObject(cover);
                coverSo.FindProperty("group").objectReferenceValue = group;
                var dotsProp = coverSo.FindProperty("dots");
                dotsProp.arraySize = dots.Length;
                for (int i = 0; i < dots.Length; i++) dotsProp.GetArrayElementAtIndex(i).objectReferenceValue = dots[i];
                coverSo.ApplyModifiedPropertiesWithoutUndo();

                var host = root.GetComponent(hostType);
                var hostSo = new SerializedObject(host);
                hostSo.FindProperty("transitionCover").objectReferenceValue = cover;
                hostSo.ApplyModifiedPropertiesWithoutUndo();
                PrefabUtility.SaveAsPrefabAsset(root, PrefabPath);
                Debug.Log("[GraphNode] AppRoot transition cover built");
            }
            finally { PrefabUtility.UnloadPrefabContents(root); }
        }

        private const string PrefabPath = "Assets/Prefabs/App/AppRoot.prefab";
        private const string AppAssetsPath = "Assets/Content/Configs/AppAssets.asset";
        // số giọng như pool cũ dựng trong code; chỉnh tiếp trong prefab
        private const int Voices = 12;
        // id trùng clip trong AudioLibrary và hằng số trong DragAudio
        private static readonly string[] LoopIds = { "hum_loop", "rustle_loop" };

        [MenuItem("GraphNode/Setup/Build App Root")]
        public static void Build()
        {
            // AppScopeHost ở assembly App, Editor không tham chiếu App nên tìm theo tên lớp
            var hostType = Type.GetType("GraphNode.App.Scopes.AppScopeHost, GraphNode.App");
            if (hostType == null) { Debug.LogError("[GraphNode] AppScopeHost type not found"); return; }

            var prefab = AssetDatabase.LoadAssetAtPath<GameObject>(PrefabPath);
            if (prefab == null)
            {
                Directory.CreateDirectory(Path.GetDirectoryName(PrefabPath));
                var root = new GameObject("AppRoot");
                try
                {
                    var host = root.AddComponent(hostType);
                    root.AddComponent<AudioListener>();
                    var rig = root.AddComponent<AudioRig>();

                    var voicesGo = new GameObject("Voices");
                    voicesGo.transform.SetParent(root.transform, false);
                    var rigSo = new SerializedObject(rig);
                    var voices = rigSo.FindProperty("voices");
                    voices.arraySize = Voices;
                    for (int i = 0; i < Voices; i++)
                    {
                        var src = voicesGo.AddComponent<AudioSource>();
                        src.playOnAwake = false;
                        src.spatialBlend = 0f;
                        voices.GetArrayElementAtIndex(i).objectReferenceValue = src;
                    }

                    var loops = rigSo.FindProperty("loops");
                    loops.arraySize = LoopIds.Length;
                    for (int i = 0; i < LoopIds.Length; i++)
                    {
                        // mỗi âm lặp một đối tượng con: bộ lọc áp lên mọi nguồn cùng đối tượng
                        var child = new GameObject("Loop " + LoopIds[i]);
                        child.transform.SetParent(root.transform, false);
                        var src = child.AddComponent<AudioSource>();
                        src.playOnAwake = false;
                        src.spatialBlend = 0f;
                        src.loop = true;
                        var lp = child.AddComponent<AudioLowPassFilter>();
                        lp.enabled = false;
                        var slot = loops.GetArrayElementAtIndex(i);
                        slot.FindPropertyRelative("id").stringValue = LoopIds[i];
                        slot.FindPropertyRelative("source").objectReferenceValue = src;
                        slot.FindPropertyRelative("filter").objectReferenceValue = lp;
                    }
                    rigSo.ApplyModifiedPropertiesWithoutUndo();

                    var hostSo = new SerializedObject(host);
                    hostSo.FindProperty("audioRig").objectReferenceValue = rig;
                    hostSo.ApplyModifiedPropertiesWithoutUndo();

                    prefab = PrefabUtility.SaveAsPrefabAsset(root, PrefabPath);
                }
                finally
                {
                    UnityEngine.Object.DestroyImmediate(root);
                }
                Debug.Log($"[GraphNode] Created {PrefabPath}");
            }

            EnsureTransitionCover(hostType);

            var appAssets = AssetDatabase.LoadAssetAtPath<ScriptableObject>(AppAssetsPath);
            if (appAssets == null) { Debug.LogError($"[GraphNode] {AppAssetsPath} not found"); return; }
            var so = new SerializedObject(appAssets);
            var productsField = so.FindProperty("products");
            if (productsField != null && productsField.objectReferenceValue == null)
            {
                productsField.objectReferenceValue = AssetDatabase.LoadAssetAtPath<ScriptableObject>(ProductCatalogPath);
                so.ApplyModifiedPropertiesWithoutUndo();
                EditorUtility.SetDirty(appAssets);
                AssetDatabase.SaveAssets();
                Debug.Log("[GraphNode] AppAssets.products assigned");
            }
            var field = so.FindProperty("appRoot");
            if (field.objectReferenceValue == null)
            {
                field.objectReferenceValue = prefab.GetComponent(hostType);
                so.ApplyModifiedPropertiesWithoutUndo();
                EditorUtility.SetDirty(appAssets);
                AssetDatabase.SaveAssets();
                Debug.Log("[GraphNode] AppAssets.appRoot assigned");
            }
        }
    }
}
