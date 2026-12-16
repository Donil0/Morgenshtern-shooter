using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.Serialization;

namespace Morgen
{
    public sealed class IntroSequence : MonoBehaviour
    {
        [FormerlySerializedAs("x"), SerializeField] private GameObject secondLogo;
        [FormerlySerializedAs("xe"), SerializeField] private Transform movingLogo;
        [FormerlySerializedAs("a"), SerializeField] private AudioSource audioSource;

        private float volume = 6f;

        private void Start() => Invoke(nameof(ShowSecondLogo), 2.5f);

        private void FixedUpdate()
        {
            movingLogo.Translate(0.5f, 0, 0);
            audioSource.volume = volume;
            volume -= 0.02f;
            if (audioSource.volume <= 0) SceneManager.LoadScene(SceneNames.Menu);
        }

        private void ShowSecondLogo()
        {
            movingLogo.position = new Vector3(100, 100, 100);
            secondLogo.SetActive(true);
        }
    }
}
