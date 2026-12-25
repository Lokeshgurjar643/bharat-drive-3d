# Current Graphics Report — Bharat Drive 3D (Unity)

**Date:** 2026-12-25  
**Baseline State:** Initial compiled URP `17.7.0` scene (`Assets/Scenes/JaipurMain.unity`)  
**Screenshots Captured:** *Not yet captured* — Unity Editor is currently closed (headless compile verified only). Interactive Editor Play Mode screenshots must be captured in Cycle 1 before claiming visual upgrades.

## 1. Visual Strengths Present
- Linear color space (`m_ActiveColorSpace: 1`) configured.
- URP **ACES Tonemapping**, subtle **Bloom** (`0.35 @ 0.95`), and **Vignette** (`0.20`) active on `BharatDriveVolumeProfile.asset`.
- Main camera `UniversalAdditionalCameraData.renderPostProcessing = true`.
- Soft directional sunlight shadows enabled; dynamic Dawn/Day/Sunset/Night/Cycle color grading & streetlight night activation implemented in `EnvironmentController.cs`.

## 2. Biggest Visual Weaknesses (Honest Audit)
1. **Untextured solid-color materials:** Every building, road, curb, tree, and vehicle uses flat `Universal Render Pipeline/Lit` `_BaseColor` without albedo, normal, roughness, or bump maps.
2. **Primitive block buildings & vehicles:** Buildings are single cubes with parapet caps (no windows, balconies, arches, jharokhas, shopfronts, awnings, signage, rooftop tanks, or AC units). Vehicles use box chassis/cabins instead of the **19 copied `.glb` models** (`com.unity.cloud.gltfast` not yet installed).
3. **Minimal road detail:** Missing asphalt grain texture, dashed lane lines, directional arrows, zebra crossings, stop lines, concrete medians/chevrons, raised curbs, footpaths, drainage covers, and road signs.
4. **Short shadow distance (`40 m`):** In `QualitySettings.asset`, shadows pop out too close to the player at highway speeds.
5. **No sky dome, reflection probes, or baked lighting:** Using default URP skybox with no procedural clouds, no `ReflectionProbe`, and no ambient occlusion / light probes.
6. **Unwired Rain particles & flat trees:** `env.rainParticles` is `null`, and trees are single cylinder + sphere primitives instead of multi-cluster Neem/Palm/Ashoka silhouettes.
7. **2 Quality tiers instead of 4:** `QualitySettings.asset` only defines `Mobile` and `PC`, lacking `LOW`, `MEDIUM`, `HIGH`, and `ULTRA` presets tuned for WebGL and laptops.

## 3. Immediate Graphics Upgrade Targets (Cycle 1–3)
- Procedural **PBR `Texture2D` library** (`ProceduralTextureLibrary.cs`): asphalt + bump + lane markings, Pink City scalloped arch facades, MI Road glass offices, Vaishali Nagar apartments, Tonk Road commercial towers, Industrial corrugated steel, Rural terracotta/mud walls, sidewalk pavers, concrete chevron dividers, Indian road signs, shopfront banners.
- Install **`com.unity.cloud.gltfast`** so all **19 `.glb` models** import cleanly for both player & NPC traffic/pedestrians.
- Architectural building generator creating multi-floor facades, recessed windows/balconies, jharokhas, awnings, signs, and rooftop Sintex tanks.
- Multi-cluster Neem, 7-frond Palm, and Ashoka vegetation + rocky Aravalli hill silhouettes.
- Wire `RainParticleSystem` + cloudy/fog/wet-road smoothness transitions + procedural gradient sky dome + `ReflectionProbe`.
- Increase shadow distance to `90–140 m` on High/Ultra (scaled down to `45–65 m` on Low/Medium for WebGL).
