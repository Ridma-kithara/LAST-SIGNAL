# LAST SIGNAL — PHASE 7A B2 TRACEABILITY

| Field | Value |
|---|---|
| Project | LAST SIGNAL |
| Team | NEXUS FORGE |
| Studio | RK VANTAGE GAMES |
| Competition | GAMORA 2026 |
| Document ID | GAMORA-7A-B2-TRACE-001 |
| Version | 1.0 |
| Date of record | 4 December 2026 |
| Scope | `TEC-02` and `TEC-06` only |
| Authority | D3, 3 December 2026 |
| Classification | Internal competition record |

## 1. Requirement-to-code-to-test-to-evidence

### 1.1 `TEC-02` — a single typed event bus decouples systems

| Link | Reference |
|---|---|
| Requirement | A single typed event bus decouples systems. |
| Acceptance criterion | A typed event bus carries cross-system events with tests. |
| Dependency | `TEC-01` — authoritative `VERIFIED_COMPLETE` in dataset v1.1 |
| Implementation | `Scripts/Core/GameEventBus.cs`; `Scripts/Core/GameEvents.cs` (27 payloads) |
| Producer migration | `PlayerInventory.cs`, `MissionService.cs`, `PlayerSurvival.cs`, `MultitoolService.cs`, `CraftingStation.cs`, `CraftingAndStorage.cs`, `SettingsService.cs`, `GameNotifications.cs` |
| Consumer migration | `MissionService.cs`, `MultitoolService.cs`, `Phase6UI.cs` |
| Lifecycle hardening | `MissionService.EnsureSubscribed()` / `OnDisable` unsubscribe |
| EditMode tests | `Phase7AB2EventBusTests.EventBus_DeliversOnlyTheMatchingTypedPayload`; `EventBus_UnsubscribeAndDisposeStopDelivery`; `EventBus_OneFailingHandlerDoesNotBlockTheRest`; `EventBus_InventoryAddPublishesTypedCrossSystemEvent`; `EventBus_InventoryEventDrivesMissionObjectiveWithoutDirectReference` |
| Evidence | `PHASE_7A_B2_EDITMODE_TEST_RESULTS.xml` (5/5 B2 event tests passed; 79/79 full suite) |
| Status before B2 | `PARTIALLY_IMPLEMENTED` — ad hoc C# events and direct references |
| Status after B2 implementation | `PARTIALLY_IMPLEMENTED` — implementation verified; reissue not authorized |
| Status after owner reissue (if D8 approved) | `VERIFIED_COMPLETE` |

**Cross-system proof:** `EventBus_InventoryEventDrivesMissionObjectiveWithoutDirectReference`
creates a real `PlayerInventory` and a real `MissionService`, starts M1, adds
`multitool`, and asserts that the mission completes the `recover_multitool`
objective solely through `ItemAddedEvent`. The test also asserts that
`MissionService` registered exactly one `ItemAddedEvent` handler.

### 1.2 `TEC-06` — folder structure matches §L.1.1

| Link | Reference |
|---|---|
| Requirement | Folder structure matches §L.1.1. |
| Acceptance criterion | Folder tree and assembly boundaries match §L.1.1. |
| Dependency | `TEC-01` — authoritative `VERIFIED_COMPLETE` in dataset v1.1 |
| Implementation | `Assets/_Project` tree; six runtime `.asmdef` files plus `NexusForge.Editor`; split EditMode/PlayMode test assemblies |
| Folder audit tests | `Phase7AB2FolderAuditTests.FolderAudit_RequiredTreeExistsAndLegacyRootsAreGone`; `FolderAudit_AllRuntimeScriptsLiveInTheirAssemblyFolder`; `FolderAudit_AssemblyDefinitionsMatchTheBoundaryTable`; `FolderAudit_ContentTypesLiveInTheirTargetDataFolders` |
| Evidence | `PHASE_7A_B2_EDITMODE_TEST_RESULTS.xml` (4/4 folder tests passed; 79/79 full suite); `PHASE_7A_B2_DIAGNOSTICS.txt`; `PHASE_7A_B2_SCENE_REPAIR_DIFF.txt` |
| Status before B2 | `PARTIALLY_IMPLEMENTED` — slice subset; legacy `Assets/Scenes`, `Assets/Editor`, `Assets/Settings` and `_Project/Data/Phase*` roots |
| Status after B2 implementation | `PARTIALLY_IMPLEMENTED` — implementation verified; reissue not authorized |
| Status after owner reissue (if D8 approved) | `VERIFIED_COMPLETE` |

**Boundary proof:** the audit reads the actual `.asmdef` JSON and asserts both
required references and forbidden references. It also asserts that every
runtime script lives under one of the seven §L.1.1 script folders, every prefab
lives under one of the five §L.1.1 prefab roots, every content type lives in its
target data folder, and every enabled build scene lives under
`Assets/_Project/Scenes/`.

## 2. Dependency closure

| Row | Dependency | Status at B2 start | Closure |
|---|---|---|---|
| `TEC-02` | `TEC-01` | `VERIFIED_COMPLETE` (authoritative) | Closed |
| `TEC-06` | `TEC-01` | `VERIFIED_COMPLETE` (authoritative) | Closed |

