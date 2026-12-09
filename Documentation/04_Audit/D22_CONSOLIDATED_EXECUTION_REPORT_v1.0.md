# D22 — Consolidated Execution Report (v1.0)

**Record date:** 7 December 2026  
**Project:** LAST SIGNAL — RK VANTAGE GAMES / NEXUS FORGE  
**Engine:** Unity 6 URP (`6000.6.7f1`, URP 17.6.0)  
**Build host:** macOS x86_64, Intel i9-9980HK / 64 GB / AMD Radeon Pro 5500M 8 GB  
**Reference:** *Alan Wake Remastered* (2021), used at the level of publicly documented technique and mood only  
**Determination:** **PARTIALLY COMPLETE — D22 IMPLEMENTED AND VERIFIED REAL URP GRAPHICS CONTROLS AND ALL FOUR CANONICAL ENDING PRESENTATIONS IN THE macOS INTEL BUILD, AND PRODUCED macOS INTEL, macOS APPLE SILICON AND WINDOWS X64 BUILDS. THE CANONICAL CAST, WILDLIFE, CAMPAIGN M7–M30, MOST CINEMATICS, VOICE, SCORE AND AAA ART REMAIN ABSENT OR BLOCKED.**

---

## A. Executive summary

D22 built on the preserved D21 baseline and delivered:

1. **Real graphics controls.** `D22GraphicsSettings` exposes render scale, texture
   quality, shadow quality, anti-aliasing, V-Sync, post-processing, motion blur, depth
   of field and SSAO. Every value maps to a real URP/engine setting, persists, and was
   read back in the built player.
2. **Real SSAO.** A `ScreenSpaceAmbientOcclusion` renderer feature is authored into
   `URP_AssetTest_Renderer.asset` and gated to High/Ultra. Low/Medium keep the cheaper
   path. On/off is a real renderer state, captured and verified.
3. **Four canonical endings.** C11 Clear Sky, C12 Black Box, C13 Open Channel and
   C14 Standing Watch now run as five-beat, in-engine sequences on the canonical island
   and relay hut, at the canon lengths 2:00/2:00/2:20/2:20, ending on the canonical
   title card. The end screen and automatic credit roll follow every ending. No fifth
   ending exists.
4. **Ending review playback.** `-reviewEndings` plays C11–C14 in real time from the
   built player; a 960×540 review video was exported.
5. **Three native builds.** macOS Intel x86_64 (Mono), macOS Apple Silicon arm64
   (IL2CPP) and Windows x64 (Mono), all architecture-verified, under
   `/Users/ridma/Games/LAST_SIGNAL_BUILDS/`.
6. **No regression.** The D21 cinematic, intro/continue, startup and smoke suites all
   pass on the final Intel build, as do EditMode 116/116 and PlayMode 66/66.

D22 does **not** deliver the 13 non-Rowan named characters, four missing canonical
wildlife species, C01-A, C03–C10, C16–C18, M7–M30, D12, approved voice, score, final
AAA art, a measured 60 fps profile, or runtime proof on Apple Silicon/Windows. Those
are recorded as open or blocked, not as completed.

---

## B. Source authority and canon preservation

| Source | Status | SHA-256 |
|---|---|---|
| Story Bible v1.5 | authoritative | `c38b8ba64ab0a75b5b8351bfeddba93c13d599885582109ecc2644c225d726b5` |
| Production Bible v1.4 | authoritative | `bad103fc6622440c8441674783518501a3fa46da738e18e9700f6192908eaeb0` |
| Production Bible §K.11 | ending structure | read-only |
| `Documentation/Final/` | untouched | D22 did not modify it |

Canon constants preserved: 214 km² island, 70.3 km² playable, 143.7 km² scenic,
~22×14 km, Mount Vessa exactly 780 m, Cormorant Tower 96 m, approved regions and
landmarks. The four endings retain the §B.18.3 precedence **Open Channel → Standing
Watch → Black Box → Clear Sky** and the §K.1 presentation IDs **C11 Clear Sky, C12 Black
Box, C13 Open Channel, C14 Standing Watch**.

No reference asset, code, audio, text or frame from *Alan Wake Remastered* entered the
project. The local reference copy was a cracked Windows distribution and was not
inspected or used.

---

## C. What was implemented

