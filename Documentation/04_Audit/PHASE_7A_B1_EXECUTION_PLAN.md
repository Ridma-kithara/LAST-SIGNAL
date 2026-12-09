# LAST SIGNAL — PHASE 7A B1 EXECUTION PLAN

| Field | Value |
|---|---|
| Project | LAST SIGNAL |
| Team | NEXUS FORGE |
| Studio | RK VANTAGE GAMES |
| Competition | GAMORA 2026 |
| Document ID | GAMORA-7A-B1-PLAN-001 |
| Version | 1.0 |
| Date of record | 3 December 2026 |
| Status | EXECUTED — B1 COMPLETE; OWNER REVIEW REQUIRED |
| Scope | Batch 1 only: `TUL-01`, `TEC-04`, and joint `MIS-32` + `TEC-01`. |
| Authority | Conditional O-06 approval recorded for B1 only; this plan does not authorize B2–B6. |
| Classification | Internal competition record |

## 1. Purpose and boundary

This plan records how Batch 1 of Phase 7A was executed after the conditional
O-06 approval. It covers exactly four requirement IDs:

| ID | Delivery rule |
|---|---|
| `TUL-01` | First-person multitool model, condition state and pry/cut/screw interactions. |
| `TEC-04` | Save schema extension for dialogue, trust, endings, NPC, cinematic and world state. |
| `MIS-32` | Mission, objective, trigger, dialogue and reward data assets. |
| `TEC-01` | Data-asset schemas and validation for missions, dialogue, enemies, encounters and frames. |

`MIS-32` and `TEC-01` are one joint delivery. Neither may be marked complete
alone. The joint delivery is recorded as a pair throughout this plan and the
B1 report.

**Out of scope, not started, not claimed:**

- B2 (`TEC-02`, `TEC-06`) and B3–B6;
- the remaining 41 Phase 7A IDs;
- M3–M30 and D12 mission content;
- the ten-region 70.3 km² world build and the 214 km² scenic envelope;
- full social simulation, combat, enemy AI, cinematics, voice and final art;
- any purchase, cart, checkout, payment, subscription or licence acceptance;
- any edit to the Story Bible, Production Bible, official asset register,
  329-row requirement dataset or prior audit record;
- any reissue of the dataset or reclassification of rows outside B1.

## 2. Preconditions and entry checks

| Check | Result |
|---|---|
| Handover hash | `6f7d78fa139cba2e42ee6728f65964ca255d7a50e04bd9cef390316166c60a34` — matched |
| Requirement dataset hash | `fec114d19cb127f83f0ec2a6a74e03c95ec9505673a048bb2728c22a516fbb59` — matched |
| Future-phase register hash | `383612d5d4fe022fadb7cc57832a0d48245ea4d6c1e2e73d725e10322f3c9d6c` — matched |
| Owner dossier hash | `5a4018f942cf6930a3f1e80c2aaae8a5ead926166cbc86686cfdf8443f2e153b` — matched |
| Story Bible v1.5 hash | `c38b8ba64ab0a75b5b8351bfeddba93c13d599885582109ecc2644c225d726b5` — matched |
| Production Bible v1.3 hash | `9cf216b8bafe3895ac252c83af8082e714ba0246fd6ce7f2e895baca7e732624` — matched |
| O-06 proposal hash | `42360be8628b8a13c241ebee017c188f754ad3fba4f74b2a1e9884d29767cbe4` — matched |
| `TUL-01` dependency `TUL-20` | `VERIFIED_COMPLETE` |
| `TEC-04` dependency `MIS-33` | `VERIFIED_COMPLETE` |
| `MIS-32` / `TEC-01` cycle | C5, pure 7A two-node cycle; joint delivery authorized |
| Unity | `6000.6.7f1`; URP `17.6.0`; Test Framework `1.8.0` |
| Blender | `/Applications/Blender.app/Contents/MacOS/Blender` (not on PATH) |
| Git | No repository at project root or `UnityProject` |
| Rollback point | `_backups/phase7a_b1_pre_20261203_165116.tar.gz`; 159 MB; 771 entries; SHA-256 `1c9d140d4d75a1f4cb6a50ad5cfdbbccb589a5060f9f4166c117140af14c293e` |

No B1 edit began before the rollback archive was created and verified.

## 3. Work breakdown

