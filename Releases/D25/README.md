# LAST SIGNAL — D25 release

This directory records the D25 release. The complete, verified player packages are
published as assets on the GitHub **D25** release; they are not stored as Git blobs
because the Free plan's Git LFS quota cannot hold the 2.7 GB build set and GitHub
rejects files over 100 MB outside LFS.

| Platform | Package | Local path | Runtime status |
|---|---|---|---|
| macOS Intel x86_64 | `LAST_SIGNAL_D25_macOS_Intel.zip` | `Builds/macOS/Intel/LAST SIGNAL.app` | Runtime-tested: 61/61 D25 checks, exit 0 |
| macOS Apple Silicon ARM64 | `LAST_SIGNAL_D25_macOS_AppleSilicon.zip` | `Builds/macOS/AppleSilicon.noindex/LAST SIGNAL.app` | Built and manifest-verified; not runtime-tested |
| Windows x64 | `LAST_SIGNAL_D25_Windows_x64.zip` | `Builds/Windows/x64/` | Built and manifest-verified; not runtime-tested |

Checksums: `Checksums/D25_RELEASE_ASSETS_SHA256.txt` covers the three packages.
`Checksums/D25_BUILD_TREE_SHA256.txt` covers every file in the three player trees and
the Windows ZIP (435 entries).

All players are unsigned and not notarised. No Windows or Apple Silicon runtime claim is
made.
