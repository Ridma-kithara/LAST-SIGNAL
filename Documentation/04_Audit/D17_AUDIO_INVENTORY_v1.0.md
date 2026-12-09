# D17 — Whole-Project Audio Inventory, Traceability and Gap Report (v1.0)

**Record date:** 6 December 2026
**Status:** Audit complete; B1a logo stings created and inventoried; full voice / wildlife / soundtrack / cinematic audio production still open.
**Authorizing instruction:** Owner prompt of 6 December 2026 — D17 + B1 + B1a + complete audio/final-delivery audit.

> **D18 addendum (6 December 2026):** This D17 inventory is preserved as the historical record. D18 added 48 original procedural WAVs under `UnityProject/Assets/_Project/Resources/Audio/` and a persistent `AudioDirector`; see `Documentation/04_Audit/D18_CONSOLIDATED_EXECUTION_REPORT_v1.0.md`. The D17 finding that no voice cast, composed soundtrack or final mix exists remains true.

---

## 1. Method and scope

- Whole-project audio sweep: every audio file type (`.wav`, `.mp3`, `.ogg`, `.aiff`, `.aif`, `.flac`) plus audio-related metadata and the synthesised-audio register.
- Exclusion list (not game content): `Library/`, `_backups/`, `Logs/`, `Temp/`, `obj/`, `bin/`, editor caches.
- Source categories inventoried: Unity `Assets/_Project/Audio/**`, Unity `Assets/_Project/Resources/**` (Boot stings), `Documentation/03_Production/Cinematic/Audio/**`, `Logos/**` (identity animation audio), synthesised-audio register (`PHASE5_AUDIO_REGISTER.json`).
- Licence verification per file: register-declared origin (original synthesised, project-owned; not a field recording) or file-level metadata.
- Integration status per clip: code wiring (`AmbienceDirector`, `IslandWeather`, `WildlifeAgent`, `AudioLipSync`, `AudioService`, `LogoReveal`/`StartupSequence`) and scene/prefab assignment.
- Honest status vocabulary used throughout: `EXISTS_AND_VERIFIED`, `EXISTS_BUT_NOT_INTEGRATED`, `EXISTS_BUT_LICENCE_UNVERIFIED`, `MISSING`, `NOT_REQUIRED`, `REQUIRES_OWNER_DECISION`.

## 2. Audio files found (project-wide)

### 2.1 Unity runtime audio — Phase 5 synthesised bed and creature library

