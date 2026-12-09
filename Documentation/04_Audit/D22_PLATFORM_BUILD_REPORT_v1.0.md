# D22 — Platform Build Report (v1.0)

**Record date:** 7 December 2026  
**Project:** LAST SIGNAL — RK VANTAGE GAMES / NEXUS FORGE  
**Build command:** `Unity -batchmode -quit -projectPath UnityProject -executeMethod LastSignal.EditorTools.D22Build.BuildAll`  
**Build host:** macOS x86_64, Intel i9-9980HK / 64 GB / AMD Radeon Pro 5500M 8 GB  
**Determination:** **THREE NATIVE BUILDS WERE PRODUCED AND ARCHITECTURE-VERIFIED. ONLY THE macOS INTEL BUILD WAS RUNTIME-TESTED LOCALLY. Apple Silicon AND WINDOWS RUNTIME PARITY REMAIN UNVERIFIED.**

---

## 1. Build outputs

| Platform | Architecture | Backend | Result | Errors | Warnings | Payload size | Output |
|---|---|---|---|---:|---:|---:|---|
| macOS Intel | x86_64 | Mono2x | Succeeded | 0 | 1 (Intel deprecation) | 774,099,093 B | `macOS/Intel/LAST_SIGNAL_D22_macOS_Intel.app` |
| macOS Apple Silicon | arm64 | IL2CPP | Succeeded | 0 | 0 | 815,474,115 B | `macOS/AppleSilicon/LAST_SIGNAL_D22_macOS_AppleSilicon.app` |
| Windows | x86_64 | Mono2x | Succeeded | 0 | 0 | 765,533,922 B | `Windows/LAST_SIGNAL_D22_Windows_x64/LAST SIGNAL.exe` |

All outputs are under `/Users/ridma/Games/LAST_SIGNAL_BUILDS/`. Build JSON reports are
in `Documentation/04_Audit/Evidence/D22/D22_BUILD_*.json`.

The Intel macOS warning is Unity's deprecation notice for Intel macOS support in Unity
6. It is not a compile or build failure.

---

## 2. Architecture verification

| Output | Inspection | Result |
|---|---|---|
| Intel executable | `lipo -info` | `Non-fat file ... architecture: x86_64` |
| Apple Silicon executable | `lipo -info` | `Non-fat file ... architecture: arm64` |
| Windows executable | `file` | `PE32+ executable (GUI) x86-64, for MS Windows` |

Executable SHA-256:

| File | SHA-256 |
|---|---|
| Intel `LAST SIGNAL` | `b9191d084b9cfe0d66b093f2d12584f061ea360cd215186f22e01fc117f0f57b` |
| Apple Silicon `LAST SIGNAL` | `ea1b0f889b9fbe57c3acbd16f2ca3cd9d9ba246acb8e6f21716adac9d80034d6` |
| Windows `LAST SIGNAL.exe` | `142f686db14f0c22a202e4ef1ef78a0b4f5b18e1d7e37039f8d11e94364dea89` |

---

## 3. Runtime verification

### 3.1 macOS Intel — runtime tested

All suites were executed against the final Intel `.app` on the build host:

| Suite | Result |
|---|---|
| `-verifyD22` | **96 / 96 passed, 0 failed** |
| `-verifyCinematic` | **34 / 34 passed, 0 failed** |
| `-verifyIntroContinue` | **52 / 52 passed, 0 failed** |
| `-verifyStartup` | **10 / 10 passed, 0 failed** |
| `-smokeTest` | **132 / 132 passed, 0 failed** |
| EditMode (editor) | **116 / 116 passed, 0 failed** |
| PlayMode (editor) | **66 / 66 passed, 0 failed** |
| `-reviewEndings` | Four endings completed; review video exported |

Evidence: `D22_BUILT_VERIFY.log`, `D22_REGRESSION_*.log`,
`D22_EDITMODE_RESULTS.xml`, `D22_PLAYMODE_RESULTS.xml`,
`D22_ENDING_REVIEW.log`.

### 3.2 macOS Apple Silicon — build-time only

The arm64 app was built with IL2CPP and its executable was architecture-verified. It
was **not launched**: this build host is Intel and cannot execute arm64 code. No claim
is made about launch, performance or parity on Apple Silicon.

### 3.3 Windows — build-time only

The Windows x64 player was built with Mono and its PE header was verified. It was **not
launched**: no Windows host is available. No claim is made about launch, input, GPU
compatibility or parity. A friend-test package is provided:

| Package | Size | SHA-256 |
|---|---:|---|
| `Windows/LAST_SIGNAL_D22_Windows_x64_FriendTest.zip` | 424,114,317 B | `be02eb6fe14e1736248588d49e56458c1ba6e58ae7fc29e0fa4faa40f769015f` |

The ZIP contains the complete `LAST_SIGNAL_D22_Windows_x64` folder. The tester should
extract it and run `LAST SIGNAL.exe`. SmartScreen may warn because the build is not
code-signed.

---

## 4. Signing and distribution

| Item | State |
|---|---|
| macOS code signature | Ad-hoc (`Signature=adhoc`), identifier `com.RK-VANTAGE-GAMES.LAST-SIGNAL` |
| macOS notarization | Not performed |
| Windows Authenticode | Not signed |
| Installer | None; portable app/folder |
| Owner instruction | Launch the Intel `.app` directly; do not install into `/Applications` without permission |

Because the macOS builds are ad-hoc signed and not notarized, Gatekeeper may require a
right-click → Open on first launch. That is a distribution limitation, not a runtime
defect in the build.

---

## 5. Reproducibility

`D22Build.BuildAll` builds all three targets in one Unity batch invocation and writes
the three JSON reports. It does not create an installer, a version stamp, a ZIP or a
hash manifest; those are produced separately. The build is reproducible on this host
with Unity `6000.6.7f1` and the installed macOS/Windows build-support modules.

The Apple Silicon build uses IL2CPP because the ARM64 Mono development player is not
installed. Mono support is restored for the Intel and Windows builds.

---

## 6. Determination

**BUILDS PRODUCED; PLATFORM PARITY NOT VERIFIED.** Three native builds exist and match
their claimed architectures. Only macOS Intel was runtime-tested, and it passed every
player and editor suite. Apple Silicon and Windows require external hardware before
their launch, input, graphics and parity claims can move out of `BLOCKED`.
