using GraphNode.Core.Pins;
using GraphNode.Core.Runner;
using GraphNode.Core.Scoring;
using GraphNode.Core.Session;
using UnityEngine;
using GraphNode.Foundation.Validation;

namespace GraphNode.Data.Configs
{
    /// <summary>
    /// Thông số cân bằng của phần chơi, theo bề rộng khung vải (đặc tả mục Cấu hình cân bằng). Giá trị mặc định là số của
    /// bản web chính, số tạm, chỉnh lại sau khi thử trên máy thật. Lõi nhận số qua <see cref="ToPuzzleConfig"/>.
    /// </summary>
    [CreateAssetMenu(menuName = "GraphNode/Config/Gameplay Balance", fileName = "GameplayBalanceConfig")]
    public sealed class GameplayBalanceConfig : ScriptableObject
    {
        [Header("Bộ luật web-v2")]
        [Tooltip("Số cân bằng theo mức độ khó của bộ luật web-v2; level web-v2 cần có, thiếu thì báo lỗi lúc dựng màn")]
        [SerializeField, Required] private WebV2BalanceConfig webV2;

        public PuzzleConfig ToPuzzleConfig(GraphNode.Core.Levels.LevelModel level)
        {
            var config = ToPuzzleConfig();
            if (level.Ruleset != GraphNode.Core.Levels.LevelRuleset.WebV2) return config;
            if (webV2 == null) throw new System.InvalidOperationException("Import Web V2 Content to assign WebV2BalanceConfig");
            webV2.Apply(config, level.Difficulty);
            return config;
        }

        [Header("Phạt độ uốn")]
        [Tooltip("Phạt tối đa trừ vào độ khớp khi mọi cạnh phải uốn đều sai hết")]
        [SerializeField] private float bendPenaltyWeight = 0.18f;
        [Tooltip("Cạnh ngắn hơn mức này (bề rộng vải) không bị phạt độ uốn")]
        [SerializeField] private float bendPenaltyMinSpan = 0.04f;
        [Tooltip("Độ lệch uốn tính phạt tối đa (bội của độ uốn giới hạn)")]
        [SerializeField] private float bendPenaltyErrorCap = 1.2f;
        [Tooltip("Dây tự do nếu lệch đích dưới mức này thì không phạt")]
        [SerializeField] private float bendPenaltyAutoFreeThreshold = 0.015f;

        [Header("Chốt")]
        [Tooltip("Bán kính coi node là đã cắm vào chốt")]
        [SerializeField] private float pinOnRadius = 0.046f;
        [Tooltip("Bán kính vùng hút của chốt (bề rộng vải)")]
        [SerializeField] private float pinMagnetRadius = 0.048f;
        [Tooltip("Lực hút của chốt (0 là không hút, 1 là kéo thẳng vào chốt)")]
        [SerializeField, Range(0f, 1f)] private float pinMagnetPull = 0.5f;
        [Tooltip("Dung sai ghim trên mép gấp (bề rộng vải)")]
        [SerializeField] private float pinFoldLineTolerance = 0.025f;
        [Tooltip("Đã vào vùng hút thì phải ra xa hơn mức này mới thoát; nhỏ hơn bán kính hút là tắt")]
        [SerializeField] private float pinMagnetExitRadius = 0.048f;
        [Tooltip("Thả tay cách chốt trống dưới mức này thì node cắm hẳn vào chốt")]
        [SerializeField] private float pinReleaseSnapRadius = 0.048f;
        [Tooltip("Lực hút theo đường cong mềm (dính rõ ở gần chốt) thay cho đường thẳng")]
        [SerializeField] private bool pinSoftPull;

        [Header("Uốn dây")]
        [Tooltip("Độ uốn tối đa của một dây (bề rộng vải, hai phía)")]
        [SerializeField] private float bendLimit = 0.35f;
        [Tooltip("Bán kính vùng hút độ uốn về độ uốn mẫu")]
        [SerializeField] private float bendMagnetRadius = 0.035f;
        [Tooltip("Lực hút độ uốn về đích (0–1)")]
        [SerializeField, Range(0f, 1f)] private float bendMagnetPull = 0.5f;
        [Tooltip("Dây lệch thẳng dưới mức này thì bật về thẳng")]
        [SerializeField] private float bendSnapStraight = 0.018f;
        [Tooltip("Như trên, áp cho dây có đích thẳng")]
        [SerializeField] private float bendSnapStraightAtStraightTarget = 0.022f;
        [Tooltip("Đã vào vùng hút độ uốn thì phải lệch đích hơn mức này mới thoát")]
        [SerializeField] private float bendMagnetExitRadius = 0.035f;
        [Tooltip("Thả tay khi độ uốn lệch đích dưới mức này thì dây bật hẳn về độ uốn mẫu")]
        [SerializeField] private float bendReleaseSnapRadius = 0.035f;
        [Tooltip("Lực hút độ uốn theo đường cong mềm thay cho đường thẳng")]
        [SerializeField] private bool bendSoftPull;
        [Tooltip("Dây bắt đầu kéo đã lệch đích từ mức này thì thả vào đích tính là khớp viền")]
        [SerializeField] private float edgeWasOff = 0.012f;

        [Header("Giữ trạng thái sẵn sàng thắng")]
        [Tooltip("Phải sẵn sàng liền ít nhất ngần này giây mới được giữ")]
        [SerializeField] private float readyLatchMinHoldSeconds;
        [Tooltip("Vừa mất sẵn sàng trong ngần này giây trước lúc thả thì thả vẫn thắng; 0 là tắt")]
        [SerializeField] private float readyLatchGraceSeconds;

