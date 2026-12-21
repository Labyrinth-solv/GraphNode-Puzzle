using System;
using UnityEngine;

namespace GraphNode.Data.Configs
{
    /// <summary>
    /// Số cảm giác lúc chơi: âm lượng nốt, mốc đổi màu thanh khớp, bước trượt phát tiếng. Trước đây ghi cứng trong
    /// PuzzleController, WinSequence và DragAudio; mặc định giữ đúng số cũ (bản web chính, đã được duyệt cảm giác). Nằm trong
    /// <see cref="GameplayBalanceConfig"/> để chỉnh cùng chỗ với các số cân bằng khác. Âm lượng là mức tuyệt đối như WebAudio.
    /// </summary>
    [Serializable]
    public sealed class PlayFeelTuning
    {
        [Header("Nốt điểm sáng đi qua node")]
        [Tooltip("Âm lượng nốt khi độ khớp ở mức thấp nhất")]
        [SerializeField] private float runnerNoteVolume = 0.045f;
        [Tooltip("Cộng thêm tới mức này khi độ khớp chạm ngưỡng thắng (khớp cao thì nốt to hơn)")]
        [SerializeField] private float runnerNoteMatchBoost = 0.045f;
        [Tooltip("Hệ số nhân âm lượng khi đang kéo (nhỏ lại để không lấn tiếng kéo)")]
        [SerializeField, Range(0f, 1f)] private float runnerNoteDragScale = 0.6f;

        [Header("Mốc đổi màu thanh khớp")]
        [Tooltip("Mốc thấp: màu thanh chuyển từ xa sang gần; lấy nhỏ hơn giữa giá trị này và (ngưỡng thắng − khoảng cách mốc)")]
        [SerializeField, Range(0f, 1f)] private float milestoneLowScore = 0.70f;
        [Tooltip("Khoảng cách mốc thấp tới ngưỡng thắng")]
        [SerializeField, Range(0f, 0.5f)] private float milestoneLowGap = 0.08f;
        [Tooltip("Mốc cao: lấy nhỏ hơn giữa giá trị này và ngưỡng thắng")]
        [SerializeField, Range(0f, 1f)] private float milestoneHighScore = 0.85f;
        [Tooltip("Âm lượng nốt mềm khi độ khớp vượt một mốc")]
        [SerializeField] private float milestoneNoteVolume = 0.055f;

        [Header("Chạm và thả")]
        [Tooltip("Âm lượng nốt khi nắm node, dây hay kim")]
        [SerializeField] private float grabNoteVolume = 0.08f;
        [Tooltip("Âm lượng nốt khi node lọt vào vùng hút của chốt")]
        [SerializeField] private float pinHoverVolume = 0.1f;
        [Tooltip("Âm lượng nốt khi node cắm vào chốt")]
        [SerializeField] private float pinSnapVolume = 0.1f;
        [Tooltip("Âm lượng thả dây so với clip \"drop\" (clip kết xuất ở 0,07, thả dây của bản web nhỏ hơn: 0,06)")]
        [SerializeField] private float dropEdgeVolumeScale = 0.06f / 0.07f;
        [Tooltip("Âm lượng clip gợi ý (hợp âm thắng nhỏ lại)")]
        [SerializeField] private float hintChordVolume = 0.6f;

        [Header("Kéo dây")]
        [Tooltip("Vị trí ngón tay trên dây (0–1) bị kẹp trong khoảng này để hiệu ứng gợn không sát hai đầu: cận dưới")]
        [SerializeField, Range(0f, 0.5f)] private float edgeSlideMinU = 0.14f;
        [Tooltip("Cận trên của vị trí ngón tay trên dây")]
        [SerializeField, Range(0.5f, 1f)] private float edgeSlideMaxU = 0.86f;
        [Tooltip("Trượt dọc dây quá mức này (theo tỉ lệ chiều dài dây) thì phát một nốt mềm")]
        [SerializeField] private float edgeSlideNoteStep = 0.095f;
        [Tooltip("Âm lượng nốt mềm khi trượt dọc dây")]
        [SerializeField] private float edgeSlideNoteVolume = 0.028f;
        [Tooltip("Dây kề node vừa cắm lệch đích dưới mức này thì tính là vừa khép khớp viền (bề rộng vải; web: 2,5%)")]
        [SerializeField] private float chainedSnapBend = 0.025f;

        [Header("Kéo kim màn gấp")]
        [Tooltip("Âm lượng nốt khi kim lọt vào vùng hút")]
        [SerializeField] private float needleMagnetVolume = 0.06f;
        [Tooltip("Kim dời quá mức này (bề rộng vải) thì phát tiếng tích nhỏ")]
        [SerializeField] private float needleTickStep = 0.025f;
        [Tooltip("Âm lượng tiếng tích của kim")]
        [SerializeField] private float needleTickVolume = 0.04f;

        [Header("Chuỗi thắng")]
        [Tooltip("Âm lượng nốt leo mỗi lần lưỡi kéo chạm một node trong cảnh cắt")]
        [SerializeField] private float risingNoteVolume = 0.07f;

        [Header("Tiếng ngân khi kéo")]
        [Tooltip("Số của tiếng ngân và sột soạt khi kéo")]
        [SerializeField] private DragAudioTuning dragAudio = new DragAudioTuning();

