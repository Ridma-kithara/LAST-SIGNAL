# LAST SIGNAL — D25 Production Matrix

**Phase:** D25 — Master Production, Quality Completion & Final Gameplay
**Recorded:** 9 December 2026
**Baseline:** D24 release candidate, `main` @ `23c5778` (GitHub `Ridma-kithara/LAST-SIGNAL`, private)
**Engine:** Unity 6000.6.7f1 (URP) · **3D tool:** Blender 4.5.17 LTS

This matrix is the mandatory initial audit required by §2 of the D25 directive. It records
what actually exists in the workspace on the recorded date, not what an earlier report claimed.

Status vocabulary (from §17):

| Label | Meaning |
|---|---|
| **VERIFIED COMPLETE** | Implemented and exercised in the built player or by a reproducible check |
| **IMPLEMENTED, NOT RUNTIME VERIFIED** | Code/data exists and compiles; no runtime proof yet |
| **PARTIALLY COMPLETE** | A working subset exists; the full requirement is not met |
| **BLOCKED** | Cannot proceed without an external dependency (owner, hardware, licence) |
| **NOT STARTED** | No work exists |

---

## 1. Repository and baseline

| Item | Observed state | Status |
|---|---|---|
| Git repository | Local `main`, 7 commits, tree clean at audit start | VERIFIED COMPLETE |
| GitHub remote | `https://github.com/Ridma-kithara/LAST-SIGNAL`, private, default `main` | VERIFIED COMPLETE |
| D24 evidence | `Documentation/04_Audit/`, `Documentation/04_Audit/Evidence/D24/` | VERIFIED COMPLETE |
| D24 release manifests | `Builds/Release/D24_RELEASE_SHA256.txt` (436), D23 baseline (316) | VERIFIED COMPLETE |
| Authoritative documents | `Documentation/Final/` (6 PDF/DOCX pairs) preserved | VERIFIED COMPLETE |

## 2. Characters — 14 canonical

| Item | Observed state | Status |
|---|---|---|
| Canonical cast count | 13 D24 prefabs (`Resources/D24/Characters`) + Rowan's player rig = 14 | VERIFIED COMPLETE |
| Distinctness | Per-character face/hair/garment/accessory sets on P01 topology; 13 multi-material prefabs, 13/13 distinct appearance signatures in the built player | PARTIALLY COMPLETE (distinct, not AAA-scan parity) |
| Clothing | Per-character garment mesh sets, role-specific accessories | PARTIALLY COMPLETE |
| Rigs | Shared P01 humanoid rig, five-finger hands, 9 canonical actions | VERIFIED COMPLETE (shared rig) |
| Facial blendshapes | Shape keys present on cast meshes (D24 check `shaped == 13`) | IMPLEMENTED, NOT RUNTIME VERIFIED as performance |
| Lip-sync | No approved dialogue recordings exist | BLOCKED (no voice masters) |
| Animation clips | No `.anim` assets in the project; motion is procedural/Animator-driven | PARTIALLY COMPLETE |
| Turntables / lineup | D24 cast and lineup render tools exist under `UnityProject/Tools/D24/` | PARTIALLY COMPLETE (evidence renders, not per-character turntable video) |

## 3. Main menu

| Item | Observed state | Status |
|---|---|---|
| Realtime diorama | `MenuDiorama` builds island height field, ocean, forest (≥500 trees), gulls | VERIFIED COMPLETE |
| Camera direction | `MenuShotDirector`, 6 authored dolly shots | VERIFIED COMPLETE |
| Weather/atmosphere | `MenuCinematic`: 64 rain drops, 2 fog layers, lightning, letterbox, gulls | VERIFIED COMPLETE |
| Logo → title → menu sequence | Startup idents (3), then `MenuTitleSequence` (D25): emblem → title card → menu, own stage clock, skippable, reduced-motion aware | VERIFIED COMPLETE (code + `-verifyD25`; see §12) |
| Navigation | Keyboard/controller menu buttons, save/load modals | VERIFIED COMPLETE |

## 4. Campaign — M1–M30 and D12

