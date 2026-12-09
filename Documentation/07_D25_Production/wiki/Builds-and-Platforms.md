# Builds and platforms

Three native builds were produced for D24 and consolidated into
`LAST_SIGNAL/Builds/` on 9 December 2026.

| Target | Path | Backend | Size | Verification |
|---|---|---|---:|---|
| Windows x64 | `Builds/Windows/x64/` | Mono, D3D11/D3D12 | 780 MB | Built + manifest. **Not launched.** |
| Windows x64 package | `Builds/Release/LAST_SIGNAL_D24_Windows_x64.zip` | — | 424 MB | Extract-tested, manifest |
| macOS Intel | `Builds/macOS/Intel/LAST SIGNAL.app` | Mono 2x | 761 MB | **Launched and verified 61/61 D25, 14/14, 113/113 D23** |
| macOS Apple Silicon | `Builds/macOS/AppleSilicon/LAST SIGNAL.app` (symlink into a `.noindex` folder) | IL2CPP | 761 MB | Built + manifest. **Not launched.** |

## Key hashes

| Artefact | SHA-256 |
|---|---|
| `LAST SIGNAL.exe` | `fb0c712f30d435af802571a154a93b24f6f7e4a4c1b422c9f6540a62ebb15d6e` |
| `UnityPlayer.dll` | `38db99e19730fad74e8cc21758c87ffe7387b7774ebd9a14405c62ae481f2550` |
| Intel executable | `c29c42319f72646f2e3e782e9cc81850178ca132ac918d42b656eaf00a9d2cd1` |
| Apple Silicon executable | `72de386e202b49b8a243d8d24a53c9100c90c9c7c3161773b064f4641b65479d` |
| Windows ZIP | `566de7e3c113668570edf8a675795101d7530b8ba39df70801a8cce23ca84bc0` |

Architectures confirmed with `file`: `PE32+ executable (GUI) x86-64`,
`Mach-O 64-bit executable x86_64`, `Mach-O 64-bit executable arm64`.

## Spotlight

Exactly one LAST SIGNAL app is indexed: the macOS Intel build. The Apple Silicon build is
kept inside `Builds/macOS/AppleSilicon.noindex/` (reached through a symlink) and the
obsolete bundles are archived under `Builds/Archive.noindex/` — nothing was deleted. No
app was installed to `/Applications`.

## macOS notes

The builds are **unsigned and not notarised**. Right-click → Open on first launch. This
is recorded as an open item for any external distribution.

## Build configuration

Scene order: `MainMenu`, `Island_Phase4`, `AssetVerification`, `Island_Phase5`,
`Island_Phase6`. Linear colour space, URP 17.6.0, 60 fps target.

See also: [`BUILD_NOTES_D24.md`](https://github.com/Ridma-kithara/LAST-SIGNAL/blob/main/Builds/Release/BUILD_NOTES_D24.md)
