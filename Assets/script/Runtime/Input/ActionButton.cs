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

        public void Bind(RoundState model) => round = model;

        public void OnPointerDown(PointerEventData pointer)
        {
            if (round.Ammo > 0) effect.SetActive(true);
            cadence.SetHeld(true);
        }

        public void OnPointerUp(PointerEventData pointer)
        {
            effect.SetActive(false);
            cadence.SetHeld(false);
        }

        private void FixedUpdate() => cadence.Tick();

        private void Update()
        {
            if (round.Ammo <= 0) effect.SetActive(false);
            if (!cadence.TryConsume(round)) return;

            var origin = view.transform;
            if (Physics.Raycast(origin.position, origin.forward, out var hit, 25f)
                && hit.collider.tag == Tags.Enemy && hit.transform.TryGetComponent<EnemyFollower>(out var enemy))
                enemy.ApplyHit(hit.point, reward);
        }
    }
}
