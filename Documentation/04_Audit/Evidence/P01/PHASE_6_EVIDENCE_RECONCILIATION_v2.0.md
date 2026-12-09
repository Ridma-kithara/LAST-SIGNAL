# LAST SIGNAL — Phase 6 Evidence Reconciliation v2.0

**Created:** 2026-12-05 (post-approval, pre-P01 remediation batch)
**Status:** Current reconciled Phase 6 baseline index.
**Supersedes for current-state reference:** `Documentation/04_Audit/PHASE_6_EVIDENCE_INDEX.md` (preserved unchanged as the historical v1 index).

This document does not overwrite any historical evidence. It records the
current Phase 6 scene, test, validation, build and screenshot hashes, and
identifies where the historical index and completion report are stale.

## 1. Current Phase 6 scene

| Field | Value |
|---|---|
| Path | `UnityProject/Assets/_Project/Scenes/Island_Phase6.unity` |
| SHA-256 | `30cde905df7d0feab2985acd852c4c52e95043f4ec93dad7fd90e6b694397d0f` |
| Bytes | 65,275,680 |
| Modified | 2026-12-04 11:37:41 |

Frozen lower phases (unchanged):

| Scene | SHA-256 |
|---|---|
| `UnityProject/Assets/_Project/Scenes/Island_Phase4.unity` | `3b072bde075bf9b439360a636b2d017f091aeb02f1134f5eacb61f636734890b` |
| `UnityProject/Assets/_Project/Scenes/Island_Phase5.unity` | `6efece1283c088f118e9be9923e59193cad941f18f9b69214673d64d5814d141` |

## 2. Fresh regression evidence (2026-12-05)

All runs used Unity `6000.6.7f1` and `UnityProject`.

| Evidence | Result | File | SHA-256 |
|---|---|---|---|
| EditMode suite (all project EditMode tests) | 86 / 86 passed, exit 0 | `P01_PHASE6_EDITMODE_TEST_RESULTS_v1.0.xml` | `7a0d5115434b36322765c8a3e8ae5cbec1e71e0199099b709d61d1a30097bdb0` |
| Phase 6 PlayMode suite (`Phase6IslandPlayModeTests`) | 4 / 4 passed, exit 0 | `P01_PHASE6_PLAYMODE_PHASE6_SUITE_v1.0.xml` | `691872ea05b6fe2090cc853f0030a1bff96cf0a12c41a75f65b41598fffd721a` |
| PlayMode, all non-capture suites | 32 / 32 passed, exit 0 | `P01_PHASE6_PLAYMODE_NONCAPTURE_v1.0.xml` | `60f42d03ecb4fff7c162d2957fcd389907873e454f2c87f35a936617478489c5` |
| Phase 6 validation suite | 167 / 167 passed, exit 0 | `Documentation/04_Audit/PHASE_6_VALIDATION_REPORT.txt` | `62389da2a4035aa05a8fb7dd5d4b567c8bfca2a4a9954a98f29c263eb7b31778` |

Execution logs:

- `P01_PHASE6_EDITMODE_v1.0.log`
- `P01_PHASE6_PLAYMODE_PHASE6_SUITE_v1.0.log`
- `P01_PHASE6_PLAYMODE_NONCAPTURE_v1.0.log`
- `P01_PHASE6_VALIDATION_v1.0.log`

### Full PlayMode suite limitation

A full unfiltered PlayMode run was attempted with `-batchmode -nographics`:

- Exit code **139** (native crash).
- No result XML was produced.
- The crash stack ends in `Phase7AToolPlayModeTests/<Capture>d__4:MoveNext()`
  at `Assets/Tests/PlayMode/Phase7AToolPlayModeTests.cs:148`, during a
  render-texture screenshot capture.
- Log: `P01_PHASE6_PLAYMODE_v1.0.log`.

This is a Phase 7A capture-test limitation, not a Phase 6 test failure. The
Phase 6 suite passes 4/4, and every non-capture PlayMode suite passes 32/32.
The crash did not alter the existing Phase 6 or Phase 7A screenshot files;
their hashes are unchanged from the pre-run archive.

## 3. Build evidence

| Field | Value |
|---|---|
| Report | `Documentation/04_Audit/PHASE_6_BUILD_REPORT.json` |
| SHA-256 | `2d128ddc44e755cf7ae2a3f5dfa54bf1bdfb7234be94d90a81f545facd1ff039` |
| Result | Succeeded, 0 errors, 1 audited warning |
| Scene | `Assets/_Project/Scenes/Island_Phase6.unity` |
| Scene SHA-256 in report | `30cde905df7d0feab2985acd852c4c52e95043f4ec93dad7fd90e6b694397d0f` (matches current scene) |
| Output | `Builds/Phase6/macOS/LAST SIGNAL.app` (present) |

