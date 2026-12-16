using Morgen.Core;
using UnityEngine;
using UnityEngine.Serialization;
using UnityEngine.UI;

namespace Morgen
{
    public sealed class RoundFade : MonoBehaviour, ISceneBinding<RoundState>
    {
        [FormerlySerializedAs("gun"), SerializeField] private GameObject heldItem;
        [FormerlySerializedAs("joj"), SerializeField] private GameObject stick;
        [FormerlySerializedAs("but"), SerializeField] private GameObject actionButton;
        [FormerlySerializedAs("cam"), SerializeField] private GameObject lookArea;
        [FormerlySerializedAs("m"), SerializeField] private AudioSource music;

        private RoundState round;
        private Image curtain;
        private bool fading;

        public void Bind(RoundState model)
        {
            round = model;
            curtain = GetComponent<Image>();
        }

        private void Update()
        {
            if (!round.IsOver || round.IsFinished) return;
            if (!fading)
            {
                fading = true;
                music.volume = 0;
                heldItem.SetActive(false);
                stick.SetActive(false);
                actionButton.SetActive(false);
                lookArea.SetActive(false);
            }

            curtain.color += new Color(0, 0, 0, 0.5f * Time.deltaTime);
            if (curtain.color.a >= 1f) round.Finish();
        }
    }
}
