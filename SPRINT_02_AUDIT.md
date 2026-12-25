# BHARAT DRIVE 3D — SPRINT 02 PHASE 1 AUDIT REPORT

**Date:** 2026-12-25  
**Target Project:** `D:/Games/BharatDrive3D_Unity` (`BharatDrive3D_Unity`)  
**Scope:** Phase 1 Read-Only Codebase & 19-GLB Asset Audit (zero source code edits performed during this audit step).

---

## 1. Engine, Render Pipeline & Package Environment

| Component | Detected Value | Source | Notes / WebGL Impact |
|---|---|---|---|
| **Unity Editor** | `6000.7.1f1 (d6f3d73be958)` | `ProjectSettings/ProjectVersion.txt` | Unity 6 LTS with Web Build Support installed |
| **Render Pipeline** | Universal Render Pipeline (`com.unity.render-pipelines.universal` `17.7.0`) | `Packages/manifest.json`, `Assets/Settings/Mobile_RPAsset.asset` | URP Asset v15; `PC_RPAsset` (`1`) is excluded from `WebGL`; **`Mobile_RPAsset` (`0`) is active for `WebGL`** |
| **WebGL Quality Tier** | `Mobile` (`index 0`, `m_RenderScale: 0.8`, `m_MSAA: 1` [Disabled]) | `ProjectSettings/QualitySettings.asset`, `Assets/Settings/Mobile_RPAsset.asset` | `0.8x` render scale + MSAA disabled causes jagged diagonal edges on lane dividers and car silhouettes |
| **glTF / GLB Importer** | `com.unity.cloud.gltfast` `6.4.0` | `Packages/manifest.json` | Installed & verified; imports `.glb` assets as Editor Prefabs (`Assets/Resources/BharatModels/*.prefab`) avoiding runtime parsing stalls in WebGL |
| **Input / Camera / UI** | `com.unity.inputsystem` `6.7.0`, `com.unity.cinemachine` `3.1.8`, `com.unity.ugui` `2.7.0` | `Packages/manifest.json` | Uses New Input System (`Keyboard.current`) + uGUI `ScreenSpaceOverlay` (`1280×720`) |
| **Shadows (Mobile URP)** | `1024px` main shadowmap, `2` cascades, `ShadowDistance: 85`, `DepthBias: 0.05`, `NormalBias: 0.4`, `SoftShadowsSupported: 1` | `Assets/Settings/Mobile_RPAsset.asset`, `BharatDriveSceneSetup.cs` | Bias calibrated cleanly for WebGL, though `m_MSAA: 1` and `m_RenderScale: 0.8` soften clarity |

---

## 2. Core Vehicle Architecture & Codebase Inspection

### 2.1 Existing Hierarchy (`VehicleFactory.cs` & `PlayerVehicleController.cs`)
`VehicleFactory.CreatePlayerVehicle` already separates physics and visuals into a clean hierarchy:
- `PlayerVehicle_<id>` (`Rigidbody`, `BoxCollider` sized `width*0.90 × height*0.62 × length*0.90`, `PlayerVehicleController`)
  - `WC_0 .. WC_3` (`WheelCollider` FL, FR, RL, RR at `track = isTwoWheeler ? 0.08f : width * 0.45f`, `wheelZ = length * 0.33f`)
  - `BodyVisual`
    - `BrakeL`, `BrakeR` (emissive cubes placed at `±width*0.34, height*0.44, -length*0.49`)
    - `Headlight` × 2 (`Spot`, range `44m`, spotAngle `55°`, toggled by `[L]`)
    - `SirenLight` × 2 (`Point` red/blue, for `spec.isEmergency` vehicles, toggled by `[E]`)
    - `GLB_Model` (instantiated from `VehicleAssetRegistry` or `Resources/BharatModels/<id>`, fallback `BuildFallbackVisual` if null)

