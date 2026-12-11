# LAST SIGNAL — D25 Storage Audit (read-only stage)

Date: 2026-12-11  
Root: `/Users/ridma/University/Icbt HD/GAMORA 2026/LAST_SIGNAL/`  
Method: `du`, `find`, SHA-256, `git status`, `git lfs ls-files`. No file was
changed or deleted during this stage.

## 1. Totals

| Measure | Value |
|---|---|
| Project total | **35 GB** |
| Free space on volume | 84 GB of 466 GB |
| Files (excluding `.git` internals, sample) | ~46,000 |
| Git-tracked files | 5,217 objects / 1.59 GiB pack |
| Git LFS files | 90 |
| Uncommitted changes at audit start | 175 paths |

The project is 35 GB, not >50 GB. The largest single cause is archived build
snapshots (21 GB), followed by the Unity import cache (6.6 GB).

## 2. Largest consumers (descending)

| Path | Size | Files | Classification |
|---|---:|---:|---|
| `Builds/Archive.noindex/D25_builds` | 10.0 GB | 14 app bundles | **SAFE TO CLEAN (all superseded); one install snapshot retained for rollback** |
| `Builds/Archive.noindex/Project_Builds` | 7.3 GB | D20–D22/Phase5–6 builds | OWNER APPROVAL REQUIRED |
| `UnityProject/Library` | 6.6 GB | 2,005 | SAFE TO CLEAN (regenerable cache) |
| `Builds/Archive.noindex/D24_builds` | 2.2 GB | 3 platform builds | KEEP (D24 evidence) |
| `.git` | 1.9 GB | pack + LFS | KEEP / PROTECTED |
| `Builds/Release` | 1.6 GB | 4 ZIPs + notes/checksums | KEEP (release artefacts) |
| `Assets_Custom/Blender` | 932 MB | `.blend` originals | KEEP / PROTECTED |
| `Builds/Archive.noindex/D23` | 780 MB | old build | OWNER APPROVAL REQUIRED |
| `Documentation/04_Audit/Evidence` | 555 MB | 305 PNG + logs | KEEP (verification evidence) |
| `Assets_Custom/Exports` | 319 MB | FBX/GLB exports | KEEP (source workflow) |
| `Logos` | 132 MB | branding sources | KEEP |
| `Project Reports` | 122 MB | DOCX/PDF/PPTX | KEEP (regenerate later) |
| `Documentation/06_D24_Release` | 89 MB | D24 release docs | KEEP |
| `Documentation/_backups` | 68 MB | pre-F01 backup | ARCHIVE |
| `Logs` + `UnityProject/Logs` | 29 MB | build/test logs | SAFE TO CLEAN except latest |

## 3. D25 archived installs (the main cleanup target)

`Builds/Archive.noindex/D25_builds` contains 14 copies of the macOS app
(~761 MB each). Binary SHA-256 prefixes:

| App | Binary SHA-256 (prefix) | Status |
|---|---|---|
| `LAST SIGNAL_pre_r2.app` | `c73624d20cadd200` | superseded |
| `LAST SIGNAL_pre_r2b.app` | `8573c85dd6f7d82e` | superseded |
| `LAST SIGNAL_pre_r3.app` | `59d581a824867efc` | superseded |
| `LAST SIGNAL_pre_r4.app` | `ae043cbdeffa3449` | superseded |
| `LAST SIGNAL_pre_r5.app` | `d0e8939ab90ca809` | superseded |
| `LAST SIGNAL_pre_r6.app` | `3addaecd01ad50b3` | superseded |
| `LAST SIGNAL_pre_r7.app` | `dd07ca72c0963545` | superseded |
| `LAST SIGNAL_pre_r8.app` | `a487f98e77a79def` | superseded |
| `LAST SIGNAL_pre_r9.app` | `a487f98e77a79def` | **byte-identical duplicate of r8** |
| `LAST SIGNAL_pre_r10.app` | `b6ad79ec1b0ab6cb` | superseded |
| `LAST SIGNAL_pre_r11.app` | `d67d40d546aaef33` | superseded |
| `LAST SIGNAL_pre_r12.app` | `3799717fcb52f29e` | superseded by the audio final (removed) |
| `LAST SIGNAL_prevlabel.app` | `cb65cdafb3608da4` | superseded |
| `macOS_Intel/` | build output copy | superseded |

Every entry is reproducible from Git plus a Unity build; none is referenced by
the release packages, checksums, Unity project or Blender workflow. The current
release builds and the installed `/Applications/LAST SIGNAL.app` are separate.

## 4. Duplicate candidates

- `pre_r8` and `pre_r9` have identical application binaries.
- The two owner-visible gameplay captures are **not** duplicates: 320.0 s and
  335.0 s, different SHA-256, different content.
- Two D25 wildlife calls (`WILD_Goat_1/2`) were generated with identical
  parameters; the generator has been corrected so the second call is pitched
  differently. No duplicate remains.
- Release ZIPs D24/D25 Windows have different SHA-256 values and different
  build roots; neither is a duplicate of the other.
