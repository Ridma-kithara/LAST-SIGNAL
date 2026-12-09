# D22 — Animal and Wildlife Coverage Register (v1.0)

**Record date:** 7 December 2026  
**Project:** LAST SIGNAL — RK VANTAGE GAMES / NEXUS FORGE  
**Authority:** Story Bible v1.5 §D.3.7, §D.8, §G.4, §J.3.1; Production Bible §G.4  
**Change from D21:** none. D22 added no animal mesh, controller, profile or cue, and no
wildlife appears in the four ending sequences.  
**Determination:** **2 OF 6 CANONICAL SPECIES EXIST AS PROJECT PROXIES. 4 ARE ABSENT.
0 OF 6 MEET THE §G.4 TRIANGLE, LOD, ANIMATION AND CUE BUDGET. SIX NON-CANONICAL REGIONAL
SPECIES ARE PRESENT AS PROXIES AND ARE NOT COUNTED AS COVERAGE.**

---

## 1. Status vocabulary

| Status | Meaning |
|---|---|
| `VERIFIED_COMPLETE` | Final mesh at budget, 3/2 LODs, full animation set, behaviour, audio cues and harvest/hazard path verified in the built player. |
| `PARTIALLY_IMPLEMENTED` | A project proxy with a controller and profile exists; fidelity, animation or gameplay path is incomplete. |
| `NOT_IMPLEMENTED` | No mesh, prefab, controller, profile or cue. |
| `BLOCKED` | Completion depends on an external scan/licence or unavailable production capacity. |

---

## 2. Canonical species (§G.4)

| ID | Species | Canon behaviour | Budget | Required clips | Asset present | Status | Gap |
|---|---|---|---|---|---|---|---|
| WLD-01 | **Feral goat** | Skittish; flees; can be cornered for food | 8,000 tris / 3 LODs | Idle, graze, walk, run, die | None | `NOT_IMPLEMENTED` | No mesh, controller, profile, audio or cornering interaction. |
| WLD-02 | **Wild boar** | Territorial; medium threat; charges | 12,000 / 3 LODs | Idle, root, walk, charge, die | `ANI_WildBoar_A` + profile + controller | `PARTIALLY_IMPLEMENTED` | Project procedural proxy; no authored root/charge clips; death not guaranteed; no final fidelity. |
| WLD-03 | **Reef eel** | Predatory; night-water bite | 4,000 / 2 LODs | Swim, strike | None | `NOT_IMPLEMENTED` | No water behaviour or night hazard. |
| WLD-04 | **Rat swarm** | Scavenger; food theft; noise cue | 2,000 / 2 LODs | Idle, scurry | None | `NOT_IMPLEMENTED` | No swarm, theft or cue. |
| WLD-05 | **Gull flock** | Ambient; rises when disturbed; reveals position | 1,500 / 2 LODs | Glide, flap, land, take off | None | `NOT_IMPLEMENTED` | No flock. The grey hornbill proxy is a different species and is not a substitute. |
| WLD-06 | **Land crab** | Ambient; flees; edible | 1,200 / 2 LODs | Idle, scuttle | `ANI_LandCrab_A` + profile + controller | `PARTIALLY_IMPLEMENTED` | Project proxy; harvest not verified in the Act I slice; no final fidelity. |

### 2.1 Canonical coverage

| Measure | Value |
|---|---:|
| Canonical species | 6 |
| Proxy with model + controller + profile | 2 |
| Missing entirely | 4 |
| Fully matching §G.4 | 0 |
| Species with a verified harvest or hazard path | 1 partial (boar observation/harvest hooks; crab unverified) |

---

## 3. Installed non-canonical species

| Asset | Display name | Canon status | Status | Note |
|---|---|---|---|---|
| `ANI_AxisDeer_A` | Chital | Not in §G.4 | `PARTIALLY_IMPLEMENTED` | Regional flavour; proxy. |
| `ANI_BirdwingButterfly_A` | Sri Lanka birdwing | Not in §G.4 | `PARTIALLY_IMPLEMENTED` | Ambient insect; proxy. |
| `ANI_GreyHornbill_A` | Grey hornbill | Not in §G.4 | `PARTIALLY_IMPLEMENTED` | Ambient bird; not a gull. |
| `ANI_Junglefowl_A` | Junglefowl | Not in §G.4 | `PARTIALLY_IMPLEMENTED` | Ambient ground bird; proxy. |
| `ANI_MonitorLizard_A` | Water monitor | Not in §G.4 | `PARTIALLY_IMPLEMENTED` | Regional reptile; proxy. |
| `ANI_ToqueMacaque_A` | Toque macaque | Not in §G.4 | `PARTIALLY_IMPLEMENTED` | Regional primate; proxy. |

All eight installed animals share `WildlifeAgent`, an animator controller and a
`SpeciesProfile`. That proves one simulation, not final art.

---

## 4. Behaviour and cue coverage

| Requirement | Source | Status | Evidence / gap |
|---|---|---|---|
| Utility behaviour (safety, food, rest, territory) | §D.8.1 | `PARTIALLY_IMPLEMENTED` | Shared state machine covers the states; only the boar has a strong defend value. |
| Wildlife stays out of mission interiors | §D.8.2 | `PARTIALLY_IMPLEMENTED` | Spawn bounds exist; no explicit interior-exclusion test. |
| Killing yields food and makes noise | §D.8.2 | `PARTIALLY_IMPLEMENTED` | Observation/harvest messaging exists; not every species has a verified path. |
| Respawn between acts, not within a mission | §D.8.2 | `NOT_IMPLEMENTED` | No act-boundary respawn rule. |
| Birds rise and reveal position | §D.8.2 | `NOT_IMPLEMENTED` | No gull flock. |
| Early-warning cues (gull, boar, goat, rat, eel, insects) | §J.3.1 | `PARTIALLY_IMPLEMENTED` | Only the boar has call/flee hooks. |
| Night-water eel hazard | §D.3.7 | `NOT_IMPLEMENTED` | No eel. |
| Rat food theft | §D.3.7 | `NOT_IMPLEMENTED` | No rat swarm. |

---

## 5. D22 ending use of wildlife

The four endings use no animals. C11's "resident looks at the sky" beat does not spawn
a gull flock, because no gull flock exists. No proxy is added to an ending to imply
wildlife that the canon does not place there.

---

## 6. Determination

**PARTIALLY IMPLEMENTED.** Canonical wildlife remains two project proxies and four
absent species. No species meets the §G.4 budget. D22 did not regress or pretend
otherwise, and no ending disguises the absence.