### 2.2 Critical Phase 1 Findings & Weaknesses in Vehicle Systems
1. **Un-calibrated PBR Materials on GLBs (`GlbModelImporter.cs` & `VehicleFactory.cs`):**
   - All 19 GLBs import with `Shader Graphs/glTF-pbrMetallicRoughness` using raw glTF metallic/roughness factors (`paint_body` `metallicFactor = 0.14–0.60`, `roughnessFactor = 0.24–0.44`, i.e., smoothness `0.56–0.76`; `trim` `roughnessFactor = 0.72–0.85`).
   - `GlbModelImporter` only sets `m.enableInstancing = true`, and `VehicleFactory.ApplyVehicleColor` only re-tints `_BaseColor`/`baseColorFactor` on nodes whose names contain `chassis|body|hood|roof|door|cab`.
   - **Gap vs Target:** Target clearcoat paint requires `Metallic 0.35–0.65`, `Smoothness 0.78–0.88`; tinted glass requires dark transparent/fade `Smoothness 0.92`; tires require dark charcoal `#1F1F22` (`Smoothness 0.15–0.22`) instead of shared plastic trim; headlights/taillights need emissive materials on the GLB meshes rather than external protruding boxes (`BrakeL`/`BrakeR`).
2. **Two-Wheeler / Three-Wheeler Wheel Binding Conflict (`VehicleFactory.BindGlbWheels` + `PlayerVehicleController.FixedUpdate`):**
   - `BindGlbWheels` maps 4 slots (`FL, FR, RL, RR`) by falling back `fl`/`fr` → `wheel_f` and `rl`/`rr` → `wheel_r`.
   - On `motorcycle`, `scooter`, `auto`, `loader`, and `rickshaw`, both `WC_0` (`-track`) and `WC_1` (`+track`) call `wc.GetWorldPose(out pos, out rot)` and write to the **same** `wheel_f` Transform every `FixedUpdate`, pulling the single front wheel laterally off-center onto `+track` (`FR`).
3. **2 Missing Catalog Entries Without Direct `.glb` Files (`VehicleCatalog.cs` vs `VehicleAssetRegistry.cs`):**
   - `VehicleCatalog.Vehicles` defines **16** playable vehicles, whereas `Assets/BharatDrive/Models/` contains **16 vehicle GLBs** (`ambulance, auto, bus, coach, hatchback, loader, motorcycle, pickup, police_suv, rickshaw, scooter, sedan, sports, suv, tractor, truck`) + **3 character GLBs** (`pedestrian, police, vendor`).
   - Playable IDs `luxury_sedan` and `supercar` alias to `sedan`/`sports` **only** inside `VehicleAssetRegistry.GetPrefab`, so direct `Resources.Load("BharatModels/luxury_sedan")` calls (or `Registry == null`) fall back to `BuildFallbackVisual()` primitive boxes.
   - `TrafficManager._poolTypes` pools 14 IDs and omits `luxury_sedan`/`supercar`.
4. **Coordinate / Track Alignment Offsets (`VehicleFactory.cs` vs GLB Rig Positions):**
   - All 19 GLBs face **`+Z` forward** (validated: front wheel `Z > 0`, rear wheel `Z < 0`, e.g. `hatchback` `wheel_fl.z = +1.16`, `wheel_rl.z = -1.14`), so `VehicleFactory`'s `if (flCheck.position.z < visual.transform.position.z) Rotate(0,180,0)` stays at `0°` (`+Z`).
   - **Important Scale / Track Mismatches:**
     - `VehicleCatalog.Vehicles` uses slightly wider/longer bounds than several GLB rigs (e.g. `hatchback`: GLB wheel `x=±0.82, z=+1.16/-1.14` vs `WC` `track=0.774, z=±1.205`; `tractor`: GLB `width=0.98m, length=2.55m, frontWheelY=0.36, rearWheelY=0.68` vs `VehicleCatalog` `width=1.88m, length=3.15m, uniform wheelRadius=0.62m`; `motorcycle`/`scooter`: GLB `length=1.05m/0.86m` vs `VehicleCatalog` `2.05m/1.72m`!).
     - Because `FixedUpdate` overwrites `wheelMeshes[i].position = pos` from `WC` offsets, mismatched `WC` track/wheelbase/radius values stretch or offset GLB wheels relative to their wheel arches unless wheel colliders read GLB wheel anchor positions or scale offsets are calibrated per model.
5. **External `BrakeL`/`BrakeR` Primitive Cubes (`VehicleFactory.cs` lines 36–37):**
   - `CreateBox` creates `0.24 × 0.12 × 0.05` cubes at `±spec.width*0.34, height*0.44, -length*0.49`, which protrude behind curved/short GLB bodies (`auto`, `tractor`, `hatchback`, `motorcycle`).
