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
        private void OnDisable() => walk?.ResetPose();

        private void Update()
        {
            if (round.IsOver) motion.Tilt();
            visuals.Render(round.Phase);
        }

        private void OnTriggerEnter(Collider other)
        {
            if (other.gameObject.tag != Tags.Enemy) return;
            round.TakeDamage();
            damageSound.Play();
        }

        private void OnCollisionEnter(Collision collision)
        {
            switch (collision.gameObject.tag)
            {
                case Tags.Freeze:
                    Invoke(nameof(RespawnFreeze), 30f);
                    if (round.Phase == TimePhase.Normal)
                    {
                        freezeSound.Play();
                        Invoke(nameof(BeginExpansion), 2f);
                    }
                    break;
                case Tags.Refill:
                    round.Refill();
                    refillSound.Play();
                    Invoke(nameof(RespawnRefill), 10f);
                    break;
                case Tags.Coin:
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
