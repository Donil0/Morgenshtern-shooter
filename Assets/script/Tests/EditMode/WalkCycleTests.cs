using System;
using Morgen.Core;
using NUnit.Framework;

namespace Morgen.Tests
{
    public sealed class WalkCycleTests
    {
        private static void Tick(WalkCycle gait, float speed, bool supported = true, float vertical = 0f)
        {
            gait.Advance(1f / 60f, 0, speed, vertical, supported, 1.82f, 2.26f);
        }

        [TestCase(30)]
        [TestCase(60)]
        [TestCase(120)]
        public void DistanceDeterminesPhaseAtDifferentFrameRates(int fps)
        {
            var gait = new WalkCycle(new MovementSettings());
            for (int i = 0; i < fps * 5; i++)
                gait.Advance(1f / fps, 0, 4.8f, 0, true, 1.82f, 2.26f);
            Assert.AreEqual(24f * MathF.PI / 1.82f % (2f * MathF.PI), gait.Phase, 0.0003f);
            Assert.AreEqual(1, gait.Weight);
        }

        [Test]
        public void RunningBlendsWithoutRestartingTheStride()
        {
            var gait = new WalkCycle(new MovementSettings());
            for (int i = 0; i < 10; i++) Tick(gait, 4.8f);
            float phase = gait.Phase;
            Tick(gait, 7.5f);
            Assert.Greater(gait.Phase, phase);
            Assert.That(gait.Run, Is.InRange(0.1f, 0.25f));
            for (int i = 0; i < 90; i++) Tick(gait, 7.5f);
            Assert.AreEqual(1, gait.Run);
            Assert.AreEqual(0, gait.Surge);
        }

        [Test]
        public void RestReturnsToNeutralWithoutChangingTheLastPhase()
        {
            var gait = new WalkCycle(new MovementSettings());
            for (int i = 0; i < 25; i++) Tick(gait, 7.5f);
            float phase = gait.Phase;
            for (int i = 0; i < 100; i++) Tick(gait, 0);
            Assert.AreEqual(phase, gait.Phase);
            Assert.AreEqual(0, gait.Weight);
            Assert.AreEqual(0, gait.Run);
            Assert.AreEqual(0, gait.Surge);
        }

        [Test]
        public void AirborneFeetPauseAndOneImpactSettles()
        {
            var gait = new WalkCycle(new MovementSettings());
            Tick(gait, 4.8f);
            float phase = gait.Phase;
            for (int i = 0; i < 60; i++) Tick(gait, 3, false, -10);
            Assert.AreEqual(phase, gait.Phase);
            Assert.AreEqual(0, gait.Weight);
            for (int i = 0; i < 3; i++) Tick(gait, 0);
            Assert.That(gait.Landing, Is.InRange(0.95f, 1f));
            for (int i = 0; i < 60; i++) Tick(gait, 0);
            Assert.AreEqual(0, gait.Landing);
        }

        [Test]
        public void StrafeIsSignedAndPauseFreezesPose()
        {
            var gait = new WalkCycle(new MovementSettings());
            gait.Advance(0.1f, -3f, 0, 0, true, 1.82f, 2.26f);
            float lean = gait.Strafe;
            Assert.Less(lean, 0);
            gait.Advance(0, 3f, 0, 0, false, 1.82f, 2.26f);
            Assert.AreEqual(lean, gait.Strafe);
            gait.Advance(0.2f, 3f, 0, 0, true, 1.82f, 2.26f);
            Assert.Greater(gait.Strafe, 0);
        }
    }
}
