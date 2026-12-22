using System;

namespace Morgen.Core
{
    public enum TimePhase { Normal, Expanding, Frozen }

    public enum PickupKind { None, Freeze, Refill, Coin, Medkit }

    public static class PickupClassifier
    {
        public static PickupKind Classify(
            string objectName,
            string tag,
            bool isMedkit,
            string freezeName = "time",
            string refillName = "pula",
            string coinName = "coin")
        {
            if (isMedkit) return PickupKind.Medkit;
            if (MatchesName(objectName, coinName)) return PickupKind.Coin;
            if (MatchesName(objectName, refillName)) return PickupKind.Refill;
            if (MatchesName(objectName, freezeName)) return PickupKind.Freeze;

            return tag switch
            {
                "time" => PickupKind.Freeze,
                "patr" => PickupKind.Refill,
                "coin" => PickupKind.Coin,
                _ => PickupKind.None
            };
        }

        private static bool MatchesName(string objectName, string baseName)
        {
            if (string.IsNullOrEmpty(objectName) || string.IsNullOrEmpty(baseName)) return false;
            if (!objectName.StartsWith(baseName, StringComparison.OrdinalIgnoreCase)) return false;
            if (objectName.Length == baseName.Length) return true;
            char next = objectName[baseName.Length];
            return next == '(' || next == ' ';
        }
    }

    // One instance per round. UI subscribes to changes but never initializes gameplay values.
    public sealed class RoundState
    {
        public const int StartingHealth = 5;
        public const int Capacity = 20;
        public const int MedkitHeal = 2;
        public const float MedkitDropChance = 0.05f;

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

        public void Heal(int amount = MedkitHeal)
        {
            if (IsOver || amount <= 0) return;
            int next = Math.Min(Health + amount, StartingHealth);
            if (next == Health) return;
            Health = next;
            HealthChanged?.Invoke(Health);
        }

        public static bool ShouldDropMedkit(float roll, float chance = MedkitDropChance)
        {
            if (chance <= 0f) return false;
            if (chance >= 1f) return true;
            return roll >= 0f && roll < chance;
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