| # | File | Category | Duration | Format | Ch / Rate | Bytes | Loop | Licence | Provenance |
|---|---|---|---|---|---|---|---|---|---|
| A1 | `UnityProject/Assets/_Project/Audio/Phase5/AMB_DayJungle_Loop.wav` | Ambience / environment / weather | 60.0 s | WAV | 2 / 44100 | 10,584,044 | yes | Original synthesised, project-owned | `Tools/Phase5/generate_phase5_audio.py`; not a field recording |
| A2 | `UnityProject/Assets/_Project/Audio/Phase5/AMB_NightJungle_Loop.wav` | Ambience / environment / weather | 60.0 s | WAV | 2 / 44100 | 10,584,044 | yes | Original synthesised, project-owned | same |
| A3 | `UnityProject/Assets/_Project/Audio/Phase5/AMB_Stream_Loop.wav` | Ambience / environment | 20.0 s | WAV | 2 / 44100 | 3,528,044 | yes | Original synthesised, project-owned | same |
| A4 | `UnityProject/Assets/_Project/Audio/Phase5/AMB_CoastalWind_Loop.wav` | Ambience / environment | 30.0 s | WAV | 2 / 44100 | 5,292,044 | yes | Original synthesised, project-owned | same |
| A5 | `UnityProject/Assets/_Project/Audio/Phase5/AMB_Rain_Loop.wav` | Ambience / weather | 24.0 s | WAV | 2 / 44100 | 4,233,644 | yes | Original synthesised, project-owned | same |
| A6 | `UnityProject/Assets/_Project/Audio/Phase5/AMB_Dread_Loop.wav` | Ambience / horror zone | 32.0 s | WAV | 2 / 44100 | 5,644,844 | yes | Original synthesised, project-owned | same |
| S1 | `UnityProject/Assets/_Project/Audio/Phase5/SFX_BirdCall_A.wav` | Wildlife | 3.0 s | WAV | 1 / 44100 | 264,644 | no | Original synthesised, project-owned | same |
| S2 | `UnityProject/Assets/_Project/Audio/Phase5/SFX_BirdCall_B.wav` | Wildlife | 3.0 s | WAV | 1 / 44100 | 264,644 | no | Original synthesised, project-owned | same |
| S3 | `UnityProject/Assets/_Project/Audio/Phase5/SFX_BirdCall_C.wav` | Wildlife | 3.0 s | WAV | 1 / 44100 | 264,644 | no | Original synthesised, project-owned | same |
| S4 | `UnityProject/Assets/_Project/Audio/Phase5/SFX_BirdFlush.wav` | Wildlife | 1.8 s | WAV | 1 / 44100 | 158,804 | no | Original synthesised, project-owned | same |
| S5 | `UnityProject/Assets/_Project/Audio/Phase5/SFX_HornbillCall.wav` | Wildlife | 3.0 s | WAV | 1 / 44100 | 264,644 | no | Original synthesised, project-owned | same |
| S6 | `UnityProject/Assets/_Project/Audio/Phase5/SFX_MacaqueCall.wav` | Wildlife | 2.4 s | WAV | 1 / 44100 | 211,724 | no | Original synthesised, project-owned | same |
| S7 | `UnityProject/Assets/_Project/Audio/Phase5/SFX_BoarGrunt.wav` | Wildlife / gameplay | 1.8 s | WAV | 1 / 44100 | 158,804 | no | Original synthesised, project-owned | same |
| S8 | `UnityProject/Assets/_Project/Audio/Phase5/SFX_DeerAlarm.wav` | Wildlife | 1.4 s | WAV | 1 / 44100 | 123,522 | no | Original synthesised, project-owned | same |
| S9 | `UnityProject/Assets/_Project/Audio/Phase5/SFX_FrogChorus.wav` | Wildlife | 15.0 s | WAV | 2 / 44100 | 2,646,044 | yes | Original synthesised, project-owned | same |
| S10 | `UnityProject/Assets/_Project/Audio/Phase5/SFX_InsectSwarm.wav` | Wildlife | 15.0 s | WAV | 1 / 44100 | 1,323,044 | yes | Original synthesised, project-owned | same |
| S11 | `UnityProject/Assets/_Project/Audio/Phase5/SFX_ButterflyWing.wav` | Wildlife | 0.8 s | WAV | 1 / 44100 | 70,604 | no | Original synthesised, project-owned | same |
| S12 | `UnityProject/Assets/_Project/Audio/Phase5/SFX_WaterSplash.wav` | Gameplay | 1.6 s | WAV | 1 / 44100 | 141,164 | no | Original synthesised, project-owned | same |

### 2.2 New in D17 — startup ident stings

| # | File | Category | Duration | Format | Ch / Rate | Bytes | Loop | Licence | Provenance | Status |
|---|---|---|---|---|---|---|---|---|---|---|
| B1 | `UnityProject/Assets/_Project/Resources/Boot/STING_RK_VANTAGE.wav` | UI / boot | 3.0 s | WAV | 1 / 44100 | 264,644 | no | Original synthesised, project-owned | Generated procedurally 6 Dec 2026 (D17) | Integrated via `StartupSequence` → `LogoReveal` → `AudioSource` |
| B2 | `UnityProject/Assets/_Project/Resources/Boot/STING_NEXUS_FORGE.wav` | UI / boot | 3.0 s | WAV | 1 / 44100 | 264,644 | no | Original synthesised, project-owned | Generated procedurally 6 Dec 2026 (D17) | Integrated via `StartupSequence` → `LogoReveal` → `AudioSource` |

### 2.3 Cinematic audio

| # | File | Category | Duration | Format | Ch / Rate | Loop | Licence | Provenance | Status |
|---|---|---|---|---|---|---|---|---|---|
| C1 | `Documentation/03_Production/Cinematic/Audio/PROLOGUE_AMBIENCE.wav` | Cinematic ambience | 28.0 s | WAV | 2 / 44100 | — | Original synthesised, project-owned (per Phase 4 cinematic pipeline) | `Tools/Cinematic/generate_prologue_audio.py` | Source verified; integration into the delivered cinematic slice pending |

