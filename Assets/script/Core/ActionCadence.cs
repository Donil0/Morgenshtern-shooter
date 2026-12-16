namespace Morgen.Core
{
    public sealed class ActionCadence
    {
        private bool held;
        private float progress;

        public void SetHeld(bool value)
        {
            held = value;
            progress = held ? 1f : 0f;
        }

        public void Tick()
        {
            if (held) progress += 0.08f;
        }

        public bool TryConsume(RoundState round)
        {
            if (progress < 1f || !round.TrySpendAmmo()) return false;
            progress = 0f;
            return true;
        }
    }
}