| Work package | Content | Primary outputs |
|---|---|---|
| W1 — Data schemas | Mission, objective, dialogue, enemy, encounter, frame, region and catalogue types; reference validation | `Assets/_Project/Scripts/Data/*.cs` |
| W2 — Authored content | M1–M6 missions; 36 objective assets; 4 dialogue graphs; 1 enemy; 1 encounter; 4 frames; 10 regions | `Assets/_Project/Data/Phase7A/**`; `Resources/Phase7A/Phase7AContentCatalog.asset` |
| W3 — Mission runtime | Data-driven `MissionService`; runtime completion state; triggers, rewards and auto-start | `MissionService.cs` |
| W4 — Campaign and save | Campaign state service; save schema v3; v1→v2→v3 migration; tool snapshot | `CampaignStateService.cs`; `Phase6SaveState.cs`; `SaveGameService.cs` |
| W5 — Multitool code | Pry/cut/screw; condition bands; explicit metal-plate refusal; first-person view state | `MultitoolService.cs`; `MultitoolView.cs` |
| W6 — Tool asset | Original Blender multitool; FBX export; condition lamp; first-person prefab | `Assets_Custom/Blender/Tools/PROP_Multitool_A.blend`; `Assets_Custom/Exports/Tools/PROP_Multitool_A.fbx`; `Prefabs/Phase7A/MultitoolView.prefab` |
| W7 — Scene wiring | Player tool, camera view, campaign system, four world targets | `Assets/Scenes/Island_Phase6.unity` |
| W8 — Verification | EditMode, PlayMode, built player, Phase 6 regression, evidence freeze | `Documentation/04_Audit/Evidence/Phase7A/**` |

## 4. Execution order actually followed

1. Re-verified the authoritative source hashes and B1 dependency closure.
2. Created and verified the rollback archive before any edit.
3. Authored the data schemas and the `ContentValidator`.
4. Authored the B1 content assets and the runtime catalogue.
5. Rewrote `MissionService` to read the catalogue and keep completion state in
   runtime/save state, never in assets.
6. Added `CampaignStateService` and extended the save to version 3 with
   campaign and tool snapshots and v1/v2 migration.
7. Added the multitool service, target and first-person view.
8. Built the original Blender multitool (836 triangles, 2,500 budget), exported
   FBX, imported it, built the first-person prefab and rebuilt the Phase 6 scene
   from the frozen Phase 5 baseline.
9. Added B1 EditMode and PlayMode acceptance tests.
10. Extended the existing macOS development-player smoke test with B1 checks.
11. Ran the final sequence: content builder/validator → EditMode → PlayMode →
    macOS development build → built-player smoke → Phase 6 validation.
12. Froze the evidence, hashes and captures.
13. Stopped before B2.

## 5. Verification gates

| Gate | Pass condition | Executed result |
|---|---|---|
| Content validation | No schema/reference errors | 6 missions, 4 dialogue graphs, 1 enemy, 1 encounter, 4 frames; no errors |
| EditMode | All tests pass; baseline preserved | 70/70 |
| PlayMode | All tests pass with rendering enabled | 30/30 |
| Built player | Scripted macOS development-player checks pass | 97/97 checks; 0 failures |
| Phase 6 regression | Frozen Phase 4/5 hashes unchanged; Phase 6 gate passes | 156/156 |
| Evidence | Every B1 claim has a file, hash, test or capture | Evidence index and SHA-256 manifest |
| Stop boundary | No B2–B6 work and no dataset reissue | Confirmed |

## 6. B1 design decisions

1. **Data over code.** Mission, objective, dialogue, enemy, encounter and frame
   content lives in ScriptableObject assets. Completion, trust, flags, choices,
   NPC state, ending gates, cinematics and world state live in runtime/save
   state, never in content assets.
2. **Runtime catalogue.** Mission assets are referenced by
   `Assets/_Project/Resources/Phase7A/Phase7AContentCatalog.asset`, loaded with
   `Resources.Load("Phase7A/Phase7AContentCatalog")`, so tests and scenes share
   one bootstrap path.
3. **Separate objectives.** Every objective is its own asset. Missions reference
   objectives; objectives are not embedded text blobs.
4. **Joint data seam.** The mission schema, the authored M1–M6 content and the
   runtime that consumes them are delivered together as `MIS-32` + `TEC-01`.
5. **Save compatibility.** The schema is version 3. Version-1 and version-2
   files migrate forward; the Phase 6 gate asserts the current version rather
   than a stale literal.
6. **Canon tool.** The multitool is original project work, not a purchased
   asset. It has three functions, condition wear, condition bands, a visible
   condition lamp and an explicit refusal for sheet metal.

## 7. Stop point and next authorization

The run stops after B1 verification and owner review. The next batch, B2
(`TEC-02`, `TEC-06`), is **not authorized** by this plan or by the B1 result.
B3–B6 remain gated by their separate prerequisites. The owner must accept the
B1 evidence and, if satisfied, authorize the dataset reissue and the next batch
in a separate controlled decision.