### 2.4 Logo identity animation audio

The RK VANTAGE / NEXUS FORGE / LAST SIGNAL logo MP4s and Blender animation sources exist under `Logos/`, but the delivered runtime uses **original synthesised stings** (D17) rather than the animated exports; the animated MP4s remain source/evidence assets.

## 3. Category audit

| Category | Finding | Status |
|---|---|---|
| Ambience / environment / weather | 6 synthesised loops present and wired (AmbienceDirector + IslandWeather). | `EXISTS_AND_VERIFIED` for delivered slice; `EXISTS_AND_VERIFIED` |
| Wildlife / creature SFX | 12 synthesised creature cues present; wired through `WildlifeAgent` → `SpeciesProfile.callSfx` / `fleeSfx` (species assets present with assigned cues). | `EXISTS_AND_VERIFIED` |
| Gameplay SFX | Water splash present; gameplay Foley (footsteps, cloth, equipment) not authored in delivered slice. | `EXISTS_BUT_NOT_INTEGRATED` (partial) for authored set; `MISSING` for full gameplay Foley |
| Cinematic ambience | Prologue ambience present; cinematic mix/music not authored in delivered slice. | `EXISTS_AND_VERIFIED` source; `EXISTS_BUT_NOT_INTEGRATED` for delivered cinematic mix |
| UI / boot stings | D17 created two original stings and integrated into boot sequence (`StartupSequence` → `LogoReveal`). | `EXISTS_AND_VERIFIED` (D17) / `EXISTS_BUT_NOT_INTEGRATED` → now `EXISTS_AND_VERIFIED` after B1a |
| Voice | No voice assets in delivered slice. | `MISSING` (full production deferred to P16) / `NOT_REQUIRED_WITH_DOCUMENTED_REASON` for delivered slice |
| Music / soundtrack | No music assets in delivered slice. | `MISSING` (full production deferred to P16) |

## 4. Traceability matrix (clip → requirement → classification)

| Clip | Requirement ref | Classification | Notes |
|---|---|---|---|
| AMB_* (6) | Story Bible audio requirements; Production Bible §J | `VERIFIED_AND_INTEGRATED` | Wired via AmbienceDirector / IslandWeather |
| SFX_* (12) | Story Bible wildlife/audio requirements; P05 asset contract | `VERIFIED_AND_INTEGRATED` | Wired via WildlifeAgent + species profiles |
| PROLOGUE_AMBIENCE.wav | Cinematic deliverable | `VERIFIED_SOURCE_NOT_INTEGRATED` | Source exists, licence verified, delivered-cinematic integration pending |
| STING_RK_VANTAGE.wav | B1a boot audio | `VERIFIED_AND_INTEGRATED` | Created in D17, wired via StartupSequence |
| STING_NEXUS_FORGE.wav | B1a boot audio | `VERIFIED_AND_INTEGRATED` | Created in D17, wired via StartupSequence |
| Voice assets | P16 full production | `MISSING_SOURCE` | No voice source exists in delivered scope |
| Music / cinematic score | P16 full production | `MISSING_SOURCE` | No music source exists in delivered scope |

## 5. Gaps and missing future deliverables by phase

| Phase | Missing item | Reason / disposition |
|---|---|---|
| D17 (executed) | Full boot sting set (menu UI stings, transition stings) | Deferred; B1a delivered only brand stings |
| P05 (delivered) | Gameplay Foley (footsteps, cloth, equipment, interact) | Partial delivered set only |
| P16 (future) | Full voice production (cast, direction, recording, lip sync integration) | Owner decision pending; licence/recording constraints |
| P16 (future) | Full cinematic music / score | Owner decision pending |
| P16 (future) | Complete wildlife SFX coverage (species not yet authored) | Owner decision pending |

## 6. Honest closure

- Only logo stings were created during D17; no full voice/wildlife/soundtrack/P16 production was started.
- No paid or third-party audio was acquired.
- The delivered slice therefore remains honest about audio status: ambience + creature cues + boot stings exist and are integrated; voice, full Foley, music, cinematic mix are not delivered and are tracked as future-phase items.
