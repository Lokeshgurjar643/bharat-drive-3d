# Technical Fix Plan — Improvement Sprint 02

## Execution Order (Incremental & Verified)
1. **GLB Integration (`com.unity.cloud.gltfast`) & `VehicleRegistry`:**
   - Install `com.unity.cloud.gltfast` via headless `Client.AddAndRemove` (`Assets/Editor/ProjectBootstrap/PackageInstaller.cs`) — verify compatibility with Unity `6000.7.1f1` and URP `17.7.0`.
   - Convert/extract all 19 `.glb` models into `Assets/Resources/Vehicles/*.prefab` (or imported assets loaded via `Resources` / `VehicleRegistry.cs`) so **WebGL needs zero runtime HTTP `.glb` parsing stalls** and shares GPU-instanced meshes & wheel sub-rigs (`wheel_fl`/`fr`/`rl`/`rr` or `wheel_f`/`r`) cleanly!
   - Preserve our multi-part fallback inside `VehicleFactory.cs` if any model is missing.
2. **Vehicles & Physics Polish (`VehicleFactory.cs`, `TrafficManager.cs`):**
   - Preserve Physics Root (`Rigidbody`, `BoxCollider`, `WheelCollider[4]`, `PlayerVehicleController`) and swap `BodyVisual` to use the real `.glb` vehicle prefab + attach spinning wheel sub-meshes, balanced automotive paint roughness (`0.48–0.58`, metallic `0.15–0.35`, never plastic!), headlights, brake lights, and emergency beacons.
   - Map `luxury_sedan` → `sedan` tint & `supercar` → `sports` tint cleanly so all 16 catalog entries map to valid GLBs.
   - Update `TrafficManager.cs` to instantiate pooled GLB variants with rotating wheels and distance throttling.
3. **Jaipur Buildings, Market Stalls & Filler Blocks (`JaipurBuildingFactory.cs`, `JaipurWorldBuilder.cs`):**
   - Replace single-box buildings with modular multi-part prefabs: ground-floor shopfronts & awnings, cantilevered balconies, jharokha frames, doors, signboards, boundary walls, rooftop water tanks & AC units.
   - Add Pink City/MI Road market stalls, food carts, street benches, bus shelters, and deterministic procedural filler blocks (small houses, parks, trees, walls, parking lots) inside active 500 m chunks so off-road views have rich Indian urban density without blocking roads.
4. **Lighting, Shadows & Layered Aravalli Hills (`EnvironmentController.cs`, `BharatDriveSceneSetup.cs`, `JaipurWorldBuilder.cs`):**
   - Fix `Mobile_RPAsset.asset` (or switch WebGL quality tier to a tuned balanced URP asset with `2048` or `1024` shadowmap, `2` cascades, soft shadows enabled, `shadowBias = 0.05f`, `shadowNormalBias = 0.4f`, `shadowDistance = 85m`) and test against hood & wheel shadows.
   - Replace rotated giant `AravalliRing` cubes with multi-layered procedural ridge `Mesh` terrain (`AravalliRidgeGenerator.cs`) using irregular vertex noise, multi-tone rocky/scrub shading, and atmospheric horizon blending!
5. **Road Markings, Turn Arrows & Intersection Graph Routing (`RoadNetwork.cs`, `TrafficManager.cs`, `PedestrianManager.cs`):**
   - Add procedural texture decals/strips at intersections: stop lines, straight/left/right painted turn arrows, dashed lane dividers, curbs, reflective studs, and speed breakers.
   - Upgrade `RoadNetwork.cs` to a true **connected junction graph** (`IntersectionNode` with valid incoming/outgoing `RoadSegmentDef` links) so `TrafficManager.cs` executes smooth bezier/curved left, right, and straight turns across intersections while obeying Red/Yellow/Green signals and LHD lanes!
6. **Three Autonomous Test & Rebuild Cycles (`WebOptimizer.BuildWebGL` + Live Browser QA):**
   - Verify every phase in WebGL (`Builds/WebGL`), capture screenshots across multiple vehicles, districts, lighting/shadows, intersections, and hills, and score honestly in `VISUAL_SCORECARD.md`.
