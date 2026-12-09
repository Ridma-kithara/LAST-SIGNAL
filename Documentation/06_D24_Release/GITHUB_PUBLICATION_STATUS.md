# GitHub publication status

**Recorded:** 9 December 2026, 13:50 IST

## Repository

| Field | Value |
|---|---|
| URL | https://github.com/Ridma-kithara/LAST-SIGNAL |
| Owner | `Ridma-kithara` |
| Name | `LAST-SIGNAL` |
| Visibility | **Private** |
| Default branch | `main` |
| Head commit | `9a882ba8565e` — "docs: mark the preserved D22 manifest as a historical record" |
| Commits on `main` | 6 (base import `04184f9`, then `efa6f5d`, `958c024`, `049d2cf`, `86db7d6`, `9a882ba`) |
| Files in the tree | 5,009 |
| Languages reported | C# 2,510,354 B · Python 809,699 B · ShaderLab 56,792 B |
| README | Renders as GitHub HTML (39,380 B), H1 "LAST SIGNAL", consolidated layout documented |
| Wiki | **Unavailable** — see below |

## Git LFS

| Check | Result |
|---|---|
| Tracked patterns | `*.unity`, `*.zip`, `*.wav`, `*.mp4`, `*.exr`, `*.psd`, `*.tif` |
| LFS files | 93 (97 object references) |
| Uploaded volume | 371 MB |
| Objects missing on the remote | **0** |
| Round-trip check | `MUS_Ending.wav` downloaded through the batch API — 2,469,644 bytes, SHA-256 equals the recorded OID `e83e21e9…8505a7` |
| Pointer check | `Island_Phase5.unity` on the remote is a valid `version https://git-lfs.github.com/spec/v1` pointer (65,296,544 B object) |

Blender `.blend` sources stay in the standard object store, as planned, to preserve LFS quota
headroom.

## What the push required

The first attempts ran on a slow mobile link and did not complete. After the network changed,
the pack uploaded at ~0.9–1.0 MB/s. GitHub then rejected the first successful pack transfer
with **GH008** because three LFS objects (the prologue teaser MP4 and the Phase 4 / Phase 5
Unity scenes) had not reached the LFS store before the Git pack was checked. The fix was to
upload them directly:

```bash
git lfs push --all origin      # 90 objects, 371 MB
git push -u origin main        # accepted, main created
```

This is recorded so the sequence is not mistaken for a clean first-try push.

## Wiki blocker

The wiki page sources are complete and in this repository at
`Documentation/06_D24_Release/wiki/` — 57 pages: `Home`, `_Sidebar`, `_Footer`, nine systems
pages, 14 character pages and 30 mission pages, plus `WIKI_PUBLISHING.md`.

GitHub will not enable a wiki for this repository. The API accepts the request and does not
apply it:

```
$ PATCH /repos/Ridma-kithara/LAST-SIGNAL  {"has_wiki": true}
200 OK   has_wiki: false
```

This is an account-plan restriction: private repositories on GitHub Free cannot host wikis.
No wiki exists and none is claimed. The owner step is either to upgrade the account or make
the repository public with explicit approval, then follow `wiki/WIKI_PUBLISHING.md`.

## Not in the repository, by design

`Builds/` (12 GB of players, archive and release checksums) and `Project Reports/` (the three
deliverables) are git-ignored and stay in the local checkout. Also excluded: `Library/`,
`Logs/`, `_backups/`, `Temp/`, `obj/` and Unity caches. The local release is verified by
`Builds/Release/D24_RELEASE_SHA256.txt` (436/436).
