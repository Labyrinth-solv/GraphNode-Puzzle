using System;
using System.Collections.Generic;
using GraphNode.Gameplay.Hud;
using GraphNode.UI.Common;
using GraphNode.UI.Popups;
using TMPro;
using UnityEditor;
using UnityEngine;
using UnityEngine.UI;
using Object = UnityEngine.Object;

namespace GraphNode.Editor.Content
{
    /// <summary>
    /// Dựng prefab header màn chơi, bảng chọn màn và panel Cài đặt rồi đặt vào GameplayHud (tài liệu kiến trúc mục 5.13).
    /// Bố cục theo khung 390 × 844 pt (Canvas 3 đơn vị/pt). Chạy lại được: prefab đã có thì dựng lại từ đầu theo mã này,
    /// nên chỉnh bố cục ở đây chứ không chỉnh tay trong prefab.
    /// </summary>
    public static class GameplayPanelsScaffold
    {
        public const string HeaderPath = "Assets/Prefabs/UI/Gameplay/LevelHeader.prefab";
        public const string MenuPath = "Assets/Prefabs/UI/Gameplay/LevelMenu.prefab";
        public const string SettingsPath = "Assets/Prefabs/UI/Popups/SettingsPanel.prefab";
        private const string HudPath = "Assets/Prefabs/UI/Gameplay/GameplayHud.prefab";
        private const string StringsPath = "Assets/Content/Strings/Strings_vi.asset";
        private const string AppAssetsPath = "Assets/Content/Configs/AppAssets.asset";
        private const string CatalogPath = "Assets/Content/Levels/LevelCatalog.asset";
        private const float Ui = 3f;
        private const float FrameW = 390f, FrameH = 844f;

        private static readonly Color Ink = new Color32(0x4A, 0x3B, 0x35, 0xFF);

        [MenuItem("GraphNode/Scaffold/Build Header, Level Menu and Settings")]
        public static void Build()
        {
            WebV2HeaderAssets.Ensure();
            CozyUiAssets.Ensure();
            DefaultConfigCreatorFolders.Ensure("Assets/Prefabs/UI/Gameplay");
            DefaultConfigCreatorFolders.Ensure("Assets/Prefabs/UI/Popups");
            Save(BuildHeader(), HeaderPath);
            Save(BuildMenu(), MenuPath);
            Save(BuildSettings(), SettingsPath);
            InstallInHud();
            AddStrings();
            LinkCatalog();
            AssetDatabase.SaveAssets();
            Debug.Log("[GraphNode] Built LevelHeader, LevelMenu, SettingsPanel and installed them in GameplayHud");
        }

        // ---------- header ----------

