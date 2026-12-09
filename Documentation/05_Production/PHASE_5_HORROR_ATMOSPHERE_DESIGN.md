# LAST SIGNAL — Phase 5 Horror and Atmosphere Design

Status: implemented Phase 5 design note.
Scene: `UnityProject/Assets/Scenes/Island_Phase5.unity`.
Canon sources: `Documentation/02_Story_Bible/LAST_SIGNAL_Story_Bible_Part_1_v1.5.md`
(§C.2 geography, §F regional identities) and
`Documentation/03_Production_Bible/LAST_SIGNAL_Production_Implementation_Bible_Part_2_v1.3.md`.
No new story character, faction, event or location name is introduced here.

## 1. Design rule

The island is not a permanently dark horror map. It is a bright, humid tropical
island that occasionally sounds and feels wrong. Horror is a **local contrast**:
the player should feel the relief of sunlight, wind and birdcall, then notice that
one hollow, one ridge or one service route has gone quiet.

The implementation therefore separates three layers:

1. **Baseline world mood** — time of day, weather, sky, fog and ambience. This is
   bright by day, golden at dusk and readable at night.
2. **Local dread** — five authored zones that raise post-process grading, fog and
   a low drone only while the player is inside them.
3. **Future scripted horror** — jump scares, stalkers, hallucinations and story
   events are deliberately not implemented in Phase 5.

## 2. Time of day

`IslandTimeOfDay` drives the sun, moon, sky material, ambient trilight, fog,
exposure and reflection intensity.

| Phase | Hours | Intent | Runtime result |
|---|---|---|---|
| Dawn | 05:30–08:30 | Relief, birds, wet ground | Warm low sun, lifting fog |
| Day | 08:30–16:30 | Beauty and orientation | Bright key, high ambient, clear silhouettes |
| Dusk | 16:30–19:30 | Transition and unease | Orange sun, warmer haze, longer shadows |
| Night | 19:30–05:30 | Tension without blindness | Blue moon key, ambient floor 0.55, dense but finite fog |

The clock starts at **09:24** and completes a full day in 24 real minutes by
default. It is paused in tests. The night ambient floor (0.55) and moon key
(0.55 at full night, pitched down toward the island) are intentional: the player
must still read the trail, the bridge and the tree line.

## 3. Canon locations used in the Phase 5 slice

Phase 4/5 model the southern slice of the island, not the full canonical map.
The zones below are local encounters that use canon landmark identities. They
must be re-sited when the full island geography is built.

| Zone id | Canon location | Phase 5 placement | Radius | Dread | Design note |
|---|---|---|---|---|---|
| `DREAD_Hollows` | The Hollows | Forest depression west of the trail | 30 m | 0.72 | The first place the island sounds wrong; dense canopy and damp ground |
| `DREAD_MeridianAnnex` | Meridian Annex | High eastern plateau | 26 m | 0.56 | The old administration route watches the trail from above; exposed wind |
| `DREAD_LumenStation` | Lumen Station | Relay plateau | 15 m | 0.34 | A small island of working order inside a listening landscape |
| `DREAD_CormorantTower` | Cormorant Tower | Coastal cliff approach | 22 m | 0.62 | Salt wind, a long drop and the sense of being heard |
| `DREAD_Throat` | The Throat | Stream crossing below the bridge | 11 m | 0.48 | Water disappears into stone; the acoustic centre of the island |

`Cinder Ridge` is **not** placed in this slice. The Story Bible places it on the
central-north spine; the eastern rise in this southern scene is the Meridian
Annex plateau. The earlier working name “Cider Ridge” was a typo and has been
removed.

## 4. Local dread behaviour

Each zone has a `HorrorAtmosphereZone` component, a trigger-less distance test
and a local URP `Volume`. The Volume also carries a trigger `SphereCollider`
matching the zone radius: URP skips a non-global Volume that has no collider, so
the collider is what makes the local grade actually apply.

- **Entry:** weight moves toward `dread` over `blendSeconds` (1.6 s default).
- **Inside:** the local volume weight follows the zone weight; the volume applies
  vignette, colour adjustments, film grain and chromatic aberration.
- **Global dread:** `IslandTimeOfDay.GlobalDread` is the maximum active zone
  weight. It raises fog density by up to 0.00055 and tints foliage through
  `_LS_Dread`.
- **Exit:** weight returns to zero; the local volume clears and the fog relaxes.
- **No time change:** a zone never changes the hour or permanently darkens the
  island.

## 5. Weather and ambience

`IslandWeather` provides base wind, gusting, wetness and storm state. Storm
pushes `_LS_WindMultiplier`, `_LS_Wetness`, `_LS_Storm` and rain particles. The
rain system is a particle effect, not a fluid simulation.

`AmbienceDirector` mixes:

- day jungle bed,
- night jungle bed,
- coastal wind,
- stream loop,
- frog chorus,
- insect swarm,
- low dread layer.

All 18 Phase 5 audio clips are original synthesised sound design, not field
recordings. The register records duration, channels, sample rate, loop flag and
SHA-256.

## 6. What is intentionally not implemented

- No scripted jump scares or horror set pieces.
- No stalker or predator AI that hunts the player.
- No hallucination, sanity or fear meter.
- No narrative triggers, dialogue or quest events.
- No dynamic music system beyond the ambience beds.
- No full-island re-siting of the canon regions.

These are future-phase systems. They are listed in
`PHASE_5_FUTURE_SYSTEMS_REGISTER.md` and are not claimed as complete.

## 7. Verification

- `PHASE_5_VALIDATION_REPORT.txt` checks the five zones, canon names, local
  volumes, profile components, entry weight, global dread and exit fade.
- `Phase5IslandPlayModeTests.HorrorZoneRaisesAndClearsDread` drives the same
  behaviour with the real scene loaded.
- `Documentation/04_Audit/Evidence/Phase5/scene/04_horror_throat.png` is an
  editor composition capture of the Throat; it is not a gameplay or performance
  capture.
- `11_night_forest.png` and `12_night_coast.png` show the readable night floor.
