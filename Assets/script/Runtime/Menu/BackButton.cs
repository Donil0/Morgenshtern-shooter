using UnityEngine;
using UnityEngine.Serialization;

namespace Morgen
{
    public sealed class BackButton : ReleaseButton
    {
        [FormerlySerializedAs("c"), SerializeField] private GameObject mainPanel;
        [FormerlySerializedAs("cm"), SerializeField] private GameObject currentPanel;

        protected override void Release()
        {
            mainPanel.SetActive(true);
            currentPanel.SetActive(false);
        }
    }
}
