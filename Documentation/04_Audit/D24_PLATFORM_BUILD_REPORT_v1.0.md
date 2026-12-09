# D24 — Platform Build Report (v1.0)

**Record date:** 8 December 2026
**Project:** LAST SIGNAL — RK VANTAGE GAMES / NEXUS FORGE
**Engine:** Unity 6000.6.7f1, URP
**Determination:** **THREE PLATFORM TARGETS BUILT FROM THE SAME FINAL PROJECT WITH 0 ERRORS: macOS INTEL (Mono2x, x86_64), WINDOWS x64 (PE32+), macOS APPLE SILICON (IL2CPP, arm64). ONLY THE macOS INTEL BUILD WAS EXECUTED ON THIS HOST. WINDOWS AND APPLE SILICON ARE BUILD-VERIFIED ONLY AND REQUIRE OWNER RUNTIME TESTING.**

---

## A. Build matrix

| Target | Output | Arch | Scripting | Errors | Warnings | Size (bytes) | Runtime tested |
|---|---|---|---|---:|---:|---:|---|
| macOS Intel | `Builds/macOS/Intel/LAST SIGNAL.app` | x86_64 | Mono2x | 0 | 1* | 797,233,962 | **Yes** |
| Windows x64 | `Builds/Windows/x64/LAST SIGNAL.exe` | x86-64 | Mono | 0 | 0 | 817,677,365 | **No** (no Windows host) |
| macOS Apple Silicon | `Builds/macOS/AppleSilicon.noindex/LAST SIGNAL.app` | arm64 | IL2CPP | 0 | 0 | 797,848,414* | **No** (no ARM host) |

\* Apple Silicon bundle size excludes the adjacent 925 MB
`_BackUpThisFolder_ButDontShipItWithYourGame` symbols folder; the whole
`AppleSilicon.noindex` directory is 1.6 GB on disk.

\* The single Intel warning is the editor-time icon-count warning in
`BrandingPlayerSettings` (described in the defect register); it is cosmetic and does
not affect the player. Windows and Apple Silicon reported 0 warnings.

Architecture check (`file`):

- macOS Intel: `Mach-O 64-bit executable x86_64`
- macOS Apple Silicon: `Mach-O 64-bit executable arm64`
- Windows: `PE32+ executable (GUI) x86-64, for MS Windows`

## B. Release hashes

| Artifact | SHA-256 |
|---|---|
| `Builds/Windows/x64/LAST SIGNAL.exe` | `fb0c712f30d435af802571a154a93b24f6f7e4a4c1b422c9f6540a62ebb15d6e` |
| `Builds/Windows/x64/UnityPlayer.dll` | `38db99e19730fad74e8cc21758c87ffe7387b7774ebd9a14405c62ae481f2550` |
| `Builds/Release/LAST_SIGNAL_D24_Windows_x64.zip` | `566de7e3c113668570edf8a675795101d7530b8ba39df70801a8cce23ca84bc0` |
| `Builds/macOS/Intel/.../Contents/MacOS/LAST SIGNAL` | `c29c42319f72646f2e3e782e9cc81850178ca132ac918d42b656eaf00a9d2cd1` |
| `Builds/macOS/AppleSilicon.noindex/.../LAST SIGNAL` | `72de386e202b49b8a243d8d24a53c9100c90c9c7c3161773b064f4641b65479d` |

The complete per-file manifest is `Builds/Release/D24_RELEASE_SHA256.txt`
(436 entries over the consolidated distribution, `shasum -c` 436/436 OK). The build-time
manifest `Builds/Release/D24_BUILD_TREE_SHA256_942.txt` preserves the original 942-entry
record; it verified 942/942 against the original build root at build time and is not
re-runnable from the consolidated layout. The 436 distribution files are re-verified in
place, and every hash above is identical before and after the consolidation move. The 506
build-debug entries that were not carried over (Apple Silicon dSYM/IL2CPP symbols and one
burst cache) are debug artefacts only.

## C. Windows packaging

| Item | Value |
|---|---|
| ZIP | `Builds/Release/LAST_SIGNAL_D24_Windows_x64.zip` |
| ZIP size | 444,135,126 bytes (424 MiB) |
| Top-level folder | `LAST SIGNAL/` |
| Required contents | `LAST SIGNAL.exe`, `UnityPlayer.dll`, `LAST SIGNAL_Data/` (incl. `globalgamemanagers`) |
| `__MACOSX` entries | 0 |
| Extract test | Passed (`unzip -q` then `file` on the extracted exe → PE32+ x86-64) |

Owner test steps (not yet run):

1. Copy the ZIP to a Windows 10/11 x64 PC and extract it to a local folder.
2. Run `LAST SIGNAL.exe`; allow Windows Defender SmartScreen if prompted.
3. Confirm the three idents play (RK → NEXUS → LAST SIGNAL), then the animated menu.
4. New Game → C01 → M1 → check movement, interaction, inventory, Field Cutter.
5. Continue from a new save; open Settings → Graphics/Audio/Controls; return to
   menu and confirm the idents do **not** replay.
6. Check the four endings via a prepared save or the debug ending hooks if provided.
7. Record GPU/CPU, resolution and an approximate frame rate; report any crash log
   from `%USERPROFILE%\AppData\LocalLow\RK VANTAGE GAMES\LAST SIGNAL\`.

## D. Apple Silicon notes

- The ARM64 build is IL2CPP and lives in `AppleSilicon.noindex/` so it does not add
  a second Spotlight entry. It is a current deliverable, not an archived build.
- It cannot be launched on this Intel host. Owner test: copy the `.app` to an Apple
  Silicon Mac, right-click → Open the first time (unsigned build), confirm startup,
  menu, New Game and one mission.

## E. Build commands (reproducible)

```
Unity -batchmode -quit -projectPath UnityProject \
  -executeMethod LastSignal.EditorTools.D24Build.BuildAll
```

`BuildAll` performs Windows x64, macOS Intel, macOS Apple Silicon (IL2CPP) and the
Windows ZIP. Individual entry points: `BuildWindows`, `BuildMacIntel`,
`BuildMacAppleSilicon`, `PackageWindowsMenu`.

## F. Limitations

- No code signing or notarisation: macOS builds are unsigned and Windows is unsigned.
  Owners may need to approve them on first launch.
- Windows and Apple Silicon runtime behaviour, input, audio and performance are
  unverified on this host.
- The Windows build uses the Mono scripting backend; the Apple Silicon build uses
  IL2CPP (no ARM64 Mono target was used).
