using System.IO;
using SkyRun.Audio;
using SkyRun.Flight;
using SkyRun.Theme;
using SkyRun.UI;
using UnityEditor;
using UnityEditor.Build.Reporting;
using UnityEngine;

namespace SkyRun.Editor
{
    /// <summary>
    /// One-time helper to create the 3 Hackathon theme presets (Default Sky, Neon Night, Sunset Candy)
    /// and attach SkyRun_AudioManager + SkyRun_ThemeApplier to the active scene.
    /// </summary>
    public static class SkyRunHackathonSetup
    {
        private const string ThemesDir = "Assets/Themes";

        [MenuItem("SkyRun/Setup Hackathon Theme Presets & Audio Manager")]
        public static void SetupHackathonExtras()
        {
            if (!Directory.Exists(ThemesDir)) Directory.CreateDirectory(ThemesDir);

            // 1. Default Sky
            SkyRunThemePreset defaultSky = CreateOrLoadTheme("Theme_01_DefaultSky");
            defaultSky.skyTopColor = new Color(0.10f, 0.48f, 0.92f, 1f);
            defaultSky.skyHorizonColor = new Color(0.66f, 0.86f, 1.0f, 1f);
            defaultSky.skyBottomColor = new Color(0.56f, 0.80f, 0.96f, 1f);
            defaultSky.fogColor = new Color(0.68f, 0.85f, 0.98f, 1f);
            defaultSky.ambientLight = new Color(0.62f, 0.72f, 0.85f, 1f);
            defaultSky.sunLightColor = new Color(1.0f, 0.97f, 0.90f, 1f);
            defaultSky.cloudTopColor = new Color(1.0f, 0.99f, 0.96f, 1f);
            defaultSky.cloudMidColor = new Color(0.87f, 0.93f, 0.99f, 1f);
            defaultSky.cloudShadowColor = new Color(0.56f, 0.72f, 0.92f, 1f);
            defaultSky.cloudRimColor = new Color(1.0f, 0.98f, 0.92f, 1f);
            defaultSky.ringColor = new Color(0.06f, 0.86f, 1.0f, 0.92f);
            defaultSky.ringRimColor = new Color(0.75f, 1.0f, 1.0f, 1f);
            defaultSky.chevronColor = new Color(1.0f, 0.56f, 0.06f, 0.94f);
            defaultSky.chevronRimColor = new Color(1.0f, 0.92f, 0.55f, 1f);
            defaultSky.coinBaseColor = new Color(1.0f, 0.76f, 0.10f, 1f);
            EditorUtility.SetDirty(defaultSky);

            // 2. Neon Night
            SkyRunThemePreset neonNight = CreateOrLoadTheme("Theme_02_NeonNight");
            neonNight.skyTopColor = new Color(0.04f, 0.04f, 0.14f, 1f);
            neonNight.skyHorizonColor = new Color(0.24f, 0.10f, 0.38f, 1f);
            neonNight.skyBottomColor = new Color(0.07f, 0.04f, 0.18f, 1f);
            neonNight.fogColor = new Color(0.14f, 0.08f, 0.28f, 1f);
            neonNight.ambientLight = new Color(0.22f, 0.16f, 0.42f, 1f);
            neonNight.sunLightColor = new Color(0.72f, 0.65f, 1.0f, 1f);
            neonNight.cloudTopColor = new Color(0.32f, 0.24f, 0.58f, 1f);
            neonNight.cloudMidColor = new Color(0.20f, 0.14f, 0.42f, 1f);
            neonNight.cloudShadowColor = new Color(0.08f, 0.06f, 0.20f, 1f);
            neonNight.cloudRimColor = new Color(0.95f, 0.25f, 0.85f, 1f);
            neonNight.ringColor = new Color(0.10f, 0.95f, 1.0f, 0.95f);
            neonNight.ringRimColor = new Color(1.0f, 0.30f, 0.85f, 1f);
            neonNight.chevronColor = new Color(1.0f, 0.20f, 0.68f, 0.95f);
            neonNight.chevronRimColor = new Color(1.0f, 0.88f, 0.25f, 1f);
            neonNight.coinBaseColor = new Color(1.0f, 0.86f, 0.18f, 1f);
            EditorUtility.SetDirty(neonNight);

            // 3. Sunset Candy
            SkyRunThemePreset sunsetCandy = CreateOrLoadTheme("Theme_03_SunsetCandy");
            sunsetCandy.skyTopColor = new Color(0.36f, 0.20f, 0.52f, 1f);
            sunsetCandy.skyHorizonColor = new Color(1.0f, 0.66f, 0.52f, 1f);
            sunsetCandy.skyBottomColor = new Color(0.74f, 0.40f, 0.52f, 1f);
            sunsetCandy.fogColor = new Color(0.98f, 0.68f, 0.58f, 1f);
            sunsetCandy.ambientLight = new Color(0.85f, 0.56f, 0.58f, 1f);
            sunsetCandy.sunLightColor = new Color(1.0f, 0.82f, 0.58f, 1f);
            sunsetCandy.cloudTopColor = new Color(1.0f, 0.92f, 0.82f, 1f);
            sunsetCandy.cloudMidColor = new Color(0.98f, 0.72f, 0.74f, 1f);
            sunsetCandy.cloudShadowColor = new Color(0.62f, 0.36f, 0.56f, 1f);
            sunsetCandy.cloudRimColor = new Color(1.0f, 0.94f, 0.68f, 1f);
            sunsetCandy.ringColor = new Color(1.0f, 0.86f, 0.28f, 0.92f);
            sunsetCandy.ringRimColor = new Color(1.0f, 1.0f, 0.85f, 1f);
            sunsetCandy.chevronColor = new Color(1.0f, 0.34f, 0.42f, 0.95f);
            sunsetCandy.chevronRimColor = new Color(1.0f, 0.90f, 0.55f, 1f);
            sunsetCandy.coinBaseColor = new Color(1.0f, 0.84f, 0.22f, 1f);
            EditorUtility.SetDirty(sunsetCandy);

            AssetDatabase.SaveAssets();

            // Add SkyRun_AudioManager to scene if missing
            if (Object.FindFirstObjectByType<SkyRunAudioManager>() == null)
            {
                GameObject audioObj = new GameObject("SkyRun_AudioManager");
                audioObj.AddComponent<SkyRunAudioManager>();
                Undo.RegisterCreatedObjectUndo(audioObj, "Create SkyRun_AudioManager");
            }

            // Add SkyRun_ThemeApplier to scene if missing and wire materials
            SkyRunThemeApplier applier = Object.FindFirstObjectByType<SkyRunThemeApplier>();
            if (applier == null)
            {
                GameObject themeObj = new GameObject("SkyRun_ThemeApplier");
                applier = themeObj.AddComponent<SkyRunThemeApplier>();
                Undo.RegisterCreatedObjectUndo(themeObj, "Create SkyRun_ThemeApplier");
            }

            // Create or load Gradient Skybox material for live theme switching
            const string skyMatPath = "Assets/Materials/Skybox/SkyRun_GradientSky.mat";
            Material skyMat = AssetDatabase.LoadAssetAtPath<Material>(skyMatPath);
            if (skyMat == null)
            {
                Shader skyShader = Shader.Find("SkyRun/GradientSky");
                if (skyShader != null)
                {
                    if (!Directory.Exists("Assets/Materials/Skybox")) Directory.CreateDirectory("Assets/Materials/Skybox");
                    skyMat = new Material(skyShader);
                    AssetDatabase.CreateAsset(skyMat, skyMatPath);
                    AssetDatabase.SaveAssets();
                }
            }

            SerializedObject so = new SerializedObject(applier);
            so.FindProperty("activeTheme").objectReferenceValue = defaultSky;
            so.FindProperty("sunLight").objectReferenceValue = Object.FindFirstObjectByType<Light>();
            so.FindProperty("skyboxMaterial").objectReferenceValue = skyMat;
            so.FindProperty("cloudMaterial").objectReferenceValue = AssetDatabase.LoadAssetAtPath<Material>("Assets/Materials/SkyRun_Cloud.mat");
            so.FindProperty("ringMaterial").objectReferenceValue = AssetDatabase.LoadAssetAtPath<Material>("Assets/Materials/SkyRun_RingGate.mat");
            so.FindProperty("chevronMaterial").objectReferenceValue = AssetDatabase.LoadAssetAtPath<Material>("Assets/Materials/SkyRun_Chevron.mat");
            so.FindProperty("coinMaterial").objectReferenceValue = AssetDatabase.LoadAssetAtPath<Material>("Assets/Materials/SkyRun_Coin.mat");
            so.ApplyModifiedPropertiesWithoutUndo();

            applier.ApplyTheme();

            // Wire Boost & Powerup touch buttons directly to PlayerCharacter so they always work on mobile & desktop
            SkyRunFlightController flight = Object.FindFirstObjectByType<SkyRunFlightController>();
            if (flight != null && flight.gameObject.name != "PlayerCharacter")
            {
                flight.gameObject.name = "PlayerCharacter";
                EditorUtility.SetDirty(flight.gameObject);
            }
            SkyRunPlaceholderItemUser itemUser = Object.FindFirstObjectByType<SkyRunPlaceholderItemUser>();

            SkyRunTouchBoostButton boostBtn = Object.FindFirstObjectByType<SkyRunTouchBoostButton>(FindObjectsInactive.Include);
            if (boostBtn != null && flight != null)
            {
                boostBtn.SetFlightController(flight);
                EditorUtility.SetDirty(boostBtn);
            }

            GameObject powerupSlotObj = GameObject.Find("PowerupSlot");
            if (powerupSlotObj != null)
            {
                SkyRunTouchPowerupButton powerupTouch = powerupSlotObj.GetComponent<SkyRunTouchPowerupButton>();
                if (powerupTouch == null)
                {
                    powerupTouch = Undo.AddComponent<SkyRunTouchPowerupButton>(powerupSlotObj);
                }
                if (itemUser != null)
                {
                    powerupTouch.SetItemUser(itemUser);
                }
                EditorUtility.SetDirty(powerupTouch);
            }

            Debug.Log("[SkyRun] Theme Presets, Skybox, AudioManager, and Mobile Touch Buttons configured!");
        }

