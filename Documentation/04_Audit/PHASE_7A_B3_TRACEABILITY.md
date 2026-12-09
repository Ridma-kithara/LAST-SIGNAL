# LAST SIGNAL — PHASE 7A B3 TRACEABILITY

| Field | Value |
|---|---|
| Project | LAST SIGNAL |
| Team | NEXUS FORGE |
| Studio | RK VANTAGE GAMES |
| Competition | GAMORA 2026 |
| Document ID | GAMORA-7A-B3-TRACE-001 |
| Version | 1.0 |
| Date of record | 4 December 2026 |
| Status | **B3 TRACEABILITY COMPLETE — DATASET STATUS UNCHANGED** |
| Scope | `GOV-08`, `TUL-13`, `TUL-14`, `TUL-15`, `TUL-06` |
| Classification | Internal competition record |

## 1. Requirement-to-evidence map

| Row | Acceptance criterion | Implementation | Executed evidence | Proposed status |
|---|---|---|---|---|
| `GOV-08` | Each official prefab is placed in at least one playable scene, exercised by an interaction or mission, and captured in the built player. | Official crate, three cable instances and bridge are connected instances in `Island_Phase6`; `SearchableCrate`, `SpliceableCable` and `BridgeTraversal` exercise them. | `PHASE_7A_B3_SCENE_AUDIT.txt`; `PHASE_7A_B3_BUILT_PLAYER_SMOKE.log`; `PHASE_7A_B3_CRATE.png`; `PHASE_7A_B3_CABLE.png`; `PHASE_7A_B3_BRIDGE.png` | `VERIFIED_COMPLETE` (proposed) |
| `TUL-13` | Crate is placed, searchable and save-aware in a playable scene. | `SearchableCrate` on `OFFICIAL_Crate_Camp`; whole-haul loot; `b3.crate.camp.searched`; full-pack refusal; one-shot. | `Phase7AB3Tests` crate tests; `Phase7AB3PlayModeTests.Scene_OfficialAssetsCarryRealB3Behaviours`; save/reload test; built-player crate checks | `VERIFIED_COMPLETE` (proposed) |
| `TUL-14` | Cable is placed, spliced and save-aware in a playable scene. | `SpliceableCable` on camp and relay cables; kit consumption; 6/8 condition cost; persistent splice flags. | `Phase7AB3Tests` cable tests; PlayMode scene/save tests; built-player cable checks | `VERIFIED_COMPLETE` (proposed) |
| `TUL-15` | Bridge is placed, traversable and weight-tested in a playable scene. | `BridgeTraversal` on the `B3_BridgeTrigger` child; 35 kg limit; physical deck; persistent crossed flag. | `Phase7AB3Tests` bridge test; PlayMode physical-crossing and save tests; built-player bridge checks | `VERIFIED_COMPLETE` (proposed) |
| `TUL-06` | Splice kit repairs cables with a consumable and condition cost. | `splice_kit` authored item; two pickups; crate loot; consumed by `SpliceableCable`; multitool condition cost. | `Phase7AB3Tests` content and cable tests; `Phase6Validation` item/pickup checks; built-player kit consumption checks | `VERIFIED_COMPLETE` (proposed) |

The proposal is not applied. The authoritative dataset remains v1.2; see
`PHASE_7A_B3_DATASET_STATUS_CHANGE_PROPOSAL.md`.

## 2. Dependency closure

| Row | Declared dependency | State at B3 | Closure |
|---|---|---|---|
| `GOV-08` | `GOV-11` | Register v1.1 published under D10; dataset row not reissued under D14 | **Satisfied at publication level**; the dataset dependency row remains `REQUIRES_OWNER_APPROVAL` until a separate reissue |
| `TUL-13` | `GOV-08` | Implemented in the same B3 batch | Closed within B3 |
| `TUL-14` | `GOV-08` | Implemented in the same B3 batch | Closed within B3 |
| `TUL-15` | `GOV-08` | Implemented in the same B3 batch | Closed within B3 |
| `TUL-06` | `TUL-14` | Implemented in the same B3 batch | Closed within B3 |

`GOV-11` is also eligible for reissue on the publication evidence, but it is
proposed separately. If the owner reissues only the five B3 rows, `GOV-08` would
be authoritative `VERIFIED_COMPLETE` while its dependency row remains
`REQUIRES_OWNER_APPROVAL`; that is why the proposal recommends deciding the
publication rows in the same owner review.

## 3. Implementation-to-source map

| Element | Source |
|---|---|
| Crate behaviour | `UnityProject/Assets/_Project/Scripts/Gameplay/SearchableCrate.cs` |
| Cable behaviour | `UnityProject/Assets/_Project/Scripts/Gameplay/SpliceableCable.cs` |
| Bridge behaviour | `UnityProject/Assets/_Project/Scripts/Gameplay/BridgeTraversal.cs` |
| Scene wiring | `UnityProject/Assets/_Project/Scripts/Editor/Phase7AB3Wiring.cs` |
| Scene audit | `UnityProject/Assets/_Project/Scripts/Editor/Phase7AB3SceneAudit.cs` |
| Splice-kit item | `UnityProject/Assets/_Project/Scripts/Data/Phase6Content.cs` |
| Content catalogue | `UnityProject/Assets/_Project/Data/Items/Phase6ContentCatalog.asset` |
| Builder hook | `UnityProject/Assets/_Project/Scripts/Editor/Phase6IslandBuilder.cs` |
| Validation | `UnityProject/Assets/_Project/Scripts/Editor/Phase6Validation.cs` |
| Interaction feedback | `UnityProject/Assets/_Project/Scripts/Gameplay/PlayerInteractionBridge.cs` |
| Built-player harness | `UnityProject/Assets/_Project/Scripts/UI/PlayerSmokeTest.cs` |
| EditMode tests | `UnityProject/Assets/Tests/EditMode/Phase7AB3Tests.cs` |
| PlayMode tests | `UnityProject/Assets/Tests/PlayMode/Phase7AB3PlayModeTests.cs` |
| Scene | `UnityProject/Assets/_Project/Scenes/Island_Phase6.unity` |