        [Header("Kim màn gấp")]
        [Tooltip("Vị trí kim gấp xa nhất về phía đầu vải (bề rộng vải)")]
        [SerializeField] private float needleMin = 0.25f;
        [Tooltip("Vị trí kim gấp xa nhất về phía cuối vải (bề rộng vải)")]
        [SerializeField] private float needleMax = 0.5f;
        [Tooltip("Bán kính vùng hút của kim về trục gấp")]
        [SerializeField] private float needleMagnetRadius = 0.025f;
        [Tooltip("Lực hút của kim về trục gấp (0–1)")]
        [SerializeField, Range(0f, 1f)] private float needleMagnetPull = 0.6f;

        [Header("Khung vải")]
        [Tooltip("Lề của khung vải, node không đi ra ngoài (bề rộng vải)")]
        [SerializeField] private float fabricMargin = 0.04f;
        [Tooltip("Mép ngoài tối đa của khung vải mà node được tới (bề rộng vải)")]
        [SerializeField] private float fabricEdge = 0.98f;

        [Header("Điểm sáng và cảnh cắt")]
        [Tooltip("Bề rộng vải mỗi giây")]
        [SerializeField] private float runnerSpeed = 0.68f;
        [Tooltip("Cảnh cắt nhắm kéo dài ngần này giây")]
        [SerializeField] private float cutTargetSeconds = 1.5f;
        [Tooltip("Kéo chạy nhanh hơn tốc độ thường ít nhất bấy nhiêu lần (viền ngắn)")]
        [SerializeField] private float cutMinMultiplier = 1.6f;
        [Tooltip("Kéo chạy nhanh hơn tốc độ thường nhiều nhất bấy nhiêu lần (viền dài)")]
        [SerializeField] private float cutMaxMultiplier = 2.5f;

        [Header("Chuỗi thắng")]
        [Tooltip("Snap: mọi node đi cùng tốc độ này (bề rộng vải mỗi giây), xa quá thì cả nhóm nhanh lên")]
        [SerializeField] private float snapSpeed = 0.4f;
        [Tooltip("Snap ngắn nhất (giây)")]
        [SerializeField] private float snapMinSeconds = 0.2f;
        [Tooltip("Snap dài nhất (giây)")]
        [SerializeField] private float snapMaxSeconds = 0.5f;
        [Tooltip("Snap kéo dài ít nhất ngần này để thấy chớp sáng thắng")]
        [SerializeField] private float snapHoldSeconds = 0.48f;
        [Tooltip("Node mờ còn bao nhiêu và thu nhỏ còn bao nhiêu khi vào cảnh cắt")]
        [SerializeField, Range(0f, 1f)] private float cutNodeAlpha = 0.35f;
        [Tooltip("Node thu nhỏ còn bao nhiêu khi vào cảnh cắt")]
        [SerializeField, Range(0f, 1f)] private float cutNodeSize = 0.75f;
        [Tooltip("Chạm trong chuỗi thắng thì tua nhanh cố định lần này")]
        [SerializeField] private float fastForward = 1.5f;
        [Tooltip("Dừng sau cảnh cắt trước khi nhấc mảnh")]
        [SerializeField] private float afterCutSeconds = 0.2f;
        [Tooltip("Thời gian nhấc mảnh vừa cắt (giây)")]
        [SerializeField] private float liftSeconds = 0.45f;
        [Tooltip("Thời gian màu loang đầy mảnh (giây)")]
        [SerializeField] private float fillSeconds = 0.75f;
        [Tooltip("Thời gian mảnh bay vào ô Bộ vải ghép (giây)")]
        [SerializeField] private float flySeconds = 0.65f;

        [Header("Cảm giác chơi")]
        [Tooltip("Âm lượng nốt, mốc đổi màu thanh khớp, bước trượt phát tiếng, tiếng ngân khi kéo")]
        [SerializeField] private PlayFeelTuning feel = new PlayFeelTuning();

        public float RunnerSpeed => runnerSpeed;

        public PlayFeelTuning Feel => feel;

        public WinSequenceParams WinSequence => new WinSequenceParams(snapSpeed, snapMinSeconds, snapMaxSeconds, snapHoldSeconds,
            cutNodeAlpha, cutNodeSize, fastForward, afterCutSeconds, CutTiming, liftSeconds, fillSeconds, flySeconds);

        public CutTimingParams CutTiming => new CutTimingParams(runnerSpeed, cutTargetSeconds, cutMinMultiplier, cutMaxMultiplier);

        public PuzzleConfig ToPuzzleConfig() => new PuzzleConfig
        {
            Penalty = new BendPenaltyParams(bendPenaltyWeight, bendPenaltyMinSpan, bendPenaltyErrorCap, bendPenaltyAutoFreeThreshold),
            Pins = new PinParams(pinOnRadius, pinMagnetRadius, pinMagnetPull, pinFoldLineTolerance, pinMagnetExitRadius,
                pinReleaseSnapRadius, pinSoftPull),
            Bend = new BendParams(bendLimit, bendMagnetRadius, bendMagnetPull, bendSnapStraight, bendSnapStraightAtStraightTarget,
                magnetExitRadius: bendMagnetExitRadius, releaseSnapRadius: bendReleaseSnapRadius, softPull: bendSoftPull),
            ReadyLatch = new ReadyLatchParams(readyLatchMinHoldSeconds, readyLatchGraceSeconds),
            Needle = new NeedleParams(needleMin, needleMax, needleMagnetRadius, needleMagnetPull),
            FabricMargin = fabricMargin,
            FabricEdge = fabricEdge,
            EdgeWasOff = edgeWasOff
        };
    }
}
