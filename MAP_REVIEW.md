# Map Review — Bharat Drive 3D (Unity WebGL)

**Current Coverage:** **4,000 m × 4,000 m (`4 km × 4 km`)** (`RoadNetwork.WorldHalfExtent = 2000f`)  
**Streaming Architecture:** `WorldChunkManager.cs` (`500 m × 500 m` chunks, quality-scaled `650 m–2100 m` active radius)

## Districts Verified in `RoadNetwork.cs` & Full Map (`M`)
1. **Pink City** — Johari Bazaar Rd, City Palace Ave, **Hawa Mahal** landmark (`120, 0, -700`), City Palace Gate, Badi Chaupar fountain plaza. (Verified live driving transition from `MI Road` → `Pink City` on HUD & Minimap in `final_step_51.png`!)
2. **MI Road** — Wide 4-lane boulevard with chevron divider, sidewalks, **Bharat Fuel Station**, **Jaipur Motors Garage**, signal intersections.
3. **Vaishali Nagar** — West arterial grid, residential apartments, **Vaishali Central Park**, **Jaipur Metro Hospital**.
4. **Tonk Road** — Multi-lane N–S & E–W corridors, commercial towers, **Tonk Road Bus Station**.
5. **Jaipur Highway (NH-48)** — 6-lane highway corridor, elevated **Ajmer Flyover** (`y = 6.2 m` with concrete ramps & chevron barriers), **Jaipur Toll Plaza**, highway fuel station.
6. **Industrial Area (Sitapura)** — Corrugated warehouses & Sitapura Cargo Depot.
7. **Jaipur Outskirts (Rural)** — Farm row textures, Bagru Village Rd, Rural Dhaba.
8. **Aravalli Scenic Hills** — Connected 4-segment elevated loop (`y = 0 → 26 → 38 → 18 → 0 m`) to Aravalli Ridge Viewpoint.

## Known Map Limitations
- `jaipur-osm.json` is packaged in `Builds/WebGL/StreamingAssets/Data/`, but `JaipurWorldBuilder` currently builds the `4 km` RoadNetwork rather than streaming OSM road segments dynamically at runtime (because WebGL requires async `UnityWebRequest` rather than `System.IO.File`).
- Full-screen World Map (`M`) displays district colors, roads, landmarks, and player dot, but click-to-set GPS route calculation across graph nodes is not yet interactive in the Unity uGUI modal.
- Open areas outside main road corridors need denser filler geometry so off-road views feel fuller.
