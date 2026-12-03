using SkyRun.Events;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace SkyRun.UI
{
    /// <summary>
    /// Event-driven Race HUD using TextMeshPro (Allo font), rounded pills, and real powerup icons.
    /// Demonstrates decoupled UI integration via SkyRunTrackEvents, SkyRunPickupEvents, and SkyRunHazardEvents.
    /// </summary>
    public class SkyRunPlaceholderRaceHud : MonoBehaviour
    {
        [Header("UI References")]
        [SerializeField] private TMP_Text lapText;
        [SerializeField] private TMP_Text rankText;
        [SerializeField] private TMP_Text coinsText;
        [SerializeField] private RectTransform coinPillTransform;
        [SerializeField] private TMP_Text powerupSlotText;
        [SerializeField] private Image powerupIconImage;
        [SerializeField] private TMP_Text statusText;
        [SerializeField] private GameObject statusContainer;
        [SerializeField] private GameObject wrongWayBanner;
        [SerializeField] private GameObject logo;

        [Header("Powerup Icon Sprites")]
        [SerializeField] private Sprite shieldIcon;
        [SerializeField] private Sprite afterburnerIcon;
        [SerializeField] private Sprite missileIcon;
        [SerializeField] private Sprite rapidFireIcon;
        [SerializeField] private Sprite repairIcon;
        [SerializeField] private Sprite randomIcon;

        private int totalCoins;
        private int totalLaps = 3;
        private float statusClearTime;
        private float coinPunchTimer;
        private bool useMobileHint;
        private SkyRunPowerupType currentDisplayedPowerup = SkyRunPowerupType.None;
        private static readonly Color CoinFlashColor = new Color(1f, 0.92f, 0.42f, 1f);

        public void SetMobileHintMode(bool isMobile)
        {
            useMobileHint = isMobile;
            SetPowerupSlotDisplay(currentDisplayedPowerup);
        }

        private void OnEnable()
        {
            SkyRunTrackEvents.CheckpointPassed += HandleCheckpointPassed;
            SkyRunTrackEvents.LapCompleted += HandleLapCompleted;
            SkyRunTrackEvents.RaceFinished += HandleRaceFinished;
            SkyRunTrackEvents.WrongWayChanged += HandleWrongWayChanged;
            SkyRunTrackEvents.RankChanged += HandleRankChanged;

            SkyRunPickupEvents.CollectablePickedUp += HandleCollectablePickedUp;
            SkyRunPickupEvents.PowerupPickedUp += HandlePowerupPickedUp;
            SkyRunPickupEvents.PowerupUsed += HandlePowerupUsed;

            SkyRunHazardEvents.ImpulseTriggered += HandleImpulseTriggered;
            SkyRunHazardEvents.ZoneStateChanged += HandleZoneStateChanged;
        }

        private void OnDisable()
        {
            SkyRunTrackEvents.CheckpointPassed -= HandleCheckpointPassed;
            SkyRunTrackEvents.LapCompleted -= HandleLapCompleted;
            SkyRunTrackEvents.RaceFinished -= HandleRaceFinished;
            SkyRunTrackEvents.WrongWayChanged -= HandleWrongWayChanged;
            SkyRunTrackEvents.RankChanged -= HandleRankChanged;

            SkyRunPickupEvents.CollectablePickedUp -= HandleCollectablePickedUp;
            SkyRunPickupEvents.PowerupPickedUp -= HandlePowerupPickedUp;
            SkyRunPickupEvents.PowerupUsed -= HandlePowerupUsed;

            SkyRunHazardEvents.ImpulseTriggered -= HandleImpulseTriggered;
            SkyRunHazardEvents.ZoneStateChanged -= HandleZoneStateChanged;
        }

        private void Start()
        {
            if (lapText != null) lapText.text = $"1 / {totalLaps}";
            if (rankText != null) rankText.text = "1ST";
            if (coinsText != null) coinsText.text = "0";
            SetPowerupSlotDisplay(SkyRunPowerupType.None);
            ClearStatus();
            if (wrongWayBanner != null) wrongWayBanner.SetActive(false);
        }

        private void Update()
        {
            if (statusClearTime > 0f && Time.time >= statusClearTime)
            {
                ClearStatus();
            }

            if (coinPunchTimer > 0f)
            {
                coinPunchTimer -= Time.unscaledDeltaTime;
                float t = Mathf.Clamp01(coinPunchTimer / 0.18f);
                if (coinPillTransform != null)
                {
                    float scale = 2.1f + Mathf.Sin(t * Mathf.PI) * 0.16f;
                    coinPillTransform.localScale = new Vector3(scale, scale, 1f);
                }
                if (coinsText != null)
                {
                    coinsText.color = Color.Lerp(Color.white, CoinFlashColor, t);
                }
            }
        }

        public void WireReferences(
            TMP_Text lap,
            TMP_Text rank,
            TMP_Text coins,
            RectTransform coinPill,
            TMP_Text powerupSlot,
            Image powerupIcon,
            TMP_Text status,
            GameObject statusRoot,
            GameObject wrongWay)
        {
            lapText = lap;
            rankText = rank;
            coinsText = coins;
            coinPillTransform = coinPill;
            powerupSlotText = powerupSlot;
            powerupIconImage = powerupIcon;
            statusText = status;
            statusContainer = statusRoot;
            wrongWayBanner = wrongWay;
        }

        public void SetPowerupIcons(
            Sprite shield,
            Sprite afterburner,
            Sprite missile,
            Sprite rapidFire,
            Sprite repair,
            Sprite random)
        {
            shieldIcon = shield;
            afterburnerIcon = afterburner;
            missileIcon = missile;
            rapidFireIcon = rapidFire;
            repairIcon = repair;
            randomIcon = random;
        }

        private void HandleCheckpointPassed(CheckpointPassedData data)
        {
            if (lapText != null) lapText.text = $"{data.CurrentLap} / {totalLaps}";
        }

        private void HandleLapCompleted(LapCompletedData data)
        {
            totalLaps = data.TotalLaps;
            int nextLap = Mathf.Min(data.CompletedLap + 1, data.TotalLaps);
            if (lapText != null) lapText.text = $"{nextLap} / {data.TotalLaps}";
            ShowStatus($"LAP {data.CompletedLap}  ·  {data.LapTimeSeconds:0.0}s", 2.2f);
        }

        private void HandleRaceFinished(RaceFinishedData data)
        {
            ShowStatus($"FINISH  #{data.FinalRank}  ·  {data.TotalTimeSeconds:0.0}s", 6f);
        }

        private void HandleWrongWayChanged(WrongWayData data)
        {
            if (wrongWayBanner != null) wrongWayBanner.SetActive(data.IsWrongWay);
        }

        private void HandleRankChanged(RankChangedData data)
        {
            if (rankText != null) rankText.text = FormatOrdinal(data.Rank);
        }

        private void HandleCollectablePickedUp(CollectablePickedUpData data)
        {
            totalCoins += data.Value;
            if (coinsText != null) coinsText.text = totalCoins.ToString();
            coinPunchTimer = 0.18f;
        }

        private void HandlePowerupPickedUp(PowerupPickedUpData data)
        {
            SetPowerupSlotDisplay(data.PowerupType);
            ShowStatus($"{data.PowerupType.ToString().ToUpperInvariant()} READY", 1.5f);
        }

        private void HandlePowerupUsed(PowerupUsedData data)
        {
            SetPowerupSlotDisplay(SkyRunPowerupType.None);
            ShowStatus($"{data.PowerupType.ToString().ToUpperInvariant()}!", Mathf.Min(data.DurationSeconds, 2.0f));
        }

        private void HandleImpulseTriggered(TrackImpulseData data)
        {
            if (data.ZoneType == TrackZoneType.BoostPad)
            {
                ShowStatus("BOOST", data.DurationSeconds);
            }
        }

        private void HandleZoneStateChanged(TrackZoneStateData data)
        {
            if (data.IsActive)
            {
                statusClearTime = 0f;
                ShowStatus(data.ZoneType.ToString().ToUpperInvariant(), 0f);
            }
            else
            {
                ClearStatus();
            }
        }

        private void SetPowerupSlotDisplay(SkyRunPowerupType type)
        {
            currentDisplayedPowerup = type;
            Sprite icon = GetIconForPowerup(type);
            if (powerupIconImage != null)
            {
                powerupIconImage.sprite = icon;
                powerupIconImage.enabled = icon != null;
            }

            if (powerupSlotText != null)
            {
                if (type == SkyRunPowerupType.None)
                {
                    powerupSlotText.text = "NO ITEM";
                }
                else
                {
                    powerupSlotText.text = useMobileHint ? "TAP" : "USE  [E]";
                }
            }
        }

        private Sprite GetIconForPowerup(SkyRunPowerupType type)
        {
            return type switch
            {
                SkyRunPowerupType.Shield => shieldIcon,
                SkyRunPowerupType.Afterburner => afterburnerIcon,
                SkyRunPowerupType.Missile => missileIcon,
                SkyRunPowerupType.RapidFire => rapidFireIcon,
                SkyRunPowerupType.RepairKit => repairIcon,
                SkyRunPowerupType.Random => randomIcon,
                _ => null
            };
        }

        private void ShowStatus(string message, float duration)
        {
            if (statusText != null) statusText.text = message;
            if (statusContainer != null) statusContainer.SetActive(true);
            statusClearTime = duration > 0f ? Time.time + duration : 0f;
        }

        private void ClearStatus()
        {
            statusClearTime = 0f;
            if (statusText != null) statusText.text = string.Empty;
            if (statusContainer != null) statusContainer.SetActive(false);
        }

        private static string FormatOrdinal(int rank)
        {
            return rank switch
            {
                1 => "1ST",
                2 => "2ND",
                3 => "3RD",
                _ => $"{rank}TH"
            };
        }
    }
}
