# LAST SIGNAL — PHASE 7A B1 TEST MATRIX

| Field | Value |
|---|---|
| Project | LAST SIGNAL |
| Team | NEXUS FORGE |
| Studio | RK VANTAGE GAMES |
| Document ID | GAMORA-7A-B1-TEST-001 |
| Version | 1.0 |
| Date of record | 3 December 2026 |
| Status | EXECUTED — ALL REPORTED SUITES PASS |
| Scope | B1 verification and Phase 6 regression |
| Classification | Internal competition record |

## 1. Result summary

| Suite | Total | Passed | Failed | Evidence |
|---|---:|---:|---:|---|
| EditMode | 70 | 70 | 0 | `PHASE_7A_B1_EDITMODE_TEST_RESULTS.xml` |
| PlayMode | 30 | 30 | 0 | `PHASE_7A_B1_PLAYMODE_TEST_RESULTS.xml` |
| Built-player smoke | 97 | 97 | 0 | `PHASE_7A_B1_BUILT_PLAYER_SMOKE.log` |
| Phase 6 validation | 156 | 156 | 0 | `PHASE_7A_B1_PHASE6_VALIDATION_REPORT.txt` |

Only these executed results are reported. No test was skipped or marked pass
without a result file.

## 2. Commands

### 2.1 EditMode

```bash
cd "LAST_SIGNAL/UnityProject"
"/Applications/Unity/Hub/Editor/6000.6.7f1/Unity.app/Contents/MacOS/Unity" \
  -batchmode -nographics -projectPath "$PWD" \
  -runTests -testPlatform EditMode \
  -testResults /tmp/p7a_editmode_lamp.xml \
  -logFile /tmp/p7a_editmode_lamp.log
```

### 2.2 PlayMode

PlayMode is run **without** `-nographics`; the screenshot tests need a real
render texture.

```bash
cd "LAST_SIGNAL/UnityProject"
"/Applications/Unity/Hub/Editor/6000.6.7f1/Unity.app/Contents/MacOS/Unity" \
  -batchmode -projectPath "$PWD" \
  -runTests -testPlatform PlayMode \
  -testResults /tmp/p7a_playmode_postfix.xml \
  -logFile /tmp/p7a_playmode_postfix.log
```

### 2.3 Content builder and validator

```bash
cd "LAST_SIGNAL/UnityProject"
"/Applications/Unity/Hub/Editor/6000.6.7f1/Unity.app/Contents/MacOS/Unity" \
  -batchmode -nographics -quit -projectPath "$PWD" \
  -executeMethod LastSignal.EditorTools.Phase7AContentBuilder.BuildAll \
  -logFile /tmp/p7a_contentbuilder_final.log
```

### 2.4 macOS development build

```bash
cd "LAST_SIGNAL"
"/Applications/Unity/Hub/Editor/6000.6.7f1/Unity.app/Contents/MacOS/Unity" \
  -batchmode -nographics -quit -projectPath "$PWD/UnityProject" \
  -executeMethod LastSignal.EditorTools.Phase6Build.BuildMacDevelopment \
  -logFile /tmp/p7a_build_final.log
```

### 2.5 Built-player smoke

```bash
cd "LAST_SIGNAL"
"Builds/Phase6/macOS/LAST SIGNAL.app/Contents/MacOS/LAST SIGNAL" \
  -smokeTest -smokeRes 1920x1080 -screen-fullscreen 0 \
  -logFile "$PWD/_backups/phase7a_b1_smoke_final.log"
```

### 2.6 Phase 6 validation

```bash
cd "LAST_SIGNAL/UnityProject"
"/Applications/Unity/Hub/Editor/6000.6.7f1/Unity.app/Contents/MacOS/Unity" \
  -batchmode -nographics -quit -projectPath "$PWD" \
  -executeMethod LastSignal.EditorTools.Phase6Validation.ValidateAll \
  -logFile /tmp/p7a_phase6validation_postfix.log
```

## 3. B1 EditMode tests

All seven tests are in
`Assets/_Project/Tests/EditMode/Phase7AB1Tests.cs` and passed.

| Test | Requirement | Assertions | Result |
|---|---|---|---|
| `Data_ContentCatalogValidatesAndEveryContentTypeIsAnAsset` | `MIS-32` + `TEC-01` | No validator errors; 10 regions; 6 missions; ≥4 dialogue graphs; ≥1 enemy; ≥1 encounter; 4 frames; every mission and objective is a persisted asset; M1 has 3 primary objectives; M1 auto-starts M2; M3/M6 locked; every frame closes at 64 symbols/384 bits and has a gate | Pass |
| `Data_AuthoredMissionValidatesWithoutACodeChange` | `MIS-32` + `TEC-01` | A new mission and objective authored through the schema validate with no errors | Pass |
| `Save_VersionThreeRoundTripsEveryCampaignAndToolField` | `TEC-04` | Version-3 write/read; every campaign field; tool id/condition/equipped/function | Pass |
| `Save_VersionTwoMigratesToVersionThree` | `TEC-04` | Version-2 file migrates to 3; `migratedFromVersion2`; campaign/tools not null | Pass |
| `Multitool_PryCutScrewAndMetalPlateRefusalAreReal` | `TUL-01` | Pry, cut and screw complete real synthetic targets; condition wear; metal-plate refusal; no wear on refusal; completed-target and wrong-function refusal; broken condition refusal | Pass |
| `Multitool_ConditionBandsAndViewStateAreVisible` | `TUL-01` | View hides when holstered and shows when equipped; condition bands; red/orange tint; use animation and last function | Pass |
| `Multitool_CanonModelAndPrefabExistWithinBudget` | `TUL-01` | FBX exists with a mesh; triangles >0 and ≤2,500; prefab exists with `MultitoolView`; the prefab's `conditionLight` resolves to the `Multitool_ConditionLight` MeshRenderer and is present in `conditionRenderers` | Pass |