| Item | Observed state | Status |
|---|---|---|
| Mission assets | 31 (`Data/Missions/MIS_M1..M30` + `MIS_D12`), all `playable: 1` | VERIFIED COMPLETE |
| Chain | M1→…→M28→D12→M29→M30 via `autoStartMissionId`, M1 start-unlocked | VERIFIED COMPLETE |
| Objectives | 238 objective assets; 202 for M7–M30 + D12 (192 + 10), the rest M1–M6; all resolve to `D23:<id>:<obj>` events | VERIFIED COMPLETE |
| World representation | `D23CampaignWorld` builds mission stations + cast in the 260 m playable slice; D12 synthesised from its asset | VERIFIED COMPLETE (slice representation) |
| Station interaction | `D23ObjectiveStation` completes objectives through the real interaction path; D12 decision stations gate on the shipped frame console and a two-option panel | VERIFIED COMPLETE |
| **D12 gate** | Story Bible v1.5 §H.5 (Act IV), 12 minutes, between M28 and M29: 10 canon objectives, `d12_complete` flag, `charger.armed`, `frame.committed`, `counterweight.armed`, `psn.final_sent` written through the real console/panel | VERIFIED COMPLETE (see §12) |
| Full-chain runtime playthrough | `-verifyD25` walks M1→M30 + D12 in the built player and asserts the four endings' precedence | VERIFIED COMPLETE (`-verifyD25`) |
| Open-world scale | Playable campaign runs in the 260 m slice, not the full 70.3 km² canon area | PARTIALLY COMPLETE (documented limitation) |

## 5. Cinematics

| Item | Observed state | Status |
|---|---|---|
| Opening | `D20OpeningCinematic` (2:10 cut; C01-A deliberately skipped) | VERIFIED COMPLETE |
| C02, C15 | `D21CinematicLibrary` clips | VERIFIED COMPLETE |
| C11–C14 endings | `D22EndingService`, five-beat presentations, canonical precedence | VERIFIED COMPLETE |
| C01-A | `D21CinematicLibrary` in-engine clip (3 shots, 45 s), played as an environmental presentation | IMPLEMENTED AND COVERAGE-VERIFIED; NOT A RENDERED CHARACTER PERFORMANCE |
| C03–C10 | In-engine clips (2–4 shots each) staged on canon locations | IMPLEMENTED AND COVERAGE-VERIFIED; NOT A RENDERED CHARACTER PERFORMANCE |
| C16–C18 | Act transition clips (2 shots each) | IMPLEMENTED AND COVERAGE-VERIFIED; NOT A RENDERED CHARACTER PERFORMANCE |
| Character performance in cinematics | Camera/subtitle-level only; no rendered performance | PARTIALLY COMPLETE (honest limitation) |

## 6. Wildlife

| Item | Observed state | Status |
|---|---|---|
| Species | Goat, Gull, Rat, Eel — 4 prefabs | VERIFIED COMPLETE |
| Population | 51 agents placed on terrain/water in the playable slice (12 goats, 15 gulls, 21 rats, 3 eels) | VERIFIED COMPLETE |
| Behaviour | `WildlifeAgent` 12-state machine; per-species profiles; group alarm; gull flight | VERIFIED COMPLETE |
| Runtime proof | `-verifyD24` checks species counts, grounded placement, transitions, gull flight | VERIFIED COMPLETE |

## 7. Gameplay systems and equipment

| Item | Observed state | Status |
|---|---|---|
| Movement, interaction, inventory, survival | `ThirdPersonController`, `InteractableBase`, `PlayerInventory`, `PlayerSurvival` | VERIFIED COMPLETE |
| Tools | Field Cutter equips and swings (`-verifyD24`) | VERIFIED COMPLETE |
| Loading | Async island transition, milestone progress, blocked input, no double load (`-verifyD25Play`) | VERIFIED COMPLETE |
| Player combat | Light/heavy strikes, three-hit chain, guard, dodge i-frames, stamina prices (`-verifyD25Play`) | VERIFIED COMPLETE |
| Enemy combat | Warden health, hit reaction, stagger, telegraph, non-lethal defeat (`-verifyD25Play`) | VERIFIED COMPLETE |
| Controls reference | CONTROLS menu page and in-game F1 card | VERIFIED COMPLETE |
| Save/load | `SaveGameService`, slot round-trip verified | VERIFIED COMPLETE |
| HUD/UI | `Phase6UI`, objectives, notifications | VERIFIED COMPLETE |
| Military Radio / GOV-09 | Official paid asset unavailable; original Blender replacement in use | BLOCKED (official asset) / lawful replacement present |

## 8. Audio

| Item | Observed state | Status |
|---|---|---|
| Audio assets | 119 WAVs: ambience 7, weather 5, wildlife 7, combat 20, Foley 37, UI 10, radio 4, music 4, stings 3, cinematic 4, survival 18 | VERIFIED COMPLETE (every gameplay event has a cue; one listener enforced) |
| Mixing / spatialisation | Master/Music/SFX/Ambience buses persisted and applied; Warden/wildlife one-shots spatialised at their world positions; ducking under dialogue/cinematics | VERIFIED COMPLETE |
| Character voice | No recorded dialogue, no cast | BLOCKED (owner/voice dependency) |
| Lip-sync | Depends on voice masters | BLOCKED |
| Original score | Placeholder music beds only; no composed score | PARTIALLY COMPLETE |

