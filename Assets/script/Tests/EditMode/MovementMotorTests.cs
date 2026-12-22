using System;
using Morgen.Core;
using NUnit.Framework;

namespace Morgen.Tests
{
    public sealed class MovementMotorTests
    {
        private StickState stick;
        private MovementMotor motor;

        [SetUp]
        public void SetUp()
        {
            stick = new StickState();
            motor = new MovementMotor(new MovementSettings());
        }

        private void Step(int count)
        {
            for (int i = 0; i < count; i++) motor.Advance(stick, 0.02f);
        }

        [Test]
        public void FullStickAcceleratesAndBrakesInShortPredictableIntervals()
        {
            stick.Sample(0, 90);
            Step(1);
            Assert.AreEqual(1f, motor.Forward, 0.001f);
            Step(4);
            Assert.AreEqual(4.8f, motor.Forward);
            stick.Sprinting = true;
            Step(3);
            Assert.AreEqual(7.5f, motor.Forward);
            stick.Sample(0, 0);
            Step(4);
            Assert.AreEqual(0, motor.Forward);
        }

        [Test]
        public void ChangingAxisClearsThePreviousOneAndReversesQuickly()
        {
            stick.Sample(70, 50);
            stick.Sample(0, 90);
            Assert.AreEqual(0, stick.X);
            Step(5);
            stick.Sample(0, -90);
            Step(3);
            Assert.Less(motor.Forward, 0);
            Step(4);
            Assert.AreEqual(-4.8f, motor.Forward);
        }

        [Test]
        public void SmallTouchesAllowSlowMovementWithoutCenterDrift()
        {
            stick.Sample(2, 2);
            Assert.IsFalse(stick.IsMoving);
            stick.Sample(0, 45);
            Step(5);
            Assert.That(motor.Forward, Is.InRange(2.2f, 2.4f));
        }

        [TestCase(30)]
        [TestCase(50)]
        [TestCase(120)]
        public void DiagonalMovementRespectsSpeedLimitAtAnyTickRate(int hz)
        {
            stick.Sample(90, 90);
            stick.Sprinting = true;
            for (int i = 0; i < hz; i++) motor.Advance(stick, 1f / hz);
            float speed = MathF.Sqrt(motor.Forward * motor.Forward + motor.Lateral * motor.Lateral);
            Assert.AreEqual(7.5f, speed, 0.0001f);
            Assert.AreEqual(motor.Lateral, motor.Forward);
        }

        [Test]
        public void CustomSpeedLimitsDriveTheAnimationToo()
        {
            var settings = new MovementSettings { walkSpeed = 4, sprintSpeed = 6 };
            var gait = new WalkCycle(settings);
            for (int i = 0; i < 60; i++) gait.Advance(.02f, 0, 4, 0, true, 1.8f, 2.2f);
            Assert.AreEqual(1, gait.Weight);
            Assert.AreEqual(0, gait.Run);
            for (int i = 0; i < 60; i++) gait.Advance(.02f, 0, 6, 0, true, 1.8f, 2.2f);
            Assert.AreEqual(1, gait.Run);
        }

        [Test]
        public void KeyboardAndTouchCoexistWithoutOverwritingEachOther()
        {
            stick.Sample(0, 90);
            stick.Sprinting = true;
            stick.SetKeyboard(0, 0, false);
            Assert.AreEqual(1f, stick.Y, 0.0001f);
            Assert.IsTrue(stick.Sprinting);

            stick.Sample(0, 0);
            stick.Sprinting = false;
            stick.SetKeyboard(1, 1, true);
            Step(60);
            float speed = MathF.Sqrt(motor.Forward * motor.Forward + motor.Lateral * motor.Lateral);
            Assert.AreEqual(7.5f, speed, 0.0001f);
            Assert.AreEqual(motor.Lateral, motor.Forward, 0.0001f);

            stick.SetKeyboard(0, 0, false);
            Step(60);
            Assert.AreEqual(0f, motor.Forward, 0.0001f);
            Assert.AreEqual(0f, motor.Lateral, 0.0001f);
            Assert.IsFalse(stick.Sprinting);
        }
    }
}
