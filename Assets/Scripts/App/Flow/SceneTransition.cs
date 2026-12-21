using System;
using System.Threading;
using Cysharp.Threading.Tasks;
using GraphNode.Foundation.Services;
using GraphNode.UI.Common;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace GraphNode.App.Flow
{
    /// <summary>
    /// Đổi scene có lớp phủ: mờ lên, nạp scene với ưu tiên nạp nền cao, chờ một khung để scene mới dựng xong rồi mờ đi.
    /// Không có lớp phủ (test, AppRoot cũ) thì chỉ nạp scene. Home và Gameplay không biết tới lớp phủ.
    /// </summary>
    public sealed class SceneTransition : ISceneTransition
    {
        private readonly TransitionCover _cover;

        public SceneTransition(TransitionCover cover = null) => _cover = cover;

        public bool IsTransitioning { get; private set; }

        public async UniTask GoToAsync(string sceneId, CancellationToken ct)
        {
            // bấm nhanh hai lần không được nạp chồng hai scene
            if (IsTransitioning) throw new InvalidOperationException($"Scene transition already running, cannot go to {sceneId}");
            IsTransitioning = true;
            // mặc định Unity chỉ dành vài ms mỗi khung cho nạp nền; trong lúc chuyển cảnh màn hình đã bị phủ nên dồn hết cho nạp
            var priority = Application.backgroundLoadingPriority;
            Application.backgroundLoadingPriority = UnityEngine.ThreadPriority.High;
            bool covered = _cover != null, done = false;
            try
            {
                if (covered) await _cover.ShowAsync(ct);
                await SceneManager.LoadSceneAsync(sceneId).WithCancellation(ct);
                if (covered)
                {
                    // khung đầu của scene mới nặng (Start, dựng mesh, nạp font): giữ phủ qua khung đó
                    await UniTask.NextFrame(ct);
                    await _cover.HideAsync(ct);
                }
                done = true;
            }
            finally
            {
                if (!done && _cover != null) _cover.HideImmediate();
                Application.backgroundLoadingPriority = priority;
                IsTransitioning = false;
            }
        }
    }
}
