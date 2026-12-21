using System.Collections.Generic;
using GraphNode.Core.Levels;
using GraphNode.Data.Definitions;
using GraphNode.Data.Serialization;
using UnityEditor;
using UnityEngine;

namespace GraphNode.Editor.Content
{
    /// <summary>
    /// Sinh lại LevelCatalog từ mọi file JSON trong Content/Levels (tài liệu kiến trúc mục 5.7). Mỗi file được đọc thử và
    /// kiểm tra bằng LevelValidator; file lỗi đọc hoặc lỗi luật đều bị bỏ khỏi catalog và báo lỗi để sửa.
    /// </summary>
    public static class LevelCatalogBuilder
    {
        private const string LevelFolder = "Assets/Content/Levels";
        private const string CatalogPath = LevelFolder + "/LevelCatalog.asset";

        [MenuItem("GraphNode/Content/Rebuild Level Catalog")]
        public static void Rebuild()
        {
            var catalog = AssetDatabase.LoadAssetAtPath<LevelCatalog>(CatalogPath);
            if (catalog == null)
            {
                Debug.LogError($"[GraphNode] {CatalogPath} not found; run GraphNode/Content/Create Missing Default Configs first");
                return;
            }
            var entries = new List<(string id, TextAsset json, string chapter, string product, int slot)>();
            int errors = 0;
            foreach (string guid in AssetDatabase.FindAssets("t:TextAsset", new[] { LevelFolder }))
            {
                string path = AssetDatabase.GUIDToAssetPath(guid);
                if (!path.EndsWith(".json")) continue;
                var text = AssetDatabase.LoadAssetAtPath<TextAsset>(path);
                LevelModel level;
                try
                {
                    level = LevelJson.Parse(text.text);
                }
                catch (System.Exception e)
                {
                    errors++;
                    Debug.LogError($"[GraphNode] {path}: cannot read level ({e.Message})");
                    continue;
                }
                var report = LevelValidator.Validate(level, ValidatorParams.ForLevel(level));
                foreach (var issue in report.Issues)
                {
                    if (issue.Severity == IssueSeverity.Error) { errors++; Debug.LogError($"[GraphNode] {path}: {issue}"); }
                    else Debug.LogWarning($"[GraphNode] {path}: {issue}");
                }
                var dto = Newtonsoft.Json.JsonConvert.DeserializeObject<LevelDto>(text.text);
                if (report.HasErrors) continue;
                entries.Add((level.Id, text, dto.ChapterId ?? "", dto.ProductId ?? "", dto.SlotIndex));
            }
            // thứ tự chơi: chương, rồi ô trong sản phẩm, rồi id (để danh sách ổn định)
            entries.Sort((a, b) =>
            {
                int c = string.CompareOrdinal(a.chapter, b.chapter);
                if (c == 0) c = a.slot.CompareTo(b.slot);
                return c != 0 ? c : string.CompareOrdinal(a.id, b.id);
            });

            var so = new SerializedObject(catalog);
            var list = so.FindProperty("levels");
            list.arraySize = entries.Count;
            for (int i = 0; i < entries.Count; i++)
            {
                var item = list.GetArrayElementAtIndex(i);
                item.FindPropertyRelative("id").stringValue = entries[i].id;
                var dto = Newtonsoft.Json.JsonConvert.DeserializeObject<LevelDto>(entries[i].json.text);
                item.FindPropertyRelative("displayName").stringValue = dto.DisplayName ?? entries[i].id;
                item.FindPropertyRelative("json").objectReferenceValue = entries[i].json;
                item.FindPropertyRelative("chapterId").stringValue = entries[i].chapter;
                item.FindPropertyRelative("productId").stringValue = entries[i].product;
                item.FindPropertyRelative("slotIndex").intValue = entries[i].slot;
            }
            so.ApplyModifiedPropertiesWithoutUndo();
            EditorUtility.SetDirty(catalog);
            AssetDatabase.SaveAssets();
            Debug.Log($"[GraphNode] level catalog: {entries.Count} levels, {errors} errors");
        }
    }
}
