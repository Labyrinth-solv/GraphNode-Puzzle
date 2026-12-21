using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using GraphNode.Data.Configs;
using GraphNode.Meta.Sewing;
using Newtonsoft.Json.Linq;
using TMPro;
using UnityEditor;
using UnityEditor.U2D.Sprites;
using UnityEngine;
using UnityEngine.UI;

namespace GraphNode.Editor.Content
{
    /// <summary>
    /// Authoring trong Editor: mọi object, Particle System và mask được lưu vào prefab, runtime chỉ bind và điều khiển.
    /// Cú rung lúc dập tính trong code theo thời gian của chuỗi (<see cref="SewingFinishPresentation"/>), không dùng Animator.
    /// </summary>
    public static class SewingM3Scaffold
    {
        private const string Art = "Assets/Art/Sprites/SewingWebV2/";
        // nguồn tự thiết kế → thư mục art màn may do Tools/ProductsV1/export-sewing-art.js ghi (SOURCES trong chapters.js)
        private static readonly (string source, string art)[] DesignedArt =
        {
            (ProductContentOrder.ProductsV1, "Assets/Art/Sprites/SewingProductsV1/"),
            (ProductContentOrder.ProductsHellV1, "Assets/Art/Sprites/SewingProductsHellV1/"),
        };
        private const string Hud = "Assets/Prefabs/UI/Sewing/SewingScreen.prefab";
        private const string ProductFolder = "Assets/Prefabs/UI/Sewing/Products";
        private const float Ui = 3;

