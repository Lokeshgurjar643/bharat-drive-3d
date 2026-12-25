# Graphics Review — Bharat Drive 3D (Unity WebGL)

**Inspected Build:** Iteration 3 WebGL (`http://127.0.0.1:4174/`)  
**Visual Evidence:** `final_step_31.png` (Iteration 2) vs `final_step_51.png` (Iteration 3)

## Visual Improvements Verified Between Cycles
- **Vehicle Assembly Fixed:** Iteration 2 rendered 4 disconnected wheels (`final_step_31.png`) due to `CreateBox` setting world `position` instead of `localPosition`. Iteration 3 (`final_step_51.png`) renders the complete hatchback (chassis, cabin glass, roof, mirrors, bumpers, grille, headlights, brake lights, wheels, grounded shadow).
- **Material & Texture Quality:** Asphalt now shows per-segment tiled grain + subtle normal bump without stretching across kilometers. Pink City buildings display terracotta arched window grids and rooftop Sintex water tanks.
- **HUD Font Clarity:** Replaced missing `LegacyRuntime.ttf` `₹` and `•` glyphs with crisp `Rs.` and `|` separators (`Jaipur Swift Hatchback | Rs. 22,000 | LV 1`, `GEAR 2 | FUEL 100% | DMG 0%`).
- **Sky & Weather:** URP ACES Tonemapping + `Weather: Cloudy` transition verified live with soft shadows and zero magenta/missing shaders (`BharatDriveBaseLit.mat` prevents stripping).

## Remaining Visual Defects Observed in `final_step_51.png`
1. **Shadow Stair-Stepping on Vehicle Hood:** Visible jagged shadow stripes across the red hood from low shadow bias / 2-cascade WebGL resolution. Fix: raise `shadowNormalBias` to `0.45` and use 1024–2048 directional shadow resolution on High/Ultra.
2. **Angular Horizon Mountains:** `AravalliRing` uses rotated giant cubes along the perimeter, which visibly read as flat rectangular slabs against the sky. Replace with a stepped multi-ridge heightmap `Terrain` or beveled low-poly mountain cones.
3. **Open Sand Terrain Gaps:** Off-road areas between road corridors look flat and bare; needs instanced shrubs, low boundary walls, and denser bazaar blocks inside active 500 m chunks.
4. **Placeholder Box Vehicle Geometry:** Replace box silhouettes with the 19 copied `.glb` meshes via `com.unity.cloud.gltfast`.
