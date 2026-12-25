# Game Quality Score — Bharat Drive 3D (Unity WebGL)

**Evaluation Method:** Weighted 1–10 rubric scored strictly from live Unity WebGL browser testing (`http://127.0.0.1:4174/`, verified screenshots `final_step_31.png` and `final_step_51.png`, console & network traces).

## Before vs After — Phase 1 Baseline vs Cycle 3 Verified

| Category | Weight | Phase 1 | Cycle 3 | Weighted | Evidence & Honest Critique |
|---|---:|---:|---:|---:|---|
| Map size and exploration | 15% | 3.0 | **7.5** | 1.125 | Expanded `640 m` → connected **4 km × 4 km** 8-district `RoadNetwork` + 500 m chunk streaming (`WorldChunkManager`) + Minimap & Full Map (`M`); player verified driving MI Road → Pink City. Weakness: open sand expanses between districts. |
| Jaipur atmosphere and identity | 15% | 4.0 | **6.5** | 0.975 | Hawa Mahal tiered jharokha silhouette (`final_step_51.png`), Pink City arched facades, rooftop water tanks, LHD traffic, `Rs.` currency. Weakness: sparse street-level shops/vendors/signs in WebGL view. |
| Road quality | 10% | 3.0 | **7.0** | 0.700 | Cached PBR asphalt + bump map tiled per-segment (`final_step_51.png`), raised sidewalks, zebra crossings, chevron dividers, intersection signals. Weakness: junctions lack rounded curb fillets & painted lane arrows. |
| Building quality | 10% | 2.5 | **6.0** | 0.600 | Procedural PBR textures (arched Pink City, glass MI Road, Vaishali apartments, corrugated Sitapura, Sintex tanks). Weakness: box geometry without extruded 3D balconies/awnings. |
| Vehicle graphics | 10% | 3.0 | **5.5** | 0.550 | Fixed `localPosition` bug; full multi-part silhouette (`Chassis`, `Cabin`, `Roof`, bumpers, grille, headlights, brake lights, mirrors, plates, 4 wheels, shadow in `final_step_51.png`). Weakness: box-styled until `com.unity.cloud.gltfast` imports the 19 `.glb` models. |
| Lighting and environment | 10% | 5.0 | **6.5** | 0.650 | URP ACES Tonemapping, Bloom, Vignette, `ReflectionProbe`, Clear/Cloudy/Rain/Fog, Dawn/Day/Sunset/Night/Cycle, soft shadows. Weakness: shadow-bias stair-stepping on hood & tilted cube horizon hills (`final_step_51.png`). |
| Traffic and pedestrians | 10% | 4.5 | **6.5** | 0.650 | LHD NPC vehicles observed moving and overtaken on MI Road (`final_step_51.png`), red-light obedience, siren yielding, distance-throttled AI, sidewalk crowd + police. Weakness: simple silhouettes & rail-axis paths. |
| Driving gameplay | 10% | 5.5 | **8.0** | 0.800 | Real `WheelCollider` + `Rigidbody` physics (`0 → 108 KM/H`, `GEAR N → 5`, `DMG 0%`), 5 camera modes (`C`), Garage (16 vehicles, buy/select/paint/upgrades/repair), Pause, Missions, Save/Load. |
| Browser performance | 10% | 2.0 | **8.0** | 0.800 | Real Unity WebGL build (`~14.2 MB` total, `WEBGL4_EXIT=0`), `12/12` HTTP `200`, **0 console errors**, **`35–72+ FPS`** (`132 FPS` peak) in live WebGL canvas. |
| **Total Weighted Score** | **100%** | **3.60** | — | **6.85 / 10** | **+3.25 improvement across 3 live-tested cycles** |

## Categories Below 8.0 — Root Cause & Next Fix Plan
1. **Vehicle graphics (`5.5`):** Stylized boxes instead of bespoke curved meshes → Install `com.unity.cloud.gltfast` and instantiate the 19 copied `.glb` models inside `VehicleFactory.cs` & `TrafficManager.cs`.
2. **Building quality (`6.0`) & Atmosphere (`6.5`):** Empty sand spaces & box buildings → Add 3D cantilevered balconies/awnings, market stalls, roadside signage, and procedural filler blocks inside active chunks.
3. **Lighting (`6.5`) & Map (`7.5`):** Hood shadow stair-stepping & blocky horizon hills → Set `sun.shadowBias = 0.05f`, `shadowNormalBias = 0.4f`, higher cascade resolution, and replace tilted cube `AravalliRing` peaks with layered Unity `Terrain` or pyramid/dome ridge meshes.
4. **Traffic/Pedestrians (`6.5`) & Roads (`7.0`):** Add turn-at-intersection routing between segments, instanced street props, and painted turn arrows at junctions.
