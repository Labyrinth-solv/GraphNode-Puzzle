using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using GraphNode.Core.Generation;
using GraphNode.Core.Geometry;
using GraphNode.Core.Levels;
using GraphNode.Data.Configs;
using GraphNode.Data.Definitions;
using GraphNode.Data.Serialization;
using GraphNode.Visuals.Shapes;
using Newtonsoft.Json.Linq;
using UnityEditor;
using UnityEngine;

namespace GraphNode.Editor.Content
{
    /// <summary>
    /// Nhập nội dung sản phẩm của bản 1.0 từ ba nguồn đã xuất sẵn: web-v2 (Tools/WebV2/export-unity.js: Kem, Mèo trong hộp),
    /// products-v1 và products-hell-v1 (Tools/ProductsV1/export-unity.js: 7 sản phẩm thay thế, Khinh khí cầu). Thứ tự chương và nguồn từng sản phẩm đọc từ
    /// Content/Products/chapter-order.json. Tạo hoặc cập nhật FabricDefinition của từng mảnh và đưa vào FabricCatalog, ghi
    /// luật kéo dây của bản web 2 (kẹp ±0,35) vào cấu hình cân bằng, dựng lại LevelCatalog rồi ProductDefinition/ProductCatalog.
    /// Chạy lại được: vải và sản phẩm đã có thì cập nhật tại chỗ, giữ GUID.
    /// </summary>
    public static class WebDemoContentImporter
    {
        private const string FabricFolder = "Assets/Content/Fabrics";
        private const string BalancePath = "Assets/Content/Configs/GameplayBalanceConfig.asset";
        private const string ProductFolder = "Assets/Content/Products";
        private const string LevelCatalogPath = "Assets/Content/Levels/LevelCatalog.asset";
        private const float ApprovedBendLimit = 0.35f;

        // nguồn → (file vải, file sản phẩm) do exporter của nguồn đó ghi
        private static readonly (string source, string fabrics, string products)[] Sources =
        {
            (ProductContentOrder.WebV2, FabricFolder + "/web-fabrics.json", ProductFolder + "/web-products.json"),
            (ProductContentOrder.ProductsV1, FabricFolder + "/products-v1-fabrics.json", ProductFolder + "/products-v1.json"),
            (ProductContentOrder.ProductsHellV1, FabricFolder + "/products-hell-v1-fabrics.json", ProductFolder + "/products-hell-v1.json"),
        };

        [MenuItem("GraphNode/Content/Import Product Content")]
        public static void ImportProductContent() => Import();