## 9. World and graphics

| Item | Observed state | Status |
|---|---|---|
| Canon geography | Island 214 km² / playable 70.3 km² / Vessa 780 m / Cormorant 96 m recorded in canon; slice world built | PARTIALLY COMPLETE (slice built) |
| Terrain, vegetation, ocean, weather | Present in `Island_Phase6` and menu diorama | VERIFIED COMPLETE (slice) |
| URP lighting/post | URP pipeline, graphics settings persisted (D22) | VERIFIED COMPLETE |
| Performance | D24 measured 32.5 fps @ 2304×1440 on the Intel host | VERIFIED (measured) |

## 10. Platforms

| Item | Observed state | Status |
|---|---|---|
| macOS Intel | Built, runtime-verified on this host | VERIFIED COMPLETE |
| Windows x64 | Built, manifest-verified, never launched | IMPLEMENTED, NOT RUNTIME VERIFIED |
| macOS Apple Silicon | Built, manifest-verified, never launched | IMPLEMENTED, NOT RUNTIME VERIFIED |
| Signing/notarisation | Unsigned | BLOCKED (no certificates) |

## 11. Documentation and delivery

| Item | Observed state | Status |
|---|---|---|
| Report/DOCX/PDF/PPTX | `Project Reports/` exactly 3 files, D25 edition | VERIFIED COMPLETE (D25) |
| Wiki | 57 pages in `Documentation/06_D24_Release/wiki/`; GitHub wiki blocked by plan | BLOCKED (plan) |
| Registers | Character, wildlife, asset, mission, cinematic, audio, build and defect registers | VERIFIED COMPLETE (files in `Documentation/05_Registers/`) |

---

## D25 implementation plan derived from this audit

| Batch | Work | Target status after D25 |
|---|---|---|
| A | This matrix; D25 records; baseline tag | VERIFIED (documentation) |
| B | Character distinctness audit + Blender evidence render; honest gap record | PARTIALLY COMPLETE (documented) |
| C | Menu title-stage sequence + verification | VERIFIED COMPLETE |
| D | D12 gate mission, M28→D12→M29 chain, missions world support | VERIFIED COMPLETE |
| D | `-verifyD25` full M1–M30 + D12 walkthrough + four endings | VERIFIED COMPLETE |
| E | C01-A, C03–C10, C16–C18 in-engine cinematic clips + coverage check | IMPLEMENTED (environmental) |
| E | Wildlife behaviour verification extension | VERIFIED COMPLETE |
| F | Audio register; voice/lip-sync dependency record | BLOCKED (voice) documented |
| G | Performance re-measure | VERIFIED (measured) |
| H | D25 builds (3 platforms), checksums, notes, report/deck, GitHub push | VERIFIED as far as host allows |

Every row above that ends **BLOCKED** or **PARTIALLY COMPLETE** is carried into
`D25_DEFECT_REGISTER.md` with an owner, reason, dependency and next action.

---

## 12. D25 built-player verification record

Recorded from the real D25 macOS Intel player, 9 December 2026. The machine-readable
record is `Documentation/04_Audit/Evidence/D25/D25_BUILT_PLAYER_VERIFICATION.json`.

| Result | Value |
|---|---|
| D25 built-player checks | **61 passed / 0 failed / exit 0** |
| Campaign entries walked | **31/31** (M1–M30 + D12) |
| D12 world state | `charger.armed=true`, `frame.committed=true`, `counterweight.armed=true`, `psn.final_sent=true`, `d12_complete=true` |
| D12 completion position | immediately between M28 and M29 |
| Cast | 13 prefabs + Rowan; 13/13 distinct signatures; 13/13 with facial shape keys |
| Cinematic library | 14 in-engine clips (C01-A, C02–C10, C15–C18) |
| Wildlife | 51 agents (12 goats, 15 gulls, 21 rats, 3 eels); real state transitions and gull flight |
| Menu title sequence | 3 stages, real timeline, skippable, hands over to the menu |
| Endings | Open Channel → Standing Watch → Black Box → Clear Sky precedence preserved |

The D12 gate is driven through the shipped interaction path: the arm-charger station,
the real frame console (one mast disabled, legal Disclosure commit), the real
two-option Counterweight panel and the real final-PSN panel. The walkthrough clears an
active mission line before the console because the console correctly refuses to sit
under dialogue. No `ApplyForTest` or test-only grant is used.

The run also writes three captures: `D25_MENU_TITLE.png`, `D25_D12_GATE.png` and
`D25_CAMPAIGN_COMPLETE.png`.

## 13. Preserved regression suites

All three suites were re-run against the final D25 Intel player produced by
`D25Build.BuildAll`; logs are in `Documentation/04_Audit/Evidence/D25/`.

