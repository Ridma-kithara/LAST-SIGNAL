# LAST SIGNAL — PHASE 7A B3 IMPLEMENTATION REPORT

| Field | Value |
|---|---|
| Project | LAST SIGNAL |
| Team | NEXUS FORGE |
| Studio | RK VANTAGE GAMES |
| Competition | GAMORA 2026 |
| Document ID | GAMORA-7A-B3-IMPL-001 |
| Version | 1.0 |
| Date of record | 4 December 2026 |
| Status | **B3 IMPLEMENTED AND VERIFIED — DATASET STATUS UNCHANGED** |
| Scope | `GOV-08`, `TUL-13`, `TUL-14`, `TUL-15`, `TUL-06` |
| Authority | D9, D10, D11 and D14, 4 December 2026; B3 entry gate report |
| Classification | Internal competition record |

## 1. Outcome

The five B3 requirements were implemented and verified against their acceptance
criteria:

| Row | Requirement | Implementation result | Dataset status |
|---|---|---|---|
| `GOV-08` | Official crate, cable and bridge integrated into gameplay | **Met** — all three official wrappers are placed in the playable Phase 6 scene, exercised by real interactions and captured in the built player | `PARTIALLY_IMPLEMENTED` (unchanged) |
| `TUL-13` | Official wooden crate used in gameplay | **Met** — placed, searchable, one-shot, save-aware and captured | `PARTIALLY_IMPLEMENTED` (unchanged) |
| `TUL-14` | Official power cable used in gameplay | **Met** — three instances placed, spliced with a kit and condition cost, save-aware and captured | `PARTIALLY_IMPLEMENTED` (unchanged) |
| `TUL-15` | Official bridge used in gameplay | **Met** — placed, physically traversable, weight-tested at 35 kg and captured | `PARTIALLY_IMPLEMENTED` (unchanged) |
| `TUL-06` | Splice kit exists for cable repair | **Met** — authored consumable, two pickups, crate loot, consumed on repair with a condition cost | `PARTIALLY_IMPLEMENTED` (unchanged) |

The implementation is **ready for owner acceptance**. It is not an authoritative
status change. D14 expressly withholds a dataset reissue, so the authoritative
dataset remains v1.2 and Phase 7A remains **6/45 authoritative
`VERIFIED_COMPLETE`, 39/45 open**.

The proposed five-row reissue is recorded separately in
`PHASE_7A_B3_DATASET_STATUS_CHANGE_PROPOSAL.md`. It is not applied.

## 2. Entry gate and controlled publications

B3 proceeded only after the D9/D10 publications and the D11 authorization. The
full gate evidence is in `PHASE_7A_B3_ENTRY_GATE_AND_PUBLICATION_REPORT.md`.

| Item | Result |
|---|---|
| Production Bible §A.6.2 correction | **Published as v1.4** under D9 |
| Production Bible v1.3 | **Preserved byte-for-byte** at its existing path |
| Official asset register | **Reissued as v1.1** under D10; v1.0 preserved byte-for-byte |
| Official asset state | **3 of 4 acquired**; Military Radio `PAID_NOT_ACQUIRED` / `NOT_IMPORTED` |
| Purchase or licence acceptance | **None** |
| Dataset reissue | **None** — D14 withholds it |

| Document | SHA-256 |
|---|---|
| Production Bible v1.3 | `9cf216b8bafe3895ac252c83af8082e714ba0246fd6ce7f2e895baca7e732624` |
| Production Bible v1.4 | `bad103fc6622440c8441674783518501a3fa46da738e18e9700f6192908eaeb0` |
| Official asset register v1.0 | `a24ffa477b799a4e0addf4303d6013694db47f3c00284b5f1a4a4b694357ad5e` |
| Official asset register v1.1 | `d8489e58a14c21807361d4dbdbd3149c75ffae3072df5f914874f6fe1fcfdee8` |
| Story Bible v1.5 | `c38b8ba64ab0a75b5b8351bfeddba93c13d599885582109ecc2644c225d726b5` |

## 3. Row implementation

### 3.1 `GOV-08` — official assets integrated into gameplay

The official wrappers are no longer confined to `AssetVerification.unity`. They
are connected prefab instances in the playable `Island_Phase6` scene:

