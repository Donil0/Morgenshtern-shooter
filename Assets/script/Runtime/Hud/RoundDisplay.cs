using Morgen.Core;
using UnityEngine;
using UnityEngine.Serialization;
using UnityEngine.UI;

namespace Morgen
{
    public sealed class RoundDisplay : MonoBehaviour, ISceneBinding<RoundState>
    {
        [FormerlySerializedAs("m"), SerializeField] private AudioSource music;

        private RoundState round;
        private Text label;

        public void Bind(RoundState model)
        {
            round = model;
            label = GetComponent<Text>();
            round.CoinsChanged += Render;
            round.PhaseChanged += UpdateMusic;
            Render(round.Coins);
            UpdateMusic(round.Phase);
        }

        private void Render(int value) => label.text = "coin: " + value;
        private void UpdateMusic(TimePhase phase)
        {
            // RoundFade takes over the same source when the round ends.
            if (!round.IsOver) music.volume = phase == TimePhase.Normal ? 1 : 0;
        }

        private void OnDestroy()
        {
            if (round == null) return;
            round.CoinsChanged -= Render;
            round.PhaseChanged -= UpdateMusic;
        }
    }
}
