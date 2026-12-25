# Loop 02 Visual QA Report (`QA_Captures/Loop_02`)

- **AvgEditorPlayFPS:** 448.7
- **ActiveTrafficCount:** 24
- **ConsoleErrors:** 0

## Gate Scorecard (Target >= 8.5/10, Zero Auto-Fails)

| Gate | Score | Status | Observed Result vs Loop 01 |
|---|---:|---|---|
| 1. Daylight & Sky | 8.5 / 10 | PASS | Warm sunlit afternoon sky, clean horizon haze, crisp Aravalli ridges with zero clipping gaps, zero black wall patches. |
| 2. Map Density (Pink + Modern + Zero Sand) | 7.8 / 10 | NEEDS FIX | Sidewalk-snapped Pink + Modern buildings & filled urban blocks eliminated desert sand; however aerial `06_Map_Aerial_Density.png` shows window textures on flat roofs and a slightly blocky grid ground texture. |
| 3. Roads, Markings & Indian Curbs | 7.9 / 10 | NEEDS FIX | Pink City intersection curbs are fixed and clean, Ram Niwas double-yellow + zebra crossing looks crisp, but `central_tonk` raised B&W median still crosses `(0,0,0)` in `05_Traffic_Intersection.png`. |
| 4. Trees, Dappled Shadows & Micro-Details | 8.1 / 10 | NEEDS FIX | Feathery alpha-clipped Neem leaves now cast dappled leaf shadows; minor exposed cylinder branches need tucking inside fuller 22-card crowns. |
| 5. Vehicle Realism | 8.0 / 10 | NEEDS FIX | Sculpted Crimson Thar SUV renders cleanly with hardtop and spare tire, but shaded rear paint, alloy rim, and smoked glass read slightly too dark due to backlit shadow & metallic absorption. |
| 6. Active LHD Traffic & Pedestrians | 8.6 / 10 | PASS | Rich active LHD Indian traffic (Auto-Rickshaw, Truck, Motorcycle, Scooter, Bus, Sedans) in both `01_Hero_BehindCar` & `04_AlbertHall_Garden` + walking sidewalk pedestrians. |
| 7. Landmarks & Aravalli Mountain Pass | 8.2 / 10 | NEEDS FIX | Albert Hall central dome and Ram Niwas facade are prominent and Aravalli ridges wrap cleanly, needs richer arched portico/wings + corner chhatris + foreground courtyard plaza. |
| 8. Dark-Glass HUD & 50-60 FPS WebGL | 8.0 / 10 | NEEDS FIX | Circular GPS minimap & tachometer look crisp without dial artifacts; top HUD cards still carry slight navy-blue tint from `R<B` in Linear color space and District Pill wraps onto 2 lines. |

## Loop 03 Fixes Applied
1. Re-calibrated `BakeVehicleGLBs.cs` PBR materials (brighter crimson Thar metallic paint `0.36`, satin silver alloy rims `0.48`, reflective smoked glass `0.72` alpha) and adjusted sun angle + ambient fill so rear vehicle details & alloys catch clean highlights.
2. Added solid terracotta/concrete `RoofTerrace` & `RoofSlab` caps to every Pink & Modern building so aerial views never draw window patterns on rooftops, and blended `UrbanBaseGround` with organic Perlin earth/stone patches.
3. Extended intersection gap splitting to `Median`, `DoubleYellow`, and `EdgeYellow` strips so ZERO central barriers cut across `05_Traffic_Intersection.png`.
4. Upgraded Neem canopies to 22 overlapping feathery cards hiding trunk joints; enriched Albert Hall wings, entry portico, corner chhatris & courtyard fountain; softened Ram Niwas wall arch contrast.
5. Neutralized HUD smoked charcoal (`Color32(18,18,20,226)` with `R==G==B`) and widened single-line `RAM NIWAS - ALBERT HALL` pill.
