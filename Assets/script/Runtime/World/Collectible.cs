using UnityEngine;

namespace Morgen
{
    public sealed class Collectible : MonoBehaviour
    {
        private void OnCollisionEnter(Collision collision)
        {
            if (collision.gameObject.GetComponentInParent<PlayerController>() != null
                || collision.gameObject.tag == Tags.Player)
                Destroy(gameObject);
        }
    }
}