        private static GameObject BuildHeader()
        {
            var root = NewRoot("LevelHeader");
            var view = root.AddComponent<LevelHeaderView>();

            var left = Rect((RectTransform)root.transform, "Left", 20, 16, 300, 44);
            var row = left.gameObject.AddComponent<HorizontalLayoutGroup>();
            row.spacing = 8 * Ui;
            row.childAlignment = TextAnchor.MiddleLeft;
            row.childControlWidth = true; row.childControlHeight = false;
            row.childForceExpandWidth = false; row.childForceExpandHeight = false;

            // pill cao 32 pt nhưng vùng chạm 44 pt: nút trong suốt bọc nền pill
            var pill = Rect(left, "LevelPill", 0, 0, 90, 44);
            var hit = pill.gameObject.AddComponent<Image>();
            hit.color = Color.clear;
            var pillButton = pill.gameObject.AddComponent<Button>();
            var pillRow = pill.gameObject.AddComponent<HorizontalLayoutGroup>();
            pillRow.padding = new RectOffset((int)(16 * Ui), (int)(14 * Ui), 0, 0);
            pillRow.spacing = 8 * Ui;
            pillRow.childAlignment = TextAnchor.MiddleLeft;
            pillRow.childControlWidth = true; pillRow.childControlHeight = false;
            pillRow.childForceExpandWidth = false; pillRow.childForceExpandHeight = false;
            var pillBg = Rect(pill, "Background", 0, 6, 90, 32);
            pillBg.anchorMin = new Vector2(0, 0.5f); pillBg.anchorMax = new Vector2(1, 0.5f); pillBg.pivot = new Vector2(0.5f, 0.5f);
            pillBg.anchoredPosition = Vector2.zero; pillBg.sizeDelta = new Vector2(0, 32 * Ui);
            pillBg.gameObject.AddComponent<LayoutElement>().ignoreLayout = true;
            var pillImage = SpriteImage(pillBg.gameObject, WebV2HeaderAssets.Sprite("level_chip"), true);
            pillButton.targetGraphic = pillImage;
            Press(pillButton);
            var levelLabel = Text(Rect(pill, "Label", 0, 0, 50, 32), "Màn 1", 16, "ExtraBold", Ink, TextAlignmentOptions.MidlineLeft);
            levelLabel.rectTransform.sizeDelta = new Vector2(50 * Ui, 32 * Ui);
            var arrow = Rect(pill, "Arrow", 0, 0, 10, 6);
            SpriteImage(arrow.gameObject, WebV2HeaderAssets.Sprite("dropdown_arrow"), false);
            Fixed(arrow, 10, 6);

            var badge = Rect(left, "TierBadge", 0, 0, 70, 26);
            var badgeImage = SpriteImage(Background(badge).gameObject, WebV2HeaderAssets.Sprite("tier_hell"), true);
            var badgeRow = badge.gameObject.AddComponent<HorizontalLayoutGroup>();
            badgeRow.padding = new RectOffset((int)(10 * Ui), (int)(10 * Ui), 0, 0);
            badgeRow.childAlignment = TextAnchor.MiddleCenter;
            badgeRow.childControlWidth = true; badgeRow.childControlHeight = false;
            badgeRow.childForceExpandWidth = false; badgeRow.childForceExpandHeight = false;
            var tierLabel = Text(Rect(badge, "Label", 0, 0, 50, 26), "ĐỊA NGỤC", 12, "ExtraBold", new Color32(0xFF, 0xF8, 0xEE, 0xFF),
                TextAlignmentOptions.Midline);
            tierLabel.rectTransform.sizeDelta = new Vector2(50 * Ui, 26 * Ui);

            var settings = Rect((RectTransform)root.transform, "Settings", 326, 16, 44, 44);
            var settingsImage = SpriteImage(settings.gameObject, WebV2HeaderAssets.Sprite("settings_button"), true);
            settingsImage.raycastTarget = true;
            var settingsButton = settings.gameObject.AddComponent<Button>();
            settingsButton.targetGraphic = settingsImage;
            Press(settingsButton);
            SpriteImage(Rect(settings, "Gear", 12, 12, 20, 20).gameObject, WebV2HeaderAssets.Sprite("gear"), false);
            var muted = Rect((RectTransform)root.transform, "MutedBadge", 357, 47, 18, 18);
            SpriteImage(muted.gameObject, WebV2HeaderAssets.Sprite("sound_muted"), false);
            muted.gameObject.SetActive(false);

            Assign(view, "levelPill", pillButton);
            Assign(view, "levelLabel", levelLabel);
            Assign(view, "tierBadge", badgeImage);
            Assign(view, "tierLabel", tierLabel);
            Assign(view, "settingsButton", settingsButton);
            Assign(view, "mutedBadge", muted.gameObject);
            var so = new SerializedObject(view);
            var sprites = so.FindProperty("tierSprites");
            string[] tiers = { "easy", "medium", "hard", "hell" };
            sprites.arraySize = tiers.Length;
            for (int i = 0; i < tiers.Length; i++) sprites.GetArrayElementAtIndex(i).objectReferenceValue = WebV2HeaderAssets.Sprite("tier_" + tiers[i]);
            so.ApplyModifiedPropertiesWithoutUndo();
            return root;
        }

        // ---------- bảng chọn màn ----------