## 4. B1 PlayMode test

`Assets/_Project/Tests/PlayMode/Phase7AToolPlayModeTests.cs`:

| Step | Assertion | Result |
|---|---|---|
| Load `Island_Phase6` | Player, inventory, tool, view and camera rig present | Pass |
| Start state | Tool not owned before pickup | Pass |
| Recover | `TryAdd("multitool")` grants ownership; tool equipped; view visible | Pass |
| Pry | Real wreck pry target completes; condition decreases; view plays pry | Pass |
| Cut | Real cable target completes; condition decreases | Pass |
| Screw | Real fastener target completes; condition decreases | Pass |
| Capture | 1600×900 evidence PNG written and non-empty | Pass |

The test isolates slot 3 and deletes the test save before loading the scene.

## 5. Built-player B1 checks

The macOS development-player smoke test was extended from 69 to 97 checks. The
28 new B1 checks are:

| # | Check | Result |
|---:|---|---|
| 1 | Multitool service present | Pass |
| 2 | First-person multitool view present | Pass |
| 3 | Campaign state service present | Pass |
| 4 | Multitool starts as a wreck pickup | Pass |
| 5 | Wreck pry target present | Pass |
| 6 | Wreck cut target present | Pass |
| 7 | Wreck screw target present | Pass |
| 8 | Sheet-metal plate present | Pass |
| 9 | Multitool recovered into the pack | Pass |
| 10 | Multitool acquired and equipped | Pass |
| 11 | First-person model visible | Pass |
| 12 | Pry interaction completes on a real wreck target | Pass |
| 13 | Pry interaction consumes condition | Pass |
| 14 | First-person model plays the pry motion | Pass |
| 15 | Cut interaction completes on a real wreck target | Pass |
| 16 | Cut interaction consumes condition | Pass |
| 17 | Screw interaction completes on a real wreck target | Pass |
| 18 | Screw interaction consumes condition | Pass |
| 19 | Sheet metal refuses the multitool | Pass |
| 20 | Sheet-metal refusal consumes no condition | Pass |
| 21 | Refusal explains that sheet metal cannot be cut | Pass |
| 22 | B1 screenshot written | Pass |
| 23 | Save carries campaign world state | Pass |
| 24 | Save carries the multitool condition | Pass |
| 25 | Multitool restored from the save | Pass |
| 26 | Multitool condition restored from the save (85 → 85) | Pass |
| 27 | Campaign world state restored from the save | Pass |
| 28 | First-person model visible after reload | Pass |

The smoke run also re-executed the existing 69 Phase 6 checks: menu, new game,
island load, survival, map/panels, gathering, crafting, save, settings, menu
reload and Continue. All 69 passed.

## 6. Regression coverage

| Regression area | Check | Result |
|---|---|---|
| EditMode baseline | 63 pre-B1 tests remain green | Pass (63 of the 70) |
| PlayMode baseline | 29 pre-B1 tests remain green | Pass (29 of the 30) |
| Frozen Phase 4 scene | SHA-256 unchanged | Pass |
| Frozen Phase 5 scene | SHA-256 unchanged | Pass |
| Phase 4/5 verdicts | Remain `PARTIALLY COMPLETE` | Pass |
| Phase 6 scene | Exists, distinct from Phase 5, full island | Pass |
| Phase 6 content | 31 items, 3 approved recipes, 12-slot pack, 4-slot belt | Pass |
| Phase 6 save | v3 write/read; campaign/tool blocks | Pass |
| Phase 6 verdict | Remains `PARTIALLY COMPLETE` | Pass |

## 7. Test-environment notes

- Unity: `6000.6.7f1`; URP `17.6.0`; Test Framework `1.8.0`.
- EditMode and validation run headless with `-nographics`.
- PlayMode runs with rendering enabled; `-nographics` produces
  `RenderTexture.Create failed` on the screenshot tests and is not a valid
  PlayMode configuration for this project.
- The built player is a macOS x86_64 development build. Windows, RTX 5050 and
  true-4K are not tested or claimed.
- The built-player smoke test is scripted, not a human playthrough.
- No test was weakened to make B1 pass. The only Phase 6 gate update was the
  intentional schema literal `version 2` → `SaveGameService.CurrentVersion`,
  with two additional campaign/tool block checks.
