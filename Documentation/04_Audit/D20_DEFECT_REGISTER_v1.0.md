# D20 — Defect Register (v1.0)

**Record date:** 6 December 2026  
**Project:** LAST SIGNAL — RK VANTAGE GAMES / NEXUS FORGE  
**Engine:** Unity 6 URP 6000.6.7f1 / URP 17.6.0  
**Build host:** macOS x86_64, Intel i9-9980HK / 64 GB / Radeon Pro 5500M 8 GB  
**Scope:** defects and blockers observed while building and verifying D20 (canonical world, canonical map, opening cinematic C01, cinematic gate)  
**Determination:** **NO OPEN BLOCKING DEFECTS IN THE VERIFIED D20 SCOPE; VISUAL-QUALITY AND DOWNSTREAM CONTENT DEFECTS REMAIN OPEN OR BLOCKED**

---

## 1. How this register is used

A defect is recorded here when it is observed in a real build, a real test run or a
reviewed built-player capture. A "blocker" is a dependency the team cannot satisfy
with the material and authority on hand. Nothing in this register is closed on the
strength of a file existing, a ScriptableObject, or an editor screenshot.

Status vocabulary:

| Status | Meaning |
|---|---|
| `FIXED_AND_VERIFIED` | Reproduced, fixed, and re-checked in a built player or the full test suite. |
| `OPEN` | Reproduced and not yet fixed; scheduling allowed. |
| `BLOCKED` | Cannot be fixed without an external asset, performance, approval or target hardware. |
| `DEFERRED_TO_D21+` | Real, accepted, scheduled beyond D20. |

Severity: **S1** blocks the milestone; **S2** breaks a required feature or canon
presentation; **S3** visible quality defect; **S4** cosmetic or polish.

---

## 2. Fixed and verified in D20

| ID | Severity | Defect | Reproduction | Fix | Evidence |
|---|---|---|---|---|---|
| D20-D01 | S2 | C01 middle of the cut was opaque black because the fade `CanvasGroup` was used to tint an always-on black plate and also carried the text. | Play C01; around 0:34–2:04 the frame is black except subtitles. | `D20OpeningCinematic` now fades a dedicated `fadeImage` plate only; text and letterbox are not children of the faded alpha. | `D20_BUILT_CINEMATIC_VERIFY.log` (21 PASS); reviewed `D20_OPENING_*.png` show visible frames. |
| D20-D02 | S2 | Tower-light shot framed the 1.6 m beacon sphere as a giant orange ball filling the frame. | Capture at 1:56. | Pulled the tower shots back (150 m / 95 m offset) and reduced the beacon mesh from 1.6 m to 0.95 m with a milder emission, so it reads as a distant fixture light on a silhouette rather than a filled frame. | Reviewed `D20_OPENING_TOWER_LIGHT.png`, `D20_OPENING_TOWER_APPROACH.png`. |
| D20-D03 | S3 | Relay-ridge shot framed empty procedural ground with no readable subject. | Capture at 1:06. | Replaced with a trail shot and a separate high-ground shot toward Mount Vessa. | Reviewed `D20_OPENING_TRAIL.png`, `D20_OPENING_HIGH_GROUND.png`. |
| D20-D04 | S2 | Cinematic/UI overlap: dialogue, radio, archive and HUD could draw over the cinematic. | Observe narrative banner during C01. | Added global `CinematicGate`; `Phase6UI.SetCinematicMode` hides HUD; every UI surface honours the gate; all exit paths clear it. | `D20OpeningCinematicTests` 2/2; built verify PASS "gameplay HUD restored". |
| D20-D05 | S2 | New Game could replay the opening every load. | Load a save that already saw C01. | `GameSession.PendingOpeningCinematic` is a one-shot that only New Game sets; Continue/Load and `SkipIntros` never set it. | Built verify PASS "opening request consumed exactly once", "C01 marked as seen". |
| D20-D06 | S2 | Cormorant Tower was built at 64 m against the canon 96 m. | Inspect tower height. | Rebuilt as 70 m lattice + 26 m mast; beacon at ground + 96.2 m. | PlayMode `D20_CormorantTowerMatchesCanonHeight`; PlayMode 59/59. |
| D20-D07 | S3 | Canonical survey map colours were unreadable at 1920×1080. | Open map in built player. | Brightened land/sea/coast palette in `WorldMapService`. | Reviewed `D20_BUILT_MAP_CANONICAL.png`. |

