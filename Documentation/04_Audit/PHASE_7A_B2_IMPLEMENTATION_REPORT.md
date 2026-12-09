# LAST SIGNAL — PHASE 7A B2 IMPLEMENTATION REPORT

| Field | Value |
|---|---|
| Project | LAST SIGNAL |
| Team | NEXUS FORGE |
| Studio | RK VANTAGE GAMES |
| Competition | GAMORA 2026 |
| Document ID | GAMORA-7A-B2-IMPL-001 |
| Version | 1.0 |
| Date of record | 4 December 2026 |
| Status | **B2 IMPLEMENTED AND VERIFIED — DATASET STATUS UNCHANGED** |
| Scope | `TEC-02` typed event bus and `TEC-06` folder/assembly structure |
| Authority | D3, 3 December 2026; B2 gate report |
| Classification | Internal competition record |

## 1. Outcome

`TEC-02` and `TEC-06` were implemented and verified against their acceptance
criteria. Both rows remain `PARTIALLY_IMPLEMENTED` in
`Evidence/Master/REQUIREMENT_DATASET.json` v1.1 because D3 authorized
implementation only, not a dataset reissue.

The implementation is **ready for owner acceptance**. It is not an
authoritative status change and it does not close Phase 7A.

## 2. `TEC-02` — single typed event bus

### 2.1 Acceptance criterion

> A typed event bus carries cross-system events with tests.

### 2.2 Implementation

| Element | Implementation |
|---|---|
| Bus | `Scripts/Core/GameEventBus.cs` — static typed publish/subscribe with `Subscribe<T>`, `Unsubscribe<T>`, `Publish<T>`, `HandlerCount<T>` and `ResetForTests` |
| Payloads | `Scripts/Core/GameEvents.cs` — **27 immutable `readonly struct` payloads** covering inventory, missions, tools, survival, notifications, settings, crafting/storage, world state and campaign-facing signals |
| Subscription lifetime | `IDisposable` subscription token; `Unsubscribe` is safe to call more than once; `Dispose` is idempotent |
| Dispatch safety | Dispatch uses an invocation-list snapshot, so subscribing/unsubscribing during a publish is deterministic; one failing handler is logged and does not stop the remaining handlers |
| Lifecycle fix | `MissionService.EnsureSubscribed()` is idempotent; `OnEnable` and configuration both call it; `OnDisable` unsubscribes both handlers |
| Assembly boundary | The bus lives in `NexusForge.Core`; runtime systems use it without adding UI/gameplay references to Core |

### 2.3 Current producers and consumers

| System | Publishes | Subscribes |
|---|---|---|
| `PlayerInventory` | `ItemAddedEvent`, `ItemRemovedEvent`, `InventoryChangedEvent` | — |
| `MissionService` | `MissionStartedEvent`, `ObjectiveCompletedEvent`, `MissionCompletedEvent`, `MissionFailedEvent`, `NotificationEvent` via notification service | `ItemAddedEvent`, `PlayerBandagedEvent` |
| `PlayerSurvival` | `PlayerDiedEvent`, `PlayerRespawnedEvent`, `PlayerBandagedEvent`, `ShelterReachedEvent` | — |
| `MultitoolService` | `ToolAcquiredEvent`, `ToolEquippedChangedEvent`, `ToolFunctionChangedEvent`, `ToolConditionChangedEvent` | `ItemAddedEvent` |
| `CraftingStation` | `OpenCraftingEvent` | — |
| `CraftingAndStorage` | `OpenStorageEvent` | — |
| `SettingsService` | `SettingsChangedEvent` | — |
| `GameNotifications` | `NotificationEvent` | — |
| `Phase6UI` | — | `NotificationEvent`, `OpenCraftingEvent`, `OpenStorageEvent` |

The cross-system acceptance test uses a real `PlayerInventory` publishing
`ItemAddedEvent` and a real `MissionService` consuming it to complete the
`recover_multitool` objective. No direct UI reference is used for that path.

The bus does not remove every direct reference in the project. Save, AI and
same-object domain relationships still use direct references where that is the
correct design. The claim is the specific `TEC-02` claim: cross-system events are
carried by one typed bus, with tests and assembly boundaries that prevent the
old UI/gameplay coupling from being reintroduced for those signals.

## 3. `TEC-06` — folder and assembly structure

### 3.1 Acceptance criterion

> Folder tree and assembly boundaries match §L.1.1.

### 3.2 Folder migration

The `Assets/_Project` tree now contains the §L.1.1 roots and content folders:

