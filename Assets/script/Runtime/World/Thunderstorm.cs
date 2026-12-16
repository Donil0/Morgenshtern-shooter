using Morgen.Core;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace Morgen
{
    public sealed class Thunderstorm : MonoBehaviour, ISceneBinding<RoundState>
    {
        [SerializeField] private Light sceneLight;
        [SerializeField] private Camera view;
        [SerializeField] private RainField rain;
        [SerializeField] private AudioSource rainfall;
        [SerializeField] private AudioSource thunder;
        [SerializeField] private LineRenderer bolt;
        [SerializeField] private LineRenderer branch;
        [SerializeField] private Vector2 strikeInterval = new Vector2(17f, 30f);
        [SerializeField] private Vector2 thunderDelay = new Vector2(0.65f, 1.65f);
        [SerializeField, Min(0f)] private float flashIntensity = 1.65f;
        [SerializeField] private Color rainHaze = new Color(0.18f, 0.23f, 0.31f);
        [SerializeField, Min(0f)] private float hazeDensity = 0.019f;

        private static readonly Color Lightning = new Color(0.78f, 0.88f, 1f);
        private const float FlashDuration = 0.58f;
        private readonly Vector3[] trunk = new Vector3[12];
        private readonly Vector3[] fork = new Vector3[6];
        private readonly System.Random random = new System.Random();
        private RoundState round;
        private bool frozen;
        private float timeToStrike;
        private float timeToThunder = -1f;
        private float flashAge;
        private float daylight;
        private Color daylightColor;
        private bool previousFog;
        private FogMode previousFogMode;
        private Color previousFogColor;
        private float previousFogDensity;

        public void Bind(RoundState model)
        {
            if (round != null) round.PhaseChanged -= SetTimePhase;
            round = model;
            round.PhaseChanged += SetTimePhase;
            SetTimePhase(round.Phase);
        }

        private void SetTimePhase(TimePhase phase)
        {
            bool pause = phase != TimePhase.Normal;
            if (frozen == pause) return;
            frozen = pause;
            if (!isActiveAndEnabled) return;

            if (frozen)
            {
                rainfall.Pause();
                thunder.Pause();
            }
            else
            {
                rainfall.UnPause();
                thunder.UnPause();
            }
        }

        private void OnEnable()
        {
            daylight = sceneLight.intensity;
            daylightColor = sceneLight.color;
            previousFog = RenderSettings.fog;
            previousFogMode = RenderSettings.fogMode;
            previousFogColor = RenderSettings.fogColor;
            previousFogDensity = RenderSettings.fogDensity;
            RenderSettings.fog = true;
            RenderSettings.fogMode = FogMode.ExponentialSquared;
            RenderSettings.fogColor = rainHaze;
            RenderSettings.fogDensity = hazeDensity;
            timeToStrike = Between(4f, 6f);
            timeToThunder = -1f;
            flashAge = FlashDuration;
            SetFlash(0f);
            rainfall.Play();
            if (frozen) rainfall.Pause();
        }

        private void Update()
        {
            if (frozen) return;
            float dt = Time.deltaTime;
            rain.Advance(dt);
            if (timeToThunder >= 0f)
            {
                timeToThunder -= dt;
                if (timeToThunder <= 0f)
                {
                    timeToThunder = -1f;
                    thunder.Play();
                }
            }

            timeToStrike -= dt;
            if (timeToStrike <= 0f)
            {
                Strike();
                return;
            }

            if (flashAge >= FlashDuration) return;
            flashAge = Mathf.Min(flashAge + dt, FlashDuration);
            // Fast rise and soft decay. One pulse per strike.
            float rise = Mathf.SmoothStep(0f, 1f, flashAge / 0.06f);
            float fall = 1f - Mathf.SmoothStep(0f, 1f, (flashAge - 0.06f) / (FlashDuration - 0.06f));
            SetFlash(rise * fall * fall);
        }

        private void Strike()
        {
            MakeBolt();
            flashAge = 0f;
            timeToStrike = Between(strikeInterval.x, strikeInterval.y);
            thunder.pitch = Between(0.91f, 1.05f);
            timeToThunder = Between(thunderDelay.x, thunderDelay.y);
            SetFlash(0f);
        }

        private void MakeBolt()
        {
            Vector3 eye = view.transform.position;
            Vector3 forward = Vector3.ProjectOnPlane(view.transform.forward, Vector3.up).normalized;
            if (forward.sqrMagnitude < 0.01f) forward = Vector3.forward;
            Vector3 bearing = Quaternion.AngleAxis(Between(-19f, 19f), Vector3.up) * forward;
            Vector3 endpoint = eye + bearing * Between(23f, 33f);
            endpoint.x = Mathf.Clamp(endpoint.x, -40f, 16f);
            endpoint.z = Mathf.Clamp(endpoint.z, -42f, 13f);
            endpoint.y = Between(-7f, -3f);

            Vector3 top = endpoint + new Vector3(Between(-3f, 3f), 0f, Between(-2f, 2f));
            top.y = 17.8f;
            BuildLine(trunk, top, endpoint, 1.35f);
            var forkEnd = trunk[4] + new Vector3(Between(3f, 6f), -7f, Between(-2f, 2f));
            BuildLine(fork, trunk[4], forkEnd, 0.76f);
            bolt.SetPositions(trunk);
            branch.SetPositions(fork);
        }

        private void BuildLine(Vector3[] points, Vector3 start, Vector3 end, float jitter)
        {
            points[0] = start;
            points[points.Length - 1] = end;
            for (int i = 1; i < points.Length - 1; i++)
            {
                float t = (float)i / (points.Length - 1);
                var center = Vector3.Lerp(start, end, t);
                points[i] = center + new Vector3(Between(-jitter, jitter), 0f, Between(-jitter, jitter));
            }
        }

        private void SetFlash(float amount)
        {
            sceneLight.intensity = daylight + flashIntensity * amount;
            sceneLight.color = Color.Lerp(daylightColor, Lightning, amount * 0.75f);
            RenderSettings.fogColor = Color.Lerp(rainHaze, new Color(0.33f, 0.39f, 0.51f), amount * 0.65f);
            rain.SetFlash(amount);

            float opacity = Mathf.SmoothStep(0f, 1f, (amount - 0.16f) / 0.67f);
            bolt.enabled = branch.enabled = opacity > 0.01f;
            bolt.startColor = new Color(0.8f, 0.92f, 1f, opacity);
            bolt.endColor = new Color(0.86f, 0.96f, 1f, opacity * 0.78f);
            branch.startColor = bolt.startColor;
            branch.endColor = new Color(0.84f, 0.92f, 1f, opacity * 0.32f);
        }

        private float Between(float minimum, float maximum) =>
            Mathf.Lerp(minimum, maximum, (float)random.NextDouble());

        private void OnDisable()
        {
            if (rainfall) rainfall.Stop();
            if (thunder) thunder.Stop();
            if (sceneLight)
            {
                sceneLight.intensity = daylight;
                sceneLight.color = daylightColor;
            }
            if (rain) rain.SetFlash(0f);
            if (bolt) bolt.enabled = false;
            if (branch) branch.enabled = false;
            if (gameObject.scene != SceneManager.GetActiveScene()) return;
            RenderSettings.fog = previousFog;
            RenderSettings.fogMode = previousFogMode;
            RenderSettings.fogColor = previousFogColor;
            RenderSettings.fogDensity = previousFogDensity;
        }

        private void OnDestroy()
        {
            if (round != null) round.PhaseChanged -= SetTimePhase;
        }
    }
}