        [MenuItem("GraphNode/Scaffold/Upgrade Sewing M3 Presentation")]
        public static void Upgrade()
        {
            if (!File.Exists(Art + "manifest.json")) throw new InvalidOperationException("Run node Tools/WebV2/export-sewing-art.js first");
            var manifest = JObject.Parse(File.ReadAllText(Art + "manifest.json"));
            var shipped = Shipped(manifest, ProductContentOrder.WebV2);
            ImportArt(shipped, Art);
            EnsureSharedAssets();
            DefaultConfigCreatorFolders.Ensure(ProductFolder);
            var config = AssetDatabase.LoadAssetAtPath<SewingFinishConfig>("Assets/Content/Configs/SewingFinishConfig.asset");
            if (config == null) { config = ScriptableObject.CreateInstance<SewingFinishConfig>(); AssetDatabase.CreateAsset(config, "Assets/Content/Configs/SewingFinishConfig.asset"); }
            foreach (var product in shipped) BuildProduct(product, Art);
            var root = PrefabUtility.LoadPrefabContents(Hud);
            try
            {
                var content = (RectTransform)root.transform.Find("Content");
                var screen = content.GetComponent<SewingScreen>();
                var baseImage = ReplaceShape(content.Find("Base").gameObject);
                baseImage.sprite = Sprite("sewing_base"); baseImage.color = Color.white; baseImage.raycastTarget = false;
                SetRect(baseImage.rectTransform, new Rect(30, 230, 330, 330));
                var tap = ReplaceShape(content.Find("TapPrompt").gameObject);
                tap.sprite = Sprite("ring_particle"); tap.color = new Color(0.08f, 0.06f, 0.05f, 0.5f); tap.raycastTarget = false;
                var dot = Picture(content, "TapDot", Sprite("solid_disc"), new Rect(183, 388, 24, 24)); dot.gameObject.SetActive(false);
                var legacyStage = content.Find("Stage"); if (legacyStage != null) UnityEngine.Object.DestroyImmediate(legacyStage.gameObject);
                var completionRoot = Frame(content, "Completion");
                var finish = GetOrAdd<SewingFinishPresentation>(completionRoot.gameObject);
                var shake = Frame(completionRoot, "Shake");
                RemoveAnimator(shake.gameObject);
                var shadow = Picture(shake, "PressShadow", Sprite("soft_disc"), new Rect(30, 230, 330, 330));
                shadow.color = new Color(0.067f, 0.044f, 0.035f, 1);
                var shadowAlpha = GetOrAdd<CanvasGroup>(shadow.gameObject); shadowAlpha.alpha = 0;
                var ring = ArtPicture(shake, "PressedRing", (JObject)manifest["shared"]["ring"]);
                var ringAlpha = GetOrAdd<CanvasGroup>(ring.gameObject); ringAlpha.alpha = 0;
                var revealRoot = Frame(shake, "Reveal");
                var radial = Picture(revealRoot, "RadialMask", Sprite("solid_disc"), new Rect(30, 230, 330, 330));
                var oldMask = radial.GetComponent<Mask>(); if (oldMask != null) UnityEngine.Object.DestroyImmediate(oldMask);
                radial.enabled = false;
                var socket = Frame(radial.rectTransform, "ProductArt");
                socket.anchorMin = socket.anchorMax = new Vector2(0.5f, 0.5f);
                socket.sizeDelta = new Vector2(390, 844) * Ui;
                socket.anchoredPosition = new Vector2(0, -27 * Ui);
                var views = SyncSocket(socket);
                revealRoot.gameObject.SetActive(false);
                var glow = Picture(shake, "RevealGlow", Sprite("soft_disc"), new Rect(30, 230, 330, 330));
                var glowAlpha = GetOrAdd<CanvasGroup>(glow.gameObject); glowAlpha.alpha = 0;
                var rim = Picture(shake, "RevealRim", Sprite("ring_particle"), new Rect(30, 230, 330, 330));
                var rimAlpha = GetOrAdd<CanvasGroup>(rim.gameObject); rimAlpha.alpha = 0;
                var plate = ArtPicture(shake, "PressPlate", (JObject)manifest["shared"]["plate"]);
                var plateAlpha = GetOrAdd<CanvasGroup>(plate.gameObject);
                var flash = Picture(shake, "ImpactFlash", Sprite("soft_disc"), new Rect(20, 220, 350, 350));
                var flashAlpha = GetOrAdd<CanvasGroup>(flash.gameObject); flashAlpha.alpha = 0;
                var wave = Picture(shake, "ReleaseWave", Sprite("ring_particle"), new Rect(30, 230, 330, 330));
                var waveAlpha = GetOrAdd<CanvasGroup>(wave.gameObject); waveAlpha.alpha = 0;
                var fx = Frame(completionRoot, "Particles");
                var steam = Particle(fx, "Steam", "soft_disc", 22, 1.2f, 35);
                ConfigureSteam(steam);
                var stars = Particle(fx, "Sparkles", "star_particle", 0, 1.2f, 36);
                ConfigureStars(stars);
                var bursts = Particle(fx, "DecorationRings", "ring_particle", 0, .55f, 36);
                var burstMain = bursts.main; burstMain.startSpeed = 0; burstMain.startSize = 48 / .85f;
                var burstShape = bursts.shape; burstShape.enabled = false;
                var burstSize = bursts.sizeOverLifetime; burstSize.enabled = true;
                burstSize.size = new ParticleSystem.MinMaxCurve(1, new AnimationCurve(new Keyframe(0, 1, 12.75f, 12.75f), new Keyframe(1, 5.25f, 0, 0)));
                Fade(bursts);
                var buttons = Particle(fx, "ConfettiButtons", "button_particle", 47, 4, 37);
                var threads = Particle(fx, "ConfettiThreads", "thread_particle", 23, 4, 37);
                ConfigureConfetti(buttons, false); ConfigureConfetti(threads, true);
                var label = (RectTransform)content.Find("Done/Label");
                label.anchorMin = label.anchorMax = new Vector2(.5f, .5f);
                label.pivot = new Vector2(.5f, .5f);
                var next = content.Find("Done/Next").gameObject;
                var font = AssetDatabase.LoadAssetAtPath<TMP_FontAsset>("Assets/Art/Fonts/Baloo2/TMP/WebV2Header-ExtraBold SDF.asset");
                var labelText = label.Find("Text").GetComponent<TMP_Text>();
                labelText.font = font; labelText.color = ((Color)new Color32(74, 59, 53, 255)).linear;
                SetRefs(finish, ("config", config), ("plate", plate.rectTransform), ("plateAlpha", plateAlpha),
                    ("shadow", shadow.rectTransform), ("shadowAlpha", shadowAlpha), ("ring", ringAlpha), ("flash", flashAlpha),
                    ("revealMask", radial.rectTransform), ("revealRoot", revealRoot.gameObject), ("steam", steam),
                    ("sparkles", stars), ("confettiButtons", buttons), ("confettiThreads", threads), ("shakeRoot", shake),
                    ("resultLabel", label), ("nextButton", next), ("decorationRings", bursts), ("releaseWave", waveAlpha), ("revealRim", rimAlpha), ("revealGlow", glowAlpha));
                BindProducts(finish, views);
                SetRefs(screen, ("finishPresentation", finish), ("tapPrompt", tap), ("tapDot", dot));
                content.Find("Done").SetAsLastSibling();
                plate.gameObject.SetActive(false); shadow.gameObject.SetActive(false);
                PrefabUtility.SaveAsPrefabAsset(root, Hud);
            }
            finally { PrefabUtility.UnloadPrefabContents(root); }
            AudioContentTools.RebuildLibrary();
            AssetDatabase.SaveAssets();
            Debug.Log($"[GraphNode] M3 sewing presentation saved: {shipped.Count} web-v2 product prefabs, press/masks and native Particle Systems");
        }

