# D21 — Defect Register (v1.0)

**Record date:** 7 December 2026  
**Project:** LAST SIGNAL — RK VANTAGE GAMES / NEXUS FORGE  
**Engine:** Unity 6 URP 6000.6.7f1 / URP 17.6.0  
**Build host:** macOS x86_64, Intel i9-9980HK / 64 GB / Radeon Pro 5500M 8 GB  
**Scope:** defects and gaps observed while implementing and verifying the D21 visual
foundation (global URP grade, terrain/scenic normals, canopy HLOD, ocean normals) and
the reusable cinematic pipeline (C02, C15)  
**Determination:** **THE D21 IMPLEMENTATION HAS NO OPEN BUILD-BLOCKING DEFECT; VISUAL,
PERFORMANCE, CONTENT AND HARDWARE DEFECTS REMAIN OPEN OR BLOCKED**

---

## 1. Status and severity

| Status | Meaning |
|---|---|
| `FIXED_AND_VERIFIED` | Reproduced, fixed and re-checked in a built player or the full suite. |
| `OPEN` | Reproduced and not yet fixed; scheduling allowed. |
| `BLOCKED` | Cannot be fixed without an external asset, performance, approval or target hardware. |
| `DEFERRED_TO_D22+` | Real, accepted, scheduled beyond D21. |

**S1** blocks the milestone; **S2** breaks a required feature or canon presentation;
**S3** visible quality defect; **S4** cosmetic or polish.

---

## 2. Defects addressed or reduced in D21

| ID | Sev | Status | Defect | D21 action | Evidence |
|---|---|---|---|---|---|
| D21-V01 | S3 | FIXED_AND_VERIFIED | The island had no global colour grade; flat ungraded vertex colour. | Global URP volume: ACES tonemapping, bloom, colour adjustments, white balance, vignette, film grain; SMAA on cameras. | `D21VisualQuality.cs`; `-verifyCinematic` profile check; `D21_C02_*.png`. |
| D21-V02 | S3 | FIXED_AND_VERIFIED | Terrain chunks were flat painted textures with no surface relief. | Height-derived normal map per chunk, `_NORMALMAP` enabled, higher-resolution albedo. | `D20TerrainStreamer.BuildChunkMaterial`; built frames. |
| D21-V03 | S3 | FIXED_AND_VERIFIED | Aerial shots showed sparse, isolated trees and a bare scenic island. | Three-tier distant-forest HLOD at 90 m spacing plus a 1024 px slope-shaded scenic albedo/normal map. | `D21_C02_ISLAND.png`, `D21_C02_GREENROOF.png`, `D21_C02_CORMORANT.png`. |
| D21-V04 | S3 | FIXED_AND_VERIFIED | Ocean was a flat untextured plane. | Procedural scrolling normal map wired to `_BumpMap`/`_BumpMap_ST` and URP Lit. | `D20WorldVisuals.BuildOceanNormalMap`; `OceanSurface.cs`. |
| D21-V05 | S4 | FIXED_AND_VERIFIED | C02/C15 did not exist; no reusable cinematic runtime. | `D21CinematicPlayer`, `D21CinematicLibrary`, `D21CinematicDirector`; C02 (0:45) at M1 end, C15 (0:30) at M6 end. | Built `-verifyCinematic` 34/34 PASS; C02 captures. |
| D21-V06 | S4 | FIXED_AND_VERIFIED | C02 duplicated the shot title at top and in the subtitle. | Titles separated from description text. | `D21_C02_*.png`. |

---

## 3. Defects still open after D21