        // Giữ đường menu cũ (CLAUDE.md, README công cụ) nhưng nhập nội dung gộp theo thứ tự chương.
        [MenuItem("GraphNode/Content/Import Web V2 Content")]
        public static void Import()
        {
            if (!ValidateSource()) return;
            var catalog = AssetDatabase.LoadAssetAtPath<FabricCatalog>(FabricFolder + "/FabricCatalog.asset");
            if (catalog == null)
            {
                Debug.LogError("[GraphNode] FabricCatalog.asset not found");
                return;
            }
            var products = OrderedProducts();
            var fabricData = new Dictionary<string, JToken>();
            foreach (var src in Sources)
                foreach (var f in (JArray)JObject.Parse(File.ReadAllText(src.fabrics))["fabrics"]) fabricData[(string)f["id"]] = f;
            var listed = new List<FabricDefinition>();
            int created = 0, updated = 0;
            foreach (var p in products)
            foreach (var piece in (JArray)p["pieces"])
            {
                string id = (string)piece["levelId"], path = $"{FabricFolder}/{id}.asset";
                if (!fabricData.TryGetValue(id, out var f)) { Debug.LogError($"[GraphNode] fabric {id} missing from exported fabric files"); continue; }
                var fabric = AssetDatabase.LoadAssetAtPath<FabricDefinition>(path);
                if (fabric == null)
                {
                    fabric = ScriptableObject.CreateInstance<FabricDefinition>();
                    AssetDatabase.CreateAsset(fabric, path);
                    created++;
                }
                else updated++;
                var so = new SerializedObject(fabric);
                so.FindProperty("id").stringValue = id;
                so.FindProperty("baseColor").colorValue = Parse((string)f["base"]);
                so.FindProperty("light").colorValue = Parse((string)f["light"]);
                so.FindProperty("dark").colorValue = Parse((string)f["dark"]);
                so.FindProperty("line").colorValue = Parse((string)f["line"]);
                so.ApplyModifiedPropertiesWithoutUndo();
                listed.Add(fabric);
            }
            // catalog giữ đúng các vải của bộ màn hiện tại, theo thứ tự chơi
            var cso = new SerializedObject(catalog);
            var list = cso.FindProperty("fabrics");
            list.arraySize = listed.Count;
            for (int i = 0; i < listed.Count; i++) list.GetArrayElementAtIndex(i).objectReferenceValue = listed[i];
            cso.ApplyModifiedPropertiesWithoutUndo();
            EditorUtility.SetDirty(catalog);

            var balance = AssetDatabase.LoadAssetAtPath<GameplayBalanceConfig>(BalancePath);
            if (balance != null)
            {
                const string path = "Assets/Content/Configs/WebV2BalanceConfig.asset";
                var v2 = AssetDatabase.LoadAssetAtPath<WebV2BalanceConfig>(path);
                if (v2 == null)
                {
                    v2 = ScriptableObject.CreateInstance<WebV2BalanceConfig>();
                    AssetDatabase.CreateAsset(v2, path);
                }
                var bso = new SerializedObject(balance);
                bso.FindProperty("webV2").objectReferenceValue = v2;
                bso.FindProperty("bendLimit").floatValue = ApprovedBendLimit;
                bso.ApplyModifiedPropertiesWithoutUndo();
                EditorUtility.SetDirty(balance);
            }
            AssetDatabase.SaveAssets();
            LevelCatalogBuilder.Rebuild();
            int count = ImportProducts(catalog, products);
            Debug.Log($"[GraphNode] product content: {created} fabrics created, {updated} updated, {count} products, bend limit {ApprovedBendLimit}");
        }

        // Sản phẩm theo thứ tự chương, mỗi sản phẩm lấy từ file của nguồn ghi trong chapter-order.json.
        private static List<JObject> OrderedProducts()
        {
            var bySource = new Dictionary<string, Dictionary<string, JObject>>();
            foreach (var src in Sources)
                bySource[src.source] = ((JArray)JObject.Parse(File.ReadAllText(src.products))["products"]).Cast<JObject>().ToDictionary(p => (string)p["id"]);
            var list = new List<JObject>();
            foreach (var e in ProductContentOrder.Load())
            {
                if (bySource.TryGetValue(e.Source, out var map) && map.TryGetValue(e.ProductId, out var p)) list.Add(p);
                else Debug.LogError($"[GraphNode] product {e.ProductId} ({e.Source}) missing; run that source's exporter");
            }
            return list;
        }

        private static bool ValidateSource()
        {
            if (!ProductContentOrder.Exists)
            {
                Debug.LogError($"[GraphNode] {ProductContentOrder.OrderPath} not found; run node Tools/ProductsV1/export-unity.js first");
                return false;
            }
            foreach (var src in Sources)
            {
                if (!File.Exists(src.fabrics) || !File.Exists(src.products) ||
                    (string)JObject.Parse(File.ReadAllText(src.fabrics))["source"] != src.source ||
                    (string)JObject.Parse(File.ReadAllText(src.products))["source"] != src.source)
                {
                    Debug.LogError($"[GraphNode] {src.products} / {src.fabrics} missing or not from {src.source}; run its exporter first");
                    return false;
                }
            }
            SyncTiersAndStarts();
            var overrides = ProductContentOrder.TierOverrides();
            bool valid = true;
            foreach (var file in Directory.GetFiles("Assets/Content/Levels", "*.json", SearchOption.AllDirectories))
            {
                var level = LevelJson.Parse(File.ReadAllText(file));
                var report = LevelValidator.Validate(level, ValidatorParams.ForLevel(level));
                // mảnh đổi tier phải qua cả cổng của tier mới (khoảng điểm đầu chỉ là cảnh báo với level thường)
                bool gated = overrides.ContainsKey(level.Id);
                foreach (var issue in report.Issues)
                    if (issue.Severity == IssueSeverity.Error || gated) { Debug.LogError($"[GraphNode] {file}: {issue}"); valid = false; }
            }
            return valid;
        }

