using System;
using System.Collections;
using System.Collections.Generic;
using System.Reflection;
using System.Text;
using GraphNode.Foundation.Validation;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using Object = UnityEngine.Object;

namespace GraphNode.Editor.Validation
{
    /// <summary>
    /// Quét mọi trường <see cref="RequiredAttribute"/> còn trống (AGENTS.md mục 6.2): scene trong Build Settings, prefab dưới
    /// Assets/Prefabs và ScriptableObject dưới Assets/Content. Dùng reflection trên chính đối tượng đã nạp nên thấy cả trường
    /// trong lớp [Serializable] lồng và mảng. Chạy từ menu, khi sắp vào Play Mode (chỉ log) và trước build (làm hỏng build).
    /// </summary>
    public static class ReferenceValidator
    {
        public const string MenuPath = "GraphNode/Validate/References";
        private const int MaxDepth = 5;

        public enum ScenePolicy
        {
            /// <summary>Mở từng scene trong Build Settings (additive) rồi đóng lại.</summary>
            BuildScenes,
            /// <summary>Chỉ scene đang mở (an toàn lúc sắp vào Play Mode, không mở thêm scene).</summary>
            LoadedOnly
        }

        public readonly struct Issue
        {
            public readonly string Asset, Object, Field;

            public Issue(string asset, string obj, string field)
            {
                Asset = asset;
                Object = obj;
                Field = field;
            }

            public override string ToString() => $"{Asset} | {Object} | {Field}";
        }

        [MenuItem(MenuPath)]
        public static void ValidateFromMenu()
        {
            var issues = Run(ScenePolicy.BuildScenes);
            if (issues.Count == 0) Debug.Log("[ReferenceValidator] OK: không có trường [Required] nào bị trống.");
            else Debug.LogError(Format(issues));
        }

        public static string Format(IReadOnlyList<Issue> issues)
        {
            var sb = new StringBuilder();
            sb.Append("[ReferenceValidator] ").Append(issues.Count).Append(" trường [Required] bị trống (asset | object | field):");
            foreach (var issue in issues) sb.Append("\n  ").Append(issue);
            return sb.ToString();
        }

        public static List<Issue> Run(ScenePolicy scenes)
        {
            var issues = new List<Issue>();
            ScanScriptableObjects(issues);
            ScanPrefabs(issues);
            ScanScenes(issues, scenes);
            return issues;
        }

        /// <summary>Kiểm một đối tượng đã nạp (test của validator dùng, và để công cụ khác kiểm tay).</summary>
        public static List<Issue> Check(object target, string label)
        {
            var issues = new List<Issue>();
            CheckObject(target, label, target?.ToString() ?? "null", issues);
            return issues;
        }

        private static void ScanScriptableObjects(List<Issue> issues)
        {
            foreach (string guid in AssetDatabase.FindAssets("t:ScriptableObject", new[] { "Assets/Content" }))
            {
                string path = AssetDatabase.GUIDToAssetPath(guid);
                var asset = AssetDatabase.LoadMainAssetAtPath(path);
                if (asset != null) CheckObject(asset, path, asset.name, issues);
            }
        }

        private static void ScanPrefabs(List<Issue> issues)
        {
            foreach (string guid in AssetDatabase.FindAssets("t:Prefab", new[] { "Assets/Prefabs" }))
            {
                string path = AssetDatabase.GUIDToAssetPath(guid);
                var root = AssetDatabase.LoadAssetAtPath<GameObject>(path);
                if (root != null) CheckHierarchy(root, path, issues);
            }
        }

