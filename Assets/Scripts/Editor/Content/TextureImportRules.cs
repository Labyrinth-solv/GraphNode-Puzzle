using System;
using System.Collections.Generic;
using System.IO;
using UnityEditor;
using UnityEngine;

namespace GraphNode.Editor.Content
{
    /// <summary>
    /// Quy tắc nhập ảnh theo thư mục (chỉ Editor): thêm ảnh vào đúng thư mục là tự có đúng thiết lập, không ai sửa tay
    /// từng ảnh hay file .meta. <see cref="TextureRulesImporter"/> áp quy tắc khớp đầu tiên khi Unity nhập ảnh; thứ tự
    /// trong danh sách quan trọng, quy tắc hẹp đặt trước quy tắc rộng.
    /// </summary>
    [CreateAssetMenu(menuName = "GraphNode/Config/Texture Import Rules", fileName = "TextureImportRules")]
    public sealed class TextureImportRules : ScriptableObject
    {
        public const string DefaultPath = "Assets/Settings/TextureImportRules.asset";

        [Serializable]
        public sealed class Rule
        {
            [Tooltip("Tên gợi nhớ")]
            public string name;
            [Tooltip("Đường dẫn thư mục, kết thúc bằng /")]
            public string folder = "Assets/Art/Sprites/";
            [Tooltip("Chỉ áp cho file có tên bắt đầu bằng một trong các tiền tố này; để trống là mọi file")]
            public string[] namePrefixes = Array.Empty<string>();
            public float pixelsPerUnit = 100f;
            [Tooltip("Mipmap + lọc trilinear: hình bị thu nhỏ (máy nhỏ, Game view thu nhỏ) không nhấp nháy, răng cưa")]
            public bool mipmaps = true;
            public FilterMode filterMode = FilterMode.Trilinear;
            [Tooltip("Định dạng trên Android/iOS; Editor và PC giữ không nén")]
            public TextureImporterFormat mobileFormat = TextureImporterFormat.ASTC_6x6;
            [Tooltip("Lề trong suốt (px) đã thêm quanh ảnh; viền cắt 9 phần tự cộng thêm phần này")]
            public int paddingPx;
            [Tooltip("Viền cắt 9 phần (px, chưa tính lề) theo tên file")]
            public List<NamedBorder> borders = new List<NamedBorder>();

            public bool Matches(string assetPath)
            {
                if (string.IsNullOrEmpty(folder) || !assetPath.StartsWith(folder)) return false;
                if (namePrefixes == null || namePrefixes.Length == 0) return true;
                string file = Path.GetFileName(assetPath);
                foreach (var p in namePrefixes) if (!string.IsNullOrEmpty(p) && file.StartsWith(p)) return true;
                return false;
            }

            public Vector4 BorderFor(string assetPath)
            {
                string file = Path.GetFileNameWithoutExtension(assetPath);
                foreach (var b in borders)
                    if (b.file == file)
                    {
                        var v = b.border;
                        // lề trong suốt chỉ cộng cho ảnh đã được thêm lề, và chỉ vào cạnh có cắt
                        int pad = WantsPadding(assetPath) ? paddingPx : 0;
                        return new Vector4(v.x > 0 ? v.x + pad : 0, v.y > 0 ? v.y + pad : 0,
                            v.z > 0 ? v.z + pad : 0, v.w > 0 ? v.w + pad : 0);
                    }
                return Vector4.zero;
            }

            public bool WantsPadding(string assetPath)
            {
                if (paddingPx <= 0) return false;
                string file = Path.GetFileNameWithoutExtension(assetPath);
                foreach (var f in paddedFiles) if (f == file) return true;
                return false;
            }

            [Tooltip("File cần lề trong suốt (khung có thể bị xoay hay thu nhỏ: thẻ, nhãn, ô)")]
            public List<string> paddedFiles = new List<string>();
        }

        [Serializable]
        public sealed class NamedBorder
        {
            public string file;
            [Tooltip("Trái, dưới, phải, trên (px)")]
            public Vector4 border;
        }

        public List<Rule> rules = new List<Rule>();

        public Rule Find(string assetPath)
        {
            foreach (var r in rules) if (r.Matches(assetPath)) return r;
            return null;
        }

        public static TextureImportRules Load() => AssetDatabase.LoadAssetAtPath<TextureImportRules>(DefaultPath);
    }
}
