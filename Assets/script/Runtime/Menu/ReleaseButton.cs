using UnityEngine;
using UnityEngine.EventSystems;

namespace Morgen
{
    // Unity routes pointer-up to the object that accepted pointer-down.
    public abstract class ReleaseButton : MonoBehaviour, IPointerDownHandler, IPointerUpHandler
    {
        public void OnPointerDown(PointerEventData pointer) { }
        public void OnPointerUp(PointerEventData pointer) => Release();
        protected abstract void Release();
    }
}
