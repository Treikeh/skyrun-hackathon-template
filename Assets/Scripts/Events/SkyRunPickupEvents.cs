using System;
using UnityEngine;

namespace SkyRun.Events
{
    public enum PickupCategory
    {
        Coin,
        Star,
        Powerup
    }

    public enum SkyRunPowerupType
    {
        None,
        Shield,
        Missile,
        Afterburner,
        RapidFire,
        RepairKit,
        Random
    }

    public readonly struct CollectablePickedUpData
    {
        public readonly int RacerId;
        public readonly int NodeId;
        public readonly PickupCategory Category;
        public readonly int Value;
        public readonly Vector3 WorldPosition;

        public CollectablePickedUpData(int racerId, int nodeId, PickupCategory category, int value, Vector3 worldPosition)
        {
            RacerId = racerId;
            NodeId = nodeId;
            Category = category;
            Value = value;
            WorldPosition = worldPosition;
        }
    }

    public readonly struct PowerupPickedUpData
    {
        public readonly int RacerId;
        public readonly int NodeId;
        public readonly SkyRunPowerupType PowerupType;
        public readonly Vector3 WorldPosition;

        public PowerupPickedUpData(int racerId, int nodeId, SkyRunPowerupType powerupType, Vector3 worldPosition)
        {
            RacerId = racerId;
            NodeId = nodeId;
            PowerupType = powerupType;
            WorldPosition = worldPosition;
        }
    }

    public readonly struct PowerupUsedData
    {
        public readonly int RacerId;
        public readonly SkyRunPowerupType PowerupType;
        public readonly float DurationSeconds;

        public PowerupUsedData(int racerId, SkyRunPowerupType powerupType, float durationSeconds)
        {
            RacerId = racerId;
            PowerupType = powerupType;
            DurationSeconds = durationSeconds;
        }
    }

    /// <summary>
    /// Decoupled, server-authoritative-ready event hub for track collectables and powerup nodes.
    /// Carries RacerId and NodeId for dedicated server validation and client replication.
    /// </summary>
    public static class SkyRunPickupEvents
    {
        public static event Action<CollectablePickedUpData> CollectablePickedUp;
        public static event Action<PowerupPickedUpData> PowerupPickedUp;
        public static event Action<PowerupUsedData> PowerupUsed;

        public static void RaiseCollectablePickedUp(in CollectablePickedUpData data)
        {
            CollectablePickedUp?.Invoke(data);
        }

        public static void RaisePowerupPickedUp(in PowerupPickedUpData data)
        {
            PowerupPickedUp?.Invoke(data);
        }

        public static void RaisePowerupUsed(in PowerupUsedData data)
        {
            PowerupUsed?.Invoke(data);
        }

        public static void ClearAll()
        {
            CollectablePickedUp = null;
            PowerupPickedUp = null;
            PowerupUsed = null;
        }
    }
}
