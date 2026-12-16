using Morgen.Core;
using UnityEngine;
using UnityEngine.Serialization;
using UnityEngine.UI;

namespace Morgen
{
    public sealed class CityShop : ReleaseButton, ISceneBinding<CityProgress>
    {
        [FormerlySerializedAs("negg"), SerializeField] private GameObject storePanel;
        [FormerlySerializedAs("gg"), SerializeField] private GameObject completionPanel;

        private CityProgress progress;
        private Text cityName;
        private Text price;

        public void Bind(CityProgress model)
        {
            progress = model;
            progress.Changed += MarkDirty;
            cityName = transform.GetChild(0).GetComponent<Text>();
            price = transform.GetChild(1).GetComponent<Text>();
        }

        // Wait until the panel switch in MenuButton has completed.
        private bool dirty;

        private void OnEnable() => dirty = true;

        private void MarkDirty() => dirty = true;

        private void OnDestroy()
        {
            if (progress != null) progress.Changed -= MarkDirty;
        }

        private void Update()
        {
            if (!dirty || progress == null) return;
            dirty = false;
            if (progress.IsComplete)
            {
                completionPanel.SetActive(true);
                storePanel.SetActive(false);
                return;
            }

            cityName.text = progress.Next.Name;
            price.text = progress.Next.Price.ToString();
        }

        protected override void Release() => progress.TryBuyNext();
    }
}
