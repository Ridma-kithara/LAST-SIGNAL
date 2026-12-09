# LAST SIGNAL — Asset Documentation Index

| Field | Value |
|---|---|
| Scope | The four GAMORA-mandated Fab assets, plus one clearly non-official prototype alternative |
| Last updated | 2026-11-30 |
| Official assets downloaded | 3 of 4 (all three free assets) |
| Official assets verified | 3 of 4 |
| Paid official asset | `PAID_NOT_ACQUIRED` (Military Radio) |
| Prototype alternatives staged | 1 (CC0, not official) |
| Unity import | Complete: 3 official assets + 1 prototype in Unity 6 URP |
| Unity validation | 44/44 batchmode checks passed |
| Remaining blocker | Military Radio not purchased; gameplay not started |

## Documents

| Document | Purpose |
|---|---|
| `GAMORA_Official_Asset_Register.md` | v1.0 master record: publisher, licence, price, formats, acquisition and integration status for each asset |
| `GAMORA_Asset_Acquisition_Report.md` | v1.0 record of the first acquisition attempt, the login blocker, manual download steps and licence obligations |
| `GAMORA_Asset_Technical_Audit.md` | v1.0 metadata-derived technical assessment and the file-level audit to run after acquisition |
| `GAMORA_Asset_Integration_Matrix.md` | Gameplay role for each asset, mechanics, mission bindings and acceptance criteria |
| `../04_Audit/PHASE_1_ASSET_ACQUISITION_REPORT.md` | Phase 1 listing re-verification, the original login blocker, owner steps and the CC0 prototype alternative |
| `../04_Audit/PHASE_1_COMPLETION_AND_PHASE_2_PROGRESS_REPORT.md` | **Current:** Safari download record, archive hashes, licence findings, extraction, Unity import and test-scene results |

The four v1.0 documents above are preserved as written. Where they differ from
Phase 1 evidence, the Phase 1 report and the manifest govern the current status.

## Evidence

`_evidence/` contains the captured listing pages, parsed listing payloads, the
Fab EULA capture, and a SHA-256 manifest from the v1.0 pass.

`_evidence/phase1_20261130/` contains the Phase 1 re-captures: the four listing
pages, the fetch log, the Poly Haven asset page, file API and licence page, and
`EVIDENCE_SHA256.txt`. These are the primary source for the Phase 1 report. They
are not asset files.

`_evidence/phase2_20261130/` contains the Creative Commons CC BY 4.0 deed and
licence-list captures used to record the Bridge attribution.

Unity batchmode outputs are in `../04_Audit/UNITY_IMPORT_TEST_REPORT.txt`,
`../04_Audit/UNITY_VALIDATION_REPORT.txt` and
`../04_Audit/asset_verification_scene.png`.

## Asset folders

Active staging root: `LAST_SIGNAL/Assets_External/GAMORA_Official/`, with
`Wooden_Crate/`, `Power_Cable/`, `Bridge/`, `Military_Radio/` and a labelled
`Alternative_PolyHaven_Vintage_Radio_Transceiver/` under `Military_Radio/`.
Each has `Original/`, `Extracted/` and `Unity_Ready/`.

The legacy `LAST_SIGNAL/Assets/GAMORA_Official/` folders are empty v1.0
placeholders and are not the download target. See the README inside that folder.

## Current status

The three free official assets were downloaded through the authenticated Safari
My Library session, verified against `unzip -t`, hashed and inspected. Originals
are preserved in `Assets_External/GAMORA_Official/*/Original/`; working copies
are in `Extracted/`. The Military Radio was not purchased and remains
`PAID_NOT_ACQUIRED`. One CC0 Poly Haven model is staged for prototyping only and
is not an official asset.

All three official assets and the prototype were imported into
`LAST_SIGNAL/UnityProject/` (Unity 6000.6.7f1, URP 17.6.0), given URP Lit
materials and prefabs, and placed in `Assets/Scenes/AssetVerification.unity`.
A batchmode validation run passed 44/44 checks, and a preview was rendered to
`../04_Audit/asset_verification_scene.png`. The Military Radio slot remains empty.
Unity import and the test scene are recorded in the Phase 1 completion /
Phase 2 progress report.
