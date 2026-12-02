using Dreamteck.Splines;
using SkyRun.Events;
using SkyRun.Track;
using UnityEngine;
using UnityEngine.EventSystems;

namespace SkyRun.Flight
{
    /// <summary>
    /// Arcade spline-guided flight controller for Sky Run.
    /// Moves along a SkyRunTrack spline while allowing smooth local X/Y steering inside the corridor.
    /// Supports both keyboard (WASD/Arrows + Shift/Space boost) and touch/mouse drag for portrait play.
    /// </summary>
    public class SkyRunFlightController : MonoBehaviour
    {
        [Header("References")]
        [SerializeField] private SkyRunTrack track;
        [SerializeField] private Transform visualModel;
        [SerializeField] private Camera followCamera;

        [Header("Forward Speed")]
        [SerializeField] private float baseSpeed = 48f;
        [SerializeField] private float boostSpeed = 78f;
        [SerializeField] private float speedLerpRate = 6f;

        [Header("Corridor Steering")]
        [SerializeField] private float lateralSpeed = 22f;
        [SerializeField] private float verticalSpeed = 16f;
        [SerializeField] private float touchDragSensitivity = 0.045f;
        [SerializeField] private float positionSmoothRate = 10f;

        [Header("Flight Feel & Visuals")]
        [SerializeField] private float maxBankAngle = 38f;
        [SerializeField] private float maxPitchAngle = 20f;
        [SerializeField] private float tiltSmoothRate = 8.5f;
        [SerializeField] private float rotationSmoothRate = 3.8f;
        [SerializeField] private float worldPositionSmoothRate = 18f;
        [SerializeField] private double splineLookAheadPercent = 0.025;
        [SerializeField] private float splineCurveBankFactor = 20f;
        [SerializeField] private float baseFov = 62f;
        [SerializeField] private float boostFov = 74f;

        [Header("Camera Follow & Portrait Framing")]
        [SerializeField] private Vector3 cameraLocalOffset = new Vector3(0f, 3.2f, -11.5f);
        [SerializeField] private float cameraFollowSmooth = 8f;
        [Tooltip("Extra vertical FOV added automatically when playing on a portrait (9:16) screen.")]
        [SerializeField] private float portraitFovBonus = 18f;
        [Tooltip("Extra camera pullback distance on portrait screens so corridor & upcoming turns stay legible.")]
        [SerializeField] private float portraitCameraPullback = 4.5f;

        private double splinePercent;
        private Vector2 targetOffset;
        private Vector2 currentOffset;
        private float currentSpeed;
        private float currentBank;
        private float currentPitch;
        private float impulseSpeedBonus;
        private float impulseTimer;
        private float zoneSpeedModifier;
        private float activeTurbulence;
        private bool isTouchBoosting;
        private bool isDragging;
        private Vector2 lastPointerPos;

        public double SplinePercent => splinePercent;
        public float CurrentSpeed => currentSpeed;

        public void SetTouchBoost(bool active)
        {
            isTouchBoosting = active;
        }

        public void SetReferences(SkyRunTrack targetTrack, Transform visual, Camera cam)
        {
            track = targetTrack;
            visualModel = visual;
            followCamera = cam;
        }

        private void OnEnable()
        {
            SkyRunTrackEvents.RespawnRequested += HandleRespawn;
            SkyRunHazardEvents.ImpulseTriggered += HandleTrackImpulse;
            SkyRunHazardEvents.ZoneStateChanged += HandleTrackZoneState;
        }

        private void OnDisable()
        {
            SkyRunTrackEvents.RespawnRequested -= HandleRespawn;
            SkyRunHazardEvents.ImpulseTriggered -= HandleTrackImpulse;
            SkyRunHazardEvents.ZoneStateChanged -= HandleTrackZoneState;
        }

        private void Start()
        {
            currentSpeed = baseSpeed;
            if (followCamera != null)
            {
                followCamera.fieldOfView = baseFov;
            }
        }

