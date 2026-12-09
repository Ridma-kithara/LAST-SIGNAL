# D24 — Cinematic Coverage Report (v1.0)

**Record date:** 8 December 2026
**Project:** LAST SIGNAL — RK VANTAGE GAMES / NEXUS FORGE
**Authority:** Production Bible v1.4 §K.1, §K.11; Story Bible v1.5 §K.7
**Determination:** **THE THREE STARTUP IDENTS, C01 (PROVISIONAL, 2:10), C02, C15 AND THE C11–C14 ENDINGS PLAY IN THE BUILT PLAYER. C01-A (THE 45-SECOND COCKPIT CRASH) AND C03–C10/C16–C18 REMAIN UNPRODUCED AND ARE NOT CLAIMED. STARTUP BRANDING IS NOW THE THREE OWNER-SUPPLIED VIDEO MASTERS.**

---

## A. Startup branding idents (new in D24)

| Stage | Asset | Duration | Source | Fallback |
|---|---:|---:|---|---|
| 1 | `Branding/Video/RK_VANTAGE_LogoReveal` | 5.0 s | Owner-supplied H.264 MP4, 1920×1080, no audio track | Static `LogoReveal` sprite + `STING_RK_VANTAGE.wav` |
| 2 | `Branding/Video/NEXUS_FORGE_LogoReveal` | 5.0 s | Owner-supplied H.264 MP4, 1920×1080, no audio track | Static sprite + `STING_NEXUS_FORGE.wav` |
| 3 | `Branding/Video/LAST_SIGNAL_LogoReveal` | 3.2 s | Owner-supplied H.264 MP4, 1920×1080, no audio track | Static sprite + new `STING_LAST_SIGNAL.wav` |

`StartupSequence` checks `VideoAvailable` per stage, uses `prepareCompleted` with a
timeout before starting playback, applies a skip grace period so a held key cannot
immediately bypass the sequence, and falls back per stage to a sprite if the platform
cannot decode the clip. `StageCount == 3` and `CurrentStageName` are asserted by
`-verifyStartup` in the shipped player (14 PASS, 0 FAIL) with `SkipIntros` forced off
for the run.

Owner request satisfied: RK VANTAGE → NEXUS FORGE → LAST SIGNAL game name, in that
order, before the menu. Logos do not replay on returning from Settings/Credits because
the sequence exists only in the boot scene and the menu never re-enters it.

## B. Story cinematics

| ID | Title | Canon length | Implementation | Status |
|---|---|---:|---|---|
| C01 | The Fall | 2:10 | `D20OpeningCinematic`, 10 authored shots on the Act I set and canonical island; approved M1 lines as subtitles | **PARTIAL** — no C01-A/B performance, no voice, no cockpit interior |
| C02 | The Island | 0:45 | `D21CinematicPlayer` + `D21CinematicLibrary.C02`, four-shot flyover on canon geography | **IMPLEMENTED** |
| C15 | Act I Transition | 0:30 | `D21CinematicLibrary.C15`, M6 transition | **IMPLEMENTED** |
| C03 | Tideline | 0:50 | — | **NOT IMPLEMENTED** (village art, NPC performances absent) |
| C04 | The Pulse | 0:40 | — | **NOT IMPLEMENTED** (no pulse VFX) |
| C05 | The Choir | 0:55 | — | **NOT IMPLEMENTED** (Hollows/Choir/Cantor staging absent) |
| C06 | The Reunion | 1:40 | — | **BLOCKED** (Noor performance/model/voice) |
| C07 | The Ledger | 1:20 | — | **BLOCKED** (Noor/Ostrander performances) |
| C08 | The Window | 0:35 | — | **NOT IMPLEMENTED** |
| C09 | The Long Night | 0:50 | — | **NOT IMPLEMENTED** |
| C10 | The Burst | 1:10 | — | **NOT IMPLEMENTED** (tower interior/emitter VFX absent) |
| C11 | Clear Sky | 2:00 | Five-beat in-engine ending | **PARTIAL** — real camera beats, subtitle-led performance |
| C12 | Black Box | 2:00 | Five-beat in-engine ending | **PARTIAL** |
| C13 | Open Channel | 2:20 | Five-beat in-engine ending | **PARTIAL** |
| C14 | Standing Watch | 2:20 | Five-beat in-engine ending | **PARTIAL** |
| C16–C18 | — | — | — | **NOT IMPLEMENTED** |

### C01-A status (explicit)

C01-A is the first-person cockpit crash that opens C01. It is **not shot**. The
current C01 opens at 0:45 with the two approved M1 lines over environment beats and
never shows the cockpit interior or Maren's death performance. Producing it requires
a cockpit set, a Maren performance with facial/lip-sync work and an approved voice
take, none of which exist in this project. It is therefore recorded as
**OPEN / BLOCKED**, not as delivered.

## C. Ending structure (C11–C14)

All four endings share the canonical five beats (tuning room → acknowledgement →
island → outcome → title card) at 2:00 for C11/C12 and 2:20 for C13/C14. Each is a
real in-engine presentation with camera moves on the relay hut and island, not a
black screen with text. Beat 4 is subtitle-led. Credits follow every ending and no
fifth ending is reachable.

## D. Verification

| Check | Result |
|---|---|
| Startup idents in built player | 14 PASS / 0 FAIL, exit 0 |
| Three VideoClips load and total ≥ 12 s | Pass (13.2 s authored) |
| LAST SIGNAL sting present | Pass |
| Menu handed off after idents | Pass |
| C01 playback, input lock, subtitle, control return (D22 regression on D23 build) | 96/96 Pass |
| C11–C14 duration/last shot/title read from live clip | Pass (D22 harness, preserved) |

Captures: `Evidence/D24/D24_BUILT_STARTUP_RK.png`,
`D24_BUILT_STARTUP_NEXUS.png`, `D24_BUILT_STARTUP_LAST_SIGNAL.png`,
`D24_BUILT_STARTUP_MENU.png`.

## E. Limitations

- No approved voice, score or final mix is attached to any cinematic.
- C01–C14 character-performance beats are subtitle-led; there is no facial animation
  or lip-sync in playback.
- C01-A and C03–C10/C16–C18 are missing; the campaign's connective scenes are
  station/dialogue driven instead.
- Startup videos depend on platform H.264 decoding; the sprite fallback exists but
  was not exercised on a platform that fails to decode (both host platforms here
  decode H.264).
