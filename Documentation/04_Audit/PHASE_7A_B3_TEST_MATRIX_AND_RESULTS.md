# LAST SIGNAL — PHASE 7A B3 TEST MATRIX AND RESULTS

| Field | Value |
|---|---|
| Project | LAST SIGNAL |
| Team | NEXUS FORGE |
| Studio | RK VANTAGE GAMES |
| Competition | GAMORA 2026 |
| Document ID | GAMORA-7A-B3-TEST-001 |
| Version | 1.0 |
| Date of record | 4 December 2026 |
| Status | **B3 VERIFICATION EXECUTED — ALL FINAL CHECKS PASSED** |
| Scope | `GOV-08`, `TUL-13`, `TUL-14`, `TUL-15`, `TUL-06`, plus B1/B2 and Phase 6 regression |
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
| 1 | EditMode suite | Executed automated | **86 / 86 passed, 0 failed, 0 skipped** | `PHASE_7A_B3_EDITMODE_TEST_RESULTS.xml` |
| 2 | PlayMode suite, rendering enabled | Executed automated | **33 / 33 passed, 0 failed, 0 skipped** | `PHASE_7A_B3_PLAYMODE_TEST_RESULTS.xml` |
| 3 | Focused B3 PlayMode | Executed automated | **3 / 3 passed, 0 failed** | `PHASE_7A_B3_FOCUSED_PLAYMODE_RESULTS.xml` |
| 4 | Phase 6 validation | Executed automated editor validation | **167 / 167 passed, 0 failed** | `PHASE_7A_B3_PHASE6_VALIDATION_REPORT.txt` |
| 5 | macOS development build | Executed build | **Succeeded; 0 errors, 1 audited warning** | `PHASE_7A_B3_BUILD_REPORT.json`; `PHASE_7A_B3_BUILD_WARNINGS.txt` |
| 6 | Built-player smoke | Executed automated player harness | **117 / 117 passed, 0 failed, exit 0** | `PHASE_7A_B3_BUILT_PLAYER_SMOKE.log` |
| 7 | B3 scene audit | Executed read-only editor audit | **PASS** — official objects, prompts, trigger and hooks present | `PHASE_7A_B3_SCENE_AUDIT.txt` |
| 8 | B3 wiring log | Executed editor wiring | **RESULT: PASS** | `PHASE_7A_B3_WIRING.txt` |
| 9 | Protected-source and dataset check | Static verification | **PASS** — dataset v1.2 unchanged; protected hashes unchanged | `PHASE_7A_B3_DATASET_AND_PROTECTED_SOURCE_RECORD.md` |
| 10 | B4/B5 prerequisite assessment | Static assessment only | **B4 and B5 remain closed** | `PHASE_7A_B4_B5_PREREQUISITE_ASSESSMENT.md` |

## 3. EditMode detail

| Field | Value |
|---|---|
| Result XML | `PHASE_7A_B3_EDITMODE_TEST_RESULTS.xml` |
| Total | 86 |
| Passed | 86 |
| Failed | 0 |
| Inconclusive | 0 |
| Skipped | 0 |
| Start (UTC) | 2026-12-04 06:15:36Z |
| End (UTC) | 2026-12-04 06:15:37Z |
| Duration | 0.678 s |
| XML SHA-256 | `ed4cab9d01aaa8781a881b168a8deb2a1d776cad3e4887b4119575aac77558f6` |
| Log SHA-256 | `44bac10f261314aaa3ffb59af4908824be2eabc1137979caa0d3938194b723a2` |

B3 adds seven EditMode tests:

| Test | Coverage |
|---|---|
| `Content_SpliceKitIsAnAuthoredConsumableToolItem` | Item category, stack, weight, belt eligibility and droppability |
| `Crate_SearchGrantsTheWholeHaulSetsTheFlagAndRefusesASecondSearch` | Whole haul, campaign flag, prompt and one-shot behaviour |
| `Crate_FullPackIsRefusedWithoutMarkingTheCrateSearched` | Full-pack refusal before any grant |
| `Cable_SplicePaysTheKitAndConditionCostOnlyOnce` | Kit consumption, condition cost, flag and second-splice refusal |
| `Cable_MissingKitOrBrokenToolRefusesWithoutPayingAnyCost` | Missing-kit and broken-tool refusals |
| `Bridge_WeightLimitAllowsALightLoadAndRefusesAnOverweightOne` | 35 kg limit, crossing count and refusal count |
| `Flags_SurviveACampaignSnapshotRoundTrip` | All three B3 flag families survive a campaign snapshot round-trip |

The B2 EditMode suite was 79/79. B3 adds seven tests; none was removed or
weakened. `Phase6SystemsTests` also gains one `splice_kit` category assertion
inside an existing test.

