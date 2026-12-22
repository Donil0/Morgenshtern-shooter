using Morgen.Core;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.Serialization;

namespace Morgen
{
    public sealed class EnemyFollower : MonoBehaviour
    {
        [FormerlySerializedAs("x"), SerializeField] private GameObject coinPrefab;
        [SerializeField] private GameObject medkitPrefab;
        [SerializeField, Range(0f, 1f)] private float medkitDropChance = RoundState.MedkitDropChance;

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

            var coin = reward != null ? reward : coinPrefab;
            if (medkitPrefab != null && RoundState.ShouldDropMedkit(Random.value, medkitDropChance))
            {
                var offset = transform.right * 0.4f;
                PickupSpawner.Spawn(coin, point - offset);
                PickupSpawner.Spawn(medkitPrefab, point + offset);
            }
            else
            {
                PickupSpawner.Spawn(coin, point);
            }
            Destroy(gameObject);
        }

        private void OnTriggerEnter(Collider other)
        {
            if (other.GetComponentInParent<PlayerController>() != null || other.gameObject.tag == Tags.Player)
                Destroy(gameObject);
        }
    }
}