        /// <summary>
        /// Nhập art màn may của các nguồn tự thiết kế (products-v1, products-hell-v1; Tools/ProductsV1/export-sewing-art.js;
        /// giữ tên menu cũ), dựng prefab sản phẩm cùng
        /// cấu trúc prefab web-v2, rồi chỉ đồng bộ ổ sản phẩm của SewingScreen (gỡ sản phẩm đã thay, thêm sản phẩm mới, nối
        /// lại danh sách). Không dựng lại bàn ép, hạt hay bố cục màn may.
        /// </summary>
        [MenuItem("GraphNode/Content/Import Products V1 Sewing Art")]
        public static void ImportProductsV1Art()
        {
            int count = 0;
            foreach (var (source, art) in DesignedArt)
            {
                if (!File.Exists(art + "manifest.json")) throw new InvalidOperationException("Run node Tools/ProductsV1/export-sewing-art.js first");
                var manifest = JObject.Parse(File.ReadAllText(art + "manifest.json"));
                if ((string)manifest["source"] != source) throw new InvalidOperationException($"{art}manifest.json is not from {source}");
                var shipped = Shipped(manifest, source);
                ImportArt(shipped, art);
                foreach (var product in shipped) BuildProduct(product, art);
                count += shipped.Count;
            }
            var root = PrefabUtility.LoadPrefabContents(Hud);
            try
            {
                var socket = (RectTransform)root.transform.Find("Content/Completion/Shake/Reveal/RadialMask/ProductArt");
                var finish = root.GetComponentInChildren<SewingFinishPresentation>(true);
                if (socket == null || finish == null) throw new InvalidOperationException("SewingScreen prefab has no product socket; run Upgrade Sewing M3 Presentation once");
                BindProducts(finish, SyncSocket(socket));
                PrefabUtility.SaveAsPrefabAsset(root, Hud);
            }
            finally { PrefabUtility.UnloadPrefabContents(root); }
            AssetDatabase.SaveAssets();
            Debug.Log($"[GraphNode] designed products sewing art: {count} product prefabs, SewingScreen socket synced to chapter order");
        }

        // Chỉ những sản phẩm của nguồn này còn trong thứ tự chương (sản phẩm đã thay không được dựng lại).
        private static List<JObject> Shipped(JObject manifest, string source)
        {
            var keep = ProductContentOrder.From(source);
            return ((JArray)manifest["products"]).Cast<JObject>().Where(p => keep.Contains((string)p["id"])).ToList();
        }

        // Ổ sản phẩm giữ đúng một instance prefab cho mỗi sản phẩm trong thứ tự chương, xếp theo chương.
        private static List<ProductRevealView> SyncSocket(RectTransform socket)
        {
            var ids = ProductContentOrder.ProductIds().ToList();
            for (int i = socket.childCount - 1; i >= 0; i--)
            {
                var child = socket.GetChild(i);
                if (!ids.Contains(child.name)) UnityEngine.Object.DestroyImmediate(child.gameObject);
            }
            var views = new List<ProductRevealView>();
            foreach (string id in ids)
            {
                var prefab = AssetDatabase.LoadAssetAtPath<GameObject>($"{ProductFolder}/{id}.prefab");
                if (prefab == null) throw new InvalidOperationException($"Product prefab {id} missing; import its sewing art first");
                var old = socket.Find(id);
                var go = old != null ? old.gameObject : (GameObject)PrefabUtility.InstantiatePrefab(prefab, socket);
                go.name = id;
                go.transform.SetSiblingIndex(views.Count);
                go.SetActive(false); views.Add(go.GetComponent<ProductRevealView>());
            }
            return views;
        }

