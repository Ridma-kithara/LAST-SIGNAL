# D22 — Visual Comparison Report (v1.0)

**Record date:** 7 December 2026  
**Project:** LAST SIGNAL — RK VANTAGE GAMES / NEXUS FORGE  
**Reference:** *Alan Wake Remastered* (Remedy Entertainment / d3t, 2021), used at the level of publicly documented technique and mood only  
**Evidence:** 1920×1080 captures from the D22 macOS Intel built player, `Documentation/04_Audit/Evidence/D22/`  
**Determination:** **D22 ADDS REAL URP IMAGE-QUALITY CONTROLS AND FOUR STAGED ENDING PRESENTATIONS. THE BUILD STILL DOES NOT REACH THE REFERENCE'S CHARACTER, SET, ANIMATION OR AUDIO FIDELITY. NO REFERENCE ASSET OR FRAME WAS USED.**

---

## 1. Method and limitation

The reference folder at `/Users/ridma/Games/aw1_remastered` is a cracked Windows
distribution, not a legitimate installation. It was not opened, unpacked, executed or
read. No DRM or encryption was bypassed. The comparison therefore uses:

1. publicly documented characteristics of the reference (overcast coastal light,
   warm practicals against cool shadow, layered fog, restrained third-person camera,
   letterboxed cinematics, sparse UI);
2. project-owned D21 and D22 captures taken from the built player.

This is a design-direction comparison, not a proprietary teardown. The full reference
analysis and its limitation are in `D22_ALAN_WAKE_REFERENCE_ANALYSIS_v1.0.md`.

---

## 2. What D22 changed visually

| Change | Real implementation | Built-player evidence |
|---|---|---|
| Screen-space ambient occlusion | `ScreenSpaceAmbientOcclusion` authored into `URP_AssetTest_Renderer.asset`; enabled on High/Ultra only | `D22_SSAO_ON.png` / `D22_SSAO_OFF.png`; renderer-feature and toggle checks in `-verifyD22` |
| Render-scale control | `UniversalRenderPipelineAsset.renderScale`, 0.5–1.0, persisted | Read-back check and graphics capture |
| Texture quality | `QualitySettings.globalTextureMipmapLimit`, Full/High/Medium/Low | Read-back check |
| Shadow quality | `QualitySettings.shadows`, Off/Hard/Soft | Read-back check |
| Anti-aliasing | Per-camera FXAA/SMAA/None through URP camera data | Read-back checks |
| Depth of field / motion blur | Optional URP volume overrides, off by default | Activation/deactivation checks |
| Four ending presentations | Five-beat C11–C14 staged on the canonical island and relay hut | 16 ending captures plus automatic end-screen captures |
| Review playback | `-reviewEndings` real-time playback of C11–C14 | `Videos/D22_ENDINGS_C11_C14_REVIEW_960x540.mov` |

The global grade (ACES tonemapping, bloom, colour adjustments, white balance, vignette,
film grain) is the D21 profile, retained. D22 does not re-grade the island or add a
per-region look.

---

## 3. Capture inventory

| Capture | Content | What it proves | Honest reading |
|---|---|---|---|
| `D22_GRAPHICS_ISLAND.png` | Built island with post-processing and quality overrides | The graphics path is live in the player | Real built frame; mid-detail island |
| `D22_SSAO_OFF.png` | Same framing with SSAO disabled | AO off is a real renderer state | Difference is subtle at this distance |
| `D22_SSAO_ON.png` | Same framing with SSAO enabled | AO on is a real renderer state | Difference is subtle at this distance |
| `D22_ENDING_C11_ROOM.png` | Relay-hut console interior | C11 beat 1/2 staging exists | Dark, primitive interior; no character performed |
| `D22_ENDING_C11_ISLAND.png` | Island hillside and coast | C11 beat 3 renders real terrain | Haze and billboard forest are visible |
| `D22_ENDING_C11_OUTCOME.png` | Tideline-side staging | C11 beat 4 uses a real location | Subtitle carries the resident beat; no resident model |
| `D22_ENDING_C11_SCREEN.png` | End screen and credits | Canonical ending title and credit roll | Text presentation, not an acted epilogue |
| `D22_ENDING_C12_*` | Console, coast/Throat, custody beat | C12 renders on the same island | No Ostrander asset; custody is textual |
| `D22_ENDING_C13_*` | Relay, Throat-side island, archive beat | C13 renders the sealed-island mood | No Noor asset; archive is textual |
| `D22_ENDING_C14_*` | Relay hut, ridge with mast, oversight beat | C14 shows a live relay mast and island ridge | No Ostrander/Vask asset; signature is textual |

All captures are 1920×1080 PNGs produced by the built player, not editor stills.

---

## 4. Comparison against the reference direction

| Dimension | Reference standard | D22 state | Verdict |
|---|---|---|---|
| Coastal atmosphere | Layered fog, wet rock, cold sea haze, strong depth cues | Fog, haze, overcast sky and coastline are present; depth is readable | **Approaching the mood, not the fidelity** |
| Lighting | Dense practicals, flashlight cones, rim light | Sun/fog/emissive relay and tower lights; no volumetric shafts or flashlight renderer | **Partial** |
| Set dressing | Authored town, interiors and props | Primitive-to-mid island props; relay hut is a working interior but not a dressed set | **Large gap** |
| Character fidelity | Scanned/AAA faces and performance capture | One real Rowan rig; three box-proxy speakers; nine named characters absent | **Large gap** |
| Cinematic framing | Deliberate camera, lens and lighting per shot | Data-driven five-beat cameras on real locations; no focus pulls or authored lighting per beat | **Partial** |
| Motion | Full performance and facial animation | Locomotion and interaction clips; no performance capture | **Large gap** |
| Audio | Full VO, score, mix | Procedural cues and ambience; no approved VO or score | **Large gap** |
| UI | Sparse, typographic, diegetic | Sparse HUD and cinematic titles are consistent | **Closest area** |

The C11 island capture matches the established D21 C02 island framing. That is
intentional continuity, not a new visual high-water mark.

---

## 5. Findings

1. **The graphics options are real.** SSAO, render scale, texture quality, shadows,
   anti-aliasing, VSync, post-processing, motion blur and depth of field all change
   engine/URP state and were read back in the built player.
2. **SSAO is visible but subtle at long range.** It grounds the relay hut and near
   foliage more than the distant island. The on/off captures are honest evidence, not
   a dramatic before/after.
3. **The ending interiors are the weakest frames.** They are dark, tight and primitive.
   They establish the canonical location but cannot carry a character performance.
4. **The island beats read as the existing project island.** Haze, low-detail forest
   billboards and a flat sky remain. D22 did not rebuild the island.
5. **No reference art was used.** The visual direction is derived from public technique
   and the project's own captures.

---

## 6. Determination

**VISUAL COMPARISON COMPLETE WITH RECORDED GAPS.** D22 verifies real URP image-quality
controls and staged ending sequences in the built player. It does not claim parity with
*Alan Wake Remastered*. Character fidelity, set dressing, animation, lighting density
and audio remain substantially below the reference and are carried as open gaps in the
requirement dataset and defect register.