`TEC-02` and `TEC-06` do not depend on each other. They were batched together
because both are technical-architecture rows and both depend on the closed B1
data/schema foundation.

## 3. Preserved-artifact traceability

| Artifact | Before B2 | After B2 | Result |
|---|---|---|---|
| `Island_Phase6.unity` | `d32feab5…632d2` | `e03b6160…b9c9c` | Authorized repair; non-target content hash-identical |
| `Island_Phase6.unity` GUID | `08c812a5cdea347e881733bd12a5e396` | Same | Preserved |
| `MainMenu.unity`, `Island_Phase4.unity`, `Island_Phase5.unity`, `AssetVerification.unity` | Four scene hashes | Same four hashes | Preserved; moved to `_Project/Scenes` with GUIDs preserved |
| 64 prefabs | 64 files | 64 files | 64/64 GUIDs preserved; 60 moved byte-identically; 0 content changes |
| 55 B1 data/catalogue/prefab manifest entries | Manifest hashes | Same hashes at new paths | Preserved |
| 62 runtime scripts | Old `Scripts/Phase*` paths | New §L.1.1 folders | GUIDs and `.meta` content preserved |
| 22 editor scripts | `Assets/Editor` | `Scripts/Editor` | GUIDs and `.meta` content preserved |
| `EditorBuildSettings.asset` | `Assets/Scenes/*` | `Assets/_Project/Scenes/*` | Path-only change; scene GUIDs unchanged |
| `Packages` | Two files | Same two files | Unchanged |
| Story Bible v1.5 | `c38b8ba6…6a34` | Same | Unchanged |
| Production Bible v1.3 | `9cf216b8…2624` | Same | Unchanged |
| Official asset register | `a24ffa47…ad5e` | Same | Unchanged |
| Requirement dataset | v1.1 `52af6583…dc2b` | Same | Unchanged; B2 rows still partial |

## 4. Test-source traceability

| Test source | Change | Assertion impact |
|---|---|---|
| `Phase7AB2EventBusTests.cs` | New B2 file (5 tests) | Adds TEC-02 acceptance coverage |
| `Phase7AB2FolderAuditTests.cs` | New B2 file (4 tests) | Adds TEC-06 acceptance coverage |
| `Phase5AssetTests.cs` | Prefab root path updated to `Prefabs/Props/Phase5` | Path-only; no assertion weakened |
| `Phase6SystemsTests.cs` | Catalog/scene paths updated to `_Project/Data/Items` and `_Project/Scenes` | Path-only; no assertion weakened |
| `Phase7AB1Tests.cs` | Prefab/objective paths updated to `Prefabs/Player` and `Data/Objectives` | Path-only; no assertion weakened |
| `Phase7AToolPlayModeTests.cs` | B2 capture name separated from the B1 capture | Evidence-path only; no assertion weakened |

The combined EditMode suite is 79/79. The B1 suite was 70/70; B2 added nine
tests. No test was removed. No assertion was relaxed to obtain a pass.

## 5. Evidence map

| Claim | Primary evidence |
|---|---|
| Typed bus delivers only matching payloads | `EventBus_DeliversOnlyTheMatchingTypedPayload`; result XML |
| Unsubscribe/dispose stops delivery | `EventBus_UnsubscribeAndDisposeStopDelivery`; result XML |
| One failing handler does not block others | `EventBus_OneFailingHandlerDoesNotBlockTheRest`; result XML |
| Inventory publishes typed event | `EventBus_InventoryAddPublishesTypedCrossSystemEvent`; result XML |
| Inventory drives mission without direct reference | `EventBus_InventoryEventDrivesMissionObjectiveWithoutDirectReference`; result XML |
| Required folder tree exists | `FolderAudit_RequiredTreeExistsAndLegacyRootsAreGone`; result XML |
| Runtime scripts live in assembly folders | `FolderAudit_AllRuntimeScriptsLiveInTheirAssemblyFolder`; result XML |
| Assembly references match boundary table | `FolderAudit_AssemblyDefinitionsMatchTheBoundaryTable`; result XML |
| Content types and prefabs/scenes are in target folders | `FolderAudit_ContentTypesLiveInTheirTargetDataFolders`; result XML |
| All scenes have no missing scripts | `PHASE_7A_B2_DIAGNOSTICS.txt` |
| Four targets are valid | `PHASE_7A_B2_DEEP_DIAGNOSTICS.txt` |
| Scene repair changed only the four targets | `PHASE_7A_B2_SCENE_REPAIR_DIFF.txt` |
| Full regression still passes | EditMode 79/79; PlayMode 30/30; Phase 6 156/156; built player 97/97 |
| Build is clean | `PHASE_7A_B2_MACOS_BUILD_REPORT.json` (0 errors, 1 warning) |

## 6. Status statement

`TEC-02` and `TEC-06` are **implemented and verified**, not reissued. The
authoritative status remains `PARTIALLY_IMPLEMENTED` until the owner accepts the
B2 evidence and authorizes a separate controlled reissue. Phase 7A remains
**4/45 authoritative `VERIFIED_COMPLETE`, 41/45 open**.
