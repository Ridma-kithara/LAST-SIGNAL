# GAMORA Official Asset Area — LAST SIGNAL

This folder holds the authoritative asset **manifest** and the Phase 1 status
record. It is not the active download staging root.

**Active staging root:** `LAST_SIGNAL/Assets_External/GAMORA_Official/`
**Phase 1 report:** `LAST_SIGNAL/Documentation/04_Audit/PHASE_1_ASSET_ACQUISITION_REPORT.md`
**Phase 1 completion / Phase 2 report:** `LAST_SIGNAL/Documentation/04_Audit/PHASE_1_COMPLETION_AND_PHASE_2_PROGRESS_REPORT.md`
**Phase 3 asset production report:** `LAST_SIGNAL/Documentation/04_Audit/PHASE_3_ASSET_PRODUCTION_REPORT.md`

## Status at 2026-11-30

| Asset | Status | Unity |
|---|---|---|
| Wooden Crate Low-poly PBR | `ACQUIRED_AND_VERIFIED` | Hardened wrapper prefab, collider, provenance, prompt, tested |
| Power Cable | `ACQUIRED_AND_VERIFIED` | Hardened wrapper prefab, segmented colliders, provenance, prompt, tested |
| Bridge | `ACQUIRED_AND_VERIFIED` | Hardened wrapper prefab, non-convex deck collider, static flags, provenance, tested |
| Military Radio | `PAID_NOT_ACQUIRED` | Not imported — no purchase made |
| Vintage Radio Transceiver (Poly Haven) | `ALTERNATIVE_FOR_PROTOTYPE_ONLY` | Hardened wrapper prefab, LOD group, provenance; prototype only |

The three official archives were downloaded through the authenticated Safari
My Library session, passed `unzip -t`, and were hashed and inspected. See the
manifest for exact sizes, SHA-256 values and per-file inventories.

The Poly Haven model is **not** an official GAMORA asset. It is a CC0 prototype
stand-in only and does not satisfy the organiser-asset requirement.

## Folder contract (active staging root)

| Folder | Contents | Rule |
|---|---|---|
| `Original/` | The untouched download exactly as delivered (`.zip`, `.fbx`, `.blend`, textures) | Never edited, never renamed, never overwritten. Read-only reference copy. |
| `Extracted/` | Unpacked working copy of an archive, still unmodified | Safe to open and inspect. Unity imports copies of these files; the folder itself is never a Unity asset folder. |
| `Unity_Ready/` | Optimised, URP-converted, prefab-ready output | Only files that passed the technical audit. |

Nothing in `Original/` may be modified. All processing happens on copies in
`Extracted/`. The actual URP prefabs and materials live inside
`LAST_SIGNAL/UnityProject/Assets/ThirdParty/GAMORA_Official/`.

## Legacy placeholders

The empty per-asset folders in this directory (`Wooden_Crate/`, `Power_Cable/`,
`Bridge/`, `Military_Radio/`) are v1.0 placeholders. **Do not download into
them.** They are retained only because the v1.0 asset documents reference those
paths. All staging is under `Assets_External/GAMORA_Official/`.

Do not place substitute or recreated models in the official folders and label
them official.

## Unity project

Unity 6000.6.7f1, URP 17.6.0, Linear colour space. Project:
`LAST_SIGNAL/UnityProject/`.

- Phase 2 import prefabs: `UnityProject/Assets/ThirdParty/GAMORA_Official/Prefabs/`
- Phase 3 production wrappers: `UnityProject/Assets/_Project/Prefabs/Official/`
- URP materials: `UnityProject/Assets/ThirdParty/GAMORA_Official/Materials/`
- Provenance records: `UnityProject/Assets/_Project/Data/Provenance/`
- Generated packed maps: `UnityProject/Assets/_Project/Art/Textures/Generated/`
- Test scene: `UnityProject/Assets/Scenes/AssetVerification.unity`
- Import log: `Documentation/04_Audit/UNITY_IMPORT_TEST_REPORT.txt`
- Phase 2 regression validation: `Documentation/04_Audit/UNITY_VALIDATION_REPORT.txt` — 44/44 passed
- Phase 3 validation: `Documentation/04_Audit/PHASE_3_VALIDATION_REPORT.txt` — 91/91 passed
- Phase 3 tests: `Documentation/04_Audit/PHASE_3_EDITMODE_TEST_RESULTS.xml` (31/31),
  `Documentation/04_Audit/PHASE_3_PLAYMODE_TEST_RESULTS.xml` (1/1)
- Phase 3 preview: `Documentation/04_Audit/phase3_asset_hardening_scene.png`

Bridge attribution: `Assets_External/GAMORA_Official/Bridge/ATTRIBUTION.txt`
and `UnityProject/Assets/ThirdParty/GAMORA_Official/Bridge/ATTRIBUTION.txt`.