## 4. PlayMode detail

| Field | Value |
|---|---|
| Result XML | `PHASE_7A_B3_PLAYMODE_TEST_RESULTS.xml` |
| Total | 33 |
| Passed | 33 |
| Failed | 0 |
| Inconclusive | 0 |
| Skipped | 0 |
| Start (UTC) | 2026-12-04 06:09:03Z |
| End (UTC) | 2026-12-04 06:12:34Z |
| Duration | 210.854 s |
| Rendering | Enabled |
| XML SHA-256 | `0f28a3438fa6bceacf790c6ecf41ebed55b6851ccea784a31bba04972b978b31` |
| Log SHA-256 | `8af8b45fd756d9b743e60d6f767b9f8e0aa40ae7bd7ae243b7219fc95f31f2ec` |

B3 adds three PlayMode tests:

| Test | Coverage |
|---|---|
| `Scene_OfficialAssetsCarryRealB3Behaviours` | Official crate, three cables, bridge, trigger, pickups and catalogue in the real scene |
| `CrateCableAndBridge_StateSurvivesSaveAndReload` | Crate, cable, bridge and multitool condition survive the Phase 6 save |
| `Bridge_PhysicalCrossingSetsTheCrossedFlag` | A deterministic walk over the physical deck sets the crossing flag |

The existing Phase 6 crate/cable/bridge tests also pass in the same run:
`BridgeCanBeCrossedWithoutFalling`, `CableAndCratePromptsAreReachable`,
`CrateCanBeLiftedCarriedAndStacked` and `PlayerCanStepOntoACrateAndJump`.

The focused B3 run is preserved separately:

| Field | Value |
|---|---|
| Result XML | `PHASE_7A_B3_FOCUSED_PLAYMODE_RESULTS.xml` |
| Total / passed | 3 / 3 |
| Start / end (UTC) | 2026-12-04 06:08:04Z / 06:08:38Z |
| Duration | 33.875 s |
| XML SHA-256 | `8a37b85a8e95f619176d7d0fcd49abc06abad183510a215326861bfbf648c6bb` |
| Log SHA-256 | `e27f7bbad94a62559b26606411d17c36a497c5d0b4a06f25bb6fbe666f533b4a` |

## 5. Phase 6 validation detail

| Field | Value |
|---|---|
| Report | `PHASE_7A_B3_PHASE6_VALIDATION_REPORT.txt` |
| Generated (UTC) | 2026-12-04 06:15:55Z |
| Checks | 167 |
| Passed | 167 |
| Failed | 0 |
| Result line | `RESULT: PHASE 6 VALIDATION PASSED` |
| Report SHA-256 | `a8db5d3c18da5b1b5340c8c40bef49e4667d296a4f5efb07d1eb19d37a320ae7` |
| Log SHA-256 | `6176c8524e0f0daa6d324ebc75afb52e52ade37b53db7333de8aeb571e4855c6` |

B3 adds eleven validation checks:

| Check |
|---|
| Splice kit exists as a belt-eligible consumable tool item |
| Two authored splice-kit pickups support cable repair |
| Official wooden crate placed in the playable scene |
| Official crate carries `SearchableCrate` |
| Official crate has no event-only placeholder prompt |
| All three official cable instances carry `SpliceableCable` (3/3) |
| Official bridge placed in the playable scene |
| Official bridge carries `BridgeTraversal` |
| Official bridge has a deck crossing trigger |
| Official bridge declares a positive load limit |
| At least eight distinct pickup item types are authored (9) |

Three existing count/wording lines were updated because B3 adds one item and two
pickups: catalogue 31 → 32 items, pickups 8 → 10, and “unique catalog item” →
“known catalog item” (two pickups intentionally share `splice_kit`).

## 6. Build detail

| Field | Value |
|---|---|
| Report | `PHASE_7A_B3_BUILD_REPORT.json` |
| Target | `StandaloneOSX` |
| Architecture | `x86_64` |
| Development | Yes |
| Result | `Succeeded` |
| Errors | 0 |
| Warnings | 1 |
| Build time | 62.81 s |
| Output size | 735,828,244 bytes |
| Output | `Builds/Phase6/macOS/LAST SIGNAL.app` |
| Scene SHA-256 | `30cde905df7d0feab2985acd852c4c52e95043f4ec93dad7fd90e6b694397d0f` |
| Report SHA-256 | `2d128ddc44e755cf7ae2a3f5dfa54bf1bdfb7234be94d90a81f545facd1ff039` |
| Warnings SHA-256 | `221385389a2f8271b42b46fdb74282d0833861a90547447d85185fc9225194ab` |
| Build log SHA-256 | `14c05a307e09c4da623466c3226aa2bd6ff86cf2d5e9993849dc2f31db940e6c` |

