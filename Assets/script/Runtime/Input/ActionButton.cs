using Morgen.Core;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.Serialization;

namespace Morgen
{
    public sealed class ActionButton : MonoBehaviour, ISceneBinding<RoundState>, IPointerDownHandler, IPointerUpHandler
    {
        [FormerlySerializedAs("sot"), SerializeField] private GameObject effect;
        [FormerlySerializedAs("coin"), SerializeField] private GameObject reward;
        [FormerlySerializedAs("cam"), SerializeField] private Camera view;

        private readonly ActionCadence cadence = new ActionCadence();
        private RoundState round;
        private bool pointerHeld;
        private bool mouseHeld;

        public void Bind(RoundState model) => round = model;

        public void OnPointerDown(PointerEventData pointer)
        {
            pointerHeld = true;
            SyncHeld();
        }

        public void OnPointerUp(PointerEventData pointer)
        {
            pointerHeld = false;
            SyncHeld();
        }

        private void OnDisable()
        {
            pointerHeld = false;
            mouseHeld = false;
            SyncHeld();
        }

        private void SyncHeld()
        {
            bool held = pointerHeld || mouseHeld;
            cadence.SetHeld(held);
            if (!effect) return;
            if (!held) effect.SetActive(false);
            else if (round != null && round.Ammo > 0) effect.SetActive(true);
        }

        private void FixedUpdate() => cadence.Tick();

        private void Update()
        {
            if (!Application.isMobilePlatform && Input.touchCount == 0)
            {
                bool lockedFire = Cursor.lockState == CursorLockMode.Locked && Input.GetMouseButton(0);
                if (lockedFire != mouseHeld)
                {
                    mouseHeld = lockedFire;
                    SyncHeld();
                }
            }
            if (round.Ammo <= 0) effect.SetActive(false);
            if (!cadence.TryConsume(round)) return;

            var origin = view.transform;
            if (Physics.Raycast(origin.position, origin.forward, out var hit, 25f,
                    Physics.DefaultRaycastLayers, QueryTriggerInteraction.Collide))
            {
                var enemy = hit.collider.GetComponentInParent<EnemyFollower>();
                if (enemy != null) enemy.ApplyHit(hit.point, reward);
            }
        }
    }
}
