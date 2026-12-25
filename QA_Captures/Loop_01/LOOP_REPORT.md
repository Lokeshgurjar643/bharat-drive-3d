# Loop 01 Visual QA Report (`QA_Captures/Loop_01`)

- **AvgEditorPlayFPS:** 512.5
- **ActiveTrafficCount:** 24
- **ConsoleErrors:** 0

## Gate Scorecard (Target >= 8.5/10, Zero Auto-Fails)

| Gate | Score | Status | Observed Defects vs Target Reference |
|---|---:|---|---|
| 1. Daylight & Sky | 6.0 / 10 | FAIL | Upper sky too dark cobalt blue instead of pale pastel Indian afternoon sky; left Ram Niwas wall has pitch-black faces; `0.0026` fog causes severe whiteout on aerial view; green lawn too neon. |
| 2. Map Density (Pink + Modern + Zero Sand) | 3.0 / 10 | AUTO-FAIL | Huge empty beige sand desert fills most quadrants outside the 4 main roads; buildings show repeating `+` window grid textures; Pink City ground arcades render pitch black. |
| 3. Roads, Markings & Indian Curbs | 5.5 / 10 | FAIL | N-S sidewalk curbs cut straight through E-W intersection asphalt; hero view lacks zebra crossing ahead of car; road surface has longitudinal light/dark bands; center median has chunky B&W blocks instead of clean double-yellow / planted median. |
| 4. Trees, Dappled Shadows & Micro-Details | 4.5 / 10 | AUTO-FAIL | Neem tree canopies look like opaque glossy green oval blobs (`sphere/capsule` silhouette) instead of airy feathery alpha-clipped foliage cards; bougainvillea looks like an ungrounded pink smudge. |
| 5. Vehicle Realism | 5.5 / 10 | AUTO-FAIL | Hero view spawned `hatchback` with blocky white bumper and flat bright red shading instead of realistic crimson/black Thar SUV or detailed clearcoat car; rear glass looks dark/recessed. |
| 6. Active LHD Traffic & Pedestrians | 6.0 / 10 | FAIL | Only 1–3 distant AI cars appear in hero/intersection shots; pedestrians look like stiff boxy yellow mannequins. |
| 7. Landmarks & Aravalli Mountain Pass | 4.5 / 10 | FAIL | Albert Hall is tiny and far across a flat green slab; chhatri domes look like squashed white eggs; Aravalli hills show a horizon gap/clipping hole underneath. |
| 8. Dark-Glass HUD & 50-60 FPS WebGL | 6.5 / 10 | FAIL | Top-right bar uses chunky blue boxes instead of sleek smoked-glass pills; stray black box + yellow rectangle next to speedometer; minimap shows blocky rectangles instead of detailed street grid. |

## Loop 02 Priority Fix Plan
1. **Sky, Lighting & Aravalli Hills:** Soften procedural skybox to pale afternoon sky + warm cream haze, cut fog to subtle `0.00095`, fix black Ram Niwas wall normal/material, remove Aravalli terrain bottom gaps with deep rocky skirts.
2. **Procedural Textures:** Remove `+` window grid crosses, add clean sandstone masonry + dark reflective multi-pane glass + crisp asphalt aggregate grain without vertical stripes + **feathery alpha-clipped Neem branch-leaf foliage** (multiple layered intersecting crossed cards) + crisp detailed urban block ground.
3. **Buildings, Arcades & Full-Map Density:** Eliminate sidewalk intersection overlap, brighten Pink City ground bazaar shops with warm stone interiors & colorful awnings/goods, build prominent multi-tiered **Albert Hall Museum** facing the avenue + Ram Niwas arched gate + stone/wrought-iron fence, and populate dense inner urban blocks across `-420..+420m` so ZERO bare beige sand remains.
4. **Vehicles, Traffic & Pedestrians:** Default player vehicle to sculpted crimson/black **Aravalli Thar SUV** (also polish `hatchback.glb` bumper/taillights), refine `pedestrian.glb` organic proportions/attire, seed nearby staggered LHD traffic (`15m–95m` ahead) including auto-rickshaw, white Swift, cargo truck, bus & scooters.
5. **HUD Polish:** Switch to authentic dark charcoal frosted glass (`#14161ACC`) with compact styling, eliminate stray dial rectangles, add clean micro icon gauges + detailed GPS street-grid minimap texture.
