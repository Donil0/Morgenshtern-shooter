using UnityEngine;

namespace Morgen
{
    internal static class PickupSpawner
    {
        public static void Respawn(GameObject prefab)
        {
            var point = new Vector3(Random.Range(-42.59f, 18.56f), 17.67f, Random.Range(-45.08f, 16.12f));
            Spawn(prefab, point);
        }

        public static void Spawn(GameObject prefab, Vector3 point)
        {
            var rotation = Quaternion.Euler(Random.Range(-360f, 360f),
                Random.Range(-360f, 360f), Random.Range(-360f, 360f));
            Object.Instantiate(prefab, point, rotation);
        }
    }
}
