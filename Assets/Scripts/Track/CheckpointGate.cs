using SkyRun.Events;
using SkyRun.Flight;
using UnityEngine;

namespace SkyRun.Track
{
    /// <summary>
    /// Sequential checkpoint ring gate placed along the SkyRun spline.
    /// Also serves as a safe aerial respawn anchor.
    /// </summary>
    [RequireComponent(typeof(Collider))]
    public class CheckpointGate : MonoBehaviour
    {
        [Header("Gate Configuration")]
        [SerializeField] private int checkpointIndex;
        [SerializeField] private double splinePercent;
        [SerializeField] private Vector3 respawnLocalOffset = Vector3.zero;

        [Header("Visual Feedback & Burst")]
        [SerializeField] private Renderer gateRenderer;
        [SerializeField] private ParticleSystem passBurstVfx;
        [SerializeField] private float ringPassSpeedBurst = 12f;
        [SerializeField] private float ringPassBurstDuration = 0.6f;
        [SerializeField] private Color activeColor = new Color(0.1f, 0.95f, 1f, 1f);
        [SerializeField] private Color inactiveColor = new Color(1f, 1f, 1f, 0.35f);
        [SerializeField] private float activePulseAmplitude = 0.06f;
        [SerializeField] private float activePulseSpeed = 4.5f;

        private TrackProgressManager manager;
        private MaterialPropertyBlock propBlock;
        private Vector3 baseScale = Vector3.one;
        private bool isNextTarget;
        private static readonly int ColorId = Shader.PropertyToID("_Color");
        private static readonly int BaseColorId = Shader.PropertyToID("_BaseColor");

        public int CheckpointIndex => checkpointIndex;
        public double SplinePercent => splinePercent;

        private void Awake()
        {
            baseScale = transform.localScale;
        }

        private void Update()
        {
            if (!isNextTarget || activePulseAmplitude <= 0f) return;

            float pulse = 1f + Mathf.Sin(Time.time * activePulseSpeed) * activePulseAmplitude;
            transform.localScale = baseScale * pulse;
        }

        public void Initialize(TrackProgressManager owner, int index, double percent)
        {
            manager = owner;
            checkpointIndex = index;
            splinePercent = percent;

            Collider col = GetComponent<Collider>();
            if (col != null)
            {
                col.isTrigger = true;
            }
        }

        public void SetAsNextTarget(bool isNext)
        {
            isNextTarget = isNext;
            if (!isNext)
            {
                transform.localScale = baseScale;
            }

            if (gateRenderer == null) return;
            if (propBlock == null) propBlock = new MaterialPropertyBlock();

            Color targetColor = isNext ? activeColor : inactiveColor;
            gateRenderer.GetPropertyBlock(propBlock);
            propBlock.SetColor(ColorId, targetColor);
            propBlock.SetColor(BaseColorId, targetColor);
            gateRenderer.SetPropertyBlock(propBlock);
        }

        public RespawnAnchorData GetRespawnAnchor()
        {
            Vector3 safePos = transform.TransformPoint(respawnLocalOffset);
            return new RespawnAnchorData(0, checkpointIndex, splinePercent, safePos, transform.rotation);
        }

        public void PlayPassBurst()
        {
            if (passBurstVfx != null)
            {
                passBurstVfx.Play();
            }

            if (ringPassSpeedBurst > 0f)
            {
                SkyRunHazardEvents.RaiseImpulseTriggered(new TrackImpulseData(
                    0,
                    TrackZoneType.RingPassBurst,
                    ringPassSpeedBurst,
                    ringPassBurstDuration,
                    0.15f,
                    Vector3.zero,
                    transform.position
                ));
            }
        }

        private void OnTriggerEnter(Collider other)
        {
            if (manager == null) return;
            if (other.GetComponentInParent<SkyRunFlightController>() == null) return;

            manager.NotifyGateEntered(this);
        }

#if UNITY_EDITOR
        private void OnDrawGizmosSelected()
        {
            Gizmos.color = Color.green;
            Vector3 safePos = transform.TransformPoint(respawnLocalOffset);
            Gizmos.DrawWireSphere(safePos, 1.5f);
            Gizmos.DrawRay(safePos, transform.forward * 6f);
        }
#endif
    }
}