        private static GameObject BuildMenu()
        {
            var root = NewRoot("LevelMenu");
            var group = root.AddComponent<CanvasGroup>();
            var view = root.AddComponent<LevelMenuView>();
            var backdrop = Backdrop((RectTransform)root.transform, 0.18f);
            var frame = Frame((RectTransform)root.transform);

            // thẻ thả xuống ngay dưới pill như bản web (x 16, y 68, rộng 358), nảy từ mép trên
            const float cardY = 68f, cardH = FrameH - cardY - 14f;
            var card = Rect(frame, "Card", 16, cardY, 358, cardH);
            card.pivot = new Vector2(0.5f, 1f);
            card.anchoredPosition = new Vector2((16 + 179) * Ui, -cardY * Ui);
            SpriteImage(card.gameObject, WebV2HeaderAssets.Sprite("menu_card"), true).raycastTarget = true;

            var scrollRect = Rect(card, "Scroll", 0, 0, 358, cardH);
            Stretch(scrollRect, 4 * Ui);
            var scroll = scrollRect.gameObject.AddComponent<ScrollRect>();
            scroll.horizontal = false;
            scroll.movementType = ScrollRect.MovementType.Elastic;
            scroll.scrollSensitivity = 25f * Ui;
            var viewport = Rect(scrollRect, "Viewport", 0, 0, 350, cardH);
            Stretch(viewport, 0);
            viewport.gameObject.AddComponent<RectMask2D>();
            var hitArea = viewport.gameObject.AddComponent<Image>();
            hitArea.color = Color.clear;
            var content = Rect(viewport, "Content", 0, 0, 350, 0);
            content.anchorMin = new Vector2(0, 1); content.anchorMax = new Vector2(1, 1); content.pivot = new Vector2(0.5f, 1f);
            content.anchoredPosition = Vector2.zero; content.sizeDelta = Vector2.zero;
            var column = content.gameObject.AddComponent<VerticalLayoutGroup>();
            column.padding = new RectOffset((int)(8 * Ui), (int)(10 * Ui), (int)(8 * Ui), (int)(10 * Ui));
            column.spacing = 4 * Ui;
            column.childControlWidth = true; column.childControlHeight = true;
            column.childForceExpandWidth = true; column.childForceExpandHeight = false;
            content.gameObject.AddComponent<ContentSizeFitter>().verticalFit = ContentSizeFitter.FitMode.PreferredSize;
            scroll.viewport = viewport;
            scroll.content = content;

            var title = Text(Rect(content, "SectionTitleTemplate", 0, 0, 340, 22), "Màn 1 · Dễ", 12, "ExtraBold", Ink, TextAlignmentOptions.BottomLeft);
            title.margin = new Vector4(2 * Ui, 0, 0, 0);
            title.gameObject.AddComponent<LayoutElement>().preferredHeight = 22 * Ui;
            var chipRow = Rect(content, "ChipRowTemplate", 0, 0, 340, 30);
            var flow = chipRow.gameObject.AddComponent<FlowLayoutGroup>();
            SetField(flow, "spacingX", 4 * Ui);
            SetField(flow, "spacingY", 4 * Ui);
            SetField(flow, "rowHeight", 30 * Ui);

            // mẫu chip để ngoài vùng cuộn để bản sao của hàng không mang theo mẫu
            var chipRoot = Rect(card, "ChipTemplate", 0, 0, 80, 30);
            var chipImage = SpriteImage(Background(chipRoot).gameObject, CozyUiAssets.Sprite("menu_chip"), true);
            chipImage.raycastTarget = true;
            var chipButton = chipRoot.gameObject.AddComponent<Button>();
            chipButton.targetGraphic = chipImage;
            Press(chipButton);
            var chipRowLayout = chipRoot.gameObject.AddComponent<HorizontalLayoutGroup>();
            chipRowLayout.padding = new RectOffset((int)(9 * Ui), (int)(9 * Ui), 0, 0);
            chipRowLayout.spacing = 4 * Ui;
            chipRowLayout.childAlignment = TextAnchor.MiddleCenter;
            chipRowLayout.childControlWidth = true; chipRowLayout.childControlHeight = false;
            chipRowLayout.childForceExpandWidth = false; chipRowLayout.childForceExpandHeight = false;
            var lockIcon = Rect(chipRoot, "Lock", 0, 0, 12, 14);
            SpriteImage(lockIcon.gameObject, CozyUiAssets.Sprite("icon_lock"), false);
            var lockElement = lockIcon.gameObject.AddComponent<LayoutElement>();
            lockElement.preferredWidth = 12 * Ui; lockElement.preferredHeight = 14 * Ui;
            var chipLabel = Text(Rect(chipRoot, "Label", 0, 0, 60, 30), "Kem ốc quế", 12.5f, "SemiBold", Ink, TextAlignmentOptions.Midline);
            chipLabel.rectTransform.sizeDelta = new Vector2(60 * Ui, 30 * Ui);
            var chip = chipRoot.gameObject.AddComponent<LevelMenuChip>();
            Assign(chip, "button", chipButton);
            Assign(chip, "background", chipImage);
            Assign(chip, "label", chipLabel);
            Assign(chip, "lockIcon", lockIcon.gameObject);
            Assign(chip, "normalSprite", CozyUiAssets.Sprite("menu_chip"));
            Assign(chip, "currentSprite", CozyUiAssets.Sprite("menu_chip_current"));
            Assign(chip, "lockedSprite", CozyUiAssets.Sprite("menu_chip_locked"));
            chipRoot.gameObject.SetActive(false);
            title.gameObject.SetActive(false);
            chipRow.gameObject.SetActive(false);

            AssignPopup(view, group, backdrop, card);
            Assign(view, "scroll", scroll);
            Assign(view, "sectionsRoot", content);
            Assign(view, "sectionTitleTemplate", title);
            Assign(view, "chipRowTemplate", chipRow);
            Assign(view, "chipTemplate", chip);
            HidePopup(root, group);
            return root;
        }