        // Tier: áp bảng ghi đè trong chapter-order.json (phân bổ độ khó bộ 1.0) lên level JSON của mọi nguồn.
        // Vị trí đầu: mảnh products-v1, products-hell-v1 và mảnh đổi tier do trình sinh của Unity quyết định (luật tier trong đặc tả, mục Độ khó),
        // vì bản thiết kế dùng startgen mới hơn của web-v2 (medium 15–32%, chưa chốt cho Unity). Ghi đè startPos/startBend khi
        // lệch, để file luôn tái tạo được từ hạt giống như LevelValidator đòi.
        private static void SyncTiersAndStarts()
        {
            var ids = ProductContentOrder.From(ProductContentOrder.ProductsV1);
            ids.UnionWith(ProductContentOrder.From(ProductContentOrder.ProductsHellV1));
            var overrides = ProductContentOrder.TierOverrides();
            int changed = 0;
            foreach (var file in Directory.GetFiles("Assets/Content/Levels", "*.json", SearchOption.AllDirectories))
            {
                string text = File.ReadAllText(file);
                var json = JObject.Parse(text);
                bool overridden = overrides.TryGetValue((string)json["id"], out var tier);
                if ((!ids.Contains((string)json["productId"]) && !overridden) || (bool?)json["keepStart"] == true) continue;
                bool dirty = false;
                if (overridden && ((string)json["difficulty"] != tier.difficulty || Math.Abs((double)json["winThreshold"] - tier.winThreshold) > 1e-9))
                {
                    json["difficulty"] = tier.difficulty;
                    json["winThreshold"] = tier.winThreshold;
                    dirty = true;
                }
                var level = LevelJson.Parse(json.ToString());
                var p = ValidatorParams.ForLevel(level);
                var regen = StartPositionGenerator.Generate(level, p.Tier(level.Difficulty), p.StartGen, p.Penalty, level.BendFree,
                    StartPositionGenerator.DefaultSeedKey(level));
                bool same = true;
                for (int i = 0; i < level.NodeCount; i++) same &= Float2.Distance(regen.Start[i], level.Start[i]) <= 1e-6f;
                for (int k = 0; k < level.StartBend.Length && k < regen.StartBend.Length; k++) same &= Math.Abs(regen.StartBend[k] - level.StartBend[k]) <= 1e-6f;
                if (same && !dirty) continue;
                var nodes = (JArray)json["nodes"];
                for (int i = 0; i < level.NodeCount; i++) nodes[i]["startPos"] = new JArray(R6(regen.Start[i].X), R6(regen.Start[i].Y));
                int n = ((JArray)json["startBend"]).Count;
                json["startBend"] = new JArray(regen.StartBend.Take(n).Select(v => (object)R6(v)).ToArray());
                File.WriteAllText(file, json.ToString(Newtonsoft.Json.Formatting.Indented).Replace("\r\n", "\n") + "\n");
                AssetDatabase.ImportAsset(file.Replace('\\', '/'));
                Debug.Log($"[GraphNode] {Path.GetFileName(file)}: {level.Difficulty} {level.WinThreshold:P0}, start regenerated by the Unity generator ({regen.StartScore:P1})");
                changed++;
            }
            if (changed > 0) Debug.Log($"[GraphNode] {changed} level starts regenerated to the approved tier rules");
        }

        private static double R6(float v) => Math.Round(v * 1e6) / 1e6;

