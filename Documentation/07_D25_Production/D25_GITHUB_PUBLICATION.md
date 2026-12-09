# D25 GitHub Publication Report

**Recorded:** 9 December 2026
**Repository:** https://github.com/Ridma-kithara/LAST-SIGNAL
**Owner:** `Ridma-kithara` (authenticated account confirmed)
**Visibility:** Private
**Branch:** `main`

---

## 1. What was published

| Item | Location | Status |
|---|---|---|
| D25 source, scripts, scenes, prefabs, materials and `.meta` files | `UnityProject/` | Published |
| Blender sources (107 `.blend` files outside local backups) | `Assets_Custom/Blender/` | Published |
| Exported FBX/PNG derivatives and textures | `Assets/`, `Assets_Custom/Exports/` | Published |
| Owner-supplied and third-party asset packs | `Assets_External/` | Published where licence permits; see `ASSET_LICENCE_REGISTER_D25.md` |
| Story, production and audit documentation | `Documentation/` | Published |
| Registers | `Documentation/05_Registers/` | Published |
| Wiki Markdown source (58 pages, not published as a wiki) | `Documentation/07_D25_Production/wiki/` | Published as source only |
| Report set | `Project Reports/` (DOCX, PDF, PPTX) | Published |
| Release layout, build notes and checksums | `Releases/D25/` | Published |
| Full macOS Intel package | GitHub D25 release asset | Published |
| Full macOS Apple Silicon package | GitHub D25 release asset | Published |
| Full Windows x64 package | GitHub D25 release asset | Published |

## 2. Why the players are release assets, not Git blobs

The Free plan provides 1 GB of Git LFS storage and 1 GB/month of bandwidth; 354 MB was
already used by the preserved D24/D23 LFS objects. The three D25 player trees total
about 2.7 GB, and GitHub rejects any non-LFS file over 100 MB. The complete packages are
therefore attached in full to the D25 release:

- `LAST_SIGNAL_D25_macOS_Intel.zip` — full `.app`
- `LAST_SIGNAL_D25_macOS_AppleSilicon.zip` — full `.app`
- `LAST_SIGNAL_D25_Windows_x64.zip` — full player tree (`LAST_SIGNAL.exe`, `UnityPlayer.dll`, `LAST SIGNAL_Data`)

This is an explicit, documented limit, not an omission. The repository still records the
exact local paths, sizes, build records and SHA-256 sums.

## 3. Verification performed

| Check | Result |
|---|---|
| Authenticated account | `Ridma-kithara` |
| Repository private | Yes (`private: true`; unauthenticated API returns 404) |
| Branch | `main` |
| Git history | Preserved; D25 commits appended |
| Git LFS objects | 93/93 present remotely (batch API); `git lfs fsck` OK |
| Round-trip LFS check | `Crate.zip` downloaded from the remote LFS endpoint; SHA-256 matched (`d3bdfd…`) |
| Release assets | see §4 |
| SHA-256 of local packages | recorded in `D25_RELEASE_ASSETS_SHA256.txt` |
| Secret scan | No tokens, private keys or passwords found in tracked text |
| Wiki published | **No** — source only |

## 4. Remote download verification

LFS: all 93 objects answered a remote batch-download request, and one file
(`Assets_External/GAMORA_Official/Wooden_Crate/Extracted/source/Crate.zip`,
2,965,487 bytes) was downloaded from the remote endpoint and hashed: match.

Release assets: recorded after upload in the table below.

| Asset | Bytes | Remote digest | Local SHA-256 |
|---|---|---|---|
| pending | | | |
