using Morgen.Core;
using UnityEngine;
using UnityEngine.Serialization;

namespace Morgen
{
    public sealed class FreezeCountdown : MonoBehaviour, ISceneBinding<RoundState>
    {
        [FormerlySerializedAs("z"), SerializeField] private AudioSource resumeSound;

        private RoundState round;
        private readonly FreezeTimer timer = new FreezeTimer();

        public void Bind(RoundState model) => round = model;
        public void Restart() => timer.Restart();

        private void FixedUpdate()
        {
            if (!timer.Tick()) return;
            round.SetPhase(TimePhase.Normal);
            resumeSound.Play();
            gameObject.SetActive(false);
        }
    }
}
