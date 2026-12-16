using System;

namespace Morgen.Core
{
    public enum TimePhase { Normal, Expanding, Frozen }

    // One instance per round. UI subscribes to changes but never initializes gameplay values.
    public sealed class RoundState
    {
        public const int StartingHealth = 5;
        public const int Capacity = 20;

        public int Health { get; private set; } = StartingHealth;
        public int Ammo { get; private set; } = Capacity;
        public int Coins { get; private set; }
        public TimePhase Phase { get; private set; }
        // Zero empties the bar. The next contact triggers the original fade.
        public bool IsOver => Health < 0;
        public bool IsFinished { get; private set; }

        public event Action<int> Finished;

        public event Action<int> HealthChanged;
        public event Action<int> AmmoChanged;
        public event Action<int> CoinsChanged;
        public event Action<TimePhase> PhaseChanged;

        // Keep accepting pickups throughout the fade, then publish the final reward once.
        public void Finish()
        {
            if (!IsOver || IsFinished) return;
            IsFinished = true;
            Finished?.Invoke(Coins);
        }

        public void TakeDamage()
        {
            Health--;
            HealthChanged?.Invoke(Health);
        }

        public void CollectCoin()
        {
            Coins++;
            CoinsChanged?.Invoke(Coins);
        }

        public bool TrySpendAmmo()
        {
            if (Ammo <= 0) return false;
            Ammo--;
            AmmoChanged?.Invoke(Ammo);
            return true;
        }

        public void Refill()
        {
            if (Ammo == Capacity) return;
            Ammo = Capacity;
            AmmoChanged?.Invoke(Ammo);
        }

        public void SetPhase(TimePhase phase)
        {
            if (Phase == phase) return;
            Phase = phase;
            PhaseChanged?.Invoke(phase);
        }
    }
}
