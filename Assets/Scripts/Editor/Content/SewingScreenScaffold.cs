using GraphNode.Meta.Sewing;
using GraphNode.Services.Localization;
using GraphNode.UI.Common;
using TMPro;
using UnityEditor;
using UnityEngine;
using UnityEngine.UI;

namespace GraphNode.Editor.Content
{
    /// <summary>
    /// Dựng khung prefab màn ghép thành phẩm (Prefabs/UI/Sewing/SewingScreen) theo bố cục bản web, rồi người dùng chỉnh
    /// trong Editor; đã có thì bỏ qua. Canvas cùng chuẩn với HUD (mục 5.13: 1170 × 2532, PPU tham chiếu 100, số pt nhân 3).
    /// Thêm hai chuỗi của màn ghép vào bảng chuỗi nếu thiếu.
    /// </summary>
    public static class SewingScreenScaffold
    {
        private const string Folder = "Assets/Prefabs/UI/Sewing";
        private const string PrefabPath = Folder + "/SewingScreen.prefab";
        private const string ShapePrefab = "Assets/Prefabs/UI/Gameplay/SlotPiece.prefab";
        private const string Sprites = "Assets/Art/Sprites/WebDemo/";
        private const string Font = "Assets/Art/Fonts/Baloo2/static/Baloo2-Bold SDF.asset";
        private const string StringsPath = "Assets/Content/Strings/Strings_vi.asset";
        private const float Ui = 3f;
        private static readonly Color Ink = new Color32(0x4A, 0x3B, 0x35, 0xFF);

        [MenuItem("GraphNode/Scaffold/Build Sewing Screen")]
        public static void Build()
        {
            EnsureStrings();
            if (AssetDatabase.LoadAssetAtPath<GameObject>(PrefabPath) != null)
            {
                Debug.Log("[GraphNode] sewing screen prefab exists, kept");
                return;
            }
            if (!AssetDatabase.IsValidFolder(Folder)) AssetDatabase.CreateFolder("Assets/Prefabs/UI", "Sewing");

            var root = new GameObject("SewingScreen", typeof(RectTransform));
            var canvas = root.AddComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceCamera;
            canvas.planeDistance = 5f;
            canvas.sortingOrder = 30;
            // dự án Linear: màu đỉnh UI hiểu theo sRGB để mã màu hex (thẻ, mảnh vải) hiện đúng như bản web
            canvas.vertexColorAlwaysGammaSpace = true;
            var scaler = root.AddComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(390f, 844f) * Ui;
            scaler.screenMatchMode = CanvasScaler.ScreenMatchMode.Expand;
            scaler.referencePixelsPerUnit = 100f;
            root.AddComponent<GraphicRaycaster>();

            // khung nội dung nhận chạm (ảnh trong suốt) và mờ dần lúc vào
            var content = Child(root.transform, "Content");
            content.anchorMin = content.anchorMax = content.pivot = new Vector2(0.5f, 0.5f);
            content.sizeDelta = new Vector2(390f, 844f) * Ui;
            var catcher = content.gameObject.AddComponent<Image>();
            catcher.color = new Color(1f, 1f, 1f, 0f);
            var fade = content.gameObject.AddComponent<CanvasGroup>();
            // khung thu vào vùng an toàn cùng cách với HUD màn chơi
            content.gameObject.AddComponent<SafeFrameFitter>();

            var baseFabric = Shape(content, "Base");
            var tray = Child(content, "Tray");
            Place(tray, 20f, 628f, 350f, 152f);
            var trayImage = Sliced(tray, "ui_card");
            trayImage.color = new Color32(0xFB, 0xF7, 0xEF, 0xE6);
            var placed = Stretch(content, "Placed");
            var hints = Stretch(content, "Hints");
            var floating = Stretch(content, "Floating");
            var tap = Shape(content, "TapPrompt");

            var done = Child(content, "Done");
            done.anchorMin = done.anchorMax = new Vector2(0.5f, 0.5f);
            done.sizeDelta = new Vector2(390f, 844f) * Ui;
            var label = Child(done, "Label");
            Place(label, 101f, 115f, 188f, 50f);
            label.localRotation = Quaternion.Euler(0f, 0f, 3.4f);
            Sliced(label, "ui_card_outlined");
            var labelText = Text(label, "Text", 22f, Ink);
            var next = Child(done, "Next");
            Place(next, 95f, 732f, 200f, 58f);
            var nextImage = Sliced(next, "ui_card");
            nextImage.color = Ink;
            nextImage.raycastTarget = true;
            var button = next.gameObject.AddComponent<Button>();
            button.targetGraphic = nextImage;
            var nextText = Text(next, "Text", 19f, Color.white);

            var screen = content.gameObject.AddComponent<SewingScreen>();
            var so = new SerializedObject(screen);
            so.FindProperty("content").objectReferenceValue = content;
            so.FindProperty("fade").objectReferenceValue = fade;
            so.FindProperty("placedLayer").objectReferenceValue = placed;
            so.FindProperty("hintLayer").objectReferenceValue = hints;
            so.FindProperty("floatingLayer").objectReferenceValue = floating;
            so.FindProperty("tapPrompt").objectReferenceValue = tap;
            so.FindProperty("doneGroup").objectReferenceValue = done;
            so.FindProperty("doneLabel").objectReferenceValue = labelText;
            so.FindProperty("nextButton").objectReferenceValue = button;
            so.FindProperty("nextLabel").objectReferenceValue = nextText;
            so.FindProperty("shapePrefab").objectReferenceValue = AssetDatabase.LoadAssetAtPath<UIShapeGraphic>(ShapePrefab);
            so.ApplyModifiedPropertiesWithoutUndo();

            PrefabUtility.SaveAsPrefabAsset(root, PrefabPath);
            Object.DestroyImmediate(root);
            SewingM3Scaffold.Upgrade();
            AssetDatabase.SaveAssets();
            Debug.Log("[GraphNode] sewing screen prefab ready");
        }

