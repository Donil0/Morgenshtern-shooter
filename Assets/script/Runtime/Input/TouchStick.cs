using Morgen.Core;
using UnityEngine;
using UnityEngine.EventSystems;

namespace Morgen
{
    public sealed class TouchStick : MonoBehaviour, ISceneBinding<StickState>, IDragHandler, IPointerDownHandler, IPointerUpHandler
    {
        private StickState stick;
        private RectTransform handle;

        public void Bind(StickState model) => stick = model;

        private void Start() => handle = (RectTransform)transform.GetChild(0);

        public void OnPointerDown(PointerEventData pointer) => OnDrag(pointer);
        public void OnDrag(PointerEventData pointer)
        {
            handle.position = pointer.position;
            handle.anchoredPosition3D = Vector3.ClampMagnitude(handle.anchoredPosition3D, StickState.Radius);
            var position = handle.anchoredPosition;
            stick.Sample(position.x, position.y);
        }

        public void OnPointerUp(PointerEventData pointer) => Release();
        private void OnDisable() => Release();

        private void Release()
        {
            if (handle) handle.anchoredPosition = Vector2.zero;
            stick?.Sample(0f, 0f);
        }
    }
}