| ID | Sev | Defect | Evidence | Required action |
|---|---|---|---|---|
| D21-V07 | S2 | **Still not realistic AAA.** Trees are procedural cones, terrain is a baked colour map and props are boxes. | All `D21_C02_*.png`. | Authored hero assets, scanned/PBR materials, modelled foliage and a real lighting pass. |
| D21-V08 | S3 | Aerial shots still read with heavy atmospheric haze and a visible scenic-mesh coastline edge. | `D21_C02_ISLAND.png`. | Volumetric aerial perspective, shoreline blend and a coastline skirt. |
| D21-V09 | S3 | Mount Vessa shot composition is weak: the near slope dominates and the summit reads poorly. | `D21_C02_VESSA.png`. | Reframe higher/further; add summit silhouette and mid-ground depth. **Status: reduced in D21; reframed from the west, summit silhouettes, still low-detail.** |
| D21-V10 | S3 | Cormorant Tower shot is small in frame and silhouettes badly against haze rather than sea. | `D21_C02_CORMORANT.png`. | Reframe against the north sea; add scale reference. |
| D21-V11 | S3 | Terrain/canopy still do not cast believable contact shadow or ambient occlusion. | Built frames. | Add SSAO and shadow tuning; per-vertex AO on canopy HLOD. |
| D21-V12 | S3 | C02/C15 have no focus pulls, handheld, depth of field or motion blur. | Runtime is scripted, not Timeline. | Timeline/Cinemachine authoring and DOF/motion-blur passes. |
| D21-V13 | S4 | C15 is not separately captured in the built verifier. | `-verifyCinematic` covers C01 and C02. | Extend verifier to seek/capture C15. |
| D21-V14 | S4 | The D21 grade is global only; no per-region look or time-of-day variation. | `D21VisualQuality.cs`. | Region volumes and a time-of-day controller. |
| D21-V15 | S3 | Automated PlayMode runs skip post-processing, so CI does not exercise the final grade. | `D21VisualQuality.IsAutomatedRun`. | Add a dedicated GPU verification job on target hardware. |
| D21-V16 | S3 | C01 has no cockpit: Maren's and Rowan's approved M1 lines are subtitles over environment shots; there is no performance, water or cockpit. | `D21_C01_MAREN.png`, `D21_C01_ROWAN.png`. | Build/source the C01-A cockpit set and shoot the 45 s beat; the subtitle lines are an honest placeholder, not a fix. |
| D21-V17 | S3 | The Continue overview still shows the flat water plane cutting across the scenic terrain; the island edge reads as a mesh boundary. | `D21_CONTINUE_OVERVIEW.png`. | Shoreline blending and a water/terrain pass; the lowered overview only reduces the artefact. |

---

## 4. Blockers carried from D20 (unchanged)

| ID | Sev | Blocker | Effect |
|---|---|---|---|
| D20-B01 | S1 | C01-A cockpit interior, flooding water volume and damaged canopy do not exist. | The approved 45-second crash opening cannot be shot. |
| D20-B02 | S1 | Maren, Noor, Ostrander and other canon characters have no models, rigs or facial sets. | C01-A, C06, C07 and C11–C14 cannot be performed without inventing a performance. |
| D20-B03 | S1 | No approved voice casting or recorded performances. | All dialogue is subtitles only. |
| D20-B04 | S2 | No composer score or final mix. | C01, C02, C15 and endings have no music. |
| D20-B05 | S2 | C03–C14 and C16–C18 have no content or trigger. | Fifteen cinematics absent. |
| D20-B06 | S2 | No Timeline/PlayableDirector/Cinemachine package. | Camera work is scripted, not an authored pipeline. |
| D20-B07 | S2 | Acts II–V (M7–M30, D12) are not implemented. | Only M1–M6 exist; most cinematics have no mission to attach to. |
| D20-B08 | S2 | Host is macOS Intel / Radeon Pro 5500M only. | No 4K, Windows or RTX parity evidence. |
| D20-B09 | S2 | GOV-09 paid Military Radio not acquired; GOV-12 organiser brief/rubric unavailable. | One official asset slot open; rubric alignment unverified. |
| D20-B10 | S2 | No human playthrough or blind-review evidence. | Automated evidence only. |
| D20-B11 | S2 | `Documentation/Final/` PDFs predate the authoritative Markdown. | Reissue needs backup and owner approval. |

---

## 5. Determination

D21 closes six visible defects, reduces V09, and records the opening/Continue gaps
honestly (V16–V17). It still does **not** close the realistic-AAA gap (D21-V07) or the
content, performance, voice, score and hardware blockers. No defect is marked fixed on
the strength of a file or an editor screenshot; every `FIXED_AND_VERIFIED` row points to
a built-player frame or the full test suite. The intro/Continue verifier adds 52 built
checks covering pose, inventory, mission, backup recovery and rejection paths.