        private static void EnsureStrings()
        {
            var table = AssetDatabase.LoadAssetAtPath<StringTable>(StringsPath);
            if (table == null) return;
            var so = new SerializedObject(table);
            var list = so.FindProperty("entries");
            (string k, string v)[] rows = { ("sew.done", "Hoàn thành!"), ("sew.next", "Màn tiếp") };
            foreach (var row in rows)
            {
                bool found = false;
                for (int i = 0; i < list.arraySize; i++)
                    if (list.GetArrayElementAtIndex(i).FindPropertyRelative("key").stringValue == row.k) found = true;
                if (found) continue;
                list.arraySize++;
                var e = list.GetArrayElementAtIndex(list.arraySize - 1);
                e.FindPropertyRelative("key").stringValue = row.k;
                e.FindPropertyRelative("value").stringValue = row.v;
            }
            so.ApplyModifiedPropertiesWithoutUndo();
            EditorUtility.SetDirty(table);
        }

        private static RectTransform Child(Transform parent, string name)
        {
            var go = new GameObject(name, typeof(RectTransform));
            go.transform.SetParent(parent, false);
            return (RectTransform)go.transform;
        }

        private static RectTransform Stretch(Transform parent, string name)
        {
            var r = Child(parent, name);
            r.anchorMin = Vector2.zero;
            r.anchorMax = Vector2.one;
            r.offsetMin = r.offsetMax = Vector2.zero;
            return r;
        }

        // pt từ góc trên trái của khung 390 × 844
        private static void Place(RectTransform r, float x, float y, float w, float h)
        {
            r.anchorMin = r.anchorMax = new Vector2(0f, 1f);
            r.pivot = new Vector2(0.5f, 0.5f);
            r.anchoredPosition = new Vector2((x + w * 0.5f) * Ui, -(y + h * 0.5f) * Ui);
            r.sizeDelta = new Vector2(w, h) * Ui;
        }

        private static UIShapeGraphic Shape(Transform parent, string name)
        {
            var r = Child(parent, name);
            r.gameObject.AddComponent<CanvasRenderer>();
            var g = r.gameObject.AddComponent<UIShapeGraphic>();
            g.raycastTarget = false;
            return g;
        }

        private static Image Sliced(RectTransform r, string sprite)
        {
            var img = r.gameObject.AddComponent<Image>();
            img.sprite = AssetDatabase.LoadAssetAtPath<Sprite>(Sprites + sprite + ".png");
            img.type = Image.Type.Sliced;
            img.raycastTarget = false;
            return img;
        }

        private static TMP_Text Text(RectTransform parent, string name, float size, Color color)
        {
            var r = Child(parent, name);
            r.anchorMin = Vector2.zero;
            r.anchorMax = Vector2.one;
            r.offsetMin = r.offsetMax = Vector2.zero;
            var t = r.gameObject.AddComponent<TextMeshProUGUI>();
            t.font = AssetDatabase.LoadAssetAtPath<TMP_FontAsset>(Font);
            t.fontSize = size * Ui;
            t.color = color;
            t.horizontalAlignment = HorizontalAlignmentOptions.Center;
            t.verticalAlignment = VerticalAlignmentOptions.Middle;
            t.raycastTarget = false;
            return t;
        }
    }
}