The build report is current with the scene. It is **not** a fresh rebuild per
this remediation batch; it is the build record from 2026-12-04 12:06 and is
consistent with the current scene hash.

## 4. Historical smoke evidence (not re-run)

| Field | Value |
|---|---|
| Report | `Documentation/04_Audit/PHASE_6_MACOS_SMOKE_TEST.txt` |
| SHA-256 | `2689e6f4b8c6f14c803d3857c0b62de83adb67bb561ffdc8ddc9794d7bc201d4` |
| Result | 69 / 69 passed, exit 0, 0 exceptions |
| Captured | 2026-12-02 |
| Performance record | 34.1 FPS at 1920×1080 Ultra |

This remains historical captured evidence. It is not claimed as a fresh
regression run.

## 5. Screenshot hashes — current vs historical index

The historical v1 index lists eight built-player captures. All eight current
files differ from the v1 hashes because the screenshots were regenerated on
2026-12-04 12:06–12:07.

| File | v1 index hash (historical) | Current hash |
|---|---|---|
| `phase6_build_menu.png` | `74084e6b…4dbcbfa875` | `3fb3db0ba543092ea7f2cc2e7b544bc23a9edc21a2d0c34c12690884278c6a4b` |
| `phase6_build_gameplay.png` | `3d454fba…222e36d5` | `13b1a635e11b5403f70015ef04fc95a54c957fb2570f8973e835e78c1b683891` |
| `phase6_survey_map.png` | `f53b7f15…dd8a5d68` | `fd546040173fc2e2448acff5e33bf329d0544b156ffa2be080ebb8b730639d14` |
| `phase6_panel_inventory.png` | `5b0693a8…c631e75f` | `7c477ca73291ad956ac588147c24c83928af3fcc57ac6f5333ec381f011da40e` |
| `phase6_panel_crafting.png` | `120f22d6…5386c6d1` | `fc6c0872ae99a694c86f03e53886af788ec08d558d5529aef16c8046ccef6547` |
| `phase6_panel_journal.png` | `c8b87a15…5c33b16a9` | `ea4190a4c0c4d5b225f3750a301c068af7620dfe430dd3cecce00c4f35ae2b9d` |
| `phase6_panel_missions.png` | `23a3455c…5ff5bea32` | `198c2b736be5db8e587136de21299b365304ac79b6ec3c512bc368dd3560f81c` |
| `phase6_panel_settings.png` | `7a27045f…d611ff1c` | `db4d79c4cb13f1aaacf5ef8d0db1d4b4ebd0686a1a4ea31e2ca207fda19c34cd` |

## 6. Historical records that remain stale (preserved, not rewritten)

### `PHASE_6_EVIDENCE_INDEX.md` (v1, SHA-256 `a7508b365ec1354578f6566170689ef8360dc51a26de54afd5c56c6c00e965b4`)

- Cites `UnityProject/Assets/Scenes/Island_Phase6.unity` (old path).
- Cites scene hash `483727f4af14b08f7c11fa18158214ea50e2cf5aef4878db9994b5531b46a1bc`,
  65,241,008 bytes (old scene state).
- Cites validation `154 / 154` and hash `379ba626…cd5338`.
- Cites build hash `13f5f5e5…b11c49` and 735,435,865 bytes.
- Lists the eight pre-2026-12-04 screenshot hashes above.
- Cites EditMode 63/63 and PlayMode 29/29 from 2026-12-02.

### `PHASE_6_COMPLETION_REPORT.md` (SHA-256 `97e210f7ca6ac2d6881865e58567787a08ecd477c42432ea9da922aa160a0678`)

- Still records the old scene path, old hash and old byte size.
- Records the Phase 6 verdict as **PARTIALLY COMPLETE**, including 34.1 FPS at
  1080p Ultra, stylised art, locked M3–M6 and an untested controller.
- That product-quality verdict is a recorded limitation, not evidence that
  the regression baseline is absent.

Both files are preserved unchanged. This reconciliation document is the
current reference for Phase 6 evidence state.

## 7. Reconciliation verdict

**Phase 6 regression baseline: CURRENT for Phase 6.**

- Current scene hash is matched by the build report and validation suite.
- Fresh EditMode 86/86 and PlayMode 32/32 non-capture runs pass on the current
  project.
- The Phase 6-specific PlayMode suite passes 4/4.
- Validation passes 167/167.
- Historical build/smoke records and stale index hashes are clearly separated
  from the fresh results above.

Open non-Phase-6 diagnostic: the unfiltered PlayMode run crashes in the Phase
7A screenshot-capture test under batch mode. This does not block the Phase 6
entry requirement.
