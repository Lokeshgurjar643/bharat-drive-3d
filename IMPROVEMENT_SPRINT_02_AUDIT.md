# Improvement Sprint 02 — Phase 1 Audit

**Date:** 2026-12-25  
**Unity Project:** `D:\Games\BharatDrive3D_Unity` (`6000.7.1f1` LTS, URP `17.7.0`)

## 1. Audited Systems & Findings

### `VehicleFactory.cs` & Hierarchy
- Currently constructs stylized URP primitive bodies (`Chassis`, `Cabin`, `Roof`, bumpers, grille, headlights, brake lights, mirrors, plates) on `BodyVisual`, plus 4 `WheelCollider`s and cylinder tires/rims.
- **Gap:** None of the 19 `.glb` files in `Assets/BharatDrive/Models/` are referenced because `com.unity.cloud.gltfast` is not yet installed in `Packages/manifest.json`.
- **Material note:** `bodyMat` has `smoothness = 0.65f, metallic = 0.25f` — slightly glossy; needs balanced automotive clearcoat/roughness + darker tire/trim contrast.

### `TrafficManager.cs` & `RoadNetwork.cs`
- Spawns `18` / `28` / `38` pooled agents across `RoadNetwork.Roads` (`16` segments), driving on the left side (`Vector3.Cross(segDir, Vector3.up)`), checking `TrafficSignalController.IsRedForDirection`, player siren yield, and neighbor spacing.
- **Gaps:**
  1. Uses single primitive box `Body` + `Cabin` + 4 wheel boxes instead of the 19 `.glb` vehicle models or spinning wheels.
  2. No intersection graph connectivity — each NPC moves back-and-forth / loops along its single starting `RoadSegmentDef` (`dist >= length -> dist = 0`) instead of turning Left / Right / Straight smoothly at junctions!
  3. No wheel rotation visual on NPCs.

### Render Pipeline, Shadows & `AravalliRing`
- `QualitySettings.asset` maps **`WebGL: 0` (`Mobile`)**, so WebGL uses `Mobile_RPAsset.asset`!
- **`Mobile_RPAsset.asset` shadow root cause verified:** `m_MainLightShadowmapResolution: 1024`, `m_ShadowCascadeCount: 1`, `m_ShadowDepthBias: 1`, `m_ShadowNormalBias: 1`, `m_SoftShadowsSupported: 0` — directly explaining the stair-stepped hood shadow seen in `final_step_51.png`.
- **`AravalliRing` (`JaipurWorldBuilder.cs`):** Uses 20 giant rotated cubes (`460 × 82 × 260`), visibly reading as rectangular slabs on the horizon.
- **Active chunks & empty spaces:** `WorldChunkManager.cs` manages 64 chunks (`500 m`), but `PopulateBuildings` skips wide bands and places ~140 boxes across `16 km²`, leaving wide bare sand plains off-road.
- **Road markings:** Asphalt + sidewalks + chevron dividers + zebra crossings exist, **but** intersections lack painted turn arrows (straight/left/right), stop bars, reflective cat's-eyes, curbs, and district road signs.

### 19 GLB Models Verified (`Assets/BharatDrive/Models/`)
- All **19** `.glb` files have valid `glTF 2.0` binary headers, **`0` embedded textures** (lightweight PBR `baseColorFactor` materials — total ~987 KB for all 19!), valid `+Z` vehicle dimensions, and exact `wheel_*` rig node names.
- All **3** character GLBs (`pedestrian`, `police`, `vendor`) carry **7** animation clips (`Idle`, `Walk`, `Run`, `Turn`, `Wave`, `Talk`, `PoliceDirect`).
- **Status:** Unimported in Unity pending `com.unity.cloud.gltfast` evaluation & installation.
