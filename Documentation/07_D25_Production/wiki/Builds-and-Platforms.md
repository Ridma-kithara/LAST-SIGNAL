# Builds and platforms

Three native D25 builds were produced on 9 December 2026. The macOS Intel player is
installed at `/Applications/LAST SIGNAL.app`; the build trees live under
`LAST_SIGNAL/Builds/` and are preserved under `Archive.noindex` where superseded.

| Target | Path | Backend | Size | Verification |
|---|---|---|---:|---|
| Windows x64 | `Builds/Windows/x64/` | Mono, D3D11/D3D12 | 780 MB | Built + manifest. **Not launched.** |
| Windows x64 package | `Builds/Release/LAST_SIGNAL_D25_Windows_x64.zip` | — | 424 MB | Packaged, manifest |
| macOS Intel (installed) | `/Applications/LAST SIGNAL.app` | Mono 2x | 761 MB | **61/61 D25, 41/41 D24, 14/14 startup** |
| macOS Intel (build tree) | `Builds/Archive.noindex/D25_builds/macOS_Intel/LAST SIGNAL.app` | Mono 2x | 761 MB | Byte-identical to the installed app |
| macOS Apple Silicon | `Builds/macOS/AppleSilicon.noindex/LAST SIGNAL.app` | IL2CPP | 761 MB | Built + manifest. **Not launched.** |

## Key hashes

| Artefact | SHA-256 |
|---|---|
| `LAST SIGNAL.exe` | `fb0c712f30d435af802571a154a93b24f6f7e4a4c1b422c9f6540a62ebb15d6e` |
| `UnityPlayer.dll` | `38db99e19730fad74e8cc21758c87ffe7387b7774ebd9a14405c62ae481f2550` |
| Intel executable (installed and archived) | `c73624d20cadd20072b30b9c70a7c3580708a0d0a814f244903093d5d8ff7802` |
| Apple Silicon executable | `24937f56dcfce419eff8e76d1e47eb17dda0b040351cc05721539f49ecf6d531` |
| Windows ZIP | `aa28a4b1bcd17ec747c16ae8ece9372f29a2870358ab08f185530550130465b2` |

Architectures confirmed with `file`: `PE32+ executable (GUI) x86-64`,
`Mach-O 64-bit executable x86_64`, `Mach-O 64-bit executable arm64`.

## Distribution

The complete packages are published as assets on the GitHub **D25** release because the
Free plan's Git LFS quota cannot hold the 2.7 GB build set and GitHub rejects files over
100 MB outside LFS.

## Spotlight

Exactly one LAST SIGNAL app is indexed: the installed `/Applications/LAST SIGNAL.app`.
The build-tree copy is under `Archive.noindex`, the Apple Silicon build is inside a
`.noindex` folder, and older bundles are archived under `Builds/Archive.noindex/` —
nothing was deleted.

## macOS notes

The builds are **unsigned and not notarised**. Right-click → Open on first launch. This
is recorded as an open item for any external distribution.

## Build configuration

Scene order: `MainMenu`, `Island_Phase4`, `AssetVerification`, `Island_Phase5`,
`Island_Phase6`. Linear colour space, URP 17.6.0, 60 fps target.

See also: `Builds/Release/BUILD_NOTES_D25.md`.
