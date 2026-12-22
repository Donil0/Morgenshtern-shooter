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

        [Test]
        public void MedkitHealsByTwoUpToStartingHealth()
        {
            var round = new RoundState();
            int events = 0;
            int last = round.Health;
            round.HealthChanged += value => { events++; last = value; };

            for (int i = 0; i < 3; i++) round.TakeDamage();
            events = 0;

            round.Heal();
            Assert.AreEqual(4, round.Health);
            Assert.AreEqual(4, last);
            Assert.AreEqual(1, events);

            round.Heal();
            Assert.AreEqual(RoundState.StartingHealth, round.Health);
            Assert.AreEqual(2, events);

            round.Heal();
            Assert.AreEqual(RoundState.StartingHealth, round.Health);
            Assert.AreEqual(2, events);

            for (int i = 0; i < 5; i++) round.TakeDamage();
            Assert.AreEqual(0, round.Health);
            Assert.IsFalse(round.IsOver);
            round.Heal();
            Assert.AreEqual(2, round.Health);
        }

        [Test]
        public void MedkitDoesNotReviveAfterRoundOver()
        {
            var round = new RoundState();
            for (int i = 0; i < 6; i++) round.TakeDamage();
            Assert.IsTrue(round.IsOver);

            int events = 0;
            round.HealthChanged += _ => events++;
            round.Heal();

            Assert.AreEqual(-1, round.Health);
            Assert.IsTrue(round.IsOver);
            Assert.AreEqual(0, events);
        }

        [Test]
        public void MedkitDropUsesFivePercentThreshold()
        {
            Assert.AreEqual(0.05f, RoundState.MedkitDropChance);
            Assert.IsTrue(RoundState.ShouldDropMedkit(0f));
            Assert.IsTrue(RoundState.ShouldDropMedkit(0.0499f));
            Assert.IsFalse(RoundState.ShouldDropMedkit(0.05f));
            Assert.IsFalse(RoundState.ShouldDropMedkit(0.99f));
            Assert.IsFalse(RoundState.ShouldDropMedkit(0f, 0f));
            Assert.IsTrue(RoundState.ShouldDropMedkit(1f, 1f));
        }

        [Test]
        public void PickupClassifierIdentifiesPickupsEvenIfTagCacheIsStale()
        {
            Assert.AreEqual(PickupKind.Medkit, PickupClassifier.Classify("medkit(Clone)", "Untagged", true));
            Assert.AreEqual(PickupKind.Coin, PickupClassifier.Classify("coin(Clone)", "time", false));
            Assert.AreEqual(PickupKind.Refill, PickupClassifier.Classify("pula (1)", "coin", false));
            Assert.AreEqual(PickupKind.Refill, PickupClassifier.Classify("pula(Clone)", "Untagged", false));
            Assert.AreEqual(PickupKind.Freeze, PickupClassifier.Classify("time(Clone)", "patr", false));
            Assert.AreEqual(PickupKind.Freeze, PickupClassifier.Classify("time", "Untagged", false));
            Assert.AreEqual(PickupKind.Coin, PickupClassifier.Classify("custom", "coin", false));
            Assert.AreEqual(PickupKind.None, PickupClassifier.Classify("timeout", "Untagged", false));
        }
    }
}