| Area | Implementation | Built-player verification |
|---|---|---|
| Graphics settings | `D22GraphicsSettings`, Graphics Options panel, persistence | 23 graphics/render-path checks passed |
| SSAO | URP renderer feature; High/Ultra gate; runtime toggle | Feature + on/off checks; captures |
| Motion blur / DOF | URP volume overrides, off by default | Activate/deactivate checks |
| Ending library | `D22EndingLibrary` C11–C14, five shots, canonical durations | Clip, duration and title checks |
| Ending service | `D22EndingService`, resolver trigger, end screen, credits, F9 preview | 22 checks per ending |
| Cinematic runtime | `D21CinematicPlayer` extended with `HoldOnFinish` / `Finished` | 34/34 cinematic checks |
| Review playback | `D22EndingReview`, `-reviewEndings` | Four endings completed; video exported |
| Build pipeline | `D22Build.BuildAll` for Intel/ARM64/Windows | Three build JSON reports, 0 errors |
| Slot safety | Slot 3 with backup/restore in verification; `.bak` recovery | No save-write failures; 52/52 intro-continue |

---

## D. What was verified, and where

| Verification | Environment | Result |
|---|---|---:|
| `-verifyD22` | Built macOS Intel player | **96 / 96 passed, 0 failed** |
| `-verifyCinematic` | Built macOS Intel player | **34 / 34 passed, 0 failed** |
| `-verifyIntroContinue` | Built macOS Intel player | **52 / 52 passed, 0 failed** |
| `-verifyStartup` | Built macOS Intel player | **10 / 10 passed, 0 failed** |
| `-smokeTest` | Built macOS Intel player | **132 / 132 passed, 0 failed** |
| EditMode | Unity editor | **116 / 116 passed, 0 failed** |
| PlayMode | Unity editor | **66 / 66 passed, 0 failed** |
| `-reviewEndings` | Built macOS Intel player | 4 endings completed, video exported |

Evidence is in `Documentation/04_Audit/Evidence/D22/`:
`D22_BUILT_VERIFY.log`, `D22_REGRESSION_*.log`, `D22_EDITMODE_RESULTS.xml`,
`D22_PLAYMODE_RESULTS.xml`, `D22_BUILD_*.json`, 19 ending/graphics captures and the
review playback log. The D21 evidence set was not overwritten.

### D.1 Evidence manifest

`Documentation/04_Audit/Evidence/D22/D22_EVIDENCE_MANIFEST.sha256` records the
SHA-256 of the authoritative source bibles, all D22 reports, all D22 evidence
files, the reissued dataset, both v1.3 traceability matrices, the preserved D21
manifest, the three platform executables, the Windows friend-test ZIP, the review
video and the release checksum file.

| Manifest | Entries | Verification result |
|---|---:|---|
| `D22_EVIDENCE_MANIFEST.sha256` (project evidence) | 80 | **80 / 80 OK** |
| `LAST_SIGNAL_BUILDS/Checksums/D22_RELEASE_SHA256.txt` (release tree) | 1,243 | **1,243 / 1,243 OK** |

Verification used `shasum -a 256 -c` from the project root and the release root
respectively; both exited `0`. No hash mismatch was found.

---

## E. Build matrix

| Platform | Architecture | Backend | Size | Warnings | Runtime tested |
|---|---|---|---:|---:|---|
| macOS Intel | x86_64 | Mono2x | 774,099,093 B | 1 (Intel deprecation) | **Yes** |
| macOS Apple Silicon | arm64 | IL2CPP | 815,474,115 B | 0 | No |
| Windows | x86_64 | Mono2x | 765,533,922 B | 0 | No |

Executable SHA-256:

- Intel: `b9191d084b9cfe0d66b093f2d12584f061ea360cd215186f22e01fc117f0f57b`
- Apple Silicon: `ea1b0f889b9fbe57c3acbd16f2ca3cd9d9ba246acb8e6f21716adac9d80034d6`
- Windows: `142f686db14f0c22a202e4ef1ef78a0b4f5b18e1d7e37039f8d11e94364dea89`

Windows friend-test ZIP: 424,114,317 B,
SHA-256 `be02eb6fe14e1736248588d49e56458c1ba6e58ae7fc29e0fa4faa40f769015f`.

macOS builds are ad-hoc signed and not notarized; Windows is unsigned.

---

## F. Canonical coverage

### F.1 Characters

| Measure | Count |
|---|---:|
| Named cast required | 14 |
| Verified complete (model + rig + animation + facial + voice + scenes) | **0** |
| Real model + rig | 1 (Rowan) |
| Named box proxy + dialogue | 3 (Nuwan, Isha, Miri) |
| Text only | 1 (Maren) |
| Absent | 9 |
| Approved voice cast | 0 |

