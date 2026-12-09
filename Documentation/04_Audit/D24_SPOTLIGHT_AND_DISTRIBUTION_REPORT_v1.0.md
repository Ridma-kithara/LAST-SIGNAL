# D24 — Spotlight and Distribution Report (v1.0)

**Record date:** 8 December 2026
**Project:** LAST SIGNAL — RK VANTAGE GAMES / NEXUS FORGE
**Determination:** **SPOTLIGHT NOW RETURNS EXACTLY ONE PLAYABLE LAST SIGNAL APP: THE D24 macOS INTEL BUILD. EIGHT OBSOLETE PROJECT BUNDLES (INCLUDING THE TWO D22 APPS) AND THE D23 BUNDLE WERE ARCHIVED — NOT DELETED — UNDER `LAST_SIGNAL_BUILDS/Archive.noindex/`. THE APPLE SILICON BUNDLE IS A CURRENT DELIVERABLE AND WAS MOVED TO A `.noindex` FOLDER, NOT ARCHIVED AS OBSOLETE. D23 CHECKSUMS STILL VERIFY 316/316.**

---

## A. Problem

Before D24, Spotlight surfaced multiple apps named `LAST SIGNAL.app`: project builds
from macOS, D20, D21, P01, Phase5 and Phase6, plus the D23 app and the new D24 Intel
and Apple Silicon apps. A user or judge typing "LAST SIGNAL" could launch an obsolete
build instead of the release candidate.

## B. Resolution

Two mechanisms were used:

1. **`.metadata_never_index` markers** placed in `LAST_SIGNAL_BUILDS/D23/`,
   `LAST_SIGNAL_BUILDS/Archive.noindex/`, the project `Builds/` tree and
   `D24/macOS/AppleSilicon.noindex/`. These are advisory to Spotlight; applying them
   to an already-indexed volume requires a root reindex, which is **not** required
   for the D24 result below.
2. **Physical archiving** of the obsolete bundles into
   `Archive.noindex/Project_Builds/<label>/`, which Spotlight does not index by
   default. Nothing was deleted; the original relative paths can be restored.

The D23 app was moved into `Archive.noindex/D23/macOS/Intel/` with a **symlink left
at the original path**, so the 316-entry D23 release checksum manifest still resolves
byte-for-byte without editing the preserved record.

## C. What is where

| Bundle | Location | Status |
|---|---|---|
| D24 macOS Intel | `D24/macOS/Intel/LAST SIGNAL.app` | **The single Spotlight app** |
| D24 Apple Silicon | `D24/macOS/AppleSilicon.noindex/LAST SIGNAL.app` | Current build, hidden from Spotlight |
| D23 Intel | `Archive.noindex/D23/macOS/Intel/...` (symlink at old path) | Preserved baseline |
| macOS (Phase 3) | `Archive.noindex/Project_Builds/macOS/` | Archived |
| D20 | `Archive.noindex/Project_Builds/D20/` | Archived |
| D21 | `Archive.noindex/Project_Builds/D21/` | Archived |
| P01 | `Archive.noindex/Project_Builds/P01/` | Archived |
| Phase5 | `Archive.noindex/Project_Builds/Phase5/` | Archived |
| Phase6 | `Archive.noindex/Project_Builds/Phase6/` | Archived |
| D22 Intel | `Archive.noindex/Project_Builds/D22/Intel/` | Archived |
| D22 Apple Silicon | `Archive.noindex/Project_Builds/D22/AppleSilicon/` | Archived |

`Archive.noindex/ARCHIVE_MANIFEST.txt` records each move. Each emptied project
`Builds/<label>/macOS/` folder contains a `MOVED_TO_ARCHIVE.txt` pointer so the tree
is self-explanatory.

## D. Verification

```
$ mdfind 'kMDItemContentType == "com.apple.application-bundle" \
    && kMDItemDisplayName == "LAST SIGNAL"'
/Users/ridma/Games/LAST_SIGNAL_BUILDS/D24/macOS/Intel/LAST SIGNAL.app
```

Exactly one result. A second dedup pass found the two D22 apps still at
`macOS/Intel/` and `macOS/AppleSilicon/`; they were moved into
`Archive.noindex/Project_Builds/D22/` with their Unity symbol folders, and
`mdfind` then returned only the D24 Intel app. `mdfind -name "LAST SIGNAL.app"` also
returns no additional app bundles (only Unity Bee hash-cache JSON, which is not an
app).

D23 integrity after the move:

```
$ cd LAST_SIGNAL_BUILDS
$ shasum -a 256 -c Checksums/D23_RELEASE_SHA256.txt
316 / 316 OK, 0 FAILED
```

The D24 release manifest (`D24/Checksums/D24_RELEASE_SHA256.txt`, 942 entries) is
recomputed on the final artifacts and verifies 942/942.

## E. Owner-side optional cleanup

If the owner wants Spotlight's index to drop any stale entry from before the archive:

```
sudo mdutil -E /
```

This is optional; the current `mdfind` result is already correct without it. No app
was installed to `/Applications`; distribution is via the D24 folder and the Windows
ZIP, per the brief.

## F. Limitations

- The archive keeps full obsolete bundles (~4.5 GB) to preserve evidence rather
  than deleting them. The owner may move them to external storage later if space is
  needed, but should keep `ARCHIVE_MANIFEST.txt`.
- Spotlight behaviour can vary on other Macs until their index refreshes; the
  `.noindex` folder names and archived locations are the durable mechanism.
- The Windows ZIP does not rely on Spotlight; it is a single `LAST SIGNAL/` folder.