        // ---------- panel Cài đặt ----------

        private static GameObject BuildSettings()
        {
            var root = NewRoot("SettingsPanel");
            var group = root.AddComponent<CanvasGroup>();
            var view = root.AddComponent<SettingsPanelView>();
            var backdrop = Backdrop((RectTransform)root.transform, 0.45f);
            var frame = Frame((RectTransform)root.transform);

            const float cardW = 330f, cardH = 270f;
            float cardX = (FrameW - cardW) * 0.5f, cardY = FrameH * 0.5f - cardH * 0.5f;
            var card = Rect(frame, "Card", cardX, cardY, cardW, cardH);
            card.pivot = new Vector2(0.5f, 0.5f);
            card.anchoredPosition = new Vector2((cardX + cardW * 0.5f) * Ui, -(cardY + cardH * 0.5f) * Ui);
            SpriteImage(card.gameObject, CozyUiAssets.Sprite("panel_card"), true).raycastTarget = true;
            // con của thẻ đặt theo góc trên trái của thẻ (pivot giữa không đổi toạ độ con vì con neo góc trên trái)

            var titleBar = Rect(card, "Title", (cardW - 220f) * 0.5f, -26f, 220, 56);
            SpriteImage(titleBar.gameObject, CozyUiAssets.Sprite("button_title"), true);
            var title = Text(Rect(titleBar, "Label", 0, 0, 220, 50), "CÀI ĐẶT", 24, "ExtraBold", Ink, TextAlignmentOptions.Midline);
            title.characterSpacing = 4f;

            var close = Rect(card, "Close", cardW - 34f, -16f, 48, 48);
            var closeImage = SpriteImage(close.gameObject, CozyUiAssets.Sprite("button_close"), false);
            closeImage.raycastTarget = true;
            var closeButton = close.gameObject.AddComponent<Button>();
            closeButton.targetGraphic = closeImage;
            Press(closeButton);
            SpriteImage(Rect(close, "Icon", 12, 10, 24, 24).gameObject, CozyUiAssets.Sprite("icon_close"), false);

            var inset = Rect(card, "Toggles", 20, 48, 290, 120);
            SpriteImage(inset.gameObject, CozyUiAssets.Sprite("panel_inset"), true);
            var music = Toggle(inset, "Music", 10, 21, "icon_music");
            var sound = Toggle(inset, "Sound", 106, 21, "icon_sound");
            var vibration = Toggle(inset, "Vibration", 202, 21, "icon_vibrate");

            var retry = WideButton(card, "Retry", 20, 186, "button_sage", "icon_retry", "CHƠI LẠI", out var retryLabel);
            var home = WideButton(card, "Home", 170, 186, "button_rose", "icon_home", "VỀ NHÀ", out var homeLabel);

            AssignPopup(view, group, backdrop, card);
            Assign(view, "music", music);
            Assign(view, "sound", sound);
            Assign(view, "vibration", vibration);
            Assign(view, "close", closeButton);
            Assign(view, "retry", retry);
            Assign(view, "home", home);
            Assign(view, "title", title);
            Assign(view, "retryLabel", retryLabel);
            Assign(view, "homeLabel", homeLabel);
            HidePopup(root, group);
            return root;
        }

