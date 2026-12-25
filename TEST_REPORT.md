# Test Report — Bharat Drive 3D (Unity)

**Date:** 2026-12-25  
**Unity Version:** `6000.7.1f1` LTS (`x86_64`, URP 3D `17.7.0`)  
**Project Path:** `D:\Games\BharatDrive3D_Unity`

## Verification Performed
- **Editor Terms Acceptance:** `unity terms status 6000.7.1f1 --architecture x86_64` → `accepted: true`.
- **Asset Copy Verification:** Verified **19** `.glb` models in `Assets/BharatDrive/Models/`, plus `jaipur-osm.json`, `game-catalog.json`, and 4 locale JSON files in `Assets/StreamingAssets/`.
- **Headless C# Compilation & Scene Build (`unity run ... -executeMethod BharatDrive.Editor.BharatDriveSceneSetup.SetupMainScene`):**
  - Exit code: **`0`**
  - C# compiler errors: **`0`**
  - Generated scene: `Assets/Scenes/JaipurMain.unity` (**verified exists**)
  - Generated URP Volume profile: `Assets/Settings/BharatDriveVolumeProfile.asset` (**verified exists**)
  - Console confirmation: `[BharatDriveSceneSetup] Saved Assets/Scenes/JaipurMain.unity successfully.`
- **Deprecation Cleanup:** Replaced 3 `CS0618` `FindFirstObjectByType` calls with `FindAnyObjectByType`. (Note: one minor Unity 6.7 static-field analyzer warning `UAL0010` remains on `TrafficSignalController.Instance` — non-blocking.)

## Not Yet Run (Next Steps in Live Editor)
- Re-run interactive **Play Mode** testing inside Unity Editor to verify WheelCollider driving feel, camera wall-clipping raycast, red-light NPC stopping, siren yielding, mission beacon completion, garage vehicle swap, weather/time switching, and save/load persistence on disk.
- Install `com.unity.cloud.gltfast` (via Package Manager) to replace runtime placeholder vehicle/NPC silhouettes with the 19 copied `.glb` meshes.
- Build standalone Windows `.exe` player (`Build Profiles`) and measure FPS on target laptop hardware across Low/Medium/High/Ultra presets.
- Add full interactive World Map modal, live Minimap RenderTexture, runtime `LocalizationManager` loading `StreamingAssets/Locales/*.json`, and OpenStreetMap road builder loading `StreamingAssets/Data/jaipur-osm.json`.