        private static void BindProducts(SewingFinishPresentation finish, List<ProductRevealView> views)
        {
            var so = new SerializedObject(finish); var list = so.FindProperty("products"); list.arraySize = views.Count;
            for (int i = 0; i < views.Count; i++) list.GetArrayElementAtIndex(i).objectReferenceValue = views[i];
            var revealMaterial = UiMaterial("CircularReveal", true);
            so.FindProperty("revealTemplate").objectReferenceValue = revealMaterial;
            var images = views.SelectMany(v => v.GetComponentsInChildren<Image>(true)).Where(i => i.material == revealMaterial).ToArray();
            var clips = so.FindProperty("revealImages"); clips.arraySize = images.Length;
            for (int i = 0; i < images.Length; i++) clips.GetArrayElementAtIndex(i).objectReferenceValue = images[i];
            so.ApplyModifiedPropertiesWithoutUndo();
        }

        private static void ImportArt(List<JObject> products, string art)
        {
            foreach (var file in Directory.GetFiles(art, "*.png"))
            {
                var importer = (TextureImporter)AssetImporter.GetAtPath(file);
                importer.textureType = TextureImporterType.Sprite; importer.spritePixelsPerUnit = 100;
                importer.mipmapEnabled = false; importer.alphaIsTransparency = true;
                importer.filterMode = FilterMode.Bilinear; importer.maxTextureSize = 4096;
                importer.textureCompression = TextureImporterCompression.Uncompressed;
                foreach (string platform in new[] { "Android", "iPhone" })
                {
                    var settings = importer.GetPlatformTextureSettings(platform);
                    settings.overridden = true; settings.maxTextureSize = 4096;
                    settings.format = TextureImporterFormat.ASTC_6x6;
                    importer.SetPlatformTextureSettings(settings);
                }
                importer.SaveAndReimport();
            }
            foreach (JObject p in products)
            foreach (JObject d in (JArray)p["decor"])
            {
                var importer = (TextureImporter)AssetImporter.GetAtPath(art + (string)d["name"] + ".png");
                int w = Mathf.RoundToInt((float)d["rect"][2] * 2), h = Mathf.RoundToInt((float)d["rect"][3] * 2);
                importer.spriteImportMode = SpriteImportMode.Multiple;
                var factory = new SpriteDataProviderFactories(); factory.Init();
                var provider = factory.GetSpriteEditorDataProviderFromObject(importer);
                if (provider == null) throw new InvalidOperationException("Sprite data provider missing: " + importer.assetPath);
                provider.InitSpriteEditorDataProvider();
                var names = provider.GetDataProvider<ISpriteNameFileIdDataProvider>();
                if (names == null) throw new InvalidOperationException("Sprite name/file ID provider missing: " + importer.assetPath);
                var existing = provider.GetSpriteRects().ToDictionary(s => s.name);
                var frames = new SpriteRect[10];
                for (int i = 0; i < frames.Length; i++)
                {
                    string name = $"frame_{i:00}";
                    frames[i] = new SpriteRect { name = name, spriteID = existing.TryGetValue(name, out var old) ? old.spriteID : GUID.Generate(), rect = new Rect(i % 4 * w, (2 - i / 4) * h, w, h), pivot = new Vector2(.5f, .5f), alignment = SpriteAlignment.Center };
                }
                provider.SetSpriteRects(frames);
                names.SetNameFileIdPairs(frames.Select(f => new SpriteNameFileIdPair(f.name, f.spriteID)));
                provider.Apply(); importer.SaveAndReimport();
            }
        }

