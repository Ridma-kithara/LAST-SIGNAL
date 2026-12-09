# LAST SIGNAL — D25 Evidence Index

**Phase:** D25 — Master Production, Quality Completion & Final Gameplay
**Recorded:** 9 December 2026
**Evidence root:** `Documentation/04_Audit/Evidence/D25/`

Every D25 claim maps to one of these files. The D24 evidence set is preserved in
`Documentation/04_Audit/Evidence/D24/` and is not overwritten.

---

## 1. Built-player verification

| File | Type | Supports |
|---|---|---|
| `D25_BUILT_PLAYER_VERIFICATION.json` | Machine-readable record | Pass/fail counts, campaign completion, D12 world state, cast/wildlife/cinematic totals |
| `D25_VERIFY_D25.log` | Full text log | 61/61 D25 checks, exit 0 |
| `D25_VERIFY_D23.log` | Full text log | 113/113 D23 regression re-run, exit 0 |
| `D25_VERIFY_D24.log` | Full text log | 41/41 D24 acceptance re-run, exit 0 |
| `D25_VERIFY_STARTUP.log` | Full text log | 14/14 startup and menu re-run, exit 0 |
| `D25_RUNTIME_INTEL.json` | Intel runtime proof | Real Intel launch, host, binary, exit code and results |
| `D25_VERIFY_INSTALLED.log` | Installed build, D25 suite | `/Applications/LAST SIGNAL.app` — 61/61, exit 0 |
| `D25_VERIFY_INSTALLED_D24.log` | Installed build, D24 suite | 41/41, exit 0 |
| `D25_VERIFY_INSTALLED_D24_FLAKE.log` | First installed D24 run | 40/41 — timing-sensitive menu-composition check; preserved for audit, passed on re-run |
| `D25_VERIFY_INSTALLED_STARTUP.log` | Installed build, startup suite | 14/14, exit 0 |
| `../../07_D25_Production/D25_INSTALLATION_AND_PLAYTEST.md` | Installation record | Path, architecture, hash, launch and gameplay verification |
| `../D25_GITHUB_PUBLICATION.md` | Publication record | Repository, release assets, LFS and remote integrity checks |
| `D25_CAMPAIGN_COMPLETE.png` | Built-player capture | Post-campaign state after M1→M30 + D12 |
| `D25_D12_GATE.png` | Built-player capture | The D12 commitment gate in the built player |
| `D25_MENU_TITLE.png` | Built-player capture | The D25 emblem → title stage before the menu |

The matching text log is produced by the built player with `-logFile`; the JSON is
written by `D25Verification.Finish()` from the live counters, not compiled in.

## 2. Build records

| File | Platform | Notes |
|---|---|---|
| `D25_BUILD_Windows_x64.json` | Windows x64 | `runtime_tested_on_host: false` |
| `D25_BUILD_macOS_Intel_Mono2x.json` | macOS Intel | `runtime_tested_on_host: false`; Intel runtime proof is the separate `D25_RUNTIME_INTEL.json` |
| `D25_BUILD_macOS_AppleSilicon.noindex_IL2CPP.json` | macOS Apple Silicon | `runtime_tested_on_host: false` |

## 3. Release manifests

| File | Contents |
|---|---|
| `Builds/Release/D25_RELEASE_SHA256.txt` | Every D25 shipped file, paths relative to the project root |
| `Builds/Release/BUILD_NOTES_D25.md` | Targets, sizes, first-launch and acceptance notes |
| `Builds/Release/LAST_SIGNAL_D25_Windows_x64.zip` | Windows distribution archive |
| `Builds/Release/D24_RELEASE_SHA256.txt` | Preserved D24 manifest (436 files) |
| `Builds/Release/D24_BUILD_TREE_SHA256_942.txt` | Preserved D24 build-tree record |

## 4. What D25 does not evidence

- No Windows or Apple Silicon launch. Both build records state the limit.
- No voice, lip-sync, score or final mix; no character performance inside the
  cinematic beats.
- No new character/prop render set; the character, wildlife and prop images in the
  report are the preserved D24/D23 renders, labelled as such.
- No full 70.3 km² traversal; the campaign is played in the 260 m slice.
- No signing or notarisation.

These are recorded in `D25_DEFECT_REGISTER.md` with an owner action for each.