6. **NPC Traffic Material & Contact Shadow (`TrafficManager.cs` lines 97–131):**
   - `BuildPooledNpcVehicle` instantiates the GLB prefabs with a single `BoxCollider`, gathers `wheel_*` transforms, and spins them on `X` (`wheels[w].Rotate(deg, 0f, 0f, Space.Self)`), which works cleanly, **but** NPCs inherit un-calibrated GLB materials, skip `luxury_sedan`/`supercar`, and neither player nor NPC vehicles have soft chassis contact shadows (Phase 4 target).

---

## 3. Complete Inventory of All 19 `.glb` Assets (`Assets/BharatDrive/Models/`)

All 19 files were inspected directly from binary glTF 2.0 headers (`magic = 0x46546c67`, `version = 2`), `GLB_ASSET_INVENTORY.md`, `Assets/Settings/VehicleAssetRegistry.asset`, and `Assets/Resources/BharatModels/*.prefab`. **All 19 are valid (`0` embedded textures/images; geometry uses glTF material PBR color factors) and imported cleanly with `glTFast 6.4.0`.**

| # | Asset Path (`Assets/BharatDrive/Models/...`) | Category | Size (Bytes) | Tris | Meshes | GLTF Mats / Prefab Slots | Dimensions `W×H×L (m)` | Wheel Nodes / Anim Clips | GlTF Orientation & Wheel Offset Notes (vs `VehicleCatalog`) | Import Status |
|---:|---|---|---:|---:|---:|---|---|---|---|---|
| 1 | `ambulance.glb` | Emergency | 59,300 | 864 | 36 | 12 / 36 | `2.08×1.56×5.20` | `wheel_fl/fr/rl/rr` (`0` clips) | `+Z` fwd; wheels `±0.96, y=0.36, z=±1.62` (vs `WC ±0.936, ±1.716`) | **OK** (`BharatModels/ambulance`) |
| 2 | `auto.glb` | Three-Wheeler | 50,960 | 800 | 30 | 9 / 30 | `1.34×0.88×2.28` | `wheel_f`, `wheel_rl/rr` (`0` clips) | `+Z` fwd; 3-wheel rig `wheel_f(0,0.22,1.08)`, `rl/rr(±0.58,0.22,-0.80)`. Needs 3-wheel `BindGlbWheels` fix | **OK** (`BharatModels/auto`) |
| 3 | `bus.glb` | Heavy | 64,776 | 1,080 | 36 | 12 / 36 | `2.54×1.46×9.60` | `wheel_fl/fr`, dual `rl/rr` (`0` clips) | `+Z` fwd; `fl/fr(±1.16,0.48,3.10)`, `rl/rr(±1.06,0.48,-2.60)` | **OK** (`BharatModels/bus`) |
| 4 | `coach.glb` | Heavy | 59,380 | 1,032 | 32 | 11 / 32 | `2.56×2.75×10.60` | `wheel_fl/fr`, dual `rl/rr` (`0` clips) | `+Z` fwd; `fl/fr(±1.18,0.50,3.40)`, `rl/rr(±1.08,0.50,-2.90)` | **OK** (`BharatModels/coach`) |
| 5 | `hatchback.glb` | Car | 55,344 | 836 | 33 | 11 / 33 | `1.74×0.62×3.68` | `wheel_fl/fr/rl/rr` (`0` clips) | `+Z` fwd; `±0.82, y=0.31, z=+1.16/-1.14`; raw paint `m=0.38, r=0.34` (needs clearcoat upgrade) | **OK** (`BharatModels/hatchback`) |
| 6 | `loader.glb` | Three-Wheeler | 34,444 | 596 | 18 | 8 / 18 | `1.52×1.32×3.05` | `wheel_f`, `wheel_rl/rr` (`0` clips) | `+Z` fwd; 3-wheel rig `wheel_f(0,0.24,1.18)`, `rl/rr(±0.64,0.24,-1.02)` | **OK** (`BharatModels/loader`) |
| 7 | `motorcycle.glb` | Two-Wheeler | 74,872 | 1,628 | 39 | 9 / 39 | `0.78×0.74×1.05` | `wheel_f`, `wheel_r` + spokes (`0` clips) | `+Z` fwd; 2-wheel rig `wheel_f(0,0.33,0.72)`, `wheel_r(0,0.33,-0.68)` (mesh length compact vs catalog `2.05m`, scale `~1.4x` candidate) | **OK** (`BharatModels/motorcycle`) |
| 8 | `pedestrian.glb` | Character | 30,148 | 292 | 12 | 5 / 12 | `0.32×0.74×0.22` | `0` wheels / **7 clips** (`Idle`..`PoliceDirect`) | `+Z` fwd human rig; height ~1.7m stacked hierarchy | **OK** (`BharatModels/pedestrian`) |
| 9 | `pickup.glb` | Heavy/Utility | 49,120 | 816 | 27 | 11 / 27 | `1.88×0.78×4.90` | `wheel_fl/fr/rl/rr` (`0` clips) | `+Z` fwd; `fl/fr(±0.90,0.38,1.62)`, `rl/rr(±0.90,0.38,-1.42)` | **OK** (`BharatModels/pickup`) |
| 10 | `police.glb` | Character | 36,412 | 368 | 16 | 8 / 16 | `0.34×0.74×0.25` | `0` wheels / **7 clips** (`Idle`..`PoliceDirect`) | `+Z` fwd khaki traffic police rig | **OK** (`BharatModels/police`) |
| 11 | `police_suv.glb` | Emergency | 50,816 | 780 | 29 | 13 / 29 | `1.94×0.78×4.55` | `wheel_fl/fr/rl/rr` (`0` clips) | `+Z` fwd; `fl/fr(±0.92,0.39,1.44)`, `rl/rr(±0.92,0.39,-1.40)` | **OK** (`BharatModels/police_suv`) |
| 12 | `rickshaw.glb` | Three-Wheeler | 83,004 | 2,028 | 40 | 8 / 40 | `1.04×1.05×1.10` | `wheel_f`, `wheel_rl/rr` + spokes (`0` clips) | `+Z` fwd cycle-rickshaw (`wheel_f` at `y=0.38, z=0.86`, `rl/rr` at `y=0.40`); traffic/NPC candidate | **OK** (`BharatModels/rickshaw`) |
| 13 | `scooter.glb` | Two-Wheeler | 38,784 | 708 | 21 | 9 / 21 | `0.68×0.70×0.86` | `wheel_f`, `wheel_r` (`0` clips) | `+Z` fwd; `wheel_f(0,0.21,0.56)`, `wheel_r(0,0.21,-0.54)` (scale `~1.25x` candidate vs catalog `1.72m`) | **OK** (`BharatModels/scooter`) |
| 14 | `sedan.glb` | Car | 55,136 | 828 | 33 | 11 / 33 | `1.84×0.66×4.42` | `wheel_fl/fr/rl/rr` (`0` clips) | `+Z` fwd; `fl/fr(±0.86,0.33,1.40)`, `rl/rr(±0.86,0.33,-1.34)`; also aliased for `luxury_sedan` | **OK** (`BharatModels/sedan`) |
| 15 | `sports.glb` | Car | 48,792 | 768 | 28 | 10 / 28 | `1.98×0.70×4.46` | `wheel_fl/fr/rl/rr` (`0` clips) | `+Z` fwd; `fl/fr(±0.94,0.33,1.38)`, `rl/rr(±0.94,0.35,-1.36)`; also aliased for `supercar` | **OK** (`BharatModels/sports`) |
| 16 | `suv.glb` | Car | 56,412 | 872 | 33 | 11 / 33 | `2.00×0.80×4.62` | `wheel_fl/fr/rl/rr` (`0` clips) | `+Z` fwd; `fl/fr(±0.94,0.40,1.46)`, `rl/rr(±0.94,0.40,-1.42)` | **OK** (`BharatModels/suv`) |
| 17 | `tractor.glb` | Heavy | 45,672 | 844 | 23 | 9 / 23 | `0.98×1.36×2.55` | `wheel_fl/fr/rl/rr` (`0` clips) | `+Z` fwd; narrow front `±0.62, y=0.36, z=1.08`, wide/tall rear `±0.84, y=0.68, z=-0.78`. Needs distinct front/rear `WC.radius` (`0.36`/`0.68`) & scale `~1.15x` | **OK** (`BharatModels/tractor`) |
| 18 | `truck.glb` | Heavy | 107,748 | 1,680 | 66 | 15 / 66 | `2.48×1.98×7.60` | `wheel_fl/fr`, dual `rl/rr` (`0` clips) | `+Z` fwd; `fl/fr(±1.10,0.52,2.65)`, `rl/rr(±1.00,0.52,-2.05)` | **OK** (`BharatModels/truck`) |
| 19 | `vendor.glb` | Character | 33,544 | 344 | 14 | 6 / 14 | `0.32×0.74×0.25` | `0` wheels / **7 clips** (`Idle`..`PoliceDirect`) | `+Z` fwd street vendor rig | **OK** (`BharatModels/vendor`) |