        private static ToggleIconButton Toggle(RectTransform parent, string name, float x, float y, string icon)
        {
            var rect = Rect(parent, name, x, y, 78, 78);
            var bg = SpriteImage(rect.gameObject, CozyUiAssets.Sprite("toggle_on"), true);
            bg.raycastTarget = true;
            var button = rect.gameObject.AddComponent<Button>();
            button.targetGraphic = bg;
            Press(button);
            // biểu tượng nằm giữa phần thân sáng (trên phần đáy dày 6 pt)
            var iconImage = SpriteImage(Rect(rect, "Icon", 19, 16, 40, 40).gameObject, CozyUiAssets.Sprite(icon), false);
            var slash = Rect(rect, "Slash", 19, 16, 40, 40);
            SpriteImage(slash.gameObject, CozyUiAssets.Sprite("icon_slash"), false);
            slash.gameObject.SetActive(false);
            var toggle = rect.gameObject.AddComponent<ToggleIconButton>();
            Assign(toggle, "button", button);
            Assign(toggle, "background", bg);
            Assign(toggle, "onSprite", CozyUiAssets.Sprite("toggle_on"));
            Assign(toggle, "offSprite", CozyUiAssets.Sprite("toggle_off"));
            Assign(toggle, "icon", iconImage);
            Assign(toggle, "offSlash", slash.gameObject);
            return toggle;
        }

        private static Button WideButton(RectTransform parent, string name, float x, float y, string sprite, string icon, string text,
            out TMP_Text label)
        {
            var rect = Rect(parent, name, x, y, 140, 60);
            var bg = SpriteImage(rect.gameObject, CozyUiAssets.Sprite(sprite), true);
            bg.raycastTarget = true;
            var button = rect.gameObject.AddComponent<Button>();
            button.targetGraphic = bg;
            Press(button);
            SpriteImage(Rect(rect, "Icon", 12, 12, 30, 30).gameObject, CozyUiAssets.Sprite(icon), false);
            label = Text(Rect(rect, "Label", 44, 2, 90, 50), text, 17, "ExtraBold", Color.white, TextAlignmentOptions.Midline);
            return button;
        }

        // ---------- đặt vào HUD ----------

        private static void InstallInHud()
        {
            var hud = PrefabUtility.LoadPrefabContents(HudPath);
            try
            {
                var content = hud.transform.Find("Content");
                if (content == null || content.GetComponent<SafeFrameFitter>() == null)
                    throw new InvalidOperationException("GameplayHud/Content must have SafeFrameFitter");
                // header cũ chỉ có trong Editor (tag EditorOnly, script đã bỏ): thay bằng header bản build
                RemoveMissingInstances(hud.transform);
                var header = Place(HeaderPath, content, "LevelHeader");
                var menu = Place(MenuPath, hud.transform, "LevelMenu");
                var settings = Place(SettingsPath, hud.transform, "SettingsPanel");
                var view = hud.GetComponentInChildren<HudView>(true);
                if (view == null) throw new InvalidOperationException("GameplayHud has no HudView");
                Assign(view, "header", header.GetComponent<LevelHeaderView>());
                Assign(view, "levelMenu", menu.GetComponent<LevelMenuView>());
                Assign(view, "settingsPanel", settings.GetComponent<SettingsPanelView>());
                PrefabUtility.SaveAsPrefabAsset(hud, HudPath);
            }
            finally { PrefabUtility.UnloadPrefabContents(hud); }
        }

        // instance trỏ tới prefab đã gỡ (header cũ chỉ cho Editor) làm hỏng prefab HUD khi nạp
        private static void RemoveMissingInstances(Transform root)
        {
            var stale = new List<GameObject>();
            foreach (var t in root.GetComponentsInChildren<Transform>(true))
                if (PrefabUtility.IsPrefabAssetMissing(t.gameObject) && PrefabUtility.IsOutermostPrefabInstanceRoot(t.gameObject)) stale.Add(t.gameObject);
            foreach (var go in stale) if (go != null) Object.DestroyImmediate(go);
        }

        private static GameObject Place(string prefabPath, Transform parent, string name)
        {
            for (int i = parent.childCount - 1; i >= 0; i--)
                if (parent.GetChild(i).name == name) Object.DestroyImmediate(parent.GetChild(i).gameObject);
            var instance = (GameObject)PrefabUtility.InstantiatePrefab(AssetDatabase.LoadAssetAtPath<GameObject>(prefabPath), parent);
            instance.name = name;
            var rect = (RectTransform)instance.transform;
            Stretch(rect, 0);
            rect.SetAsLastSibling();
            return instance;
        }