        // Sản phẩm: chỗ và tỉ lệ từng mảnh trên khung lấy từ file sản phẩm của nguồn; viền mảnh tính từ level bằng lõi (cùng hình miếng vải
        // sau khi cắt), lưu theo bề rộng vải với trục y hướng xuống như dữ liệu level.
        private static int ImportProducts(FabricCatalog fabrics, List<JObject> products)
        {
            var levels = AssetDatabase.LoadAssetAtPath<LevelCatalog>(LevelCatalogPath);
            var listed = new List<ProductDefinition>();
            var points = new List<Vector2>();
            var tris = new List<int>();
            foreach (var p in products)
            {
                string id = (string)p["id"], path = $"{ProductFolder}/{id}.asset";
                var product = AssetDatabase.LoadAssetAtPath<ProductDefinition>(path);
                if (product == null)
                {
                    product = ScriptableObject.CreateInstance<ProductDefinition>();
                    AssetDatabase.CreateAsset(product, path);
                }
                var so = new SerializedObject(product);
                so.FindProperty("id").stringValue = id;
                so.FindProperty("stageColor").colorValue = Parse((string)p["stage"]);
                var pieces = so.FindProperty("pieces");
                var src = (JArray)p["pieces"];
                pieces.arraySize = src.Count;
                for (int i = 0; i < src.Count; i++)
                {
                    var piece = pieces.GetArrayElementAtIndex(i);
                    string levelId = (string)src[i]["levelId"];
                    piece.FindPropertyRelative("levelId").stringValue = levelId;
                    piece.FindPropertyRelative("origin").vector2Value = new Vector2((float)src[i]["origin"][0], (float)src[i]["origin"][1]);
                    piece.FindPropertyRelative("scale").floatValue = (float)src[i]["scale"];
                    piece.FindPropertyRelative("fabric").objectReferenceValue = fabrics.TryGet(levelId, out var f) ? f : null;
                    if (levels == null || !levels.TryLoad(levelId, out LevelModel level))
                    {
                        Debug.LogError($"[GraphNode] product {id}: level {levelId} is not in the level catalog");
                        continue;
                    }
                    PieceOutline.Build(level, points, tris);
                    var outline = piece.FindPropertyRelative("outline");
                    outline.arraySize = points.Count;
                    // PieceOutline cho trục y hướng lên (Canvas); dữ liệu sản phẩm giữ y xuống như level
                    for (int k = 0; k < points.Count; k++) outline.GetArrayElementAtIndex(k).vector2Value = new Vector2(points[k].x, -points[k].y);
                    var triangles = piece.FindPropertyRelative("triangles");
                    triangles.arraySize = tris.Count;
                    for (int k = 0; k < tris.Count; k++) triangles.GetArrayElementAtIndex(k).intValue = tris[k];
                }
                var order = so.FindProperty("backToFront");
                var back = (JArray)p["backToFront"];
                order.arraySize = back.Count;
                for (int i = 0; i < back.Count; i++) order.GetArrayElementAtIndex(i).stringValue = (string)back[i];
                so.ApplyModifiedPropertiesWithoutUndo();
                EditorUtility.SetDirty(product);
                listed.Add(product);
            }
            string catalogPath = ProductFolder + "/ProductCatalog.asset";
            var catalog = AssetDatabase.LoadAssetAtPath<ProductCatalog>(catalogPath);
            if (catalog == null)
            {
                catalog = ScriptableObject.CreateInstance<ProductCatalog>();
                AssetDatabase.CreateAsset(catalog, catalogPath);
            }
            var cso = new SerializedObject(catalog);
            var list = cso.FindProperty("products");
            list.arraySize = listed.Count;
            for (int i = 0; i < listed.Count; i++) list.GetArrayElementAtIndex(i).objectReferenceValue = listed[i];
            cso.ApplyModifiedPropertiesWithoutUndo();
            EditorUtility.SetDirty(catalog);
            AssetDatabase.SaveAssets();
            return listed.Count;
        }

        private static Color Parse(string hex) => ColorUtility.TryParseHtmlString(hex, out var c) ? c : Color.magenta;
    }
}
