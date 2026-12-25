# Jaipur Map Expansion Plan — Bharat Drive 3D (Unity)

**Current Size:** `640 m × 640 m` (6 basic zones)  
**Target Initial Expansion (Cycle 1–2):** **`4,000 m × 4,000 m` (4 km × 4 km)** using **`500 m × 500 m` district streaming chunks (8 × 8 grid)**  
**Future Expandable Architecture:** **`8 km × 8 km` (16 × 16 grid)** driven by chunk coordinates + OpenStreetMap road graph data (`StreamingAssets/Data/jaipur-osm.json`, ODbL-1.0)

## 8 Interconnected Jaipur Districts (4 km × 4 km Coordinate Map)

| # | District | World Center `(X, Z)` | Bounds (`m`) | Signature Content |
|---|---|---|---|---|
| 1 | **Pink City** | `(0, -600)` | `X: [-600, 600], Z: [-1200, -100]` | Hawa Mahal, City Palace gate, Badi Chaupar, narrow bazaar streets, pink havelis, vendors, dense autos/bikes |
| 2 | **MI Road** | `(0, 150)` | `X: [-700, 700], Z: [-100, 500]` | Wide 4-lane commercial boulevard, hotels, showrooms, signals, bus stops, Bharat Fuel Station, Jaipur Motors Garage |
| 3 | **Vaishali Nagar** | `(-1100, 200)` | `X: [-1850, -700], Z: [-500, 800]` | Modern apartments, houses, cafes, schools, hospitals, shaded parks, speed breakers |
| 4 | **Tonk Road** | `(0, 950)` | `X: [-650, 650], Z: [500, 1400]` | Wide multi-lane arterial, flyover, dividers, petrol pumps, restaurants, bus station, heavy traffic |
| 5 | **Jaipur Highway (NH-48)** | `(0, 1650)` | `X: [-1950, 1950], Z: [1400, 1950]` | 6-lane divided highway, Ajmer Flyover, bridges, service roads, Toll Plaza, truck parking, dhabas |
| 6 | **Industrial Area (Sitapura)** | `(1250, 650)` | `X: [700, 1900], Z: [100, 1350]` | Factories, warehouses, loading docks, construction sites, cargo trucks, cranes |
| 7 | **Jaipur Outskirts (Rural)** | `(-1350, 1050)` | `X: [-1950, -700], Z: [800, 1400]` | Villages, agricultural fields, sunflower/mustard plots, farmhouses, dirt roads, tractors, rural shops |
| 8 | **Hilly & Scenic Aravalli Roads** | `(1150, -1100)` | `X: [600, 1900], Z: [-1900, -100]` | Winding elevated ridge road, rock formations, roadside barriers, scenic viewpoints, hilltop fort/watchtower |

## Chunk Streaming Architecture (WebGL-Safe)
- **ChunkManager (`Assets/BharatDrive/Scripts/World/WorldChunkManager.cs`)**:
  - Divides the 4 km × 4 km world into **64 chunks (`500 m × 500 m`)**.
  - **Active Radius (HIGH detail):** 1–2 chunks around player (`≤ 800 m` — full colliders, street props, active traffic & pedestrians).
  - **Mid-Distance Radius (LOD):** 2–4 chunks (`800–1,600 m` — simplified building silhouettes, road deck only, no NPC AI).
  - **Beyond `1,600 m`:** Hidden/disabled (horizon mountain ring stays visible).
- **Road Connectivity:** All 8 districts share a single **Modular Road Graph** (`RoadNetwork.cs`) defining left-hand lanes, widths, speed limits, divider chevrons, signal intersections, and GPS pathfinding (Dijkstra/A* across nodes!).
- **OpenStreetMap Integration (ODbL-1.0):** `jaipur-osm.json` supplies real Pink City / Badi Chaupar / Johari Bazaar geometry; original 3D assets are placed alongside with visible **`© OpenStreetMap contributors (ODbL)`** attribution. Zero Google Maps imagery copied.
