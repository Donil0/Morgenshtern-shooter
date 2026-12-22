using Morgen.Core;
using UnityEngine;
using UnityEngine.Serialization;

namespace Morgen
{
    public sealed class PlayerController : MonoBehaviour
    {
        [FormerlySerializedAs("time"), SerializeField] private GameObject freezePrefab;
        [FormerlySerializedAs("patr"), SerializeField] private GameObject refillPrefab;
        [FormerlySerializedAs("zwdr"), SerializeField] private GameObject countdownObject;
        [FormerlySerializedAs("zawardo"), SerializeField] private AudioSource freezeSound;
        [FormerlySerializedAs("patro"), SerializeField] private AudioSource refillSound;
        [FormerlySerializedAs("coin"), SerializeField] private AudioSource coinSound;
        [FormerlySerializedAs("morgen"), SerializeField] private AudioSource damageSound;
        [SerializeField] private AudioSource healSound;
        [FormerlySerializedAs("zaw"), SerializeField] private Transform outerRing;
        [FormerlySerializedAs("zaw1"), SerializeField] private Transform innerRing;
        [FormerlySerializedAs("cam"), SerializeField] private Transform cameraTransform;
        [FormerlySerializedAs("camra"), SerializeField] private Camera playerCamera;

        [SerializeField] private MovementSettings movement = new MovementSettings();
        [SerializeField] private WalkSettings walking = new WalkSettings();

        private FirstPersonWalk walk;
        private readonly RoundState round = new RoundState();
        private readonly StickState stick = new StickState();
        private PlayerMotion motion;
        private FreezeVisuals visuals;

        private void Awake()
        {
            walk = new FirstPersonWalk(cameraTransform, GetComponent<CapsuleCollider>(), walking, movement);
            motion = new PlayerMotion(transform, cameraTransform, stick, movement);
            visuals = new FreezeVisuals(outerRing, innerRing, playerCamera);
            round.Finished += RoundExit.ReturnToMenu;
            SceneBindings.Bind(gameObject.scene, round);
            SceneBindings.Bind(gameObject.scene, stick);
        }

        private void OnDestroy() => round.Finished -= RoundExit.ReturnToMenu;

        private void FixedUpdate()
        {
            walk.BeforeMove(transform.position);
            motion.Move(Time.fixedDeltaTime);
        }

        private void LateUpdate() => walk.Render(transform.position, Time.deltaTime, !round.IsOver);
        private void OnDisable()
        {
            stick.SetKeyboard(0f, 0f, false);
            walk?.ResetPose();
        }

        private void Update()
        {
            if (round.IsOver)
            {
                stick.SetKeyboard(0f, 0f, false);
                motion.Tilt();
            }
            else if (!Application.isMobilePlatform)
            {
                float x = (Input.GetKey(KeyCode.D) ? 1f : 0f) - (Input.GetKey(KeyCode.A) ? 1f : 0f);
                float y = (Input.GetKey(KeyCode.W) ? 1f : 0f) - (Input.GetKey(KeyCode.S) ? 1f : 0f);
                bool shift = Input.GetKey(KeyCode.LeftShift) || Input.GetKey(KeyCode.RightShift);
                stick.SetKeyboard(x, y, shift);
            }
            visuals.Render(round.Phase);
        }

        private void OnTriggerEnter(Collider other)
        {
            if (other.GetComponentInParent<EnemyFollower>() == null && other.gameObject.tag != Tags.Enemy) return;
            round.TakeDamage();
            damageSound.Play();
        }

        private void OnCollisionEnter(Collision collision)
        {
            var other = collision.gameObject;
            bool isMedkit = other.TryGetComponent<MedkitPickup>(out _);
            if (!isMedkit && !other.TryGetComponent<Collectible>(out _)) return;

            var kind = PickupClassifier.Classify(
                other.name,
                other.tag,
                isMedkit,
                freezePrefab != null ? freezePrefab.name : "time",
                refillPrefab != null ? refillPrefab.name : "pula");

            switch (kind)
            {
                case PickupKind.Medkit:
                    round.Heal();
                    if (healSound != null) healSound.Play();
                    break;
                case PickupKind.Freeze:
                    Invoke(nameof(RespawnFreeze), 30f);
                    if (round.Phase == TimePhase.Normal)
                    {
                        freezeSound.Play();
                        Invoke(nameof(BeginExpansion), 2f);
                    }
                    break;
                case PickupKind.Refill:
                    round.Refill();
                    refillSound.Play();
                    Invoke(nameof(RespawnRefill), 10f);
                    break;
                case PickupKind.Coin:
                    round.CollectCoin();
                    coinSound.Play();
                    break;
            }
        }

        private void BeginExpansion()
        {
            round.SetPhase(TimePhase.Expanding);
            Invoke(nameof(BeginFreeze), 1f);
        }

        private void BeginFreeze()
        {
            round.SetPhase(TimePhase.Frozen);
            countdownObject.SetActive(true);
            countdownObject.GetComponent<FreezeCountdown>().Restart();
        }

        private void RespawnFreeze() => PickupSpawner.Respawn(freezePrefab);
        private void RespawnRefill() => PickupSpawner.Respawn(refillPrefab);
    }
}
