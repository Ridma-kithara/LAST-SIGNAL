# LAST SIGNAL — D25 release

Public download page: https://github.com/Ridma-kithara/LAST-SIGNAL/releases/tag/D25
Live wiki: https://github.com/Ridma-kithara/LAST-SIGNAL/wiki

This directory records the D25 release. The complete, verified player packages are
published as assets on the GitHub **D25** release; they are not stored as Git blobs
because the Free plan's Git LFS quota cannot hold the 2.7 GB build set and GitHub
rejects files over 100 MB outside LFS.

Two Fab Standard License props (Wooden Crate, Power Cable) are excluded from public
source by licence; the finished games still contain them. See `NOTICE.md` and
`Documentation/Assets/EXCLUDED_FAB_ASSETS_AND_INSTALL.md`.

| Platform | Package | Local path | Runtime status |
|---|---|---|---|
| macOS Intel x86_64 | `LAST_SIGNAL_D25_macOS_Intel.zip` | `Builds/macOS/Intel/LAST SIGNAL.app` | Runtime-tested: 61/61 D25 checks, exit 0 |
| macOS Apple Silicon ARM64 | `LAST_SIGNAL_D25_macOS_AppleSilicon.zip` | `Builds/macOS/AppleSilicon.noindex/LAST SIGNAL.app` | Built and manifest-verified; not runtime-tested |
| Windows x64 | `LAST_SIGNAL_D25_Windows_x64.zip` | `Builds/Windows/x64/` | Built and manifest-verified; not runtime-tested |

Checksums: `Checksums/D25_RELEASE_ASSETS_SHA256.txt` covers the three packages.
`Checksums/D25_RELEASE_SHA256.txt` and `Checksums/D25_BUILD_TREE_SHA256.txt` cover every
file in the three player trees and the Windows ZIP (435 entries; identical copies).

The D25 Intel application is installed at `/Applications/LAST SIGNAL.app` on the
production host and was verified there (61/61 D25 checks). The build-tree copy is
archived under `Builds/Archive.noindex/D25_builds/macOS_Intel/`; the installed copy is
the single Spotlight result. See
`Documentation/07_D25_Production/D25_INSTALLATION_AND_PLAYTEST.md`.

All players are unsigned and not notarised. No Windows or Apple Silicon runtime claim is
made.
