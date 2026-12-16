using UnityEngine;
using UnityEngine.Serialization;

namespace Morgen
{
    public sealed class MenuRotation : MonoBehaviour
    {
        [FormerlySerializedAs("x"), SerializeField] private Axis axis;

        private enum Axis { Yaw = 1, Roll = 2 }

        private void Update()
        {
            if (axis == Axis.Yaw) transform.Rotate(0, 1, 0);
            if (axis == Axis.Roll) transform.Rotate(0, 0, -1);
        }
    }
}