        private void Update()
        {
            if (track == null) return;

            float dt = Time.deltaTime;
            if (dt <= 0f) return;

            Vector2 moveInput = ReadSteeringInput(dt);
            bool boosting = isTouchBoosting || Input.GetKey(KeyCode.LeftShift) || Input.GetKey(KeyCode.Space);

            if (impulseTimer > 0f)
            {
                impulseTimer -= dt;
                if (impulseTimer <= 0f)
                {
                    impulseSpeedBonus = 0f;
                }
            }

            float desiredSpeed = (boosting ? boostSpeed : baseSpeed) + impulseSpeedBonus + zoneSpeedModifier;
            desiredSpeed = Mathf.Max(12f, desiredSpeed);
            currentSpeed = Mathf.Lerp(currentSpeed, desiredSpeed, dt * speedLerpRate);

            // Advance along spline
            double deltaPercent = (currentSpeed * dt) / track.TotalLength;
            splinePercent = track.WrapPercent(splinePercent + deltaPercent);

            // Update local corridor offset
            targetOffset.x = Mathf.Clamp(
                targetOffset.x + moveInput.x * lateralSpeed * dt,
                -track.CorridorHalfWidth,
                track.CorridorHalfWidth
            );
            targetOffset.y = Mathf.Clamp(
                targetOffset.y + moveInput.y * verticalSpeed * dt,
                -track.CorridorHalfHeight,
                track.CorridorHalfHeight
            );

            currentOffset = Vector2.Lerp(currentOffset, targetOffset, dt * positionSmoothRate);

            // Position & smoothly align aircraft with look-ahead spline flow (prevents stiff forced turns)
            Vector3 worldPos = track.GetCorridorWorldPosition(splinePercent, currentOffset, out SplineSample sample);
            SplineSample aheadSample = track.Evaluate(splinePercent + splineLookAheadPercent);

            Vector3 flowDir = (aheadSample.position - sample.position);
            Quaternion targetSplineRot = flowDir.sqrMagnitude > 0.001f
                ? Quaternion.LookRotation(flowDir.normalized, Vector3.up)
                : sample.rotation;

            float posT = 1f - Mathf.Exp(-worldPositionSmoothRate * dt);
            float rotT = 1f - Mathf.Exp(-rotationSmoothRate * dt);
            transform.position = Vector3.Lerp(transform.position, worldPos, posT);
            transform.rotation = Quaternion.Slerp(transform.rotation, targetSplineRot, rotT);

            // Subtle natural banking into spline turns blended with player steering
            float turnCurvature = Vector3.Dot(sample.right, aheadSample.forward);
            float autoCurveBank = -Mathf.Clamp(turnCurvature * splineCurveBankFactor, -22f, 22f);

            // Banking & pitching on visual model
            if (visualModel != null)
            {
                float targetBank = Mathf.Clamp((-moveInput.x * maxBankAngle) + autoCurveBank, -maxBankAngle, maxBankAngle);
                float targetPitch = -moveInput.y * maxPitchAngle;
                float tiltT = 1f - Mathf.Exp(-tiltSmoothRate * dt);
                currentBank = Mathf.Lerp(currentBank, targetBank, tiltT);
                currentPitch = Mathf.Lerp(currentPitch, targetPitch, tiltT);
                visualModel.localRotation = Quaternion.Euler(currentPitch, 0f, currentBank);
            }

            // Smooth trailing camera + portrait-aware framing & dynamic FOV
            if (followCamera != null)
            {
                bool isPortrait = followCamera.aspect < 1f;
                float extraBack = isPortrait ? portraitCameraPullback : 0f;
                float extraFov = isPortrait ? portraitFovBonus : 0f;

                Vector3 camTargetPos = sample.position
                    + (sample.right * (currentOffset.x * 0.45f + cameraLocalOffset.x))
                    + (sample.up * (currentOffset.y * 0.45f + cameraLocalOffset.y))
                    + (sample.forward * (cameraLocalOffset.z - extraBack));

                if (activeTurbulence > 0.01f)
                {
                    float shake = activeTurbulence * 0.45f;
                    camTargetPos.x += Mathf.Sin(Time.time * 47f) * shake;
                    camTargetPos.y += Mathf.Cos(Time.time * 53f) * shake;
                }

                followCamera.transform.position = Vector3.Lerp(
                    followCamera.transform.position,
                    camTargetPos,
                    dt * cameraFollowSmooth
                );

                Vector3 lookTarget = worldPos + sample.forward * 24f;
                Quaternion desiredCamRot = Quaternion.LookRotation(lookTarget - followCamera.transform.position, sample.up);
                followCamera.transform.rotation = Quaternion.Slerp(
                    followCamera.transform.rotation,
                    desiredCamRot,
                    dt * cameraFollowSmooth
                );

                float targetFov = (boosting || impulseTimer > 0f ? boostFov : baseFov) + extraFov;
                followCamera.fieldOfView = Mathf.Lerp(followCamera.fieldOfView, targetFov, dt * speedLerpRate);
            }
        }