| Suite | Result | Notes |
|---|---|---|
| D23 regression | **113 passed / 0 failed / exit 0** | 31 entries / 202 D23 objectives; D12 adds 3 checks to the preserved 110 |
| D24 acceptance | **41 passed / 0 failed / exit 0** | 41 built-player checks preserved |
| Startup and menu | **14 passed / 0 failed / exit 0** | Idents, menu and ordering unchanged |

## 13a. Distribution and report checks

| Check | Result |
|---|---|
| `Builds/Release/D25_RELEASE_SHA256.txt` | 435 entries, `shasum -a 256 -c` → 0 failures |
| Spotlight / `mdfind` | exactly one `LAST SIGNAL.app`: `Builds/macOS/Intel` |
| `Project Reports/` | exactly three files, no subfolders |
| Report PDF | 116 pages, exported from the final DOCX |
| Presentation | 34 slides |
| Intel runtime record | `Documentation/04_Audit/Evidence/D25/D25_RUNTIME_INTEL.json` |

Where an expectation changed for D12 (30→31 missions, 192→202 D23 objectives), the
change is in source and visible in the diff. No check was removed or weakened.

## 14. Builds and evidence

| Item | Record |
|---|---|
| Windows x64 | `D25_BUILD_Windows_x64.json`, `runtime_tested_on_host: false` |
| macOS Intel | `D25_BUILD_macOS_Intel_Mono2x.json`; runtime proven by `D25_RUNTIME_INTEL.json` |
| macOS Apple Silicon | `D25_BUILD_macOS_AppleSilicon.noindex_IL2CPP.json`, `runtime_tested_on_host: false` |
| Distribution | `Builds/Release/D25_RELEASE_SHA256.txt`, `BUILD_NOTES_D25.md`, Windows ZIP |
| Report set | `Project Reports/LAST_SIGNAL_COMPLETE_PROJECT_REPORT.docx`, `.pdf`, `LAST_SIGNAL_COMPLETE_PROJECT_PRESENTATION.pptx` |

## 15. Status summary

- **VERIFIED COMPLETE:** D12 canon gate, 31-entry chain, menu title sequence, 14-clip
  library coverage, cast/wildlife checks, three-platform build production, Intel
  runtime verification, D25 evidence and reports.
- **IMPLEMENTED, NOT RUNTIME VERIFIED:** Windows x64 and Apple Silicon players.
- **PARTIALLY COMPLETE:** character performance in cinematics, AAA character art,
  animation set, full open-world traversal, performance target, final mix.
- **BLOCKED:** voice acting, lip-sync, original score/final mix, GOV-09 asset,
  signing/notarisation, GitHub Wiki publication.
- **DISCLOSED CANON GAP:** the M20.1 bonded-copy route does not raise `evidence_full`
  in normal play; Handover therefore remains unavailable from a real bonded copy.


## 16. GitHub publication (D25)

| Item | Record |
|---|---|
| Repository | `Ridma-kithara/LAST-SIGNAL`, private, `main` |
| Source push | D25 commits appended to the preserved history |
| Release | GitHub **D25** release with the three complete player packages and SHA-256 asset manifest |
| LFS | 93 tracked LFS objects, `git lfs fsck` OK; the players are release assets because the Free plan LFS quota cannot hold 2.7 GB |
| Wiki | 58-page Markdown source published in-repo; the GitHub Wiki is **not** published |
| Remote verification | see `D25_GITHUB_PUBLICATION.md` |

The publication record, including the exact remote integrity checks, is
`Documentation/07_D25_Production/D25_GITHUB_PUBLICATION.md`.

## 17. Installed build and play test (9 December 2026)

The D25 Intel application is installed at `/Applications/LAST SIGNAL.app` (Mach-O
x86_64, executable SHA-256 `c73624d2…`). The previous installed copy and the build-tree
copy are preserved under `Builds/Archive.noindex/D25_builds/`. Spotlight returns exactly
one `LAST SIGNAL.app`: the installed one.

| Suite (run from `/Applications/LAST SIGNAL.app/Contents/MacOS`) | Result | Exit |
|---|---|---|
| `-verifyD25` | 61 / 61 | 0 |
| `-verifyD24` | 41 / 41 (one timing-sensitive menu-composition flake on the first run; passed on re-run) | 0 |
| `-verifyStartup` | 14 / 14 | 0 |

The installed copy is byte-identical to the archived build. Gameplay verification is the
built-player campaign walkthrough, not a startup smoke test. Full record:
`D25_INSTALLATION_AND_PLAYTEST.md`; logs: `Documentation/04_Audit/Evidence/D25/D25_VERIFY_INSTALLED*.log`.
