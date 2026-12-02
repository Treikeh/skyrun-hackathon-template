using TMPro;
using UnityEngine;

namespace SkyRun.DebugTools
{
    /// <summary>
    /// Lightweight FPS counter placed on its own GameObject and wired to a pre-placed TMP_Text.
    /// Enabled by default; toggleable in Inspector or via SetVisible().
    /// </summary>
    public class SkyRunFpsCounter : MonoBehaviour
    {
        [Header("Settings")]
        [SerializeField] private bool showFps = true;
        [SerializeField] private float refreshInterval = 0.25f;

        [Header("Pre-Assigned UI Reference")]
        [SerializeField] private TMP_Text fpsText;
        [SerializeField] private GameObject fpsContainer;

        private int frameCount;
        private float elapsed;

        private static readonly Color GoodColor = new Color(0.32f, 0.96f, 0.58f, 1f);
        private static readonly Color MidColor = new Color(1f, 0.85f, 0.25f, 1f);
        private static readonly Color LowColor = new Color(1f, 0.35f, 0.35f, 1f);

        public bool ShowFps
        {
            get => showFps;
            set => SetVisible(value);
        }

        private void OnEnable()
        {
            ApplyVisibility();
        }

        private void OnValidate()
        {
            ApplyVisibility();
        }

        public void SetVisible(bool visible)
        {
            showFps = visible;
            ApplyVisibility();
        }

        public void SetTextTarget(TMP_Text target, GameObject container = null)
        {
            fpsText = target;
            fpsContainer = container != null ? container : (target != null ? target.gameObject : null);
            ApplyVisibility();
        }

        private void Update()
        {
            if (!showFps || fpsText == null) return;

            frameCount++;
            elapsed += Time.unscaledDeltaTime;

            if (elapsed >= refreshInterval)
            {
                int fps = Mathf.RoundToInt(frameCount / elapsed);
                fpsText.text = $"{fps} FPS";
                fpsText.color = fps >= 55 ? GoodColor : (fps >= 30 ? MidColor : LowColor);

                frameCount = 0;
                elapsed = 0f;
            }
        }

        private void ApplyVisibility()
        {
            GameObject targetObj = fpsContainer != null ? fpsContainer : (fpsText != null ? fpsText.gameObject : null);
            if (targetObj != null && targetObj.activeSelf != showFps)
            {
                targetObj.SetActive(showFps);
            }
        }
    }
}
