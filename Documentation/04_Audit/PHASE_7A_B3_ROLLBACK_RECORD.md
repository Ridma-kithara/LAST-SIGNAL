# LAST SIGNAL — PHASE 7A B3 ROLLBACK RECORD

| Field | Value |
|---|---|
| Project | LAST SIGNAL |
| Team | NEXUS FORGE |
| Studio | RK VANTAGE GAMES |
| Competition | GAMORA 2026 |
| Document ID | GAMORA-7A-B3-ROLLBACK-001 |
| Version | 1.0 |
| Date of record | 4 December 2026 |
| Status | **POST-B3 RECOVERY ARCHIVE VERIFIED — PRE-B3 BYTE-IDENTICAL SCENE ABSENT** |
| Scope | B3 source, scene, catalogue, evidence, publications and audit records |
| Classification | Internal competition record |

## 1. Purpose

This record states the rollback and recovery position after B3. No Git repository
exists at the project root or at `UnityProject`, so recovery relies on verified
tar archives and recorded hashes, not commits, resets or checkouts.

Two facts must be kept separate:

1. A **verified post-B3 implementation recovery archive** exists and contains
   the exact B3 scene, source, catalogue, publication and evidence state at
   archive time.
2. No **byte-identical pre-B3 source/scene archive** exists. The B2 final scene
   hash is known, but the B2 final scene bytes were not retained before B3
   wiring changed them.

The run therefore cannot claim a byte-exact rollback to the pre-B3 tree. It can
restore the verified post-B3 implementation state, and it can restore the older
B2/pre-B2 archives with the coverage limits stated below.

## 2. Post-B3 recovery archive

| Item | Value |
|---|---|
| Archive | `_backups/phase7a_b3_post_20261204_143414.tar.gz` |
| Created | 4 December 2026, 14:34:14 local record time |
| Format | gzip-compressed tar archive |
| Size | 1,196,466,240 bytes (1.1 GB) |
| Entries | 2,574 |
| SHA-256 | `bee56ef00b93a026a16894d0a8c61bfaccfc1f42296000906c9bea052cf256af` |
| Gzip integrity | `gzip -t` passed |
| Status | Verified, retained; extraction checks performed; not used for a rollback |

### 2.1 Coverage

| Top-level path | Covered |
|---|---|
| `UnityProject/Assets` | Yes — full source, scenes, prefabs, data, art and scripts |
| `UnityProject/Packages` | Yes |
| `UnityProject/ProjectSettings` | Yes |
| `Documentation/02_Story_Bible` | Yes — protected source copy |
| `Documentation/03_Production_Bible` | Yes — v1.3, v1.4 and part sources |
| `Documentation/Assets` | Yes — register v1.0 and v1.1 |
| `Documentation/04_Audit` | Yes — audit records and Phase 7A evidence |
| `Assets_Custom` | Yes — Blender, exports and previews |

Excluded by design:

| Path | Reason |
|---|---|
| `Builds` | Reproducible from source; not a source artifact |
| `UnityProject/Library`, `Temp`, `Logs`, `obj` | Generated caches |
| `_backups` | Avoids nested archives |
| `.DS_Store` | OS metadata |

The final close-out documents written after the archive time — gate status v1.3,
progress summary v1.3, stop notice v1.3, the dataset status-change proposal, the
evidence index and this record — are not inside the archive. Their authoritative
hashes are in the final B3 manifest. The archive remains the B3 source, scene,
catalogue and publication recovery point.

### 2.2 Verification inside the archive

The following files were extracted from the archive to a clean staging directory
and hashed. Each matched the live value recorded in the B3 evidence set.

| Artifact | SHA-256 | Result |
|---|---|---|
| `UnityProject/Assets/_Project/Scenes/Island_Phase6.unity` | `30cde905df7d0feab2985acd852c4c52e95043f4ec93dad7fd90e6b694397d0f` | Matches live B3 scene |
| `UnityProject/Assets/_Project/Data/Items/Phase6ContentCatalog.asset` | `4ce2220f64a21d2177c8d9f9d93d02eeeb5029b50cbd2b6bad918161715e821e` | Matches live catalogue |
| `UnityProject/Assets/_Project/Art/Custom/Materials/Phase4_Sky.mat` | `dafe266986f33534fd397895d373f55caab7c4d50b4f0396eddc8fc614f57a65` | Matches canonical material |
| `Documentation/03_Production_Bible/LAST_SIGNAL_Production_Implementation_Bible_Part_2_v1.4.md` | `bad103fc6622440c8441674783518501a3fa46da738e18e9700f6192908eaeb0` | Matches published v1.4 |
| `Documentation/Assets/GAMORA_Official_Asset_Register_v1.1.md` | `d8489e58a14c21807361d4dbdbd3149c75ffae3072df5f914874f6fe1fcfdee8` | Matches published v1.1 |
| `Documentation/04_Audit/Evidence/Master/REQUIREMENT_DATASET.json` | `7ee2232471278e46f078bb74cfea846112e1701a5fe0d95b4530e5e74bfc4bea` | Matches v1.2 dataset |
| `Documentation/02_Story_Bible/LAST_SIGNAL_Story_Bible_Part_1_v1.5.md` | `c38b8ba64ab0a75b5b8351bfeddba93c13d599885582109ecc2644c225d726b5` | Matches protected Story Bible |

The archive contains the published v1.4/register v1.1 and the unchanged v1.3/
register v1.0, so it is a full post-B3 publication recovery point.

## 3. Pre-B3 baseline gap

