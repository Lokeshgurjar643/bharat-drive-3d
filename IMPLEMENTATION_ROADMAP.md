# Implementation Roadmap — Bharat Drive 3D (Unity WebGL Expansion)

| Phase / Cycle | Focus | Key Deliverables | Status |
|---|---|---|---|
| **Phase 1** | Complete Project Inspection | `PROJECT_AUDIT.md`, `CURRENT_GRAPHICS_REPORT.md`, `MAP_EXPANSION_PLAN.md`, `PERFORMANCE_BASELINE.md`, `GAME_QUALITY_SCORE.md` | **Done** |
| **Cycle 1** | 4 km × 4 km 8-District Map + PBR Textures + Initial WebGL | `ProceduralTextureLibrary.cs`, `WorldChunkManager.cs`, `RoadNetwork.cs`, `JaipurWorldBuilder.cs`, `EnvironmentController.cs`, `WebOptimizer.cs`, WebGL module installed | **Done (caught shader strip bug)** |
| **Cycle 2** | Bundled URP Shader Fix + HUD + Garage + World Interactor | `BharatDriveBaseLit.mat`, `WorldInteractor.cs`, `DrivingHudUI.cs` (Minimap, Map `[M]`, Garage upgrades/paint, 4 quality tiers), `LocalizationManager.cs` | **Done (caught hierarchy/collider/font bugs)** |
| **Cycle 3** | Hierarchy, Collider KeepAlive, Silhouette & Physics Polish + Live WebGL QA | `Assets/link.xml`, `localPosition` hierarchy fix, multi-part vehicle silhouette, `Rs.`/`|` HUD glyphs, spawn & torque tuning, **0 console errors**, live WebGL verified (`6.85 / 10`), review docs | **Done & Verified** |
| **Next Cycle (To Reach 8+)** | GLB Meshes + Shadow Polish + Terrain Hills + Async WebGL Locales | Install `com.unity.cloud.gltfast`, Unity `Terrain` Aravalli ridges, cascade bias tuning, denser Pink City bazaar props, async `UnityWebRequest` locale/OSM loader, laptop/Safari benchmark | Planned |
