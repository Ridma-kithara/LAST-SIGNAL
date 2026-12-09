# D21 — Consolidated Execution Report (v1.0)

**Record date:** 7 December 2026  
**Project:** LAST SIGNAL — RK VANTAGE GAMES / NEXUS FORGE  
**Engine:** Unity 6 URP (6000.6.7f1, URP 17.6.0)  
**Build host:** macOS x86_64, Intel i9-9980HK / 64 GB / Radeon Pro 5500M 8 GB  
**Authorising instruction:** Owner instruction to complete the D21 visual/cinematic foundation and the New Game / Continue opening flow, then audit canonical character, wildlife and object completeness  
**Determination:** **D21 IMPLEMENTED AND VERIFIED IN THE BUILT PLAYER; THE CANONICAL CAST, WILDLIFE SET, CAMPAIGN-SPINE OBJECTS, ACTS II–V AND C03–C18 REMAIN INCOMPLETE OR BLOCKED**

---

## A. Executive summary

D21 built on the verified D20 baseline (`Builds/D20` preserved) and delivered:

1. **Visual foundation:** a global URP grade (ACES tonemapping, bloom, colour
   adjustments, white balance, vignette, film grain, SMAA), height-derived terrain and
   scenic normal maps, layered canopy/understory in streamed chunks, a three-tier
   distant-forest HLOD at 90 m spacing and an ocean normal map.
2. **Reusable cinematic runtime:** project-authored `D21CinematicPlayer`,
   `D21CinematicLibrary` and `D21CinematicDirector`. C02 (0:45, M1 end) and C15
   (0:30, M6 end) run on it with letterbox, title/subtitle, input lock, HUD gate, skip
   and one restore path. Timeline/Cinemachine are still not installed.
3. **Canon-safe New Game opening:** four `IntroSequence` cards restate only approved
   §D.1/§H.1 facts, then C01 plays as a ten-shot, 2:10 cut (8 s + 8 s of approved
   Maren/Rowan lines, then eight environment beats). First viewing cannot be skipped;
   later viewings can. Control and saving stay locked until hand-off to M1.
4. **Continue:** a three-shot, 8.5 s `SYS_CONTINUE` transition (island overview →
   saved region → arrival), then the exact saved position, yaw, inventory, active
   mission and session time are restored. C01 is never replayed on Continue or Load.
5. **Save safety:** a corrupt primary record recovers from the previous-good `.bak`.
   A fully unreadable slot is shown as `UNREADABLE RECORD`, Continue is disabled,
   `LoadSlot` is rejected and the island is never loaded as a silent New Game.
6. **Canonical completeness audit:** character, wildlife and story-object registers
   now trace every §D/§G.4/§H/§I requirement to a real file or record the absence.
   They do not substitute proxies for final canon and do not invent missing assets.

