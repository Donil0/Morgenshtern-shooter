using Morgen.Core;
using UnityEngine;

namespace Morgen
{
    internal sealed class FreezeVisuals
    {
        private readonly Transform outer;
        private readonly Transform inner;
        private readonly Camera camera;

        public FreezeVisuals(Transform outer, Transform inner, Camera camera)
        {
            this.outer = outer;
            this.inner = inner;
            this.camera = camera;
        }

        // Intentionally frame based to match the original camera and overlay animation.
        public void Render(TimePhase phase)
        {
            int direction = phase == TimePhase.Expanding ? 1 : phase == TimePhase.Frozen ? -1 : 0;
            if (direction != 0)
            {
                outer.localScale += new Vector3(1, 1, 0) * direction;
                inner.localScale += new Vector3(0.6f, 0.6f, 0) * direction;
                camera.fieldOfView += 2f * direction;
            }
            if (camera.fieldOfView <= 60f) camera.fieldOfView = 60f;
            if (outer.localScale.x <= 0) outer.localScale = Vector3.zero;
            if (inner.localScale.x <= 0) inner.localScale = Vector3.zero;
        }
    }
}
