# Build Register — D25

**Rebuilt:** 11 December 2026, Unity 6000.6.7f1, release configuration (no
development build), after the audio-completion and gameplay fixes.

| Target | Path | Bundle size | Binary bytes | Binary SHA-256 | Runtime tested |
|---|---|---:|---:|---|---|
| macOS Intel x86_64 | `Builds/macOS/Intel/LAST SIGNAL.app` | 786 MB | 12,961 | `8b75cc1106a34c235ddd7f843c80ff74fc29de7ae55e060296355a5f4cbc7ef1` | **Yes — 39/39 audio, 61/61 D25, 41/41 D24, 14/14 startup, 113/113 D23** |
| macOS Apple Silicon ARM64 | `Builds/macOS/AppleSilicon.noindex/LAST SIGNAL.app` | 787 MB | 33,601 | `dcf3387d364b4ba888577a8186cca9a79b5d72b71e3729a334e53e7f85ef418f` | No — no ARM host; `file` confirms `Mach-O 64-bit arm64` |
| Windows x64 | `Builds/Windows/x64/LAST SIGNAL.exe` | 787 MB | 667,136 | `fb0c712f30d435af802571a154a93b24f6f7e4a4c1b422c9f6540a62ebb15d6e` | No — no Windows host; `file` confirms `PE32+ x86-64` |

## Release packages

| Package | Bytes | SHA-256 |
|---|---:|---|
| `LAST_SIGNAL_D25_macOS_Intel.zip` | 443,724,749 | `29f26ca59dca41776030556837e5d3ddef68e34a892dd9b6b8919ec6ce98c987` |
| `LAST_SIGNAL_D25_macOS_AppleSilicon.zip` | 440,622,001 | `2738130e0bef4999f9c1a5ba2c43b5f59270b00b985af878d74d5d8d97977717` |
| `LAST_SIGNAL_D25_Windows_x64.zip` | 450,827,217 | `7779120e4cd3ccb2d6bb833dc88fb1459838c85c61ce1b55de22bf1e8a50c21c` |

Build-tree manifest: `Builds/Release/D25_RELEASE_SHA256.txt`, **434 / 434 OK**.
Package manifest: `Builds/Release/D25_RELEASE_ASSETS_SHA256.txt`, **3 / 3 OK**.

## Installation

`/Applications/LAST SIGNAL.app` holds the Intel build above. The previous install
was archived intact as
`Builds/Archive.noindex/D25_builds/LAST SIGNAL_pre_r13.app`.

Every build record keeps `runtime_tested_on_host: false` for Apple Silicon and
Windows. Intel runtime proof: `-verifyD25Play` log plus
`Documentation/04_Audit/Evidence/D25/`. Builds are unsigned and not notarised.
