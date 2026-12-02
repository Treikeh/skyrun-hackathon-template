using System;
using UnityEngine;

namespace SkyRun.Events
{
    public readonly struct CheckpointPassedData
    {
        public readonly int RacerId;
        public readonly int CheckpointIndex;
        public readonly int TotalCheckpoints;
        public readonly int CurrentLap;
        public readonly double SplinePercent;

        public CheckpointPassedData(int racerId, int checkpointIndex, int totalCheckpoints, int currentLap, double splinePercent)
        {
            RacerId = racerId;
            CheckpointIndex = checkpointIndex;
            TotalCheckpoints = totalCheckpoints;
            CurrentLap = currentLap;
            SplinePercent = splinePercent;
        }
    }

    public readonly struct LapCompletedData
    {
        public readonly int RacerId;
        public readonly int CompletedLap;
        public readonly int TotalLaps;
        public readonly float LapTimeSeconds;

        public LapCompletedData(int racerId, int completedLap, int totalLaps, float lapTimeSeconds)
        {
            RacerId = racerId;
            CompletedLap = completedLap;
            TotalLaps = totalLaps;
            LapTimeSeconds = lapTimeSeconds;
        }
    }

    public readonly struct RaceFinishedData
    {
        public readonly int RacerId;
        public readonly float TotalTimeSeconds;
        public readonly int TotalLaps;
        public readonly int FinalRank;

        public RaceFinishedData(int racerId, float totalTimeSeconds, int totalLaps, int finalRank)
        {
            RacerId = racerId;
            TotalTimeSeconds = totalTimeSeconds;
            TotalLaps = totalLaps;
            FinalRank = finalRank;
        }
    }

    public readonly struct WrongWayData
    {
        public readonly int RacerId;
        public readonly bool IsWrongWay;

        public WrongWayData(int racerId, bool isWrongWay)
        {
            RacerId = racerId;
            IsWrongWay = isWrongWay;
        }
    }

    public readonly struct RankChangedData
    {
        public readonly int RacerId;
        public readonly int Rank;
        public readonly int TotalRacers;

        public RankChangedData(int racerId, int rank, int totalRacers)
        {
            RacerId = racerId;
            Rank = rank;
            TotalRacers = totalRacers;
        }
    }

    public readonly struct RespawnAnchorData
    {
        public readonly int RacerId;
        public readonly int CheckpointIndex;
        public readonly double SplinePercent;
        public readonly Vector3 Position;
        public readonly Quaternion Rotation;

        public RespawnAnchorData(int racerId, int checkpointIndex, double splinePercent, Vector3 position, Quaternion rotation)
        {
            RacerId = racerId;
            CheckpointIndex = checkpointIndex;
            SplinePercent = splinePercent;
            Position = position;
            Rotation = rotation;
        }
    }

    /// <summary>
    /// Decoupled, server-authoritative-ready event hub for SkyRun race progression.
    /// Carries RacerId on every payload so both single-player and dedicated-server multiplayer
    /// can drive Race HUD and flight systems identically.
    /// </summary>
    public static class SkyRunTrackEvents
    {
        public static event Action<CheckpointPassedData> CheckpointPassed;
        public static event Action<LapCompletedData> LapCompleted;
        public static event Action<RaceFinishedData> RaceFinished;
        public static event Action<WrongWayData> WrongWayChanged;
        public static event Action<RespawnAnchorData> RespawnRequested;
        public static event Action<RankChangedData> RankChanged;

        public static void RaiseCheckpointPassed(in CheckpointPassedData data)
        {
            CheckpointPassed?.Invoke(data);
        }

        public static void RaiseLapCompleted(in LapCompletedData data)
        {
            LapCompleted?.Invoke(data);
        }

        public static void RaiseRaceFinished(in RaceFinishedData data)
        {
            RaceFinished?.Invoke(data);
        }

        public static void RaiseWrongWayChanged(in WrongWayData data)
        {
            WrongWayChanged?.Invoke(data);
        }

        public static void RaiseRespawnRequested(in RespawnAnchorData data)
        {
            RespawnRequested?.Invoke(data);
        }

        public static void RaiseRankChanged(in RankChangedData data)
        {
            RankChanged?.Invoke(data);
        }

        public static void ClearAll()
        {
            CheckpointPassed = null;
            LapCompleted = null;
            RaceFinished = null;
            WrongWayChanged = null;
            RespawnRequested = null;
            RankChanged = null;
        }
    }
}
