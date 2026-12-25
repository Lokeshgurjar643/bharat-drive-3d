# Performance Baseline — Bharat Drive 3D (Unity)

**Date:** 2026-12-25  
**Unity Version:** `6000.7.1f1` LTS  
**Note:** Actual frame-rate/memory profiling in Editor Play Mode and browser WebGL has **not yet been executed** because WebGL Build Support is not installed yet and no live Editor session is currently open. Do not treat estimates below as measured FPS.

## Verified Configuration Baseline (Read from Project Files)
| Setting | Current Value | Risk / Note |
|---|---|---|
| Color Space | Linear (`m_ActiveColorSpace: 1`) | Good for URP PBR |
| Quality Tiers | 2 (`Mobile`, `PC`) | Missing `LOW` / `MEDIUM` / `HIGH` / `ULTRA` |
| Shadow Distance | `40 m` | Too short for highway driving |
| Shadow Resolution | `1` (Medium) | Reasonable for WebGL Low/Med |
| `stripEngineCode` | `1` (Enabled) | Good for WebGL download size |
| `webGLMemorySize` | `32 MB` | Too small for 4 km × 4 km open world |
| `webGLExceptionSupport` | `1` (Explicit only) | Larger Wasm than `0` (None) for release |
| `webGLCompressionFormat` | `0` (Disabled) | Uncompressed download — switch to Brotli (`2`) or Gzip (`1`) |
| `webGLDecompressionFallback` | `0` (Off) | Good when server sends `Content-Encoding` headers |
| **WebGL Build Module** | **Not Installed** | Must run `unity install-modules` before WebGL build |
| GPU Instancing / LODGroup / Pooling | Not yet implemented | Required before 4 km × 4 km expansion |
| District Chunk Streaming | Not yet implemented | Required for WebGL memory budget |

## Target Budgets (To Measure Once Built)
- **WebGL Initial Download (compressed):** `< 35 MB`
- **WebGL Initial Wasm Memory:** `256 MB` (Geometric growth mode)
- **Desktop Browser FPS Target:** `30+ FPS` (LOW on integrated GPU), `60 FPS` (HIGH on capable laptop)
- **Draw Calls:** `< 350` per frame in active Pink City / MI Road view via instancing, static batching, and chunk culling.
- **Active Detailed NPCs:** `16–28` vehicles + `18–32` pedestrians within streaming bubble, pooled & simplified beyond `160 m`.
