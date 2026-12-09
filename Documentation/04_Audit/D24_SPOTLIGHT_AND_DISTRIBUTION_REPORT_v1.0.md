# D24 — Spotlight and Distribution Report (v1.0)

**Record date:** 8 December 2026
**Project:** LAST SIGNAL — RK VANTAGE GAMES / NEXUS FORGE
**Determination:** **SPOTLIGHT RETURNS EXACTLY ONE PLAYABLE LAST SIGNAL APP: `LAST_SIGNAL/Builds/macOS/Intel/LAST SIGNAL.app`, INSIDE THE PROJECT. THE APPLE SILICON BUNDLE IS A CURRENT DELIVERABLE, RETAINED IN A `.noindex` FOLDER; EIGHT OBSOLETE PROJECT BUNDLES AND THE D23 BUNDLE ARE ARCHIVED — NOT DELETED — UNDER `LAST_SIGNAL/Builds/Archive.noindex/`. D23 CHECKSUMS STILL VERIFY 316/316.**

---

## A. Problem

Before D24, Spotlight surfaced multiple apps named `LAST SIGNAL.app`: project builds
from macOS, D20, D21, P01, Phase5 and Phase6, plus the D23 app and the new D24 Intel
and Apple Silicon apps. A user or judge typing "LAST SIGNAL" could launch an obsolete
build instead of the release candidate.

## B. Resolution

Two mechanisms were used:

1. **`.metadata_never_index` markers** placed in `LAST_SIGNAL/Builds/Archive.noindex/`,
   `LAST_SIGNAL/Builds/Windows/` and `LAST_SIGNAL/Builds/macOS/AppleSilicon.noindex/`. These are advisory to Spotlight; applying them
   to an already-indexed volume requires a root reindex, which is **not** required
   for the D24 result below.
2. **Physical archiving** of the obsolete bundles into
   `LAST_SIGNAL/Builds/Archive.noindex/Project_Builds/<label>/`, which Spotlight does
   not index by default. Nothing was deleted; the original relative paths are restored
   by a symlink where a checksum manifest needs them.

The D23 app lives in `Archive.noindex/D23/macOS/Intel/` with
`Builds/D23` symlinked to `Archive.noindex/D23`, so the 316-entry D23 release checksum
manifest still resolves byte-for-byte without editing the preserved record.

## C. What is where

| Bundle | Location | Status |
|---|---|---|
| D24 macOS Intel | `Builds/macOS/Intel/LAST SIGNAL.app` | **The single Spotlight app** |
| D24 Apple Silicon | `Builds/macOS/AppleSilicon.noindex/LAST SIGNAL.app` (reached by the `AppleSilicon` symlink) | Current build, hidden from Spotlight |
| D23 Intel | `Builds/Archive.noindex/D23/macOS/Intel/...` (via `Builds/D23` symlink) | Preserved baseline |
| macOS (Phase 3) | `Builds/Archive.noindex/Project_Builds/macOS/` | Archived |
| D20 | `Builds/Archive.noindex/Project_Builds/D20/` | Archived |
| D21 | `Builds/Archive.noindex/Project_Builds/D21/` | Archived |
| P01 | `Builds/Archive.noindex/Project_Builds/P01/` | Archived |
| Phase5 | `Builds/Archive.noindex/Project_Builds/Phase5/` | Archived |
| Phase6 | `Builds/Archive.noindex/Project_Builds/Phase6/` | Archived |
| D22 Intel | `Builds/Archive.noindex/Project_Builds/D22/Intel/` | Archived |
| D22 Apple Silicon | `Builds/Archive.noindex/Project_Builds/D22/AppleSilicon/` | Archived |
| D22 Windows x64 | `Builds/Archive.noindex/Project_Builds/Windows_D22/` | Archived |

`Builds/Archive.noindex/ARCHIVE_MANIFEST.txt` records each move. Each emptied project
`Builds/<label>/macOS/` folder contains a `MOVED_TO_ARCHIVE.txt` pointer so the tree
is self-explanatory.

## D. Verification

```
$ mdfind 'kMDItemContentType == "com.apple.application-bundle" \
    && kMDItemDisplayName == "LAST SIGNAL"'
/Users/ridma/University/Icbt HD/GAMORA 2026/LAST_SIGNAL/Builds/macOS/Intel/LAST SIGNAL.app
```

Exactly one result, re-checked on 9 December 2026 after the release was consolidated
into the project directory. Relocating the Apple Silicon bundle into a `.noindex`
folder removed its stale index entry; `Builds/macOS/AppleSilicon` is a symlink to it,
and Spotlight does not follow it. `mdfind -name "LAST SIGNAL.app"` returns no other app
bundle (only Unity Bee hash-cache JSON, which is not an app).

D23 integrity after the move:

```
$ cd LAST_SIGNAL/Builds
$ shasum -a 256 -c Release/prior_release_checksums/D23_RELEASE_SHA256.txt
316 / 316 OK, 0 FAILED
```

The consolidated D24 distribution manifest
(`Builds/Release/D24_RELEASE_SHA256.txt`, 436 entries) verifies 436/436. The
build-time manifest (`Builds/Release/D24_BUILD_TREE_SHA256_942.txt`, 942 entries) is
preserved unchanged as the builder's record; it verified 942/942 against the original
build root at build time. 506 debug entries from that root (the Apple Silicon dSYM /
IL2CPP symbol folder and one burst cache) are not part of the consolidated release.

## E. Owner-side optional cleanup

If the owner wants Spotlight's index to drop any stale entry from before the archive:

```
sudo mdutil -E /
```

This is optional; the current `mdfind` result is already correct without it. No app
was installed to `/Applications`; distribution is via `LAST_SIGNAL/Builds/` and the
Windows ZIP in `Builds/Release/`, per the brief.

## F. Limitations

- The archive keeps full obsolete bundles (~8.3 GB on disk) to preserve evidence rather
  than deleting them. The owner may move them to external storage later if space is
  needed, but should keep `ARCHIVE_MANIFEST.txt`.
- Spotlight behaviour can vary on other Macs until their index refreshes; the
  `.noindex` folder names and archived locations are the durable mechanism.
- The Windows ZIP does not rely on Spotlight; it is a single `LAST SIGNAL/` folder.