        public static void BuildWebGLBatch()
        {
            PlayerSettings.WebGL.template = "PROJECT:SkyRunPortrait";
            PlayerSettings.defaultWebScreenWidth = 540;
            PlayerSettings.defaultWebScreenHeight = 960;
            PlayerSettings.WebGL.compressionFormat = WebGLCompressionFormat.Brotli;
            PlayerSettings.WebGL.decompressionFallback = true;

            string outDir = "Builds/SkyRun-WebGL";
            if (Directory.Exists(outDir)) Directory.Delete(outDir, true);

            BuildPlayerOptions opts = new BuildPlayerOptions
            {
                scenes = new[] { "Assets/Scenes/SkyRun_Main.unity" },
                locationPathName = outDir,
                target = BuildTarget.WebGL,
                options = BuildOptions.None
            };

            BuildReport report = BuildPipeline.BuildPlayer(opts);
            if (report.summary.result != BuildResult.Succeeded)
            {
                Debug.LogError($"[SkyRun] WebGL Build failed: {report.summary.result}");
                EditorApplication.Exit(1);
                return;
            }

            Debug.Log($"[SkyRun] WebGL Build succeeded! Total size: {report.summary.totalSize / (1024f * 1024f):0.00} MB");
        }

        private static SkyRunThemePreset CreateOrLoadTheme(string assetName)
        {
            string path = $"{ThemesDir}/{assetName}.asset";
            SkyRunThemePreset preset = AssetDatabase.LoadAssetAtPath<SkyRunThemePreset>(path);
            if (preset == null)
            {
                preset = ScriptableObject.CreateInstance<SkyRunThemePreset>();
                AssetDatabase.CreateAsset(preset, path);
            }
            return preset;
        }
    }
}
