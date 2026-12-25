# Project Audit — Bharat Drive 3D (Unity)

**Date:** 2026-12-25  
**Project Path:** `D:\Games\BharatDrive3D_Unity`  
**Unity Version:** `6000.7.1f1` LTS (`x86_64`)  
**Render Pipeline:** URP `17.7.0` (`com.unity.template.urp-blank` `17.3.2`, Linear color space)  
**Installed Editor Modules:** None (`modules: ""`, **WebGL Build Support NOT yet installed**)

## 1. Project Structure & Assets Inspected
- **Scene built & saved:** `Assets/Scenes/JaipurMain.unity` (`12,348 bytes`) — generated cleanly by `BharatDriveSceneSetup.SetupMainScene()`.
- **Unused template scene:** `Assets/Scenes/SampleScene.unity`.
- **URP Settings:** `PC_RPAsset.asset`, `Mobile_RPAsset.asset`, `PC_Renderer.asset`, `Mobile_Renderer.asset`, `BharatDriveVolumeProfile.asset` (ACES Tonemapping, Bloom `0.35 @ 0.95`, Vignette `0.20`).
- **Quality Tiers (`QualitySettings.asset`):** Only **2** tiers exist (`Mobile` with `excludedTargetPlatforms: [Standalone]` and `PC` with `excludedTargetPlatforms: [WebGL, Android, iPhone, ...]`). Shadow distance is only **`40 m`** on both tiers!
- **Scripts (17 C# files in `Assets/BharatDrive/Scripts/`):**
  - Core: `BharatDriveBootstrap.cs`, `GameManager.cs`, `GameTypes.cs`, `VehicleCatalog.cs`
  - Vehicle: `PlayerVehicleController.cs`, `VehicleFactory.cs`
  - Camera: `VehicleCameraRig.cs`
  - World: `JaipurWorldBuilder.cs`, `EnvironmentController.cs`
  - AI: `TrafficSignalController.cs`, `TrafficManager.cs`, `PedestrianManager.cs`
  - Gameplay: `MissionManager.cs`
  - Audio: `GameAudioManager.cs`
  - UI: `DrivingHudUI.cs`
  - Save: `SaveSystem.cs`
  - Editor: `BharatDriveSceneSetup.cs`
- **Template UGS Folders:** `Assets/LiveOps/`, `Assets/PlayerAuthentication/`, `Assets/PlayerSave/` (present from `projects create`, not yet wired into gameplay).
- **Copied Reusable Assets:**
  - `Assets/BharatDrive/Models/*.glb` — **19** binary glTF 2.0 files (16 Indian vehicles + 3 animated human characters) — **NOT imported as Unity meshes yet** because `com.unity.cloud.gltfast` is not installed.
  - `Assets/StreamingAssets/Data/jaipur-osm.json` (`108,908 bytes`, real central Jaipur OSM ODbL-1.0 network)
  - `Assets/StreamingAssets/Data/game-catalog.json` (`5,086 bytes`)
  - `Assets/StreamingAssets/Locales/{en,hi,ar,en-XA}.json`

## 2. Current Map Size & Condition
- Base terrain: **`640 m × 640 m`** (`JaipurWorldBuilder.cs`).
- Road span: `480 m` (E–W) × `380 m` (N–S), **6** basic districts (`PinkCity`, `MIRoad`, `Residential`, `Highway`, `Industrial`, `Rural`).
- Landmarks present (primitive URP geometry): Hawa Mahal, Badi Chaupar square/pillar, Bharat Fuel Station canopy, Jaipur Motors Garage hall, City Hospital, Ajmer Flyover ramps/deck (`y = 5.4m`), NH-48 Toll Plaza, Central Park, Aravalli silhouette blocks.
- **Defects found:** Flat solid-color untextured boxes; no road markings/arrows/zebra crossings/curbs/sidewalks/drainage covers; no district streaming; missing **Vaishali Nagar**, **Tonk Road**, and **Hilly/Scenic Aravalli Roads**; no OSM road loader wired yet.

## 3. Current Gameplay Functionality & Gaps
- **Implemented in C# (compiled with 0 errors, not yet Play-Mode tested interactively):**
  - `WheelCollider` + `Rigidbody` physics (`16` vehicle specs), auto/manual transmission, anti-roll bars, two-wheeler lean, lights/brake lights/siren, fuel/damage.
  - 5-mode camera (`ThirdPersonChase`, `CloseChase`, `Hood`, `CockpitFPV`, `Overhead`) with wall-clip raycast.
  - LHD traffic AI (`10`/`16`/`24` agents) with red-light stopping, following distance, and siren yielding.
  - Sidewalk pedestrians (`18`) + traffic police (`3`).
  - `MissionManager` (`6` missions in `VehicleCatalog.cs`) with beacon marker, timer, and reward payout.
  - Procedural `AudioClip` synthesizer (engine, horn, siren, rain, impact).
  - Atomic JSON save (`bharat_drive_save.json` + `.bak`).
  - uGUI HUD/Pause/Garage switcher (no `OnGUI`).
- **Missing / Incomplete Systems:**
  - `MainMenu` panel (currently boots straight into `GameFlowState.Playing`).
  - **Minimap** and **Full-Screen World Map** with GPS route calculation.
  - **Interactive world triggers** (refuel at petrol pump, enter garage zone, parking bays, collectibles, traffic police manual override, shops/vendors).
  - **Garage 3D showcase** (currently a UI overlay with Prev/Next/Equip/Buy/Repair; lacks 3D turntable preview, paint swatches, wheel styles, and upgrade buttons).
  - **Rain ParticleSystem** (`EnvironmentController.rainParticles` is currently `null` in `BharatDriveBootstrap.cs`).
  - **4 Graphics Presets** (`LOW`, `MEDIUM`, `HIGH`, `ULTRA`) wired into UI settings.
  - **LocalizationManager** reading `StreamingAssets/Locales/*.json`.
  - **WebGL Build Support module** & WebGL PlayerSettings optimization.