        private static void ScanScenes(List<Issue> issues, ScenePolicy policy)
        {
            if (policy == ScenePolicy.LoadedOnly)
            {
                for (int i = 0; i < SceneManager.sceneCount; i++)
                {
                    var scene = SceneManager.GetSceneAt(i);
                    if (scene.isLoaded) CheckScene(scene, issues);
                }
                return;
            }
            foreach (var entry in EditorBuildSettings.scenes)
            {
                if (!entry.enabled) continue;
                var scene = SceneManager.GetSceneByPath(entry.path);
                if (scene.IsValid() && scene.isLoaded)
                {
                    CheckScene(scene, issues);
                    continue;
                }
                scene = EditorSceneManager.OpenScene(entry.path, OpenSceneMode.Additive);
                try { CheckScene(scene, issues); }
                finally { EditorSceneManager.CloseScene(scene, true); }
            }
        }

        private static void CheckScene(Scene scene, List<Issue> issues)
        {
            foreach (var root in scene.GetRootGameObjects()) CheckHierarchy(root, scene.path, issues);
        }

        private static void CheckHierarchy(GameObject root, string assetPath, List<Issue> issues)
        {
            foreach (var component in root.GetComponentsInChildren<Component>(true))
            {
                // script bị mất cho ra phần tử null; việc đó không thuộc validator này
                if (component == null) continue;
                CheckObject(component, assetPath, HierarchyPath(component.transform) + " (" + component.GetType().Name + ")", issues);
            }
        }

        private static string HierarchyPath(Transform t)
        {
            var sb = new StringBuilder(t.name);
            for (var p = t.parent; p != null; p = p.parent) sb.Insert(0, p.name + "/");
            return sb.ToString();
        }

        private static void CheckObject(object target, string assetPath, string objectLabel, List<Issue> issues, string prefix = "", int depth = 0)
        {
            if (target == null || depth > MaxDepth) return;
            for (var type = target.GetType(); type != null && !IsEngineBase(type); type = type.BaseType)
            {
                const BindingFlags flags = BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.DeclaredOnly;
                foreach (var field in type.GetFields(flags))
                {
                    if (!IsSerialized(field)) continue;
                    object value = field.GetValue(target);
                    string name = prefix + field.Name;
                    if (field.IsDefined(typeof(RequiredAttribute), true) && IsEmpty(value))
                    {
                        issues.Add(new Issue(assetPath, objectLabel, name));
                        continue;
                    }
                    Descend(value, field.FieldType, assetPath, objectLabel, issues, name, depth);
                }
            }
        }

        private static void Descend(object value, Type declared, string assetPath, string objectLabel, List<Issue> issues, string name, int depth)
        {
            if (value == null) return;
            if (value is Object) return;
            if (value is IList list && !(value is string))
            {
                for (int i = 0; i < list.Count; i++)
                    if (list[i] != null && IsNestedSerializable(list[i].GetType()))
                        CheckObject(list[i], assetPath, objectLabel, issues, name + "[" + i + "].", depth + 1);
                return;
            }
            if (IsNestedSerializable(value.GetType())) CheckObject(value, assetPath, objectLabel, issues, name + ".", depth + 1);
        }

        private static bool IsNestedSerializable(Type t) =>
            t.IsClass && t.IsDefined(typeof(SerializableAttribute), false) && !typeof(Object).IsAssignableFrom(t);

        private static bool IsEngineBase(Type t) =>
            t == typeof(object) || t == typeof(MonoBehaviour) || t == typeof(ScriptableObject) || t == typeof(Component) ||
            t == typeof(Behaviour) || t == typeof(Object);

        private static bool IsSerialized(FieldInfo f)
        {
            if (f.IsStatic || f.IsInitOnly || f.IsDefined(typeof(NonSerializedAttribute), false)) return false;
            return f.IsPublic || f.IsDefined(typeof(SerializeField), false);
        }

        // Unity so sánh == null với đối tượng đã hủy hay tham chiếu mất, nên ép về Object trước khi kiểm
        private static bool IsEmpty(object value)
        {
            if (value == null) return true;
            if (value is Object o) return o == null;
            if (value is string s) return s.Length == 0;
            if (value is IList list)
            {
                if (list.Count == 0) return true;
                foreach (object item in list) if (item == null || (item is Object io && io == null)) return true;
            }
            return false;
        }
    }
}
