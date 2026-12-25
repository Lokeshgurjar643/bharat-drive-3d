# Loop 05 Visual QA Report (`QA_Captures/Loop_05`)

- **AvgEditorPlayFPS:** 353.0
- **ActiveTrafficCount:** 24
- **ConsoleErrors:** 0

## Gate Scorecard (Target >= 8.5/10, Zero Auto-Fails)

| Gate | Score | Status | Observed Result vs Loop 04 |
|---|---:|---|---|
| 1. Daylight & Sky | 8.8 / 10 | PASS | Bright pale sunlit Jaipur sky, clean horizon haze, crisp Aravalli ridges, warm diagonal shadows. |
| 2. Map Density (Pink + Modern + Zero Sand) | 8.8 / 10 | PASS | Full 4km Jaipur urban grid with sidewalk-snapped buildings, clean flat roofs, zero exposed sand desert. |
| 3. Roads, Markings & Indian Curbs | 8.9 / 10 | PASS | Textured asphalt, double-yellow centerline, crisp zebra crossings, yellow box grids, uninterrupted intersections, B&W curbs. |
| 4. Trees, Dappled Shadows & Micro-Details | 8.7 / 10 | PASS | 22-card feathery Neem canopies casting organic dappled sun shadows, heritage iron lamps, sagging utility wires, bougainvillea, vendor carts. |
| 5. Vehicle Realism | 8.4 / 10 | NEEDS FINAL MICRO-FIX | Fixed `Shared_trim` so Thar hardtop, bumpers, and arches render true matte charcoal black (`#222428`), and fixed `auto`/traffic vehicle colors; spotted `-Z` spare wheel spoke quad winding pointed `+Z` (culled from rear camera). |
| 6. Active LHD Traffic & Pedestrians | 8.8 / 10 | PASS | 24 active LHD vehicles (Auto-Rickshaw, Truck, Scooter, Motorcycle, Sedans, Hatchbacks) & animated walking pedestrians. |
| 7. Landmarks & Aravalli Mountain Pass | 8.7 / 10 | PASS | Albert Hall Museum colonnade, dome, 6 chhatris & courtyard fountain + Hawa Mahal + City Palace + Amber Fort + Aravalli Ghat road. |
| 8. Dark-Glass HUD & 50-60 FPS WebGL | 8.8 / 10 | PASS | Neutral smoked charcoal HUD cards, single-line district pill, circular GPS minimap & circular tachometer. |

## Loop 06 Final Micro-Fix
- Flipped rear spare wheel 5-spoke quad winding (`p0, p1, p2, p3`) in `sculpt_indian_vehicles.mjs` so normals face `-Z` toward the chase camera, exposing the 5 silver star alloy spokes over the charcoal spare cavity.
