using Morgen.Core;
using UnityEngine;
using UnityEngine.EventSystems;

namespace Morgen
{
    public sealed class SprintButton : MonoBehaviour, ISceneBinding<StickState>, IPointerDownHandler, IPointerUpHandler
    {
        private StickState stick;

        public void Bind(StickState model) => stick = model;
        public void OnPointerDown(PointerEventData pointer) => stick.Sprinting = true;
        public void OnPointerUp(PointerEventData pointer) => stick.Sprinting = false;

        private void OnDisable()
        {
            if (stick != null) stick.Sprinting = false;
        }
    }
}
