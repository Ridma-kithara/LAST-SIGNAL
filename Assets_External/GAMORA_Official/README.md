# GAMORA Official Asset Staging — LAST SIGNAL

This is the Phase 1 staging root for the four GAMORA-mandated Fab assets. It is
deliberately outside any Unity project.

**Status at 2026-11-30: 3 of 4 official assets acquired, verified and imported
into Unity 6 URP; 1 paid official asset not purchased; 1 CC0 prototype
alternative staged and imported as a clearly labelled stand-in only.**

| Folder | Official asset | Status | Contents |
|---|---|---|---|
| `Wooden_Crate/` | Wooden Crate Low-poly PBR (Max3d) | `ACQUIRED_AND_VERIFIED` | `wooden-crate-low-poly-pbr.zip` 5,900,781 B |
| `Power_Cable/` | Power Cable (Quixel Megascans) | `ACQUIRED_AND_VERIFIED` | `power_cable_vgyiea1aw_mid.zip` 9,406,069 B |
| `Bridge/` | Bridge (kakoyto) | `ACQUIRED_AND_VERIFIED` | `bridge.zip` 49,911,707 B + `bridge.fbx` 595,580 B |
| `Military_Radio/` | Military Radio (DTry) | `PAID_NOT_ACQUIRED` | empty — no purchase made |
| `Military_Radio/Alternative_PolyHaven_Vintage_Radio_Transceiver/` | none — prototype stand-in | `ALTERNATIVE_FOR_PROTOTYPE_ONLY` | 1 FBX + 8 textures |

All three official archives passed `unzip -t`. Their contents, FBX files,
textures, materials and dependencies are recorded in
`../../Documentation/04_Audit/PHASE_1_COMPLETION_AND_PHASE_2_PROGRESS_REPORT.md`.
Original archives are unmodified; working copies are in each `Extracted/`
folder with a `HASHES.sha256` inventory.

The Poly Haven model is **not** an official asset. It is a CC0 prototype
stand-in only and does not satisfy the organiser-asset requirement.

## Licence summary

| Asset | Licence | Attribution |
|---|---|---|
| Wooden Crate | Fab Standard License (Personal) | Not required |
| Power Cable | Fab Standard License (Personal) | Not required |
| Bridge | CC BY 4.0 | **Required:** "Bridge by kakoyto, CC BY 4.0" |
| Military Radio | Fab Standard License (not acquired) | — |
| Poly Haven alternative | CC0 1.0 | Not required; credit retained voluntarily |

## Folder contract

| Folder | Contents | Rule |
|---|---|---|
| `Original/` | The untouched download exactly as delivered (archive, FBX, textures) | Never edited, never renamed, never overwritten. Read-only reference copy. |
| `Extracted/` | Unpacked working copy of an archive, still unmodified | Safe to inspect. Unity imports copies of these files; `Extracted/` itself is never a Unity asset folder. |
| `Unity_Ready/` | Optimised, URP-converted, prefab-ready output | Only files that passed a technical audit. |

Nothing in `Original/` may be modified. All processing happens on copies in
`Extracted/` and outputs to `Unity_Ready/`.

## Unity

The assets are imported into `LAST_SIGNAL/UnityProject/` (Unity 6000.6.7f1,
URP 17.6.0) from copies of `Extracted/`, never from `Original/`. The originals
here remain untouched.

| Imported item | Phase 2 import prefab | Phase 3 production wrapper | Result |
|---|---|---|---|
| Wooden Crate | `Assets/ThirdParty/GAMORA_Official/Prefabs/Wooden_Crate.prefab` | `Assets/_Project/Prefabs/Official/PRP_Crate_Wooden_A.prefab` | 268 triangles; URP Lit; packed metal/gloss; 0.6 m cube; BoxCollider; `Search crate` |
| Power Cable | `Assets/ThirdParty/GAMORA_Official/Prefabs/Power_Cable.prefab` | `Assets/_Project/Prefabs/Official/PRP_Cable_Power_A.prefab` | 4,962 triangles; URP Lit; packed gloss; three segmented boxes; `Splice cable` |
| Bridge | `Assets/ThirdParty/GAMORA_Official/Prefabs/Bridge.prefab` | `Assets/_Project/Prefabs/Official/STR_Bridge_Kakoyto_A.prefab` | 5,036 triangles; URP Lit; non-convex deck collider; static; Earth/Water excluded |
| Poly Haven radio | `Assets/ThirdParty/GAMORA_Official/Prefabs/Prototype_Vintage_Radio.prefab` | `Assets/_Project/Prefabs/Official/PRP_Radio_Vintage_Prototype_A.prefab` | 42,350 triangles; 2-level LOD; `PROTOTYPE ONLY` |

Test scene: `UnityProject/Assets/Scenes/AssetVerification.unity`.
Phase 2 regression validation: 44/44 checks passed
(`Documentation/04_Audit/UNITY_VALIDATION_REPORT.txt`).
Phase 3 validation: 91/91 checks passed
(`Documentation/04_Audit/PHASE_3_VALIDATION_REPORT.txt`); EditMode 31/31 and
PlayMode 1/1 tests passed.
Rendered previews: `Documentation/04_Audit/phase3_asset_hardening_scene.png`
and `Documentation/04_Audit/phase3_playmode_scene.png`.
Full Phase 3 record:
`Documentation/04_Audit/PHASE_3_ASSET_PRODUCTION_REPORT.md`.

Bridge attribution is recorded in `Bridge/ATTRIBUTION.txt` and in the in-project
copy at `UnityProject/Assets/ThirdParty/GAMORA_Official/Bridge/ATTRIBUTION.txt`.
