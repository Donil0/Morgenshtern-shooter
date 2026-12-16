using Morgen.Core;
using UnityEngine;

namespace Morgen
{
    public sealed class AmmoAnimator : MonoBehaviour, ISceneBinding<RoundState>
    {
        private RoundState round;
        private Animator animator;
        private static readonly int HasAmmo = Animator.StringToHash("lola");

        public void Bind(RoundState model)
        {
            round = model;
            animator = GetComponent<Animator>();
            round.AmmoChanged += Render;
        }

        private void Start() => Render(round.Ammo);
        private void Render(int value) => animator.SetBool(HasAmmo, value > 0);

        private void OnDestroy()
        {
            if (round != null) round.AmmoChanged -= Render;
        }
    }
}
