using System;
using System.Collections.Generic;
using UnityEngine;

namespace GraphNode.Data.Definitions
{
    /// <summary>Danh sách sản phẩm đưa vào build (không dùng Resources); lớp nối của App giữ tham chiếu.</summary>
    [CreateAssetMenu(menuName = "GraphNode/Product Catalog", fileName = "ProductCatalog")]
    public sealed class ProductCatalog : ScriptableObject
    {
        [Tooltip("Các sản phẩm có thể ghép, tra theo id")]
        [SerializeField] private List<ProductDefinition> products = new List<ProductDefinition>();

        public IReadOnlyList<ProductDefinition> Products => products;

        public bool TryGet(string productId, out ProductDefinition product)
        {
            product = products.Find(p => p != null && string.Equals(p.Id, productId, StringComparison.Ordinal));
            return product != null;
        }
    }
}