---

## 4. Visual & Technical Gap Matrix vs Target Reference Screenshots (Phases 1–5)

1. **Phase 1 — Vehicles (Immediate Next Implementation Target):**
   - Calibrate GLB materials across all 16 vehicle prefabs + runtime `VehicleFactory`: metallic clearcoat paint (`Metallic 0.35–0.65`, `Smoothness 0.78–0.88`), dark tinted transparent/reflective glass (`Smoothness 0.92`), matte charcoal tires (`#1F1F22`, `Smoothness 0.15–0.22`), and integrated emissive headlights/taillights toggled cleanly via `[L]` & brake input without floating `BrakeL/BrakeR` cubes.
   - Fix `BindGlbWheels` so 2-wheelers (`motorcycle`, `scooter`) and 3-wheelers (`auto`, `loader`, `rickshaw`) average left/right front collider poses instead of snapping `wheel_f` onto `+track`.
   - Sync `WheelCollider` anchor coordinates & front/rear radii (`tractor` front `0.36m` / rear `0.68m`) directly from validated GLB wheel node positions so wheels sit cleanly in wheel arches.
   - Ensure `luxury_sedan` & `supercar` resolve cleanly even without an editor-assigned `Registry` reference, and include them in `TrafficManager`.

2. **Phase 2 — Roads, Anti-Aliasing & Indian Curbs:**
   - Enable Trilinear filtering + `Aniso Level = 8`–`16` + MipMaps on all `ProceduralTextureLibrary` road/marking textures, plus raise WebGL `Mobile_RPAsset` `RenderScale` (`1.0`) and `MSAA` (`2x`) within WebGL budget to eliminate shimmering lines.
   - Replace solid `Line_<id>` cubes with offset (`+0.015f–0.02f`) dashed white lane dividers, yellow edge lines, stop lines, zebra crossings, directional turn arrows, yellow-box junction markings, and continuous 3D black-and-white curbs (`0.15m` height) flanking sidewalks.

