# LAST SIGNAL — file management guide and D25 after-action record

**Date:** 11 December 2026
**Root:** `/Users/ridma/University/Icbt HD/GAMORA 2026/LAST_SIGNAL/`
**Companion records:** `D25_STORAGE_AUDIT.md`, `D25_CLEANUP_MANIFEST.txt`,
`D25_VIDEO_PRESERVATION.md`

## 1. Folder architecture (authoritative)

```
LAST_SIGNAL/
├── UnityProject/                  ONLY Unity project (Assets, ProjectSettings, Packages)
│   ├── Assets/_Project/           game code, scenes, prefabs, Resources, Audio
│   └── Tools/                     build/audio generator scripts
├── Assets_Custom/                 Blender originals (Blender/) and exports (Exports/)
├── Assets_External/               third-party packs, each with its licence
├── Assets/                        shared imported assets (when used outside the project)
├── Documentation/                 all written records
│   ├── 01_Phase1 … 07_D25_Production   phase records (append-only history)
│   ├── 04_Audit/                  audits, evidence, manifests (authoritative)
│   ├── 05_Registers/              asset, audio, build, mission, character registers
│   ├── Final/                     owner-facing final documents
│   └── 07_D25_Production/wiki/    the 58 wiki pages + sidebar + footer
├── Builds/
│   ├── macOS/{Intel,AppleSilicon.noindex}/   current platform builds
│   ├── Windows/x64/                           current Windows build
│   ├── Release/                               ZIP packages, notes, checksum manifests
│   ├── Releases/D25/                          public release layout (docs only)
│   └── Archive.noindex/                       history: D24 builds, rollback install
├── Logos/                         studio, team and game branding
├── Project Reports/               DOCX / PDF / PPTX deliverables
├── Tools/                         health check + wiki publisher
└── NOTICE.md  README.md  SECURITY.md
```

Rules:

1. One Unity project only (`UnityProject/`). Never commit `Library/`, `Temp/`,
   `Obj/`, `Logs/` from inside it.
2. Phase folders under `Documentation/` are **append-only**. Corrections go in a
   new dated record, never by rewriting history.
3. Registers are the single source for asset counts and licences.
4. Builds live under `Builds/`; the release layout under `Builds/Releases/`
   mirrors the public release and never stores binaries.

## 2. Naming conventions

| Kind | Pattern | Example |
|---|---|---|
| Document | `D25_<SUBJECT>_<KIND>.md` | `D25_STORAGE_AUDIT.md` |
| Register | `<AREA>_REGISTER_D25.md` | `AUDIO_REGISTER_D25.md` |
| Evidence image | `<PHASE>_<SCENE>.png` | `D25_PLAY_ISLAND.png` |
| Audio | `<BUS>_<Name>[_<n>].wav` | `SFX_EnemyFootstep_2.wav` |
| Release package | `LAST_SIGNAL_D25_<platform>_<arch>.zip` | `LAST_SIGNAL_D25_macOS_Intel.zip` |
| Wiki page | `Title-With-Hyphens.md` | `Mission-M12-THE-FARADAY-POUCH.md` |

Case is significant on macOS/Linux; never rely on case-insensitive paths.

## 3. Dependency and licence records

- `NOTICE.md` — public summary, including the two Fab Standard License props that
  are **excluded** from the public source (Wooden Crate, Power Cable).
- `Documentation/05_Registers/ASSET_LICENCE_REGISTER_D25.md` — per-asset origin
  and licence.
- `Documentation/05_Registers/AUDIO_REGISTER_D25.md` — 119 original WAVs and the
  bus/wiring map; no sample library or extracted commercial audio.
- `Documentation/Assets/EXCLUDED_FAB_ASSETS_AND_INSTALL.md` — why the paid props
  are absent from the repository and how the finished game still contains them.
- GOV-09 military radio: **not acquired**, no licence; recorded as such.

## 4. Repeatable health check

```bash
"/Users/ridma/University/Icbt HD/GAMORA 2026/LAST_SIGNAL/Tools/health_check.sh"
```

Read-only. Verifies protected trees, installed app hash, git worktree and
`git fsck`, `git lfs fsck`, both D25 checksum manifests, the 119-file audio
library and free space; prints PASS/FAIL and exits non-zero on any failure.
Run it before every release and after every cleanup.

## 5. Safe-cleanup policy (enforced this pass)

1. **Inventory read-only first**, then classify KEEP / ARCHIVE / SAFE TO CLEAN /
   OWNER APPROVAL REQUIRED.
2. **Never** delete by name or wildcard. Delete by explicit path only.
3. Record every deleted path with byte size and SHA-256 prefix **before**
   removal (`D25_CLEANUP_MANIFEST.txt`).
4. Protect: source, Blender originals, Unity assets/`.meta`/scenes/scripts/
   prefabs, current release packages, D24/D25 evidence, registers, reports,
   `.git` + LFS, the installed app, and any sole copy or owner video.
5. Prefer deleting reproducible build/cache output over copying multi-GB
   backups.
6. Verify Unity, builds, git/LFS, hashes and the installed app afterwards.

## 6. Before / after storage comparison

| Measure | Before (11 Dec, pre-cleanup) | After | Change |
|---|---:|---:|---:|
| Project size | 41,220,544 KB (≈39.3 GiB) | 24,874,040 KB (≈23.7 GiB) at cleanup; 24.1 GiB settled | **−15.61 GB** |
| `Builds/` | 23 GB | 16 GB | −7 GB |
| `UnityProject/` | 7.9 GB | 3.0 GB | −4.9 GB |
| Free disk | 84 GB | 94 GB immediately after | +10 GB |
| D25 install snapshots | 14 × 761 MB | 1 × 761 MB (rollback) | −9.9 GB |

`UnityProject` is now 3.0 GB because the regenerable `Library` build caches were
cleared. The final rebuilds, re-zipping and new Git/LFS objects settled the
project at **24.1 GiB / 80 GB free**, a net **≈15.2 GiB** below the 39.3 GiB
baseline. One 949 MB `tmp_pack_*` from an interrupted diagnostic fetch was also
removed; both `git fsck` and `git lfs fsck` pass.

## 7. Every move, rename and deletion in this pass

**Moves (1):** the previously installed app was moved intact to
`Builds/Archive.noindex/D25_builds/LAST SIGNAL_pre_r13.app` before the verified
build replaced it at `/Applications/LAST SIGNAL.app`.

**Renames:** none.

**Deletions (256 paths, 15.61 GB):** itemised with path, byte size, SHA-256
prefix and reason in `Documentation/04_Audit/D25_CLEANUP_MANIFEST.txt` —
superseded D25 install snapshots, regenerable Unity caches (Bee,
PlayerDataCache, BuildHistory, BurstCache, ShaderCache), superseded logs and
four abandoned recorder-validation clips.

**Not deleted (owner approval required):** `Builds/Archive.noindex/Project_Builds`
(7.3 GB) and `Builds/Archive.noindex/D23` (780 MB).

**Preserved untouched:** source, Blender originals, Unity project, D24 builds,
release packages, `.git`/LFS, evidence, registers, the installed app and both
five-minute D25 captures.
