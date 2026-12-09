# D21 — Wildlife and Animal Register (v1.0)

**Record date:** 7 December 2026  
**Project:** LAST SIGNAL — RK VANTAGE GAMES / NEXUS FORGE  
**Engine:** Unity 6 URP 6000.6.7f1 / URP 17.6.0  
**Authority:** `Documentation/Final/LAST_SIGNAL_Part_2_Production_Bible.pdf` / `.docx`, §G.4 (wildlife budget), §J.3 (cues) and §D.3.7/§D.8 (temperament and behaviour); story use in Story Bible §H  
**Scope:** the six canonical species plus every extra species currently installed  
**Determination:** **2 OF 6 CANONICAL SPECIES EXIST (WILD BOAR, LAND CRAB); 4 CANONICAL SPECIES ARE ABSENT (FERAL GOAT, REEF EEL, RAT SWARM, GULL FLOCK); 6 NON-CANONICAL REGIONAL SPECIES EXIST AS PROJECT-AUTHORED PROXIES; ALL EXISTING ANIMALS ARE STYLISED, NOT AAA**

---

## 1. Method

The canonical list is taken from the Production Bible's wildlife budget (§G.4) and
the behaviour table (§D.3.7), cross-checked against the Story Bible's M1–M12 use.
The project inventory was read from `Assets/_Project/Art/Phase5/Models/Wildlife`,
`Assets/_Project/Prefabs/Props/Phase5/ANI_*.prefab` and
`Assets/_Project/Data/Species/SPEC_*.asset`.

Triangle and LOD targets in the table are **canonical budgets**, not measurements of
the current meshes. D21 did not re-measure triangle counts; the audited fact is the
asset's existence, controller and behaviour profile. No budget is presented as met.

---

## 2. Canonical species

| ID | Canonical species | Canonical role / behaviour (§D.3.7, §G.4) | Triangle / LOD budget | Animation set required | Implemented asset | Behaviour profile | Status | Gap |
|---|---|---|---|---|---|---|---|---|
| WLD-01 | **Feral goat** | Skittish; flees; can be cornered for food | 8,000 / 3 LODs | Idle, graze, walk, run, die | None | None | `NOT_IMPLEMENTED` | No mesh, prefab, controller, profile or audio. |
| WLD-02 | **Wild boar** | Territorial; medium threat; charges if approached | 12,000 / 3 LODs | Idle, root, walk, charge, die | `ANI_WildBoar_A.fbx` / `.prefab`; `SPEC_WildBoar_A.asset`; `ANI_WildBoar_A.controller` | `WildlifeAgent` state machine: idle, wander, graze, look, call, warn, flee, defend, sleep, fly, rest, dead; aggression 0.62, defend radius 2.6 m, group 3–8 | `PARTIALLY_IMPLEMENTED` | Project-authored procedural proxy, not a scan or AAA mesh. No separate authored `root` or `charge` clip; defend uses the shared state machine. No death animation guarantee. |
| WLD-03 | **Reef eel** | Predatory; low threat; bites in water at night | 4,000 / 2 LODs | Swim, strike | None | None | `NOT_IMPLEMENTED` | No mesh, water behaviour, strike animation or night-water hazard. |
| WLD-04 | **Rat swarm** | Scavenger; steals food if left; noise cue | 2,000 / 2 LODs | Idle, scurry | None | None | `NOT_IMPLEMENTED` | No mesh, swarm behaviour, food-theft interaction or audio cue. |
| WLD-05 | **Gull flock** | Ambient; rises when disturbed; reveals position | 1,500 / 2 LODs | Glide, flap, land, take off | None | None | `NOT_IMPLEMENTED` | No mesh, flock behaviour, take-off/land animation or call cue. (The installed `ANI_GreyHornbill_A` is a different species and is not a gull substitute.) |
| WLD-06 | **Land crab** | Ambient; flees; edible | 1,200 / 2 LODs | Idle, scuttle | `ANI_LandCrab_A.fbx` / `.prefab`; `SPEC_LandCrab_A.asset`; `ANI_LandCrab_A.controller` | `WildlifeAgent`: flee/safety, forage, rest; coast affinity; procedural scuttle controller | `PARTIALLY_IMPLEMENTED` | Project-authored proxy; no harvest interaction verified in the Act I slice; no final AAA fidelity. |

### 2.1 Canonical coverage

