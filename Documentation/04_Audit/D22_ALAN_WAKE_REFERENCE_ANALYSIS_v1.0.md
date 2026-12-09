# D22 — Alan Wake Remastered Reference Analysis (v1.0)

**Record date:** 7 December 2026  
**Project:** LAST SIGNAL — RK VANTAGE GAMES / NEXUS FORGE  
**Reference title:** *Alan Wake Remastered* (Remedy Entertainment / d3t, 2021)  
**Purpose:** define the visual and presentational target for D22 without copying or
redistributing any protected asset, code or performance  
**Determination:** **REFERENCE ANALYSED AT THE LEVEL OF PUBLICLY DOCUMENTED TECHNIQUE
ONLY. THE LOCAL REFERENCE COPY WAS A CRACKED WINDOWS RELEASE AND WAS NOT INSPECTED,
EXTRACTED OR USED. NO REFERENCE ASSET ENTERS THE PROJECT.**

---

## 1. Why this reference, and what it is not

The owner selected *Alan Wake Remastered* as the visual reference for atmosphere,
cinematic presentation and the "prestige third-person thriller" feel. The reference
governs **technique and mood**, not content. It does not license:

- copying, extracting, redistributing or reverse-engineering Remedy/d3t assets,
  shaders, code, audio, animation or text;
- bypassing DRM, encryption or platform protection;
- presenting any reference screenshot, recording or asset as project work;
- claiming technical parity that the project has not measured in its own build.

This report therefore uses publicly available technical and visual information
(store pages, published interviews, trailers and general rendering documentation)
and the project's own D21/D22 captures. It records the limitation openly rather than
implying a proprietary inspection that did not happen.

### 1.1 Local-copy limitation (recorded, not worked around)

A reference folder exists at `/Users/ridma/Games/aw1_remastered`. Inspection showed a
Windows **CODEX-cracked** distribution rather than a legitimate owned installation.
The folder was not opened for content analysis, no archive was unpacked, no executable
was run, and no asset, shader, texture, audio file or code was read from it. No DRM or
encryption was bypassed. The folder is treated as untrusted and unusable for this
milestone.

**Consequence:** the D22 visual comparison is based on public documentation and
project-owned captures. It is a design-direction comparison, not a frame-by-frame
technical teardown of the reference build.

---

## 2. What the reference establishes (publicly documented)

| Area | Reference characteristic | Transferable principle for LAST SIGNAL |
|---|---|---|
| Setting | Pacific-Northwest town and forest at dusk/night | Use the island's own weather: overcast coast, wet rock, cold sea haze, not imported pine-forest art |
| Lighting | Strong practical lights against deep blue shadow; flashlight cones and rim light carry readability | Keep a warm/cool split; let the player's light and the beacon read against cool ambient |
| Atmosphere | Layered fog, light shafts, rain, wind-driven particles | Fog and graded depth cues; particles belong to island weather, not copied effects |
| Camera | Deliberate cinematic framing in cutscenes; restrained third-person gameplay camera | Letterboxed, slow-push cinematics; gameplay camera stays readable |
| Narrative delivery | Episode structure, manuscript pages, radio and narration | Already matched by the project's episode/mission, archive and radio systems |
| Tone | Mystery and dread built from absence, not gore | The island's emptiness, the beacon and the Throat carry the threat |
| UI | Sparse HUD, diegetic documents, clean typography | The project's existing sparse HUD and narrative type treatment |

The reference is **not** a survival-crafting game. LAST SIGNAL's survival systems
(warmth, water, food, injury) remain the project's own design and are not justified by
the reference.

---

## 3. Techniques adopted for D22

| Technique | Reference rationale | D22 implementation | Verified in built player |
|---|---|---|---|
| Post-process grade | Warm highlight / cool shadow separation and controlled contrast | ACES tonemapping, bloom, colour adjustments, white balance, vignette and film grain in the D21 volume, retained by D22 | Yes — D21 grade checks and D22 captures |
| Screen-space ambient occlusion | Grounds props and forest clutter in overcast light | Real URP `ScreenSpaceAmbientOcclusion` renderer feature added to `URP_AssetTest_Renderer.asset`; High/Ultra only | Yes — `D22-VERIFY` renderer-feature and on/off checks plus captures |
| Anti-aliasing choice | Clean edges without a heavy TAA smear | FXAA/SMAA camera override exposed in Graphics Options | Yes — camera read-back checks |
| Depth of field / motion blur | Cinematic separation in cutscenes | Optional URP volume components, off by default, player-controlled | Yes — volume component activation checks |
| Atmospheric depth | Layered coastal haze | Existing fog and distant-forest HLOD, retained | Yes — D21 captures and D22 island captures |
| Letterboxed cinematics | Authored framing, no HUD | D21 cinematic runtime with letterbox, titles and subtitles | Yes — 34 cinematic checks and four ending captures |

**Not adopted:** copied flashlight mechanics, Taken-style enemies, manuscript-page
collectibles, Pacific-Northwest foliage, Remedy audio, Remedy typography or any
reference-specific story device. LAST SIGNAL keeps its own fiction and systems.

---

## 4. Gaps between the reference and the D22 build

| Dimension | Reference standard | D22 state | Honest gap |
|---|---|---|---|
| Character fidelity | Scanned/AAA human faces with performance capture | One project rig (Rowan) with 40 blendshapes; three box-proxy speakers; ten absent named characters | **Large.** No character in D22 reaches the reference's fidelity. |
| Lighting density | Many real-time lights, volumetric shafts, particle weather | Overcast sun, fog, emissive tower/relay lights; no volumetric light-shaft renderer feature | **Moderate.** Mood is present; light-shaft density is not. |
| Set dressing | Dense, authored interiors and town streets | Primitive-to-mid authored island props; no Tideline village interior | **Large.** |
| Animation | Full performance capture and facial acting | Locomotion, interaction and hit reactions; no performance capture | **Large.** |
| Audio | Full VO, score and mix | Procedural cues and ambience; no approved VO or score | **Large.** |
| Endings | Fully acted cinematic conclusions | Five-beat in-engine sequences with canonical staging and subtitles; character beats subtitle-limited | **Moderate to large** depending on beat. |

No table entry should be read as parity. D22 moves the project's own bar; it does not
match a 2021 remaster.

---

## 5. Rule for D22 and later milestones

1. Reference analysis may inform lighting, framing, pacing and UI restraint.
2. No reference file, screenshot, sound, model or text may enter the repository.
3. Every claimed technique must be visible in a built-player capture or a runtime
   read-back, not merely present in an asset.
4. The reference folder must not be reopened. If a legitimate copy is acquired later,
   it may be inspected read-only under the owner's approval.

---

## 6. Determination

**REFERENCE ANALYSIS COMPLETE WITH A RECORDED LIMITATION.** The project has a clear,
defensible visual direction derived from public material and its own captures. The
local cracked copy was not used. D22 implements real URP techniques toward the
reference's mood and verifies them in the built player, while the cast, sets, audio and
animation remain far below the reference's production level and are reported as such.
