# D22 — Graphics and Performance Report (v1.0)

**Record date:** 7 December 2026  
**Project:** LAST SIGNAL — RK VANTAGE GAMES / NEXUS FORGE  
**Build host:** macOS x86_64, Intel i9-9980HK / 64 GB / AMD Radeon Pro 5500M 8 GB  
**Renderer:** Unity 6 URP 17.6.0 (`6000.6.7f1`), linear colour  
**Determination:** **THE D22 GRAPHICS CONTROLS ARE REAL, PERSISTED ENGINE/URP SETTINGS AND WERE READ BACK IN THE BUILT PLAYER. D22 DOES NOT ADD A NEW 60-FPS PROFILE; THE 1080p MEDIUM TARGET REMAINS UNPROVEN AND NO D22 PROFILER CAPTURE EXISTS.**

---

## 1. Player-facing graphics options

`D22GraphicsSettings` owns every option and applies it immediately. Nothing is exposed
unless the engine can honour it.

| Option | Values | Real engine/URP mapping | Default |
|---|---|---|---|
| Render scale | 0.50–1.00 | `UniversalRenderPipelineAsset.renderScale` | 1.00 |
| Texture quality | Full / High / Medium / Low | `QualitySettings.globalTextureMipmapLimit` 0/1/2/3 | Full |
| Shadow quality | Off / Hard / Soft | `QualitySettings.shadows` Disable/HardOnly/All | Soft |
| Anti-aliasing | Off / FXAA / SMAA | Per-camera `AntialiasingMode`; SMAA quality High | SMAA |
| V-Sync | On / Off | `QualitySettings.vSyncCount` 1/0 | On |
| Post-processing | On / Off | `UniversalAdditionalCameraData.renderPostProcessing` | On |
| Motion blur | On / Off | URP volume `MotionBlur` override | Off |
| Depth of field | On / Off | URP volume `DepthOfField` override | Off |
| SSAO | High/Ultra on, Low/Medium off | `ScreenSpaceAmbientOcclusion.SetActive` on the renderer feature | Preset-owned |

The Graphics Options panel is reachable from Settings → Graphics Options in the main
menu. Values persist in `PlayerPrefs` and are re-asserted after every quality-preset
change, so selecting a preset does not silently discard a player override.

---

## 2. Quality presets

`QualityTierController` owns the rendering budget; D22 re-applies the player overrides
after the preset writes its own values.

| Preset | Render scale | MSAA | Shadow distance | Cascades | Shadow map | LOD bias | Mip limit | Target FPS |
|---|---:|---:|---:|---:|---:|---:|---:|---:|
| Low | 0.67 | 1 | 40 m | 1 | 1024 | 0.8 | 2 | 60 |
| Medium | 0.85 | 2 | 70 m | 2 | 2048 | 1.2 | 1 | 90 |
| High | 1.00 | 4 | 110 m | 3 | 4096 | 1.8 | 0 | 144 |
| Ultra | 1.00 | 4 | 150 m | 4 | 4096 | 2.2 | 0 | 240 |

SSAO is enabled only on High and Ultra. The build host detects 8176 MB of graphics
memory and starts at Ultra. Texture streaming is active; the memory budget is 1024 MB
on High/Ultra and 512 MB on Low/Medium.

The target FPS values are frame-rate caps chosen by the preset, not measured
performance. They must not be read as a performance claim.

---

## 3. SSAO implementation

| Item | Value |
|---|---|
| Renderer asset | `Assets/_Project/Settings/URP/URP_AssetTest_Renderer.asset` |
| Feature | `ScreenSpaceAmbientOcclusion` |
| Feature count | 1 |
| Authoring path | `D22RendererSetup.cs` |
| Runtime toggle | `D22GraphicsSettings.SetAmbientOcclusion(bool)` |
| Preset gate | `tier >= 2` (High/Ultra) |
| Built-player checks | Feature present; disabled for Low/Medium; enabled for High/Ultra |
| Captures | `D22_SSAO_OFF.png`, `D22_SSAO_ON.png` |

`D22_RENDERER_SETUP.json` records `featureCount: 1` and the feature name. The setting
survives a domain reload and is present in the built player, not only in the editor.

---

## 4. Post-processing

The D21 global volume is retained: ACES tonemapping, bloom, colour adjustments, white
balance, vignette and film grain. D22 adds optional `MotionBlur` and `DepthOfField`
components to the same profile, off by default and controlled by the Graphics panel.
The built-player verifier confirms both components are installed and that the toggles
activate and deactivate them cleanly.

SMAA is the default camera anti-aliasing mode. FXAA and Off are selectable. The
built-player verifier reads the mode back from `UniversalAdditionalCameraData`.

---

## 5. Verification evidence

`-verifyD22` contains 23 graphics/render-path checks before the ending section:

- URP asset is the active render pipeline.
- The renderer carries the SSAO feature.
- `D21VisualQuality` exists in the built world and the post profile is installed.
- Motion blur and depth of field components are installed.
- Render scale, texture mip limit, shadow quality, camera AA, SMAA, post-processing,
  V-Sync and both volume toggles are read back after being changed.
- SSAO can be disabled and enabled by preset.
- Three graphics captures are written.

All 96 D22 checks passed on the final Intel build. The graphics checks are functional
read-backs, not an image-quality score.

---

## 6. Performance status

No new frame-time capture was produced in D22. The last measured numbers remain the D21
Phase 6 run on this host:

| Resolution / preset | Result |
|---|---:|
| 1080p Low | 64.7 FPS |
| 1080p Medium | 58.7 FPS |
| 1080p High | 45.5 FPS |
| 1080p Ultra | 34.1 FPS |
| 720p Ultra | 34.4 FPS |

Medium is 1.3 FPS short of the 60 fps target; High and Ultra are well below. D22 adds
SSAO on High/Ultra and exposes lower render scales, which gives a player a way to trade
image quality for frame time, but it does not prove the 60 fps target.

**Open performance gap:** no Unity Profiler capture, GPU trace or 10-minute soak exists
for D22. `TEC-14`, `TEC-28` and `VIS-20` remain open or unverified. The graphics report
must not be used to claim 60 fps on any platform.

### 6.1 Platform scalability

The same presets and overrides exist in all three builds. Low/Medium reduce render
scale, MSAA, shadow distance, cascades, shadow-map size and texture mip level, and turn
SSAO off. That is a real scalability path for Intel integrated graphics, Apple Silicon
and Windows GPUs. Runtime performance on Apple Silicon and Windows has not been
measured because no such hardware is available to this build host.

---

## 7. Determination

**GRAPHICS IMPLEMENTED AND VERIFIED; PERFORMANCE UNVERIFIED.** The player can change
real URP and engine settings, the settings persist, SSAO is present and correctly gated,
and the built player reads every value back. D22 does not close the 1080p Medium 60 fps
target and adds no profiler evidence. That gap is recorded, not hidden behind the new
options.
