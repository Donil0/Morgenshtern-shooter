using Morgen.Core;
using UnityEngine;

namespace Morgen
{
    internal sealed class PlayerMotion
    {
        private readonly Transform player;
        private readonly Transform camera;
        private readonly StickState stick;
        private readonly MovementMotor motor;

        public PlayerMotion(Transform player, Transform camera, StickState stick, MovementSettings settings)
        {
            this.player = player;
            this.camera = camera;
            this.stick = stick;
            motor = new MovementMotor(settings);
        }

        public void Move(float step)
        {
            motor.Advance(stick, step);
            player.Translate(motor.Lateral * step, 0f, motor.Forward * step);
        }

        public void Tilt()
        {
            var angles = camera.eulerAngles;
            camera.eulerAngles = new Vector3(angles.x, angles.y, 90);
        }
    }
}
