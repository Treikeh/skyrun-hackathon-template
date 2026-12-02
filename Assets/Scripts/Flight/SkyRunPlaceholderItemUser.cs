using SkyRun.Events;
using UnityEngine;

namespace SkyRun.Flight
{
    /// <summary>
    /// Handles using collected powerups (Shield, Afterburner, Random, etc.).
    /// Zero runtime instantiation: toggles pre-placed Shield and Afterburner visuals attached to PlayerCharacter.
    /// Press E, Right-Click, or tap the Powerup orb on mobile to activate.
    /// </summary>
    public class SkyRunPlaceholderItemUser : MonoBehaviour
    {
        [Header("Effect Visuals")]
        [SerializeField] private GameObject shieldVisualRoot;
        [SerializeField] private GameObject afterburnerVisualRoot;

        [Header("Durations & Boost")]
        [SerializeField] private float shieldDuration = 6f;
        [SerializeField] private float afterburnerDuration = 3.5f;
        [SerializeField] private float afterburnerSpeedDelta = 42f;

        private SkyRunPowerupType heldPowerup = SkyRunPowerupType.None;
        private float shieldTimer;
        private float afterburnerTimer;

        public SkyRunPowerupType HeldPowerup => heldPowerup;

        private void Awake()
        {
            if (shieldVisualRoot != null) shieldVisualRoot.SetActive(false);
            if (afterburnerVisualRoot != null) afterburnerVisualRoot.SetActive(false);
        }

        private void OnEnable()
        {
            SkyRunPickupEvents.PowerupPickedUp += HandlePowerupPickedUp;
        }

        private void OnDisable()
        {
            SkyRunPickupEvents.PowerupPickedUp -= HandlePowerupPickedUp;
        }

        private void Update()
        {
            float dt = Time.deltaTime;

            if (shieldTimer > 0f)
            {
                shieldTimer -= dt;
                if (shieldTimer <= 0f && shieldVisualRoot != null)
                {
                    shieldVisualRoot.SetActive(false);
                }
            }

            if (afterburnerTimer > 0f)
            {
                afterburnerTimer -= dt;
                if (afterburnerTimer <= 0f && afterburnerVisualRoot != null)
                {
                    afterburnerVisualRoot.SetActive(false);
                }
            }

            if (heldPowerup != SkyRunPowerupType.None && (Input.GetKeyDown(KeyCode.E) || Input.GetMouseButtonDown(1)))
            {
                UseHeldPowerup();
            }
        }

        public void UseHeldPowerup()
        {
            if (heldPowerup == SkyRunPowerupType.None) return;

            SkyRunPowerupType usedType = heldPowerup;
            heldPowerup = SkyRunPowerupType.None;

            if (usedType == SkyRunPowerupType.Random)
            {
                usedType = (Time.frameCount % 2 == 0) ? SkyRunPowerupType.Afterburner : SkyRunPowerupType.Shield;
            }

            float duration = 1.5f;

            switch (usedType)
            {
                case SkyRunPowerupType.Shield:
                    duration = shieldDuration;
                    shieldTimer = shieldDuration;
                    if (shieldVisualRoot != null) shieldVisualRoot.SetActive(true);
                    break;

                case SkyRunPowerupType.Afterburner:
                    duration = afterburnerDuration;
                    afterburnerTimer = afterburnerDuration;
                    if (afterburnerVisualRoot != null) afterburnerVisualRoot.SetActive(true);
                    SkyRunHazardEvents.RaiseImpulseTriggered(new TrackImpulseData(
                        0,
                        TrackZoneType.BoostPad,
                        afterburnerSpeedDelta,
                        afterburnerDuration,
                        0.35f,
                        Vector3.zero,
                        transform.position
                    ));
                    break;
            }

            SkyRunPickupEvents.RaisePowerupUsed(new PowerupUsedData(0, usedType, duration));
        }

        private void HandlePowerupPickedUp(PowerupPickedUpData data)
        {
            heldPowerup = data.PowerupType;
        }
    }
}
