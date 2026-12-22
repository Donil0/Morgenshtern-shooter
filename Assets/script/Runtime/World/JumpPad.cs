using UnityEngine;
using UnityEngine.Serialization;

namespace Morgen
{
    public sealed class JumpPad : MonoBehaviour
    {
        [FormerlySerializedAs("x"), SerializeField] private GameObject player;

        private float verticalSpeed = 2f;

        private void Update()
        {
            transform.Translate(0, verticalSpeed * Time.deltaTime, 0);
            if (transform.position.y > -12.12f) verticalSpeed = -2f;
            if (transform.position.y < -12.43f) verticalSpeed = 2f;
        }

        private void OnTriggerEnter(Collider other)
        {
            if (other.GetComponentInParent<PlayerController>() == null && other.gameObject.tag != Tags.Player) return;
            var direction = new Vector3(Random.Range(-1f, 1f), 2, Random.Range(-1f, 1f));
            player.GetComponent<Rigidbody>().AddForce(direction * 12f, ForceMode.Impulse);
        }
    }
}
