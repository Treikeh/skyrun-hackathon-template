using SkyRun.Events;
using SkyRun.Flight;
using UnityEngine;

namespace SkyRun.Hazards
{
    /// <summary>
    /// Pre-placed, Inspector-configurable environmental boost or hazard zone:
    /// BoostPad, SlipstreamLane, WindTunnel, or TurbulenceZone.
    /// </summary>
    [RequireComponent(typeof(Collider))]
    public class TrackZone : MonoBehaviour
    {
        [Header("Zone Configuration")]
        [SerializeField] private TrackZoneType zoneType = TrackZoneType.BoostPad;
        [Tooltip("True for one-shot triggers (e.g. BoostPad). False for continuous enter/exit zones (e.g. Slipstream, Turbulence).")]
        [SerializeField] private bool isOneShotImpulse = true;

        [Header("Impulse / Force Parameters")]
        [SerializeField] private float speedDelta = 28f;
        [SerializeField] private float impulseDuration = 1.5f;
        [SerializeField] private float turbulenceIntensity = 0f;
        [SerializeField] private Vector3 localDirectionalForce = Vector3.zero;
        [SerializeField] private float retriggerCooldown = 0.5f;

        [Header("Optional VFX")]
        [SerializeField] private ParticleSystem triggerVfx;

        private float nextAllowedTriggerTime;
        private bool playerInside;

        public TrackZoneType ZoneType => zoneType;

        private void Awake()
        {
            Collider col = GetComponent<Collider>();
            if (col != null)
            {
                col.isTrigger = true;
            }
        }

        private void OnTriggerEnter(Collider other)
        {
            if (other.GetComponentInParent<SkyRunFlightController>() == null) return;

            if (isOneShotImpulse)
            {
                if (Time.time < nextAllowedTriggerTime) return;
                nextAllowedTriggerTime = Time.time + retriggerCooldown;

                if (triggerVfx != null) triggerVfx.Play();

                Vector3 worldForce = transform.TransformDirection(localDirectionalForce);
                SkyRunHazardEvents.RaiseImpulseTriggered(new TrackImpulseData(
                    0,
                    zoneType,
                    speedDelta,
                    impulseDuration,
                    turbulenceIntensity,
                    worldForce,
                    transform.position
                ));
            }
            else if (!playerInside)
            {
                playerInside = true;
                if (triggerVfx != null) triggerVfx.Play();

                Vector3 worldForce = transform.TransformDirection(localDirectionalForce);
                SkyRunHazardEvents.RaiseZoneStateChanged(new TrackZoneStateData(
                    0,
                    zoneType,
                    true,
                    speedDelta,
                    turbulenceIntensity,
                    worldForce
                ));
            }
        }

        private void OnTriggerExit(Collider other)
        {
            if (isOneShotImpulse || !playerInside) return;
            if (other.GetComponentInParent<SkyRunFlightController>() == null) return;

            playerInside = false;
            if (triggerVfx != null) triggerVfx.Stop();

            SkyRunHazardEvents.RaiseZoneStateChanged(new TrackZoneStateData(
                0,
                zoneType,
                false,
                0f,
                0f,
                Vector3.zero
            ));
        }
    }
}