- No `.blend`, FBX or Unity asset is proposed for deletion on the basis of a
  matching filename. Any future duplicate removal must pass SHA-256 plus a
  Unity/GUID reference check.

## 5. Protected content (never deleted)

- `UnityProject/Assets`, all `*.meta`, scenes, prefabs, scripts, ProjectSettings.
- `Assets_Custom/Blender` (107 `.blend`, 365.6 MB) and `Assets_Custom/Exports`.
- `Documentation/Final`, story/production bibles, D24/D25 evidence.
- `Builds/Release` current packages, `Builds/Archive.noindex/D24_builds`.
- `.git`, all LFS objects, `NOTICE.md`, licence/asset registers.
- `/Applications/LAST SIGNAL.app`.
- The owner's final five-minute gameplay video (not found inside the project;
  see the handoff report). No video file will be deleted without confirmation.

## 6. Proposed cleanup (Stage 2 classification)

**SAFE TO CLEAN after verification**

1. All superseded D25 app snapshots listed in §3, retaining one rollback install.
2. `UnityProject/Library` after the final build and test pass; Unity rebuilds it.
3. Old logs in `Logs/` and `UnityProject/Logs/` except the final D25 build/test
   logs.

**OWNER APPROVAL REQUIRED**

- `Builds/Archive.noindex/Project_Builds` (7.3 GB, D20–D22/Phase5–6 builds).
- `Builds/Archive.noindex/D23` (780 MB).
- Either D25 gameplay capture if the owner intended one to be the final video.

**ARCHIVE (keep)**

- `Documentation/_backups`, D24 build archives, D24 Windows ZIP.

## 7. Measured cleanup result

Executed 2026-12-11 after all three final builds were produced and the Intel
build passed 39/39 runtime checks. Manifest:
`Documentation/04_Audit/D25_CLEANUP_MANIFEST.txt` (256 recorded paths, original
path, bytes and SHA-256 prefix for files).

| Category | Files | Reclaimed |
|---|---:|---:|
| Superseded D25 app snapshots (kept `pre_r13`) | 14 | 10,650.6 MB |
| Unity build artefacts (`Library/Bee`) | 1 | 2,312.0 MB |
| Player build cache | 1 | 1,492.4 MB |
| Old build history | 1 | 1,185.9 MB |
| Burst cache | 1 | 219.6 MB |
| Shader cache | 1 | 73.9 MB |
| Superseded build/test logs | 143 | 22.0 MB |
| Superseded editor logs | 90 | 7.1 MB |
| Abandoned recorder validation captures | 4 | 17.2 MB |
| **Total** | **256** | **15.61 GB (15.59 GiB)** |

Project before: 41,220,544 KB (~39.3 GiB). After: 24,874,040 KB (~23.7 GiB).
Free space rose from 84 GB to 94 GB.

No OWNER APPROVAL REQUIRED item was deleted. `Project_Builds`, `D23`,
`D24_builds`, the release ZIPs, `pre_r13`, `Documentation/04_Audit/Evidence`,
`Documentation/Final`, the Blender sources, the Unity project and `.git` were
untouched. The two D25 test captures (320 s and 335 s) were preserved at cleanup
time and later deleted under explicit owner approval on 11 December 2026
(1,843,936,474 bytes; see `D25_VIDEO_PRESERVATION.md`).

## 8. Verification after cleanup

- The three final builds were produced immediately before cleanup and their
  binaries were hashed; cleaning only caches/logs/superseded installs cannot
  change build contents.
- `-verifyD25Play` on the installed Intel build: **39 passed, 0 failed**.
- Suite reruns: D25, D24, Startup and D23 (see the handoff report for exact
  totals).
- `git status`, `git lfs fsck`, remote LFS check and release ZIP re-hash are in
  the handoff report.
- `/Applications/LAST SIGNAL.app` exists and its binary SHA-256 is
  `8b75cc1106a34c235ddd7f843c80ff74fc29de7ae55e060296355a5f4cbc7ef1`.
- Protected-path existence was re-checked after cleanup.

### 8.1 Final reconciled state (11 December, after the last builds)

The cleanup measurement above (23.7 GiB) was taken immediately after deletion.
The final rebuild of three players, the re-zipping of the release packages, the
new audio assets and the new Git/LFS objects then added roughly 1 GiB, so the
settled figure is:

| Measure | Value |
|---|---:|
| Project after everything | 24,220,444 KB (≈24.1 GiB) |
| `Builds/` | 16 GB |
| `UnityProject/` | 3.0 GB |
| `Documentation/` | 942 MB |
| `.git` (objects 1.7 GB + LFS 392 MB) | 2.1 GB |
| Free disk | 80 GB |

Net reduction from the audited 39.3 GiB baseline: **≈15.2 GiB**. A final scan
also removed a 994,779,147-byte `tmp_pack_2QwGCO` left in
`.git/objects/pack/` by the interrupted diagnostic fetch; `git fsck` and
`git lfs fsck` both pass afterwards.
