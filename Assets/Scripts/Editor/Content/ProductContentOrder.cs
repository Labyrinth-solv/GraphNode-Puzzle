using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using Newtonsoft.Json.Linq;

namespace GraphNode.Editor.Content
{
    /// <summary>
    /// Thứ tự chương và nguồn của từng sản phẩm (Content/Products/chapter-order.json, sinh bởi
    /// Tools/ProductsV1/export-unity.js). Mọi bước nhập nội dung và art màn may chỉ lấy sản phẩm có ở đây, để sản phẩm
    /// đã thay không quay lại khi chạy lại tool cũ.
    /// </summary>
    public static class ProductContentOrder
    {
        public const string OrderPath = "Assets/Content/Products/chapter-order.json";
        public const string WebV2 = "Prototype/web-v2";
        public const string ProductsV1 = "Prototype/products-v1";
        public const string ProductsHellV1 = "Prototype/products-hell-v1";

        public readonly struct Entry
        {
            public readonly string ChapterId, ProductId, Source;
            public Entry(string chapter, string product, string source) { ChapterId = chapter; ProductId = product; Source = source; }
        }

        public static bool Exists => File.Exists(OrderPath);

        public static IReadOnlyList<Entry> Load()
        {
            if (!Exists) throw new InvalidOperationException($"{OrderPath} not found; run node Tools/ProductsV1/export-unity.js first");
            return ((JArray)JObject.Parse(File.ReadAllText(OrderPath))["chapters"])
                .Select(c => new Entry((string)c["chapterId"], (string)c["productId"], (string)c["source"])).ToList();
        }

        public static IReadOnlyList<string> Retired()
        {
            if (!Exists) return Array.Empty<string>();
            return ((JArray)JObject.Parse(File.ReadAllText(OrderPath))["retired"])?.Select(t => (string)t).ToList() ?? new List<string>();
        }

        public static IEnumerable<string> ProductIds() => Load().Select(e => e.ProductId);

        /// <summary>
        /// Tier và ngưỡng ghi đè theo mảnh (TIER_OVERRIDES trong Tools/ProductsV1/chapters.js): phân bổ độ khó bộ 1.0 mà không
        /// sửa nguồn đã duyệt. Áp cho cả mảnh web-v2 (Kem), vì exporter web-v2 không được chạy lại trên nguồn đã đổi.
        /// </summary>
        public static IReadOnlyDictionary<string, (string difficulty, double winThreshold)> TierOverrides()
        {
            var map = new Dictionary<string, (string, double)>();
            if (!Exists) return map;
            if (JObject.Parse(File.ReadAllText(OrderPath))["tierOverrides"] is JArray list)
                foreach (var o in list) map[(string)o["levelId"]] = ((string)o["difficulty"], (double)o["winThreshold"]);
            return map;
        }

        /// <summary>Sản phẩm của một nguồn, theo thứ tự chương.</summary>
        public static HashSet<string> From(string source) => new HashSet<string>(Load().Where(e => e.Source == source).Select(e => e.ProductId));
    }
}
