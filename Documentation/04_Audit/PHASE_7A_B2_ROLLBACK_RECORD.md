# LAST SIGNAL — PHASE 7A B2 ROLLBACK RECORD

| Field | Value |
|---|---|
| Project | LAST SIGNAL |
| Team | NEXUS FORGE |
| Studio | RK VANTAGE GAMES |
| Competition | GAMORA 2026 |
| Document ID | GAMORA-7A-B2-ROLLBACK-001 |
| Version | 1.0 |
| Date of record | 4 December 2026 |
| Status | **VERIFIED ROLLBACK POINT — NOT EXERCISED** |
| Scope | Pre-B2 Unity source/assets, audit documentation and custom asset sources |
| Classification | Internal competition record |

## 1. Purpose

This record identifies the verified rollback point created before the first B2
edit, states what it covers and defines the restore procedure. The point was
created and verified but has **not** been exercised, because B2 passed its gates.

No Git repository exists at the project root or at `UnityProject`. Rollback
therefore relies on the verified archives, not on commits, resets or checkouts.

## 2. Rollback point

| Item | Value |
|---|---|
| Archive | `_backups/phase7a_b2_pre_20261203_180529.tar.gz` |
| Created | 3 December 2026, 18:05:29 local record time |
| Format | gzip-compressed tar archive |
| Size | 1,176,769,278 bytes (1.18 GB) |
| Entries | 2,351 |
| SHA-256 | `aefac541e55e2e24f1dba2a4a7b4761b4465e2d9717a5d7cc3e60a1d05a88553` |
| Gzip integrity | `gzip -t` passed |
| Status | Verified, retained, not exercised |

## 3. Coverage

| Top-level path | Covered |
|---|---|
| `UnityProject/Assets` | Yes — full source, scenes, prefabs, data, art and scripts |
| `UnityProject/Packages` | Yes |
| `UnityProject/ProjectSettings` | Yes |
| `Documentation/04_Audit` | Yes — audit records and Phase 7A evidence |
| `Assets_Custom/Blender` | Yes — original Blender sources |
| `Assets_Custom/Exports` | Yes |
| `Assets_Custom/Previews` | Yes |

Excluded by design:

| Path | Reason |
|---|---|
| `Builds` | Reproducible from source; not a source artifact |
| `UnityProject/Library`, `Temp`, `Logs`, `obj` | Generated caches |
| `_backups` | Avoids nested archives |
| `Documentation` outside `04_Audit` | Bibles and other sections were unchanged and are not part of the B2 edit surface |
| OS/editor user data | Outside the controlled project |

## 4. Verification inside the archive

| Artifact | Pre-B2 value | Result |
|---|---|---|
| `REQUIREMENT_DATASET.json` | `52af6583…dc2b` | Matches current v1.1 |
| `REQUIREMENT_DATASET.csv` | `47f9fc9f…ccf8` | Matches current v1.1 |
| `Assets/Scenes/Island_Phase6.unity` | `d32feab53082a889fef43f6d52aa175449286978360d59782280db4bd27632d2` | Preserved pre-repair scene |
| `Art/Custom/Materials/Phase4_Sky.mat` | `dafe266986f33534fd397895d373f55caab7c4d50b4f0396eddc8fc614f57a65` | Preserved pre-drift material |
| `Scripts/Phase6/MultitoolService.cs` | `c9a0ce9c1ae6c5cbb2c71b0825261865a6025f68d5b53e3fa72ef177b32f6d3a` | Pre-event-bus source |
| `Scripts/Phase6/MissionService.cs` | `a65648fc60a07ecfc7bfe0eef69f86af83c50885f97ab600037a56d1c07b754c` | Pre-event-bus source |
| Scene GUID | `08c812a5cdea347e881733bd12a5e396` | Preserved in the archive |

The archive represents **B1 reissued and B2 not started**. Restoring it does not
undo the owner-authorized B1 four-row reissue; dataset v1.1 is inside the
archive.

## 5. Pre-B1 archive preservation

| Item | Value |
|---|---|
| Archive | `_backups/phase7a_b1_pre_20261203_165116.tar.gz` |
| Size | 166,771,260 bytes |
| Entries | 771 |
| SHA-256 | `1c9d140d4d75a1f4cb6a50ad5cfdbbccb589a5060f9f4166c117140af14c293e` |
| Gzip integrity | `gzip -t` passed |
| State | Present and untouched |

The pre-B1 archive must not be removed. It remains the fallback before the D2
reissue.

## 6. Restore procedure

1. Stop Unity, the built player and any background import/test process.
2. Verify the archive:
   `shasum -a 256 _backups/phase7a_b2_pre_20261203_180529.tar.gz`
   and compare with the value above.
3. Verify gzip integrity:
   `gzip -t _backups/phase7a_b2_pre_20261203_180529.tar.gz`.
4. Extract to a clean staging directory first, for example
   `_restore/phase7a_b2_pre/`, rather than directly over the live tree.
5. Compare the staged dataset, scene, sky material and key scripts with the
   hashes in section 4.
6. Restore the covered paths into the project. Preserve the current `_backups`
   directory and the B1 archive.
7. Remove the generated `UnityProject/Library` cache or allow Unity to rebuild it.
8. Reopen the project with Unity 6000.6.7f1, run the EditMode and PlayMode suites
   and the Phase 6 validation before resuming any implementation.
9. Re-verify the protected-source hashes after restore.
10. Record the restore event and the operator in the audit record.

## 7. Current disposition

| Item | State |
|---|---|
| B2 implementation | Passed its gates; rollback not required |
| Rollback point | Verified and retained |
| B1 archive | Verified and retained |
| B2 dataset reissue | Not performed |
| Owner acceptance (D7/D8) | Open |
| Next authorized work | None until the owner records a decision |

No restore was executed during this run. The record exists so that a failed or
rejected B2 result can be reversed to the verified pre-B2 state without losing
the B1 reissue.
