using SkyRun.Events;
using SkyRun.Flight;
using UnityEngine;
using UnityEngine.Events;

namespace SkyRun.Pickups
{
    /// <summary>
    /// Pre-placed, Inspector-configurable collectable or powerup node.
    /// Zero runtime instantiation; includes tactile wave-bobbing and collect pop-burst juice.
    /// </summary>
    [RequireComponent(typeof(Collider))]
    public class PickupNode : MonoBehaviour
    {
        [Header("Pickup Configuration")]
        [SerializeField] private PickupCategory category = PickupCategory.Coin;
        [SerializeField] private SkyRunPowerupType powerupType = SkyRunPowerupType.None;
        [SerializeField] private int collectableValue = 1;

        [Header("Respawn Behavior")]
        [Tooltip("If > 0, node automatically re-enables after this delay. If <= 0, stays collected.")]
        [SerializeField] private float respawnDelay = 8f;

        [Header("Scene References")]
        [SerializeField] private GameObject visualRoot;
        [SerializeField] private ParticleSystem collectBurstVfx;

        [Header("Idle & Collect Animation")]
        [SerializeField] private bool animateIdle = true;
        [SerializeField] private float spinSpeed = 120f;
        [SerializeField] private float bobAmplitude = 0.45f;
        [SerializeField] private float bobFrequency = 2.6f;
        [SerializeField] private float collectAnimDuration = 0.22f;
        [SerializeField] private float collectPopHeight = 2.2f;
        [SerializeField] private float collectSpinMultiplier = 8f;

        private Collider triggerCollider;
        private bool isAvailable = true;
        private bool isPlayingCollectAnim;
        private float collectAnimElapsed;
        private float respawnTimer;
        private float bobPhaseOffset;
        private Vector3 initialVisualLocalPos;
        private Vector3 initialVisualLocalScale = Vector3.one;

        public PickupCategory Category => category;
        public SkyRunPowerupType PowerupType => powerupType;
        public bool IsAvailable => isAvailable;

        [SerializeField] public UnityEvent OnPickup;
        private void Awake()
        {
            triggerCollider = GetComponent<Collider>();
            if (triggerCollider != null)
            {
                triggerCollider.isTrigger = true;
            }

            Vector3 p = transform.position;
            bobPhaseOffset = (p.x + p.z) * 0.08f;

            if (visualRoot != null)
            {
                initialVisualLocalPos = visualRoot.transform.localPosition;
                initialVisualLocalScale = visualRoot.transform.localScale;
            }
        }

        private void Update()
        {
            float dt = Time.deltaTime;

            if (isPlayingCollectAnim && visualRoot != null)
            {
                collectAnimElapsed += dt;
                float t = Mathf.Clamp01(collectAnimElapsed / Mathf.Max(0.05f, collectAnimDuration));

                float popCurve = Mathf.Sin(t * Mathf.PI * 0.5f);
                float scaleCurve = t < 0.35f
                    ? Mathf.Lerp(1f, 1.45f, t / 0.35f)
                    : Mathf.Lerp(1.45f, 0f, (t - 0.35f) / 0.65f);

                Transform vt = visualRoot.transform;
                vt.localPosition = initialVisualLocalPos + Vector3.up * (popCurve * collectPopHeight);
                vt.localScale = initialVisualLocalScale * scaleCurve;
                vt.Rotate(0f, spinSpeed * collectSpinMultiplier * dt, 0f, Space.Self);

                if (t >= 1f)
                {
                    isPlayingCollectAnim = false;
                    visualRoot.SetActive(false);
                    RestoreVisualTransform();
                }
            }

            if (!isAvailable)
            {
                if (respawnDelay > 0f)
                {
                    respawnTimer -= dt;
                    if (respawnTimer <= 0f)
                    {
                        SetAvailable(true);
                    }
                }
                return;
            }

            if (animateIdle && visualRoot != null)
            {
                Transform vt = visualRoot.transform;
                vt.Rotate(0f, spinSpeed * dt, 0f, Space.Self);

                if (bobAmplitude > 0.001f)
                {
                    float yOffset = Mathf.Sin(Time.time * bobFrequency + bobPhaseOffset) * bobAmplitude;
                    vt.localPosition = initialVisualLocalPos + Vector3.up * yOffset;
                }
            }
        }

        private void OnTriggerEnter(Collider other)
        {
            if (!isAvailable) return;
            if (other.GetComponentInParent<SkyRunFlightController>() == null) return;

            Collect();
        }

        public void Collect()
        {
            if (!isAvailable) return;

            if (OnPickup != null) OnPickup.Invoke();

            isAvailable = false;
            if (triggerCollider != null) triggerCollider.enabled = false;
            respawnTimer = respawnDelay;

            if (collectBurstVfx != null) collectBurstVfx.Play();

            if (visualRoot != null && collectAnimDuration > 0.01f)
            {
                isPlayingCollectAnim = true;
                collectAnimElapsed = 0f;
            }
            else if (visualRoot != null)
            {
                visualRoot.SetActive(false);
            }

            Vector3 pos = transform.position;
            if (category == PickupCategory.Powerup)
            {
                SkyRunPickupEvents.RaisePowerupPickedUp(new PowerupPickedUpData(0, 0, powerupType, pos));
            }
            else
            {
                SkyRunPickupEvents.RaiseCollectablePickedUp(new CollectablePickedUpData(0, 0, category, collectableValue, pos));
            }
        }

        public void ResetNode()
        {
            respawnTimer = 0f;
            isPlayingCollectAnim = false;
            SetAvailable(true);
        }

        private void SetAvailable(bool available)
        {
            isAvailable = available;
            isPlayingCollectAnim = false;
            if (triggerCollider != null) triggerCollider.enabled = available;
            if (visualRoot != null)
            {
                RestoreVisualTransform();
                visualRoot.SetActive(available);
            }
        }

        private void RestoreVisualTransform()
        {
            if (visualRoot == null) return;
            visualRoot.transform.localPosition = initialVisualLocalPos;
            visualRoot.transform.localScale = initialVisualLocalScale;
        }
    }
}
