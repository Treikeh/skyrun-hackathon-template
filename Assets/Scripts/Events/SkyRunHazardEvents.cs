using System;
using UnityEngine;

namespace SkyRun.Events
{
    public enum TrackZoneType
    {
        BoostPad,
        SlipstreamLane,
        WindTunnel,
        TurbulenceZone,
        RingPassBurst
    }

    public readonly struct TrackImpulseData
    {
        public readonly int RacerId;
        public readonly TrackZoneType ZoneType;
        public readonly float SpeedDelta;
        public readonly float DurationSeconds;
        public readonly float TurbulenceIntensity;
        public readonly Vector3 DirectionalForce;
        public readonly Vector3 WorldPosition;

        public TrackImpulseData(
            int racerId,
            TrackZoneType zoneType,
            float speedDelta,
            float durationSeconds,
            float turbulenceIntensity,
            Vector3 directionalForce,
            Vector3 worldPosition)
        {
            RacerId = racerId;
            ZoneType = zoneType;
            SpeedDelta = speedDelta;
            DurationSeconds = durationSeconds;
            TurbulenceIntensity = turbulenceIntensity;
            DirectionalForce = directionalForce;
            WorldPosition = worldPosition;
        }
    }

    public readonly struct TrackZoneStateData
    {
        public readonly int RacerId;
        public readonly TrackZoneType ZoneType;
        public readonly bool IsActive;
        public readonly float SpeedModifier;
        public readonly float TurbulenceIntensity;
        public readonly Vector3 DirectionalForce;

        public TrackZoneStateData(
            int racerId,
            TrackZoneType zoneType,
            bool isActive,
            float speedModifier,
            float turbulenceIntensity,
            Vector3 directionalForce)
        {
            RacerId = racerId;
            ZoneType = zoneType;
            IsActive = isActive;
            SpeedModifier = speedModifier;
            TurbulenceIntensity = turbulenceIntensity;
            DirectionalForce = directionalForce;
        }
    }

    /// <summary>
    /// Decoupled, server-authoritative-ready event hub for environmental track juice and hazards.
    /// Carries RacerId so each racer's flight/camera controller only reacts to its own impulses.
    /// </summary>
    public static class SkyRunHazardEvents
    {
        public static event Action<TrackImpulseData> ImpulseTriggered;
        public static event Action<TrackZoneStateData> ZoneStateChanged;

        public static void RaiseImpulseTriggered(in TrackImpulseData data)
        {
            ImpulseTriggered?.Invoke(data);
        }

        public static void RaiseZoneStateChanged(in TrackZoneStateData data)
        {
            ZoneStateChanged?.Invoke(data);
        }

        public static void ClearAll()
        {
            ImpulseTriggered = null;
            ZoneStateChanged = null;
        }
    }
}