**What D21 does not deliver:** C01-A (the 45-second cockpit crash with flooding water
and Maren's performance), the 13 other named character models/rigs/voices, the four
missing canonical wildlife species, the campaign-spine objects (Relay Chain, Operator
Key, Ledger, evidence documents), M7–M30 and D12, Acts II–V, C03–C14 and C16–C18, the
four ending presentations, Timeline/Cinemachine, a score, final AAA art, Windows/4K/RTX
parity, a human blind playthrough, and the GOV-09 Military Radio. These are recorded
as open or blocked, not as completed.

---

## B. Source authority

| Source | Version / status | SHA-256 |
|---|---|---|
| `Documentation/02_Story_Bible/LAST_SIGNAL_Story_Bible_Part_1_v1.5.md` | v1.5, current | `c38b8ba64ab0a75b5b8351bfeddba93c13d599885582109ecc2644c225d726b5` |
| `Documentation/03_Production_Bible/LAST_SIGNAL_Production_Implementation_Bible_Part_2_v1.4.md` | v1.4, authoritative; supersedes v1.3 only for §A.6.2 | `bad103fc6622440c8441674783518501a3fa46da738e18e9700f6192908eaeb0` |
| `Documentation/Final/LAST_SIGNAL_Part_1_Story_Bible.pdf` / `.docx` | PDF predates the authoritative Markdown; left untouched | recorded in the evidence manifest |
| `Documentation/Final/LAST_SIGNAL_Part_2_Production_Bible.pdf` / `.docx` | PDF predates the authoritative Markdown; left untouched | recorded in the evidence manifest |

No canon constant, ending name, ending meaning, mission outcome or character was
changed. The four endings remain **Open Channel → Standing Watch → Black Box → Clear
Sky** in the §B.18.3 precedence order, with the §K.1 presentation IDs C11 Clear Sky,
C12 Black Box, C13 Open Channel and C14 Standing Watch.

---

## C. What was implemented

### C.1 Runtime scripts added

| File | Purpose |
|---|---|
| `Scripts/Gameplay/D21VisualQuality.cs` | Global URP volume, camera SMAA/post-processing, fog, ambient and shadow setup; suppressed in automated runs. |
| `Scripts/UI/D21CinematicPlayer.cs` | Generic unscaled-time cinematic player: letterbox, title/subtitle, skip, HUD/input gate, `recordAsSeen`, save-block flag and one restore path. |
| `Scripts/UI/D21CinematicLibrary.cs` | Clip/shot schema and C02/C15 shot data. |
| `Scripts/UI/D21CinematicDirector.cs` | M1→C02 and M6→C15 triggers with repeat/load/QA guards. |
| `Scripts/UI/D21ContinueTransition.cs` | Three-shot 8.5 s Continue transition, exact-pose re-seat and hand-off. |
| `Scripts/UI/D21IntroContinueVerification.cs` | Built-player `-verifyIntroContinue` harness (52 checks). |
| `Tests/PlayMode/D21VisualAndCinematicTests.cs` | Seven PlayMode tests for the grade, cinematic runtime, C02, prelude and Continue clip. |

### C.2 Runtime code modified

| File | Change |
|---|---|
| `Scripts/UI/D20OpeningCinematic.cs` | Ten-shot C01 cut; approved Maren/Rowan M1 lines; first-view flag in `last_signal_c01_seen_v1`; save written once only after hand-off. |
| `Scripts/UI/IntroSequence.cs` | Four canon-safe New Game context cards; no early Noor/static/relay reveal. |
| `Scripts/Gameplay/SaveGameService.cs` | `GameSession.RequestContinue`/`PendingContinueTransition`, `CinematicBlockingSave`, `IsCorrupt`, unreadable-record rejection. |
| `Scripts/Gameplay/Phase6SaveController.cs` | Corrupt-save return-to-menu, save blocking during cinematics, M1 guard, exact-pose Continue restore after transition. |
| `Scripts/UI/MainMenuController.cs` | New Game clears restore/transition state; Continue/Load validate, transition and report unreadable records instead of starting a new game. |
| `Scripts/Gameplay/D20TerrainStreamer.cs` | Terrain normal maps, layered canopies, understory. |
| `Scripts/Gameplay/D20WorldVisuals.cs` | Scenic normal map, distant-forest HLOD, ocean normal map. |
| `Scripts/Gameplay/OceanSurface.cs` | Scrolling normal-map material support. |
| `Tests/PlayMode/MenuPlayModeTests.cs` | Menu, opening and Continue regression coverage. |

## D. Verification results

All results below are full final runs. EditMode and PlayMode were run to completion
and their XML totals are reported verbatim. The only non-functional source change in
this batch is a comment in `D20OpeningCinematic.cs`, which does not alter compiled
behaviour. The app was rebuilt from the final source and every built-player run below
was repeated on that exact app. No partial, interrupted or earlier run is counted as a pass.

| Check | Result | Evidence |
|---|---|---|
| Unity compile | **0 errors**, 61 CS0618 obsolete-API warnings (all in editor/test files; none in D21-authored files) | `Evidence/P01/D21_COMPILE17.log` |
| EditMode suite | **116/116 passed**, 0 failed, 0 skipped, 0 inconclusive | `Evidence/P01/D21_EDITMODE_FINAL_RESULTS.xml` |
| PlayMode suite | **66/66 passed**, 0 failed, 0 skipped, 0 inconclusive | `Evidence/P01/D21_PLAYMODE_RESULTS.xml` |
| macOS development build | **Succeeded**, 0 errors, 1 audited warning (Intel x86_64 deprecation), 773,442,069 bytes | `Evidence/P01/D21_BUILD_REPORT.json` |
| Built cinematic verifier | **34 PASS**, failures=0, exit=0 | `Evidence/P01/D21_BUILT_CINEMATIC_VERIFY.log` |
| Built New Game / Continue verifier | **52 PASS**, failures=0, exit=0 | `Evidence/P01/D21_BUILT_INTRO_CONTINUE_VERIFY.log` |
| Built startup verifier | **10 PASS**, failures=0, exit=0 | `Evidence/P01/D21_BUILT_STARTUP.log` |
| Built gameplay smoke | **132 PASS**, failures=0, exit=0 | `Evidence/P01/D21_BUILT_SMOKE.log` |

### D.1 What the built verifiers prove

`-verifyCinematic` (34 checks) proves the global profile is installed, C01 plays,
C02 plays with title/subtitle and no duplicate title, input is locked and the HUD is
hidden, cleanup and control return work, the clip is marked seen, and 1920×1080
captures are written.

`-verifyIntroContinue` (52 checks) proves the four context cards, the ten-shot C01
prelude, first-view skip lock, locked control/HUD and deferred save, the M1 hand-off,
the `SYS_CONTINUE` transition, exact pose/yaw/inventory/mission/time restore, no C01
replay on Continue, corrupt-primary recovery from `.bak`, and rejection of a fully
unreadable record without loading the island.

`-verifyStartup` (10 checks) proves the real boot sequence: both idents resolve and play
in order, then the main menu becomes visible. The gameplay smoke run (132 checks)
drives New Game, the island, movement, interaction, save/load, the UI panels and
shutdown in the built player with 0 failures.

### D.2 Built-player runs

| Run | Result |
|---|---|
| `-verifyStartup` | 10 PASS, failures=0, exit=0 |
| `-smokeTest` (1920×1080) | 132 PASS, failures=0, exit=0 |
| `-verifyCinematic` | 34 PASS, failures=0, exit=0 |
| `-verifyIntroContinue` | 52 PASS, failures=0, exit=0 |

### D.3 Build identity and platform

- Build: `Builds/D21/macOS/LAST SIGNAL.app`
- Target: StandaloneOSX x64, development build
- Result: Succeeded; 0 errors; 1 audited warning; 773,442,069 bytes
- Rebuilt after the last source change, then all four built-player runs were repeated on that exact app
- Host: macOS x86_64, Intel i9-9980HK, 64 GB, Radeon Pro 5500M 8 GB
- No Windows, 4K or RTX evidence exists. No 60 fps claim is made.

---

## E. Coverage summary

| Scope | Canon | Built / implemented | Status | Report |
|---|---:|---:|---|---|
| Missions | 31 (30 + D12) | 6 (M1–M6) | PARTIAL | `D21_STORY_TO_PRODUCTION_COMPLETENESS_AUDIT_v1.0.md` |
| Cinematics | 18 | 2 (C02, C15) + C01 partial + `SYS_CONTINUE` | PARTIAL | `D21_CINEMATIC_COVERAGE_REPORT_v1.0.md` |
| Named characters | 14 | 1 rigged model (Rowan); 3 written proxies | PARTIAL | `D21_CANONICAL_CHARACTER_REGISTER_v1.0.md` |
| Approved voices | 7 slice minimum | 0 | NOT_IMPLEMENTED | character register |
| Canonical wildlife | 6 | 2 (boar, land crab) | PARTIAL | `D21_WILDLIFE_AND_ANIMAL_REGISTER_v1.0.md` |
| Key story objects | 35 | 15 functional tokens | PARTIAL | `D21_STORY_TO_OBJECT_REGISTER_v1.0.md` |
| Regions | 10 (70.3 km²) | 1 slice + 1 shore outpost | PARTIAL | completeness audit |
| Endings | 4 | 0 presented | NOT_IMPLEMENTED | completeness audit |
| Visual target | realistic AAA | stylised procedural | BLOCKED | `D21_VISUAL_FOUNDATION_REPORT_v1.0.md` |

### E.1 Requirement dataset

Reissued as **v2.1** (330 rows), superseding v2.0. Counts:

| Status | Count |
|---|---:|
| VERIFIED_COMPLETE | 52 |
| PARTIALLY_IMPLEMENTED | 113 |
| NOT_IMPLEMENTED | 134 |
| REQUIRES_VISUAL_QUALITY_UPGRADE | 23 |
| REQUIRES_OWNER_APPROVAL | 2 |
| REQUIRES_FUNCTIONAL_VERIFICATION | 1 |
| BLOCKED | 4 |
| SOURCE_NOT_AVAILABLE | 1 |
| **Total** | **330** |

The traceability matrix was reissued as **v1.2** and now mirrors dataset v2.1 and the
D21 evidence. Rows `UAC-02`, `UAC-24`, `UAC-25`, `UAC-27`, `TEC-26`, `TEC-31`,
`MIS-38` and `STO-17` carry the new intro/Continue/save evidence.

---

## F. New Game and Continue contract

| Requirement | Status | Evidence |
|---|---|---|
| New Game shows a short canon context sequence | VERIFIED_COMPLETE for the implemented cards | 4 cards; built 52/52 verifier |
| C01 plays after New Game and never on Continue | VERIFIED_COMPLETE | `D20OpeningCinematic`; verifier |
| First C01 viewing is not skippable; later are | VERIFIED_COMPLETE | first-view flag; verifier |
| No control and no save during the opening | VERIFIED_COMPLETE | `CinematicGate`, `CinematicBlockingSave`; verifier |
| M1 is active at hand-off | VERIFIED_COMPLETE | verifier asserts `ActiveMissionId == "M1"` |
| Continue shows an island-to-saved-location transition | VERIFIED_COMPLETE | `D21ContinueTransition`, 8.5 s |
| Continue restores exact pose and facing | VERIFIED_COMPLETE | `< 0.05 m`, `< 1°` |
| Continue restores inventory, mission and time | VERIFIED_COMPLETE | verifier comparison |
| Corrupt primary recovers from backup | VERIFIED_COMPLETE | fault injection |
| Unreadable slot is distinguished and rejected | VERIFIED_COMPLETE | `UNREADABLE RECORD`, island not loaded |
| Final C01-A cockpit and Maren performance | BLOCKED | no cockpit, water, model or voice |

---

## G. Outstanding defects and blockers

Open defects are registered in `D21_DEFECT_REGISTER_v1.0.md`: D21-V07 (not
realistic AAA), V08 (haze/coastline edge), V09 (Vessa still low-detail), V10
(Cormorant scale), V11 (no believable AO/shadows), V12 (no DOF/motion blur), V13
(C15 not separately captured), V14 (global grade only), V15 (CI skips post-processing),
V16 (no C01-A cockpit) and V17 (Continue water/terrain seam).

Hard blockers carried from D20: no realistic cast or voice, no cockpit/water set, no
score, no C03–C14/C16–C18, no Timeline/Cinemachine, no Acts II–V, no Windows/4K/RTX
evidence, GOV-09 Military Radio unacquired, no human blind playthrough and the
`Documentation/Final/` reissue still needing backup and owner approval.

---

## H. Honest determination

**Final verdict: PARTIALLY COMPLETE.**

**PASS is not available for the full D21 scope.** D21 passes as a build-and-verify
milestone for the work it actually performed:

- the project compiles with 0 errors;
- the EditMode suite is 116/116;
- the full PlayMode suite is 66/66;
- the macOS build succeeds with 0 errors and 1 audited warning;
- the built cinematic verifier is 34/34;
- the built New Game / Continue verifier is 52/52;
- the visual foundation and the reusable cinematic runtime are real and captured;
- the New Game and Continue contracts are exercised in the built player;
- the character, wildlife and object registers honestly record what is missing.

The milestone does **not** deliver the full campaign, the canonical cast, the full
wildlife set, the campaign-spine objects, C03–C18, the endings, a score or a realistic
AAA art target. It is a truthfully documented partial production, not a completed
game.

---

## I. Evidence index

| Evidence | Path |
|---|---|
| Final compile | `Documentation/04_Audit/Evidence/P01/D21_COMPILE17.log` |
| EditMode results | `Documentation/04_Audit/Evidence/P01/D21_EDITMODE_FINAL_RESULTS.xml` |
| PlayMode results | `Documentation/04_Audit/Evidence/P01/D21_PLAYMODE_RESULTS.xml` |
| Build report | `Documentation/04_Audit/Evidence/P01/D21_BUILD_REPORT.json` |
| Built cinematic verifier | `Documentation/04_Audit/Evidence/P01/D21_BUILT_CINEMATIC_VERIFY.log` |
| Built New Game / Continue verifier | `Documentation/04_Audit/Evidence/P01/D21_BUILT_INTRO_CONTINUE_VERIFY.log` |
| Built startup | `Documentation/04_Audit/Evidence/P01/D21_BUILT_STARTUP.log` |
| Built smoke | `Documentation/04_Audit/Evidence/P01/D21_BUILT_SMOKE.log` |
| Captures | `Documentation/04_Audit/Evidence/D21/` |
| Requirement dataset v2.1 | `Documentation/04_Audit/Evidence/Master/REQUIREMENT_DATASET.json` |
| Traceability matrix v1.2 | `Documentation/04_Audit/STORY_TO_GAME_TRACEABILITY_MATRIX_v1.2.md` |
| Character register | `Documentation/04_Audit/D21_CANONICAL_CHARACTER_REGISTER_v1.0.md` |
| Wildlife register | `Documentation/04_Audit/D21_WILDLIFE_AND_ANIMAL_REGISTER_v1.0.md` |
| Object register | `Documentation/04_Audit/D21_STORY_TO_OBJECT_REGISTER_v1.0.md` |
| Completeness audit | `Documentation/04_Audit/D21_STORY_TO_PRODUCTION_COMPLETENESS_AUDIT_v1.0.md` |
| Defect register | `Documentation/04_Audit/D21_DEFECT_REGISTER_v1.0.md` |
| Visual foundation | `Documentation/04_Audit/D21_VISUAL_FOUNDATION_REPORT_v1.0.md` |
| Cinematic coverage | `Documentation/04_Audit/D21_CINEMATIC_COVERAGE_REPORT_v1.0.md` |
| Asset and licence register | `Documentation/04_Audit/D21_ASSET_AND_LICENCE_REGISTER_v1.0.md` |
| Evidence manifest | `Documentation/04_Audit/Evidence/P01/D21_EVIDENCE_MANIFEST.sha256` |
