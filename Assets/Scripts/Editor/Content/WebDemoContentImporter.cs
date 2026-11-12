using System.Collections.Generic;
using System.IO;
using GraphNode.Core.Levels;
using GraphNode.Data.Configs;
using GraphNode.Data.Definitions;
using GraphNode.Visuals.Shapes;
using Newtonsoft.Json.Linq;
using UnityEditor;
using UnityEngine;

namespace GraphNode.Editor.Content
{
    /// <summary>
    /// Nhập nội dung của bản web đã duyệt (xuất bằng Prototype/web-demo/tools/export-content.js): tạo hoặc cập nhật
    /// FabricDefinition của từng mảnh từ Content/Fabrics/web-fabrics.json và đưa vào FabricCatalog, ghi luật kéo dây của
    /// bản web 2 (kẹp ±0,35) vào cấu hình cân bằng, rồi dựng lại LevelCatalog. Chạy lại được: vải đã có thì cập nhật màu.
    /// </summary>
    public static class WebDemoContentImporter
    {
        private const string FabricFolder = "Assets/Content/Fabrics";
        private const string FabricJson = FabricFolder + "/web-fabrics.json";
        private const string BalancePath = "Assets/Content/Configs/GameplayBalanceConfig.asset";
        private const string ProductFolder = "Assets/Content/Products";
        private const string ProductJson = ProductFolder + "/web-products.json";
        private const string LevelCatalogPath = "Assets/Content/Levels/LevelCatalog.asset";
        private const float ApprovedBendLimit = 0.35f;

        [MenuItem("GraphNode/Content/Import Web Demo Content")]
        public static void Import()
        {
            if (!File.Exists(FabricJson))
            {
                Debug.LogError($"[GraphNode] {FabricJson} not found; run node Prototype/web-demo/tools/export-content.js first");
                return;
            }
            var catalog = AssetDatabase.LoadAssetAtPath<FabricCatalog>(FabricFolder + "/FabricCatalog.asset");
            if (catalog == null)
            {
                Debug.LogError("[GraphNode] FabricCatalog.asset not found");
                return;
            }
            var listed = new List<FabricDefinition>();
            int created = 0, updated = 0;
            foreach (var f in (JArray)JObject.Parse(File.ReadAllText(FabricJson))["fabrics"])
            {
                string id = (string)f["id"], path = $"{FabricFolder}/{id}.asset";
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
                var bso = new SerializedObject(balance);
                bso.FindProperty("bendLimit").floatValue = ApprovedBendLimit;
                bso.ApplyModifiedPropertiesWithoutUndo();
                EditorUtility.SetDirty(balance);
            }
            AssetDatabase.SaveAssets();
            LevelCatalogBuilder.Rebuild();
            int products = ImportProducts(catalog);
            Debug.Log($"[GraphNode] web demo content: {created} fabrics created, {updated} updated, {products} products, bend limit {ApprovedBendLimit}");
        }

        // Sản phẩm: chỗ và tỉ lệ từng mảnh trên khung lấy từ bản web; viền mảnh tính từ level bằng lõi (cùng hình miếng vải
        // sau khi cắt), lưu theo bề rộng vải với trục y hướng xuống như dữ liệu level.
        private static int ImportProducts(FabricCatalog fabrics)
        {
            if (!File.Exists(ProductJson))
            {
                Debug.LogError($"[GraphNode] {ProductJson} not found; run node Prototype/web-demo/tools/export-content.js first");
                return 0;
            }
            var levels = AssetDatabase.LoadAssetAtPath<LevelCatalog>(LevelCatalogPath);
            var listed = new List<ProductDefinition>();
            var points = new List<Vector2>();
            var tris = new List<int>();
            foreach (var p in (JArray)JObject.Parse(File.ReadAllText(ProductJson))["products"])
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
