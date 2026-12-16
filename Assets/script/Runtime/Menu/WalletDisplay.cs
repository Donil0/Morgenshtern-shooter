using Morgen.Core;
using UnityEngine;
using UnityEngine.UI;

namespace Morgen
{
    public sealed class WalletDisplay : MonoBehaviour, ISceneBinding<CityProgress>
    {
        private CityProgress progress;
        private Text label;

        public void Bind(CityProgress model)
        {
            progress = model;
            label = GetComponent<Text>();
            progress.Changed += Render;
            Render();
        }

        private void OnDestroy()
        {
            if (progress != null) progress.Changed -= Render;
        }

        private void Render() => label.text = "coin: " + progress.Balance;
    }
}