3. **Phase 3 — Street-Edge Jaipur Architecture & Sand Elimination:**
   - Replace `JaipurWorldBuilder.PopulateBuildings` random setback exclusion (`|z| < 34`, `|x| < 36`) with deterministic street-edge lot placement aligned directly `0.5m–1.5m` outside city sidewalks, leaving zero exposed sand along MI Road & Pink City corridors.
   - Upgrade `JaipurBuildingFactory` facades (Pink City arches, jharokha balconies, chhatri rooftops; MI Road showrooms, shutters, awnings; Vaishali Nagar boundary walls, iron gates, Neem trees) and fill inner urban blocks with parks/parking/stalls + GPU-instanced roadside trees, streetlights, carts, and shelters.

4. **Phase 4 — Jaipur Skybox, Lighting, Contact Shadows & Aravalli Ridges:**
   - Add a tuned Procedural Skybox + warm sandstone horizon haze (`ExponentialSquared`), `#FFF0D6` afternoon sunlight + gradient ground bounce, lightweight soft dark contact-shadow quads under every vehicle chassis, and textured multi-layered Aravalli hills (`AravalliRidgeGenerator`).

5. **Phase 5 — Dark-Glass HUD Polish & WebGL Verification:**
   - Upgrade `DrivingHudUI.cs` rectangles to a bottom-left circular GPS minimap + district pill, bottom-right circular dark-glass tachometer (`KM/H`, RPM arc, Gear, Fuel/Damage bars), compact top-left mission badge, compact top-right toolbar, GPU instancing/LOD/texture size caps (`<= 1024px`), and final zero-error WebGL build & verification checklist.

---

**Phase 1 Audit Status:** Complete. No C#, scene, or asset files were modified during this audit. Ready for your confirmation to begin **Phase 1 Implementation (Vehicle PBR, Wheel Rig Alignment, and Prefab/Traffic Registry Upgrade)**.
