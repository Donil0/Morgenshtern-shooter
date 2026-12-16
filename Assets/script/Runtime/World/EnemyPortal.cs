using Morgen.Core;
using UnityEngine;
using UnityEngine.Serialization;

namespace Morgen
{
    public sealed class EnemyPortal : MonoBehaviour, ISceneBinding<RoundState>
    {
        [FormerlySerializedAs("morgen"), SerializeField] private GameObject enemyPrefab;
        [FormerlySerializedAs("hero"), SerializeField] private Transform player;

        private RoundState round;

        public void Bind(RoundState model) => round = model;

        private System.Collections.IEnumerator Start()
        {
            while (true)
            {
                var enemy = Instantiate(enemyPrefab, transform.position, Quaternion.identity);
                enemy.GetComponent<EnemyFollower>().Initialize(round, player);
                yield return new WaitForSeconds(Random.Range(20f, 50f));
            }
        }

        private void Update()
        {
            transform.Rotate(0, 0, -1);
            transform.eulerAngles = new Vector3(0, player.eulerAngles.y, transform.eulerAngles.z);
        }
    }
}
