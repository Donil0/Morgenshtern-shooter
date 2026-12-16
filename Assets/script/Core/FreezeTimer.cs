namespace Morgen.Core
{
    public sealed class FreezeTimer
    {
        private float elapsed;

        // The original effect counts physics ticks, independent of render FPS.
        public bool Tick()
        {
            elapsed += 0.02f;
            return elapsed >= 5f;
        }

        public void Restart() => elapsed = 0f;
    }
}
