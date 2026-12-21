using GraphNode.Data.Definitions;
using GraphNode.Services.Audio;
using GraphNode.Services.Localization;
using UnityEngine;
using GraphNode.Foundation.Validation;

namespace GraphNode.App.Bootstrap
{
    /// <summary>
    /// Tài nguyên của phạm vi App (clip âm thanh, bảng chuỗi) gom một asset; Boot, Home và Gameplay cùng trỏ tới, scene nào
    /// dựng phạm vi App trước thì dùng (bấm Play thẳng từ Home hay Gameplay trong Editor vẫn đủ dịch vụ).
    /// </summary>
    [CreateAssetMenu(menuName = "GraphNode/App Assets", fileName = "AppAssets")]
    public sealed class AppAssets : ScriptableObject
    {
        [Tooltip("Prefab gốc của phạm vi App (AudioListener, nguồn âm dựng sẵn); sinh một lần, sống suốt phiên.")]
        [SerializeField, Required] private Scopes.AppScopeHost appRoot;
        [Tooltip("Danh sách clip âm thanh theo id; để trống thì game chạy không tiếng")]
        [SerializeField] private AudioLibrary audioLibrary;
        [Tooltip("Bảng chuỗi hiển thị; để trống thì chữ hiện khóa chuỗi")]
        [SerializeField] private StringTable strings;

        [Tooltip("Danh sách level theo thứ tự chương, để tính tiến trình và màn chơi tiếp")]
        [SerializeField, Required] private LevelCatalog levels;
        [Tooltip("Giữ ảnh mọi sản phẩm trong bộ nhớ suốt phiên (nạp một lần lúc khởi động), để mở màn ghép không phải nạp lại ảnh.")]
        [SerializeField, Required] private ProductCatalog products;

        public Scopes.AppScopeHost AppRoot => appRoot;
        public LevelCatalog Levels => levels;
        public ProductCatalog Products => products;
        public AudioLibrary AudioLibrary => audioLibrary;
        public StringTable Strings => strings;
    }
}
