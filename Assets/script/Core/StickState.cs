using System;

namespace Morgen.Core
{
    public sealed class StickState
    {
        public const float Radius = 90f;
        private const float DeadZone = 0.04f;

        private float touchX;
        private float touchY;
        private float keyX;
        private float keyY;
        private bool touchSprinting;
        private bool keySprinting;

        public float X { get; private set; }
        public float Y { get; private set; }
        public bool IsMoving => X != 0f || Y != 0f;
        public bool Sprinting
        {
            get => touchSprinting || keySprinting;
            set => touchSprinting = value;
        }

        public void Sample(float x, float y)
        {
            float length = MathF.Sqrt(x * x + y * y);
            if (length <= Radius * DeadZone)
            {
                touchX = touchY = 0f;
            }
            else
            {
                // Rescale the whole disk so diagonal and axial input have the same maximum.
                float magnitude = MathF.Min(1f, (length / Radius - DeadZone) / (1f - DeadZone));
                touchX = x / length * magnitude;
                touchY = y / length * magnitude;
            }
            Combine();
        }

        public void SetKeyboard(float x, float y, bool sprinting)
        {
            float length = MathF.Sqrt(x * x + y * y);
            if (length <= 0f)
            {
                keyX = keyY = 0f;
            }
            else if (length > 1f)
            {
                keyX = x / length;
                keyY = y / length;
            }
            else
            {
                keyX = x;
                keyY = y;
            }
            keySprinting = sprinting;
            Combine();
        }

        private void Combine()
        {
            float x = touchX + keyX;
            float y = touchY + keyY;
            float length = MathF.Sqrt(x * x + y * y);
            if (length > 1f)
            {
                X = x / length;
                Y = y / length;
            }
            else
            {
                X = x;
                Y = y;
            }
        }
    }
}
