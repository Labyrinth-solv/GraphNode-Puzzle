using System;
using GraphNode.Core.Levels;
using GraphNode.Core.Pins;
using GraphNode.Core.Session;
using UnityEngine;

namespace GraphNode.Data.Configs
{
    /// <summary>
    /// Số nam châm và snap khi thả của bộ luật web-v2, chia theo tier. Chủ dự án chốt 2026-12-21: giống web-v2, mọi tier
    /// dùng chung một bộ số (Khó, Địa ngục không hút chặt hơn); độ khó đến từ luật hiển thị và ngưỡng thắng.
    /// </summary>
    [CreateAssetMenu(menuName = "GraphNode/Config/Web V2 Balance", fileName = "WebV2BalanceConfig")]
    public sealed class WebV2BalanceConfig : ScriptableObject
    {
        [Serializable]
        public sealed class Tier
        {
            public Difficulty difficulty;
            [Tooltip("Node trong bán kính này coi là đã cắm; bán kính hút chốt; bán kính hút độ uốn; lực hút (bề rộng vải)")]
            public float pinOnRadius, pinMagnetRadius, bendMagnetRadius, magnetPull;
            public float needleMagnetRadius, needleMagnetPull, snapStraight, snapStraightAtTarget;
            [Tooltip("Đã vào vùng hút chốt thì ra quá mức này mới tuột; thả trong mức này thì cắm hẳn vào chốt")]
            public float pinMagnetExitRadius, pinReleaseSnapRadius;
            [Tooltip("Đã vào vùng hút độ uốn thì lệch quá mức này mới tuột; thả trong mức này thì dây bật hẳn về đích")]
            public float bendMagnetExitRadius, bendReleaseSnapRadius;
            [Tooltip("Lực hút theo smoothstep (dính rõ ở gần đích) thay cho đường thẳng")]
            public bool pinSoftPull, bendSoftPull;
            [Tooltip("Giữ trạng thái sẵn sàng: đã sẵn sàng ít nhất ngần này giây, và mất chưa quá ân hạn lúc thả thì vẫn thắng")]
            public float readyLatchMinHoldSeconds, readyLatchGraceSeconds;
            public bool idleBendCue;
        }

        [Tooltip("Số cân bằng theo mức độ khó (Dễ, Trung bình, Khó, Địa ngục) của bộ luật web-v2")]
        [SerializeField] private Tier[] tiers =
        {
            Web(Difficulty.Easy, true), Web(Difficulty.Medium, true), Web(Difficulty.Hard, false), Web(Difficulty.Hell, false)
        };

        // số của Prototype/web-v2/game.js (MAG_R, PIN_*, BEND_*, READY_LATCH_*, NEEDLE_*), giống nhau mọi tier
        private static Tier Web(Difficulty d, bool idleBendCue) => new Tier { difficulty = d, pinOnRadius = 0.046f,
            pinMagnetRadius = 0.06f, bendMagnetRadius = 0.05f, magnetPull = 0.5f,
            needleMagnetRadius = 0.025f, needleMagnetPull = 0.6f, snapStraight = 0.018f, snapStraightAtTarget = 0.022f,
            pinMagnetExitRadius = 0.075f, pinReleaseSnapRadius = 0.075f, bendMagnetExitRadius = 0.06f,
            bendReleaseSnapRadius = 0.06f, pinSoftPull = true, bendSoftPull = true,
            readyLatchMinHoldSeconds = 0.1f, readyLatchGraceSeconds = 0.15f, idleBendCue = idleBendCue };

        public void Apply(PuzzleConfig config, Difficulty difficulty)
        {
            var tier = Array.Find(tiers, t => t != null && t.difficulty == difficulty);
            if (tier == null) throw new InvalidOperationException($"WebV2 balance is missing tier {difficulty}");
            config.Pins = new PinParams(tier.pinOnRadius, tier.pinMagnetRadius, tier.magnetPull, config.Pins.FoldLineTolerance,
                tier.pinMagnetExitRadius, tier.pinReleaseSnapRadius, tier.pinSoftPull);
            var bend = config.Bend;
            config.Bend = new BendParams(bend.Limit, tier.bendMagnetRadius, tier.magnetPull, tier.snapStraight,
                tier.snapStraightAtTarget, bend.GrabBiasMaxBend, bend.GrabBiasStart, bend.GrabBiasSpan,
                tier.bendMagnetExitRadius, tier.bendReleaseSnapRadius, tier.bendSoftPull);
            config.Needle = new NeedleParams(config.Needle.Min, config.Needle.Max, tier.needleMagnetRadius, tier.needleMagnetPull);
            config.ReadyLatch = new ReadyLatchParams(tier.readyLatchMinHoldSeconds, tier.readyLatchGraceSeconds);
            config.IdleBendCue = tier.idleBendCue;
            // web-v2: Khó và Địa ngục giấu hình mẫu, không nhắc chốt khi để yên, gợi ý uốn chỉ sau khi đủ chốt
            bool hidesBlueprint = difficulty == Difficulty.Hard || difficulty == Difficulty.Hell;
            config.ShowBlueprint = config.IdlePinWaves = !hidesBlueprint;
            config.CurveGuideNeedsPins = hidesBlueprint;
            config.ChainedSnaps = difficulty != Difficulty.Hell;
            config.CanonicalizeOnEdgeRelease = difficulty == Difficulty.Hell;
        }
    }
}
