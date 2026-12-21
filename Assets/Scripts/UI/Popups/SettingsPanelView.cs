using System;
using GraphNode.Foundation.Services;
using GraphNode.Foundation.Validation;
using GraphNode.UI.Common;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace GraphNode.UI.Popups
{
    /// <summary>
    /// View panel Cài đặt: ba công tắc Nhạc, Âm thanh, Rung và hai nút Chơi lại, Về nhà. Chỉ hiển thị và phát sự kiện;
    /// <see cref="SettingsPresenter"/> nối với cài đặt người chơi và luồng màn.
    /// </summary>
    public sealed class SettingsPanelView : PopupView
    {
        [Header("Công tắc")]
        [Tooltip("Công tắc Nhạc")]
        [SerializeField, Required] private ToggleIconButton music;
        [Tooltip("Công tắc Âm thanh")]
        [SerializeField, Required] private ToggleIconButton sound;
        [Tooltip("Công tắc Rung")]
        [SerializeField, Required] private ToggleIconButton vibration;

        [Header("Nút")]
        [Tooltip("Nút X đóng panel")]
        [SerializeField, Required] private Button close;
        [Tooltip("Nút Chơi lại màn hiện tại")]
        [SerializeField, Required] private Button retry;
        [Tooltip("Nút Về nhà")]
        [SerializeField, Required] private Button home;

        [Header("Chữ (khóa trong bảng chuỗi)")]
        [Tooltip("Tiêu đề panel")]
        [SerializeField, Required] private TMP_Text title;
        [Tooltip("Khóa chuỗi tiêu đề")]
        [SerializeField] private string titleKey = "settings.title";
        [Tooltip("Nhãn nút Chơi lại")]
        [SerializeField, Required] private TMP_Text retryLabel;
        [Tooltip("Khóa chuỗi nút Chơi lại")]
        [SerializeField] private string retryKey = "settings.retry";
        [Tooltip("Nhãn nút Về nhà")]
        [SerializeField, Required] private TMP_Text homeLabel;
        [Tooltip("Khóa chuỗi nút Về nhà")]
        [SerializeField] private string homeKey = "settings.home";

        [Header("Tiếng bấm")]
        [Tooltip("Âm sắc nốt khi bấm nút trong panel")]
        [SerializeField] private string clickTimbre = "note_pop";
        [Tooltip("Bậc ngũ cung của nốt bấm (bản web: 2)")]
        [SerializeField] private int clickStep = 2;
        [Tooltip("Âm lượng nốt bấm (bản web: 0,05)")]
        [SerializeField, Range(0f, 1f)] private float clickVolume = 0.05f;

        public string ClickTimbre => clickTimbre;
        public int ClickStep => clickStep;
        public float ClickVolume => clickVolume;

        public event Action MusicClicked;
        public event Action SoundClicked;
        public event Action VibrationClicked;
        public event Action CloseClicked;
        public event Action RetryClicked;
        public event Action HomeClicked;

        protected override void Awake()
        {
            base.Awake();
            music.Clicked += () => MusicClicked?.Invoke();
            sound.Clicked += () => SoundClicked?.Invoke();
            vibration.Clicked += () => VibrationClicked?.Invoke();
            close.onClick.AddListener(() => CloseClicked?.Invoke());
            retry.onClick.AddListener(() => RetryClicked?.Invoke());
            home.onClick.AddListener(() => HomeClicked?.Invoke());
            BackdropClicked += () => CloseClicked?.Invoke();
        }

        public void SetTexts(ILocalizer localizer)
        {
            if (localizer == null) return;
            title.text = localizer.Get(titleKey);
            retryLabel.text = localizer.Get(retryKey);
            homeLabel.text = localizer.Get(homeKey);
        }

        public void SetStates(bool musicOn, bool soundOn, bool vibrationOn)
        {
            music.SetOn(musicOn);
            sound.SetOn(soundOn);
            vibration.SetOn(vibrationOn);
        }

        /// <summary>Ẩn nút không có đích (ví dụ màn ghép thành phẩm không có Chơi lại).</summary>
        public void SetActions(bool showRetry, bool showHome)
        {
            retry.gameObject.SetActive(showRetry);
            home.gameObject.SetActive(showHome);
        }
    }
}