| Object | Source wrapper | Scene position | Behaviour |
|---|---|---|---|
| `OFFICIAL_Crate_Camp` | `Prefabs/Official/PRP_Crate_Wooden_A.prefab` | `(-3.200, 2.050, -56.500)` | `SearchableCrate` |
| `OFFICIAL_Cable_Camp` | `Prefabs/Official/PRP_Cable_Power_A.prefab` | `(4.900, 2.217, -57.400)` | `SpliceableCable`, cost 6 |
| `OFFICIAL_Cable_Relay_A` | `Prefabs/Official/PRP_Cable_Power_A.prefab` | `(22.200, 9.120, -15.400)` | `SpliceableCable`, cost 8 |
| `OFFICIAL_Cable_Relay_B` | `Prefabs/Official/PRP_Cable_Power_A.prefab` | `(22.200, 9.120, -16.200)` | `SpliceableCable`, cost 8 |
| `STR_Bridge_Stream` | `Prefabs/Official/STR_Bridge_Kakoyto_A.prefab` | `(0.000, 1.900, -46.000)` | `BridgeTraversal`, 35 kg |

The scene audit records `prefab=Connected` and the corresponding official source
for each object. The wrapper GUIDs are unchanged:
`d4135ee3cadc2445d9c161a3a139a1f1` (crate),
`6fcf5a5a5aa6d45a59d2085df9ddeabb` (cable) and
`80d4f3304ee0044a0aa834f701b5f6eb` (bridge).

All three assets are exercised in the built player:

| Asset | Built-player exercise | Capture |
|---|---|---|
| Crate | Search grants the haul and sets the searched flag | `PHASE_7A_B3_CRATE.png` |
| Cable | Splice consumes a kit and wears the multitool | `PHASE_7A_B3_CABLE.png` |
| Bridge | A legal load crosses and sets the crossed flag | `PHASE_7A_B3_BRIDGE.png` |

### 3.2 `TUL-13` — official wooden crate

`SearchableCrate` replaces the event-only `SimpleInteractable` on the official
crate instance. It provides:

- a one-shot `Search crate` prompt;
- a whole-haul grant of `splice_kit x1`, `cloth x2` and `bandage x1`;
- a full-pack refusal **before** any item is granted, so a failed search cannot
  half-empty the crate or mark it searched;
- the persistent campaign flag `b3.crate.camp.searched`;
- a `Searched crate` prompt and no further interaction after the search;
- save-aware state through `CampaignStateService` with no prefab or content
  asset mutation.

### 3.3 `TUL-14` — official power cable

`SpliceableCable` replaces the event-only `SimpleInteractable` on all three
official cable instances. A splice requires an owned, unbroken multitool and one
`splice_kit`; the kit is consumed and the tool loses the authored condition cost
only after every precondition passes. The camp cable costs 6 condition; the two
relay cables cost 8 each.

The repaired state is written to the campaign flags
`b3.cable.camp.spliced`, `b3.cable.relay_a.spliced` and
`b3.cable.relay_b.spliced`. A spliced cable shows `Spliced`, refuses a second
splice and cannot consume a second kit. A successful splice requests an
auto-save.

### 3.4 `TUL-15` — official bridge

`BridgeTraversal` lives on the `B3_BridgeTrigger` child of `STR_Bridge_Stream`.
The trigger is a kinematic `Rigidbody` with a `1.9 x 2.0 x 8.0 m` box collider at
local `(0, 2.8, 0)`, covering world height `3.7..5.7 m` over the deck. The deck
MeshCollider is untouched, so traversal remains physical rather than
teleported.

A carried load at or below **35 kg** crosses and sets
`b3.bridge.stream.crossed`; a heavier load is refused with visible feedback and
is not counted as a crossing. The PlayMode test walks the physical deck and
proves the trigger fires from real movement. A successful crossing requests an
auto-save.

### 3.5 `TUL-06` — splice kit

`splice_kit` is an authored `Tool` item in `Phase6Content` and the Phase 6
content catalogue:

| Field | Value |
|---|---|
| Display name | Splice kit |
| Category | Tool |
| Stack cap | 3 |
| Weight | 0.3 kg |
| Belt eligible | Yes |
| Droppable | Yes |
| Use | Consumed by `SpliceableCable`; the multitool pays the condition cost |

