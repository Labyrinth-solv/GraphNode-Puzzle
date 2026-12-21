using Cysharp.Threading.Tasks;
using GraphNode.App.Scopes;
using GraphNode.Foundation.Logging;
using GraphNode.Foundation.Services;
using UnityEngine;
using GraphNode.Foundation.Validation;

namespace GraphNode.App.Bootstrap
{
    /// <summary>Điểm vào của scene Boot: dựng phạm vi App, nạp save rồi sang Home.</summary>
    public sealed class AppBootstrap : MonoBehaviour
    {
        [Tooltip("Tài nguyên phạm vi App (prefab AppRoot, âm thanh, bảng chuỗi)")]
        [SerializeField, Required] private AppAssets appAssets;

        private void Start() => RunAsync().Forget();

        private async UniTaskVoid RunAsync()
        {
            var app = AppScope.EnsureCreated(appAssets);
            // token của phạm vi App: Boot bị hủy khi đổi scene nhưng việc khởi động phải chạy tới hết
            var ct = app.LifetimeToken;
            await app.Save.LoadAsync(ct);
            Log.Info("[Boot] services ready, going Home");
            await app.Transition.GoToAsync(SceneIds.Home, ct);
        }
    }
}
