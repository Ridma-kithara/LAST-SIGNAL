# P01-VIS — Controlled requirement reissue record v1.0

| Field | Value |
|---|---|
| Date | 5 December 2026 |
| Authority | `P01_VIS_OWNER_AUTHORIZATION_v1.0.md` |
| Scope | `CHR-01`, `CHR-02`, `CHR-03`, `CHR-24`, `CHR-26` only |
| Source dataset | v1.4 (`562f130ab5ccc33cb38d495303ab8623737a9e91da72e9804d70c8efb0a2b27f` JSON, `7504cb9842280f9a49dcc241feaefc341add4fe6470d5f1e2a2bd3792482e333` CSV) |
| Reissued dataset | v1.5 (`fa71a2a1aadab860dd563641e70533c5ac772ab744ca32251edb7fb4ad001b6a` JSON, `80bb15a91d883ef5d81ea59e119df59ae20ecbe79f6ce0f817dea6680ff1dacb` CSV) |
| Backups | `_backups/p01_vis_reissue_20261205_161255/` |

## 1. Status changes

| Row | v1.4 status | v1.5 status | Basis |
|---|---|---|---|
| `CHR-01` | `REQUIRES_VISUAL_QUALITY_UPGRADE` | `PARTIALLY_IMPLEMENTED` | All numeric G.2.1 budgets met and all gates pass; photoreal visual acceptance still open. |
| `CHR-02` | `PARTIALLY_IMPLEMENTED` | `VERIFIED_COMPLETE` | 180 bones, valid Humanoid, 9 clips, 6 hit volumes, retarget verified, tests and smoke pass. |
| `CHR-03` | `NOT_IMPLEMENTED` | `VERIFIED_COMPLETE` | 40 shapes, viseme controller, lip-sync controller, PlayMode tests pass. |
| `CHR-24` | `NOT_IMPLEMENTED` | `REQUIRES_OWNER_APPROVAL` | Shared shader implemented, used and tested; no owner sign-off recorded. |
| `CHR-26` | `PARTIALLY_IMPLEMENTED` | `PARTIALLY_IMPLEMENTED` | Rowan now has four LODs; named-NPC LOD sets absent. Evidence updated only. |

Resulting counts (329 rows): `VERIFIED_COMPLETE` 51, `PARTIALLY_IMPLEMENTED` 89,
`NOT_IMPLEMENTED` 157, `REQUIRES_VISUAL_QUALITY_UPGRADE` 23,
`REQUIRES_FUNCTIONAL_VERIFICATION` 2, `BLOCKED` 4,
`REQUIRES_OWNER_APPROVAL` 2, `SOURCE_NOT_AVAILABLE` 1.

## 2. Verification of the edit

A structural diff against the v1.4 backup shows exactly five changed rows and
no added or removed rows. Only `status`, `evidence`, `gap`, `current` and
`target` changed. Every other row is identical. The CSV and JSON were updated
from the same source data and agree on the five rows.

## 3. Evidence used

- `P01_EVIDENCE_REPORT_v1.1.md`
- `Assets_Custom/Exports/P01_CHARACTER_VALIDATION.txt` (0 failures)
- `Documentation/04_Audit/PHASE_5_VALIDATION_REPORT.txt` (160/0)
- `Documentation/04_Audit/Evidence/P01/engine/P01_EDITMODE_RESULTS.xml` (89/89)
- `Documentation/04_Audit/Evidence/P01/engine/P01_PLAYMODE_RESULTS.xml` (35/35)
- `Documentation/04_Audit/P01_BUILD_REPORT.json` (Succeeded)
- `Documentation/04_Audit/Evidence/P01/player/P01_MACOS_SMOKE.log` (exit 0)
- Six in-engine `P01_ENGINE_*.png` views with 0 bright-teal artefact pixels

## 4. Preserved items

Story Bible v1.5, Production Bible v1.3, official asset register v1.1,
`Island_Phase6.unity`, `Island_Phase5.unity`, all other requirement rows,
Bibles, save schema and unrelated systems are unchanged. P02–P23 were not
started. The P01 v1.0 evidence report and manifest remain on disk.
