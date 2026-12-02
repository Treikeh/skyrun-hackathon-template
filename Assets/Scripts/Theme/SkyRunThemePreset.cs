using UnityEngine;

namespace SkyRun.Theme
{
    /// <summary>
    /// Remix-friendly color theme preset (ScriptableObject).
    /// Edit these colors in the Inspector to transform the entire sky, clouds, and track markers.
    /// </summary>
    [CreateAssetMenu(fileName = "Theme_NewPreset", menuName = "SkyRun/Theme Preset")]
    public class SkyRunThemePreset : ScriptableObject
    {
        [Header("Sky Background & Atmosphere")]
        public Color skyTopColor = new Color(0.10f, 0.48f, 0.92f, 1f);
        public Color skyHorizonColor = new Color(0.66f, 0.86f, 1.0f, 1f);
        public Color skyBottomColor = new Color(0.56f, 0.80f, 0.96f, 1f);
        public Color fogColor = new Color(0.68f, 0.85f, 0.98f, 1f);
        public Color ambientLight = new Color(0.62f, 0.72f, 0.85f, 1f);
        public Color sunLightColor = new Color(1.0f, 0.97f, 0.90f, 1f);

        [Header("Clouds")]
        public Color cloudTopColor = new Color(1.0f, 0.99f, 0.96f, 1f);
        public Color cloudMidColor = new Color(0.87f, 0.93f, 0.99f, 1f);
        public Color cloudShadowColor = new Color(0.56f, 0.72f, 0.92f, 1f);
        public Color cloudRimColor = new Color(1.0f, 0.98f, 0.92f, 1f);

        [Header("Track Markers & Collectables")]
        public Color ringColor = new Color(0.06f, 0.86f, 1.0f, 0.92f);
        public Color ringRimColor = new Color(0.75f, 1.0f, 1.0f, 1f);
        public Color chevronColor = new Color(1.0f, 0.56f, 0.06f, 0.94f);
        public Color chevronRimColor = new Color(1.0f, 0.92f, 0.55f, 1f);
        public Color coinBaseColor = new Color(1.0f, 0.76f, 0.10f, 1f);
    }
}
