# D25 Installation and Play Test

**Recorded:** 9 December 2026
**Host:** MacBook Pro (2019), Intel Core i9-9980HK, 64 GB, AMD Radeon Pro 5500M, macOS 26.7.3
**Installed application:** `/Applications/LAST SIGNAL.app`
**Architecture:** x86_64 (Mach-O 64-bit executable)
**Build:** D25, menu label `MASTER PRODUCTION · D25`

---

## 0. 11 December 2026 audio/gameplay update

The installed application was replaced with the final D25 rebuild that fixes the
post-startup silence and completes the audio graph.

| Item | Value |
|---|---|
| Installed app | `/Applications/LAST SIGNAL.app` |
| Binary SHA-256 | `8b75cc1106a34c235ddd7f843c80ff74fc29de7ae55e060296355a5f4cbc7ef1` |
| Previous install preserved as | `Builds/Archive.noindex/D25_builds/LAST SIGNAL_pre_r13.app` |
| Runtime check | `-verifyD25Play` → **39 passed, 0 failed, 39 checks** |
| Audio check | one listener, active island music, built ambience, 43/43 new clips, audible master, persisted buses |
| Architecture | Intel x86_64 |

The install was a clean replace after quitting the previous build. The previous
application was archived before replacement and remains recoverable. Older
interim snapshots were removed in the storage cleanup; `pre_r13` and all release
packages were kept. See `Documentation/04_Audit/D25_STORAGE_AUDIT.md`.

---

## 1. Installation

| Step | Result |
|---|---|
| Existing `/Applications/LAST SIGNAL.app` | Present (earlier D25 build with the D24 menu label); moved intact to `Builds/Archive.noindex/D25_builds/LAST SIGNAL_prevlabel.app` before replacement |
| Source | `Builds/macOS/Intel/LAST SIGNAL.app` (rebuilt D25 Intel player) |
| Install method | `ditto` — preserves bundle metadata, symlinks and permissions |
| Installed path | `/Applications/LAST SIGNAL.app` |
| Build copy after install | Moved intact to `Builds/Archive.noindex/D25_builds/macOS_Intel/LAST SIGNAL.app` |
| Spotlight | Exactly one `LAST SIGNAL.app`: the installed application |

Nothing was deleted: the previous installed copy and the build-tree copy are both
preserved under `Builds/Archive.noindex/`.

## 2. Identity

| Check | Value |
|---|---|
| Bundle version | 1.0 (0) |
| Menu label | `MASTER PRODUCTION · D25` |
| Executable | `Contents/MacOS/LAST SIGNAL` |
| Architecture | `Mach-O 64-bit executable x86_64` |
| Executable SHA-256 | `c73624d20cadd20072b30b9c70a7c3580708a0d0a814f244903093d5d8ff7802` |
| Installed vs archived binary | Byte-identical |

## 3. Launch and gameplay verification

| Test | Command / action | Result |
|---|---|---|
| Launch from /Applications | `open "/Applications/LAST SIGNAL.app"` | Main menu rendered with the realtime island diorama |
| Menu and New Game | Built-player walkthrough | PASS (covered by `-verifyD25`) |
| Gameplay / campaign | Installed `-verifyD25` | **61 / 61, exit 0** — `Documentation/04_Audit/Evidence/D25/D25_VERIFY_INSTALLED.log` |
| Save / load, cast, menu | Installed `-verifyD24` | **41 / 41, exit 0** — `D25_VERIFY_INSTALLED_D24.log` (first run 40/41 on a timing-sensitive menu-composition check; preserved as `…_FLAKE.log`, passed on retry) |
| Startup / ident sequence | Installed `-verifyStartup` | **14 / 14, exit 0** — `D25_VERIFY_INSTALLED_STARTUP.log` |
| Quit | Normal quit | Process exited; no crash dialog |

The verification is a real campaign walkthrough: catalogue, mission chain M1→M30 + D12,
the D12 charger/frame-console/Counterweight/PSN gate, save round-trip, wildlife, the
fourteen-clip library and the ending resolver. It is not a startup-only smoke test.

## 4. How to play

1. Open **Finder → Applications**.
2. Double-click **LAST SIGNAL**.
3. If Gatekeeper blocks the unsigned build, right-click the app → **Open** → **Open**.
4. New Game starts the D25 campaign; Continue uses the current save slot.

## 5. Remaining limits

- The installed build is unsigned and not notarised; another Mac may require
  right-click → Open.
- Windows x64 and Apple Silicon are built and manifest-verified but not runtime-tested
  on this Intel host.
- Voice, lip-sync, original score and final mix do not exist.
- C01-A and C10 exist in the clip library without an automatic trigger.
- Human acceptance (the owner playing the whole game) is the owner's step; the
  automated suite is assertion-based.
