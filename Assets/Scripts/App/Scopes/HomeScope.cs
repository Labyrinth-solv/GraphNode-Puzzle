using Cysharp.Threading.Tasks;
using GraphNode.Data.Definitions;
using GraphNode.Foundation.Contracts;
using GraphNode.Foundation.Logging;
using GraphNode.Foundation.Services;
using GraphNode.Meta.Sewing;
using UnityEngine;

namespace GraphNode.App.Scopes
{
    /// <summary>
    /// Lớp nối của scene Home. Chưa có giao diện Home: tới Home thì mở màn ghép nếu có sản phẩm chờ, không thì vào thẳng
    /// màn chơi tiếp theo tiến trình đã lưu (<see cref="IProgression.ResumeLevelId"/>).
    /// </summary>
    public sealed class HomeScope : MonoBehaviour
    {
        [Tooltip("Dùng khi bấm Play thẳng từ Home trong Editor (phạm vi App chưa có)")]
        [SerializeField] private Bootstrap.AppAssets appAssets;
        [Header("Tiệm may: ghép sản phẩm đủ mảnh")]
        [Tooltip("Màn ghép thành phẩm ở tiệm may; thiếu thì Home không mở màn ghép")]
        [SerializeField] private SewingScreen sewing;
        [Tooltip("Danh sách sản phẩm để ghép")]
        [SerializeField] private ProductCatalog products;
        [Tooltip("Danh sách level, để biết màn kế sau khi ghép xong")]
        [SerializeField] private LevelCatalog levels;
        [Tooltip("Bấm Play thẳng từ Home trong Editor: mở màn ghép của sản phẩm này (để trống thì không)")]
        [SerializeField] private string editorSewProduct = "";

        /// <summary>Test luồng scene tắt việc tự vào màn chơi tiếp để tự điều khiển.</summary>
        public static bool SuppressAutoResume { get; set; }

        private AppScope _app;

        private void Awake()
        {
            _app = AppScope.EnsureCreated(appAssets);
        }

        // vòng lặp chính của scene Home: một chỗ gọi Tick theo đồng hồ game, không để màn con tự chạy Update
        private void Update()
        {
            if (_app != null && sewing != null && sewing.isActiveAndEnabled) sewing.Tick(_app.Clock.DeltaTime);
        }

        private void Start()
        {
            string pending = _app.Flow.PendingProduct;
            if (string.IsNullOrEmpty(pending) && !SuppressAutoResume) pending = editorSewProduct;
            if (!string.IsNullOrEmpty(pending) && TrySew(pending)) return;
            if (sewing != null) sewing.gameObject.SetActive(false);
            if (SuppressAutoResume) return;
            string resume = _app.Progression.ResumeLevelId;
            if (!string.IsNullOrEmpty(resume)) StartLevelAsync(resume).Forget();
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
            }, _app.Haptics);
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
