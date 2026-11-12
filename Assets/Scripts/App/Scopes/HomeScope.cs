using Cysharp.Threading.Tasks;
using GraphNode.Data.Definitions;
using GraphNode.Foundation.Contracts;
using GraphNode.Foundation.Logging;
using GraphNode.Meta.Sewing;
using UnityEngine;

namespace GraphNode.App.Scopes
{
    /// <summary>
    /// Lớp nối của scene Home. Chưa có tiệm may hay giao diện (giao diện do người dùng làm); Meta nối vào ở M4.
    /// Bản thử M2: Home tự vào một màn để chơi được trên máy khi chưa có nút bấm.
    /// </summary>
    public sealed class HomeScope : MonoBehaviour
    {
        [Tooltip("Bản thử M2: tự vào màn này khi tới Home (để trống thì không tự vào). Bỏ khi Home có giao diện.")]
        [SerializeField] private string devAutoStartLevel = "";
        [Tooltip("Dùng khi bấm Play thẳng từ Home trong Editor (phạm vi App chưa có)")]
        [SerializeField] private Bootstrap.AppAssets appAssets;
        [Header("Tiệm may: ghép sản phẩm đủ mảnh")]
        [SerializeField] private SewingScreen sewing;
        [SerializeField] private ProductCatalog products;
        [SerializeField] private LevelCatalog levels;
        [Tooltip("Bấm Play thẳng từ Home trong Editor: mở màn ghép của sản phẩm này (để trống thì không)")]
        [SerializeField] private string editorSewProduct = "";

        /// <summary>Test luồng scene tắt việc tự vào màn để tự điều khiển.</summary>
        public static bool SuppressDevAutoStart { get; set; }

        private AppScope _app;

        private void Awake()
        {
            _app = AppScope.EnsureCreated(appAssets);
        }

        private void Start()
        {
            string pending = _app.Flow.PendingProduct;
            if (string.IsNullOrEmpty(pending) && !SuppressDevAutoStart) pending = editorSewProduct;
            if (!string.IsNullOrEmpty(pending) && TrySew(pending)) return;
            if (sewing != null) sewing.gameObject.SetActive(false);
            if (!SuppressDevAutoStart && !string.IsNullOrEmpty(devAutoStartLevel)) StartLevelAsync(devAutoStartLevel).Forget();
        }

        /// <summary>Mở màn ghép của sản phẩm; xong thì vào mảnh đầu của sản phẩm sau theo thứ tự catalog (chưa có Meta).</summary>
        public bool TrySew(string productId)
        {
            if (sewing == null || products == null || !products.TryGet(productId, out var product) || product.Pieces.Count == 0)
            {
                Log.Warn($"[Home] cannot sew product '{productId}'");
                return false;
            }
            sewing.gameObject.SetActive(true);
            string last = product.Pieces[product.Pieces.Count - 1].levelId;
            sewing.Begin(product, _app.Audio, _app.Localizer, () =>
            {
                string next = levels != null ? levels.NextLevelId(last) : null;
                if (!string.IsNullOrEmpty(next)) StartLevelAsync(next).Forget();
            });
            return true;
        }

        /// <summary>Vào một màn (Meta gọi ở M4; test và công cụ thử gọi bây giờ).</summary>
        public UniTask StartLevelAsync(string levelId)
        {
            // Đổi scene chạy theo token của phạm vi App, không theo token của Home: chính lần đổi scene hủy Home,
            // dùng token của Home sẽ tự hủy tác vụ giữa chừng dù scene mới đã nạp xong.
            return _app.Flow.StartLevelAsync(new LevelRequest(levelId), _app.LifetimeToken);
        }
    }
}
