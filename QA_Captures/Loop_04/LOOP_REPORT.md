# Loop 04 Visual QA Report (`QA_Captures/Loop_04`)

- **AvgEditorPlayFPS:** 407.1
- **ActiveTrafficCount:** 24
- **ConsoleErrors:** 0

## Gate Scorecard (Target >= 8.5/10, Zero Auto-Fails)

| Gate | Score | Status | Observed Result vs Loop 03 |
|---|---:|---|---|
| 1. Daylight & Sky | 8.8 / 10 | PASS | Warm bright Indian afternoon sky, clean haze, grounded diagonal shadows, craggy Aravalli ridges. |
| 2. Map Density (Pink + Modern + Zero Sand) | 8.8 / 10 | PASS | Every building in `06_Map_Aerial_Density` has proper concrete or terracotta roof slabs (zero window textures on roofs), dense inner urban blocks with zero sand desert. |
| 3. Roads, Markings & Indian Curbs | 8.9 / 10 | PASS | Spotless intersections (`05_Traffic_Intersection`), double-yellow + zebra + turn arrows + Aniso-16 asphalt + B&W curbs. |
| 4. Trees, Dappled Shadows & Micro-Details | 8.7 / 10 | PASS | Lush feathery 22-card Neem trees casting dappled shadows, heritage lamps, sagging power wires, bougainvillea, vendor thelas. |
| 5. Vehicle Realism | 7.6 / 10 | NEEDS FIX | Root-caused why Thar hardtop/bumper/spare well rendered silver-grey: `"trim".Contains("rim")` in `BakeVehicleGLBs.cs` matched the alloy `rim` material branch (`_BaseColor: 0.84, 0.86, 0.90`, `Metallic: 0.48`) instead of matte charcoal `Shared_trim`! |
| 6. Active LHD Traffic & Pedestrians | 8.8 / 10 | PASS | 24 active LHD vehicles (Auto, Truck, Scooter, Motorcycle, Sedans, Hatchbacks) & walking sidewalk pedestrians. |
| 7. Landmarks & Aravalli Mountain Pass | 8.7 / 10 | PASS | Albert Hall Museum colonnade, dome, 6 chhatris & courtyard fountain + Ram Niwas heritage wall/fence look unmistakable. |
| 8. Dark-Glass HUD & 50-60 FPS WebGL | 8.8 / 10 | PASS | True deep charcoal smoked-glass top cards (`Color32(7,7,8,238)`), crisp single-line `RAM NIWAS - ALBERT HALL` pill, circular GPS minimap, circular tachometer. |

## Loop 05 Fix Applied
- Fixed `"trim".Contains("rim")` substring bug in `BakeVehicleGLBs.cs` (while preserving `trim_gold`) so `Shared_trim` bakes as true matte charcoal black (`#222428`), turning the Thar hardtop, wheel flares, bumpers, and spare wheel inner brake-drum cavity crisp dark charcoal against the 5-spoke silver alloy rim!
