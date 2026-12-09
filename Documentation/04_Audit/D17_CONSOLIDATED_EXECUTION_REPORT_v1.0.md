# D17 — Consolidated Execution Report (v1.0)

**Record date:** 6 December 2026
**Status:** Owner-authorized batch executed to completion; run now stops for owner review.
**Authorizing instruction:** Owner prompt of 6 December 2026 — D17 + B1 + B1a + complete audio/final-delivery audit.

---

## 1. Executive summary

The D17 batch (owner-authorized on 6 December 2026) executed the following work streams:

1. **D17-D1 — CHR-01 AAA hero-art improvement pass** — executed.
2. **D17-D2 — CHR-24 shared Character Surface shader** — conditions verified/recorded.
3. **D17-D3 — CHR-26 scope split** — dataset v1.6 reissued.
4. **D17-D4 / B1a — Startup ident sequence (RK VANTAGE GAMES → NEXUS FORGE → main menu)** — implemented and verified.
5. **Whole-project audio inventory, traceability and gap report** — delivered.
6. **`Documentation/Final` delivery audit** — delivered.
7. **Consolidated execution report** — this document.

All work was performed under the standing boundaries (no P02+, no full P16, no canon change, no engine change, no AAA downgrade, no final-delivery overwrite without backup).

## 2. Decision dispositions executed

### D17-D1 — CHR-01 AAA hero-art improvement pass (APPROVED)

- Action: skin subsurface scattering added to procedural body (weight 0.06) and head (weight 0.07) PBR materials.
- Before/after hero captures produced; before-captures preserved under `_backups/D17_20261205_175603/Evidence_P01_*`.
- Blender validation re-run: `SUMMARY: 0 failures`, `RESULT: PASS`; LOD budgets unchanged (LOD0 59,282 / LOD1 32,478 / LOD2 13,786 / LOD3 6,000; height 1.735 m).
- Source and Unity FBX copies re-synced after regeneration (both `e44ec7baae7acd0a373064d2a6df299154d910f29ced558114f02713f1725f31`).
- Acceptance not yet demonstrated end-to-end in-engine → CHR-01 not marked `VERIFIED_COMPLETE`; honest status retained.

### D17-D2 — CHR-24 shared Character Surface shader (APPROVED, five conditions)

| # | Condition | Finding | Disposition |
|---|---|---|---|
| 1 | Weather globals only from IslandWeather | SATISFIED | `_LS_Wetness` / `_LS_Dread` / `_LS_Storm` set exclusively by IslandWeather |
| 2 | ShadowCaster and DepthNormals preserved | SATISFIED | Both passes present in shader |
| 3 | Wet/dry/worn reference captures recorded | PARTIAL | Response present; dedicated captures not found in evidence tree |
| 4 | Shader variant count recorded | NOT SATISFIED | No variant collection/stripping/keyword audit found (TEC-22 open) |
| 5 | Hair and gear use shared shader, body and head use URP Lit | SATISFIED | Materials confirm |

CHR-24 status retained with incomplete conditions recorded per owner authorization.

### D17-D3 — CHR-26 scope split (APPROVED)

- CHR-26 reissued as **CHR-26a** (Rowan four-LOD closure → `VERIFIED_COMPLETE` under authorization) and **CHR-26b** (named-NPC LODs → moved to P05, `NOT_IMPLEMENTED`).
- Dataset reissued **v1.6** (330 rows; counts VC 52 / PI 88 / NI 158 / RVQU 23 / RFV 2 / BLOCKED 4 / ROA 2 / SNA 1); v1.5 preserved under `Evidence/Master/Archive/`.
- VIS-17 dependency repointed to CHR-26a.

### D17-D4 / B1a — Startup ident sequence (APPROVED)

- `StartupSequence` added and wired through `MainMenuController` (boot scene: `MainMenu.unity`).
- `LogoReveal` gained public accessors for orchestrator-driven timing/mark/source/sting.
- `SettingsService` gained reduced-motion preference and persistence.
- Settings modal gained REDUCED MOTION toggle; SKIP INTRO SEQUENCES retained.
- Two original synthesised logo stings created (`Boot/STING_RK_VANTAGE.wav`, `Boot/STING_NEXUS_FORGE.wav`, mono 44.1 kHz, ~3.0 s each); marks copied to `Resources/Branding/Studio|Team`.
- Stand-in labelling added and visible on each ident: `STANDBY IDENTITY · RK VANTAGE GAMES` / `STANDBY IDENTITY · NEXUS FORGE`.
- Menu fades in via CanvasGroup after second ident.
- Built-player verification found and fixed two presentation defects: the brand PNGs are imported as default textures (no sprite subasset) so `Resources.Load<Sprite>` returned null and the ident rendered as a white quad — marks are now wrapped into sprites at runtime from the loaded `Texture2D`; the stand-in caption was anchored off-screen and has been repositioned into the safe area.
- A dev-only `StartupVerification` harness (activated by `-verifyStartup`) now watches the real built-player boot, asserts both idents resolve art and play in order, confirms the menu hand-off, captures player frames and exits with a pass/fail code.