The single warning is audited and accepted:

> Intel (x86_64) architecture support for macOS is deprecated and will be
> removed in a future version of Unity.

No error is present. The build is development-only; it is not a release,
Windows, RTX or 4K claim.

## 7. Built-player smoke detail

| Field | Value |
|---|---|
| Log | `PHASE_7A_B3_BUILT_PLAYER_SMOKE.log` |
| Checks passed | 117 |
| Checks failed | 0 |
| Exit | `COMPLETE failures=0 exit=0` |
| Log SHA-256 | `b488bdf2d5520dd57b098507abf8ed5ba39139a1f546f07ab3aadbb3467467a0` |

B3-specific built-player checks that passed:

| Check |
|---|
| Crate search flag written in the built player |
| Crate delivered a splice kit in the built player |
| Official cable has `SpliceableCable` |
| Official cable spliced in the built player |
| Cable repair consumed one splice kit |
| Cable repair consumed multitool condition |
| Cable splice flag written in the built player |
| Official bridge has `BridgeTraversal` |
| Bridge weight test allowed the carried load |
| Bridge cross flag written in the built player |
| Save carries the B3 crate, cable and bridge state |
| B3 crate, cable and bridge state restored from the save |
| Spliced cable restored from the save |
| Screenshots `phase7a_b3_crate`, `phase7a_b3_cable`, `phase7a_b3_bridge` |

### 7.1 Smoke iterations and harness corrections

Three built-player smoke iterations were required. The first two exposed
evidence-harness defects, not runtime defects:

| Iteration | Result | Cause | Correction |
|---:|---|---|---|
| 1 | 1 failure: pack contents restored | Compared the reloaded bandage count to the pre-B3 count; the crate intentionally adds a bandage | Compare to the count captured at save time |
| 2 | 4 failures: cable flag, save state, restored state, spliced cable | `FindAnyObjectByType<SpliceableCable>()` could select an unspliced relay cable | Target `OFFICIAL_Cable_Camp` explicitly in both the interaction and restore checks |
| 3 | **117 / 117 passed, exit 0** | — | Final authoritative run |

The intermediate smoke logs were overwritten by the reruns. Only the final log
is retained. The failure history is recorded here; the final result is the only
result reported as passed.

### 7.2 Performance note

The final smoke reports `PERF resolution=1920x1080 frames=168 avgFps=33.6
avgMs=29.79 vsync=0 p95Ms=31.99 worstMs=32.11 gpu=AMD Radeon Pro 5500M
vram=8176MB tier=150`. This is a scripted development-player observation, not a
release or high-end performance claim.

## 8. Scene audit and wiring

| Check | Result |
|---|---|
| Official crate connected to the official wrapper | Yes |
| Official cable instances connected to the official wrapper | 3 / 3 |
| Official bridge connected to the official wrapper | Yes |
| Event-only `SimpleInteractable` removed from crate and cables | Yes |
| `SearchableCrate`, `SpliceableCable`, `BridgeTraversal` present | Yes |
| Splice-kit item present in the catalogue | Yes |
| Two splice-kit pickups present | Yes |
| Bridge deck MeshCollider intact | Yes |
| Bridge trigger spans the deck | Yes |

The read-only audit was regenerated after wiring. The earlier pre-B3 audit
output was overwritten; the pre-B3 state is documented by the B2 dataset
evidence and the B3 wiring log. See the rollback record for the exact pre-B3
byte gap.

## 9. Test-integrity statement

| Rule | State |
|---|---|
| Tests removed to obtain a pass | None |
| Assertions weakened | None |
| New B3 EditMode tests | 7 |
| New B3 PlayMode tests | 3 |
| New Phase 6 validation checks | 11 |
| Existing count/wording lines updated | 3 |
| Existing `Phase6SystemsTests` assertion added | 1 |
| Smoke-harness corrections | 3 targeted checks; no runtime change |
| Intermediate smoke failures preserved | No — logs overwritten; history recorded here |
| Final result reported only from executed XML/log | Yes |

## 10. Not tested / not claimed

| Item | State |
|---|---|
| Windows build or player | Not tested |
| RTX 5050 GPU behaviour | Not tested |
| True-4K resolution/performance | Not tested |
| High-end performance profiling | Not tested |
| Human playthrough, fun, readability, balance | Not performed |
| B4, B5, B6, B7 | Not started |
| Phase 7B/7C/8A/8B/8C/9/10 | Not started |
| Organiser clarification O-05 | Absent; S-04 remains binding |
| `GOV-09` official asset closure | Blocked; official set 3/4 |
| Dataset reissue for B3 rows | Not authorized; not performed |

No untested item is reported as passed.
