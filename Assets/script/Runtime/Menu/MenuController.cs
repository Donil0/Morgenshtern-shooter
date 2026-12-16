using Morgen.Core;
using UnityEngine;
using UnityEngine.UI;

namespace Morgen
{
    public sealed class MenuController : MonoBehaviour
    {
        private CityProgress progress;
        private Text label;

        private void Awake()
        {
            label = GetComponent<Text>();
            progress = ProgressStore.Load();
            progress.Changed += OnPurchase;
            SceneBindings.Bind(gameObject.scene, progress);
            Render();
        }

        private void Render() => label.text = "coin: " + progress.Balance;

        private void OnPurchase()
        {
            ProgressStore.Save(progress);
            Render();
        }

        private void OnDestroy()
        {
            if (progress != null) progress.Changed -= OnPurchase;
        }
    }
}
