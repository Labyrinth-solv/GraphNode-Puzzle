using System;
using System.Threading;
using Cysharp.Threading.Tasks;
using GraphNode.Foundation.Validation;
using UnityEngine;
using UnityEngine.UI;

namespace GraphNode.UI.Popups
{
    /// <summary>
    /// Khung chung của popup đặt sẵn trong prefab: nền mờ chặn chạm (bấm ra ngoài là đóng), thẻ nảy nhẹ khi mở. Chạy theo
    /// thời gian thật nên vẫn động khi đồng hồ game tạm dừng.
    /// </summary>
    public abstract class PopupView : MonoBehaviour
    {
        [Header("Khung popup")]
        [Tooltip("Nhóm alpha của cả popup (nền mờ và thẻ)")]
        [SerializeField, Required] private CanvasGroup group;
        [Tooltip("Nền mờ phủ cả màn hình; bấm vào là đóng")]
        [SerializeField, Required] private Button backdrop;
        [Tooltip("Thẻ nội dung, nảy từ nhỏ tới cỡ thật khi mở")]
        [SerializeField, Required] private RectTransform card;
        [Tooltip("Thời gian mở (giây)")]
        [SerializeField, Min(0f)] private float openSeconds = 0.22f;
        [Tooltip("Thời gian đóng (giây)")]
        [SerializeField, Min(0f)] private float closeSeconds = 0.12f;
        [Tooltip("Tỉ lệ của thẻ lúc bắt đầu mở")]
        [SerializeField, Range(0.5f, 1f)] private float startScale = 0.86f;
        [Tooltip("Độ vượt của nhịp nảy (0 là không nảy)")]
        [SerializeField, Range(0f, 3f)] private float overshoot = 1.6f;

        private CancellationTokenSource _anim;

        public bool IsOpen { get; private set; }

        /// <summary>Bấm nền mờ ngoài thẻ.</summary>
        public event Action BackdropClicked;

        protected virtual void Awake()
        {
            // prefab lưu popup ở trạng thái ẩn; Awake chạy lần đầu Show nên không được tự ẩn ở đây
            if (backdrop != null) backdrop.onClick.AddListener(() => BackdropClicked?.Invoke());
        }

        protected virtual void OnDestroy() => Cancel();

        public void Show()
        {
            IsOpen = true;
            gameObject.SetActive(true);
            group.interactable = group.blocksRaycasts = true;
            Animate(0f, 1f, openSeconds, true).Forget();
        }

        public void Hide()
        {
            if (!IsOpen) return;
            IsOpen = false;
            group.interactable = false;
            Animate(group.alpha, 0f, closeSeconds, false).Forget();
        }

        public void HideImmediate()
        {
            Cancel();
            IsOpen = false;
            if (group != null) { group.alpha = 0f; group.interactable = group.blocksRaycasts = false; }
            gameObject.SetActive(false);
        }

        private async UniTaskVoid Animate(float from, float to, float seconds, bool opening)
        {
            Cancel();
            _anim = CancellationTokenSource.CreateLinkedTokenSource(destroyCancellationToken);
            var token = _anim.Token;
            float t = 0f;
            while (t < seconds)
            {
                float k = seconds > 0f ? t / seconds : 1f;
                Apply(Mathf.Lerp(from, to, k), opening ? EaseOutBack(k) : 1f - k * 0.04f);
                if (await UniTask.Yield(PlayerLoopTiming.Update, token).SuppressCancellationThrow()) return;
                t += Time.unscaledDeltaTime;
            }
            Apply(to, 1f);
            if (!opening)
            {
                group.blocksRaycasts = false;
                gameObject.SetActive(false);
            }
        }

        private void Apply(float alpha, float scaleK)
        {
            group.alpha = alpha;
            if (card != null) card.localScale = Vector3.one * Mathf.LerpUnclamped(startScale, 1f, scaleK);
        }

        private float EaseOutBack(float k)
        {
            float c = overshoot, x = k - 1f;
            return 1f + (c + 1f) * x * x * x + c * x * x;
        }

        private void Cancel()
        {
            if (_anim == null) return;
            _anim.Cancel();
            _anim.Dispose();
            _anim = null;
        }
    }
}