        private static void BuildProduct(JObject data, string art)
        {
            string id = (string)data["id"], path = $"{ProductFolder}/{id}.prefab";
            bool exists = AssetDatabase.LoadAssetAtPath<GameObject>(path) != null;
            var root = exists ? PrefabUtility.LoadPrefabContents(path) : new GameObject(id, typeof(RectTransform));
            try
            {
                var rect = (RectTransform)root.transform; Stretch(rect);
                var view = GetOrAdd<ProductRevealView>(root);
                var revealMaterial = UiMaterial("CircularReveal", true);
                ArtPicture(rect, "Background", (JObject)data["background"], art).material = revealMaterial;
                ArtPicture(rect, "Product", (JObject)data["base"], art).material = revealMaterial;
                var list = new List<(Image image, Sprite[] frames, Vector2 at)>();
                int index = 0;
                foreach (JObject d in (JArray)data["decor"])
                {
                    var frames = AssetDatabase.LoadAllAssetsAtPath(art + (string)d["name"] + ".png").OfType<Sprite>().OrderBy(s => s.name).ToArray();
                    var image = Picture(rect, "Decoration" + index++, frames[frames.Length - 1], ReadRect(d));
                    image.material = (bool?)d["global"] == true ? null : revealMaterial;
                    image.gameObject.SetActive(false);
                    list.Add((image, frames, new Vector2((float)d["at"][0], (float)d["at"][1])));
                }
                var mask = ArtPicture(rect, "SheenMask", (JObject)data["mask"], art);
                var oldMask = mask.GetComponent<Mask>(); if (oldMask != null) UnityEngine.Object.DestroyImmediate(oldMask);
                var oldStrip = mask.transform.Find("Sheen"); if (oldStrip != null) UnityEngine.Object.DestroyImmediate(oldStrip.gameObject);
                var sheenMaterial = UiMaterial("ProductSheen", false); mask.material = sheenMaterial;
                var sheen = GetOrAdd<CanvasGroup>(mask.gameObject); sheen.alpha = 0;
                var so = new SerializedObject(view);
                so.FindProperty("productId").stringValue = id; so.FindProperty("productTop").floatValue = (float)data["top"];
                so.FindProperty("sheen").objectReferenceValue = sheen;
                so.FindProperty("sheenImage").objectReferenceValue = mask;
                so.FindProperty("sheenTemplate").objectReferenceValue = sheenMaterial;
                var rows = so.FindProperty("decorations"); rows.arraySize = list.Count;
                for (int i = 0; i < list.Count; i++)
                {
                    var row = rows.GetArrayElementAtIndex(i); row.FindPropertyRelative("image").objectReferenceValue = list[i].image;
                    row.FindPropertyRelative("point").vector2Value = list[i].at;
                    var frames = row.FindPropertyRelative("frames"); frames.arraySize = list[i].frames.Length;
                    for (int f = 0; f < frames.arraySize; f++) frames.GetArrayElementAtIndex(f).objectReferenceValue = list[i].frames[f];
                }
                so.ApplyModifiedPropertiesWithoutUndo(); PrefabUtility.SaveAsPrefabAsset(root, path);
            }
            finally { if (exists) PrefabUtility.UnloadPrefabContents(root); else UnityEngine.Object.DestroyImmediate(root); }
        }

        // cú rung trước đây là Animator (controller + 2 clip sinh bằng code) và mất state sau khi nạp lại script; nay
        // tính trong SewingFinishPresentation. Gỡ component cũ nếu prefab còn giữ.
        private static void RemoveAnimator(GameObject go)
        {
            var animator = go.GetComponent<Animator>();
            if (animator != null) UnityEngine.Object.DestroyImmediate(animator, true);
        }

        /// <summary>
        /// Nâng cấp tại chỗ prefab màn may đã có: gỡ Animator khỏi khung rung và nối <c>shakeRoot</c>, không dựng lại bố cục
        /// hay hiệu ứng (giữ chỉnh sửa người dùng làm trong Editor).
        /// </summary>
        [MenuItem("GraphNode/Scaffold/Remove Sewing Animator")]
        public static void RemoveSewingAnimator()
        {
            var root = PrefabUtility.LoadPrefabContents(Hud);
            try
            {
                var shake = (RectTransform)root.transform.Find("Content/Completion/Shake");
                var finish = root.GetComponentInChildren<SewingFinishPresentation>(true);
                if (shake == null || finish == null) throw new InvalidOperationException("SewingScreen prefab has no Completion/Shake");
                RemoveAnimator(shake.gameObject);
                var so = new SerializedObject(finish);
                so.FindProperty("shakeRoot").objectReferenceValue = shake;
                so.ApplyModifiedPropertiesWithoutUndo();
                PrefabUtility.SaveAsPrefabAsset(root, Hud);
            }
            finally { PrefabUtility.UnloadPrefabContents(root); }
            Debug.Log("[GraphNode] Sewing Animator removed; shake now runs from SewingFinishPresentation");
        }