---

## 3. Open visual-quality defects

| ID | Severity | Defect | Evidence | Owner action |
|---|---|---|---|---|
| D20-V01 | S2 | The world reads as stylised low-poly, not the realistic AAA target: flat terrain colour, primitive props, canopy cards. | `D20_BUILT_GAMEPLAY.png`; all `D20_OPENING_*.png`. | Final art pass: PBR terrain materials, authored props, photoscanned foliage. |
| D20-V02 | S3 | Aerial C01 shots expose water/land seam and flat distant vegetation. | `D20_OPENING_CINEMATIC.png`, `D20_OPENING_WRECK_COAST.png`. | Shoreline blend, distance fog/HLOD rework. |
| D20-V03 | S3 | Beacon remains a primitive emissive sphere, not a final beacon fixture. | `D20_OPENING_TOWER_LIGHT.png`. | Replace with modelled halo/lens fixture and controlled blink. |
| D20-V04 | S3 | Ocean is a flat procedural surface with no foam, refraction or storm response. | C01 coast shots. | URP water volume, shoreline foam, weather coupling. |
| D20-V05 | S3 | Characters and NPCs are primitive/capsule proxies. | `D20_BUILT_GAMEPLAY.png`; D19 NPC capture. | Realistic character models, rigs and materials. |
| D20-V06 | S3 | Wildlife models are proxy-quality. | Eight `ANI_*.controller` sets over proxy meshes. | Final realistic wildlife models and animation sets. |
| D20-V07 | S4 | C01 is a hand-authored camera script, not Timeline/Cinemachine; no focus pulls, handheld or grade. | `D20OpeningCinematic.cs`. | Timeline/Cinemachine pipeline and colour grade. |

---

## 4. Blocked dependencies

| ID | Severity | Blocker | Effect |
|---|---|---|---|
| D20-B01 | S1 | C01-A cockpit interior, flooding water volume and damaged canopy do not exist. | The approved 45-second crash opening cannot be shot. |
| D20-B02 | S1 | Maren, Noor, Ostrander and other canon characters have no models, rigs or facial sets. | C01-A, C06, C07 and C11–C14 cannot be performed without inventing a performance. |
| D20-B03 | S1 | No approved voice casting or recorded performances. | All dialogue is subtitles only; no fabricated voice. |
| D20-B04 | S2 | No composer score or final mix. | C01 and endings have no music. |
| D20-B05 | S2 | C02–C18 and the four act transitions have no asset, trigger or playback hook. | Seventeen cinematics absent. |
| D20-B06 | S2 | No Timeline/PlayableDirector/Cinemachine package. | Camera work is scripted, not an authored pipeline. |
| D20-B07 | S2 | Acts II–V (M7–M30, D12) are not implemented. | Only M1–M6 slice-scale missions exist; most cinematics have no mission to attach to. |
| D20-B08 | S2 | Host is macOS Intel / Radeon Pro 5500M only. | No 4K, Windows or RTX parity evidence. |
| D20-B09 | S2 | GOV-09 paid Military Radio not acquired; GOV-12 organiser brief/rubric unavailable. | One official asset slot open; rubric alignment unverified. |
| D20-B10 | S2 | No human playthrough or blind-review evidence. | Automated evidence only. |
| D20-B11 | S2 | `Documentation/Final/` PDFs predate the authoritative Markdown. | Reissue needs backup and owner approval; not silently regenerated. |

---

## 5. Determination

Within the verified D20 scope — canonical layout, map projection, streaming,
Cormorant height, opening-cinematic playback, HUD gate and restore path — there are
**no open S1 defects**: the compile is clean, EditMode is 116/116, PlayMode is
59/59, the built startup and smoke runs pass, and the built cinematic verifier is
21/21.

Outside that scope the register stays open: the visual target is not met
(D20-V01…V07) and the cinematic/animation programme is blocked on assets,
performances, voice, score, missions and target hardware (D20-B01…B11). None of
these are recorded as complete.
