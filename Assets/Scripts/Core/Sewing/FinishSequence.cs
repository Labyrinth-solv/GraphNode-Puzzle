using System;

namespace GraphNode.Core.Sewing
{
    public enum FinishPhase { Press, Reveal, Decor, Done }
    [Flags] public enum FinishCue { None = 0, Impact = 1, Steam = 2, Reveal = 4, Done = 8 }

    public readonly struct FinishTiming
    {
        public readonly float Down, Hold, Lift, Reveal, DecorInterval, DecorTail;
        public float ReleaseAt => Down + Hold;
        public float RevealAt => ReleaseAt + Lift;
        public float DecorAt => RevealAt + Reveal;
        public FinishTiming(float down, float hold, float lift, float reveal, float decorInterval, float decorTail)
        {
            if (down <= 0 || hold <= 0 || lift <= 0 || reveal <= 0 || decorInterval <= 0 || decorTail < 0)
                throw new ArgumentOutOfRangeException(nameof(down), "Finish durations must be positive");
            Down = down; Hold = hold; Lift = lift; Reveal = reveal; DecorInterval = decorInterval; DecorTail = decorTail;
        }
    }

    /// <summary>Thời gian độc lập khung hình; bước qua nhiều mốc trong một tick vẫn phát đủ cue đúng một lần.</summary>
    public sealed class FinishSequence
    {
        public FinishTiming Timing { get; }
        public int DecorationTotal { get; }
        public float Elapsed { get; private set; }
        public float DoneAt => Timing.DecorAt + DecorationTotal * Timing.DecorInterval + Timing.DecorTail;
        public FinishPhase Phase => Elapsed < Timing.RevealAt ? FinishPhase.Press :
            Elapsed < Timing.DecorAt ? FinishPhase.Reveal : Elapsed < DoneAt ? FinishPhase.Decor : FinishPhase.Done;
        public int VisibleDecorations => Elapsed < Timing.DecorAt ? 0 : Math.Min(DecorationTotal, (int)((Elapsed - Timing.DecorAt) / Timing.DecorInterval) + 1);

        public FinishSequence(FinishTiming timing, int decorationTotal)
        {
            if (decorationTotal < 0) throw new ArgumentOutOfRangeException(nameof(decorationTotal));
            Timing = timing; DecorationTotal = decorationTotal;
        }

        public FinishCue Advance(float delta)
        {
            if (delta < 0) throw new ArgumentOutOfRangeException(nameof(delta));
            float previous = Elapsed;
            Elapsed = Math.Min(DoneAt, Elapsed + delta);
            FinishCue cue = FinishCue.None;
            if (previous < Timing.Down && Elapsed >= Timing.Down) cue |= FinishCue.Impact;
            if (previous < Timing.ReleaseAt && Elapsed >= Timing.ReleaseAt) cue |= FinishCue.Steam;
            if (previous < Timing.RevealAt && Elapsed >= Timing.RevealAt) cue |= FinishCue.Reveal;
            if (previous < DoneAt && Elapsed >= DoneAt) cue |= FinishCue.Done;
            return cue;
        }
    }
}