        private static ParticleSystem Particle(RectTransform parent, string name, string texture, int count, float lifetime, int order)
        {
            var rect = Frame(parent, name); rect.anchorMin = rect.anchorMax = new Vector2(0.5f, 0.5f); rect.sizeDelta = Vector2.zero; rect.anchoredPosition = new Vector2(0, 27 * Ui);
            var ps = GetOrAdd<ParticleSystem>(rect.gameObject); ps.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);
            var main = ps.main; main.loop = false; main.playOnAwake = false; main.duration = 0.1f; main.startLifetime = lifetime; main.maxParticles = 160; main.scalingMode = ParticleSystemScalingMode.Hierarchy; main.simulationSpace = ParticleSystemSimulationSpace.Local;
            var emission = ps.emission; emission.enabled = count > 0; emission.rateOverTime = 0; emission.SetBursts(count > 0 ? new[] { new ParticleSystem.Burst(0, (short)count) } : Array.Empty<ParticleSystem.Burst>());
            var renderer = ps.GetComponent<ParticleSystemRenderer>(); renderer.sharedMaterial = Material(texture); renderer.sortingOrder = order; renderer.renderMode = ParticleSystemRenderMode.Billboard;
            return ps;
        }

        private static void ConfigureSteam(ParticleSystem ps)
        {
            var main = ps.main; main.startLifetime = new ParticleSystem.MinMaxCurve(0.9f, 1.2f); main.startSpeed = 0; main.startSize = new ParticleSystem.MinMaxCurve(54, 102); main.startColor = new Color(1, 1, 1, 0.4f);
            var shape = ps.shape; shape.enabled = true; shape.shapeType = ParticleSystemShapeType.Circle; shape.radius = 165 * Ui; shape.radiusThickness = 0;
            var velocity = ps.velocityOverLifetime; velocity.enabled = true; velocity.space = ParticleSystemSimulationSpace.Local; velocity.radial = new ParticleSystem.MinMaxCurve(54, 102); velocity.y = new ParticleSystem.MinMaxCurve(102, 180); velocity.x = velocity.z = new ParticleSystem.MinMaxCurve(0, 0);
            var force = ps.forceOverLifetime; force.enabled = true; force.space = ParticleSystemSimulationSpace.Local; force.y = 12 * Ui;
            Fade(ps); var size = ps.sizeOverLifetime; size.enabled = true; size.size = new ParticleSystem.MinMaxCurve(1, AnimationCurve.Linear(0, 1, 1, 2.4f));
        }

        private static void ConfigureStars(ParticleSystem ps)
        {
            var main = ps.main; main.startLifetime = new ParticleSystem.MinMaxCurve(0.8f, 1.2f); main.startSpeed = new ParticleSystem.MinMaxCurve(180, 510); main.startSize = new ParticleSystem.MinMaxCurve(18, 36); main.simulationSpace = ParticleSystemSimulationSpace.World; main.startColor = Colors();
            var shape = ps.shape; shape.enabled = true; shape.shapeType = ParticleSystemShapeType.Circle; shape.radius = 1;
            var force = ps.forceOverLifetime; force.enabled = true; force.space = ParticleSystemSimulationSpace.Local; force.y = -160 * Ui;
            Fade(ps);
        }

        private static void ConfigureConfetti(ParticleSystem ps, bool thread)
        {
            ((RectTransform)ps.transform).anchoredPosition = new Vector2(0, (422 + 120) * Ui);
            var main = ps.main; main.startSpeed = 0; main.startLifetime = 4; main.startSize = new ParticleSystem.MinMaxCurve(thread ? 24 : 30, thread ? 36 : 54); main.startRotation = new ParticleSystem.MinMaxCurve(0, Mathf.PI * 2); main.startColor = Colors();
            var shape = ps.shape; shape.enabled = true; shape.shapeType = ParticleSystemShapeType.Box; shape.scale = new Vector3(350 * Ui, 200 * Ui, 0);
            var velocity = ps.velocityOverLifetime; velocity.enabled = true; velocity.space = ParticleSystemSimulationSpace.Local; velocity.x = new ParticleSystem.MinMaxCurve(-60, 60); velocity.y = new ParticleSystem.MinMaxCurve(-420, -180); velocity.z = new ParticleSystem.MinMaxCurve(0, 0);
            var force = ps.forceOverLifetime; force.enabled = true; force.space = ParticleSystemSimulationSpace.Local; force.y = -40 * Ui;
            var rotation = ps.rotationOverLifetime; rotation.enabled = true; rotation.z = new ParticleSystem.MinMaxCurve(-2.5f, 2.5f);
            Fade(ps);
        }