## 3. Verification executed in the D17 run (and results)

| Gate | Command / artefact | Result |
|---|---|---|
| Blender validation (post hero-art pass) | `/Applications/Blender.app/Contents/MacOS/Blender --background --python UnityProject/Tools/P01/generate_p01_rowan.py -- --stats` | **PASS** (0 failures; LODs/height unchanged) |
| Full Blender regeneration + validation | same script, no `--stats` | **PASS** (0 failures) |
| Unity compile check | `-batchmode -quit -projectPath ...UnityProject` (multiple runs) | **0 errors** |
| Unity EditMode suite (final) | `-runTests -testPlatform EditMode` (results: `Evidence/P01/P1_D17_EDITMODE_TEST_RESULTS_v1.0.xml`) | **89 / 89 PASSED** |
| Unity PlayMode suite (final) | `-runTests -testPlatform PlayMode` (results: `Evidence/P01/P1_D17_PLAYMODE_TEST_RESULTS_v1.0.xml`) | **37 / 37 PASSED** |
| B1a startup PlayMode tests (filtered) | `-testFilter LastSignal.Tests.PlayMode.StartupSequencePlayModeTests` (results: `Evidence/P01/P01_D17_STARTUP_PLAYMODE_TEST_RESULTS_v1.0.xml`) | **2 / 2 PASSED** (re-run after art-loading fix) |
| macOS player build (final) | `Phase6Build.BuildMacDevelopment` | **Succeeded** (769,119,715 bytes; 35.65 s; 0 errors; 1 warning audited) |
| Built-player startup verification (B1a) | `.../LAST SIGNAL.app -verifyStartup -screen-fullscreen 0` (log: `Evidence/P01/D17_BUILT_PLAYER_STARTUP_VERIFY.log`; frames: `Evidence/P01/D17_BUILT_STARTUP_{RK,NEXUS,MENU}.png`) | **COMPLETE, failures=0, exit=0**; both marks resolved, order correct, menu visible |
| Built-player smoke (final) | `.../LAST SIGNAL.app -smokeTest -smokeRes 1920x1080 -screen-fullscreen 0` (log: `Evidence/P01/D17_BUILT_PLAYER_SMOKE_FINAL.log`) | **COMPLETE, failures=0, exit=0** |

Editor vs built player: editor-side verification (EditMode, PlayMode, compile, Blender) ran against the Unity Editor; the built-player startup verification and smoke ran the standalone macOS player. They are distinct artefacts and both reported honestly. The built-player startup run additionally exercised the real B1a idents (the smoke harness deliberately forces `SkipIntros`), and its captured frames were inspected: both marks render correctly with the stand-in caption and the menu appears afterwards.

## 4. Audio deliverable

- `Documentation/04_Audit/D17_AUDIO_INVENTORY_v1.0.md` — whole-project audio inventory, traceability matrix, gaps by phase.

## 5. Documentation/Final deliverable

- `Documentation/04_Audit/D17_DOCUMENT_FINAL_AUDIT_v1.0.md` — 38-file audit, preservation status, missing future deliverables by phase.

## 6. Boundaries and honest limits

- No P02+ phase started; no full P16 audio/voice/soundtrack production started.
- No canon, Bible, register, dataset or save-schema change other than the authorized CHR-26 split (dataset v1.6).
- No paid / unlicensed asset acquired.
- No final-delivery file overwritten.
- AAA visual target not lowered.
- True photoreal AAA hero-art from procedural source remains an honest capability limit; CHR-01 acceptance not yet demonstrated.

## 7. Stop condition

The D17 batch (D1–D4, B1a, audio inventory, Final audit, validation, edit-mode/play-mode tests, macOS build, built-player startup verification, built-player smoke, consolidated report) is complete. **This run stops here for owner review.**

---

**Next owner decisions (out of this batch):**
- CHR-01 AAA acceptance demonstration (before/after in-engine evidence).
- CHR-24 conditions 3 and 4 closure (wet/dry/worn captures; shader variant count).
- P16 scope (full voice / music / complete Foley).
- GOV-09 / GOV-12 / GOV-13 external items.
