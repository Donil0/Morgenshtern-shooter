using Morgen.Core;
using UnityEngine;
using UnityEngine.UI;

namespace Morgen
{
    public sealed class HealthBar : MonoBehaviour, ISceneBinding<RoundState>
    {
        private RoundState round;
        private Image bar;

        public void Bind(RoundState model)
        {
            round = model;
            bar = GetComponent<Image>();
            round.HealthChanged += Render;
            Render(round.Health);
        }

        private void Render(int value) => bar.fillAmount = (float)value / RoundState.StartingHealth;

        private void OnDestroy()
        {
            if (round != null) round.HealthChanged -= Render;
        }
    }
}