## 4. Test-to-acceptance map

| Acceptance claim | EditMode | PlayMode | Phase 6 validation | Built-player smoke |
|---|---|---|---|---|
| Crate placed | — | `Scene_OfficialAssetsCarryRealB3Behaviours` | Crate placed | Crate checks |
| Crate searchable | `Crate_SearchGrantsTheWholeHaul...` | Scene + save test | Crate component | Search flag + kit delivered |
| Crate save-aware | `Flags_SurviveACampaignSnapshotRoundTrip` | `CrateCableAndBridge_StateSurvivesSaveAndReload` | Campaign state block | Save + restore checks |
| Cable placed | — | `Scene_OfficialAssetsCarryRealB3Behaviours` | 3/3 cables | Official cable checks |
| Cable spliced | `Cable_SplicePaysTheKit...` | Scene + save test | Cable component | Splice + kit + condition checks |
| Cable save-aware | `Flags_SurviveACampaignSnapshotRoundTrip` | `CrateCableAndBridge_StateSurvivesSaveAndReload` | Campaign state block | Save + restore checks |
| Bridge placed | — | `Scene_OfficialAssetsCarryRealB3Behaviours` | Bridge placed | Official bridge checks |
| Bridge traversable | `Bridge_WeightLimitAllows...` | `Bridge_PhysicalCrossingSetsTheCrossedFlag` | Trigger + traversal | Weight test + cross flag |
| Bridge weight-tested | `Bridge_WeightLimitAllows...` | Physical crossing test | Positive load limit | Weight test |
| Splice kit consumable | `Content_SpliceKitIs...`; `Cable_SplicePaysTheKit...` | Scene + save test | Item + pickups | Kit delivered + consumed |
| No second cost | `Cable_SplicePaysTheKit...` | — | — | — |
| Refusal without cost | `Cable_MissingKitOrBrokenTool...` | — | — | — |

## 5. Evidence hashes

| Artifact | SHA-256 |
|---|---|
| `PHASE_7A_B3_EDITMODE_TEST_RESULTS.xml` | `ed4cab9d01aaa8781a881b168a8deb2a1d776cad3e4887b4119575aac77558f6` |
| `PHASE_7A_B3_PLAYMODE_TEST_RESULTS.xml` | `0f28a3438fa6bceacf790c6ecf41ebed55b6851ccea784a31bba04972b978b31` |
| `PHASE_7A_B3_FOCUSED_PLAYMODE_RESULTS.xml` | `8a37b85a8e95f619176d7d0fcd49abc06abad183510a215326861bfbf648c6bb` |
| `PHASE_7A_B3_PHASE6_VALIDATION_REPORT.txt` | `a8db5d3c18da5b1b5340c8c40bef49e4667d296a4f5efb07d1eb19d37a320ae7` |
| `PHASE_7A_B3_BUILD_REPORT.json` | `2d128ddc44e755cf7ae2a3f5dfa54bf1bdfb7234be94d90a81f545facd1ff039` |
| `PHASE_7A_B3_BUILT_PLAYER_SMOKE.log` | `b488bdf2d5520dd57b098507abf8ed5ba39139a1f546f07ab3aadbb3467467a0` |
| `PHASE_7A_B3_SCENE_AUDIT.txt` | `32f305a6b9805b92684c7717f4fe147def807e06570911bffbd9469301ea6e8f` |
| `PHASE_7A_B3_WIRING.txt` | `640ef51d34fa073729fa1c8b4bf5459f272ef4b4f12aa51f64176137c625521d` |
| `PHASE_7A_B3_CRATE.png` | `d2528e1d961cb0354cd00834d6ffe7d57a2d2423f6a8393417c0b9bbce1ec2e9` |
| `PHASE_7A_B3_CABLE.png` | `57cc573322ee43b2cdb009e672036d778bf137c9c96c0db6072902d6b8a9237e` |
| `PHASE_7A_B3_BRIDGE.png` | `707489362575237bbaec83a3fe232ad5041439565b5166c71ef9633f640d812d` |
| Scene | `30cde905df7d0feab2985acd852c4c52e95043f4ec93dad7fd90e6b694397d0f` |
| Content catalogue | `4ce2220f64a21d2177c8d9f9d93d02eeeb5029b50cbd2b6bad918161715e821e` |

## 6. Status disposition

| Item | State |
|---|---|
| B3 implementation | **Verified** |
| B3 authoritative dataset status | **Unchanged** — five rows remain `PARTIALLY_IMPLEMENTED` |
| Proposed reissue | Recorded, not applied |
| Phase 7A progress | **6/45** authoritative; proposed five-row reissue would make 11/45 |
| B4/B5 | Closed; assessment only |
| B6 | Deferred |
| B7 | Not complete; prior “closed” label is an audit inconsistency (D13) |

No further implementation or dataset change is authorized by this record.
