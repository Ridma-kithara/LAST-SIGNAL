# LAST SIGNAL — PHASE 7A B2 TEST MATRIX AND RESULTS

| Field | Value |
|---|---|
| Project | LAST SIGNAL |
| Team | NEXUS FORGE |
| Studio | RK VANTAGE GAMES |
| Competition | GAMORA 2026 |
| Document ID | GAMORA-7A-B2-TEST-001 |
| Version | 1.0 |
| Date of record | 4 December 2026 |
| Status | **B2 VERIFICATION EXECUTED — ALL FINAL CHECKS PASSED** |
| Scope | `TEC-02` and `TEC-06`, plus regression of B1 and Phases 4–6 |
| Classification | Internal competition record |

## 1. Environment

| Item | Value |
|---|---|
| Platform | macOS (Darwin), development player |
| Editor | Unity 6000.6.7f1 |
| Build target | `StandaloneOSX`, `x86_64`, development build |
| Rendering for PlayMode | Enabled (no `-nographics`) |
| Test framework | Unity Test Framework / NUnit |
| Evidence root | `Documentation/04_Audit/Evidence/Phase7A/` |

The build is a macOS x86_64 development build only. Windows, RTX 5050, true-4K
and high-end performance are not claimed. No human playthrough was performed.

## 2. Final result matrix

| # | Check | Type | Executed result | Evidence |
|---:|---|---|---:|---|
| 1 | EditMode suite | Executed automated | **79 / 79 passed, 0 failed, 0 skipped** | `PHASE_7A_B2_EDITMODE_TEST_RESULTS.xml` |
| 2 | PlayMode suite, rendering enabled | Executed automated | **30 / 30 passed, 0 failed, 0 skipped** | `PHASE_7A_B2_PLAYMODE_TEST_RESULTS.xml` |
| 3 | Phase 6 validation | Executed automated editor validation | **156 / 156 passed, 0 failed** | `PHASE_7A_B2_PHASE6_VALIDATION_REPORT.txt` |
| 4 | macOS development build | Executed build | **Succeeded; 0 errors, 1 audited warning** | `PHASE_7A_B2_MACOS_BUILD_REPORT.json`; `PHASE_7A_B2_MACOS_BUILD_WARNINGS.txt` |
| 5 | Built-player smoke | Executed automated player harness | **97 / 97 passed, 0 failed, exit 0** | `PHASE_7A_B2_BUILT_PLAYER_SMOKE.log` |
| 6 | Scene missing-script scan | Executed editor diagnostic | **0 missing in all five scenes** | `PHASE_7A_B2_DIAGNOSTICS.txt` |
| 7 | Deep multitool-target diagnostic | Executed editor diagnostic | **4 / 4 targets valid; 5 live and 5 serialized components each** | `PHASE_7A_B2_DEEP_DIAGNOSTICS.txt` |
| 8 | Scene repair content diff | Executed editor diagnostic | **PASS** — 116,333 non-target objects digest-identical | `PHASE_7A_B2_SCENE_REPAIR_DIFF.txt` |
| 9 | Protected-source hash/GUID verification | Static verification | **PASS** — no unauthorized change | `PHASE_7A_B2_PROTECTED_SOURCE_VERIFICATION.txt` |

## 3. EditMode detail

| Field | Value |
|---|---|
| Result XML | `PHASE_7A_B2_EDITMODE_TEST_RESULTS.xml` |
| Total | 79 |
| Passed | 79 |
| Failed | 0 |
| Inconclusive | 0 |
| Skipped | 0 |
| Start (UTC) | 2026-12-04 04:01:49Z |
| End (UTC) | 2026-12-04 04:01:50Z |
| Duration | 0.529 s |
| XML SHA-256 | `bafe665cea2220cdbd8eb6ad19b19ded750f75f1901bf30872bf0b02d4a2f2c4` |

B2 added nine EditMode tests:

| Test class | Tests | Coverage |
|---|---:|---|
| `Phase7AB2EventBusTests` | 5 | Typed delivery; unsubscribe/dispose; handler failure isolation; inventory publication; inventory→mission cross-system path |
| `Phase7AB2FolderAuditTests` | 4 | §L.1.1 tree; script placement; assembly references; content/prefab/scene placement |

The B1 EditMode suite was 70/70. B2 added nine tests; none was removed or
weakened.

## 4. PlayMode detail

| Field | Value |
|---|---|
| Result XML | `PHASE_7A_B2_PLAYMODE_TEST_RESULTS.xml` |
| Total | 30 |
| Passed | 30 |
| Failed | 0 |
| Inconclusive | 0 |
| Skipped | 0 |
| Start (UTC) | 2026-12-04 04:02:19Z |
| End (UTC) | 2026-12-04 04:05:17Z |
| Duration | 177.510 s |
| Rendering | Enabled |
| XML SHA-256 | `be48688cc9cbd5a2db1e09ef4394bbd92e34f48e70d66fdba0eb49a508ca4a7c` |

