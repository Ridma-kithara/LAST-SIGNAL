# D24 — Wildlife Register and Behaviour Report (v1.0)

**Record date:** 8 December 2026
**Project:** LAST SIGNAL — RK VANTAGE GAMES / NEXUS FORGE
**Determination:** **FOUR SPECIES (FERAL GOAT, ISLAND GULL, SHIP RAT, REEF EEL) RUN SPECIES-SPECIFIC STATE MACHINES ON REAL TERRAIN AND WATER IN THE SHIPPED macOS PLAYER. 51 ANIMALS ARE PLACED WITH ZERO BAD PLACEMENTS; GULL FLIGHT AND CROSS-SPECIES STATE TRANSITIONS WERE OBSERVED IN THE BUILT PLAYER. THE D24 WORK IS BEHAVIOUR AND PLACEMENT ON THE EXISTING D23 PROCEDURAL RIGS, NOT NEW HERO ANIMAL MODELS.**

---

## A. Population and distribution

| Species | Asset | Count in built player | Habitat |
|---|---|---:|---|
| Feral goat | `ANI_FeralGoat_A` | 12 | Greenroof jungle, Silverfall dam, the Hollows, Cinder Ridge |
| Island gull | `ANI_Gull_A` | 15 | Wreck coast, Tideline camp, Meridian annex, Wreck Harbor, Cormorant Tower |
| Ship rat | `ANI_ShipRat_A` | 21 | Wreck coast, Tideline camp, Greenroof, Meridian annex, Wreck Harbor, the Hollows, Lumen Station |
| Reef eel | `ANI_ReefEel_A` | 3 | Wreck Harbor shallows only |
| **Total** | | **51** | |

Counts are read from the built player by `-verifyD24` and recorded in
`Evidence/D24/D24_BUILT_PLAYER_VERIFICATION.json` (`goat 12, gull 15, rat 21, eel 3`).
Species-to-site mapping is authored in `D23CampaignWorld`.

## B. Placement rules

`D23CampaignWorld.FindHabitat` samples up to 24 candidate points around each story
site:

- Land animals must sit on terrain height 0.6–70 m, with a local slope check
  (`|Δh|` over 1.4 m ≤ 1.7) and at least 4.2 m from the site pad, so they neither
  stand inside props nor float on cliff faces.
- Reef eels require terrain height ≤ 0.05 m (water) and are spawned at y = 0.05;
  they never walk on land.
- Spawn points are clamped inside the island radius (≤ 122 m) and fall back to a
  safe offset if no candidate passes.

The built-player verifier recomputes `IslandLayout.Height(x, z)` per animal and
reports land animals within 2.6 m of the height field, eels at or below 0.08 m, and
**0 bad placements**.

## C. Behaviour state machines

Implementation: `UnityProject/Assets/_Project/Scripts/UI/D24Wildlife.cs`.

| Species | States | Triggers and reactions |
|---|---|---|
| Feral goat | Idle, Walk, Graze, Look, Flee | Weighted idle choice (graze 34%, look 28%, walk 24%, idle 14%); walks at 0.55 m/s inside its home radius; flees at 3.1 m/s when the player is within 8.5 m, then recovers to Idle after 2.4 s |
| Island gull | PerchIdle, Idle, Look, Call, Fly | Perches and looks on the ground; occasional Call; takes off when the player is within 6.5 m or its perch timer expires; climbs to 4.5–10 m above the height field and circles at 5.2 m/s; lands and settles when the flight timer expires |
| Ship rat | Idle, Walk, Run, Sniff, Flee | Short darts (run 2.6 m/s, walk 0.7 m/s) with sniff/idle pauses of 0.6–2.8 s; freezes/hides and flees at 3.6 m/s when the player is within 4.2 m, resuming after 1.8 s |
| Reef eel | Idle, Swim, Look, Flee | Swims with dive/emerge depth cycles and a hidden phase; flees when threatened; `ApplyGround` is never used for eels, so they cannot beach themselves |

Each animal uses a deterministic seed derived from its home point and spawn
position, so behaviour is varied but reproducible. The existing D23 animation
controllers expose the clip names used by `CrossFade` (`Graze`, `Look`, `Fly`,
`Sniff`, `Flee`, `Swim`, …); missing states degrade to Idle rather than throwing.

## D. Performance work

Profiling on the shipped player showed that a per-animal `FindAnyObjectByType`
scan was a real cost. D24 now:

- shares one player lookup and one camera lookup across all 51 animals, rescanning
  at most once per second;
- throttles state-machine ticks by camera distance: full rate under 40 m, 10 Hz
  at 40–90 m, 2 Hz beyond 90 m, while accumulating real time so behaviour timing
  is unchanged;
- sets `AnimatorCullingMode.CullUpdateTransforms` on every animal.

Bisect runs (`-perfTrim wildlife`, `cast`, `ui`, `terrain`, `visuals`, `campaign`)
show the scene's frame time is dominated by baseline engine/rendering work rather
than wildlife; see `D24_PERFORMANCE_AND_HARDWARE_REPORT_v1.0.md`.

## E. Verification

`-verifyD24` asserts:

1. At least 45 of the 51 animals are present (actual 51).
2. All four species are placed (12/15/21/3).
3. Zero animals are inside terrain or water incorrectly.
4. Land animals are grounded within tolerance.
5. State transitions strictly increase over a 10 s observation window.
6. At least one gull reaches the `Fly` state during observation.

Captured evidence: `Evidence/D24/D24_WILDLIFE.png`.

## F. Limitations

- The four creatures use the D23 procedural rigs and clip sets; D24 adds behaviour
  and placement, not new sculpted or scanned animals.
- Only three reef eels ship; they are habitat-limited to Wreck Harbor.
- There is no recorded animal vocalisation; audio remains ambience/creature-cue
  placeholders from the D18 procedural library.
- Individual animals share one rig per species; variation is behavioural, not
  anatomical.
- The gull's landing is a state hand-off with a height snap at the landing point,
  not a full landing animation blend.
