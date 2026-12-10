# Audio and licence

## Shipped audio

**119 project-owned WAV files.** Every one is original procedural synthesis produced by the
project's own Python tools (`generate_d18_audio.py` and `generate_d25_audio.py`). No sample
library, no downloaded sound, no paid pack, no extracted commercial-game audio.

| Category | Files | Content |
|---|---:|---|
| Boot stings | 3 | RK VANTAGE, NEXUS FORGE, LAST SIGNAL (3.0 s mono) |
| Music beds | 4 | Menu, Island, Tension, Ending — functional beds, **not** a composed score |
| Ambience | 7 | Day/night jungle, coast waves, stream, frogs, insects, dread |
| Weather | 5 | Wave, thunder, rain loop, storm loop, wind loop |
| Wildlife | 7 | Bird ×3, goat ×2, rat, eel (spatial one-shots) |
| Combat | 20 | Impact, gunshot, light/heavy swing, guard, dodge, player hurt, enemy alert, enemy footsteps ×3, Warden melee, blocked, victory, disengage, player death |
| Foley | 37 | Grass/dirt/rock/wood/water footsteps, jump, land, heavy land, breath, pain, swim, crouch, door, station, craft, equip, crate, save, pickup, interact, bandage, drink, eat, gear, cloth |
| Radio | 4 | Static and beacon cues |
| UI | 10 | Menu, confirm, error, prompt |
| Cinematic | 4 | Transition, ending calm, ending tense, credits |
| Survival | 18 | Injury, shelter, water and location beds |

### Why the game used to fall silent

The menu scene owned the only `AudioListener`; the island scenes were authored without one.
Loading New Game destroyed the listener, so every island source played into nothing.
`AudioListenerGuard` now installs a listener on the active camera after every scene load and
removes duplicates, and `AudioDirector` re-asserts it every two seconds. The full runtime
audio probe (one listener, active island music, ambience built, 43/43 new clips, persisted
buses) passes 39/39 checks in the installed Intel build.

Movement, interaction, combat, wildlife, weather, loading and ending transitions are wired to
the real gameplay paths. Music and ambience duck under dialogue and cinematics, then resume.

## Mixer buses

The D25 pass replaces the single master slider with four persisted buses:

| Bus | Control | Applied by |
|---|---|---|
| Master | Settings → Audio | `AudioListener.volume` |
| Music | Settings → Audio | `AudioDirector` music sources |
| Sound Effects | Settings → Audio | UI clicks/hovers, foley and combat one-shots |
| Ambience | Settings → Audio | weather and location beds |

Values are stored in `PlayerPrefs` through `AudioBusSettings` and re-applied on load, so a
mix survives a restart. The old single master value is migrated into the Master bus once.
Combat one-shots are spatialised where they belong: Warden footsteps, gunshots,
melee and disengage at the enemy position, and player swings, impacts and pain at the player.
Wildlife calls are placed around the player. There is exactly one listener per scene and one
audio director across scene changes.

## What does not exist

- **No voice cast.** No line of dialogue is performed; everything is subtitle/text led.
- **No original score.** The four `MUS_*` files are loopable procedural beds.
- **No final mix or loudness pass.**
- **No lip-sync takes.**

## Branding media

| Asset | Owner | Audio |
|---|---|---|
| `RK_VANTAGE_LogoReveal.mp4` (5.0 s) | Owner-supplied | Silent |
| `NEXUS_FORGE_LogoReveal.mp4` (5.0 s) | Owner-supplied | Silent |
| `LAST_SIGNAL_LogoReveal.mp4` (3.2 s) | Owner-supplied | Silent |

The stings carry the sound; the videos are silent by design.

## Third-party material

| Asset | Author | Licence | Attribution |
|---|---|---|---|
| Bridge | **kakoyto** (Fab) | **CC BY 4.0** | **Required:** "Bridge" by kakoyto, licensed under CC BY 4.0 |
| Wooden Crate | Max3d (Fab) | Fab Standard License (Personal) — **excluded from the public source** | No |
| Power Cable | Quixel Megascans (Fab) | Fab Standard License (Personal) — **excluded from the public source** | No |
| Military Radio | DTry (Fab) | **Not purchased** | — |
| Vintage Radio stand-in | Poly Haven | CC0 1.0 | No (credit kept voluntarily) |
| 28 texture maps | Poly Haven | CC0 1.0 | No (authors credited in `NOTICE.md`) |

Unity's own registry packages are resolved on first open and are not redistributed.

Full record: [`D24_AUDIO_AND_LICENCE_REGISTER_v1.0.md`](https://github.com/Ridma-kithara/LAST-SIGNAL/blob/main/Documentation/04_Audit/D24_AUDIO_AND_LICENCE_REGISTER_v1.0.md)
and the repository [`NOTICE.md`](https://github.com/Ridma-kithara/LAST-SIGNAL/blob/main/NOTICE.md).