        // ---------- chuỗi và tham chiếu dữ liệu ----------

        private static void AddStrings()
        {
            var table = AssetDatabase.LoadAssetAtPath<ScriptableObject>(StringsPath);
            if (table == null) throw new InvalidOperationException($"missing string table at {StringsPath}");
            var entries = new Dictionary<string, string>
            {
                ["settings.title"] = "CÀI ĐẶT",
                ["settings.retry"] = "CHƠI LẠI",
                ["settings.home"] = "VỀ NHÀ",
                ["header.level"] = "Màn {0}",
                ["menu.section"] = "Màn {0} · {1}",
                ["menu.sew"] = "Ghép thành phẩm",
                ["tier.easy"] = "Dễ",
                ["tier.medium"] = "Trung bình",
                ["tier.hard"] = "Khó",
                ["tier.hell"] = "Địa ngục",
            };
            var so = new SerializedObject(table);
            var list = so.FindProperty("entries");
            for (int i = 0; i < list.arraySize; i++)
            {
                var item = list.GetArrayElementAtIndex(i);
                string key = item.FindPropertyRelative("key").stringValue;
                if (entries.TryGetValue(key, out string value)) { item.FindPropertyRelative("value").stringValue = value; entries.Remove(key); }
            }
            foreach (var pair in entries)
            {
                list.arraySize++;
                var item = list.GetArrayElementAtIndex(list.arraySize - 1);
                item.FindPropertyRelative("key").stringValue = pair.Key;
                item.FindPropertyRelative("value").stringValue = pair.Value;
            }
            so.ApplyModifiedPropertiesWithoutUndo();
            EditorUtility.SetDirty(table);
        }

        private static void LinkCatalog()
        {
            var assets = AssetDatabase.LoadAssetAtPath<ScriptableObject>(AppAssetsPath);
            var catalog = AssetDatabase.LoadAssetAtPath<ScriptableObject>(CatalogPath);
            if (assets == null || catalog == null) throw new InvalidOperationException("missing AppAssets or LevelCatalog");
            var so = new SerializedObject(assets);
            so.FindProperty("levels").objectReferenceValue = catalog;
            so.ApplyModifiedPropertiesWithoutUndo();
            EditorUtility.SetDirty(assets);
        }

        // ---------- dựng phần tử ----------

        private static GameObject NewRoot(string name)
        {
            var go = new GameObject(name, typeof(RectTransform));
            var rect = (RectTransform)go.transform;
            rect.sizeDelta = new Vector2(FrameW * Ui, FrameH * Ui);
            Stretch(rect, 0);
            return go;
        }

        private static Button Backdrop(RectTransform parent, float alpha)
        {
            var rect = Rect(parent, "Backdrop", 0, 0, FrameW, FrameH);
            Stretch(rect, 0);
            var image = rect.gameObject.AddComponent<Image>();
            var c = Ink; c.a = alpha;
            image.color = c;
            var button = rect.gameObject.AddComponent<Button>();
            button.transition = Selectable.Transition.None;
            button.targetGraphic = image;
            return button;
        }

        // khung 390 × 844 pt fit vào vùng an toàn như GameplayHud/Content, để thẻ nằm đúng chỗ trên mọi tỉ lệ màn hình
        private static RectTransform Frame(RectTransform parent)
        {
            var go = new GameObject("Frame", typeof(RectTransform));
            var rect = (RectTransform)go.transform;
            rect.SetParent(parent, false);
            rect.anchorMin = rect.anchorMax = rect.pivot = new Vector2(0.5f, 0.5f);
            rect.sizeDelta = new Vector2(FrameW * Ui, FrameH * Ui);
            rect.anchoredPosition = Vector2.zero;
            go.AddComponent<SafeFrameFitter>();
            return rect;
        }

        // nền ảnh của phần tử tự co theo nội dung: đặt ở con bỏ qua layout, vì sprite 3 PPU báo kích thước ưa thích rất lớn
        private static RectTransform Background(RectTransform parent)
        {
            var rect = Rect(parent, "Background", 0, 0, 10, 10);
            Stretch(rect, 0);
            rect.gameObject.AddComponent<LayoutElement>().ignoreLayout = true;
            rect.SetAsFirstSibling();
            return rect;
        }

