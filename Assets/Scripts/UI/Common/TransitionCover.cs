using System.Threading;
using Cysharp.Threading.Tasks;
using GraphNode.Foundation.Validation;
using UnityEngine;

namespace GraphNode.UI.Common
{
    /// <summary>
    /// Lớp phủ khi đổi scene: mờ dần lên màu nền, ba hạt cúc nảy lần lượt trong lúc nạp, rồi mờ dần đi. Che khung hình
    /// khựng lúc scene mới dựng (Awake/Start chạy trong một khung) và chặn chạm trong lúc chuyển. Nằm trong AppRoot
    /// nên sống suốt phiên; chạy theo thời gian không scale để không bị đồng hồ game tạm dừng.
    /// </summary>
    public sealed class TransitionCover : MonoBehaviour
    {
        [Tooltip("Nhóm phủ cả màn: alpha và chặn chạm.")]
        [SerializeField, Required] private CanvasGroup group;
        [Tooltip("Ba hạt nảy lần lượt cho biết game đang nạp.")]
        [SerializeField] private RectTransform[] dots;
        [Tooltip("Thời gian mờ lên trước khi nạp (giây).")]
        [SerializeField, Min(0f)] private float fadeInSeconds = 0.14f;
        [Tooltip("Thời gian mờ đi sau khi scene mới hiện (giây).")]
        [SerializeField, Min(0f)] private float fadeOutSeconds = 0.22f;
        [Tooltip("Chu kỳ nảy của mỗi hạt (giây).")]
        [SerializeField, Min(0.05f)] private float dotPeriod = 0.9f;
        [Tooltip("Độ cao nảy của hạt (đơn vị Canvas, 3 đơn vị = 1 pt).")]
        [SerializeField] private float dotLift = 24f;
        [Tooltip("Hạt chỉ hiện khi nạp lâu hơn mức này (giây), để chuyển nhanh không nhấp nháy.")]
        [SerializeField, Min(0f)] private float dotsDelay = 0.35f;

        private Vector2[] _dotHome;
        private int _visibleVersion;

        public bool IsVisible => group != null && group.blocksRaycasts;

        private void Awake()
        {
            if (dots != null)
            {
                _dotHome = new Vector2[dots.Length];
                for (int i = 0; i < dots.Length; i++) if (dots[i] != null) _dotHome[i] = dots[i].anchoredPosition;
            }
            SetAlpha(0f);
            group.blocksRaycasts = false;
            SetDots(false);
        }

        public async UniTask ShowAsync(CancellationToken ct)
        {
            int version = ++_visibleVersion;
            group.blocksRaycasts = true;
            await Fade(group.alpha, 1f, fadeInSeconds, ct);
            AnimateDotsAsync(version, destroyCancellationToken).Forget();
        }

        public async UniTask HideAsync(CancellationToken ct)
        {
            _visibleVersion++;
            SetDots(false);
            await Fade(group.alpha, 0f, fadeOutSeconds, ct);
            group.blocksRaycasts = false;
        }

        /// <summary>Tắt ngay, dùng khi lần chuyển cảnh bị hủy giữa chừng để không kẹt màn phủ chặn chạm.</summary>
        public void HideImmediate()
        {
            _visibleVersion++;
            SetDots(false);
            SetAlpha(0f);
            group.blocksRaycasts = false;
        }

        private async UniTask Fade(float from, float to, float seconds, CancellationToken ct)
        {
            if (seconds <= 0f) { SetAlpha(to); return; }
            for (float t = 0f; t < seconds; t += Time.unscaledDeltaTime)
            {
                SetAlpha(Mathf.Lerp(from, to, Mathf.SmoothStep(0f, 1f, t / seconds)));
                await UniTask.Yield(PlayerLoopTiming.Update, ct);
            }
            SetAlpha(to);
        }

        private async UniTaskVoid AnimateDotsAsync(int version, CancellationToken ct)
        {
            if (dots == null || dots.Length == 0) return;
            float start = Time.unscaledTime;
            while (version == _visibleVersion && !ct.IsCancellationRequested)
            {
                float elapsed = Time.unscaledTime - start;
                if (elapsed >= dotsDelay)
                {
                    SetDots(true);
                    for (int i = 0; i < dots.Length; i++)
                    {
                        if (dots[i] == null) continue;
                        // mỗi hạt lệch pha một phần ba chu kỳ, nảy nửa đầu chu kỳ rồi nằm yên
                        float phase = Mathf.Repeat((elapsed - dotsDelay) / dotPeriod - i / 3f, 1f);
                        float lift = phase < 0.5f ? Mathf.Sin(phase * 2f * Mathf.PI) * dotLift : 0f;
                        dots[i].anchoredPosition = _dotHome[i] + new Vector2(0f, lift);
                    }
                }
                if (await UniTask.Yield(PlayerLoopTiming.Update, ct).SuppressCancellationThrow()) return;
            }
        }

        private void SetDots(bool on)
        {
            if (dots == null) return;
            for (int i = 0; i < dots.Length; i++)
            {
                if (dots[i] == null) continue;
                dots[i].gameObject.SetActive(on);
                if (_dotHome != null) dots[i].anchoredPosition = _dotHome[i];
            }
        }

        private void SetAlpha(float alpha) => group.alpha = alpha;
    }
}