Two authored pickups support the repair loop:

| Pickup | Position |
|---|---|
| `P6_PICKUP_splice_kit_camp` | `(3.119, 3.480, -53.688)` |
| `P6_PICKUP_splice_kit_relay` | `(23.100, 9.140, -13.900)` |

The camp crate also contains one kit, so the player can start the repair loop
without first finding a loose pickup.

## 4. Scene wiring and content catalogue

The wiring is implemented in `Scripts/Editor/Phase7AB3Wiring.cs` and is
idempotent. `Phase6IslandBuilder` calls `Phase7AB3Wiring.Apply()` before saving,
so a future builder rebuild cannot silently lose B3.

| Wiring action | Result |
|---|---|
| Content catalogue refresh | `splice_kit` present; catalogue saved |
| Crate | `SearchableCrate` configured; placeholder stripped |
| Camp cable | `SpliceableCable` configured; placeholder stripped |
| Relay cables | `SpliceableCable` configured; placeholders stripped |
| Bridge | Trigger child, box collider, kinematic body and `BridgeTraversal` configured |
| Pickups | Two authored splice-kit pickups created or replaced by name |

The wiring log is `Evidence/Phase7A/PHASE_7A_B3_WIRING.txt`; it records
`RESULT: PASS`. The read-only scene audit records 58 interactables, the official
prompts (`Search crate`, `Splice cable`), the bridge deck collider and the B3
evidence hooks.

| Scene fact | Value |
|---|---|
| Scene | `Assets/_Project/Scenes/Island_Phase6.unity` |
| Scene GUID | `08c812a5cdea347e881733bd12a5e396` |
| Scene SHA-256 after B3 | `30cde905df7d0feab2985acd852c4c52e95043f4ec93dad7fd90e6b694397d0f` |
| Scene roots | 30,982 |
| Content catalogue SHA-256 | `4ce2220f64a21d2177c8d9f9d93d02eeeb5029b50cbd2b6bad918161715e821e` |
| Bridge deck MeshCollider | center `(0, 2.995, -46)`, size `(1.988, 2.190, 8.597)`, maxY `4.090` |

## 5. Persistence

B3 adds no save-schema version and no new serialized save field. The repaired
state is stored in the existing campaign world-flag block:

| Flag | Written by |
|---|---|
| `b3.crate.camp.searched` | `SearchableCrate` |
| `b3.cable.camp.spliced` | `SpliceableCable` (camp) |
| `b3.cable.relay_a.spliced` | `SpliceableCable` (relay A) |
| `b3.cable.relay_b.spliced` | `SpliceableCable` (relay B) |
| `b3.bridge.stream.crossed` | `BridgeTraversal` |

The Phase 6 save controller already persists the campaign state block, so the
flags survive save/load without a schema migration. The PlayMode save/reload
test proves the crate, cable, bridge and multitool condition all restore. The
built-player smoke independently proves the same state in the development
player.

## 6. Verification summary

| Check | Executed result | Evidence |
|---|---:|---|
| EditMode suite | **86 / 86 passed, 0 failed** | `PHASE_7A_B3_EDITMODE_TEST_RESULTS.xml` |
| PlayMode suite, rendering enabled | **33 / 33 passed, 0 failed** | `PHASE_7A_B3_PLAYMODE_TEST_RESULTS.xml` |
| Focused B3 PlayMode | **3 / 3 passed** | `PHASE_7A_B3_FOCUSED_PLAYMODE_RESULTS.xml` |
| Phase 6 validation | **167 / 167 passed, 0 failed** | `PHASE_7A_B3_PHASE6_VALIDATION_REPORT.txt` |
| macOS development build | **Succeeded; 0 errors, 1 audited warning** | `PHASE_7A_B3_BUILD_REPORT.json` |
| Built-player smoke | **117 / 117 passed, 0 failed, exit 0** | `PHASE_7A_B3_BUILT_PLAYER_SMOKE.log` |
| Scene audit | **PASS** — official objects, prompts, trigger and hooks present | `PHASE_7A_B3_SCENE_AUDIT.txt` |
| Protected-source check | **PASS** — no unauthorized change | `PHASE_7A_B3_DATASET_AND_PROTECTED_SOURCE_RECORD.md` |

