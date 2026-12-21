using System;
using GraphNode.Core.Sewing;
using NUnit.Framework;

namespace GraphNode.Tests.EditMode
{
    public sealed class FinishSequenceTests
    {
        private static FinishTiming Timing => new FinishTiming(.2f, .1f, .3f, .6f, .24f, .4f);

        [Test]
        public void WebTimeline_ImpactReleaseRevealDecorAndDoneAreGated()
        {
            var sequence = new FinishSequence(Timing, 4);
            Assert.AreEqual(FinishCue.None, sequence.Advance(.19f));
            Assert.AreEqual(0, sequence.VisibleDecorations);
            Assert.AreEqual(FinishCue.Impact, sequence.Advance(.02f));
            Assert.AreEqual(FinishCue.Steam, sequence.Advance(.10f));
            Assert.AreEqual(FinishCue.Reveal, sequence.Advance(.30f));
            Assert.AreEqual(FinishPhase.Reveal, sequence.Phase);
            sequence.Advance(.60f);
            Assert.AreEqual(FinishPhase.Decor, sequence.Phase);
            Assert.AreEqual(1, sequence.VisibleDecorations);
            sequence.Advance(.24f);
            Assert.AreEqual(2, sequence.VisibleDecorations);
            sequence.Advance(.74f);
            Assert.AreEqual(4, sequence.VisibleDecorations);
            Assert.AreEqual(FinishPhase.Decor, sequence.Phase);
            Assert.AreEqual(FinishCue.Done, sequence.Advance(.5f));
            Assert.AreEqual(2.56f, sequence.Elapsed, 1e-5f);
            Assert.AreEqual(FinishPhase.Done, sequence.Phase);
        }

        [Test]
        public void LongFrame_DeliversAllCuesOnceAndClampsAtDone()
        {
            var sequence = new FinishSequence(Timing, 5);
            Assert.AreEqual(FinishCue.Impact | FinishCue.Steam | FinishCue.Reveal | FinishCue.Done, sequence.Advance(10));
            Assert.AreEqual(5, sequence.VisibleDecorations);
            Assert.AreEqual(sequence.DoneAt, sequence.Elapsed);
            Assert.AreEqual(FinishCue.None, sequence.Advance(10));
        }

        [TestCase(1f / 30f)]
        [TestCase(1f / 60f)]
        [TestCase(1f / 120f)]
        public void FrameRate_DoesNotChangeCueCountOrFinalState(float delta)
        {
            var sequence = new FinishSequence(Timing, 3);
            int impact = 0, steam = 0, reveal = 0, done = 0;
            for (int i = 0; i < 600; i++)
            {
                var cues = sequence.Advance(delta);
                if ((cues & FinishCue.Impact) != 0) impact++;
                if ((cues & FinishCue.Steam) != 0) steam++;
                if ((cues & FinishCue.Reveal) != 0) reveal++;
                if ((cues & FinishCue.Done) != 0) done++;
            }
            Assert.AreEqual(1, impact); Assert.AreEqual(1, steam); Assert.AreEqual(1, reveal); Assert.AreEqual(1, done);
            Assert.AreEqual(FinishPhase.Done, sequence.Phase);
            Assert.AreEqual(3, sequence.VisibleDecorations);
        }

        [Test]
        public void NegativeTimeOrInvalidDuration_IsRejected()
        {
            Assert.Throws<ArgumentOutOfRangeException>(() => new FinishSequence(Timing, -1));
            Assert.Throws<ArgumentOutOfRangeException>(() => new FinishSequence(Timing, 3).Advance(-1));
            Assert.Throws<ArgumentOutOfRangeException>(() => new FinishTiming(0, .1f, .3f, .6f, .24f, .4f));
        }
    }
}
