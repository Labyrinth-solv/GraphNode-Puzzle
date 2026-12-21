using GraphNode.Services.Audio;
using UnityEngine;

namespace GraphNode.App.Scopes
{
    /// <summary>
    /// Gốc của prefab AppRoot: giữ vòng đời phạm vi App trên một đối tượng không bị hủy khi đổi scene, kèm AudioListener
    /// duy nhất và các nguồn âm dựng sẵn. Phạm vi App sinh ra từ prefab này, không tự dựng đối tượng lúc chạy.
    /// </summary>
    [DisallowMultipleComponent]
    public sealed class AppScopeHost : MonoBehaviour
    {
        [Tooltip("Pool giọng và âm lặp dựng sẵn; để trống thì âm thanh im.")]
        [SerializeField] private AudioRig audioRig;

        [Tooltip("Lớp phủ khi đổi scene; để trống thì đổi scene không phủ.")]
        [SerializeField] private GraphNode.UI.Common.TransitionCover transitionCover;

        public AudioRig AudioRig => audioRig;
        public GraphNode.UI.Common.TransitionCover TransitionCover => transitionCover;

        private void OnApplicationPause(bool paused)
        {
            if (paused) AppScope.Current?.FlushNow();
        }

        private void OnApplicationQuit() => AppScope.Current?.FlushNow();

        private void OnDestroy() => AppScope.Release(this);
    }
}
