using System;
using System.Threading;
using Cysharp.Threading.Tasks;
using GraphNode.Foundation.Contracts;
using GraphNode.Foundation.Services;

namespace GraphNode.App.Flow
{
    /// <summary>Luồng Home → Gameplay → Home (tài liệu kiến trúc mục 5.1).</summary>
    public sealed class GameFlow : IGameFlow
    {
        private readonly ISceneTransition _transition;

        public LevelRequest CurrentRequest { get; private set; }
        public string PendingProduct { get; private set; }

        /// <summary>
        /// Scene Gameplay đang mở đăng ký hàm này: màn kế dựng ngay trong scene (bỏ thời gian nạp scene và dựng lại cả
        /// camera, HUD, bàn chơi). Trả false thì nạp scene như thường.
        /// </summary>
        public Func<LevelRequest, bool> InPlaceLevelLoader { get; set; }

        public GameFlow(ISceneTransition transition)
        {
            _transition = transition ?? throw new ArgumentNullException(nameof(transition));
        }

        public UniTask StartLevelAsync(LevelRequest request, CancellationToken ct)
        {
            CurrentRequest = request ?? throw new ArgumentNullException(nameof(request));
            PendingProduct = null;
            if (InPlaceLevelLoader != null && InPlaceLevelLoader(request)) return UniTask.CompletedTask;
            return _transition.GoToAsync(SceneIds.Gameplay, ct);
        }

        public UniTask ReturnHomeAsync(CancellationToken ct)
        {
            CurrentRequest = null;
            PendingProduct = null;
            return _transition.GoToAsync(SceneIds.Home, ct);
        }

        public UniTask SewProductAsync(string productId, CancellationToken ct)
        {
            CurrentRequest = null;
            PendingProduct = productId ?? throw new ArgumentNullException(nameof(productId));
            return _transition.GoToAsync(SceneIds.Home, ct);
        }
    }
}
