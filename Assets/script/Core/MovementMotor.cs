using System;

namespace Morgen.Core
{
    [Serializable]
    public sealed class MovementSettings
    {
        public float walkSpeed = 4.8f;
        public float sprintSpeed = 7.5f;
        public float acceleration = 50f;
        public float braking = 95f;
        public float turnAcceleration = 110f;

        public float WalkSpeed => MathF.Max(0.1f, walkSpeed);
        public float SprintSpeed => MathF.Max(WalkSpeed, sprintSpeed);
    }

    // Local planar velocity, in metres per second. Gravity and external impulses stay with Unity.
    public sealed class MovementMotor
    {
        private readonly MovementSettings settings;
        public float Lateral { get; private set; }
        public float Forward { get; private set; }

        public MovementMotor(MovementSettings settings) => this.settings = settings;

        public void Advance(StickState stick, float dt)
        {
            if (dt <= 0f) return;

            float topSpeed = stick.Sprinting ? settings.SprintSpeed : settings.WalkSpeed;
            float x = stick.X * topSpeed;
            float y = stick.Y * topSpeed;
            float dx = x - Lateral;
            float dy = y - Forward;
            float distance = MathF.Sqrt(dx * dx + dy * dy);
            if (distance == 0f) return;

            float rate = settings.acceleration;
            if (!stick.IsMoving)
                rate = settings.braking;
            else if (Lateral * x + Forward * y <= 0f && (Lateral != 0f || Forward != 0f))
                rate = settings.turnAcceleration;
            else if (x * x + y * y < Lateral * Lateral + Forward * Forward)
                rate = settings.braking;

            // Limit the length of the velocity change, not each component independently.
            float change = MathF.Max(0.1f, rate) * dt;
            if (change >= distance)
            {
                Lateral = x;
                Forward = y;
                return;
            }

            Lateral += dx * (change / distance);
            Forward += dy * (change / distance);
        }
    }
}