The B1 multitool PlayMode test
`Multitool_EquipsShowsModelAndPriesARealTarget` passed with the B2 capture:
`PHASE_7A_B2_MULTITOOL_INTERACTION.png`.

The first B2 PlayMode run produced **25/30** because four multitool target leaf
objects lost their `MultitoolTarget` script binding after the folder/assembly
migration. That result is preserved, not hidden:

- `PHASE_7A_B2_PLAYMODE_TEST_RESULTS_25of30_PRE_REPAIR.xml`
- `PHASE_7A_B2_PLAYMODE_TEST_PRE_REPAIR.log`

The four targets were repaired, the scene was content-diffed, and the final run
passed 30/30. The 25/30 result is **superseded**, not a final result.

## 5. Phase 6 validation detail

| Field | Value |
|---|---|
| Report | `PHASE_7A_B2_PHASE6_VALIDATION_REPORT.txt` |
| Generated (UTC) | 2026-12-04 04:09:22Z |
| Checks | 156 |
| Passed | 156 |
| Failed | 0 |
| Result line | `RESULT: PHASE 6 VALIDATION PASSED` |
| Report SHA-256 | `669420639874bb08691c063483a407a39d92168fe5ae57b03623746848ca9b36` |

The report was regenerated after the TEC-06 path changes. The original
pre-B2 report is preserved at its B1 hash
`ed9b001f22d87067245feca9ee1d1104322cb127e78f9cb7abfd1489ac843dd7`.

## 6. Build detail

| Field | Value |
|---|---|
| Report | `PHASE_7A_B2_MACOS_BUILD_REPORT.json` |
| Target | `StandaloneOSX` |
| Architecture | `x86_64` |
| Development | Yes |
| Result | `Succeeded` |
| Errors | 0 |
| Warnings | 1 |
| Build time | 62.81 s |
| Output | `Builds/Phase6/macOS/LAST SIGNAL.app` |
| Scene SHA-256 | `e03b6160af6dea2acc64833a4a6e2a64a67a0a0d0f7b1517dff43a4519ca9b9c` |
| Report SHA-256 | `14a31467886fcf7544f287f44a86bc7470643c48fa9a6bb28eb6dc70ac9ef50e` |

The single warning is audited and accepted:

> Intel (x86_64) architecture support for macOS is deprecated and will be
> removed in a future version of Unity.

No error is present. The build is development-only; it is not a release,
Windows, RTX or 4K claim.

## 7. Built-player smoke detail

| Field | Value |
|---|---|
| Log | `PHASE_7A_B2_BUILT_PLAYER_SMOKE.log` |
| Checks passed | 97 |
| Checks failed | 0 |
| Exit | `COMPLETE failures=0 exit=0` |
| Log SHA-256 | `a6c8e18a6cf83bd594b0f65af4ab6a3cd4286285b55e64c801f229a5f86da14d` |

The smoke covers the menu, scene load, interaction, save/reload, campaign state,
tool condition, settings and UI paths. It is scripted, not a human playthrough.

## 8. Scene repair verification

| Check | Result |
|---|---|
| Missing scripts, all five scenes | 0 |
| Deep target validation | 4/4 targets; 5 live + 5 serialized components each |
| Non-target object digest | 116,333 objects identical before/after |
| Target transforms/meshes/materials/colliders | Matched before/after |
| Only target script references changed | Confirmed |
| Scene GUID | `08c812a5cdea347e881733bd12a5e396` preserved |
| Scene hash | `d32feab5…632d2` → `e03b6160…b9c9c` |

## 9. Test-integrity statement

| Rule | State |
|---|---|
| Tests removed to obtain a pass | None |
| Assertions weakened | None |
| New B2 tests | 9 (5 event bus + 4 folder audit) |
| Path-only test edits | 3 EditMode files (`Phase5AssetTests`, `Phase6SystemsTests`, `Phase7AB1Tests`) |
| Evidence-path-only edit | 1 PlayMode file (`Phase7AToolPlayModeTests`) |
| Intermediate failures preserved | 25/30 pre-repair XML and log retained |
| Final result reported only from executed XML/log | Yes |

## 10. Not tested / not claimed

| Item | State |
|---|---|
| Windows build or player | Not tested |
| RTX 5050 GPU behaviour | Not tested |
| True-4K resolution/performance | Not tested |
| High-end performance profiling | Not tested |
| Human playthrough, fun, readability, balance | Not performed |
| B3, B4, B5, B6, B7 | Not started |
| Phase 7B/7C/8A/8B/8C/9/10 | Not started |
| Organiser clarification O-05 | Absent; S-04 remains binding |
| `GOV-09` official asset closure | Blocked; official set 3/4 |

No untested item is reported as passed.
