# Loop 03 Visual QA Report (`QA_Captures/Loop_03`)

- **AvgEditorPlayFPS:** 460.8
- **ActiveTrafficCount:** 24
- **ConsoleErrors:** 0

## Gate Scorecard (Target >= 8.5/10, Zero Auto-Fails)

| Gate | Score | Status | Observed Result vs Loop 02 |
|---|---:|---|---|
| 1. Daylight & Sky | 8.7 / 10 | PASS | Bright pale sunlit afternoon sky, clean horizon haze, crisp Aravalli ridges, balanced directional shadows. |
| 2. Map Density (Pink + Modern + Zero Sand) | 8.3 / 10 | NEEDS FIX | Aerial density & roof slabs look clean except 3–4 short commercial buildings (`h < 12.4m`) had `RoofSlab` placed slightly below `podiumH + towerH`. |
| 3. Roads, Markings & Indian Curbs | 8.8 / 10 | PASS | ZERO medians or sidewalks crossing any intersection (`05_Traffic_Intersection`), crisp Aniso-16 asphalt, double-yellow + zebra + turn arrows + yellow box grids. |
| 4. Trees, Dappled Shadows & Micro-Details | 8.6 / 10 | PASS | 22-card feathery Neem canopies cast lush dappled shadows across asphalt & sidewalk, poles/wires/lights/thelas crisp. |
| 5. Vehicle Realism | 7.9 / 10 | NEEDS FIX | Thar SUV hardtop & bumper appeared light grey (Linear ColorSpace `0.13..0.16` blew out to `0.41` sRGB), spare wheel rim looked like a flat solid disc instead of 5-spoke star alloy, and `auto` rear paint showed grey fallback. |
| 6. Active LHD Traffic & Pedestrians | 8.7 / 10 | PASS | 24 active LHD vehicles (Auto-Rickshaw, Truck, Scooter, Motorcycle, Sedans, Hatchbacks) & animated pedestrians. |
| 7. Landmarks & Aravalli Mountain Pass | 8.6 / 10 | PASS | Albert Hall Museum arched colonnade, entry portico, flanking wings, 6 chhatris & courtyard water fountain stand prominently behind Ram Niwas fence. |
| 8. Dark-Glass HUD & 50-60 FPS WebGL | 8.4 / 10 | NEEDS FIX | District Pill now sits cleanly on 1 line, circular radar & tach crisp; top HUD panels still caught slight blue sky tint from ACES+postExposure through semi-transparent canvas. |

## Loop 04 Final Polish Applied
1. Fixed Linear-space `Shared_trim` (`new Color(0.018f, 0.020f, 0.024f)`) so Thar hardtop, arches, & bumper render deep matte charcoal black, and assigned explicit authentic Indian paint colors (`suv` crimson, `auto` dark auto-green, `truck` saffron-orange, etc.) in `BakeVehicleGLBs.cs`.
2. Sculpted genuine 5-spoke star alloy depth (`rim` spokes over recessed dark `trim` well + `hub` cap) on both road wheels and Thar rear spare wheel in `sculpt_indian_vehicles.mjs`.
3. Fixed `BuildModernCommercial` `RoofSlab` height to `podiumH + towerH + 0.16f` so zero towers ever poke above their roof cap.
4. Deepened HUD card fill to `Color32(7, 7, 8, 238)` so ACES post-exposure preserves neutral smoked charcoal-black with zero blue cast.
