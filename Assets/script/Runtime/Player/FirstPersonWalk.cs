using Morgen.Core;
using UnityEngine;

namespace Morgen
{
    [System.Serializable]
    public sealed class WalkSettings
    {
        [Tooltip("Camera displacement only. Zero keeps a level view at the original eye height.")]
        [Range(0f, 1.5f)] public float cameraMotion = 1f;
        [Range(0f, 1.5f)] public float modelMotion = 1f;
        [Tooltip("Metres per footfall at full walking speed.")]
        [Range(0.8f, 2.4f)] public float walkStep = 1.82f;
        [Tooltip("Metres per footfall at full sprint speed.")]
        [Range(1.2f, 3f)] public float runStep = 2.26f;
    }

    internal sealed class FirstPersonWalk
    {
        private readonly WalkSettings settings;
        private readonly WalkCycle cycle;
        private readonly Transform camera;
        private readonly Vector3 rest;
        private readonly Transform modelPivot;
        private readonly CapsuleCollider capsule;
        private Vector3 previousPosition;
        private Vector3 lastRendered;
        private bool grounded;

        public FirstPersonWalk(Transform camera, CapsuleCollider capsule, WalkSettings settings, MovementSettings movement)
        {
            this.camera = camera;
            this.capsule = capsule;
            this.settings = settings;
            cycle = new WalkCycle(movement);
            rest = camera.localPosition;
            previousPosition = lastRendered = capsule.transform.position;

            // A separate parent leaves all authored Animator curves and model offsets intact.
            var model = camera.GetComponentInChildren<AmmoAnimator>(true);
            if (model == null || model.transform.parent != camera) return;
            modelPivot = new GameObject("First Person Motion").transform;
            modelPivot.SetParent(camera, false);
            model.transform.SetParent(modelPivot, false);
        }

        public void BeforeMove(Vector3 position)
        {
            previousPosition = position;
            var bounds = capsule.bounds;
            float radius = bounds.extents.x * 0.8f;
            grounded = Physics.SphereCast(bounds.center, radius, Vector3.down, out var hit,
                bounds.extents.y - radius + 0.065f, Physics.DefaultRaycastLayers, QueryTriggerInteraction.Ignore)
                && hit.normal.y > 0.5f;
        }

        public void Render(Vector3 currentPosition, float dt, bool active)
        {
            // Interpolate the visual follower only. The player still moves at the physics rate.
            float alpha = (float)((Time.timeAsDouble - Time.fixedTimeAsDouble) / Time.fixedDeltaTime);
            var position = Vector3.Lerp(previousPosition, currentPosition, alpha);
            var delta = position - lastRendered;
            lastRendered = position;

            if (!active)
            {
                ResetPose();
                return;
            }
            var pivot = camera.parent;
            pivot.position = position + Vector3.up;
            if (dt <= 0f) return;

            Vector3 velocity = pivot.InverseTransformDirection(delta) / dt;
            cycle.Advance(dt, velocity.x, velocity.z, velocity.y, grounded, settings.walkStep, settings.runStep);
            ApplyPose();
        }

        private void ApplyPose()
        {
            float phase = cycle.Phase;
            float weight = cycle.Weight;
            float run = cycle.Run;
            float landing = cycle.Landing;
            float side = Mathf.Sin(phase);
            float step = phase * 2f;
            // A sharper compression and a softer lift, with alternate left/right weight shifts.
            float lift = -Mathf.Cos(step) - 0.14f * Mathf.Cos(step * 2f - 0.45f);
            var offset = new Vector3(
                side * (0.015f * weight + 0.008f * run) - 0.009f * cycle.Strafe,
                lift * (0.023f * weight + 0.013f * run) - 0.048f * landing,
                0.006f * weight * Mathf.Sin(step) - 0.018f * cycle.Surge);
            camera.localPosition = rest + offset * settings.cameraMotion;

            if (!modelPivot) return;
            // The foreground follows with a short phase lag, with more travel than the horizon.
            float swing = Mathf.Sin(phase - 0.32f);
            float dip = Mathf.Cos(step - 0.64f);
            float arc = weight + 0.52f * run;
            var translation = new Vector3(
                0.021f * swing * arc - 0.025f * cycle.Strafe - 0.035f * run,
                -0.019f * dip * arc - 0.042f * run - 0.041f * landing,
                0.012f * Mathf.Sin(step - 0.64f) * arc - 0.05f * cycle.Surge);
            var rotation = new Vector3(
                0.72f * dip * arc + 2.2f * cycle.Surge + 1.6f * landing,
                -0.52f * Mathf.Cos(phase) * arc - 1.1f * cycle.Strafe,
                -1.05f * swing * arc - 2.6f * cycle.Strafe + 4f * run);
            modelPivot.SetLocalPositionAndRotation(translation * settings.modelMotion,
                Quaternion.Euler(rotation * settings.modelMotion));
        }

        public void ResetPose()
        {
            if (camera) camera.localPosition = rest;
            if (modelPivot) modelPivot.SetLocalPositionAndRotation(Vector3.zero, Quaternion.identity);
        }
    }
}
