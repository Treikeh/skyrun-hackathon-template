# Sky Run · Hackathon Template (SPD305 Game Production 2)

A clean, standalone, modification-friendly Unity template for the **Reimagine Sky Run** hackathon. Swap visuals, tune flight feel, drop in audio, and export a portrait WebGL build under 50 MB (target < 30 MB).

---

## Requirements

- **Unity Version:** `6000.0.59f2` (Unity 6) with the **WebGL Build Support** module installed via Unity Hub.
- **No backend, login, or external services required.**

---

## Quickstart

1. **Open the Project:** Add this folder in Unity Hub and open with **Unity `6000.0.59f2`**.
2. **Open the Main Scene:** Double-click `Assets/Scenes/SkyRun_Main.unity`.
3. **Preview in Portrait:** In the **Game** tab top-left dropdown, add/select **`1080 × 1920` (9:16)** (or switch to **Simulator** mode to preview on an iPhone / Android frame).
4. **Press Play:**
   - **Desktop Controls:** `WASD` / Arrow Keys to steer, `Shift` / `Space` to boost, `E` / Right-Click to use held powerup, `R` to respawn at the last checkpoint.
   - **Mobile / Touch Controls:** Drag anywhere to steer, hold the right-side **Boost** button, tap the **Powerup** orb to use it.
5. **One-Time Hackathon Setup (Optional):** Click **`SkyRun > Setup Hackathon Theme Presets & Audio Manager`** in the top menu to generate 3 ready-to-use color themes (`DefaultSky`, `NeonNight`, `SunsetCandy`) and add drag-and-drop Audio & Theme objects to your scene.

---

## Where to Customise Everything

| What You Want to Change | Where to Find It in the Hierarchy / Project | Key Inspector Parameters |
|---|---|---|
| **Flight Speed & Feel** | `PlayerCharacter` → `SkyRunFlightController` | `Base Speed`, `Boost Speed`, `Lateral Speed`, `Vertical Speed`, `Max Bank Angle`, `Base Fov`, `Boost Fov` |
| **Track Shape & Corridor Size** | `SkyRunTrack` → `SplineComputer` & `SkyRunTrack` | Edit spline control points in Scene View; adjust `Corridor Half Width` & `Corridor Half Height` |
| **Laps & Race Rules** | `SkyRunTrack` → `TrackProgressManager` | `Total Laps`, `Enable Debug Respawn Key` |
| **Color Palette / Theme** | `SkyRun_ThemeApplier` → drag an example preset from `Assets/Themes/` | Try `DefaultSky`, `NeonNight`, `SunsetCandy` for inspiration, or edit the colors directly |
| **Player Aircraft Model** | `PlayerCharacter` → `Visual` | Hide/delete `Tiger_Plane_Visual` and drop any 3D model inside `Visual` |
| **Coins & Powerups** | `TrackPickups` → any `Coin_XX` or `Powerup_XX` → `PickupNode` | `Category`, `Powerup Type`, `Collectable Value`, `Respawn Delay`, `Spin Speed`, `Bob Amplitude` |
| **Boost / Wind / Turbulence Zones** | `TrackZones` → any zone → `TrackZone` | `Zone Type`, `Speed Delta`, `Impulse Duration`, `Turbulence Intensity` |
| **Audio (SFX & Music)** | `SkyRun_AudioManager` → `SkyRunAudioManager` | Drag any `.wav`, `.mp3`, or `.ogg` into `Background Music`, `Coin Collect Clip`, `Ring Pass Clip`, `Boost Pad Clip`, `Powerup` slots |
| **Portrait HUD & Icons** | `SkyRun_TestUI` → `SkyRun_PlaceholderRaceHud` & `SkyRunPlatformUiSwitcher` | Swap powerup sprites, move/resize HUD pills, toggle `ForceMobile` / `ForceDesktop` / `Auto`, toggle `SkyRun_FpsCounter` |

---

## Exporting Your Portrait WebGL Build

The project is preconfigured with the **`SkyRunPortrait`** WebGL template (`540 × 960`, Brotli compression + Decompression Fallback) and only includes `SkyRun_Main.unity`:

1. Go to **`File > Build Profiles`** and select **Web** (WebGL).
2. Confirm **`Assets/Scenes/SkyRun_Main.unity`** is the only scene enabled.
3. Click **`Build`** and choose an empty output folder (e.g., `Builds/MySkyRun`).
4. Check the folder size—keep it **under 50 MB** (target **< 30 MB**). Tip: keep custom textures at `512×512` or `1024×1024` and compress audio to `.ogg` / `.mp3`.

---

## Need a Visual Guide?

Open **`WALKTHROUGH.html`** in your browser for a clean, illustrated step-by-step guide!