        private Vector2 ReadSteeringInput(float dt)
        {
            Vector2 input = Vector2.zero;

            // Keyboard (Editor playtesting)
            float h = Input.GetAxisRaw("Horizontal");
            float v = Input.GetAxisRaw("Vertical");
            if (Mathf.Abs(h) > 0.01f || Mathf.Abs(v) > 0.01f)
            {
                input.x = h;
                input.y = v;
                return input;
            }

            // Touch / Mouse drag (Portrait mobile browser testing; ignores touches on UI buttons)
            if (Input.touchCount > 0)
            {
                for (int i = 0; i < Input.touchCount; i++)
                {
                    Touch touch = Input.GetTouch(i);
                    if (EventSystem.current != null && EventSystem.current.IsPointerOverGameObject(touch.fingerId))
                    {
                        continue;
                    }

                    if (touch.phase == TouchPhase.Moved)
                    {
                        Vector2 delta = touch.deltaPosition * touchDragSensitivity;
                        input.x = Mathf.Clamp(delta.x / Mathf.Max(dt * 60f, 0.01f), -1f, 1f);
                        input.y = Mathf.Clamp(delta.y / Mathf.Max(dt * 60f, 0.01f), -1f, 1f);
                        break;
                    }
                }
            }
            else if (Input.GetMouseButtonDown(0))
            {
                if (EventSystem.current == null || !EventSystem.current.IsPointerOverGameObject())
                {
                    isDragging = true;
                    lastPointerPos = Input.mousePosition;
                }
            }
            else if (Input.GetMouseButtonUp(0))
            {
                isDragging = false;
            }
            else if (isDragging && Input.GetMouseButton(0))
            {
                Vector2 currentPos = Input.mousePosition;
                Vector2 delta = (currentPos - lastPointerPos) * touchDragSensitivity;
                lastPointerPos = currentPos;
                input.x = Mathf.Clamp(delta.x, -1f, 1f);
                input.y = Mathf.Clamp(delta.y, -1f, 1f);
            }

            return input;
        }

        private void HandleTrackImpulse(TrackImpulseData data)
        {
            impulseSpeedBonus = data.SpeedDelta;
            impulseTimer = Mathf.Max(impulseTimer, data.DurationSeconds);
        }

        private void HandleTrackZoneState(TrackZoneStateData data)
        {
            zoneSpeedModifier = data.IsActive ? data.SpeedModifier : 0f;
            activeTurbulence = data.IsActive ? data.TurbulenceIntensity : 0f;
        }

        private void HandleRespawn(RespawnAnchorData anchor)
        {
            splinePercent = anchor.SplinePercent;
            targetOffset = Vector2.zero;
            currentOffset = Vector2.zero;
            impulseSpeedBonus = 0f;
            impulseTimer = 0f;
            zoneSpeedModifier = 0f;
            activeTurbulence = 0f;
            currentSpeed = baseSpeed;
            transform.SetPositionAndRotation(anchor.Position, anchor.Rotation);
        }
    }
}