| Measure | Value |
|---|---:|
| Canonical species | 6 |
| Present with model + controller + profile | 2 |
| Present but incomplete fidelity/behaviour | 2 |
| Absent | 4 |
| Canonical species fully matching §G.4 budget, animation and cue set | 0 |

---

## 3. Installed non-canonical species

These exist in the project but are **not** in the §G.4 canonical wildlife budget. They
are recorded so that the register is exhaustive; they are not counted as canonical
coverage and must not be used to imply that WLD-01/03/04/05 are complete.

| Asset | Display name | Role in project | Canon status | Status | Note |
|---|---|---|---|---|---|
| `ANI_AxisDeer_A` | Chital; spotted deer | Regional forest fauna | Not in §G.4 | `PARTIALLY_IMPLEMENTED` | Project-authored proxy; regional flavour only. |
| `ANI_BirdwingButterfly_A` | Sri Lanka birdwing | Ambient insect | Not in §G.4 | `PARTIALLY_IMPLEMENTED` | Proxy; no canonical requirement. |
| `ANI_GreyHornbill_A` | Sri Lanka grey hornbill | Ambient bird | Not in §G.4 | `PARTIALLY_IMPLEMENTED` | Proxy; not a gull substitute. |
| `ANI_Junglefowl_A` | Sri Lanka junglefowl | Ambient ground bird | Not in §G.4 | `PARTIALLY_IMPLEMENTED` | Proxy; no canonical requirement. |
| `ANI_MonitorLizard_A` | Water monitor; kabaragoya | Regional reptile | Not in §G.4 | `PARTIALLY_IMPLEMENTED` | Proxy; no canonical requirement. |
| `ANI_ToqueMacaque_A` | Toque macaque; rilewa | Regional primate | Not in §G.4 | `PARTIALLY_IMPLEMENTED` | Proxy; no canonical requirement. |

All eight installed species carry a `WildlifeAgent`, an animator controller and a
`SpeciesProfile`. That proves a shared simulation, not final art. The profiles'
provenance strings state that the meshes are original procedural interpretations, not
scans.

---

## 4. Behaviour and cue coverage

| Requirement | Source | Status | Evidence |
|---|---|---|---|
| Wildlife uses a simplified utility model (safety, food, rest, territory) | §D.8.1 | `PARTIALLY_IMPLEMENTED` | `WildlifeAgent` state machine covers safety/food/rest/territory-style states; boar is the only species with a strong defend value. |
| Wildlife never enters mission-critical interiors | §D.8.2 | `PARTIALLY_IMPLEMENTED` | Spawn manager bounds animals to terrain and Act I regions; no explicit interior exclusion test was found. |
| Killing yields food and makes noise | §D.8.2 | `PARTIALLY_IMPLEMENTED` | `WildlifePlayerLink` handles observation/harvest messaging; not every species has a verified harvest path. |
| Wildlife respawns between acts, not within a mission | §D.8.2 | `NOT_IMPLEMENTED` | No act-boundary respawn rule was found. |
| Birds rise when disturbed and reveal position | §D.8.2 | `NOT_IMPLEMENTED` | No gull flock; the hornbill proxy does not implement a flock reveal. |
| Reliable early-warning cues (gull, boar, goat, rat, eel, insects) | §J.3.1 | `PARTIALLY_IMPLEMENTED` | Boar has call/flee audio hooks and a `SpeciesProfile`; the other canonical cues are absent. |
| Water hazard at night (eel) | §D.3.7 | `NOT_IMPLEMENTED` | No eel, no night-water bite. |
| Food theft (rat swarm) | §D.3.7 | `NOT_IMPLEMENTED` | No rat swarm or theft interaction. |

---

## 5. Asset and licence position

Every installed animal is project-authored or an original procedural interpretation;
no paid, NonCommercial or unverified wildlife asset was added in D21. That keeps the
licence position clean and also explains the fidelity gap: there is no scanned or
commissioned AAA animal library in the project. The four missing canonical species
must be sourced or commissioned under an approved commercial licence, with the same
evidence standard as the official GAMORA set.

---

## 6. Determination

**PARTIALLY IMPLEMENTED.** The project has a working shared animal simulation and two
canonical species (boar, land crab), plus six regional extras. It does not have four
canonical species, does not meet the canonical animation sets, and does not meet the
realistic AAA fidelity target. The register records the omission rather than
substituting an unrelated animal.