        private static void Fixed(RectTransform rect, float w, float h)
        {
            var element = rect.gameObject.AddComponent<LayoutElement>();
            element.preferredWidth = w * Ui; element.preferredHeight = h * Ui;
            element.layoutPriority = 2;
        }

        // nhấn tối nhẹ; trạng thái tắt giữ nguyên màu để popup không chớp xám lúc mở/đóng (CanvasGroup tắt tương tác)
        private static void Press(Button button)
        {
            var colors = button.colors;
            colors.normalColor = colors.highlightedColor = colors.selectedColor = colors.disabledColor = Color.white;
            colors.pressedColor = new Color(0.88f, 0.88f, 0.88f, 1f);
            colors.fadeDuration = 0.06f;
            button.colors = colors;
        }

        private static void AssignPopup(PopupView view, CanvasGroup group, Button backdrop, RectTransform card)
        {
            Assign(view, "group", group);
            Assign(view, "backdrop", backdrop);
            Assign(view, "card", card);
        }

        private static void HidePopup(GameObject root, CanvasGroup group)
        {
            group.alpha = 0f;
            group.interactable = false;
            group.blocksRaycasts = false;
            root.SetActive(false);
        }

        private static RectTransform Rect(RectTransform parent, string name, float x, float y, float w, float h)
        {
            var go = new GameObject(name, typeof(RectTransform));
            var rect = (RectTransform)go.transform;
            rect.SetParent(parent, false);
            rect.anchorMin = rect.anchorMax = rect.pivot = new Vector2(0, 1);
            rect.anchoredPosition = new Vector2(x, -y) * Ui;
            rect.sizeDelta = new Vector2(w, h) * Ui;
            return rect;
        }

        private static void Stretch(RectTransform rect, float inset)
        {
            rect.anchorMin = Vector2.zero; rect.anchorMax = Vector2.one; rect.pivot = new Vector2(0.5f, 0.5f);
            rect.offsetMin = new Vector2(inset, inset); rect.offsetMax = new Vector2(-inset, -inset);
        }

        private static Image SpriteImage(GameObject go, Sprite sprite, bool sliced)
        {
            var image = go.GetComponent<Image>() ?? go.AddComponent<Image>();
            image.sprite = sprite;
            image.color = Color.white;
            image.type = sliced ? Image.Type.Sliced : Image.Type.Simple;
            // sprite 3 px/pt, Canvas 100 PPU và 3 đơn vị/pt: giữ biên 9-slice đúng số pixel gốc
            image.pixelsPerUnitMultiplier = 100f / 3f;
            image.raycastTarget = false;
            return image;
        }

        private static TMP_Text Text(RectTransform rect, string value, float size, string weight, Color color, TextAlignmentOptions align)
        {
            var text = rect.gameObject.AddComponent<TextMeshProUGUI>();
            text.font = WebV2HeaderAssets.Font(weight);
            text.text = value;
            text.fontSize = size * Ui;
            text.color = TextColor(color);
            text.alignment = align;
            text.enableWordWrapping = false;
            text.overflowMode = TextOverflowModes.Overflow;
            text.raycastTarget = false;
            return text;
        }

        private static void Assign(Object target, string field, Object value)
        {
            var so = new SerializedObject(target);
            var prop = so.FindProperty(field);
            if (prop == null) throw new InvalidOperationException($"{target.GetType().Name} has no field '{field}'");
            prop.objectReferenceValue = value;
            so.ApplyModifiedPropertiesWithoutUndo();
        }

        private static void SetField(Object target, string field, float value)
        {
            var so = new SerializedObject(target);
            so.FindProperty(field).floatValue = value;
            so.ApplyModifiedPropertiesWithoutUndo();
        }

        private static void Save(GameObject root, string path)
        {
            try { PrefabUtility.SaveAsPrefabAsset(root, path); }
            finally { Object.DestroyImmediate(root); }
        }

        // HUD bật vertexColorAlwaysGammaSpace; TMP cần màu tuyến tính để không bị bạc chữ trong project Linear
        private static Color TextColor(Color color) => QualitySettings.activeColorSpace == ColorSpace.Linear ? color.linear : color;
    }
}
