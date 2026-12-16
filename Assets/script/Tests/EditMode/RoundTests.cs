using Morgen.Core;
using NUnit.Framework;

namespace Morgen.Tests
{
    public sealed class RoundTests
    {
        [Test]
        public void EmptyBarPrecedesEndOfRound()
        {
            var round = new RoundState();
            for (int i = 0; i < 5; i++) round.TakeDamage();
            Assert.AreEqual(0, round.Health);
            Assert.IsFalse(round.IsOver);
            round.TakeDamage();
            Assert.IsTrue(round.IsOver);
        }

        [Test]
        public void RewardIsPublishedOnlyOnceAfterFade()
        {
            var round = new RoundState();
            int balance = 0;
            round.Finished += coins => balance += coins;
            round.CollectCoin();
            round.Finish();
            Assert.AreEqual(0, balance);
            for (int i = 0; i < 6; i++) round.TakeDamage();
            round.CollectCoin();
            round.Finish();
            round.Finish();
            Assert.AreEqual(2, balance);
        }

        [Test]
        public void RoundsDoNotShareValuesOrEvents()
        {
            var first = new RoundState();
            int displayed = 0;
            first.CoinsChanged += value => displayed = value;
            first.CollectCoin();
            first.SetPhase(TimePhase.Frozen);
            var second = new RoundState();
            Assert.AreEqual(0, second.Coins);
            Assert.AreEqual(TimePhase.Normal, second.Phase);
            second.CollectCoin();
            second.CollectCoin();
            Assert.AreEqual(1, displayed);
        }

        [Test]
        public void CapacityAndRefillAreIndependentOfHud()
        {
            var round = new RoundState();
            for (int i = 0; i < 20; i++) Assert.IsTrue(round.TrySpendAmmo());
            Assert.IsFalse(round.TrySpendAmmo());
            Assert.AreEqual(0, round.Ammo);
            round.Refill();
            Assert.AreEqual(20, round.Ammo);
        }

        [Test]
        public void HeldActionHasOriginalTickInterval()
        {
            var cadence = new ActionCadence();
            var round = new RoundState();
            cadence.SetHeld(true);
            Assert.IsTrue(cadence.TryConsume(round));
            for (int i = 0; i < 12; i++) cadence.Tick();
            Assert.IsFalse(cadence.TryConsume(round));
            cadence.Tick();
            Assert.IsTrue(cadence.TryConsume(round));
            cadence.SetHeld(false);
            for (int i = 0; i < 20; i++) cadence.Tick();
            Assert.IsFalse(cadence.TryConsume(round));
        }

        [Test]
        public void FreezeUsesOriginalFloatAccumulationAndCanRestart()
        {
            var timer = new FreezeTimer();
            for (int i = 0; i < 250; i++) Assert.IsFalse(timer.Tick());
            Assert.IsTrue(timer.Tick());
            timer.Restart();
            Assert.IsFalse(timer.Tick());
        }
    }
}
