using System;

namespace GraphNode.Foundation.Validation
{
    /// <summary>
    /// Đánh dấu trường tham chiếu kéo thả trong Inspector mà code chơi không có nhánh "thiếu cũng được". ReferenceValidator
    /// (Editor) báo mọi trường mang dấu này còn trống trong scene, prefab và ScriptableObject, trước Play Mode và trước build.
    /// Chỉ là dấu hiệu lúc dựng, không có tác dụng lúc chạy (nên dùng được cả trong runtime assembly, không cần UnityEditor).
    /// Trường tùy chọn (code đã xử lý null) thì không gắn.
    /// </summary>
    [AttributeUsage(AttributeTargets.Field, AllowMultiple = false, Inherited = true)]
    public sealed class RequiredAttribute : Attribute
    {
    }
}