        public float RunnerNoteVolume => runnerNoteVolume;
        public float RunnerNoteMatchBoost => runnerNoteMatchBoost;
        public float RunnerNoteDragScale => runnerNoteDragScale;
        public float MilestoneNoteVolume => milestoneNoteVolume;
        public float GrabNoteVolume => grabNoteVolume;
        public float PinHoverVolume => pinHoverVolume;
        public float PinSnapVolume => pinSnapVolume;
        public float DropEdgeVolumeScale => dropEdgeVolumeScale;
        public float HintChordVolume => hintChordVolume;
        public float EdgeSlideMinU => edgeSlideMinU;
        public float EdgeSlideMaxU => edgeSlideMaxU;
        public float EdgeSlideNoteStep => edgeSlideNoteStep;
        public float EdgeSlideNoteVolume => edgeSlideNoteVolume;
        public float ChainedSnapBend => chainedSnapBend;
        public float NeedleMagnetVolume => needleMagnetVolume;
        public float NeedleTickStep => needleTickStep;
        public float NeedleTickVolume => needleTickVolume;
        public float RisingNoteVolume => risingNoteVolume;
        public DragAudioTuning DragAudio => dragAudio;

        /// <summary>Mốc thấp của thanh khớp theo ngưỡng thắng của màn (thanh và âm báo dùng chung một công thức).</summary>
        public float MilestoneLow(float winThreshold) => Mathf.Min(milestoneLowScore, winThreshold - milestoneLowGap);

        /// <summary>Mốc cao của thanh khớp theo ngưỡng thắng của màn.</summary>
        public float MilestoneHigh(float winThreshold) => Mathf.Min(milestoneHighScore, winThreshold);
    }

    /// <summary>
    /// Số của tiếng ngân và tiếng sột soạt khi kéo (DragAudio): độ nhạy theo nhịp tay, hằng số thời gian làm mượt, âm lượng
    /// và tần số cắt thấp. Mặc định là số cũ ghi cứng trong DragAudio.
    /// </summary>
    [Serializable]
    public sealed class DragAudioTuning
    {
        [Tooltip("Tốc độ ngón tay (pt mỗi giây) coi là chuyển động tối đa")]
        [SerializeField] private float fullMotionSpeedPt = 700f;
        [Tooltip("Tốc độ bám theo chuyển động của tay (lần mỗi giây)")]
        [SerializeField] private float motionFollowRate = 10f;
        [Tooltip("Hằng số thời gian tắt dần tiếng ngân khi thả tay (giây)")]
        [SerializeField] private float humReleaseSeconds = 0.06f;
        [Tooltip("Hằng số thời gian tắt dần tiếng sột soạt khi thả tay (giây)")]
        [SerializeField] private float rustleReleaseSeconds = 0.04f;
        [Tooltip("Hằng số thời gian lên âm lượng khi đang kéo (giây)")]
        [SerializeField] private float activeSeconds = 0.05f;
        [Tooltip("Tần số cắt thấp (Hz) khi thanh khớp trống")]
        [SerializeField] private float cutoffBaseHz = 350f;
        [Tooltip("Tần số cắt cộng thêm (Hz) khi thanh khớp đầy")]
        [SerializeField] private float cutoffTensionRangeHz = 1300f;
        [Tooltip("Hằng số thời gian làm mượt tần số cắt (giây)")]
        [SerializeField] private float cutoffSeconds = 0.05f;
        [Tooltip("Âm lượng tiếng ngân khi tay đứng yên")]
        [SerializeField] private float humBaseVolume = 0.005f;
        [Tooltip("Âm lượng tiếng ngân cộng thêm khi tay chuyển động tối đa")]
        [SerializeField] private float humMotionVolume = 0.035f;
        [Tooltip("Âm lượng tiếng sột soạt khi tay đứng yên")]
        [SerializeField] private float rustleBaseVolume = 0.0001f;
        [Tooltip("Âm lượng tiếng sột soạt cộng thêm khi tay chuyển động tối đa")]
        [SerializeField] private float rustleMotionVolume = 0.016f;
        [Tooltip("Tiếng sột soạt nhỏ đi tới mức này khi dây căng hết (0 là không nhỏ đi)")]
        [SerializeField, Range(0f, 1f)] private float rustleTensionDamp = 0.5f;
        [Tooltip("Dưới âm lượng này thì tắt hẳn khi đã thả tay")]
        [SerializeField] private float silenceVolume = 2e-4f;

        public float FullMotionSpeedPt => fullMotionSpeedPt;
        public float MotionFollowRate => motionFollowRate;
        public float HumReleaseSeconds => humReleaseSeconds;
        public float RustleReleaseSeconds => rustleReleaseSeconds;
        public float ActiveSeconds => activeSeconds;
        public float CutoffBaseHz => cutoffBaseHz;
        public float CutoffTensionRangeHz => cutoffTensionRangeHz;
        public float CutoffSeconds => cutoffSeconds;
        public float HumBaseVolume => humBaseVolume;
        public float HumMotionVolume => humMotionVolume;
        public float RustleBaseVolume => rustleBaseVolume;
        public float RustleMotionVolume => rustleMotionVolume;
        public float RustleTensionDamp => rustleTensionDamp;
        public float SilenceVolume => silenceVolume;
    }
}
