using Morgen.Core;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.Serialization;

namespace Morgen
{
    public sealed class EnemyFollower : MonoBehaviour
    {
        [FormerlySerializedAs("x"), SerializeField] private GameObject coinPrefab;

        private NavMeshAgent agent;
        private Transform player;
        private Transform healthBar;
        private RoundState round;

        public void Initialize(RoundState model, Transform target)
        {
            round = model;
            player = target;
            agent = GetComponent<NavMeshAgent>();
            healthBar = transform.GetChild(0);
        }

        private void Update()
        {
            if (round == null) return;
            bool moving = round.Phase == TimePhase.Normal;
            if (agent.enabled != moving) agent.enabled = moving;
            if (!moving || !agent.isOnNavMesh) return;

            var destination = player.position;
            destination.y = transform.position.y;
            agent.SetDestination(destination);
        }

        public void ApplyHit(Vector3 point, GameObject reward)
        {
            healthBar.localScale -= new Vector3(0.2f, 0, 0);
            if (healthBar.localScale.x >= 0) return;
            PickupSpawner.Spawn(reward != null ? reward : coinPrefab, point);
            Destroy(gameObject);
        }

        private void OnTriggerEnter(Collider other)
        {
            if (other.gameObject.tag == Tags.Player) Destroy(gameObject);
        }
    }
}
