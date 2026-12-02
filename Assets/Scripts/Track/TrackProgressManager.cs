using Dreamteck.Splines;
using SkyRun.Events;
using SkyRun.Flight;
using UnityEngine;

namespace SkyRun.Track
{
    /// <summary>
    /// Manages sequential checkpoints, lap counting, wrong-way detection, and safe aerial respawns.
    /// Broadcasts progress via SkyRunTrackEvents so HUD and audio stay cleanly decoupled.
    /// </summary>
    public class TrackProgressManager : MonoBehaviour
    {
        [Header("References")]
        [SerializeField] private SkyRunTrack track;
        [SerializeField] private Transform playerTransform;
        [SerializeField] private CheckpointGate[] gates;

        [Header("Race Settings")]
        [SerializeField] private int totalLaps = 3;
        [SerializeField] private bool autoStartRun = true;

        [Header("Wrong-Way & Respawn")]
        [SerializeField] private float wrongWayCheckInterval = 0.25f;
        [SerializeField] private float wrongWayDotThreshold = -0.25f;
        [Tooltip("Press R during Play Mode to respawn at the last passed checkpoint.")]
        [SerializeField] private bool enableDebugRespawnKey = true;

        private int currentLap = 1;
        private int nextCheckpointIndex = 0;
        private int lastPassedCheckpointIndex = 0;
        private bool isRunning;
        private bool isWrongWay;
        private float lapStartTime;
        private float runStartTime;
        private float nextWrongWayCheckTime;

        public int CurrentLap => currentLap;
        public int TotalLaps => totalLaps;
        public bool IsRunning => isRunning;

        private void Awake()
        {
            if (track == null) track = GetComponent<SkyRunTrack>();
            if (playerTransform == null)
            {
                SkyRunFlightController flight = FindFirstObjectByType<SkyRunFlightController>();
                if (flight != null) playerTransform = flight.transform;
            }

            if (gates != null)
            {
                for (int i = 0; i < gates.Length; i++)
                {
                    if (gates[i] != null)
                    {
                        gates[i].Initialize(this, i, gates[i].SplinePercent);
                    }
                }
            }
        }

        private void Start()
        {
            if (autoStartRun)
            {
                StartRun();
            }
        }

        public void StartRun()
        {
            currentLap = 1;
            nextCheckpointIndex = gates != null && gates.Length > 1 ? 1 : 0;
            lastPassedCheckpointIndex = 0;
            isRunning = true;
            isWrongWay = false;
            runStartTime = Time.time;
            lapStartTime = runStartTime;
            nextWrongWayCheckTime = runStartTime + wrongWayCheckInterval;

            UpdateGateHighlights();
            SkyRunTrackEvents.RaiseWrongWayChanged(new WrongWayData(0, false));
            SkyRunTrackEvents.RaiseRankChanged(new RankChangedData(0, 1, 1));
        }

        public void NotifyGateEntered(CheckpointGate gate)
        {
            if (!isRunning || gates == null || gates.Length == 0) return;
            if (gate.CheckpointIndex != nextCheckpointIndex) return;

            lastPassedCheckpointIndex = gate.CheckpointIndex;
            gate.PlayPassBurst();

            bool completedLap = (gate.CheckpointIndex == 0);
            if (completedLap)
            {
                float now = Time.time;
                float lapTime = now - lapStartTime;
                lapStartTime = now;

                SkyRunTrackEvents.RaiseLapCompleted(new LapCompletedData(0, currentLap, totalLaps, lapTime));

                if (currentLap >= totalLaps)
                {
                    isRunning = false;
                    SkyRunTrackEvents.RaiseRaceFinished(new RaceFinishedData(0, now - runStartTime, totalLaps, 1));
                    return;
                }

                currentLap++;
            }

            SkyRunTrackEvents.RaiseCheckpointPassed(new CheckpointPassedData(
                0,
                gate.CheckpointIndex,
                gates.Length,
                currentLap,
                gate.SplinePercent
            ));

            nextCheckpointIndex = (nextCheckpointIndex + 1) % gates.Length;
            UpdateGateHighlights();
        }

        public void RequestRespawn()
        {
            if (gates == null || gates.Length == 0) return;

            int safeIndex = Mathf.Clamp(lastPassedCheckpointIndex, 0, gates.Length - 1);
            CheckpointGate anchorGate = gates[safeIndex];
            if (anchorGate == null) return;

            SkyRunTrackEvents.RaiseRespawnRequested(anchorGate.GetRespawnAnchor());
        }

        private void Update()
        {
            if (enableDebugRespawnKey && Input.GetKeyDown(KeyCode.R))
            {
                RequestRespawn();
            }

            if (!isRunning || track == null || playerTransform == null) return;
            if (Time.time < nextWrongWayCheckTime) return;

            nextWrongWayCheckTime = Time.time + wrongWayCheckInterval;

            SplineSample sample = track.Project(playerTransform.position);
            float alignment = Vector3.Dot(playerTransform.forward, sample.forward);
            bool wrongWayNow = alignment < wrongWayDotThreshold;

            if (wrongWayNow != isWrongWay)
            {
                isWrongWay = wrongWayNow;
                SkyRunTrackEvents.RaiseWrongWayChanged(new WrongWayData(0, isWrongWay));
            }
        }

        private void UpdateGateHighlights()
        {
            if (gates == null) return;
            for (int i = 0; i < gates.Length; i++)
            {
                if (gates[i] != null)
                {
                    gates[i].SetAsNextTarget(i == nextCheckpointIndex);
                }
            }
        }
    }
}