| Root | State |
|---|---|
| `Art`, `Animations`, `Audio` | Present |
| `Data/Missions`, `Data/Objectives`, `Data/Dialogue`, `Data/Items` | Present |
| `Data/Enemies`, `Data/Encounters`, `Data/Frames` | Present |
| `Data/Weather`, `Data/Difficulty`, `Data/Regions`, `Data/Species`, `Data/Provenance` | Present |
| `Prefabs/Player`, `Prefabs/AI`, `Prefabs/Props`, `Prefabs/Official`, `Prefabs/UI` | Present |
| `Scenes`, `Settings/URP`, `Settings/Input`, `Settings/Addressables`, `UI` | Present |
| `Scripts/Core`, `Scripts/Data`, `Scripts/Gameplay`, `Scripts/AI`, `Scripts/UI`, `Scripts/Audio`, `Scripts/Editor` | Present |

Legacy roots removed: `Assets/Scenes`, `Assets/Settings`, `Assets/Editor`,
`Assets/_Project/Tests`, `Assets/_Project/Data/Phase5`,
`Assets/_Project/Data/Phase6` and `Assets/_Project/Data/Phase7A`.

### 3.3 Assembly boundaries

| Assembly | Folder | Purpose |
|---|---|---|
| `NexusForge.Core` | `Scripts/Core` | Event bus, payloads, core contracts |
| `NexusForge.Data` | `Scripts/Data` | Definitions, catalogs, validation data |
| `NexusForge.Gameplay` | `Scripts/Gameplay` | Player, survival, missions, inventory, save, world services |
| `NexusForge.AI` | `Scripts/AI` | Wildlife and AI links |
| `NexusForge.UI` | `Scripts/UI` | HUD, menus, UI services |
| `NexusForge.Audio` | `Scripts/Audio` | Audio service |
| `NexusForge.Editor` | `Scripts/Editor` | Editor-only builders, validation and evidence tools |
| `NexusForge.Tests` | `Assets/Tests/EditMode` | EditMode tests |
| `NexusForge.Tests.PlayMode` | `Assets/Tests/PlayMode` | PlayMode tests |

The boundary directions are asserted by the folder-audit test: `Core` has no
runtime assembly references; `Data` references only `Core`; `Gameplay`
references `Core` and `Data`; `AI` references `Core`, `Data` and `Gameplay`;
`UI` references `Core`, `Data` and `Gameplay`; `Audio` references `Core` and
`Data`; `Editor` references all runtime assemblies.

### 3.4 Preserved references

| Asset class | Count | Preservation result |
|---|---:|---|
| Runtime script metas moved | 62 | GUIDs preserved; 0 meta content changes |
| Editor script metas moved from `Assets/Editor` | 22 | GUIDs preserved; 0 meta content changes |
| Prefabs | 64 | 64/64 GUIDs preserved; 60 moved byte-identically; 0 prefab content changes |
| Scenes | 5 | 5/5 GUIDs preserved; four byte-identical; `Island_Phase6.unity` intentionally repaired |
| B1 data/catalogue/prefab manifest assets | 55 | All matched byte-for-byte at their new paths |
| `EditorBuildSettings.asset` | 5 scenes | Scene paths updated; scene GUIDs unchanged |
| `Packages` | 2 files | Unchanged |

## 4. Authorized scene repair

The folder/assembly migration exposed unresolved `MultitoolTarget` references on
the four wreck target leaf objects in `Island_Phase6.unity`. The repair was
required to keep the B1 `TUL-01` acceptance path executable after `TEC-06`.

| Item | Result |
|---|---|
| Root cause | The four targets did not resolve to a valid `MultitoolTarget` MonoScript after the script/assembly migration |
| Fix | `MultitoolTarget` is a dedicated `Scripts/Gameplay/MultitoolTarget.cs` MonoScript; the four target leaf objects were repaired with valid script references |
| Objects repaired | `P7A_Tool_PryPanel`, `P7A_Tool_Cable`, `P7A_Tool_ScrewPanel`, `P7A_Tool_HullPlate` |
| Preserved per target | Local position, rotation, scale, mesh, material, box collider center/size and trigger flag |
| Non-target scene content | 116,333 objects; SHA-256 digest identical before/after |
| Scene roots | 30,980 before and after |
| Scene GUID | `08c812a5cdea347e881733bd12a5e396` preserved |
| Scene SHA-256 | `e03b6160af6dea2acc64833a4a6e2a64a67a0a0d0f7b1517dff43a4519ca9b9c` |

