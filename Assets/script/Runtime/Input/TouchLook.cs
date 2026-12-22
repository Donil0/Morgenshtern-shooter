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
        [SerializeField] private float mouseSensitivity = 2.2f;

        private Vector2 origin;
        private float yaw;
        private float pitch;

        private void OnEnable()
        {
            if (!Application.isMobilePlatform) SetCursorLock(true);
        }

        private void OnDisable()
        {
            if (!Application.isMobilePlatform) SetCursorLock(false);
        }

        public void OnPointerDown(PointerEventData pointer)
        {
            origin = pointer.position;
            yaw = pivot.eulerAngles.y;
            pitch = NormalizePitch(cameraTransform.localEulerAngles.x);
        }

        public void OnDrag(PointerEventData pointer)
        {
            Vector2 delta = pointer.position - origin;
            pitch = Mathf.Clamp(pitch, -90f, 90f);
            pivot.eulerAngles = new Vector3(0f, yaw + delta.x / 3f, 0f);
            cameraTransform.localEulerAngles = new Vector3(Mathf.Clamp(pitch - delta.y / 3f, -90f, 90f), 0f, 0f);
        }

        private void Update()
        {
            if (Application.isMobilePlatform || Input.touchCount > 0) return;

            if (Input.GetKeyDown(KeyCode.Tab))
                SetCursorLock(Cursor.lockState != CursorLockMode.Locked);
            else if (Input.GetKeyDown(KeyCode.Escape))
                SetCursorLock(false);
            else if (Cursor.lockState != CursorLockMode.Locked && Input.GetMouseButtonDown(1))
                SetCursorLock(true);

            bool locked = Cursor.lockState == CursorLockMode.Locked;
            if (Cursor.visible == locked) Cursor.visible = !locked;
            if (!locked) return;

            float mx = Input.GetAxisRaw("Mouse X") * mouseSensitivity;
            float my = Input.GetAxisRaw("Mouse Y") * mouseSensitivity;
            if (mx == 0f && my == 0f) return;

            float nextYaw = pivot.eulerAngles.y + mx;
            float nextPitch = Mathf.Clamp(NormalizePitch(cameraTransform.localEulerAngles.x) - my, -90f, 90f);
            pivot.eulerAngles = new Vector3(0f, nextYaw, 0f);
            cameraTransform.localEulerAngles = new Vector3(nextPitch, 0f, 0f);
            player.eulerAngles = new Vector3(0f, nextYaw, 0f);
        }

        private void FixedUpdate()
        {
            player.eulerAngles = new Vector3(0f, pivot.eulerAngles.y, 0f);
        }

        private static float NormalizePitch(float angle) => angle > 180f ? angle - 360f : angle;

        private static void SetCursorLock(bool locked)
        {
            Cursor.lockState = locked ? CursorLockMode.Locked : CursorLockMode.None;
            Cursor.visible = !locked;
        }
    }
}
