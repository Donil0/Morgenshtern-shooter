using System;

namespace Morgen.Core
{
    // One phase covers a left/right pair. Changing pace never resets the leading foot.
    public sealed class WalkCycle
    {
        public float Phase { get; private set; }
        public float Weight { get; private set; }
        public float Run { get; private set; }
        public float Strafe { get; private set; }
        public float Surge => forward - follow;
        public float Landing { get; private set; }

        private readonly MovementSettings movement;
        private float forward, follow;
        private float fallSpeed, impact;
        private bool airborne;

        public WalkCycle(MovementSettings movement) => this.movement = movement;

        public void Advance(float dt, float lateralSpeed, float forwardSpeed, float verticalSpeed,
            bool supported, float walkStep, float runStep)
        {
            if (dt <= 0f) return;

            float speed = supported ? MathF.Sqrt(lateralSpeed * lateralSpeed + forwardSpeed * forwardSpeed) : 0f;
            float walkSpeed = movement.WalkSpeed;
            float sprintSpeed = movement.SprintSpeed;
            speed = speed < 0.06f ? 0f : MathF.Min(speed, sprintSpeed);
            float walk = MathF.Min(speed / walkSpeed, 1f);
            float sprint = MathF.Max(0f, speed - walkSpeed) / MathF.Max(0.01f, sprintSpeed - walkSpeed);
            float stride = (walkStep + (runStep - walkStep) * sprint) * (0.46f + 0.54f * walk);
            Phase = (Phase + speed * dt * MathF.PI / MathF.Max(0.1f, stride)) % (2f * MathF.PI);

            float response = 1f - MathF.Exp(-15f * dt);
            Weight = Blend(Weight, walk, response);
            Run = Blend(Run, sprint, 1f - MathF.Exp(-10f * dt));
            Strafe = Blend(Strafe, Normalize(lateralSpeed, speed), response);
            forward = Blend(forward, Normalize(forwardSpeed, speed), response);
            follow = Blend(follow, forward, 1f - MathF.Exp(-8f * dt));

            if (!supported)
            {
                airborne = true;
                fallSpeed = MathF.Max(fallSpeed, -verticalSpeed);
            }
            else if (airborne)
            {
                impact = Math.Clamp((fallSpeed - 2f) / 8f, 0f, 1f);
                fallSpeed = 0f;
                airborne = false;
            }

            // Critically damped impulse. Peak compression comes about 55 ms after contact.
            float decay = MathF.Exp(-18f * dt);
            Landing = (Landing + 18f * dt * impact * MathF.E) * decay;
            impact *= decay;
            if (Landing < 0.0001f && impact < 0.0001f) Landing = impact = 0f;
        }

        private float Normalize(float value, float speed) =>
            speed == 0 ? 0 : Math.Clamp(value / movement.WalkSpeed, -1f, 1f);

        private static float Blend(float current, float target, float t)
        {
            float result = current + (target - current) * t;
            return MathF.Abs(target - result) < 0.0001f ? target : result;
        }
    }
}
