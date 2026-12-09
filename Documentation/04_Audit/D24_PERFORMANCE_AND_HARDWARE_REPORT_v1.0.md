# D24 — Performance and Hardware Report (v1.0)

**Record date:** 8 December 2026
**Project:** LAST SIGNAL — RK VANTAGE GAMES / NEXUS FORGE
**Measurement:** built macOS Intel player, `-verifyPerf`, 3 s warm-up + 30 s sample per run
**Determination:** **THE ISLAND SCENE IS CPU-MAIN-THREAD BOUND ON THE MEASURED 2019 INTEL HOST. IT RUNS ~38–40 FPS AT 1280×720 LOW AND 32.5 FPS AT 2304×1440 ON THE FINAL BUILD; FRAME TIME IS FLAT FROM 320×180 TO 2304×1440 AND FLAT UNDER EVERY DIAGNOSTIC TRIM. THIS IS A MEASURED CEILING ON THIS HARDWARE, NOT A 60 FPS CLAIM. WINDOWS AND APPLE SILICON PERFORMANCE ARE UNMEASURED.**

---

## A. Test hardware

| Item | Value |
|---|---|
| OS | macOS 26.7.3 (Intel) |
| CPU | Intel Core i9-9980HK @ 2.40 GHz, 16 logical cores |
| GPU | AMD Radeon Pro 5500M, 8 GB VRAM |
| RAM | 64 GB |
| Graphics API | Metal |
| Display refresh | 60 Hz |
| Render pipeline | `URP_AssetTest_Pipeline` (URP) |
| Target frame rate | 1000 (uncapped), vSync off |

The 2019 MacBook Pro chassis is thermally constrained; absolute numbers are host-specific.

## B. Headline results

| Tier | Resolution | Avg FPS | Avg ms | p95 ms | p99 ms | Longest ms | Player loop ms | Scripts ms | Present wait ms |
|---|---|---:|---:|---:|---:|---:|---:|---:|---:|
| Low | 1280×720 | 39.3 | 25.46 | 31.94 | 34.09 | 37.39 | 25.45 | 9.65 | 0.00 |
| Low | 1280×720 (repeat) | 38.8 | 25.8 | 32.92 | — | — | 25.8 | 9.8 | 0.00 |
| High | 1920×1080 | 31.9 | — | 39.91 | — | — | 31.32 | 9.85 | 0.00 |
| — | 2304×1440 (final build) | 32.5 | 30.74 | 38.63 | 41.05 | 44.02 | 30.74 | 10.02 | 0.00 |

Warm-up 3 s, sample 30 s, ~1042 frames per run (Low/720p); the final
2304×1440 run sampled 859 frames.

Reading the numbers: `player_loop_ms` ≈ the whole frame time and `gfx_wait_present_ms`
is 0.00, so the frame is limited by CPU-side work per frame, not by the GPU or
vsync. Scripts are ~9.6–9.8 ms of that loop.

## C. Resolution and trim bisects (all Low/720p)

| Diagnostic trim | Avg FPS | p95 ms | Player loop ms | Scripts ms |
|---|---:|---:|---:|---:|
| none | 39.3 | 31.94 | 25.45 | 9.65 |
| campaign | 39.1 | 31.95 | 25.57 | 9.64 |
| terrain | 40.4 | 30.94 | 24.69 | 9.47 |
| ui | 39.3 | 30.95 | 25.42 | 9.54 |
| visuals | 38.2 | 32.02 | 26.17 | 10.18 |
| wildlife | 39.5 | 30.97 | 25.33 | 9.55 |

Every trim is within run-to-run variance (~38–40 fps). Disabling wildlife, terrain,
the UI or the campaign does not move the frame time materially. Resolution scaling
(extreme down-scale to 320×180 and up-scale to 2304×1440 in earlier probe passes)
was also flat. The conclusion is that the cost is fixed per-frame CPU scheduling and
script update work in this build, not pixel shading, draw distance or animal count.

## D. What this means

- The honest statement for D24 is **"~38–40 fps at Low/1280×720 on the measured 2019
  Intel host"**, with p95 around 32 ms.
- Do **not** describe D24 as a 60 fps product, and do not extrapolate to other GPUs.
- The menus and startup idents are not covered by this probe; the scene measured is
  `Island_Phase6` with the player present and 51 wildlife.

## E. Evidence files

- `Evidence/D24/D24_PERFORMANCE_0_1280x720.json`
- `Evidence/D24/D24_PERFORMANCE_0_1280x720_campaign.json`
- `Evidence/D24/D24_PERFORMANCE_0_1280x720_terrain.json`
- `Evidence/D24/D24_PERFORMANCE_0_1280x720_ui.json`
- `Evidence/D24/D24_PERFORMANCE_0_1280x720_visuals.json`
- `Evidence/D24/D24_PERFORMANCE_0_1280x720_wildlife.json`
- `Evidence/D24/D24_PERFORMANCE_2_1920x1080.json`
- `Evidence/D24/D24_PERFORMANCE_2_2304x1440.json` (final build, 32.5 fps)

Reproduce with:

```
"LAST SIGNAL.app/Contents/MacOS/LAST SIGNAL" -verifyPerf \
  -perfTier 0 -perfRes 1280x720 -logFile perf.log
```

Optional `-perfTrim wildlife|cast|ui|terrain|visuals|campaign|all` for bisects.

## F. Limitations

- Single host, single GPU family; no Windows or Apple Silicon timing exists.
- 30 s sample per run; not a soak test. Variance between identical runs is ~±2 fps.
- No GPU-side capture (RenderDoc/Xcode GPU) or memory profile was produced.
- The probe runs the built player, not the editor; editor performance is not reported.
- No frame-time fix was attempted in D24 beyond confirming the bound; an
  optimisation pass remains an owner/engineering action.
