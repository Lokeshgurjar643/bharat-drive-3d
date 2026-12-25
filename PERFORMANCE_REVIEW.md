# Performance Review — Bharat Drive 3D (Unity WebGL)

**Target:** `WebGL` build served at `http://127.0.0.1:4174/` (`Builds/WebGL`)

## Verified Artifact Sizes (Gzipped + Decompression Fallback)
- `Build/WebGL.data.unityweb`: **`3,459,681 bytes` (`3.30 MB`)**
- `Build/WebGL.wasm.unityweb`: **`11,890,061 bytes` (`11.34 MB`)**
- `Build/WebGL.framework.js.unityweb`: **`80,684 bytes` (`78.8 KB`)**
- `Build/WebGL.loader.js`: **`49,057 bytes` (`47.9 KB`)**
- **Total Initial Download:** **`~14.78 MB`** (compact for a 4 km URP 3D driving game).

## Runtime Measurements Observed in Browser HUD
- Initial load on MI Road: **`72 FPS`**
- Active high-speed driving (`88–108 KM/H`): **`49–132 FPS`** (snapshot fluctuations `35–63 FPS` during scene transitions / UI overlays)
- Memory configuration: `initialMemorySize = 256 MB`, `Geometric` growth mode, `targetFrameRate = -1` (browser-driven `requestAnimationFrame`).

## Optimizations Implemented & Verified
- Cached shared PBR materials in `ProceduralTextureLibrary` with `enableInstancing = true`.
- `WorldChunkManager` streams 500 m × 500 m district chunks dynamically (`650 m` radius on Low → `2100 m` on Ultra).
- `TrafficManager` skips full signal/neighbor perception beyond `320 m` from player.
- `StripEngineCode = true` + `ManagedStrippingLevel.Medium` + `Assets/link.xml` keeps Wasm small (~11.3 MB) while preserving Physics/Collider classes.
- Rain `ParticleSystem` capped at `450` world-space particles.

## Limitations & Next Performance Work
- Tested in headless Chromium/WebView on this Windows workstation — physical integrated-GPU low-end laptops, macOS Safari, and mobile browsers have **not** yet been benchmarked.
- Draw call counts can be reduced further by merging static road chunks (`StaticBatchingUtility.Combine`) or baking terrain/buildings into chunk meshes.
