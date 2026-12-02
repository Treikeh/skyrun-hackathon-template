using UnityEngine;

namespace SkyRun.UI
{
    public enum SkyRunUiPlatformMode
    {
        Auto,
        ForceMobile,
        ForceDesktop
    }

    /// <summary>
    /// Toggles mobile-specific vs desktop-specific HUD controls cleanly.
    /// In Auto mode, treats touch/mobile or portrait screens as mobile layout.
    /// </summary>
    public class SkyRunPlatformUiSwitcher : MonoBehaviour
    {
        [Header("Platform Mode")]
        [SerializeField] private SkyRunUiPlatformMode mode = SkyRunUiPlatformMode.Auto;
        [SerializeField] private bool treatPortraitAsMobile = true;

        [Header("Pre-Assigned UI Groups")]
        [SerializeField] private GameObject[] mobileOnlyObjects;
        [SerializeField] private GameObject[] desktopOnlyObjects;
        [SerializeField] private SkyRunPlaceholderRaceHud raceHud;

        private bool lastIsMobile;
        private bool initialized;

        public bool IsMobileLayout => lastIsMobile;

        public void Configure(GameObject[] mobileObjects, GameObject[] desktopObjects, SkyRunPlaceholderRaceHud hud)
        {
            mobileOnlyObjects = mobileObjects;
            desktopOnlyObjects = desktopObjects;
            raceHud = hud;
            ApplyMode(force: true);
        }

        private void OnEnable()
        {
            ApplyMode(force: true);
        }

        private void OnValidate()
        {
            if (Application.isPlaying) ApplyMode(force: true);
        }

        private void Update()
        {
            ApplyMode(force: false);
        }

        private void ApplyMode(bool force)
        {
            bool isMobile = ResolveIsMobile();
            if (!force && initialized && isMobile == lastIsMobile) return;

            initialized = true;
            lastIsMobile = isMobile;

            if (mobileOnlyObjects != null)
            {
                for (int i = 0; i < mobileOnlyObjects.Length; i++)
                {
                    if (mobileOnlyObjects[i] != null) mobileOnlyObjects[i].SetActive(isMobile);
                }
            }

            if (desktopOnlyObjects != null)
            {
                for (int i = 0; i < desktopOnlyObjects.Length; i++)
                {
                    if (desktopOnlyObjects[i] != null) desktopOnlyObjects[i].SetActive(!isMobile);
                }
            }

            if (raceHud != null)
            {
                raceHud.SetMobileHintMode(isMobile);
            }
        }

        private bool ResolveIsMobile()
        {
            if (mode == SkyRunUiPlatformMode.ForceMobile) return true;
            if (mode == SkyRunUiPlatformMode.ForceDesktop) return false;

            if (Application.isMobilePlatform || Input.touchSupported) return true;
            if (treatPortraitAsMobile && Screen.height > Screen.width) return true;
            return false;
        }
    }
}
