using SkyRun.Events;
using UnityEngine;

namespace SkyRun.Audio
{
    /// <summary>
    /// Simple drag-and-drop Audio Manager for Sky Run Hackathon remixing.
    /// Drop any AudioClip (.wav, .mp3, .ogg) into the Inspector slots below.
    /// Empty slots are safely ignored so the game runs cleanly with or without audio.
    /// </summary>
    public class SkyRunAudioManager : MonoBehaviour
    {
        [Header("Background Music (Optional)")]
        [SerializeField] private AudioClip backgroundMusic;
        [Range(0f, 1f)] [SerializeField] private float musicVolume = 0.45f;

        [Header("Gameplay SFX (Drag & Drop AudioClips)")]
        [SerializeField] private AudioClip coinCollectClip;
        [SerializeField] private AudioClip ringPassClip;
        [SerializeField] private AudioClip boostPadClip;
        [SerializeField] private AudioClip powerupPickupClip;
        [SerializeField] private AudioClip powerupUseClip;
        [SerializeField] private AudioClip lapCompleteClip;
        [SerializeField] private AudioClip raceFinishClip;
        [Range(0f, 1f)] [SerializeField] private float sfxVolume = 0.85f;

        [Header("Audio Sources (Auto-assigned if left empty)")]
        [SerializeField] private AudioSource sfxSource;
        [SerializeField] private AudioSource musicSource;

        private void Awake()
        {
            if (sfxSource == null)
            {
                sfxSource = gameObject.AddComponent<AudioSource>();
                sfxSource.playOnAwake = false;
                sfxSource.spatialBlend = 0f;
            }

            if (musicSource == null)
            {
                musicSource = gameObject.AddComponent<AudioSource>();
                musicSource.playOnAwake = false;
                musicSource.loop = true;
                musicSource.spatialBlend = 0f;
            }
        }

        private void Start()
        {
            if (backgroundMusic != null && musicSource != null)
            {
                musicSource.clip = backgroundMusic;
                musicSource.volume = musicVolume;
                musicSource.Play();
            }
        }

        private void OnEnable()
        {
            SkyRunPickupEvents.CollectablePickedUp += HandleCoin;
            SkyRunPickupEvents.PowerupPickedUp += HandlePowerupPickup;
            SkyRunPickupEvents.PowerupUsed += HandlePowerupUse;

            SkyRunTrackEvents.CheckpointPassed += HandleCheckpoint;
            SkyRunTrackEvents.LapCompleted += HandleLap;
            SkyRunTrackEvents.RaceFinished += HandleFinish;

            SkyRunHazardEvents.ImpulseTriggered += HandleImpulse;
        }

        private void OnDisable()
        {
            SkyRunPickupEvents.CollectablePickedUp -= HandleCoin;
            SkyRunPickupEvents.PowerupPickedUp -= HandlePowerupPickup;
            SkyRunPickupEvents.PowerupUsed -= HandlePowerupUse;

            SkyRunTrackEvents.CheckpointPassed -= HandleCheckpoint;
            SkyRunTrackEvents.LapCompleted -= HandleLap;
            SkyRunTrackEvents.RaceFinished -= HandleFinish;

            SkyRunHazardEvents.ImpulseTriggered -= HandleImpulse;
        }

        private void PlaySfx(AudioClip clip, float pitchVariation = 0f)
        {
            if (clip == null || sfxSource == null) return;
            sfxSource.pitch = pitchVariation > 0f ? 1f + Random.Range(-pitchVariation, pitchVariation) : 1f;
            sfxSource.PlayOneShot(clip, sfxVolume);
        }

        private void HandleCoin(CollectablePickedUpData data) => PlaySfx(coinCollectClip, 0.08f);
        private void HandlePowerupPickup(PowerupPickedUpData data) => PlaySfx(powerupPickupClip);
        private void HandlePowerupUse(PowerupUsedData data) => PlaySfx(powerupUseClip);
        private void HandleCheckpoint(CheckpointPassedData data) => PlaySfx(ringPassClip, 0.04f);
        private void HandleLap(LapCompletedData data) => PlaySfx(lapCompleteClip);
        private void HandleFinish(RaceFinishedData data) => PlaySfx(raceFinishClip);

        private void HandleImpulse(TrackImpulseData data)
        {
            if (data.ZoneType == TrackZoneType.BoostPad)
            {
                PlaySfx(boostPadClip);
            }
        }
    }
}