| Item | Value |
|---|---|
| B2 final scene path | `UnityProject/Assets/_Project/Scenes/Island_Phase6.unity` |
| B2 final scene SHA-256 | `e03b6160af6dea2acc64833a4a6e2a64a67a0a0d0f7b1517dff43a4519ca9b9c` |
| B2 manifest | `Documentation/04_Audit/Evidence/Phase7A/PHASE_7A_B2_SHA256_MANIFEST.txt` |
| Retained pre-B3 copy of that exact scene | **No** |
| B3 scene SHA-256 | `30cde905df7d0feab2985acd852c4c52e95043f4ec93dad7fd90e6b694397d0f` |

The B2 reissue pre-archive
`_backups/phase7a_b2_reissue_pre_20261204_044415.tar.gz` is a
**documentation-only** archive. It contains no `Island_Phase6.unity` entry. It
cannot restore the B2 scene.

The older pre-B2 archive
`_backups/phase7a_b2_pre_20261203_180529.tar.gz` contains a scene at the older
path `UnityProject/Assets/Scenes/Island_Phase6.unity` with SHA-256
`d32feab53082a889fef43f6d52aa175449286978360d59782280db4bd27632d2`. That is
the pre-B2 scene, not the B2 final scene, and it is not byte-identical to the
pre-B3 playable scene.

Consequences:

- A restore of the pre-B2 archive would also roll back the B2 implementation and
  the B2 dataset reissue. It is a last-resort fallback, not a B3-only rollback.
- A restore of the post-B3 archive restores the current B3 state, not the pre-B3
  state.
- The B2 manifest remains the authoritative hash record of the B2 final files.
  It is a historical pre-B3 snapshot and must not be treated as still verifying
  files that B3 intentionally changed.
- The B3 change set against the B2 manifest is recorded in
  `Documentation/04_Audit/Evidence/Phase7A/PHASE_7A_B3_CHANGE_SET.txt`:
  518 of 533 B2-manifest entries unchanged, 15 differ, 0 missing. The differing
  entries include the scene, catalogue, five scripts, one EditMode test file, the
  dataset JSON/CSV and five audit records. The comparison is cumulative since
  the B2 manifest snapshot; it is not a claim that every difference was
  introduced by B3.

## 4. Other retained archives

| Archive | SHA-256 | State |
|---|---|---|
| `_backups/phase7a_b1_pre_20261203_165116.tar.gz` | `1c9d140d4d75a1f4cb6a50ad5cfdbbccb589a5060f9f4166c117140af14c293e` | Present, untouched |
| `_backups/phase7a_b2_pre_20261203_180529.tar.gz` | `aefac541e55e2e24f1dba2a4a7b4761b4465e2d9717a5d7cc3e60a1d05a88553` | Present, untouched |
| `_backups/phase7a_b2_reissue_pre_20261204_044415.tar.gz` | `9195d0d804e6dfeee449521546258e182357fe705eeb0b7eea1622714344619b` | Present, documentation-only |
| `_backups/phase7a_b3_post_20261204_143414.tar.gz` | `bee56ef00b93a026a16894d0a8c61bfaccfc1f42296000906c9bea052cf256af` | Present, post-B3 recovery |

The B1, B2 and B2 reissue archives must not be removed. The post-B3 archive is
the current implementation recovery point and must not be removed before the
owner accepts or rejects B3.

## 5. Restore procedure

### 5.1 Restore the post-B3 state

1. Stop Unity, the built player and any background import/test process.
2. Verify the archive:
   `shasum -a 256 _backups/phase7a_b3_post_20261204_143414.tar.gz`
   and compare with `bee56ef0…56af`.
3. Verify gzip integrity:
   `gzip -t _backups/phase7a_b3_post_20261204_143414.tar.gz`.
4. Extract to a clean staging directory first, for example
   `_restore/phase7a_b3_post/`, rather than directly over the live tree.
5. Compare the staged scene, catalogue, sky material, dataset, PB v1.4 and
   register v1.1 with the hashes in section 2.2.
6. Restore the covered paths into the project. Preserve `_backups` and the B1,
   B2 and B2 reissue archives.
7. Remove the generated `UnityProject/Library` cache or allow Unity to rebuild it.
8. Reopen with Unity 6000.6.7f1, run the EditMode and PlayMode suites and the
   Phase 6 validation before resuming work.
9. Re-verify the protected-source hashes after restore.
10. Record the restore event and the operator in the audit record.

### 5.2 Restore the pre-B2 fallback

Only use this if the owner rejects both B2 and B3 and accepts losing the B2
implementation and dataset v1.2:

1. Verify `_backups/phase7a_b2_pre_20261203_180529.tar.gz` at
   `aefac541…8553`.
2. Stage and compare the dataset v1.1, the pre-B2 scene `d32feab5…32d2`, the sky
   material `dafe2669…7a65` and the pre-event-bus scripts listed in
   `PHASE_7A_B2_ROLLBACK_RECORD.md`.
3. Restore, rebuild `Library`, rerun the B1 tests and Phase 6 validation, and
   record the rollback.

This fallback does **not** restore the B2 final scene. It restores the pre-B2
state, which is a different baseline.

## 6. Current disposition

| Item | State |
|---|---|
| B3 implementation | Verified; awaiting owner acceptance |
| Post-B3 recovery archive | Verified and retained |
| Exact pre-B3 scene/source rollback point | **Absent**; gap documented |
| B2 final scene hash | Known (`e03b6160…b9c`); bytes not retained |
| Pre-B2 fallback archive | Verified and retained |
| B1 and B2 archives | Verified and retained |
| Restore exercised | No |
| Dataset reissue | Not performed |

No restore was executed during this run. This record exists so that the owner can
see exactly what can and cannot be reversed before deciding on B3 acceptance and
any later reissue.
