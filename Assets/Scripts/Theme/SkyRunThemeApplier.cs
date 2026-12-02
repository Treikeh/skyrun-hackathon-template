using UnityEngine;

namespace SkyRun.Theme
{
    /// <summary>
    /// Applies a SkyRunThemePreset to the skybox background, lighting, fog, clouds, rings, chevrons, and coins.
    /// Works live in both Edit Mode (OnValidate) and Play Mode so color changes appear immediately.
    /// </summary>
    [ExecuteAlways]
    public class SkyRunThemeApplier : MonoBehaviour
    {
        [Header("Active Theme (Drag a Preset from Assets/Themes/)")]
        [SerializeField] private SkyRunThemePreset activeTheme;

        [Header("Scene & Material References")]
        [SerializeField] private Light sunLight;
        [SerializeField] private Material skyboxMaterial;
        [SerializeField] private Material cloudMaterial;
        [SerializeField] private Material ringMaterial;
        [SerializeField] private Material chevronMaterial;
        [SerializeField] private Material coinMaterial;

        private void OnEnable()
        {
            ApplyTheme();
        }

        private void OnValidate()
        {
            ApplyTheme();
        }

        [ContextMenu("Apply Active Theme")]
        public void ApplyTheme()
        {
            if (activeTheme == null) return;

            RenderSettings.fogColor = activeTheme.fogColor;
            RenderSettings.ambientLight = activeTheme.ambientLight;

            if (skyboxMaterial != null)
            {
                if (RenderSettings.skybox != skyboxMaterial)
                {
                    RenderSettings.skybox = skyboxMaterial;
                }

                if (skyboxMaterial.HasProperty("_TopColor")) skyboxMaterial.SetColor("_TopColor", activeTheme.skyTopColor);
                if (skyboxMaterial.HasProperty("_HorizonColor")) skyboxMaterial.SetColor("_HorizonColor", activeTheme.skyHorizonColor);
                if (skyboxMaterial.HasProperty("_BottomColor")) skyboxMaterial.SetColor("_BottomColor", activeTheme.skyBottomColor);
                if (skyboxMaterial.HasProperty("_Tint")) skyboxMaterial.SetColor("_Tint", activeTheme.skyHorizonColor);
            }

            if (Camera.main != null)
            {
                Camera.main.backgroundColor = activeTheme.skyHorizonColor;
            }

            if (sunLight != null)
            {
                sunLight.color = activeTheme.sunLightColor;
            }

            if (cloudMaterial != null)
            {
                if (cloudMaterial.HasProperty("_TopColor")) cloudMaterial.SetColor("_TopColor", activeTheme.cloudTopColor);
                if (cloudMaterial.HasProperty("_MidColor")) cloudMaterial.SetColor("_MidColor", activeTheme.cloudMidColor);
                if (cloudMaterial.HasProperty("_ShadowColor")) cloudMaterial.SetColor("_ShadowColor", activeTheme.cloudShadowColor);
                if (cloudMaterial.HasProperty("_RimColor")) cloudMaterial.SetColor("_RimColor", activeTheme.cloudRimColor);
            }

            if (ringMaterial != null)
            {
                if (ringMaterial.HasProperty("_Color")) ringMaterial.SetColor("_Color", activeTheme.ringColor);
                if (ringMaterial.HasProperty("_RimColor")) ringMaterial.SetColor("_RimColor", activeTheme.ringRimColor);
            }

            if (chevronMaterial != null)
            {
                if (chevronMaterial.HasProperty("_Color")) chevronMaterial.SetColor("_Color", activeTheme.chevronColor);
                if (chevronMaterial.HasProperty("_RimColor")) chevronMaterial.SetColor("_RimColor", activeTheme.chevronRimColor);
            }

            if (coinMaterial != null)
            {
                if (coinMaterial.HasProperty("_BaseColor")) coinMaterial.SetColor("_BaseColor", activeTheme.coinBaseColor);
            }
        }
    }
}
