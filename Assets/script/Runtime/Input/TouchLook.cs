using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.Serialization;

namespace Morgen
{
    public sealed class TouchLook : MonoBehaviour, IDragHandler, IPointerDownHandler
    {
        [FormerlySerializedAs("cam"), SerializeField] private Transform pivot;
        [FormerlySerializedAs("cam1"), SerializeField] private Transform cameraTransform;
        [FormerlySerializedAs("gg"), SerializeField] private Transform player;

        private Vector2 origin;
        private float yaw;
        private float pitch;

        public void OnPointerDown(PointerEventData pointer)
        {
            origin = pointer.position;
            yaw = pivot.eulerAngles.y;
            pitch = cameraTransform.eulerAngles.x;
            if (pitch > 90) pitch -= 360;
        }

        public void OnDrag(PointerEventData pointer)
        {
            Vector2 delta = pointer.position - origin;
            pitch = Mathf.Clamp(pitch, -90, 90);
            pivot.eulerAngles = new Vector3(0, yaw + delta.x / 3, 0);
            cameraTransform.localEulerAngles = new Vector3(Mathf.Clamp(pitch - delta.y / 3, -90, 90), 0, 0);
        }

        private void FixedUpdate()
        {
            player.eulerAngles = new Vector3(0, pivot.eulerAngles.y, 0);
        }
    }
}