        private static ParticleSystem.MinMaxGradient Colors()
        {
            var g = new Gradient(); g.SetKeys(new[] { new GradientColorKey(new Color32(227,166,161,255),0), new GradientColorKey(new Color32(169,193,160,255),0.25f), new GradientColorKey(new Color32(233,196,106,255),0.5f), new GradientColorKey(new Color32(157,184,201,255),0.75f), new GradientColorKey(Color.white,1) }, new[] { new GradientAlphaKey(1,0),new GradientAlphaKey(1,1) });
            return new ParticleSystem.MinMaxGradient(g) { mode = ParticleSystemGradientMode.RandomColor };
        }
        private static void Fade(ParticleSystem ps)
        {
            var c = ps.colorOverLifetime; c.enabled = true; var g = new Gradient(); g.SetKeys(new[] { new GradientColorKey(Color.white,0),new GradientColorKey(Color.white,1) }, new[] { new GradientAlphaKey(1,0),new GradientAlphaKey(1,0.6f),new GradientAlphaKey(0,1) }); c.color = g;
        }

        private static Material Material(string texture)
        {
            const string folder = "Assets/Art/Materials/Sewing"; DefaultConfigCreatorFolders.Ensure(folder);
            string path = folder + "/" + texture + ".mat"; var m = AssetDatabase.LoadAssetAtPath<Material>(path);
            bool exists = m != null;
            var shader = Shader.Find("Universal Render Pipeline/2D/Sprite-Unlit-Default");
            if (shader == null) throw new InvalidOperationException("URP 2D unlit shader missing");
            if (!exists) m = new Material(shader); else m.shader = shader;
            m.SetTexture("_MainTex", AssetDatabase.LoadAssetAtPath<Texture2D>(Art + texture + ".png"));
            m.SetColor("_Color", Color.white); m.renderQueue = 3000;
            if (!exists) AssetDatabase.CreateAsset(m,path); else EditorUtility.SetDirty(m);
            return m;
        }

        private static Material UiMaterial(string name, bool circle)
        {
            const string folder = "Assets/Art/Materials/Sewing"; DefaultConfigCreatorFolders.Ensure(folder);
            string path = folder + "/" + name + ".mat";
            var material = AssetDatabase.LoadAssetAtPath<Material>(path);
            if (material == null)
            {
                material = new Material(Shader.Find("GraphNode/UI/Sewing"));
                material.SetFloat("_UseCircle", circle ? 1 : 0); material.SetFloat("_UseSheen", circle ? 0 : 1);
                AssetDatabase.CreateAsset(material, path);
            }
            return material;
        }

