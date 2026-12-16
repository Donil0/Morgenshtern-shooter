using Morgen.Core;
using UnityEngine;
using UnityEngine.UI;

namespace Morgen
{
    public sealed class AmmoBar : MonoBehaviour, ISceneBinding<RoundState>
    {
        private RoundState round;
        private Image bar;

        public void Bind(RoundState model)
        {
            round = model;
            bar = GetComponent<Image>();
            round.AmmoChanged += Render;
            Render(round.Ammo);
        }

        private void Render(int value) => bar.fillAmount = (float)value / RoundState.Capacity;

        private void OnDestroy()
        {
            if (round != null) round.AmmoChanged -= Render;
        }
    }
}
