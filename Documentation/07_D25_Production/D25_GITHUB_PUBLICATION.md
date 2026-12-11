# D25 GitHub Publication Report

**Updated:** 11 December 2026
**Repository:** https://github.com/Ridma-kithara/LAST-SIGNAL
**Owner:** `Ridma-kithara`
**Visibility:** **PUBLIC** (`private: false`, `visibility: public`, `has_wiki: true`)
**Default branch:** `main` (live tip: `git ls-remote origin refs/heads/main`)
**Tag:** `D25` (annotated; live value: `git ls-remote origin refs/tags/D25`)

---

## 1. What is published

| Item | Location | Status |
|---|---|---|
| D25 source, scripts, scenes, prefabs, materials, `.meta` | `UnityProject/` | Published |
| Audio completion code (`AudioListenerGuard`, director, wiring) | `UnityProject/Assets/_Project/Scripts/Audio/` | Published |
| 44 new original WAVs + generators | `Resources/Audio/`, `Tools/Audio/` | Published (LFS) |
| Blender sources (107 `.blend`) | `Assets_Custom/Blender/` | Published |
| Exports and textures | `Assets/`, `Assets_Custom/Exports/` | Published |
| Documentation, registers, audits, evidence | `Documentation/` | Published |
| Wiki Markdown source (55 public pages + sidebar/footer) | `Documentation/07_D25_Production/wiki/` | Published as source; live wiki blocked (see §5) |
| Report set | `Project Reports/` (DOCX, PDF, PPTX) | Published, regenerated 11 Dec |
| Release layout, build notes, checksums | `Builds/Releases/D25/` | Published |
| Player packages | GitHub D25 release assets | **Published, digest-verified (§4)** |

## 2. History rewrite (approved Fab purge)

The one previously approved force-push replaced the remote history that still
contained the Fab Standard License props. The rewrite was prepared earlier with a
local backup; this pass re-pointed the remote refs:

```
LFS upload          137/137 objects, 393 MB
main                2e7c404 → fae2da8  (forced update)
tag D25             216e6be → 1d0975b  (forced update)
main                fae2da8 → b9ea75f → 9a6805f → 8be30d6  (docs commits)
tag D25             1d0975b → … → e814158  (moved to the final tip)
```

No paid asset is tracked: `git ls-files` matches only
`Documentation/Assets/EXCLUDED_FAB_ASSETS_AND_INSTALL.md` for Fab-related names.

## 3. Verification performed

| Check | Result |
|---|---|
| Anonymous API visibility | `private: false`, `visibility: public` |
| Anonymous repository page | HTTP 200 |
| Anonymous README | HTTP 200, current text served |
| Anonymous `AUDIO_REGISTER_D25.md` | HTTP 200, "119 WAV assets" |
| Anonymous `AudioListenerGuard.cs` | HTTP 200 |
| Anonymous D25 release page | HTTP 200 |
| Git LFS objects | 140 tracked (90 existing + 50 new) |
| Remote LFS batch for a new cue | `HTTP 200`, oid `6e26591cf892…`, 3,528,044 B, download href present |
| Secret scan of every changed text file | no tokens, keys or passwords |
| Owner video uploaded | **no** |
| Wiki feature | enabled, public; wiki repo not yet created by GitHub (§5) |

## 4. Release assets

Local packages are complete and checksum-verified (**3/3 OK**):

| Asset | Bytes | SHA-256 |
|---|---:|---|
| `LAST_SIGNAL_D25_macOS_Intel.zip` | 443,724,749 | `29f26ca59dca41776030556837e5d3ddef68e34a892dd9b6b8919ec6ce98c987` |
| `LAST_SIGNAL_D25_macOS_AppleSilicon.zip` | 440,622,001 | `2738130e0bef4999f9c1a5ba2c43b5f59270b00b985af878d74d5d8d97977717` |
| `LAST_SIGNAL_D25_Windows_x64.zip` | 450,827,217 | `7779120e4cd3ccb2d6bb833dc88fb1459838c85c61ce1b55de22bf1e8a50c21c` |
| `D25_RELEASE_ASSETS_SHA256.txt` | 301 | see file |
| `BUILD_NOTES_D25.md` | — | see file |

The upload used `Tools/upload_release_assets.sh`; the link sustained ≈900 KB/s and
each package took about eight minutes. Two small text assets were re-posted with
an explicit content type after the script's `application/zip` type returned 422;
all five assets are now present.

### 4.1 Remote state — uploaded and digest-verified

Every asset reached `state: uploaded`, and GitHub's own `digest` field matches
the local SHA-256 exactly:

| Asset | Bytes | Remote digest |
|---|---:|---|
| `LAST_SIGNAL_D25_macOS_Intel.zip` | 443,724,749 | `sha256:29f26ca5…c987` |
| `LAST_SIGNAL_D25_macOS_AppleSilicon.zip` | 440,622,001 | `sha256:2738130e…7717` |
| `LAST_SIGNAL_D25_Windows_x64.zip` | 450,827,217 | `sha256:7779120e…c21c` |
| `D25_RELEASE_ASSETS_SHA256.txt` | 301 | `sha256:04a1a462…f555` |
| `BUILD_NOTES_D25.md` | 2,321 | `sha256:7524b63d…3f0b` |

Anonymous ranged download of the Intel package and the build notes returned
`HTTP 206`, so the assets are publicly reachable without authentication. The
release `475536803` (tag `D25`) now lists all five assets.

## 5. Wiki

The repository wiki is enabled and public, but GitHub creates the wiki git
repository only when a signed-in user saves the first page; there is no wiki REST
or GraphQL endpoint, and this machine has no signed-in GitHub web session.
`Tools/publish_wiki.sh` publishes all 55 pages in one command once that page
exists. Full evidence: `D25_WIKI_PUBLICATION.md`.

## 6. What is not in the repository

| Excluded | Reason |
|---|---|
| `UnityProject/Library/`, `Temp/`, `Obj/`, `Logs/` | Unity caches |
| `_backups/`, `*.blend1` | local autosave copies |
| `Builds/` player trees | 2.3 GB; published as release assets (100 MB blob limit, LFS quota) |
| Fab Standard License props | licence forbids redistribution |
| GOV-09 Military Radio | never acquired; no licence |
| Credentials, tokens, keys | scanned; never present |
| Owner gameplay video | not uploaded, per instruction |