The full before/after comparison is
`Evidence/Phase7A/PHASE_7A_B2_SCENE_REPAIR_DIFF.txt`. Standard diagnostics report
`missing=0` for all five scenes; deep diagnostics report four of four targets
with five live and five serialized components each.

## 5. Test and verification summary

| Check | Executed result | Evidence |
|---|---:|---|
| EditMode suite | **79 / 79 passed** | `PHASE_7A_B2_EDITMODE_TEST_RESULTS.xml` |
| PlayMode suite (rendering enabled) | **30 / 30 passed** | `PHASE_7A_B2_PLAYMODE_TEST_RESULTS.xml` |
| Phase 6 validation | **156 / 156 passed, 0 failed** | `PHASE_7A_B2_PHASE6_VALIDATION_REPORT.txt` |
| macOS development build | **Succeeded; 0 errors, 1 audited warning** | `PHASE_7A_B2_MACOS_BUILD_REPORT.json` |
| Built-player smoke | **97 / 97 passed, 0 failed** | `PHASE_7A_B2_BUILT_PLAYER_SMOKE.log` |
| Scene missing-script scan | **0 missing in all five scenes** | `PHASE_7A_B2_DIAGNOSTICS.txt` |
| Deep target diagnostics | **4 / 4 valid** | `PHASE_7A_B2_DEEP_DIAGNOSTICS.txt` |
| Scene repair diff | **PASS** | `PHASE_7A_B2_SCENE_REPAIR_DIFF.txt` |

B2 adds nine EditMode tests: five event-bus tests and four folder/assembly audit
tests. Existing tests were not weakened. Three existing EditMode files changed
only path constants required by the folder move:
`Phase5AssetTests.cs`, `Phase6SystemsTests.cs` and `Phase7AB1Tests.cs`. No
assertion was removed or relaxed.

## 6. Evidence integrity notes

- The B1 PlayMode capture `tul01_multitool_interaction.png` was overwritten by
  an earlier B2 PlayMode run. It was restored from the verified pre-B2 archive
  to its B1 SHA-256
  `be87ddb8bf24c0c3de6e68ed616e0c6503eea6a9aee4f33107313b654c20c08f`.
  The PlayMode test now writes the separate B2 capture
  `PHASE_7A_B2_MULTITOOL_INTERACTION.png`.
- The island sky material is modified at runtime by `IslandTimeOfDay` during
  PlayMode. After the final PlayMode run it was restored to the verified pre-B2
  bytes (`dafe2669…f57a65`) before the final build and smoke. The final build
  did not modify it again.
- The macOS build warning audit contains exactly one warning: Intel x86_64
  macOS support is deprecated. There are no build errors.
- The built-player smoke is scripted, not a human playthrough. It is macOS
  x86_64 development evidence only.

### 6.1 Content-builder disposition

`Scripts/Editor/Phase7AContentBuilder.cs` moved from `Assets/Editor` with its
GUID preserved. Its path constants were updated for §L.1.1:

| Constant | Before B2 | After B2 |
|---|---|---|
| `DataRoot` | `Assets/_Project/Data/Phase7A` | `Assets/_Project/Data` |
| `Phase6CatalogPath` | `Assets/_Project/Data/Phase6/Phase6ContentCatalog.asset` | `Assets/_Project/Data/Items/Phase6ContentCatalog.asset` |

The builder was **not rerun** in B2. B2 changed code, folders and assembly
boundaries, not content. All 55 B1 data/catalogue/prefab manifest entries match
byte-for-byte at their new paths, and the EditMode suite validates both
catalogues and the §L.1.1 content placement. A future content change must rerun
the builder; no rerun was required for this batch.

## 7. What was not done

- No dataset reissue for `TEC-02` or `TEC-06`.
- No B3, B4, B5, B6, B7 or Phase 7B/7C/8/9/10 work.
- No change to `TUL-01`, `TEC-04`, `MIS-32` or `TEC-01`.
- No Story Bible, Production Bible, official asset register or canon edit.
- No purchase, cart, checkout, payment, subscription or licence acceptance.
- No Windows, RTX 5050, true-4K or high-end performance claim.
- No human playthrough, fun/readability or balance review.

## 8. Owner action

The owner is asked to:

1. Accept or reject the B2 implementation and evidence (D7).
2. If accepted, authorize a separate controlled reissue of `TEC-02` and
   `TEC-06` as `VERIFIED_COMPLETE` (D8).

Until D8 is executed, Phase 7A remains **4/45 authoritative
`VERIFIED_COMPLETE`, 41/45 open**.