The four ending beats that require a person are staged on the canonical location and
carried by subtitles. No proxy is presented as a final character.

### F.2 Wildlife

| Measure | Count |
|---|---:|
| Canonical species | 6 |
| Proxy with model + controller + profile | 2 (wild boar, land crab) |
| Absent | 4 (feral goat, reef eel, rat swarm, gull flock) |
| Fully matching §G.4 | 0 |
| Non-canonical regional proxies | 6 |

No wildlife appears in the endings, because the canon species required by those beats
do not exist.

### F.3 Story objects

| Measure | Count |
|---|---:|
| Key objects registered | 35 |
| Functional but primitive | 17 |
| Absent | 18 |
| Verified final hero asset | 0 |

The frame console and ending titles/credits are functional presentation objects; they
are not counted as final props.

### F.4 Cinematics

| Status | Cinematics |
|---|---:|
| Partial / implemented with limits | 7 (C01, C02, C11, C12, C13, C14, C15) |
| Not implemented | 11 (C03–C10, C16–C18) |
| Verified as final AAA cinematics | 0 |

---

## G. What remains incomplete or blocked

### G.1 Incomplete (implemented but below target)

- Ending interiors and character beats are placeholder/subtitle-limited.
- Credits cannot be skipped or accelerated by the player.
- Graphics are functional but the island, sets and props remain primitive.
- No measured 60 fps profile or D22 profiler capture.
- Review video is one combined 9.5-minute capture, not four separate clips.
- No installer, version stamp or notarization in the build pipeline.

### G.2 Blocked

- **Cast:** 13 non-Rowan named characters lack models, rigs, animations and approved
  voices. Noor, Ostrander, Kestrel, Pell, Cantor, Hal and Rusk are absent; Strand/Vask
  have only box-level Warden proxies; Maren is text-only.
- **Wildlife:** feral goat, reef eel, rat swarm and gull flock are absent; boar and crab
  are proxies.
- **Campaign:** M7–M30, D12, Acts II–V, C03–C10/C16–C18 and the natural ending trigger
  are absent. Endings resolve from QA state or a future `burst.completed` flag.
- **Audio:** no approved voice cast, score or final mix.
- **Platforms:** Windows and Apple Silicon runtime behaviour is unverified; no such
  hardware is available locally.
- **Reference:** the local *Alan Wake Remastered* copy is cracked and was not used; only
  public documentation and project captures inform the comparison.
- **GOV-09 Military Radio:** unacquired. The custom Blender replacement route continues.

### G.3 Approval-dependent

- Reissuing `Documentation/Final/` requires explicit owner approval. D22 left it
  untouched.
- Shared hair/cloth shader adoption remains `REQUIRES_OWNER_APPROVAL` (`CHR-24`).
- Installing the macOS app into `/Applications` requires the owner's permission. The
  build is portable and should be launched directly from the build folder.

---

## H. Platform runtime statement

| Platform | Build produced | Architecture verified | Runtime tested |
|---|---|---|---|
| macOS Intel | Yes | Yes (x86_64) | **Yes — all suites** |
| macOS Apple Silicon | Yes | Yes (arm64) | No |
| Windows x64 | Yes | Yes (PE32+ x86-64) | No |

No performance, input, GPU or parity claim is made for Apple Silicon or Windows until
those builds are launched on real hardware.

---

## I. Defects

The full register is `D22_DEFECT_REGISTER_v1.0.md`. No open blocker exists in the
tested Intel build. The Continue-transition race seen once was mitigated and passed
five consecutive runs, but is not claimed as a proven root-cause fix. The save-slot and
backup-recovery defects were fixed and re-verified.

---

## J. Final verdict

**PARTIALLY COMPLETE.**

D22 is a real, verified increment: the graphics settings work in the built player, all
four canonical endings are present as in-engine five-beat sequences with title cards and
credits, three native platform builds exist, and every D21 and D22 automated suite
passes on macOS Intel. The 80-entry project evidence manifest and the 1,243-entry
release checksum manifest both verify without a mismatch. It is not a complete game. The
cast, wildlife, campaign spine, most cinematics, voice, score, AAA art, measured
performance and Windows/Apple Silicon runtime proof remain absent or blocked. The
limitation is recorded openly rather than covered by proxy content.
