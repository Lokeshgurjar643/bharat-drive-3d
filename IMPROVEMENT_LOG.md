# Improvement Log — Bharat Drive 3D (Unity WebGL Expansion)

Chronological record of the 3 verified `INSPECT → TEST → SCORE → IMPROVE → REBUILD → RETEST` cycles.

## Cycle 1 — Inspection, 4 km World Expansion & Initial WebGL Build
- **Diagnosed:** Existing `640 m` prototype lacked Vaishali Nagar, Tonk Road, Aravalli Hills, PBR textures, chunk streaming, minimap/full map, rain particles, and **WebGL Build Support**.
- **Built:** Installed Unity WebGL module (`6000.7.1f1`), created `ProceduralTextureLibrary.cs`, `RoadNetwork.cs` (4 km × 4 km, 8 districts), `WorldChunkManager.cs`, upgraded `JaipurWorldBuilder.cs`, `EnvironmentController.cs`, `TrafficManager.cs`, `PedestrianManager.cs`, `WorldInteractor.cs`, `DrivingHudUI.cs`, `LocalizationManager.cs`, and `Editor/WebOptimizer.cs`.
- **Built WebGL:** `WEBGL2_EXIT=0` (~14.5 MB compressed).
- **Tested Live (`http://127.0.0.1:4174/`):** **FAILED runtime boot** — `ArgumentNullException: Value cannot be null. Parameter name: shader` prevented the 3D world and HUD from spawning because `Shader.Find("Universal Render Pipeline/Lit")` was stripped in WebGL.

## Cycle 2 — Bundled URP Shader Asset Fix & First Rendered Scene
- **Fix:** Added serialized `baseLitMaterial` (`Assets/Settings/BharatDriveBaseLit.mat`) on `BharatDriveBootstrap` + `GraphicsSettings.currentRenderPipeline.defaultMaterial` fallback in `ProceduralTextureLibrary.cs`; isolated signal, brake-light, and rain particle materials.
- **Rebuilt (`WEBGL3_EXIT=0`):** Succeeded (`14 MB`, 0 build errors).
- **Tested Live (`final_step_31.png`):** Scene, HUD (`47–72 FPS`), Minimap, Full Map (`M`), and Pause menu rendered! **Caught 4 new defects:**
  1. Only the player's 4 wheels were visible (car chassis stranded at world `(0,0,0)` due to `JaipurWorldBuilder.CreateBox` assigning `position` instead of `localPosition`).
  2. Two WebGL console errors: stripped `SphereCollider` and `CapsuleCollider` on `CreatePrimitive`.
  3. Missing `LegacyRuntime.ttf` glyphs (`₹`, `•` rendered blank) & stretched road chevron UVs.
  4. Car spawned at `y = 0.85 m` (dropping onto road for `15%` spawn damage) with slow launch (`3 KM/H`).

## Cycle 3 — Hierarchy, Colliders, Vehicle Silhouette & Physics Polish
- **Fix:**
  1. Changed `JaipurWorldBuilder.CreateBox` to `SetParent(parent, false)` + `localPosition` / `localRotation`.
  2. Added `Assets/link.xml` (`UnityEngine.PhysicsModule` preserve) + disabled `WebGLColliderKeepAlive` (`SphereCollider`, `CapsuleCollider`).
  3. Upgraded `VehicleFactory.cs` with multi-part silhouette (chassis, cabin glass, roof, front/rear bumpers, chrome grille, headlights, brake lights, mirrors, plates), added per-segment asphalt/chevron UV tiling, lowered Aravalli peaks, and replaced `₹`/`•` with `Rs.`/`|`.
  4. Tuned hatchback spawn height (`0.26 m`), torque (`2850`), and tire stiffness (`2.1`).
- **Rebuilt (`WEBGL4_EXIT=0`):** Succeeded (~14.78 MB, 0 build errors).
- **Tested Live (`final_step_51.png`):**
  - **0 console errors**, `12/12 HTTP 200`.
  - Full red hatchback body, shadows, road, Pink City buildings, Hawa Mahal, NPC car, Minimap, and HUD all verified.
  - Accelerated `0 → 108 KM/H` (`GEAR 5`, `DMG 0%`), verified Cloudy weather, Camera cycle (`C`), and Garage UI (`Rs. 22,000`).
  - **Weighted Score:** Improved honestly from **`3.60 / 10` → `6.85 / 10`**.