B3 adds seven EditMode tests, three PlayMode tests and eleven Phase 6 validation
checks. No existing test was removed or weakened. The `Phase6SystemsTests`
change adds one `splice_kit` category assertion; the `Phase6Validation` change
adds the B3 checks and updates three item/pickup count lines.

The build is a macOS x86_64 development build only. Windows, RTX 5050, true-4K
and high-end performance are not claimed. The smoke is scripted, not a human
playthrough.

## 7. Evidence integrity and limitations

### 7.1 Restored evidence and material

The B3 PlayMode run overwrote the B2 multitool capture and drifted the Phase 4
sky material through runtime day/night serialization. Both were restored from
the verified B2 archives before the final build:

| Artifact | Restored value |
|---|---|
| `PHASE_7A_B2_MULTITOOL_INTERACTION.png` | `5dc42e16ab76048673997227b51df39c8703856da2fba49c027bf39a3e5bcb4b` |
| `tul01_multitool_interaction.png` (B1) | `be87ddb8bf24c0c3de6e68ed616e0c6503eea6a9aee4f33107313b654c20c08f` (unchanged) |
| `Art/Custom/Materials/Phase4_Sky.mat` | `dafe266986f33534fd397895d373f55caab7c4d50b4f0396eddc8fc614f57a65` |

The final build and smoke were executed **after** the restore. The sky material
and both captures were re-hashed after the smoke and remain at these values.

### 7.2 Smoke-harness corrections

The built-player smoke iterations exposed a stale expectation and an ambiguous
lookup in the smoke harness, not in the B3 runtime:

1. The pack-restore check compared the reloaded bandage count to the pre-B3
   count. The crate intentionally adds a bandage, so the check now compares to
   the count captured at save time.
2. `FindAnyObjectByType<SpliceableCable>()` could return an unspliced relay
   cable. The check now targets `OFFICIAL_Cable_Camp` explicitly.
3. The interaction path also used the ambiguous lookup; it now targets
   `OFFICIAL_Cable_Camp` explicitly.

These are evidence-harness corrections only. No B3 runtime component, scene
binding or acceptance check was weakened. The final smoke log is authoritative.
The earlier smoke logs were overwritten by the reruns and are not retained as
separate evidence; the failure history is recorded here and in the test matrix.

### 7.3 Pre-B3 scene baseline

`PHASE_7A_B3_SCENE_AUDIT.txt` is the post-B3 audit. The earlier pre-B3 audit
output was overwritten when the audit was regenerated. The pre-B3 state is
documented by the B2 dataset evidence (the wrappers existed only in
`AssetVerification.unity`), the B2 scene hash and the B3 wiring log. No
byte-identical pre-B3 scene archive exists; the rollback record states this gap
explicitly.

### 7.4 Build warning

The single build warning is audited and accepted:

> Intel (x86_64) architecture support for macOS is deprecated and will be
> removed in a future version of Unity.

There are no build errors.

## 8. What was not done

- No dataset reissue for the five B3 rows.
- No B4, B5, B6 or B7 implementation.
- No Phase 7B, 7C, 8A, 8B, 8C, 9 or 10 work.
- No change to B1/B2 authority rows or prior evidence manifests.
- No Story Bible, canon, Production Bible v1.3 or register v1.0 edit.
- No purchase, cart, checkout, payment, subscription or licence acceptance.
- No Military Radio acquisition; `GOV-09` remains blocked at 3/4.
- No Windows, RTX 5050, true-4K or high-end performance claim.
- No human playthrough, fun/readability or balance review.

## 9. Owner action

The owner is asked to:

1. Accept or reject the B3 implementation and evidence.
2. If accepted, authorize a separate controlled reissue of the five B3 rows
   under the proposal in `PHASE_7A_B3_DATASET_STATUS_CHANGE_PROPOSAL.md`.
3. Note that `GOV-10` and `GOV-11` are also eligible for reissue on the
   publication evidence, but they are proposed separately and are not part of
   the five-row B3 package.
4. Keep B4/B5 closed until the actual 7C/8A/8C/7B prerequisites and explicit
   seam approvals exist.
5. Keep B6 deferred and B7 not complete.

Until a reissue is executed, Phase 7A remains **6/45 authoritative
`VERIFIED_COMPLETE`, 39/45 open**.
