using System;

namespace Morgen.Core
{
    public sealed class StickState
    {
        public const float Radius = 90f;
        private const float DeadZone = 0.04f;

        public float X { get; private set; }
        public float Y { get; private set; }
        public bool IsMoving => X != 0 || Y != 0;
        public bool Sprinting { get; set; }

        public void Sample(float x, float y)
        {
            float length = MathF.Sqrt(x * x + y * y);
            if (length <= Radius * DeadZone)
            {
                X = Y = 0f;
                return;
            }

            // Rescale the whole disk so diagonal and axial input have the same maximum.
            float magnitude = MathF.Min(1f, (length / Radius - DeadZone) / (1f - DeadZone));
            X = x / length * magnitude;
            Y = y / length * magnitude;
        }
    }
}