        public static void EnsureSharedAssets()
        {
            DefaultConfigCreatorFolders.Ensure(Art.TrimEnd('/'));
            Texture("solid_disc", 128, (x,y) => x*x+y*y <= 1 ? Color.white : Color.clear);
            Texture("soft_disc", 128, (x,y) => new Color(1,1,1,Mathf.Clamp01((1-Mathf.Sqrt(x*x+y*y))*4)));
            Texture("sheen_strip", 128, (x,y) => new Color(1,1,1,Mathf.Clamp01(1-Mathf.Abs(x))));
            Texture("ring_particle", 128, (x,y) => Mathf.Abs(Mathf.Sqrt(x*x+y*y)-0.85f)<0.06f?Color.white:Color.clear);
            Texture("star_particle",128,(x,y)=> { float a=Mathf.Repeat(Mathf.Atan2(y,x),Mathf.PI/2),r=1/(Mathf.Abs(Mathf.Cos(a))+Mathf.Abs(Mathf.Sin(a)))*Mathf.Lerp(1,0.4f,Mathf.Sin(a*2)); return x*x+y*y<=r*r?Color.white:Color.clear; });
            Texture("thread_particle",128,(x,y)=>Mathf.Abs(y)<0.13f&&Mathf.Abs(x)<0.9f?Color.white:Color.clear);
            Texture("button_particle",128,(x,y)=>{float r=Mathf.Sqrt(x*x+y*y);if(r>1)return Color.clear;if(r>.84f)return new Color(0.29f,0.23f,0.21f);for(int i=0;i<4;i++)if(Vector2.Distance(new Vector2(x,y),new Vector2(i%2==0?-.3f:.3f,i<2?-.3f:.3f))<.13f)return new Color(.29f,.23f,.21f);return Color.white;});
            Texture("sewing_base",660,(x,y)=>{float r=Mathf.Sqrt(x*x+y*y)*165;if(r>165)return Color.clear;float a=Mathf.Repeat(Mathf.Atan2(y,x),Mathf.PI*2)*155;var b=new Color32(238,226,203,255);return Mathf.Abs(r-155)<.9f&&a%11<6?Color.Lerp(b,new Color32(194,156,144,255),.8f):b;});
        }
        private static void Texture(string name, int size, Func<float,float,Color> pixel)
        {
            string path = Art+name+".png"; if(File.Exists(path))return;var t=new Texture2D(size,size,TextureFormat.RGBA32,false);var p=new Color32[size*size];
            for(int y=0;y<size;y++)for(int x=0;x<size;x++){Color c=Color.clear;for(int sy=0;sy<2;sy++)for(int sx=0;sx<2;sx++)c+=pixel((x+(sx+.5f)/2)/size*2-1,(y+(sy+.5f)/2)/size*2-1)*.25f;p[y*size+x]=c;}t.SetPixels32(p);t.Apply();File.WriteAllBytes(path,t.EncodeToPNG());UnityEngine.Object.DestroyImmediate(t);AssetDatabase.ImportAsset(path,ImportAssetOptions.ForceSynchronousImport);var i=(TextureImporter)AssetImporter.GetAtPath(path);i.textureType=TextureImporterType.Sprite;i.spritePixelsPerUnit=100;i.mipmapEnabled=false;i.alphaIsTransparency=true;i.SaveAndReimport();
        }

        private static Image ReplaceShape(GameObject go) { var shape = go.GetComponent<GraphNode.UI.Common.UIShapeGraphic>(); if(shape!=null)UnityEngine.Object.DestroyImmediate(shape); return GetOrAdd<Image>(go); }
        private static T GetOrAdd<T>(GameObject go) where T:Component
        {
            var component = go.GetComponent<T>();
            return component != null ? component : go.AddComponent<T>();
        }
        private static Sprite Sprite(string name, string folder = Art) => AssetDatabase.LoadAssetAtPath<Sprite>(folder+name+".png");
        private static Rect ReadRect(JObject d) => new Rect((float)d["rect"][0],(float)d["rect"][1],(float)d["rect"][2],(float)d["rect"][3]);
        private static Image ArtPicture(RectTransform p,string n,JObject d,string folder=Art)=>Picture(p,n,Sprite((string)d["name"],folder),ReadRect(d));
        private static Image Picture(RectTransform p,string n,Sprite sprite,Rect bounds){var r=Child(p,n);SetRect(r,bounds);var image=GetOrAdd<Image>(r.gameObject);image.sprite=sprite;image.color=Color.white;image.raycastTarget=false;return image;}
        private static RectTransform Child(RectTransform p,string name){var c=p.Find(name);var r=c!=null?(RectTransform)c:(RectTransform)new GameObject(name,typeof(RectTransform)).transform;if(r.parent!=p)r.SetParent(p,false);return r;}
        private static RectTransform Frame(RectTransform p,string name){var r=Child(p,name);Stretch(r);return r;}
        private static void Stretch(RectTransform r){r.anchorMin=Vector2.zero;r.anchorMax=Vector2.one;r.pivot=new Vector2(.5f,.5f);r.offsetMin=r.offsetMax=Vector2.zero;r.localScale=Vector3.one;}
        private static void SetRect(RectTransform r,Rect b){r.anchorMin=r.anchorMax=new Vector2(0,1);r.pivot=new Vector2(.5f,.5f);r.anchoredPosition=new Vector2(b.x+b.width/2,-b.y-b.height/2)*Ui;r.sizeDelta=b.size*Ui;r.localScale=Vector3.one;}
        private static void SetRefs(UnityEngine.Object target,params (string name,UnityEngine.Object value)[] values){var so=new SerializedObject(target);foreach(var v in values)so.FindProperty(v.name).objectReferenceValue=v.value;so.ApplyModifiedPropertiesWithoutUndo();}
    }
}
