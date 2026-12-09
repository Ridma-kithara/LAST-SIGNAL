# LAST SIGNAL

## PRODUCTION AND IMPLEMENTATION BIBLE — PART 2

### UNITY 6 URP PRODUCTION, SYSTEMS, CONTENT PIPELINE AND DELIVERY

**Version 1.4**

---

**Competition:** GAMORA 2026 Gaming Buildathon & Interactive Expo
**Competition team:** NEXUS FORGE
**Studio brand:** RK VANTAGE GAMES
**Engine target:** Unity 6 URP
**Platforms:** Windows PC and macOS
**Genre:** Single-player survival adventure
**Visual direction:** Realistic, performance-balanced
**Camera:** Hybrid third-person / first-person

---

> **BUILD THE ISLAND. THEN LET IT SPEAK.**

---

**Document status:** Authoritative production and implementation source, subordinate to Part 1 where narrative canon is concerned. v1.4 supersedes v1.3 only for the §A.6.2 asset-constraint correction recorded in CH-005; all other text is carried from v1.3.
**Classification:** Internal production document.
**Prepared:** 29 November 2026.
**Revised:** 4 December 2026 (v1.4).

---

*This document describes how LAST SIGNAL is built, not what happens in it. Where it conflicts with Part 1 on story, character, mission content or ending logic, Part 1 wins. Where it conflicts with Part 1 on implementation detail, this document wins, because it is the one the build follows.*

*No frame rate, load time, memory figure or build size in this document is a measurement. Every such number is a target, a budget or an estimate, and is labelled as one.*

---

## How to read this document

Part 2 is organised so that each section can be handed to one discipline and used without reading the whole volume.

| Reader | Start at | Then |
|---|---|---|
| Producer | §A, §Q | §P, §S |
| Design lead | §B, §E | §R, §S |
| Gameplay engineer | §C, §D, §L | §B, §O |
| Level designer | §F, §E | §G, §M |
| Artist / technical artist | §G, §F, §M | §N, §H |
| Audio lead | §J, §K | §G, §L |
| UI/UX designer | §I, §C | §B, §O |
| QA lead | §O, §E | §P, §S |
| Judge / reviewer | §A, §R | §E, §N |

Every section states its inputs, its outputs and its acceptance criteria. A section without acceptance criteria is not finished.

---

## Provenance and honesty rules

Part 2 inherits Part 1's provenance labels and adds two production labels:

| Label | Meaning |
|---|---|
| `[RECOVERED ORIGINAL]` | Concept asserted by the reconstructed source |
| `[NEW DEVELOPMENT]` | Added by NEXUS FORGE |
| `[RECONSTRUCTED RULE]` | Rule inferred to make recovered concepts consistent |
| `[FICTIONAL TECH]` | Invented engineering presented as fiction |
| `[HUMAN DECISION — APPROVED]` | Owner decision |
| `[TARGET]` | A budget or goal, not a measurement |
| `[ESTIMATE]` | A planning figure, not a measurement |

The build does not exist at the time of writing. No section may imply otherwise.

---

*End of front matter*
# LAST SIGNAL — PART 2

## TABLE OF CONTENTS

| Section | Title | Primary reader | Page-weight |
|---|---|---|---|
| §A | Production Overview | Producer, all leads | Medium |
| §B | Game Design | Design lead, gameplay engineers | Heavy |
| §C | Player Character | Gameplay engineer, animator | Heavy |
| §D | Enemy and AI | Gameplay engineer, level designer | Heavy |
| §E | Mission Implementation Matrix M1–M30 | Design, engineering, QA | Very heavy |
| §F | Environment Production | Environment artist, level designer | Heavy |
| §G | Asset Bible | Art, technical art, audio | Heavy |
| §H | Official GAMORA Asset Integration | Technical art, design | Medium |
| §I | UI and UX | UI designer, engineer | Heavy |
| §J | Audio | Audio lead, engineer | Medium |
| §K | Cinematics | Narrative lead, animator | Medium |
| §L | Unity 6 URP Architecture | Engineering | Very heavy |
| §M | Blender Pipeline | Art, technical art | Heavy |
| §N | Performance | Technical art, engineering | Medium |
| §O | Testing | QA lead, all | Heavy |
| §P | Build and Release | Producer, engineering | Medium |
| §Q | Production Schedule | Producer | Medium |
| §R | Competition Vertical Slice | Producer, creative director | Medium |
| §S | Implementation Registers | All | Heavy |
| App. A | Priority definitions | All | Light |
| App. B | Naming conventions | All | Light |
| App. C | ScriptableObject schemas | Engineering | Medium |
| App. D | Save schema | Engineering | Medium |
| App. E | Input map | Engineering, UI | Medium |
| App. F | Performance budget tables | Technical art | Medium |
| App. G | Risk register | Producer | Medium |
| App. H | Glossary | All | Light |

---

## Section dependency map

Part 2 is not a linear read. The dependencies below show which sections must be stable before others can be finished. An arrow means "informs".

```
§A Production overview
 ├─► §Q Schedule
 ├─► §R Vertical slice
 └─► §S Registers

§B Game design
 ├─► §C Player
 ├─► §D AI
 ├─► §E Missions
 ├─► §I UI
 └─► §O Testing

§E Missions
 ├─► §F Environment
 ├─► §G Assets
 ├─► §H Official assets
 ├─► §K Cinematics
 └─► §S Registers

§L Architecture
 ├─► §M Blender pipeline
 ├─► §N Performance
 ├─► §O Testing
 └─► §P Build
```

**Rule.** No section may be marked complete while a section it depends on is still changing in a way that alters its inputs. The registers in §S are the only place where this rule is enforced mechanically.

---

## How the sections were sized

Part 2 is larger than Part 1 because it carries the mission matrix and the implementation registers, both of which are per-item rather than per-topic. The page-weight column is a planning estimate, not a page count: Light means a section a reader can hold in their head, Heavy means a section that is consulted rather than read.

---

*End of table of contents*
# §A. PRODUCTION OVERVIEW

## A.1 Purpose and authority

This section states what the production is, who builds it, what it must achieve, what it must not attempt, and how its completion is judged. It is the contract between the design documented in Part 1 and the build described in the rest of Part 2.

**Authority order.**

1. GAMORA 2026 competition rules, where they exist and are known.
2. Part 1 for narrative canon.
3. This document for implementation.
4. Individual section acceptance criteria for day-to-day decisions.
5. Informal discussion, last.

Where two of these conflict, the higher one wins and the lower one is corrected. A conflict is never resolved by editing silently.

**Status of this document.** Written before the build exists. It describes intended production, not completed production. Every figure that could be mistaken for a measurement is labelled `[TARGET]`, `[ESTIMATE]` or `[UNVERIFIED]`.

---

## A.2 Scope

### A.2.1 In scope

| Area | Scope |
|---|---|
| Game | Single-player survival adventure, complete campaign of 30 missions plus D12 |
| Engine | Unity 6 with the Universal Render Pipeline |
| Platforms | Windows PC and macOS, 64-bit, standalone builds |
| 3D pipeline | Blender for modelling, rigging and animation; FBX into Unity |
| Narrative | Full story bible already written (Part 1); dialogue, barks and recordings |
| Environment | Ten playable regions, 70.3 km² of playable terrain inside a 214 km² island |
| Systems | Survival needs, stamina, carry, injury, inventory, evidence, crafting, tools, component custody, stealth, combat, weather, save, difficulty, accessibility |
| Signal systems | Four frame layouts, energy model, Quiet Limit, Counterweight, Ledger Core, PSN protocol |
| Audio | Ambience, weather, wildlife, footsteps, combat, radio, voice, music |
| UI | Menus, HUD, inventory, map, objectives, prompts, radio, dialogue, pause, save |
| Cinematics | Opening, act transitions, reunion, final transmission, four endings |
| Official assets | Four GAMORA-mandated Fab assets, integrated as mechanics |
| Deliverables | Two documentation volumes, audit reports, asset reports, DOCX and PDF sets |

### A.2.2 Out of scope

| Excluded | Why |
|---|---|
| Multiplayer, co-op, PvP | Requirement 1 specifies single-player; scope |
| Live services, seasons, battle pass | No online requirement; no monetisation |
| Mobile and console builds | Platform target is Windows and macOS |
| Level editor or mod tools | Not required; would consume the schedule |
| Procedural world generation | The island is authored; procedural terrain would break mission geography |
| Real radio engineering | The technology is `[FICTIONAL TECH]` and must not be presented as buildable |
| Photoreal cinematics | Realistic but performance-balanced; in-engine only |
| Full voice cast for all barks | Eight-performer vertical slice; full cast is a stretch goal |
| Localisation beyond English | Structure supports it; content does not include it |
| Online leaderboards, telemetry | Requirement 1 and privacy by design |

### A.2.3 Scope boundaries that are easy to violate

Three temptations are named here so that they can be refused in review.

1. **Adding a fifth frame.** Four layouts are canon. A fifth would break the 64-symbol accounting and the ending gates.
2. **Adding a second island.** The 214 km² island with 70.3 km² playable is the setting. A second map would double environment cost for no narrative gain.
3. **Adding a currency.** The economy is barter and favour. A coin would turn a survival story into a shop.

Any proposal that crosses one of these boundaries goes to change control (§A.10), not to a sprint.

---

## A.3 Goals

Goals are written so that each can be judged without measuring frame rate.

| # | Goal | Success looks like | Judged by |
|---|---|---|---|
| G1 | Tell a complete, coherent survival story | A player can describe the plot, the antagonist's motive and the ending they reached | Narrative review, playtest observation |
| G2 | Make the signal the game | Every act advances the player's understanding of the Array; the final mission is the mechanical payoff | Mission matrix audit |
| G3 | Make carrying matter | Components, weight and custody produce at least one route decision per act | Design review, telemetry-free observation |
| G4 | Make the island legible | A player can navigate by landmark, sound and map without a quest arrow | Playtest wayfinding test |
| G5 | Satisfy all seven GAMORA requirements in design | Traceability matrix has no unmet row | §M of Part 1; §S register |
| G6 | Use all four official assets mechanically | Each asset has a state, a mechanic and a mission consequence | Asset integration audit |
| G7 | Be honest about what is not verified | No document claims a measurement it does not have | Documentation audit |
| G8 | Ship a playable vertical slice | 45–60 minutes of polished content runs start to finish on both platforms | Build test |

### A.3.1 What "complete" means for a documentation-led production

This project is documentation-first. Completion therefore has two meanings that must not be confused.

- **Documentation complete:** every section written, every register populated, every cross-reference resolving, every deliverable generated.
- **Build complete:** a playable executable exists and passes the test plan.

This volume can be documentation complete while the build is not started. It must never describe the second as if it were the first.

---

## A.4 Non-goals

| Non-goal | Explanation |
|---|---|
| Be the scariest game | Horror is a tone, not the genre. Fear serves the island, not the reverse. |
| Be the hardest survival game | Needs are a route constraint, not a punishment. |
| Be a shooter | Combat is available and expensive. It is not the loop. |
| Be a walking simulator | The player acts on systems: power, weight, signal, trust. |
| Be photoreal | Realistic and performance-balanced. Art direction beats pixel count. |
| Be content-infinite | Thirty authored missions with endings beat an endless mode. |
| Be technically novel | Proven Unity patterns, documented, beat experimental architecture. |
| Win on asset count | Four official assets used well beat four hundred used as decoration. |

---

## A.5 Team roles and responsibilities

NEXUS FORGE is a small team wearing several hats. The table defines the hats, not the headcount. One person may hold two roles; every role must have exactly one accountable holder at any time.

| Role | Accountable for | Decides | Escalates |
|---|---|---|---|
| Creative Director | Vision, tone, canon | Story conflicts, cut content, ending tone | Nothing; final creative authority |
| Producer | Schedule, scope, risk, deliverables | Milestone readiness, scope changes | Creative Director |
| Narrative Lead | Part 1 canon, dialogue, cinematics | Character voice, mission text | Creative Director |
| Design Lead | Systems, missions, balance intent | Mechanic rules, mission structure | Creative Director |
| Gameplay Engineer | Player, AI, interaction, save | Implementation approach in gameplay | Producer |
| Systems Engineer | Signal systems, energy model, frame console | Technical rules implementation | Design Lead |
| Technical Artist | Pipeline, shaders, performance, asset integration | Asset budgets, LOD policy | Producer |
| Environment Artist | Terrain, regions, facilities, lighting | Layout within mission brief | Design Lead |
| Animator | Character and creature animation | Animation set and blending | Technical Artist |
| Audio Lead | Music, ambience, VO, mixing | Sound direction, loudness | Creative Director |
| UI/UX Designer | Menus, HUD, accessibility | Interface structure | Design Lead |
| QA Lead | Test plan, regression, build verification | Test coverage, release readiness | Producer |

### A.5.1 Role interaction rules

1. A role may propose changes outside its area; it may not implement them without the accountable role's agreement.
2. The Producer may delay a feature but may not delete canon. Deleting canon is a Creative Director decision.
3. The Design Lead owns mission structure; the Narrative Lead owns mission text. A mission is not ready until both have signed its row in §S.
4. The Technical Artist has veto over any asset that exceeds budget without an approved exception.
5. QA signs release readiness; the Producer signs schedule readiness. Both signatures are required for §P.

### A.5.2 Minimum viable team

If the team is smaller than the role table, the following merges are permitted and no others:

| Merge | Condition |
|---|---|
| Creative Director + Narrative Lead | Only if one person holds the story |
| Design Lead + Systems Engineer | Only if the same person owns both rulesets |
| Technical Artist + Environment Artist | Only if pipeline and terrain share a toolchain |
| Producer + QA Lead | Only if testing is scheduled, not ad hoc |

The Gameplay Engineer role may never merge with QA. A builder cannot be the only verifier of their own build.

---

## A.6 Constraints

| Constraint | Value | Consequence |
|---|---|---|
| Competition | GAMORA 2026 Gaming Buildathon and Interactive Expo | Seven minimum requirements; judging criteria unknown beyond the brief |
| Engine | Unity 6 URP | No HDRP, no Built-in; shaders and lighting follow URP |
| 3D tool | Blender | No Maya, no 3ds Max in the documented pipeline |
| Platforms | Windows PC, macOS | Two build targets; Intel Mac dev machine |
| Dev hardware | MacBook Pro 2019, Intel i9, 64 GB RAM, Radeon Pro 5500M 8 GB | Performance budgets are set against this machine |
| Competition hardware | Windows PC, specification not supplied | Windows build must scale down, not assume |
| Official assets | Four Fab assets, free tier, Epic login required | Acquisition blocked until login; see §H |
| Team | Small, multi-role | Scope must fit hats, not aspirations |
| Time | Relative weeks, no invented calendar | Schedule uses W0–W24 and milestones |
| Documentation | Two volumes plus audit plus delivery set | Writing is production work, not overhead |

### A.6.1 The macOS constraint

The development machine is an Intel MacBook Pro with a Radeon Pro 5500M. This has three consequences that shape the whole production:

1. **Metal first.** URP settings and shaders are validated on Metal before DirectX 12.
2. **Thermal throttling is real.** Long bakes and long play sessions on this chassis throttle. Performance tests are short, repeated and temperature-aware.
3. **The Windows build is the competition build.** It must be tested on real Windows hardware, not only in a virtual machine.

No frame rate is promised anywhere in this document because none has been measured on either target.

### A.6.2 The asset constraint

Three of the four official GAMORA Fab assets — the Wooden Crate, Power Cable
and Bridge — are acquired, verified and imported. Their files, hashes, licences
and Unity import status are recorded in the Phase 1 completion report and the
asset registers. The original Phase 1 report is retained as the anonymous-session
listing/login evidence; it is not the current acquisition record.

The fourth asset, the Military Radio, remains `PAID_NOT_ACQUIRED` and
`NOT_IMPORTED`. Its embedded listing payload contains a USD 0.00 Personal tier
and a USD 10.99 Professional tier, but the storefront presented a paid purchase
flow with no `Free` badge. No cart, checkout, payment method or EULA acceptance
was performed. This is a project status decision, not a claim that Fab offers no
zero-price tier. If the owner later elects to acquire the Personal tier at USD
0.00, that is a new decision and must be recorded as such; it must not be
described as a free Phase 1 acquisition.

The field radio in the project is an original in-house asset. It is labelled as
such and must never be presented as a copy of the Fab Military Radio. The
official radio slot remains open until a licensed file exists, has been hashed
and is confirmed imported.

Production must not proceed on the assumption that an unacquired asset is in the
project. A slot is satisfied only when the file exists, its licence is recorded,
and its import and tests pass.

---

## A.7 Milestone model

Milestones are relative. W0 is the first production week after documentation sign-off. No calendar dates are invented.

| Milestone | Week | Name | Exit condition |
|---|---|---|---|
| M0 | W0 | Documentation baseline | Part 1 and Part 2 signed; registers populated |
| M1 | W2 | Vertical slice skeleton | One region loads; player moves, interacts, saves |
| M2 | W5 | Signal prototype | Frame console, energy model, one frame fires end to end |
| M3 | W8 | Act I playable | M1–M6 playable start to finish with temporary art |
| M4 | W12 | Systems complete | All §B systems implemented and unit tested |
| M5 | W16 | Content complete | All 30 missions and D12 playable; four endings reachable |
| M6 | W19 | Art and audio pass | Environment, characters, VFX and audio at final quality for slice |
| M7 | W21 | Performance and platform | Both builds run; budgets met or exceptions approved |
| M8 | W23 | Release candidate | Test plan passed; known issues listed; submission package built |
| M9 | W24 | Submission | Deliverables uploaded; delivery report signed |

### A.7.1 Milestone rules

- A milestone is not passed because time ran out. It is passed when its exit condition is demonstrated.
- A slipped milestone does not move the others automatically. The Producer re-plans scope.
- Content cut to protect a milestone is recorded in the change log, never deleted from the documents.
- The vertical slice (§R) is protected at every milestone from M3 onward.

### A.7.2 Milestone dependency graph

```
M0 ─► M1 ─► M2 ─► M3 ─► M4 ─► M5 ─► M6 ─► M7 ─► M8 ─► M9
                │                 │
                └──► §R slice ◄───┘
```

The slice is built from M3 onward and hardened at M6. It is not a separate project started at the end.

---

## A.8 Top risks

The full risk register is Appendix G. This table lists the risks that can end the project.

| # | Risk | Likelihood | Impact | Mitigation | Owner |
|---|---|---|---|---|---|
| R1 | Official assets cannot be acquired before submission | High | High | Documented manual acquisition path; fallback custom assets clearly labelled; no fake substitutes | Producer |
| R2 | Scope exceeds small-team capacity | High | High | Vertical slice protected; missions cut in reverse act order; registers enforce priority | Producer |
| R3 | Frame console too complex for players | Medium | High | Physical strip UI, live totals, tutorial in D12, refusal without penalty | Design Lead |
| R4 | Performance below target on Intel Mac | Medium | Medium | URP forward, baked lighting, LOD and streaming budgets, short test loops | Technical Artist |
| R5 | Windows build untested on real hardware | Medium | High | Reserve a Windows test machine or borrow one; VM is not sufficient | Producer |
| R6 | Narrative and implementation drift apart | Medium | High | §E matrix ties every mission to systems; §S register requires dual sign-off | Narrative Lead |
| R7 | Save system corrupts branching state | Low | High | Versioned save schema, migration tests, branch test suite | Systems Engineer |
| R8 | Audio mix masks the Listen mechanic | Medium | Medium | Listen ducking is a first-class mix state, tested with accessibility mode | Audio Lead |
| R9 | Documentation claims outrun the build | Medium | High | Provenance and verification labels; audit in Phase 4; no unlabelled numbers | Creative Director |
| R10 | Licence breach on the Bridge asset | Low | High | Treat as attribution-required until licence file read; credits entry reserved | Producer |

### A.8.1 Risk review cadence

Risks are reviewed at every milestone gate and whenever a new dependency appears. A risk without an owner is not a risk; it is a rumour.

---

## A.9 Definition of done

### A.9.1 For a feature

A feature is done when:

1. Its rules are written in Part 2.
2. Its inputs, outputs and tuning knobs are exposed.
3. Its failure states are implemented and recoverable.
4. It has at least one automated test and one manual test.
5. It appears in §S with a priority and an acceptance criterion.
6. It does not break any Part 1 canon fact.
7. It is documented in the build's known-issues list if incomplete.

### A.9.2 For a mission

A mission is done when:

1. It has a row in §E with all required fields.
2. It has a row in §S with dependencies and acceptance criteria.
3. It is playable from its save point to its exit trigger.
4. Its success and failure paths both work.
5. Its component, trust, alert and evidence consequences persist.
6. Its dialogue and cinematic triggers fire once and only once.
7. It has a test case ID and a passing run.

### A.9.3 For a build

A build is done when:

1. It launches on both platforms from a clean install.
2. It reaches the main menu and starts a new game.
3. It can complete the vertical slice without a blocker.
4. It saves and loads without corrupting state.
5. It lists known issues.
6. It has a version number and a changelog entry.
7. It has been tested by someone other than its builder.

### A.9.4 For a document

A document is done when:

1. Every required section is present and non-empty.
2. No unfinished text remains.
3. Every table is well formed.
4. Every cross-reference resolves.
5. Every number that could be mistaken for a measurement is labelled.
6. It has been read end to end by someone other than its author.

---

## A.10 Change control

### A.10.1 Change classes

| Class | Example | Approval | Record |
|---|---|---|---|
| C0 Editorial | Typo, wording, table alignment | Author | None required |
| C1 Clarification | Ambiguous rule made explicit without changing behaviour | Section owner | Change log |
| C2 Implementation | New script, prefab, scene detail within an approved rule | Role owner | Change log and §S |
| C3 Design | Rule change that alters play | Design Lead plus Creative Director | Change log and Part 1 conflict note |
| C4 Canon | Change to a Part 1 canon fact | Creative Director only | New Part 1 version; audit |
| C5 Scope | Add or remove a mission, system or platform | Producer plus Creative Director | Schedule and registers |

### A.10.2 The canon conflict rule

If implementation needs to contradict Part 1, the implementer raises a conflict note with four fields:

| Field | Content |
|---|---|
| Canon fact | The exact sentence or table row in Part 1 |
| Implementation need | Why the build cannot satisfy it as written |
| Proposed resolution | The smallest change that unblocks the build |
| Consequence | What else changes if the resolution is accepted |

The note goes to the Creative Director. Until it is resolved, the build follows Part 1 and the conflict is listed as a known issue. It is never resolved by quietly editing the story.

### A.10.3 Change log format

| ID | Date | Class | Change | Sections affected | Approved by |
|---|---|---|---|---|---|
| CH-001 | 29 Nov 2026 | C0 | Part 2 v1.0 baseline created | All | Creative Director |
| CH-002 | 29 Nov 2026 | C1 | Part 2 v1.1: Phase 4 audit corrections; asset counts and cross-document references reconciled | §A, §E, §G, §H | Documentation lead |
| CH-003 | 29 Nov 2026 | C1 | Part 2 v1.2: owner approval release. Accessibility scope (P-06) and vertical-slice definition (P-07) specified; Part 1 reference updated to v1.4; no system or mission content changed | §A.6, §A.11, §I.15, §R | Project owner (P-06, P-07); Documentation lead |
| CH-004 | 30 Nov 2026 | C1 | Part 2 v1.3: independent audit correction pass (F-01 to F-07). The verified bonded manifest copy is made equivalent to the original for Full Evidence with no duplicate credit; M20/M22/D12 evidence notes aligned; M30B Noor listed as radio only; vertical-slice timing and performer count corrected; §S.9 change log consolidated under §A.10.3 | §A.10, §B.6, §E M20/M22/M30B, §R, §S | Documentation lead |
| CH-005 | 4 Dec 2026 | C1 | Part 2 v1.4: §A.6.2 corrected to match the verified acquisition state. The Wooden Crate, Power Cable and Bridge are recorded as acquired, verified and imported; the Military Radio remains `PAID_NOT_ACQUIRED` / `NOT_IMPORTED`; the in-project field radio is identified as an original in-house asset; authentication is no longer described as the only blocker. No story, mission, system or budget rule changed. v1.3 remains byte-identical and authoritative for all other text | §A.6.2, §A.10.3 | Project owner; Documentation lead |

Every change after baseline gets a row. The log lives beside the document, not inside a chat.

---

## A.11 Documentation map

| Document | Location | Purpose |
|---|---|---|
| Part 1 Story Bible v1.5 | `02_Story_Bible/` | Narrative canon |
| Part 1 completion audit | `02_Story_Bible/` | Self-audit of Part 1 |
| Part 2 Production Bible v1.2 | `03_Production_Bible/` | This volume |
| Source Recovery Register | `01_Phase1/` | Provenance and conflicts |
| Master Outline | `01_Phase1/` | Structure and canon map |
| Gap Report | `01_Phase1/` | What was missing and how handled |
| Project Plan | `01_Phase1/` | Phases and gates |
| Asset reports | `Assets/` | Acquisition, audit, integration |
| Audit reports | `04_Audit/` | Phase 4 |
| Final DOCX and PDF | `Final/` | Phase 5 |

### A.11.1 Reading order for a new team member

1. Part 1 §B (high concept) and §G (acts).
2. Part 1 §I (systems) and §J (signal rules).
3. Part 2 §A (this section) and §B (game design).
4. Part 2 §E row for the mission they are building.
5. Part 2 §S register rows for their systems.

A new team member who reads only Part 2 will build a coherent game with the wrong story. A new team member who reads only Part 1 will write a coherent story that cannot be built. Both are required.

---

## A.12 Acceptance criteria for §A

| # | Criterion | Test |
|---|---|---|
| A-AC-01 | Scope and non-goals are stated and consistent with Part 1 | Read-through against Part 1 §B and §M |
| A-AC-02 | Every role has one accountable holder | RACI check at M0 |
| A-AC-03 | Milestones have demonstrable exit conditions | Gate review at each milestone |
| A-AC-04 | Top risks have owners and mitigations | Risk review at M0 and each gate |
| A-AC-05 | Definition of done exists for feature, mission, build and document | Audit at M0 |
| A-AC-06 | Change control defines canon protection | Conflict drill before M1 |
| A-AC-07 | No unlabelled measurement appears in the section | Documentation scan |

---

*End of §A*
# §B. GAME DESIGN

## B.0 How this section is organised

Every system in this section uses the same seven-part shape, so that an engineer can implement it and a designer can tune it without reading prose twice.

| Part | Question it answers |
|---|---|
| Purpose | Why does this system exist in this game? |
| Rules | What exactly happens? |
| Inputs | What does the system read? |
| Outputs | What does it write or expose? |
| Tuning knobs | What can be changed without redesign? |
| Failure states | What can go wrong, and is it recoverable? |
| Acceptance criteria | How do we know it works? |

Systems are numbered for cross-reference. A mission in §E cites systems by these numbers.

---

## B.1 The core loop

### B.1.1 Purpose

The core loop must produce four feelings in order: **disorientation**, **competence**, **obligation**, **choice**. The player wakes with nothing, learns the island, becomes responsible for other people, and then has to decide what the signal is for.

### B.1.2 The loop at three scales

| Scale | Loop | Duration |
|---|---|---|
| Moment | Observe, choose a verb, spend stamina or noise, read the result | 5–30 s |
| Mission | Enter, orient, pursue objectives, handle a complication, exit with a consequence | 10–28 min |
| Campaign | Recover a component or piece of evidence, deepen trust or alert, unlock the next region, approach the Tower | 11 in-game days |

### B.1.3 The moment loop in detail

```
OBSERVE  → the player reads terrain, sound, light, patrol, container, cable
DECIDE   → choose a verb: move, listen, carry, repair, hide, fight, talk
SPEND    → stamina, time, noise, resources, warmth, or trust
RESOLVE  → the world answers: route opens, patrol turns, component slips, radio speaks
RECORD   → Tidewatch, inventory, trust, alert, evidence update
```

**Design rule.** Every moment loop must offer at least two verbs that are both viable. If only one verb works, the moment is a cutscene with a controller.

### B.1.4 The obligation loop

The campaign's emotional engine is not survival; it is obligation. Each act adds a person or a promise the player now carries.

| Act | Obligation added |
|---|---|
| I | Stay alive; find out what happened to Noor |
| II | The island's people need the relay and the water |
| III | The Choir's routes and the Annex's dead |
| IV | Kestrel's crew, Hal's ledger, Ostrander's bargain, Noor's survival |
| V | The island itself, and whoever the signal will serve |

**Design rule.** An obligation that cannot be failed is decoration. Every obligation in the table has a failure state and an epilogue line.

### B.1.5 Acceptance criteria

| # | Criterion |
|---|---|
| B1-AC-01 | A new player reaches the first meaningful choice within 90 seconds of gaining control |
| B1-AC-02 | Every mission contains at least one moment with two viable verbs |
| B1-AC-03 | Every act adds one obligation that can be failed |
| B1-AC-04 | No moment loop requires a verb the player has not been taught |

---

## B.2 Exploration and traversal

### B.2.1 Purpose

Exploration is how the player learns the island, and the island is the second antagonist. Traversal must make distance, weather and weight legible without turning walking into a chore.

### B.2.2 Rules

| Rule | Detail |
|---|---|
| No quest arrows | Objectives are described by landmark, direction and sound. The map annotates; it does not point. |
| Knowledge gates | Routes open through understanding (tide tables, pulse schedule, Choir signs) or tools, never through invisible walls. |
| One continuous island | The player can walk from the crash site to the Tower without a loading screen. Streaming hides the seams. |
| Verticality | Cliffs, shafts, funiculars and the Throat give at least three vertical routes between major regions. |
| Landmark triad | Every region has one skyline landmark, one sound landmark and one colour landmark. |
| Return routes | Every region has at least two exits, so a closed route is a detour, not a dead end. |

### B.2.3 Traversal verbs

| Verb | Cost | Gate |
|---|---|---|
| Walk | None | — |
| Sprint | 12 stamina per second | — |
| Crouch | Slower, quieter | — |
| Climb | 8 stamina per second | Hands free |
| Mantle | 15 stamina | Height limit 2.2 m |
| Swim | 6 stamina per second, warmth drain | Not overloaded |
| Wade | Warmth drain | — |
| Funicular | Time | Power or manual crank |
| Rope | None | Rope placed or found |

### B.2.4 Inputs

Terrain slope, surface type, weather, load tier, stamina, injury state, equipped tool, route flags.

### B.2.5 Outputs

Position, noise radius, stamina, warmth, route discovery flags, map annotations, Tidewatch codex entries.

### B.2.6 Tuning knobs

| Knob | Default | Range | Effect |
|---|---|---|---|
| Sprint drain | 12/s | 8–16 | Pace versus tension |
| Climb drain | 8/s | 5–12 | Verticality cost |
| Swim warmth drain | 2/s | 1–4 | Coast difficulty |
| Mantle height | 2.2 m | 1.8–2.6 | Route generosity |
| Landmark density | 3 per region | 2–5 | Wayfinding difficulty |

### B.2.7 Failure states

| Failure | Result | Recovery |
|---|---|---|
| Fall | Injury, possible fracture | Treat, limp to shelter |
| Drown | Respawn at last safe ground, warmth loss | Checkpoint |
| Lost | No penalty; player must reorient | Map and landmarks |
| Route closed by storm | Detour | Alternate exit |

### B.2.8 Acceptance criteria

| # | Criterion |
|---|---|
| B2-AC-01 | A player can reach every region on foot without a loading screen |
| B2-AC-02 | Every region has a skyline, sound and colour landmark |
| B2-AC-03 | Every region has at least two exits |
| B2-AC-04 | No objective requires a quest arrow to find |
| B2-AC-05 | Falling and drowning are recoverable without reloading a save |

---

## B.3 Survival needs

### B.3.1 Purpose

Needs make the island push back. They are a route constraint, not a timer that kills.

### B.3.2 Rules

| Need | Range | Drain | Failure at zero |
|---|---|---|---|
| Hydration | 0–100 | 1 per 3 min, faster in heat | Stamina cap 40%, blurred vision |
| Calories | 0–100 | 1 per 5 min, faster when cold | Stamina cap 30%, slow healing |
| Warmth | 0–100 | 1 per 2 min when wet or exposed | Injury risk, desaturation |
| Rest | 0–100 | 1 per 6 min awake | Stamina cap 50%, slower actions |

**Rule.** No need can kill directly. A need at zero degrades capability and raises risk. Death comes from injury, exposure events or combat, not from a meter emptying.

**Rule.** Needs are visible only below 35%, and only as an icon with a direction to the nearest remedy if the player has discovered one.

### B.3.3 Inputs

Time, weather, wetness, exertion, shelter, food and water consumed, sleep.

### B.3.4 Outputs

Stamina caps, healing rate, screen effects, audio breathing, HUD icons.

### B.3.5 Tuning knobs

| Knob | Default | Range |
|---|---|---|
| Global drain multiplier | 1.0 | 0.6–1.5 by difficulty |
| HUD threshold | 35% | 20–50% |
| Heat drain multiplier | 1.5 | 1.2–2.0 |
| Cold drain multiplier | 1.5 | 1.2–2.0 |
| Sleep recovery | 60 points | 40–80 |

### B.3.6 Failure states

| Failure | Result | Recovery |
|---|---|---|
| Dehydration | Stamina cap, blurred vision | Drink; camp |
| Starvation | Slow healing, stamina cap | Eat; trade |
| Hypothermia risk | Shivering, injury chance | Fire, dry clothes |
| Exhaustion | Forced rest | Shelter |

### B.3.7 Acceptance criteria

| # | Criterion |
|---|---|
| B3-AC-01 | A prepared player never sees a need failure in the vertical slice |
| B3-AC-02 | An unprepared player feels the constraint within one mission |
| B3-AC-03 | No need can directly kill the player |
| B3-AC-04 | Every need has at least two remedies in every act |

---

## B.4 Stamina, carry and weight

### B.4.1 Purpose

Weight is the mechanical form of the theme: you cannot carry the thing that matters and everything else.

### B.4.2 Rules

| Slot | Capacity |
|---|---|
| Hands | One two-handed or two one-handed items |
| Back | One large item |
| Belt | Four quick items |
| Pack | Twelve slots |

| Load tier | Condition | Effect |
|---|---|---|
| Light | Pack under 50% | Normal |
| Loaded | 50–80% | −10% speed, +10% noise |
| Heavy | Over 80% | −25% speed, +25% noise, no sprint |
| Overloaded | Two-handed carry plus heavy pack | No sprint, climb or swim |

**Component rule.** A Relay Chain component occupies both hands or the back, never the pack. This is Noor's Rule made mechanical.

**Cell rule.** A power cell is a two-handed carry. No person carries two cells on foot. Carts carry two each.

### B.4.3 Inputs

Item weights, equipped items, injury, stamina, slope.

### B.4.4 Outputs

Speed multiplier, noise multiplier, available verbs, animation set, drop risk.

### B.4.5 Tuning knobs

| Knob | Default | Range |
|---|---|---|
| Pack slots | 12 | 8–16 |
| Loaded threshold | 50% | 40–60% |
| Heavy threshold | 80% | 70–90% |
| Drop chance on impact | 0% under 30 damage | 0–15% |
| Component damage on drop | 8 | 4–15 |

### B.4.6 Failure states

| Failure | Result | Recovery |
|---|---|---|
| Overloaded on a climb | Climb blocked | Drop or cache an item |
| Component dropped | Damage, noise | Pick up, repair at bench |
| Pack full | Cannot take evidence | Cache, trade, discard non-evidence |

### B.4.7 Acceptance criteria

| # | Criterion |
|---|---|
| B4-AC-01 | A component can never be stored in the pack |
| B4-AC-02 | The overloaded state blocks climb and swim |
| B4-AC-03 | Dropping a component damages it and makes noise |
| B4-AC-04 | Every mission with a component has a route decision caused by weight |

---

## B.5 Injury, medicine and pain

### B.5.1 Purpose

There is no regenerating health bar; there is a body. Injury makes combat and falls consequential without making them fatal by default.

### B.5.2 Rules

| Injury | Effect | Treatment |
|---|---|---|
| Laceration | Bleeding over time | Bandage, antiseptic |
| Fracture | Limb unusable | Splint, painkillers |
| Sprain | Slower, climb blocked | Rest, wrap |
| Burn | Pain, stamina cap | Cool water, dressing |
| Infection | Fever, stamina cap | Antiseptic, antibiotics |
| Illness | Vomiting, dehydration | Rest, charcoal, fluids |
| Exposure | Shivering, stamina cap | Fire, dry clothes |

**Rule.** Treatment is a hold interaction with an animation. A wrong or dirty treatment adds a complication; it never silently fails.

**Rule.** Pain above 50% slows stamina recovery. Above 75%, breathing becomes audible and stealth is harder.

### B.5.3 Inputs

Damage type, damage location, treatment item, cleanliness, time since injury.

### B.5.4 Outputs

Bleed rate, limb state, stamina cap, pain value, audio breathing, movement animation.

### B.5.5 Tuning knobs

| Knob | Default | Range |
|---|---|---|
| Bleed rate | 2 HP per 10 s | 1–4 |
| Pain threshold | 50% | 40–60% |
| Splint time | 8 s | 6–12 |
| Infection delay | 2 in-game hours | 1–4 |
| Painkiller addiction | 6 uses | 4–10 |

### B.5.6 Failure states

| Failure | Result | Recovery |
|---|---|---|
| Untreated bleed | Downed state | Ally revive or checkpoint |
| Fracture on a climb | Fall | Splint, alternate route |
| Infection untreated | Fever, stamina cap | Antibiotics or rest |
| Overdose of painkillers | Blurred vision, nausea | Time |

### B.5.7 Acceptance criteria

| # | Criterion |
|---|---|
| B5-AC-01 | Every injury type has at least one treatment available in its act |
| B5-AC-02 | No injury is instantly fatal |
| B5-AC-03 | Pain affects stealth audibly |
| B5-AC-04 | A dirty bandage produces a complication, not a silent failure |

---

## B.6 Inventory, evidence and search

### B.6.1 Purpose

The pack is small so that the player must choose between survival, tools and proof. Evidence is not loot; it is the currency of the ending.

### B.6.2 Rules

| Category | Behaviour |
|---|---|
| Resources | Stack, consumable, droppable |
| Tools | Persistent, repairable, not droppable in the field |
| Components | Two-handed or back, damage tracked, never in pack |
| Evidence | Named, unique, cannot be sold, dropped or destroyed |
| Keys | Persistent, quest-bound |

**Rule.** Evidence can be concealed. Concealed evidence survives a search; carried evidence does not. This gives the pack a second meaning beyond weight.

### B.6.3 Evidence register

| Evidence | Source | Concealable | Ending relevance |
|---|---|---|---|
| Cargo manifest scan | M20 | Yes | Partial Evidence only; never Full Evidence |
| Cargo manifest original | M20 | No | Full Evidence with Ledger |
| Cargo manifest verified bonded copy | M20.1 / M22 | Yes | Full Evidence with Ledger; same evidence item as the original, no duplicate credit |
| Cargo manifest invalid or partial copy | M20.1 / M22 | Yes | Partial Evidence; never Full Evidence |
| Flight records | M10 | Yes | Maren's route |
| Patient transfer order | M11 | Yes | Noor at Lumen |
| Route order | M14 | Yes | Warden cover-up |
| Gallery Page | M17 | Yes | Choir alliance |
| Ledger scan | M28 | Yes | Full Evidence with manifest |
| Retune Model | M28 | Yes | Forecast |
| Rusk's instrument | M17 | No | Optional corroboration |

### B.6.4 Inputs

Pickup, container state, search check, capture event.

### B.6.5 Outputs

Inventory contents, evidence flags, search result, ending eligibility.

### B.6.6 Tuning knobs

| Knob | Default | Range |
|---|---|---|
| Pack slots | 12 | 8–16 |
| Conceal slots | 2 | 1–3 |
| Search difficulty | Standard | Story–Signal Loss |
| Container noise | 8 m | 4–12 |

### B.6.7 Failure states

| Failure | Result | Recovery |
|---|---|---|
| Pack full at evidence | Cannot take | Cache something, return |
| Searched while carrying | Evidence lost | Recover later or proceed |
| Dropped evidence | Not possible | — |

### B.6.8 Acceptance criteria

| # | Criterion |
|---|---|
| B6-AC-01 | Evidence can never be sold, dropped or destroyed |
| B6-AC-02 | Concealed evidence survives one search |
| B6-AC-03 | Full Evidence requires the Ledger and either the manifest original or a verified bonded copy. The original and a verified copy are one evidence item and never provide duplicate credit. |
| B6-AC-04 | Every evidence item has a source mission and an effect |
| B6-AC-05 | An unverified, incomplete or invalid bonded copy is Partial Evidence only and cannot satisfy the Open Channel gate |

---

## B.7 Crafting and repair

### B.7.1 Purpose

Crafting converts scavenging into capability without a skill tree. Recipes are short, legible and physical.

### B.7.2 Rules

| Station | Location | Outputs |
|---|---|---|
| Field kit | Portable | Bandage, splint, torch, water filter |
| Camp bench | Tideline | Preserved food, clothing, better tools |
| Workshop | Wreck Harbor | Cable splice, metal parts, cell cradle |
| Lab bench | Lumen | Faraday repair, signal tools, calibration |
| Tower bench | Tower | Frame tools, antenna parts, charger repair |

**Rule.** No recipe has more than four ingredients. No recipe is hidden behind a level. A failed repair costs materials, not progress.

### B.7.3 Recipe table

| Recipe | Ingredients | Station | Use |
|---|---|---|---|
| Bandage | Cloth ×2 | Field | Bleeding |
| Splint | Timber ×1, cloth ×1 | Field | Fracture |
| Water filter | Sand, charcoal, cloth, container | Field | Safe water |
| Torch | Timber, cloth, fat | Field | Light |
| Cable splice | Cable end ×2, tape, wire | Workshop | Power repair |
| Cell cradle | Scrap ×2, foam, strap | Workshop | Component transport |
| Faraday repair | Foil, cloth, tape | Lab | Pouch integrity |
| Frame tool | Wire, pliers, solder | Tower | M30 frame assembly |

### B.7.4 Inputs

Recipe selection, materials, station proximity, tool condition.

### B.7.5 Outputs

Item, material consumption, station durability, noise.

### B.7.6 Tuning knobs

| Knob | Default | Range |
|---|---|---|
| Recipe ingredient cap | 4 | 3–5 |
| Repair hold time | 4 s | 2–8 |
| Failed repair material loss | 50% | 25–75% |
| Station durability | 20 uses | 10–30 |

### B.7.7 Failure states

| Failure | Result | Recovery |
|---|---|---|
| Missing ingredient | Recipe unavailable, shown greyed | Gather |
| Failed repair | Materials lost, item unchanged | Retry |
| Station broken | Station disabled | Repair station |

### B.7.8 Acceptance criteria

| # | Criterion |
|---|---|
| B7-AC-01 | Every recipe has four or fewer ingredients |
| B7-AC-02 | Every recipe is available without progression points |
| B7-AC-03 | A failed repair never destroys the item |
| B7-AC-04 | Every station is reachable in its act |

---

## B.8 Puzzles

### B.8.1 Purpose

Puzzles are how the player proves they understand the island's systems. They are physical, observable and solvable without guessing.

### B.8.2 Puzzle families

| Family | Example | Mission | Core verb |
|---|---|---|---|
| Power routing | Dam gate and pressure sequencing | M9 | Interact, observe |
| Resonance | Listening chamber tuning | M16 | Tune, listen |
| Acoustic alignment | Coupling niche pins | M18 | Inspect, adjust |
| Signal decoding | Relay frequency and codebook | M6, M10 | Tune, listen |
| Frame assembly | 64-symbol accounting | M30 | Tune, count |
| Logistics | Component route and weight | M24, M25 | Carry, plan |
| Social | The dinner, the parley | M22, M30 | Talk |

### B.8.3 Puzzle rules

1. Every puzzle has a visible state that changes as the player acts.
2. Every puzzle can be solved by observation; none requires outside knowledge.
3. No puzzle punishes a wrong answer with death; the worst is time, noise or a reset.
4. Every puzzle has an alternate route that costs more time or resources.
5. Every puzzle teaches a rule that later missions reuse.

### B.8.4 Inputs

Puzzle state, player actions, tool use, environmental state.

### B.8.5 Outputs

Solved flag, route opened, resource spent, noise emitted, knowledge entry.

### B.8.6 Tuning knobs

| Knob | Default | Range |
|---|---|---|
| Reset time | 3 s | 1–6 |
| Hint delay | 90 s | 45–180 |
| Wrong-answer noise | 10 m | 0–20 |
| Alternate route cost | +20% time | +10–40% |

### B.8.7 Failure states

| Failure | Result | Recovery |
|---|---|---|
| Wrong sequence | Reset, noise | Retry |
| Tool breaks | Puzzle paused | Repair or alternate |
| Time pressure missed | Route closes | Alternate route |

### B.8.8 Acceptance criteria

| # | Criterion |
|---|---|
| B8-AC-01 | Every puzzle family appears at least once before it is required |
| B8-AC-02 | No puzzle requires a hint to solve |
| B8-AC-03 | No puzzle kills the player on a wrong answer |
| B8-AC-04 | Every puzzle has an alternate route |

---

## B.9 Stealth and detection

### B.9.1 Purpose

Stealth is the default answer to force. It rewards listening, patience and route knowledge.

### B.9.2 Rules

| Sense | Range | Modifiers |
|---|---|---|
| Sight | 25 m cone | Crouch, darkness and foliage halve |
| Hearing | 12 m radius | Run doubles, crouch halves, rain halves, Hard Pulse nullifies |
| Radio | Global | Warden alert level |

| State | Behaviour |
|---|---|
| Unaware | Patrol follows route |
| Suspicious | Stops, looks, investigates |
| Searching | Leaves route, sweeps |
| Alerted | Pursues, calls support |
| Lockdown | Area sealed |

### B.9.3 Noise table

| Action | Radius |
|---|---|
| Walk | 4 m |
| Run | 12 m |
| Crouch walk | 1 m |
| Search crate | 8 m |
| Splice cable | 3 m |
| Field Cutter | 20 m |
| Gunshot | 80 m |
| Component drop | 15 m |
| Choir song | 40 m |

### B.9.4 Inputs

Player stance, speed, surface, light level, cover, noise events, alert level.

### B.9.5 Outputs

Detection state, alert propagation, patrol behaviour, combat entry.

### B.9.6 Tuning knobs

| Knob | Default | Range |
|---|---|---|
| Sight cone | 25 m, 90° | 18–32 m, 70–110° |
| Hearing radius | 12 m | 8–16 |
| Alert decay | 20 s per state | 10–40 |
| Search duration | 30 s | 20–60 |
| Lockdown threshold | 75 alert | 60–90 |

### B.9.7 Failure states

| Failure | Result | Recovery |
|---|---|---|
| Spotted | Combat or chase | Break line of sight, hide |
| Lockdown | Area sealed | Stealth exit or fight |
| Alarm raised | Reinforcements | Wait, alternate route |

### B.9.8 Acceptance criteria

| # | Criterion |
|---|---|
| B9-AC-01 | Every stealth area has a no-combat route |
| B9-AC-02 | Noise is always the cause of detection, never a hidden roll |
| B9-AC-03 | Alert decays when the player breaks contact |
| B9-AC-04 | Rain and Hard Pulse visibly change detection |

---

## B.10 Combat

### B.10.1 Purpose

Combat is available, lethal and expensive. It is a failure of planning or a deliberate cost, never the default.

### B.10.2 Rules

| Property | Value |
|---|---|
| Player health | 100 with localised injuries |
| Warden health | 100 |
| Player melee | 25 damage, silent, stamina cost |
| Player firearm | 60 damage, loud, limited ammo |
| Warden rifle | 35 damage per hit |
| Cover | Reduces hit chance, not damage |
| Downed | 20 s to revive or bleed out |

**Rule.** Incapacitation is slower, quieter and preserves dialogue. Killing raises Warden alert permanently and closes the Standing Watch path.

### B.10.3 Inputs

Weapon, ammo, stance, cover, injury, ally state, enemy state.

### B.10.4 Outputs

Damage, noise, alert, ammo count, injury, ally loss, ending flags.

### B.10.5 Tuning knobs

| Knob | Default | Range |
|---|---|---|
| Player health | 100 | 80–120 |
| Enemy damage | 35 | 25–50 |
| Melee damage | 25 | 15–40 |
| Downed timer | 20 s | 12–30 |
| Ammo per mission | 6–12 | 4–20 |

### B.10.6 Failure states

| Failure | Result | Recovery |
|---|---|---|
| Downed | Revive or bleed out | Checkpoint |
| Ally downed | Can be revived | Loss affects epilogue |
| Ammo empty | Melee or flee | Scavenge |
| Civilian harmed | Trust loss, ending closed | Reload or live with it |

### B.10.7 Acceptance criteria

| # | Criterion |
|---|---|
| B10-AC-01 | Every combat encounter can be avoided |
| B10-AC-02 | Killing has a persistent consequence |
| B10-AC-03 | Non-lethal play is always slower but never impossible |
| B10-AC-04 | No encounter requires a firearm |

---

## B.11 Weather, time and the Hard Pulse

### B.11.1 Purpose

Weather changes routes and sound. The Hard Pulse is the island's signature hazard and the reason the Faraday pouch exists.

### B.11.2 Rules

| Weather | Effect |
|---|---|
| Clear | Baseline |
| Rain | Noise masked, warmth drain up, visibility down |
| Storm | Routes close, lightning hazard, radio interference |
| Fog | Visibility 10 m |
| Hard Pulse | Electronics dead, HUD off, 40 s |

**Hard Pulse schedule.** Four per day after M10. The schedule is learnable and shown by Tidewatch once decoded.

### B.11.3 Inputs

Campaign day, mission, forecast state, player location, pouch state.

### B.11.4 Outputs

Visibility, noise mask, route flags, electronics state, HUD state, radio state.

### B.11.5 Tuning knobs

| Knob | Default | Range |
|---|---|---|
| Pulse duration | 40 s | 30–60 |
| Pulses per day | 4 | 3–5 |
| Rain noise mask | 50% | 30–70% |
| Fog visibility | 10 m | 6–15 |
| Storm route closures | 2 per storm | 1–4 |

### B.11.6 Failure states

| Failure | Result | Recovery |
|---|---|---|
| Caught in pulse without pouch | Tidewatch off | Wait, navigate by landmark |
| Storm route closed | Detour | Alternate exit |
| Lightning strike | Injury, fire risk | Shelter |

### B.11.7 Acceptance criteria

| # | Criterion |
|---|---|
| B11-AC-01 | The pulse schedule is learnable before it is required |
| B11-AC-02 | The Faraday pouch has a visible degradation state |
| B11-AC-03 | Every storm closure has an alternate route |
| B11-AC-04 | Rain audibly changes stealth |

---

## B.12 Mission progression and knowledge gates

### B.12.1 Purpose

Progression is knowledge, tools and trust, not experience points. The player's understanding is the real progression bar.

### B.12.2 Rules

| Axis | Grows through | Unlocks |
|---|---|---|
| Knowledge | Evidence, dialogue, records | Dialogue, routes, endings |
| Tools | Mission rewards | Traversal, repair, protection |
| Trust | Choices and help | Allies, porters, guides |
| Access | Keys, codes, maps | Regions |
| Competence | Player skill | Faster, quieter play |

**Rule.** No gate is a stat check. Every gate is a knowledge gate, a tool gate or a trust gate.

### B.12.3 The knowledge ladder

| Act | Player understands |
|---|---|
| I | The island is not empty; the silence is manufactured |
| II | The Array exists; the pulse is scheduled |
| III | The Throat couples energy; the Choir knows |
| IV | Who profits; who decides; what the Ledger says |
| V | What the signal will cost and who will own it |

### B.12.4 Inputs

Mission completion, evidence flags, trust values, tool possession, dialogue state.

### B.12.5 Outputs

Available missions, dialogue options, route flags, ending eligibility.

### B.12.6 Tuning knobs

| Knob | Default | Range |
|---|---|---|
| Trust thresholds | 25/50/75 | Fixed |
| Evidence required for Full | 2 items | 1–3 |
| Optional missions per act | 0–2 | 0–3 |
| Gate hints | After 2 failures | 1–4 |

### B.12.7 Failure states

| Failure | Result | Recovery |
|---|---|---|
| Missing evidence | Ending path closed | Recover, or accept |
| Low trust | No ally support | Solo route |
| Missed optional | Harder finale | Proceed |

### B.12.8 Acceptance criteria

| # | Criterion |
|---|---|
| B12-AC-01 | No progression requires experience points |
| B12-AC-02 | Every gate has at least two ways to satisfy it |
| B12-AC-03 | A player who misses an optional mission can still finish |
| B12-AC-04 | The knowledge ladder is visible in Tidewatch |

---

## B.13 Save, checkpoint and persistence

### B.13.1 Purpose

The save system is the memory of consequence. It must preserve trust, evidence, component damage and mast state, not just position.

### B.13.2 Rules

| Property | Value |
|---|---|
| Save type | Manual at shelters; autosave at mission start and key beats |
| Checkpoints | Mission start, mid-mission, before major choices |
| Death | Respawn at checkpoint, injuries cleared, resources kept |
| Mission failure | Retry from checkpoint, except M30 Part C |
| Persistence | Containers, component damage, trust, alert, evidence, mast states, custody |

### B.13.3 What is saved

| Category | Examples |
|---|---|
| Player | Position, health, injuries, needs, inventory, equipped |
| World | Container states, doors, routes, mast states, weather seed |
| Story | Mission state, objectives, dialogue flags, evidence |
| Social | Faction trust, ally status, alert level |
| Signal | Bank charge, component damage, custody, frame selection |
| Meta | Difficulty, accessibility, playtime, version |

### B.13.4 Tuning knobs

| Knob | Default | Range |
|---|---|---|
| Autosave slots | 3 rotating | 2–5 |
| Manual slots | 10 | 5–20 |
| Checkpoint density | 1 per 6 min | 4–10 min |
| Save size target | Under 2 MB | 1–4 MB |

### B.13.5 Failure states

| Failure | Result | Recovery |
|---|---|---|
| Corrupt save | Load previous slot | Migration or new game |
| Version mismatch | Migration runs | Fallback slot |
| Disk full | Save fails with message | Free space, retry |

### B.13.6 Acceptance criteria

| # | Criterion |
|---|---|
| B13-AC-01 | Loading a save restores trust, evidence and component damage |
| B13-AC-02 | A death never erases a story choice |
| B13-AC-03 | Save migration is tested across at least two versions |
| B13-AC-04 | No save is written during a cinematic |

---

## B.14 Difficulty

### B.14.1 Purpose

Difficulty changes cost, not content. It never changes the story, the endings or the frame rules.

### B.14.2 Rules

| Mode | Needs drain | Enemy damage | Detection | Resources |
|---|---|---|---|---|
| Story | 0.6× | 0.5× | 0.7× | 1.3× |
| Standard | 1.0× | 1.0× | 1.0× | 1.0× |
| Hard | 1.3× | 1.5× | 1.2× | 0.8× |
| Signal Loss | 1.5× | 2.0× | 1.4× | 0.6× |

**Rule.** Difficulty can be changed at any time outside combat. It never locks an ending.

### B.14.3 Acceptance criteria

| # | Criterion |
|---|---|
| B14-AC-01 | All four endings are reachable on every difficulty |
| B14-AC-02 | Difficulty does not alter frame energy values |
| B14-AC-03 | Difficulty can be changed without restarting |

---

## B.15 Accessibility

### B.15.1 Purpose

Accessibility is a design requirement for a game about signal. The Listen mechanic must work for players who cannot hear it.

### B.15.2 Rules

| Feature | Implementation |
|---|---|
| Subtitles | On by default, size and background adjustable |
| Audio cues | Visual directional indicator |
| Colourblind | Palette shift; signal states use shape and text |
| Motion | Camera shake, sway, FOV scale adjustable |
| Input | Remap, hold-to-toggle, sensitivity |
| Text | Scale, dyslexia-friendly font |
| Difficulty | Independent sliders for needs, combat, detection |
| Photosensitivity | Flash reduction; burst is a static frame, not a strobe |

### B.15.3 Acceptance criteria

| # | Criterion |
|---|---|
| B15-AC-01 | Every audio cue used for navigation has a visual equivalent |
| B15-AC-02 | Every colour-coded state also has a shape or text |
| B15-AC-03 | All inputs are remappable |
| B15-AC-04 | No accessibility setting disables an ending |

---

## B.16 Signal, energy and frame operation

### B.16.1 Purpose

The signal is the game. Everything else — the island, the factions, the custody chain — exists to give the final frame its cost. This system defines how the player gathers energy, assembles a frame, and commits it, so that the ending is an act of engineering rather than a dialogue choice.

The rules are inherited from Part 1 §J and are not re-derived here. This section defines only how those rules behave in the player's hands.

### B.16.2 Rules

| Rule | Behaviour |
|---|---|
| Bank capacity | 130 QU total: 10 QU buffer plus six 20 QU cells |
| Cell state | Each cell holds 0–20 QU and charges only at the Tower bank room |
| Demand, Plain | 110 − 10d QU |
| Demand, Disclosure or Handover | 140 − 10d QU |
| Disabled masts, d | 0–7; each disabled mast reduces demand by 10 QU and reduces coupling |
| Disclosure gate | Disclosure requires d ≥ 1; a fully live Array cannot carry a claim digest |
| Tier forecast | 5–7 live masts Safe, 3–4 Strain, 0–2 Fracture |
| Frame size | 64 symbols, 384 bits, 160 baud, 0.4 s |
| FEC | Plain 18/36, Disclosure 22/88, Disclosure plus Handover 14/56 |
| Refusal | An illegal frame is refused with a stated reason, never silently fired |
| Commit | Arming is reversible until the breaker closes; after that the frame fires |

The player never types a bit. They select a layout, place or omit the oversight block, choose the authority block where the layout allows one, and confirm. The console computes symbols and bits and refuses what does not close at 64 and 384.

### B.16.3 Energy acquisition

| Source | Yield | Constraint |
|---|---|---|
| Tower bank room | Charges cells to 20 QU each | Requires M27 feeds live |
| Cell transport | Six cells at 0–20 QU each arrive with the M25 convoy | A cell lost in transit is not replaced; six exist, none is spare |
| M26 diagnostic | 13 QU drawn through an isolated loop and dummy load | Bank stays at 0 QU; charger off |
| D12 arming | Closes the breaker and starts the charge ramp | The 12-minute window is for commitment, not charging |
| M29 charge | Adds 6 QU/min up to the frame demand | 28 minutes; heat, damage and assault reduce the rate |
| M29 defence | Consumes charge under attack | Every shot competes with the final frame |

The M26 diagnostic is a measurement, not a deposit. It proves the loop works and costs nothing from the bank. This is the rule that lets the player trust the console before the night.

### B.16.4 Inputs

Mast state, cell charge, selected layout, oversight and authority choices, evidence completeness, mode, Counterweight state, mission phase.

### B.16.5 Outputs

Frame validity, symbol and bit totals, demand and headroom, tier forecast, refusal reason, burst event, ending eligibility.

### B.16.6 Tuning knobs

| Knob | Default | Range | Effect |
|---|---|---|---|
| Cell capacity | 20 QU | 15–25 | Changes charge granularity |
| Bank buffer | 10 QU | 5–15 | Changes last-second margin |
| Demand slope | 10 QU per mast | 5–15 | Changes how much disabling helps |
| Disclosure floor | d ≥ 1 | Fixed | Cannot be removed without breaking canon |
| Charge rate | 6 QU/min | 4–8 | Changes M29 pressure |
| Refusal strictness | Hard | Fixed | Illegal frames never fire |

Only the first three knobs are safe to tune. The disclosure floor and refusal strictness are canon and are not tunable.

### B.16.7 Failure states

| Failure | Result | Recovery |
|---|---|---|
| Undercharged bank at commit | Burst fails; power phase restarts | Recover charge from remaining cells or retry the power phase |
| Illegal frame | Console refuses with a reason | Correct the layout; no penalty |
| Wrong layout for mode | Frame fires but resolves to a lesser ending | Accept, or reload a checkpoint |
| All masts live and Disclosure selected | Refused; d ≥ 1 not met | Disable a mast or choose another frame |
| Counterweight missing on Open Channel | Open Channel not offered | Arm Part A, or accept Black Box |
| Cells destroyed in M29 | Reduced headroom | Prioritise defence, accept a lesser ending |

No failure state destroys a save. A refused frame is information, not punishment.

### B.16.8 Acceptance criteria

| # | Criterion |
|---|---|
| B16-AC-01 | The four layouts each compute to exactly 64 symbols and 384 bits |
| B16-AC-02 | Demand equals 110 − 10d or 140 − 10d for every d from 0 to 7 |
| B16-AC-03 | Disclosure is refused when d = 0 |
| B16-AC-04 | The tier forecast matches live-mast count at every value |
| B16-AC-05 | The M26 diagnostic yields 13 QU and leaves the bank at 0 QU |
| B16-AC-06 | Every illegal frame is refused with a specific reason |
| B16-AC-07 | Committing is reversible until the breaker closes and irreversible after |
| B16-AC-08 | No ending can be produced by a frame that failed validation |

---

## B.17 Dialogue, trust and social consequence

### B.17.1 Purpose

Conversation is the game's second control surface. It moves trust, opens routes, closes endings and records promises. It must reward attention without punishing a player who prefers to say nothing.

### B.17.2 Rules

| Rule | Behaviour |
|---|---|
| Choice framing | Choices are verbs or lines, never "good" and "evil" labels |
| Silent option | Every consequential conversation offers a silent or declining option |
| Trust range | 0–100 per character and per faction, independent of each other |
| Trust thresholds | 25, 50, 75; each opens dialogue, routes or support |
| Promises | A promise is recorded when made and checked when its condition resolves |
| Evidence use | Evidence can be shown, concealed or lied about; each has a consequence |
| Timed choices | Used only where the fiction demands urgency, and always telegraphed by audio |
| Interruption | A character can end a conversation the player is losing; the exit is never a soft-lock |

Trust is not a morality meter. A character can trust Rowan more after being told an unwelcome truth than after being flattered.

### B.17.3 Trust effects

| Threshold | Effect |
|---|---|
| Below 25 | Refuses help; may report the player |
| 25–49 | Gives information, not access |
| 50–74 | Gives access, shelter or a porter |
| 75 and above | Takes a risk for the player; appears in an ending variant |

### B.17.4 Inputs

Dialogue graph state, trust values, evidence held, promises made, mission phase, faction alert.

### B.17.5 Outputs

Trust deltas, route flags, promise records, evidence disclosure, ending eligibility, barks.

### B.17.6 Tuning knobs

| Knob | Default | Range |
|---|---|---|
| Trust gain per helpful act | 8 | 4–12 |
| Trust loss per betrayal | 20 | 10–30 |
| Promise weight | 15 | 5–25 |
| Silent-option penalty | 0 | 0–5 |
| Timed-choice window | 6 s | 4–10 |

### B.17.7 Failure states

| Failure | Result | Recovery |
|---|---|---|
| Trust too low for a route | Route closed | Alternate route or later repair |
| Promise broken | Trust loss and an ending variant | Keep the next promise; some damage is permanent |
| Evidence concealed badly | Character notices; trust loss | Admit it later at a higher cost |
| Conversation abandoned | No penalty; state preserved | Return when ready |

### B.17.8 Acceptance criteria

| # | Criterion |
|---|---|
| B17-AC-01 | Every consequential conversation has a silent option |
| B17-AC-02 | No choice is labelled good or evil |
| B17-AC-03 | Trust changes are visible in Tidewatch after the conversation |
| B17-AC-04 | Every promise is checked at least once |
| B17-AC-05 | A broken promise never makes the campaign unfinishable |
| B17-AC-06 | Timed choices are telegraphed by audio before the timer starts |

---

## B.18 Ending resolution

### B.18.1 Purpose

The ending is the only place where every system reports at once. It must be deterministic, explainable and impossible to reach by accident.

### B.18.2 Rules

| Rule | Behaviour |
|---|---|
| Resolution order | Evaluate in a fixed order; the first satisfied gate wins |
| Clear Sky | Plain frame, hostile mode |
| Black Box | Disclosure frame, d ≥ 1, hostile mode |
| Open Channel | Armed Counterweight, Open Mode, Full Evidence (manifest original or verified bonded copy, plus Ledger), Disclosure plus Handover, d ≥ 1; always Sealed |
| Standing Watch | Terms accepted, Plain plus Oversight, 5–7 live masts, no Counterweight required |
| Standing Watch, low masts | Fewer than 5 live masts requires Part A armed and the island Sealed |
| No accidental ending | A frame that fails validation cannot produce an ending |
| Failure to qualify | Falls to the next valid gate, never to a null state |
| Persistence | The ending flag is written before the ending cinematic plays |

### B.18.3 Resolution order

```
1. Open Channel   — if all five conditions hold
2. Standing Watch — if Terms, Oversight and mast threshold hold
3. Black Box      — if Disclosure and d ≥ 1
4. Clear Sky      — if a Plain frame fired
5. Fallback       — Clear Sky with a reduced epilogue, never a null ending
```

The order matters. A player who satisfies Open Channel and Standing Watch at once receives Open Channel, because it is the more specific commitment.

### B.18.4 Inputs

Mode, frame layout, evidence completeness, live-mast count, Counterweight state, Terms acceptance, custody choice.

### B.18.5 Outputs

Ending id, epilogue variant, character outcomes, island state, save flag, credits sequence.

### B.18.6 Tuning knobs

| Knob | Default | Range |
|---|---|---|
| Mast threshold for Standing Watch | 5 | Fixed by canon |
| Evidence required for Full | 2 named items | 1–3 |
| Counterweight stages | 3 | Fixed |
| Epilogue variants per ending | 3 | 1–4 |

The mast threshold is canon and is not tunable.

### B.18.7 Failure states

| Failure | Result | Recovery |
|---|---|---|
| Two gates satisfied | Higher-priority gate wins | None needed; deterministic |
| No gate satisfied | Fallback Clear Sky with reduced epilogue | Accept, or reload before commit |
| Ending flag write fails | Cinematic does not play; error shown | Retry save; the frame is not consumed |
| Cinematic skipped | Post-state restored | None needed |

### B.18.8 Acceptance criteria

| # | Criterion |
|---|---|
| B18-AC-01 | All four endings are reachable |
| B18-AC-02 | Every gate has a negative test |
| B18-AC-03 | Resolution is deterministic for every combination |
| B18-AC-04 | No combination produces a null ending |
| B18-AC-05 | The ending flag persists across save and load |
| B18-AC-06 | Skipping the ending cinematic never loses the flag |

---

## B.19 System interaction matrix

The table shows which systems read or write each other. It exists to catch hidden coupling before it becomes a bug.

| System | Reads | Writes |
|---|---|---|
| Exploration | Terrain, weather, load | Position, route flags |
| Survival | Time, weather, exertion | Stamina caps, effects |
| Carry | Inventory, injury | Speed, noise, verbs |
| Injury | Damage, treatment | Caps, animation, audio |
| Inventory | Pickup, search | Evidence, resources |
| Crafting | Materials, station | Items, noise |
| Puzzles | State, tools | Routes, knowledge |
| Stealth | Stance, noise, light | Alert, combat |
| Combat | Weapons, cover | Damage, alert, flags |
| Weather | Day, mission | Visibility, electronics |
| Progression | Missions, trust, evidence | Access, endings |
| Signal | Masts, cells, evidence, mode | Demand, tier, frame, ending |
| Dialogue | Trust, evidence, promises, mission | Trust, routes, promises, eligibility |
| Endings | Mode, frame, masts, evidence, custody | Ending id, epilogue, save flag |
| Save | All | All |

---

*End of §B*
# §C. PLAYER CHARACTER

## C.0 Design intent

Rowan Hale is not a super-soldier. She is a signals engineer with a bad knee, a heavy pack and a reason to keep moving. Every control decision below serves that character: she is capable, deliberate and physically limited.

The player character section covers three things that are usually split across design, animation and engineering: **how Rowan moves**, **how the camera frames her**, and **how her body communicates state**. They are documented together because they fail together.

---

## C.1 Movement model

### C.1.1 Locomotion states

| State | Entry | Exit | Speed | Notes |
|---|---|---|---|---|
| Idle | No input | Any movement | 0 | Breathing, look-around |
| Walk | Movement input | Run, crouch, stop | 2.2 m/s | Default |
| Run | Sprint held | Walk, exhausted | 5.4 m/s | 12 stamina/s |
| Crouch walk | Crouch toggled | Stand | 1.1 m/s | Noise 1 m |
| Crouch run | Not available | — | — | Deliberate omission |
| Climb | Context | Top, drop | 1.4 m/s | 8 stamina/s |
| Mantle | Context | Top | Scripted 0.8 s | 15 stamina |
| Swim | Deep water | Shallow, exit | 1.8 m/s | 6 stamina/s |
| Wade | Shallow water | Dry land | 1.4 m/s | Warmth drain |
| Fall | No ground | Land, water | Gravity | Injury by height |
| Downed | Health 0 | Revive, bleed out | 0 | 20 s timer |
| Scripted | Cinematic or ledge | Control return | Authored | Input locked |

### C.1.2 Movement rules

1. **No combat jumping.** Rowan can hop a gap up to 1.6 m at a run, but she cannot jump to dodge. This keeps combat grounded and traversal readable.
2. **Momentum is preserved on slopes.** Running downhill accelerates slightly; running uphill slows.
3. **Surface changes are audible and tactile.** Mud, gravel, wet rock, metal grating and vegetation each have a footstep set and a noise multiplier.
4. **Crouch is a toggle, not a hold,** with an option to switch to hold in settings.
5. **Climb is contextual.** Ledges within 2.2 m show a hand icon; higher ledges need a route.
6. **Swim is dangerous, not decorative.** Cold water drains warmth; heavy load blocks swimming entirely.

### C.1.3 Movement tuning

| Knob | Default | Range |
|---|---|---|
| Walk speed | 2.2 m/s | 1.8–2.8 |
| Run speed | 5.4 m/s | 4.5–6.5 |
| Crouch speed | 1.1 m/s | 0.8–1.4 |
| Acceleration | 12 m/s² | 8–18 |
| Deceleration | 16 m/s² | 10–22 |
| Turn rate | 540°/s | 360–720 |
| Gravity | −19.6 m/s² | −14 to −26 |
| Fall damage start | 3.5 m | 2.5–5.0 |
| Fall damage lethal | 9.0 m | 7–12 |

### C.1.4 Acceptance criteria

| # | Criterion |
|---|---|
| C1-AC-01 | Every locomotion state has a matching animation and audio set |
| C1-AC-02 | No state transition pops the camera or the mesh |
| C1-AC-03 | Surface type changes footstep audio and noise radius |
| C1-AC-04 | Heavy load visibly and mechanically slows movement |

---

## C.2 Third-person camera

### C.2.1 Purpose

The third-person camera is the default because Rowan's body carries the story: the pack, the limp, the component in her arms. The player must see what she is carrying.

### C.2.2 Specification

| Property | Value |
|---|---|
| Type | Orbiting follow camera with collision |
| Default distance | 3.4 m |
| Distance range | 1.8–5.0 m |
| Default height | 1.55 m |
| Pitch range | −55° to +65° |
| Yaw | Free, 360° |
| Collision | Sphere cast, 0.25 m radius, pulls in |
| Lag | 0.12 s position, 0.08 s rotation |
| Aim mode | Over-shoulder, 1.9 m, 0.65 m offset |

### C.2.3 Rules

1. **The camera never clips through geometry.** It pulls in and, if fully blocked, fades the obstruction.
2. **The camera does not auto-rotate** during traversal. Auto-follow is an optional assist at 30% strength.
3. **Combat aim** shifts to over-shoulder with a narrower FOV.
4. **Carrying a component** raises the camera slightly and widens the distance so the object reads.
5. **Indoor spaces** reduce maximum distance to 2.2 m automatically.

### C.2.4 Acceptance criteria

| # | Criterion |
|---|---|
| C2-AC-01 | The camera never enters geometry for more than 0.2 s |
| C2-AC-02 | A carried component is visible in the default frame |
| C2-AC-03 | Aim mode transitions do not snap |
| C2-AC-04 | Camera assist can be disabled entirely |

---

## C.3 First-person camera

### C.3.1 Purpose

First person is used for precision and intimacy: reading a panel, tuning a radio, inspecting evidence, aiming a rifle, and crawling through spaces too tight for the third-person camera.

### C.3.2 Specification

| Property | Value |
|---|---|
| Eye height | 1.62 m standing, 1.05 m crouched |
| FOV | 70° default, 55° focused |
| Pitch range | −80° to +80° |
| Head bob | Optional, 0.015 m amplitude |
| Hand presence | Both hands rendered when interacting |
| Transition | 0.35 s blend, position and rotation |

### C.3.3 Rules

1. **First person is entered by context,** not by a permanent toggle, except in settings where the player may prefer it for exploration.
2. **The body does not disappear.** Looking down shows Rowan's torso, legs and carried item.
3. **Tuning and inspection** lock movement to a small radius and use the mouse or stick as a rotary control.
4. **The transition preserves look direction.** The camera does not spin to a new heading.

### C.3.4 Acceptance criteria

| # | Criterion |
|---|---|
| C3-AC-01 | First-person entry and exit never disorient the player |
| C3-AC-02 | The body is visible when looking down |
| C3-AC-03 | Focused FOV is used for all reading interactions |
| C3-AC-04 | Head bob can be disabled |

---

## C.4 Hybrid camera transitions

### C.4.1 Transition table

| Trigger | From | To | Blend | Input during |
|---|---|---|---|---|
| Read panel | Third | First | 0.35 s | Locked 0.35 s |
| Tune radio | Third | First | 0.35 s | Locked 0.35 s |
| Aim firearm | Third | Over-shoulder | 0.20 s | Live |
| Enter tight space | Third | First | 0.50 s | Locked |
| Exit tight space | First | Third | 0.50 s | Locked |
| Cinematic | Any | Authored | 0.60 s | Locked |
| Downed | Any | Ground | 0.30 s | Limited |

### C.4.2 Comfort rules

1. No transition may exceed 15° of unintended rotation per 0.1 s.
2. The player's look input is buffered during a blend and applied after, not discarded.
3. A transition triggered by proximity has a 0.4 s grace period so that walking past a panel does not yank the camera.
4. Every transition has a reduced-motion variant that cuts instead of blends.

### C.4.3 Acceptance criteria

| # | Criterion |
|---|---|
| C4-AC-01 | No transition causes unintended rotation |
| C4-AC-02 | Buffered look input is applied after the blend |
| C4-AC-03 | Proximity triggers have a grace period |
| C4-AC-04 | Reduced-motion cuts are available for every blend |

---

## C.5 Interaction system

### C.5.1 Interaction types

| Type | Input | Duration | Example |
|---|---|---|---|
| Tap | Interact | Instant | Pick up small item |
| Hold | Interact held | 0.6–4 s | Search crate, splice cable |
| Rotary | Mouse or stick | Continuous | Tune radio, open valve |
| Two-hand | Interact plus carry | Continuous | Lift component |
| Context | Interact at prompt | Instant | Climb, mantle, hide |
| Dialogue | Interact on NPC | Instant | Talk |

### C.5.2 Prompt rules

1. A prompt names the object and the verb: "Search crate", "Splice cable", "Lift coupling".
2. A prompt never says "Use".
3. A prompt appears only when the interaction is possible; unavailable interactions are explained by the object's state, not by a greyed prompt.
4. Hold interactions show a radial fill and a sound that rises with progress.
5. Interrupting a hold cancels it without consuming the resource unless the fill passed 80%.

### C.5.3 Interaction priority

When several interactables overlap, priority is: quest-critical, then component, then tool-repair, then container, then ambience. The player can cycle targets with a look nudge.

### C.5.4 Acceptance criteria

| # | Criterion |
|---|---|
| C5-AC-01 | Every prompt names object and verb |
| C5-AC-02 | Hold interactions are cancellable |
| C5-AC-03 | Overlapping interactables can be cycled |
| C5-AC-04 | No interaction requires a menu |

---

## C.6 Inventory and equipment interface

### C.6.1 Equipment slots

| Slot | Items |
|---|---|
| Right hand | Multitool, knife, torch, tool |
| Left hand | Free, or second one-handed |
| Back | Component, crate, board, rifle |
| Belt | Four quick items |
| Body | Clothing, pouch, harness |

### C.6.2 Rules

1. Equipping a two-handed item stows both hands.
2. The belt is the only quick-access inventory; the pack requires opening the inventory screen.
3. Components cannot be equipped; they are carried.
4. The Faraday pouch is worn, not held, and has a condition value.
5. Clothing affects warmth and noise; it is changed at shelters, not in the field.

### C.6.3 Acceptance criteria

| # | Criterion |
|---|---|
| C6-AC-01 | A two-handed item always stows both hands |
| C6-AC-02 | Belt items are usable without opening a menu |
| C6-AC-03 | Pouch condition is visible on the HUD when active |
| C6-AC-04 | Clothing changes only at shelters |

---

## C.7 Health, survival and body state

### C.7.1 Body state model

Rowan's state is a composite, not a single bar.

| Layer | Range | Visible |
|---|---|---|
| Health | 0–100 | Only when below 60% |
| Bleeding | 0–3 stacks | Icon |
| Pain | 0–100 | Screen and breathing |
| Stamina | 0–100 | Bar when spending |
| Hydration | 0–100 | Icon below 35% |
| Calories | 0–100 | Icon below 35% |
| Warmth | 0–100 | Icon below 35% |
| Rest | 0–100 | Icon below 35% |
| Infection | 0–100 | Icon and fever audio |

### C.7.2 Rules

1. Health does not regenerate passively. It regenerates slowly when all needs are above 50% and no bleeding is active.
2. Injuries are localised to head, torso, left arm, right arm, left leg, right leg.
3. A leg injury changes the walk cycle and adds a limp sound.
4. An arm injury slows interaction and prevents two-handed carry.
5. The body never becomes a spreadsheet: only active problems are shown.

### C.7.3 Acceptance criteria

| # | Criterion |
|---|---|
| C7-AC-01 | Health regenerates only under stated conditions |
| C7-AC-02 | Leg injury changes animation and audio |
| C7-AC-03 | Arm injury blocks two-handed carry |
| C7-AC-04 | No inactive condition clutters the HUD |

---

## C.8 Animation set

### C.8.1 Locomotion

| Animation | Blend | Notes |
|---|---|---|
| Idle | 1D | Breathing, weight shift |
| Walk | 8-way | Speed-matched |
| Run | 8-way | Lean by turn rate |
| Crouch idle | 1D | — |
| Crouch walk | 8-way | — |
| Climb | 4-way | Hand-over-hand |
| Mantle | Authored | 0.8 s |
| Swim | 4-way | Surface and tired |
| Wade | 4-way | Resistance |
| Fall | 1D | Flail by height |
| Land | 3 variants | Light, heavy, injured |

### C.8.2 Carry

| Animation | Item | Notes |
|---|---|---|
| Carry one-hand | Tool, torch | Left hand free |
| Carry two-hand | Component, cell | Both hands, reduced turn |
| Carry back | Component, crate | Strapped, slower |
| Carry drag | Body, heavy crate | Slow, noisy |
| Set down | All | Careful or drop |

### C.8.3 Interaction and state

| Animation | Trigger |
|---|---|
| Search | Container |
| Splice | Cable |
| Tune | Radio or panel |
| Listen | Dedicated input |
| Treat self | Bandage, splint |
| Treat other | Ally |
| Revive | Downed ally |
| Sleep | Shelter |
| Shiver | Cold |
| Limp | Leg injury |
| Collapse | Exhaustion |

### C.8.4 Combat

| Animation | Notes |
|---|---|
| Melee swing | Knife or tool |
| Melee block | Improvised |
| Aim | Rifle or thrown |
| Fire | Recoil, reload |
| Hit reaction | Directional |
| Downed | Ground |
| Death | Authored, not gory |

### C.8.5 Animation budget

| Category | Count target |
|---|---|
| Locomotion clips | 34 |
| Carry clips | 14 |
| Interaction clips | 18 |
| Combat clips | 16 |
| Injury and state clips | 12 |
| Cinematic clips | 20 |
| **Total player clips** | **114** `[TARGET]` |

### C.8.6 Acceptance criteria

| # | Criterion |
|---|---|
| C8-AC-01 | Every locomotion state has an animation |
| C8-AC-02 | Carry animations visibly change turn rate |
| C8-AC-03 | Injury animations replace, not layer over, the base cycle |
| C8-AC-04 | No animation clips through the camera in first person |

---

## C.9 Keyboard and mouse map

| Action | Primary | Secondary |
|---|---|---|
| Move | W A S D | Arrow keys |
| Look | Mouse | — |
| Sprint | Left Shift | — |
| Crouch | Left Ctrl | C |
| Jump or mantle | Space | — |
| Interact | E | — |
| Listen | Q | — |
| Tune left | Mouse wheel down | Z |
| Tune right | Mouse wheel up | X |
| Inventory | Tab | I |
| Map | M | — |
| Objectives | J | — |
| Quick item 1–4 | 1 2 3 4 | — |
| Melee | Left Mouse | — |
| Aim | Right Mouse | — |
| Fire | Left Mouse | — |
| Reload | R | — |
| Pause | Esc | — |
| Skip cinematic | Space | — |

### C.9.1 Rules

1. Every binding is remappable.
2. Two bindings per action are supported.
3. Mouse sensitivity is separate for camera, aim and tuning.
4. Invert Y is available per camera mode.
5. Tuning uses a rotary metaphor: the wheel or stick turns the dial, not a slider.

---

## C.10 Controller map

| Action | Xbox | PlayStation |
|---|---|---|
| Move | Left stick | Left stick |
| Look | Right stick | Right stick |
| Sprint | Left stick click | L3 |
| Crouch | B | Circle |
| Jump or mantle | A | Cross |
| Interact | X | Square |
| Listen | LB | L1 |
| Tune | Right stick rotate | Right stick rotate |
| Inventory | Y | Triangle |
| Map | View | Touchpad |
| Objectives | Hold View | Hold Touchpad |
| Quick item | D-pad | D-pad |
| Melee | RB | R1 |
| Aim | LT | L2 |
| Fire | RT | R2 |
| Reload | X hold | Square hold |
| Pause | Menu | Options |

### C.10.1 Rules

1. Controller and keyboard prompts swap automatically on last input.
2. Dead zones are configurable per stick.
3. Vibration is per-channel: footsteps off, impacts on, radio on.
4. Gyro aiming is not supported in v1.0; it is listed as a stretch goal.

---

## C.11 Camera comfort settings

| Setting | Default | Range |
|---|---|---|
| Camera shake | 100% | 0–100% |
| Weapon sway | 100% | 0–100% |
| FOV | 70° | 60–90° |
| Motion blur | Off | Off, low, high |
| Head bob | 100% | 0–100% |
| Auto-follow | 30% | 0–100% |
| Transition blend | 0.35 s | 0.0–0.6 s |
| Invert Y | Off | On, off |
| Look sensitivity | 1.0 | 0.2–3.0 |

### C.11.1 Acceptance criteria

| # | Criterion |
|---|---|
| C11-AC-01 | Every comfort setting can be changed during play |
| C11-AC-02 | Zero shake and zero bob are fully playable |
| C11-AC-03 | FOV changes do not break interaction prompts |
| C11-AC-04 | Reduced motion cuts transitions rather than blending them |

---

## C.12 Player state machine summary

```
GROUND ──► CLIMB ──► GROUND
  │           │
  ├──► SWIM ──┘
  ├──► CARRY (modifier, not a state)
  ├──► DOWNED ──► REVIVED or DEAD
  └──► SCRIPTED ──► GROUND
```

Carry is a modifier on locomotion, not a separate state, so that the player can still walk, climb short ledges and interact. Overloaded carry removes climb and swim, which is enforced by the locomotion state machine reading the load tier.

---

*End of §C*
# §D. ENEMY AND AI

## D.0 Design intent

The island's human enemies are people doing a job, not monsters. The Warden Corps believes it is containing a hazard. Harrow believes it is surviving. The Choir believes it is protecting something sacred. Every AI behaviour should make the player feel that the enemy has a reason, a routine and a limit.

Three rules govern all AI:

1. **Readable.** The player can tell what an enemy is doing from posture, sound and movement.
2. **Fallible.** Every enemy can lose the player, make a mistake and be avoided.
3. **Consequential.** Alert, injury and death persist into later missions.

---

## D.1 AI architecture overview

| Layer | Technology | Purpose |
|---|---|---|
| Perception | Sight cone, hearing radius, radio | Detect the player |
| Memory | Blackboard with timestamps | Remember last known position |
| Decision | Utility scoring over behaviour tree | Choose patrol, investigate, search, fight, flee |
| Navigation | NavMesh plus off-mesh links | Move through terrain |
| Animation | State-driven, root-motion limited | Communicate intent |
| Squad | Shared alert bus | Coordinate without omniscience |
| Debug | Overlay and log | Inspect state without guessing |

### D.1.1 Tick policy

| Tier | Rate | Used by |
|---|---|---|
| Active | Every frame | Enemies within 40 m and in combat |
| Warm | 5 Hz | Enemies within 80 m |
| Cold | 1 Hz | Enemies in the same region |
| Dormant | On event | Enemies outside the region |

Cold and dormant enemies do not run perception. They are woken by the alert bus or by a scripted trigger.

### D.1.2 Acceptance criteria

| # | Criterion |
|---|---|
| D1-AC-01 | No enemy perceives the player through a wall |
| D1-AC-02 | Cold enemies cost less than 0.1 ms per frame in aggregate |
| D1-AC-03 | Every AI state is visible in the debug overlay |
| D1-AC-04 | Alert propagates through the squad bus, not through omniscience |

---

## D.2 Perception model

### D.2.1 Senses

| Sense | Range | Angle | Modifiers |
|---|---|---|---|
| Sight | 25 m | 90° cone | Crouch 0.5×, darkness 0.5×, foliage 0.5×, fog 0.4× |
| Hearing | 12 m | 360° | Run 2×, crouch 0.5×, rain 0.5×, pulse null |
| Radio | Global | — | Warden alert level |
| Touch | 1.5 m | 360° | Collision in the dark |
| Scent | 8 m | 360° | Dogs only, wind-dependent |

### D.2.2 Detection accumulation

Detection is not binary. Each sense fills a meter.

| Sense | Fill rate | Decay | Threshold |
|---|---|---|---|
| Sight, clear | 1.0 per second | 0.4 per second | 1.0 |
| Sight, obscured | 0.5 per second | 0.4 per second | 1.0 |
| Hearing | 0.8 per event | 0.3 per second | 1.0 |
| Touch | Instant | — | 1.0 |

At 0.5 the enemy becomes Suspicious. At 1.0 it becomes Alerted. The meter is visible in the debug overlay and communicated to the player by posture and a rising audio sting.

### D.2.3 Perception rules

1. An enemy cannot see through smoke, rock or closed doors.
2. An enemy investigating a sound looks toward the sound's origin, not the player's current position.
3. A dead or downed enemy stops perceiving.
4. A patrolling enemy's cone sweeps with its head, not its body, so the body direction is not a reliable tell.
5. The player's flashlight is visible at 80 m in darkness and doubles sight range.

### D.2.4 Acceptance criteria

| # | Criterion |
|---|---|
| D2-AC-01 | Detection is meter-based, not random |
| D2-AC-02 | Obscured sight halves fill rate |
| D2-AC-03 | Sound investigation targets the sound, not the player |
| D2-AC-04 | Light sources increase detection range |

---

## D.3 Enemy archetypes

### D.3.1 Warden rifleman

| Property | Value |
|---|---|
| Faction | Warden Corps |
| Role | Line soldier, patrol anchor |
| Health | 100 |
| Weapon | Semi-automatic rifle, 35 damage |
| Armour | Light, torso only |
| Speed | 4.2 m/s |
| Perception | Standard |
| Morale | Holds until 50% squad loss |
| Loot | Ammo, ration, occasionally a route order |

**Behaviour.** Patrols in pairs, stops at checkpoints, challenges the player verbally before firing. Takes cover when shot at. Calls contact on radio.

**Counterplay.** Avoid the cone, break line of sight, use rain, incapacitate from behind.

### D.3.2 Warden scout

| Property | Value |
|---|---|
| Faction | Warden Corps |
| Role | Flanker, tracker |
| Health | 80 |
| Weapon | Carbine, 25 damage |
| Armour | None |
| Speed | 5.0 m/s |
| Perception | Sight 30 m, hearing 14 m |
| Morale | Retreats at 30% health |
| Loot | Flare, map fragment |

**Behaviour.** Moves ahead of patrols, checks side routes, plants flares. Does not hold ground. If it spots the player, it withdraws and calls, rather than engaging.

**Counterplay.** Cut it off before it reaches a radio; use noise to pull it away.

### D.3.3 Warden breacher

| Property | Value |
|---|---|
| Faction | Warden Corps |
| Role | Close assault, door opening |
| Health | 140 |
| Weapon | Shotgun, 45 damage at close range |
| Armour | Heavy torso and shield |
| Speed | 3.4 m/s |
| Perception | Standard, poor hearing |
| Morale | Never retreats while ordered |
| Loot | Breaching tool, armour plate |

**Behaviour.** Advances under cover, breaches doors, ignores suppressive fire. Slow to turn. Vulnerable from behind and at range.

**Counterplay.** Distance, stairs, tight corners it cannot swing through.

### D.3.4 Choir sentinel

| Property | Value |
|---|---|
| Faction | Hollow Choir |
| Role | Territory guardian |
| Health | 120 |
| Weapon | Staff, sling, song |
| Armour | None, but knows the terrain |
| Speed | 4.6 m/s |
| Perception | Hearing 18 m, sight 20 m |
| Morale | Withdraws if the player shows the Gallery Page |
| Loot | None; killing one closes Choir alliance |

**Behaviour.** Does not patrol linear routes; moves between acoustic stations. Uses song to disorient (a screen and audio effect within 40 m). Fights only to drive the player out, never to pursue beyond the Hollows.

**Counterplay.** Show the Page, move silently, use the Listen verb to locate stations before entering.

### D.3.5 Harrow salvage guard

| Property | Value |
|---|---|
| Faction | Harrow Salvage |
| Role | Yard security, escort |
| Health | 90 |
| Weapon | Improvised firearm, crowbar |
| Armour | Scrap vest |
| Speed | 4.0 m/s |
| Perception | Standard |
| Morale | Retreats at 40% health; does not pursue beyond the yard |
| Loot | Scrap, cell parts, occasionally Hal's ledger page |

**Behaviour.** Guards specific objects, not areas. Will negotiate if the player has Kestrel's token. Fights dirty: throws tools, uses dogs.

**Counterplay.** Deal route, bribery with cells, or a quiet heist.

### D.3.6 Warden dog

| Property | Value |
|---|---|
| Faction | Warden Corps |
| Role | Tracker |
| Health | 60 |
| Weapon | Bite, 20 damage, knockdown |
| Armour | None |
| Speed | 6.5 m/s |
| Perception | Scent 8 m, hearing 16 m |
| Morale | Retreats if handler dies |
| Loot | None |

**Behaviour.** Follows scent trails, barks to call handlers, circles rather than charging. Can be distracted with food.

**Counterplay.** Water breaks scent, food distracts, high ground defeats it.

### D.3.7 Wildlife

| Creature | Temperament | Threat | Behaviour |
|---|---|---|---|
| Feral goat | Skittish | None | Flees; can be cornered for food |
| Wild boar | Territorial | Medium | Charges if approached; can be avoided |
| Reef eel | Predatory | Low | Bites in water at night |
| Rat swarm | Scavenger | None | Steals food if left; noise cue |
| Gull flock | Ambient | None | Rises when disturbed; reveals position |
| Land crab | Ambient | None | Flees; edible |

Wildlife is not an enemy faction. It is a source of food, noise and atmosphere. Killing wildlife is allowed and does not affect endings.

### D.3.8 Archetype summary

| Archetype | Health | Speed | Range | Retreats | Ending impact |
|---|---|---|---|---|---|
| Rifleman | 100 | 4.2 | 25 m | At 50% squad loss | Killing raises alert |
| Scout | 80 | 5.0 | 30 m | At 30% health | Killing raises alert |
| Breacher | 140 | 3.4 | 8 m | Never | Killing raises alert |
| Choir sentinel | 120 | 4.6 | 18 m | On Page | Killing closes alliance |
| Salvage guard | 90 | 4.0 | 20 m | At 40% health | Killing raises Harrow hostility |
| Warden dog | 60 | 6.5 | 2 m | On handler death | None |
| Wildlife | Varies | Varies | Varies | Varies | None |

---

## D.4 Patrol behaviour

### D.4.1 Patrol graph

Each region has a patrol graph of nodes and edges. Nodes carry a posture (stand, scan, sit, check) and a duration. Edges carry a speed and a noise profile.

| Node type | Duration | Purpose |
|---|---|---|
| Waypoint | 0 s | Movement only |
| Scan | 4 s | Sweep cone |
| Check | 6 s | Inspect object |
| Rest | 20 s | Sit, smoke, talk |
| Radio | 5 s | Report in |
| Door | 2 s | Open or lock |

### D.4.2 Patrol rules

1. Patrols are authored per mission, not procedurally generated.
2. A patrol route must be observable from a safe position before the player commits.
3. Patrols never teleport. If a route is blocked, they wait, then take the next edge.
4. Two patrols on the same edge space themselves by at least 8 m.
5. A patrol that loses the player returns to the nearest node, not to the player's last position.

### D.4.3 Acceptance criteria

| # | Criterion |
|---|---|
| D4-AC-01 | Every patrol can be observed before engagement |
| D4-AC-02 | Patrols never teleport |
| D4-AC-03 | Blocked patrols recover without freezing |
| D4-AC-04 | Patrol spacing prevents stacking |

---

## D.5 Investigation and search

### D.5.1 Investigation

When an enemy becomes Suspicious, it moves to the stimulus, scans, and waits.

| Step | Duration | Behaviour |
|---|---|---|
| Alert | 0.5 s | Turn toward stimulus |
| Approach | 3–8 s | Move to stimulus |
| Scan | 4 s | Sweep cone |
| Call | 2 s | Radio if suspicious persists |
| Return | — | Back to patrol |

### D.5.2 Search

When an enemy becomes Alerted and loses the player, it enters Search.

| Step | Duration | Behaviour |
|---|---|---|
| Sweep | 30 s | Move through nearby nodes |
| Probe | 3 s per hiding place | Check closets, under structures |
| Expand | 15 s | Widen radius by 10 m |
| Give up | 20 s | Return to patrol, alert decays |

### D.5.3 Rules

1. Search never checks the same hiding place twice in one sweep.
2. A searching enemy calls once, not continuously.
3. The player can move during a search; hiding is not a lock.
4. Rain and Hard Pulse shorten search duration because cues are lost.

### D.5.4 Acceptance criteria

| # | Criterion |
|---|---|
| D5-AC-01 | Search has a visible end state |
| D5-AC-02 | Hiding places are checked at most once per sweep |
| D5-AC-03 | The player can relocate during a search |
| D5-AC-04 | Weather changes search duration |

---

## D.6 Combat behaviour

### D.6.1 Combat roles

| Role | Behaviour |
|---|---|
| Anchor | Holds cover, suppresses, calls |
| Flanker | Moves wide, seeks angle |
| Breacher | Advances, forces close range |
| Support | Heals, reloads, covers retreat |
| Leader | Coordinates, does not expose |

### D.6.2 Combat rules

1. An enemy in combat seeks cover within 10 m before firing.
2. An enemy out of ammo retreats or switches to melee.
3. An enemy at low health calls for help and falls back.
4. Enemies do not fire through allies.
5. Enemies do not pursue beyond their region boundary.
6. A downed enemy can be revived by a support enemy once.
7. Killing an enemy is permanent for the mission and raises alert globally.

### D.6.3 Damage and death

| State | Trigger | Behaviour |
|---|---|---|
| Staggered | Damage over 25 in one hit | Brief animation, loses aim |
| Wounded | Health under 40% | Limps, seeks cover |
| Downed | Health 0 | Crawls, can be revived |
| Dead | Downed plus finish or bleed out | Ragdoll, lootable |

### D.6.4 Acceptance criteria

| # | Criterion |
|---|---|
| D6-AC-01 | Enemies use cover |
| D6-AC-02 | Enemies do not fire through each other |
| D6-AC-03 | Downed enemies can be revived once |
| D6-AC-04 | Enemies never pursue outside their region |

---

## D.7 Group coordination

### D.7.1 The alert bus

All enemies share a regional alert bus with three channels: contact, request, and stand-down.

| Message | Sender | Effect |
|---|---|---|
| Contact | Any enemy | Nearby enemies converge |
| Request support | Leader | Reinforcements from nearest spawn |
| Stand down | Leader | Search ends, patrol resumes |
| Lockdown | Commander | Region sealed, checkpoints active |

### D.7.2 Coordination rules

1. The bus carries position, not truth. An enemy that receives a contact message investigates the reported position, not the player's actual position.
2. Only leaders can request reinforcements.
3. A region has a maximum of two reinforcement waves.
4. The bus is disabled during a Hard Pulse.
5. Killing a leader prevents reinforcement requests for 60 s.

### D.7.3 Acceptance criteria

| # | Criterion |
|---|---|
| D7-AC-01 | Coordination uses reported positions |
| D7-AC-02 | Reinforcement waves are capped |
| D7-AC-03 | Hard Pulse disables coordination |
| D7-AC-04 | Leader death has a measurable effect |

---

## D.8 Wildlife behaviour

### D.8.1 Behaviour model

Wildlife uses a simplified utility model, not the full combat AI.

| Need | Priority | Behaviour |
|---|---|---|
| Safety | High | Flee from player within 15 m |
| Food | Medium | Move to food nodes |
| Rest | Low | Idle at shelter nodes |
| Territory | Medium | Boar only; charge within 6 m |

### D.8.2 Rules

1. Wildlife never enters mission-critical interiors.
2. Wildlife noise can alert human enemies; this is a feature.
3. Killing wildlife yields food but makes noise.
4. Wildlife respawns between acts, not within a mission.
5. Birds rise when disturbed and circle, giving away the player's position.

### D.8.3 Acceptance criteria

| # | Criterion |
|---|---|
| D8-AC-01 | Wildlife never blocks a required route |
| D8-AC-02 | Wildlife noise can alert enemies |
| D8-AC-03 | Birds visibly reveal disturbance |
| D8-AC-04 | Wildlife respawn does not break mission state |

---

## D.9 Major encounters

| Encounter | Mission | Enemies | Design purpose |
|---|---|---|---|
| The checkpoint | M4 | 2 riflemen, 1 dog | Teach stealth and noise |
| The relay yard | M6 | 3 riflemen, 1 scout | Teach verticality and cover |
| The dam approach | M9 | 2 riflemen, 1 breacher | Teach breacher counterplay |
| The ward sweep | M11 | 2 scouts, 1 dog | Teach search and hiding |
| The truck convoy | M14 | 4 riflemen, 2 scouts | Teach group coordination |
| The gallery threshold | M16 | 2 sentinels | Teach non-lethal resolution |
| The dock heist | M19–M20 | 4 guards, 2 dogs | Teach route planning |
| The ridge line | M25 | 6 riflemen, 2 breachers | Teach sustained pressure |
| The Tower assault | M29 | 8 riflemen, 2 breachers, 1 leader | Climax combat or evasion |
| The Core standoff | M30 Part B | Ostrander, 2 Wardens | Social and combat fork |

### D.9.1 Encounter rules

1. Every major encounter has a stealth route, a combat route and a social route where the story allows.
2. No encounter spawns enemies behind the player without a sound cue.
3. Encounters end when the objective is complete, not when all enemies are dead.
4. Reinforcements are telegraphed by radio and footsteps.

---

## D.10 AI debugging tools

### D.10.1 In-game overlay

| Element | Shows |
|---|---|
| State label | Patrol, suspicious, search, combat, flee |
| Perception meter | Sight and hearing fill |
| Last known position | Marker with timestamp |
| Alert bus | Messages sent and received |
| Nav path | Current path and destination |
| Cover query | Chosen cover and score |

### D.10.2 Console commands

| Command | Effect |
|---|---|
| `ai.freeze` | Pause all AI ticks |
| `ai.show_perception` | Toggle perception cones |
| `ai.show_bus` | Toggle alert bus log |
| `ai.force_state <state>` | Force a state on the nearest enemy |
| `ai.spawn <archetype>` | Spawn a test enemy |
| `ai.teleport <index>` | Move the player to a test point |
| `ai.stats` | Print tick cost by tier |

### D.10.3 Acceptance criteria

| # | Criterion |
|---|---|
| D10-AC-01 | Every state is inspectable in-game |
| D10-AC-02 | Perception cones can be drawn |
| D10-AC-03 | Alert bus messages are logged |
| D10-AC-04 | AI tick cost is measurable by tier |

---

## D.11 AI tuning table

| Knob | Default | Range | Affects |
|---|---|---|---|
| Sight range | 25 m | 18–32 | Detection speed |
| Sight angle | 90° | 70–110 | Awareness |
| Hearing range | 12 m | 8–16 | Noise sensitivity |
| Detection fill | 1.0/s | 0.5–2.0 | Tension |
| Detection decay | 0.4/s | 0.2–0.8 | Forgiveness |
| Search duration | 30 s | 20–60 | Pressure |
| Reinforcement waves | 2 | 0–3 | Difficulty |
| Combat accuracy | 0.55 | 0.3–0.8 | Lethality |
| Reaction time | 0.45 s | 0.2–0.8 | Fairness |
| Morale retreat | 40% | 20–60% | Fight length |

### D.11.1 Acceptance criteria

| # | Criterion |
|---|---|
| D11-AC-01 | Every knob is exposed in a data asset, not hard-coded |
| D11-AC-02 | Difficulty presets change only approved knobs |
| D11-AC-03 | Accuracy is capped so that cover always matters |
| D11-AC-04 | Reaction time is never below 0.2 s |

---

*End of §D*
# §E. MISSION IMPLEMENTATION MATRIX M1–M30

## E.0 How to use this matrix

Every mission in Part 1 has exactly one entry here, with the same number and title. An entry is the contract between narrative, design, engineering and QA. If a mission changes in Part 1, its row here is updated in the same change, not later.

Each entry uses fourteen fields:

| Field | What it must contain |
|---|---|
| Act and region | The act, the region and the specific playable space |
| Duration | The Part 1 estimate, unchanged |
| Scene and level requirements | What must exist in the scene for the mission to work |
| Systems | Which §B systems the mission exercises |
| Objectives | Primary, secondary and optional, in play order |
| Triggers | The named events that move the mission between states |
| Dependencies | Mission, flag, item or trust state required to start |
| Official assets placed | Every official Fab asset placed in the mission, including set dressing |
| NPCs and enemies | Who is present and in what role |
| Dialogue and cinematics | Lines, recordings and cutscenes that fire |
| Success condition | What closes the mission |
| Failure and recovery | What can fail and how the player recovers |
| Save points | Where the game saves |
| Test cases | IDs for the QA suite |

### E.0.1 Test ID scheme

```
T-Mnn-XX
  Mnn = mission number, M01 to M30, D12 for the gate
  XX  = two-digit test index
```

Test cases are expanded in §O. This matrix lists only their IDs and intent.

### E.0.2 Global implementation rules

1. Every mission has a single entry scene and a single exit trigger.
2. Every mission can be replayed from its save point without duplicating unique items.
3. Every mission's failure path returns to a checkpoint, never to the main menu.
4. No mission depends on a frame rate, a load time or a resolution.
5. Every mission that grants a component sets its custody flag exactly once.
6. Every mission that changes trust writes the delta to the save, not to a local variable.

### E.0.3 Placement versus mechanic

The `Official assets placed` field records every official asset that appears in a mission, including set dressing. Placement is not the same as mechanic use. §H.6 records the missions where an asset carries a gameplay role, primary or ambient, and §H.2.4–§H.5.4 list the primary placements. A crate in a shelter is placed; a crate the player must search to recover a component is a mechanic. The counts in Part 1 §M.3 and §H.6.1 refer to mechanic missions, not to every placement.

---

## E.1 ACT I — SURVIVE

### M1 — DEAD AIR

| Field | Implementation |
|---|---|
| Act and region | I / Wreck Coast, southwest cove and crash shelf |
| Duration | 12 min |
| Scene and level requirements | Flooding cockpit interior with destructible harness, breakable canopy, shallow surf, beach, rock shelf with a climb route, storm VFX, dynamic water plane |
| Systems | Movement, injury, treatment, interaction, Listen tutorial, weather |
| Objectives | Primary: escape the cockpit. Primary: reach the beach. Primary: treat the forearm and ribs. Primary: climb to high ground and see the island. Optional: recover the flight log from the cockpit. |
| Triggers | `M01_Wake`, `M01_CutHarness`, `M01_CanopyBreak`, `M01_ReachBeach`, `M01_Treat`, `M01_Climb`, `M01_IslandReveal` |
| Dependencies | New game only |
| Official assets placed | Wooden Crate (wreck cargo), Military Radio (aircraft set, damaged, non-functional) |
| NPCs and enemies | Maren (scripted, dies), no enemies |
| Dialogue and cinematics | Opening cinematic C01 (2:10), whose cockpit crash is 45 s first-person; Maren's shouted instructions; Rowan's first internal line; island reveal shot |
| Success condition | `M01_IslandReveal` completes and control returns on the ridge |
| Failure and recovery | Drowning in the cockpit returns to `M01_Wake`; fall on the climb returns to the last ledge |
| Save points | After `M01_ReachBeach`, after `M01_Climb` |
| Test cases | T-M01-01 cockpit escape, T-M01-02 treatment, T-M01-03 climb, T-M01-04 no soft-lock on drowning |

**Implementation notes.** The cockpit is a scripted space with limited free movement. The player can look anywhere but can only act on highlighted objects. Water rises on a timer that pauses while a tutorial prompt is open, so a player reading the prompt cannot drown. The forearm injury is applied by script and cannot be avoided; it teaches treatment. The climb is the first stamina lesson: the route is short enough to complete at zero stamina if the player rests once.

---

### M2 — THE WATCH THAT WASHED ASHORE

| Field | Implementation |
|---|---|
| Act and region | I / Wreck Coast, wreck site at dawn |
| Duration | 10 min |
| Scene and level requirements | Re-posed fuselage, tide-shifted tail, cargo pod, cockpit recorder with fuse box, body in pilot seat, shallow wreck interior, dawn lighting |
| Systems | Exploration, interaction, inventory, evidence, Listen, audio logs |
| Objectives | Primary: return to the wreck. Primary: power the cockpit recorder. Primary: listen to Maren's last two minutes. Primary: recover the cargo pod manifest. Primary: take the Tidewatch from the pod. Optional: recover Maren's tags. |
| Triggers | `M02_Arrive`, `M02_FuseBypass`, `M02_RecorderPlay`, `M02_BodyFound`, `M02_PodOpen`, `M02_TidewatchPickup` |
| Dependencies | M1 complete |
| Official assets placed | Wooden Crate (cargo pod), Military Radio (cockpit set, recorder playback) |
| NPCs and enemies | Maren (body, recording); no enemies |
| Dialogue and cinematics | Maren recording 90 s; Rowan's reaction; Tidewatch boot sequence |
| Success condition | Tidewatch equipped and `M02_TidewatchPickup` fires |
| Failure and recovery | Wrong fuse order resets the box without damage; tide timer is generous and pauses during the recording |
| Save points | On arrival, after the recording, after Tidewatch pickup |
| Test cases | T-M02-01 fuse puzzle, T-M02-02 recording playback, T-M02-03 pod and Tidewatch, T-M02-04 no duplicate Tidewatch on reload |

**Implementation notes.** The recorder is the mission's emotional centre and its only mandatory audio log. The player may leave before it finishes; the log is added to Tidewatch and can be replayed. The body is not gory; the camera frames Maren's hand and the tags, not the injury. The cargo pod is the first official crate and teaches search noise: opening it in the open is audible to a patrol that passes on the ridge above.

---

### M3 — A PLACE TO BREATHE

| Field | Implementation |
|---|---|
| Act and region | I / Wreck Coast, dune shelter |
| Duration | 12 min |
| Scene and level requirements | Half-collapsed dune hut, rain collector, fire pit, roof gap, fresh water source, edible plants, carved lintel, sleep trigger |
| Systems | Survival, crafting, inventory, rest, Tidewatch scanning |
| Objectives | Primary: secure the shelter. Primary: collect and filter water. Primary: find food. Primary: repair the roof. Primary: sleep. Optional: scan the carved lintel. |
| Triggers | `M03_Enter`, `M03_Water`, `M03_Filter`, `M03_Food`, `M03_Roof`, `M03_Sleep`, `M03_Carving` |
| Dependencies | M2 complete |
| Official assets placed | Wooden Crate (shelter stores), Military Radio (static ambience only) |
| NPCs and enemies | None |
| Dialogue and cinematics | Rowan's first night monologue; the second interference pattern audio cue |
| Success condition | `M03_Sleep` completes and the next morning loads |
| Failure and recovery | Bad filter produces cloudy water and illness risk, not a block; roof repair can be retried |
| Save points | On entry, before sleep |
| Test cases | T-M03-01 water chain, T-M03-02 filter quality, T-M03-03 roof repair, T-M03-04 sleep transition |

**Implementation notes.** This is the tutorial for survival without a timer. Needs drain slowly and the shelter restores them. The carved wave and three lines are the first Tide Keeper marker and the first hint that the island has a human history older than Meridian. The second interference pattern is a rhythmic pulse, audibly different from the storm, and it seeds the Hard Pulse without naming it.

---

### M4 — FOOTPRINTS IN THE SALT

| Field | Implementation |
|---|---|
| Act and region | I / Wreck Coast to Tideline approach, salt flats and footbridge |
| Duration | 12 min |
| Scene and level requirements | Trail of footprints, broken footbridge over a tidal channel, Warden checkpoint, supply pouch, ridge overlook, Isha's watching position |
| Systems | Exploration, stealth, detection, carry, bridge traversal, radio |
| Objectives | Primary: follow the footprints. Primary: cross the channel. Primary: avoid or pass the checkpoint. Primary: recover the supply pouch. Primary: make contact with Isha. Optional: listen to the Warden handset. |
| Triggers | `M04_Trail`, `M04_Bridge`, `M04_CheckpointSeen`, `M04_Pouch`, `M04_IshaContact` |
| Dependencies | M3 complete |
| Official assets placed | Wooden Crate (Warden supply crate), Bridge (broken footbridge), Military Radio (Warden handset) |
| NPCs and enemies | Isha (watching, non-hostile); 2 Warden riflemen, 1 Warden dog |
| Dialogue and cinematics | Warden radio warning; Isha's first line; short standoff cinematic |
| Success condition | `M04_IshaContact` fires and Isha leads the player north |
| Failure and recovery | Detection leads to combat or pursuit; the pouch can be recovered after the patrol moves; the bridge can be repaired or bypassed at low tide |
| Save points | Before the checkpoint, after the pouch, after contact |
| Test cases | T-M04-01 footprint trail, T-M04-02 bridge states, T-M04-03 checkpoint stealth, T-M04-04 Isha contact |

**Implementation notes.** The bridge has four states: broken, braced, crossed, collapsed. Bracing costs a timber and makes noise; waiting for low tide is silent but costs time. The checkpoint is the first stealth puzzle and is solvable by noise distraction, by the ridge route, or by combat. The dog is the first scent enemy and teaches water and high ground. Isha's contact is unconditional; she has been watching since the crash and does not require trust.

---

### M5 — THE PEOPLE OF TIDELINE

| Field | Implementation |
|---|---|
| Act and region | I / Tideline Camp |
| Duration | 16 min |
| Scene and level requirements | Camp with water collector, clinic, kitchen, missing wall with photographs, Nuwan's porch, Miri's clinic, children's area, perimeter gate |
| Systems | Dialogue, trust, crafting, trade, survival, evidence |
| Objectives | Primary: enter the camp. Primary: prove the crash was not followed. Primary: repair the water collector. Primary: bring medicine from the clinic. Primary: eat with the community. Optional: ask about the photograph. |
| Triggers | `M05_Gate`, `M05_NuwanTest`, `M05_WaterRepair`, `M05_Medicine`, `M05_Meal`, `M05_Photo` |
| Dependencies | M4 complete, Isha introduced |
| Official assets placed | Wooden Crate (camp stores, stash), Military Radio (camp receiver, ambient) |
| NPCs and enemies | Nuwan, Isha, Miri, six unnamed camp residents; no enemies |
| Dialogue and cinematics | Nuwan's test dialogue tree; Miri's clinic scene; the meal scene; photograph close-up |
| Success condition | `M05_Meal` completes and Nuwan agrees to help |
| Failure and recovery | Failing Nuwan's test lowers trust but does not block; the water repair can be retried; stealing from stores is possible and permanently lowers trust |
| Save points | On entry, after the water repair, before the meal |
| Test cases | T-M05-01 trust test, T-M05-02 water repair, T-M05-03 medicine errand, T-M05-04 theft consequence |

**Implementation notes.** The camp is the first social hub and the place where the player learns that the island is inhabited by people with their own politics. Nuwan's test is not a fetch quest: he asks the player to account for the patrol's direction, and the correct answer depends on whether the player actually observed the checkpoint in M4. The photograph of Noor is dated two years earlier and is the first proof that Noor came to the island before the crash.

---

### M6 — THE FIRST RELAY

| Field | Implementation |
|---|---|
| Act and region | I / Tideline ridge, Driftward relay |
| Duration | 14 min |
| Scene and level requirements | Ridge relay tower, cut cable, antenna alignment panel, Warden search route, concealment rocks, wind VFX |
| Systems | Climbing, repair, tuning, stealth, radio, Listen |
| Objectives | Primary: climb the ridge. Primary: inspect the relay. Primary: splice the cut cable. Primary: align the antenna. Primary: survive the Warden search. Primary: receive the burst. |
| Triggers | `M06_Climb`, `M06_Inspect`, `M06_Splice`, `M06_Align`, `M06_SearchStart`, `M06_SearchEnd`, `M06_Burst` |
| Dependencies | M5 complete |
| Official assets placed | Power Cable (cable splice), Military Radio (relay receiver) |
| NPCs and enemies | 3 Warden riflemen, 1 Warden scout; Nuwan on radio |
| Dialogue and cinematics | Nuwan radio check; the burst audio; Rowan's decode line |
| Success condition | `M06_Burst` decodes "quiet window" and a timestamp |
| Failure and recovery | Detection starts a search; the player can hide or fight; a failed splice costs a cable end but not the mission |
| Save points | Before the climb, after the splice, after the search |
| Test cases | T-M06-01 cable splice, T-M06-02 antenna tuning, T-M06-03 search survival, T-M06-04 burst decode |

**Implementation notes.** The cable is cut cleanly, which is the first evidence of deliberate interference. The splice is a hold interaction with a polarity check: reversing the pair produces a working but noisy relay that decodes the burst with an error, which the player can correct. The antenna alignment uses the rotary control and the Listen verb together: the player turns until the signal tone peaks. The Warden search is scripted to pass within 8 m of the relay; the player must break line of sight or use the rain.

---

## E.2 ACT II — MAP THE SILENCE

### M7 — THE CUTTER

| Field | Implementation |
|---|---|
| Act and region | II / Greenroof Jungle, ranger station and basin approach |
| Duration | 12 min |
| Scene and level requirements | Abandoned ranger station, tool case, dead battery, seized blade, workbench, three Hum Zones, shortcut gate |
| Systems | Exploration, crafting, repair, tool acquisition, Quiet Limit HUD unlock |
| Objectives | Primary: reach the ranger station. Primary: restore the cutter battery. Primary: free the seized blade. Primary: clear the three Hum Zones. Primary: open the shortcut. |
| Triggers | `M07_Station`, `M07_Battery`, `M07_Blade`, `M07_HumZone1`, `M07_HumZone2`, `M07_HumZone3`, `M07_Shortcut` |
| Dependencies | M6 complete |
| Official assets placed | Wooden Crate (ranger stores), Military Radio (station set, dead) |
| NPCs and enemies | Feral goats (ambient); no human enemies |
| Dialogue and cinematics | Pell's note; Tidewatch Quiet Limit gauge unlock |
| Success condition | `M07_Shortcut` opens the basin route |
| Failure and recovery | Cutter fuel is finite but sufficient; a stalled blade can be re-seated; Hum Zones reset if the player leaves |
| Save points | On entry, after the cutter works, after the shortcut |
| Test cases | T-M07-01 battery repair, T-M07-02 blade repair, T-M07-03 Hum Zone clearing, T-M07-04 gauge unlock |

**Implementation notes.** The cutter is loud (20 m noise) and fuel-limited, so clearing all three Hum Zones in one run is a route puzzle. The Quiet Limit gauge appears after this mission and is explained as a forecast, not a promise. The ranger station belongs to Old Pell, who is not present; his note establishes him before M8.

---

### M8 — GREEN ROOF

| Field | Implementation |
|---|---|
| Act and region | II / Greenroof Jungle basin |
| Duration | 14 min |
| Scene and level requirements | Dense basin, rain channels, unstable ground, collapsed crossing, medicinal plant nodes, old listening post, basin rim |
| Systems | Traversal, bridge building, foraging, wildlife, audio logs, Listen |
| Objectives | Primary: cross the basin. Primary: build a temporary crossing. Primary: collect three medicinal plants. Primary: reach the listening post. Primary: climb to the rim. Optional: avoid or drive off the boar. |
| Triggers | `M08_Basin`, `M08_CrossingBuilt`, `M08_Plants`, `M08_ListeningPost`, `M08_Rim` |
| Dependencies | M7 complete |
| Official assets placed | Wooden Crate (Pell's stores), Bridge (basin crossing) |
| NPCs and enemies | Wild boar (territorial), goats, gulls; Pell (optional, at his hut) |
| Dialogue and cinematics | Pell's field recording on Tide Keeper listening practices |
| Success condition | `M08_Rim` reached and the basin map annotated |
| Failure and recovery | A collapsed crossing can be rebuilt with more timber; the boar can be avoided, distracted or killed |
| Save points | At the basin edge, after the crossing, at the listening post |
| Test cases | T-M08-01 crossing build, T-M08-02 plant collection, T-M08-03 boar avoidance, T-M08-04 recording playback |

**Implementation notes.** The basin is the first wide exploration space and the first place where the map matters more than the objective marker. The temporary crossing is a bridge asset with a weight limit: carrying a heavy pack or a component across it is risky, which foreshadows M24 and M25. Pell's recording is the first in-fiction account of the Tide Keepers and frames the Choir sympathetically before the player meets them.

---

### M9 — THE SILVERFALL SPILLWAY

| Field | Implementation |
|---|---|
| Act and region | II / Silverfall Dam, spillway and lower gallery |
| Duration | 18 min |
| Scene and level requirements | Dry spillway, low reservoir, flooded service chamber, gate and pressure puzzle, sealed cradle, dam relay, installation socket |
| Systems | Puzzle, swimming, carry, installation, stealth, combat |
| Objectives | Primary: reach the dam. Primary: drain the service passage. Primary: solve the gate and pressure sequence. Primary: recover Component A. Primary: install A at the dam relay. Optional: read the maintenance log. |
| Triggers | `M09_Dam`, `M09_Drain`, `M09_GatePuzzle`, `M09_ComponentA`, `M09_InstallA`, `M09_Log` |
| Dependencies | M8 complete |
| Official assets placed | Wooden Crate (maintenance stores), Power Cable (dam power routing), Military Radio (dam intercom, optional) |
| NPCs and enemies | 2 Warden riflemen, 1 Warden breacher |
| Dialogue and cinematics | Dam intercom loop; installation cinematic; Rowan's first "this is the chain" line |
| Success condition | `M09_InstallA` completes and the dam relay comes online |
| Failure and recovery | Wrong gate sequence resets water level; the breacher can be avoided by the upper catwalk; component damage is repairable at the dam bench |
| Save points | At the dam, after draining, before installation |
| Test cases | T-M09-01 drain puzzle, T-M09-02 gate sequence, T-M09-03 component recovery, T-M09-04 installation |

**Implementation notes.** Component A is heavy and low-fragility, so the player can carry it without the careful handling that B requires later. The gate puzzle has three observable states (pressure gauge, gate height, flow sound), and the solution is discoverable by matching the gauge to the marked line. The dam relay is the first powered node of the chain and the first time the player sees a component change the world state.

---

### M10 — THE HARD PULSE

| Field | Implementation |
|---|---|
| Act and region | II / Silverfall Dam control annex |
| Duration | 12 min |
| Scene and level requirements | Control room, timing chart, locked cabinet, pulse clock, window with a view of the array, schedule console |
| Systems | Puzzle, interaction, evidence, weather, Tidewatch |
| Objectives | Primary: enter the annex before the pulse. Primary: decode the timing chart. Primary: bypass the locked cabinet. Primary: copy the pulse schedule. Primary: recover the flight records. Optional: watch the pulse from the window. |
| Triggers | `M10_Annex`, `M10_Chart`, `M10_Cabinet`, `M10_Schedule`, `M10_FlightRecords`, `M10_Pulse` |
| Dependencies | M9 complete, Component A installed |
| Official assets placed | Wooden Crate (control stores), Military Radio (annex set) |
| NPCs and enemies | 2 Warden scouts on the exterior route |
| Dialogue and cinematics | The pulse itself: HUD off, sound drop, 40 s; Rowan's realization |
| Success condition | `M10_FlightRecords` recovered and the schedule added to Tidewatch |
| Failure and recovery | Being caught outside during the pulse disables Tidewatch but does not kill; the cabinet bypass can be retried |
| Save points | On entry, after the chart, after the records |
| Test cases | T-M10-01 timing chart, T-M10-02 cabinet bypass, T-M10-03 pulse survival, T-M10-04 records |

**Implementation notes.** This mission teaches the Hard Pulse by showing it, not by explaining it. The player is indoors when it hits; the lights die, the HUD drops, and the world goes quiet. The flight records are the second link in Maren's chain: two diversion requests and an unscheduled maintenance window that matches the crash. The schedule is stored in Tidewatch and becomes a planning tool for every later mission.

---

### M11 — THE FLOODED WARD

| Field | Implementation |
|---|---|
| Act and region | II / Meridian Annex outskirts, medical wing |
| Duration | 12 min |
| Scene and level requirements | Partially flooded ward, emergency lighting, sealed patient archive, medicine cabinets, detention marks, water level trigger |
| Systems | Swimming, exploration, inventory, evidence, crafting, Listen |
| Objectives | Primary: enter the ward. Primary: restore emergency lighting. Primary: gather medicine. Primary: open the patient archive. Primary: find the transfer log. Optional: read the detention marks. |
| Triggers | `M11_Ward`, `M11_Lighting`, `M11_Medicine`, `M11_Archive`, `M11_TransferLog` |
| Dependencies | M10 complete |
| Official assets placed | Wooden Crate (medicine cabinets as crates), Military Radio (ward set, dead) |
| NPCs and enemies | None; distant Warden voices |
| Dialogue and cinematics | Rowan's archive line; the patient log audio |
| Success condition | `M11_TransferLog` recovered, naming a marine geophysicist transferred to Lumen |
| Failure and recovery | Deep water blocks a route until the player drains it; the archive can be opened with the multitool or the code found in the ward |
| Save points | On entry, after lighting, before the archive |
| Test cases | T-M11-01 lighting, T-M11-02 medicine, T-M11-03 archive, T-M11-04 transfer log |

**Implementation notes.** The ward is the first explicit evidence that people were detained, not evacuated. The detention marks are scratches by a bed, not a lore dump. The transfer log uses initials, and the player can connect them to Noor only if they found the photograph in M5; this is a soft knowledge gate, not a hard one. The medicine gathered here is used in M29 and improves the epilogue if donated to Tideline.

---

### M12 — THE FARADAY POUCH

| Field | Implementation |
|---|---|
| Act and region | II / Meridian Annex laboratory block |
| Duration | 12 min |
| Scene and level requirements | Laboratory, shielded cabinet, pulse source, test chamber, security lockdown doors, escape route |
| Systems | Puzzle, tool acquisition, stealth, lockdown escape, weather |
| Objectives | Primary: enter the lab. Primary: open the shielded cabinet. Primary: read the lab note. Primary: test the pouch against the pulse source. Primary: escape the lockdown. |
| Triggers | `M12_Lab`, `M12_Cabinet`, `M12_Note`, `M12_Test`, `M12_Lockdown`, `M12_Escape` |
| Dependencies | M11 complete |
| Official assets placed | Wooden Crate (lab supply crate), Power Cable (grounding strap) |
| NPCs and enemies | 2 Warden riflemen responding to the lockdown |
| Dialogue and cinematics | Lab note voice-over; the pulse test; the lockdown alarm |
| Success condition | `M12_Escape` completes with the pouch equipped |
| Failure and recovery | The lockdown can be escaped through the service duct or by fighting; the pouch test cannot fail fatally |
| Save points | On entry, before the test, after the escape |
| Test cases | T-M12-01 cabinet, T-M12-02 pouch test, T-M12-03 lockdown escape, T-M12-04 pouch condition |

**Implementation notes.** The lab note is the mission's thesis: the Silence Field is selective, powered and directional, not a natural island-wide phenomenon. The pouch test is a controlled demonstration: the player watches Tidewatch survive a pulse inside the pouch and fail outside it. The lockdown turns the lab into a short stealth escape. The pouch has a condition value from the moment it is equipped and degrades with each pulse survived.

---

*End of §E part 1*
# §E. MISSION IMPLEMENTATION MATRIX — PART 2

## E.3 ACT III — THE ISLAND LISTENS

### M13 — VAULT 9

| Field | Implementation |
|---|---|
| Act and region | III / Meridian Annex, service gate, power house and Vault 9 |
| Duration | 18 min |
| Scene and level requirements | Perimeter fence with service gate, power house, vault antechamber, mechanical lock, foam cradle, sea cave escape, cliff path |
| Systems | Stealth, power repair, mechanical puzzle, carry, custody, evidence |
| Objectives | Primary: infiltrate the Annex. Primary: restore vault power. Primary: solve the mechanical lock. Primary: recover Component B. Primary: hand B to Isha's skiff team. Optional: disable the Annex Mast. Optional: read the vault manifest. |
| Triggers | `M13_Gate`, `M13_Power`, `M13_Lock`, `M13_ComponentB`, `M13_Handover`, `M13_MastOptional` |
| Dependencies | M12 complete |
| Official assets placed | Wooden Crate (vault stores), Power Cable (vault power) |
| NPCs and enemies | 4 Warden riflemen, 1 scout, 1 dog; Isha and two skiff crew at the sea cave |
| Dialogue and cinematics | Isha's custody line; the service log playback; the handover cinematic |
| Success condition | `M13_Handover` completes with B in Isha's custody |
| Failure and recovery | B can be dropped and damaged; the lock resets without penalty; the mast is optional and does not block |
| Save points | At the gate, after power, before the handover |
| Test cases | T-M13-01 infiltration, T-M13-02 power restore, T-M13-03 vault lock, T-M13-04 custody handover |

**Implementation notes.** B is the fragile component: a single fall can add a calibration step at M26. The mission deliberately gives the player the choice to keep carrying B or hand it to Isha, and the correct narrative choice is to hand it over. The service log explains that B was removed from the Tower chain after an over-temperature event, which foreshadows the M26 diagnostic. The sea cave exit is a one-way route; the player cannot backtrack with B.

---

### M14 — THE QUIET WARDENS

| Field | Implementation |
|---|---|
| Act and region | III / Annex service road and truck convoy |
| Duration | 12 min |
| Scene and level requirements | Service road, parked convoy, truck cab, cargo bed, patrol route, ambush positions, escape slope |
| Systems | Stealth, combat, evidence, radio, vehicle interaction |
| Objectives | Primary: locate the patrol. Primary: obtain the route order. Primary: escape. Optional: copy rather than steal the order. Optional: sabotage the truck. Optional: avoid casualties. |
| Triggers | `M14_Convoy`, `M14_OrderSeen`, `M14_OrderTaken`, `M14_OrderCopied`, `M14_Escape`, `M14_Sabotage` |
| Dependencies | M13 complete |
| Official assets placed | Wooden Crate (truck cargo crate), Power Cable (truck sabotage), Military Radio (truck radio) |
| NPCs and enemies | 4 Warden riflemen, 2 scouts, 1 dog |
| Dialogue and cinematics | Warden radio traffic; the order's text; Vask's voice on the radio, unidentified |
| Success condition | `M14_Escape` with the order stolen or copied |
| Failure and recovery | Detection leads to a running fight; the order can be copied from the cab without a kill; losing the patrol means waiting for the next pass |
| Save points | Before the convoy, after the order, after escape |
| Test cases | T-M14-01 convoy approach, T-M14-02 order copy, T-M14-03 sabotage, T-M14-04 no-kill route |

**Implementation notes.** The route order directs patrols to keep civilians away from the Hollows during quiet windows. Copying it preserves the original and is quieter; stealing it removes the patrol's copy and raises alert. Vask's voice is heard but not identified, which sets up M22. The truck sabotage uses the official cable asset as a grounding strap and is optional; it creates a distraction but can injure the player if done carelessly.

---

### M15 — THE LISTENERS' PATH

| Field | Implementation |
|---|---|
| Act and region | III / The Hollows, outer path |
| Duration | 14 min |
| Scene and level requirements | Cave mouth, Tide Keeper markers, resonant pockets, safe path, Choir challenge point, acoustic set pieces |
| Systems | Listen, navigation, stealth, hazard, dialogue |
| Objectives | Primary: find the Choir path. Primary: interpret the sound cues. Primary: avoid the resonant pockets. Primary: reach the challenge point. Primary: answer the Choir. |
| Triggers | `M15_CaveMouth`, `M15_Marker1`, `M15_Pocket`, `M15_Challenge`, `M15_Answer` |
| Dependencies | M14 complete, Gallery Page not yet required |
| Official assets placed | Wooden Crate (pilgrim stores), Military Radio (dead, carried) |
| NPCs and enemies | 2 Choir sentinels (non-hostile unless provoked); Cantor's voice |
| Dialogue and cinematics | Choir challenge chant; the Cantor's first words; the cave's resonance |
| Success condition | `M15_Answer` accepted and the player admitted to the settlement |
| Failure and recovery | A wrong answer turns the Choir hostile but does not close the mission; the player can retreat and try the listening route again |
| Save points | At the cave mouth, before the challenge |
| Test cases | T-M15-01 marker trail, T-M15-02 resonant pocket, T-M15-03 challenge answer, T-M15-04 hostile fallback |

**Implementation notes.** This is the mission where the Listen verb becomes mandatory. Wind, water and rock give three distinct cues, and the safe path is the one where all three agree. The resonant pockets are visualized as heat shimmer and heard as a low beat; entering one causes disorientation and injury, not death. The Choir challenge is answered by repeating a rhythm on the tuning fork, not by dialogue.

---

### M16 — THE CANTOR'S TERMS

| Field | Implementation |
|---|---|
| Act and region | III / Hollow Choir settlement, listening chamber |
| Duration | 18 min |
| Scene and level requirements | Settlement, damaged listening chamber, resonant marker, stolen page location, Cantor's platform, Counterweight antechamber |
| Systems | Dialogue, trust, puzzle, exploration, evidence |
| Objectives | Primary: hear the Cantor's terms. Primary: repair the resonant marker. Primary: recover the stolen page. Primary: choose a response. Optional: ask about the Counterweight. Optional: hear the Choir's history. |
| Triggers | `M16_Terms`, `M16_Marker`, `M16_Page`, `M16_Response`, `M16_Counterweight`, `M16_History` |
| Dependencies | M15 complete |
| Official assets placed | Wooden Crate (Choir stores), Military Radio (none) |
| NPCs and enemies | The Cantor, 2 Choir sentinels, Choir residents |
| Dialogue and cinematics | The Cantor's terms; the history of the Throat; the Counterweight reveal |
| Success condition | `M16_Response` resolves and the player is granted passage |
| Failure and recovery | Disrespectful responses lower trust and raise the price; the marker repair can be retried; the page can be stolen instead of earned |
| Save points | On entry, after the marker, before the response |
| Test cases | T-M16-01 marker repair, T-M16-02 page recovery, T-M16-03 dialogue branches, T-M16-04 Counterweight flag |

**Implementation notes.** The Cantor is not a monster and not a fool. The terms are concrete: repair the chamber, return the page, and speak to the Choir as people. The Counterweight is revealed here as a real machine, not a myth, and the `CounterweightKnown` flag is set whether or not the player asks. The Choir's history reframes the Silence Field as a wound, not a weapon.

---

### M17 — THE WATER UNDER STONE

| Field | Implementation |
|---|---|
| Act and region | III / The Hollows, lower passage and trade passage |
| Duration | 16 min |
| Scene and level requirements | Lower passage, old Meridian trade route, collapsed span, rising water, carved record, Warden disturbance, Gallery Page alcove |
| Systems | Cave traversal, light management, bridge, Listen, hazard, evidence |
| Objectives | Primary: follow the old route. Primary: cross the collapsed span. Primary: recover the Gallery Page. Primary: escape the rising water. Optional: read the carved record. Optional: recover Rusk's instrument. |
| Triggers | `M17_Lower`, `M17_Span`, `M17_Page`, `M17_Flood`, `M17_Escape`, `M17_Carving` |
| Dependencies | M16 complete |
| Official assets placed | Wooden Crate (survey team crate), Bridge (trade passage span), Military Radio (survey team set, optional) |
| NPCs and enemies | 2 Warden riflemen (disturbed team), Choir sentinel (neutral) |
| Dialogue and cinematics | The carved record voice-over; the flood cue; Rowan's realization about the Throat |
| Success condition | `M17_Escape` with the Gallery Page and the carved record logged |
| Failure and recovery | Drowning returns to the last dry ledge; the span can be crossed without the bridge at higher risk; the Page can be left and recovered later only if the flood is stopped |
| Save points | At the lower passage, after the Page, before the flood |
| Test cases | T-M17-01 span crossing, T-M17-02 Page recovery, T-M17-03 flood escape, T-M17-04 carved record |

**Implementation notes.** The rising water is a timed hazard that starts when the Page is lifted, not when the player enters, so the mission cannot be failed by exploration. The carved record is the campaign's clearest statement that the Throat is fragile and that the Tide Keepers knew. Rusk's instrument is optional corroboration for the ending and is easy to miss; it is placed on the return route, not the main path.

---

### M18 — THE COUPLING NICHE

| Field | Implementation |
|---|---|
| Act and region | III / The Hollows, trade passage niche |
| Duration | 16 min |
| Scene and level requirements | Concealed niche, acoustic alignment puzzle, three pins, resonance chamber, Lantern Page C, small speaker, stash route |
| Systems | Puzzle, carry, Listen, evidence, custody |
| Objectives | Primary: find the niche. Primary: solve the acoustic alignment. Primary: recover Component C. Primary: carry C to the Tideline Stash. Optional: play the Lantern Page. |
| Triggers | `M18_Niche`, `M18_Pins`, `M18_ComponentC`, `M18_Lantern`, `M18_Stash` |
| Dependencies | M17 complete |
| Official assets placed | Wooden Crate (niche supplies), Military Radio (speaker playback) |
| NPCs and enemies | No enemies; Noor's recorded voice |
| Dialogue and cinematics | Lantern Page C; Noor's recording: "Don't shout, Rowan." |
| Success condition | `M18_Stash` completes with C stored at Tideline |
| Failure and recovery | Wrong pin order resets the chamber; C can be dropped and damaged; the niche cannot be re-entered after C is removed |
| Save points | At the niche, after C, at the stash |
| Test cases | T-M18-01 pin puzzle, T-M18-02 component recovery, T-M18-03 carry route, T-M18-04 recording |

**Implementation notes.** The acoustic alignment uses three pins that must be set to the resonant frequencies of the chamber, discovered by listening to the room's response. C is heavy and high-fragility, so the carry route back to the stash is the mission's second half. Noor's recording is the first time the player hears her voice since M2, and it is deliberately short and unhelpful: she says one sentence and the speaker dies.

---

## E.4 ACT IV — THE PEOPLE WHO CONTROL THE SIGNAL

### M19 — THE DRY DOCK

| Field | Implementation |
|---|---|
| Act and region | IV / Wreck Harbor, dry dock and yard |
| Duration | 16 min |
| Scene and level requirements | Harbor gate, dry dock, cell racks, Kestrel's office, chandlery roof, dock drain, guard route, skiff channel |
| Systems | Dialogue, trust, stealth, trade, carry, faction fork |
| Objectives | Primary: enter the harbor. Primary: meet Kestrel. Primary: hear both offers. Primary: choose deal or heist. Optional: clear the Warden lien. Optional: map the guard rotation. |
| Triggers | `M19_Gate`, `M19_Kestrel`, `M19_DealOffer`, `M19_HeistOffer`, `M19_RouteChoice` |
| Dependencies | M18 complete, C at Tideline Stash |
| Official assets placed | Wooden Crate (dock crates), Military Radio (Kestrel's office set) |
| NPCs and enemies | Kestrel, Hal, 4 Harrow guards, 2 dogs (heist route); 2 Warden liaison officers (deal route) |
| Dialogue and cinematics | Kestrel's offer; Hal's quieter offer; the cell reveal |
| Success condition | `M19_RouteChoice` sets `DealRoute` or `HeistRoute` |
| Failure and recovery | Refusing both offers stalls the mission; the player can leave and return, but the cells remain guarded |
| Save points | At the gate, after the offers, on route choice |
| Test cases | T-M19-01 harbor entry, T-M19-02 Kestrel dialogue, T-M19-03 route choice, T-M19-04 cell inspection |

**Implementation notes.** The six cells are dead inventory that only Rowan values. Kestrel's deal is fair but costs a share of the rescue claim and a lien clearance; Hal's heist is quieter but risks the crew. The choice is recorded and persists into M20, M23 and M25. Neither route is evil; both have a cost. The player can inspect a cell and learn that it is a Meridian cell type that the Tower bank can accept.

---

### M20 — THE MANIFEST

| Field | Implementation |
|---|---|
| Act and region | IV / Wreck Harbor, Harbor Office and dock |
| Duration | 16 min |
| Scene and level requirements | Harbor Office, manifest lockbox, customs desk, roof route, drain route, skiff channel, cart road |
| Systems | Stealth, dialogue, evidence, carry, route planning |
| Objectives | Primary: get the cells out of the yard. Primary: get the manifest out of the office. Primary (deal): pass customs as a surveyor. Primary (heist): enter by roof and drain. Optional: copy the manifest instead of taking it. |
| Triggers | `M20_Start`, `M20_Customs`, `M20_Roof`, `M20_Drain`, `M20_Manifest`, `M20_CellsOut`, `M20_Escape` |
| Dependencies | M19 complete, route flag set |
| Official assets placed | Wooden Crate (manifest lockbox), Military Radio (harbor office set) |
| NPCs and enemies | Kestrel (deal), Hal (both), 4 Harrow guards, 2 dogs, 1 customs officer |
| Dialogue and cinematics | Customs exchange; Hal's warning; the manifest's first page |
| Success condition | `M20_Escape` with the cells and the manifest (or a copy) |
| Failure and recovery | A failed customs check turns the yard hostile; the heist alarm can be outrun; the manifest can be copied later only if the office is re-entered |
| Save points | On entry, after the manifest, before escape |
| Test cases | T-M20-01 customs route, T-M20-02 heist route, T-M20-03 manifest copy, T-M20-04 cells transport |

**Implementation notes.** The manifest is the campaign's factual spine: every wreck, every quiet window, every payment. The original is worth more than a copy because it carries signatures; the copy is enough for Partial Evidence. The cells leave on a skiff (quiet, tide-dependent) or a cart (fast, exposed). The route chosen here determines which ally helps in M25.

**Fallback acquisition (P-05).** If the manifest is lost, a bonded copy is obtainable from the Harbor Office copy desk before D12, or from Ostrander at M22 under an accepted truce. The rule and its costs are in Part 1 M20.1. Implementation must not create a second original: the copy sets `ManifestFallback = true` and `ManifestCopyValid = true`, leaves `ManifestOriginal = false`, and is Partial Evidence until the Ledger scan. With the M28 Ledger it satisfies Full Evidence exactly as the original does; the original and the copy are one evidence item and never provide duplicate credit. A copy that fails the bond, chain-of-custody or integrity check sets `ManifestCopyValid = false` and remains Partial Evidence. The route is single-attempt and closes when D12's window closes.

---

### M21 — THE SECOND STASH

| Field | Implementation |
|---|---|
| Act and region | IV / Tideline backcountry, cave-warehouse |
| Duration | 14 min |
| Scene and level requirements | Backcountry trail, cave-warehouse, separate shielded bays, drainage channel, supply crates, Miri and Isha argument |
| Systems | Custody, storage, dialogue, crafting, exploration |
| Objectives | Primary: receive B from Isha. Primary: move C from the first stash. Primary: store both safely. Primary: resolve the storage disagreement. Optional: find the folded note. |
| Triggers | `M21_Arrive`, `M21_BReceive`, `M21_CReceive`, `M21_StorageChoice`, `M21_Note` |
| Dependencies | M20 complete, B with Isha, C at Tideline |
| Official assets placed | Wooden Crate (stash crates), Military Radio (none) |
| NPCs and enemies | Isha, Miri, two porters; no enemies |
| Dialogue and cinematics | Miri and Isha argument; the note's discovery |
| Success condition | `M21_StorageChoice` sets `ComponentsSeparate` or `ComponentsTogether` |
| Failure and recovery | Either storage choice is valid; the choice changes M23's difficulty, not its availability |
| Save points | On arrival, after both components are stored |
| Test cases | T-M21-01 B handover, T-M21-02 C move, T-M21-03 storage choice, T-M21-04 note |

**Implementation notes.** Miri wants the components apart because a single fire or raid should not take both; Isha wants them together because one trip is safer than two. The drainage channel found here is the route used in M23. The folded note is Hal's duplicate ledger page and is the first hint that the manifest and the Ledger disagree.

---

### M22 — THE DINNER

| Field | Implementation |
|---|---|
| Act and region | IV / Tideline Camp safehouse |
| Duration | 16 min |
| Scene and level requirements | Safehouse table, kitchen, porch, Warden escort positions, Ostrander's field set, Operator Key visible |
| Systems | Dialogue, trust, evidence, social puzzle |
| Objectives | Primary: host the dinner. Primary: hear Ostrander's offer. Primary: hear Noor's intercepted transmission. Primary: respond. Optional: notice the Key. Optional: press Ostrander on the Ledger. |
| Triggers | `M22_Arrive`, `M22_Dinner`, `M22_Offer`, `M22_Transmission`, `M22_Response` |
| Dependencies | M21 complete |
| Official assets placed | Wooden Crate (kitchen stores), Military Radio (Ostrander's field set) |
| NPCs and enemies | Ostrander, Nuwan, Miri, Isha, Vask (outside), 2 Warden escorts |
| Dialogue and cinematics | The dinner conversation; Noor's three sentences; Ostrander cutting the feed |
| Success condition | `M22_Response` resolves and Ostrander leaves under truce |
| Failure and recovery | Violence at the table closes the Terms path but not the mission; the player can still proceed |
| Save points | On arrival, before the response |
| Test cases | T-M22-01 dinner dialogue, T-M22-02 Key observation, T-M22-03 transmission, T-M22-04 response branches |

**Implementation notes.** The dinner is also the social route to the M20.1 fallback: if the manifest was lost, an accepted truce lets the player ask Ostrander for the bonded copy. She grants it only when `ManifestOriginal = false`, and she prices it; the grant sets `ManifestFallback = true` and `ManifestCopyValid = true`. Refusing the truce closes this route.

Noor's transmission is intercepted, one-way and unanswerable. She does not know Rowan is listening. Ostrander cuts the feed because it is her network and she can. The Operator Key is visible on a chain and is the first physical proof of her authority. The dinner is a social puzzle: every line either preserves the truce or spends it.

---

### M23 — THE WITHDRAWAL

| Field | Implementation |
|---|---|
| Act and region | IV / Tideline approach and stash road |
| Duration | 16 min |
| Scene and level requirements | First stash, second stash, drainage channel, Warden sweep route, cart, skiff option, ambush positions |
| Systems | Custody, stealth, combat, carry, route planning |
| Objectives | Primary: respond to the Warden move. Primary: move B and C or defend the first stash. Primary: keep at least one component. Optional: use the drainage channel. Optional: avoid casualties. |
| Triggers | `M23_Alarm`, `M23_Choice`, `M23_Move`, `M23_Defend`, `M23_Abandon`, `M23_End` |
| Dependencies | M22 complete, storage choice set |
| Official assets placed | Wooden Crate (stash crates), Power Cable (drainage pump) |
| NPCs and enemies | 6 Warden riflemen, 1 breacher, 1 scout; Isha, Miri, porters |
| Dialogue and cinematics | Strand's ambiguous order; Vask's contradicting call; the component handoff |
| Success condition | `M23_End` with at least one component safe and the route to M24 open |
| Failure and recovery | Losing both components forces a retry from the checkpoint; losing one changes M26's calibration and the epilogue |
| Save points | At the alarm, after the choice, before the end |
| Test cases | T-M23-01 alarm, T-M23-02 move route, T-M23-03 defend route, T-M23-04 component loss |

**Implementation notes.** The order is deliberately ambiguous: Strand calls it a security sweep, Vask calls it a raid. The player's interpretation is expressed by action, not dialogue. The drainage channel from M21 determines whether the move route is dry and quiet or flooded and slow. This is the mission where the custody system costs something visible.

---

### M24 — THE ASH TRAIL

| Field | Implementation |
|---|---|
| Act and region | IV / Cinder Ridge, Ash Trail hut and trailhead |
| Duration | 16 min |
| Scene and level requirements | Exposed ridge climb, sealed survey cache, Ash Trail hut, trailhead, cart, wind VFX, patrol route |
| Systems | Climbing, carry, stamina, stealth, custody handoff |
| Objectives | Primary: climb the ridge. Primary: open the survey cache. Primary: recover Component D. Primary: carry D to the trailhead. Primary: hand C to Nuwan. Optional: read the survey note. |
| Triggers | `M24_Climb`, `M24_Cache`, `M24_ComponentD`, `M24_Descent`, `M24_Handoff` |
| Dependencies | M23 complete, C safe |
| Official assets placed | Wooden Crate (survey cache), Bridge (ridge span) |
| NPCs and enemies | Nuwan, two porters; 3 Warden riflemen on the ridge |
| Dialogue and cinematics | Nuwan's handoff; the survey note; the wind |
| Success condition | `M24_Handoff` completes with D on Rowan and C with Nuwan |
| Failure and recovery | D can be dropped on the descent; wind gusts can knock the player down; the cache can be reopened if D is left |
| Save points | At the ridge base, at the cache, at the trailhead |
| Test cases | T-M24-01 ridge climb, T-M24-02 cache, T-M24-03 D carry, T-M24-04 handoff |

**Implementation notes.** D is medium-fragility and heavy; the descent is the hard part. The player cannot assign D to a porter: custody is fixed. C goes onward with Nuwan because the Tower needs it before the reunion. The ridge span uses the official bridge asset and is the first place where wind affects traversal.

---

### M25 — THE RIDGE LINE

| Field | Implementation |
|---|---|
| Act and region | IV / Cinder Ridge and Switchyard |
| Duration | 16 min |
| Scene and level requirements | Ridge road, Switchyard transformers, three breaker routes, defensive positions, cell carts, Tower road |
| Systems | Carry, logistics, stealth, combat, power routing, faction support |
| Objectives | Primary: move six cells across the ridge. Primary: reach the Switchyard. Primary: route power to charger, masts or cut. Primary: commit the ally contingent. Optional: keep all six cells intact. |
| Triggers | `M25_Start`, `M25_Convoy`, `M25_Switchyard`, `M25_PowerChoice`, `M25_AllyCommit` |
| Dependencies | M24 complete, faction trust values |
| Official assets placed | Wooden Crate (cell crates), Bridge (ridge span), Military Radio (convoy set) |
| NPCs and enemies | Isha, Nuwan, Kestrel or the Cantor (variable), Vask (radio); 6 Warden riflemen, 2 breachers |
| Dialogue and cinematics | The ally arrival; the Switchyard choice; Vask's warning |
| Success condition | `M25_AllyCommit` and `M25_PowerChoice` set, cells at the Tower road |
| Failure and recovery | A lost cart can be redistributed by hand; a wrong power route can be changed before M29; combat losses reduce the ally contingent |
| Save points | At the ridge start, at the Switchyard, after the choice |
| Test cases | T-M25-01 cell transport, T-M25-02 Switchyard, T-M25-03 power route, T-M25-04 ally contingent |

**Implementation notes.** No one carries more than one cell on foot; the carts carry two each and the last slope is a hand-to-hand chain. The Switchyard choice sets `PowerToCharger`, `PowerToMasts` or `PowerCut`, which determines M29's charge rate and whether Oversight is possible. The ally who arrives depends on the highest trust faction; if none is high enough, the player moves the cells alone and M29 is harder.

---

### M26 — THE REUNION

| Field | Implementation |
|---|---|
| Act and region | IV / Lumen Station and Cormorant Tower |
| Duration | 19 min |
| Scene and level requirements | Service funicular, Lumen dormitory, Resonance Lab, transmitter hall, coupling vault, bank room, diagnostic loop, dummy load |
| Systems | Dialogue, installation, puzzle, energy model, custody, exploration |
| Objectives | Primary: enter Lumen. Primary: find Noor. Primary: install B and C. Primary: run the 13 QU diagnostic. Primary: hear Noor's plan. Optional: read Rusk's notes. |
| Triggers | `M26_Funicular`, `M26_Noor`, `M26_InstallB`, `M26_InstallC`, `M26_Diagnostic`, `M26_Plan` |
| Dependencies | M25 complete, B and C delivered |
| Official assets placed | Wooden Crate (Lumen supply crate), Power Cable (charger feed), Military Radio (Lumen set) |
| NPCs and enemies | Noor, six Lumen staff, Vask (radio); no enemies inside |
| Dialogue and cinematics | The reunion; the diagnostic; Noor's explanation of the Retune Model |
| Success condition | `M26_Diagnostic` completes with the bank still at 0 QU |
| Failure and recovery | A damaged B adds calibration steps; a failed diagnostic can be retried; the charger must remain off |
| Save points | On entry, after the reunion, before the diagnostic |
| Test cases | T-M26-01 reunion, T-M26-02 B install, T-M26-03 C install, T-M26-04 diagnostic isolation |

**Implementation notes.** The diagnostic draws 13 QU from the Dam service feed through an isolated sense loop and a dummy load rated 15 QU. The bank stays at 0 QU and the charger breaker is open, locked and tagged. Noor removes the handle before the sweep; if the handle is in place the sweep will not arm. The bank meter is read-only in this mission and must read 0 before, during and after; no charge may be credited to the bank by the sweep (Part 1 §J.2.8). This is the mission's mechanical proof that the bank is empty and that the final charge is still ahead. Noor is alive, angry and competent; she does not embrace Rowan.

---

### M27 — THE MAST HEAD

| Field | Implementation |
|---|---|
| Act and region | IV / Cormorant Tower, exterior and mast head |
| Duration | 16 min |
| Scene and level requirements | Tower exterior ladders, service platforms, mast head, wind zones, D socket, seven feed indicators |
| Systems | Climbing, carry, stamina, installation, weather |
| Objectives | Primary: climb the Tower. Primary: haul D up the last ladder. Primary: seat D at the mast head. Primary: verify seven feeds. Optional: look at the island from the head. |
| Triggers | `M27_Climb`, `M27_Haul`, `M27_SeatD`, `M27_Feeds`, `M27_View` |
| Dependencies | M26 complete, D on Rowan |
| Official assets placed | Wooden Crate (tower supplies), Power Cable (mast feed) |
| NPCs and enemies | Noor (radio), 2 Warden scouts on the ground |
| Dialogue and cinematics | Noor's feed check; the mast head view; the wind |
| Success condition | `M27_Feeds` confirms seven masts addressable |
| Failure and recovery | A dropped D damages it; wind can knock the player from a ladder; the climb can be retried from the last platform |
| Save points | At the tower base, at the mast head |
| Test cases | T-M27-01 climb, T-M27-02 haul, T-M27-03 seat D, T-M27-04 feed verification |

**Implementation notes.** D is the part that turns seven separate masts into one array. Before installation, the tuning room can address the masts as a group; after, each mast can be addressed individually, which is what makes the mast-count trade legible in M29 and M30. The wind is the mission's antagonist; the player must time the last ladder between gusts.

---

### M28 — THE LEDGER

| Field | Implementation |
|---|---|
| Act and region | IV / Lumen records vault |
| Duration | 18 min |
| Scene and level requirements | Vault door, three partitions, Operations console, Wreck Accounting terminal, Retune Model hidden copy, custody console |
| Systems | Puzzle, evidence, dialogue, custody, decision |
| Objectives | Primary: open Operations. Primary: open Wreck Accounting. Primary: open the Retune Model. Primary: read the accounting. Primary: choose custody. Optional: confront Ostrander remotely. |
| Triggers | `M28_Vault`, `M28_Operations`, `M28_Accounting`, `M28_Retune`, `M28_Custody` |
| Dependencies | M27 complete |
| Official assets placed | Wooden Crate (records stores), Military Radio (Ledger terminal audio) |
| NPCs and enemies | Noor; Ostrander on radio; no enemies |
| Dialogue and cinematics | The Ledger readout; Ostrander's call; Noor's confession |
| Success condition | `M28_Custody` sets `CustodyTidewatch`, `CustodyNoor`, `CustodyOstrander` or `CustodyPSN` |
| Failure and recovery | A failed bypass can be retried; the Ledger cannot be destroyed; leaving without custody defaults to Tidewatch |
| Save points | On entry, after each partition, before custody |
| Test cases | T-M28-01 Operations, T-M28-02 Accounting bypass, T-M28-03 Retune Model, T-M28-04 custody choice |

**Implementation notes.** The Wreck Accounting partition requires Ostrander's authority or a physical bypass; the bypass is a two-stage puzzle using the manifest and Hal's duplicate page. The Retune Model is built on Dr. Emilia Rusk's 1997 model, extended by Noor, and is hidden in a second copy; the header names Rusk. The custody choice does not change the transmission; it changes who owns the record afterwards. The Core itself never leaves Lumen.

---

### D12 — THE QUIET WINDOW

| Field | Implementation |
|---|---|
| Act and region | IV / Cormorant Tower, tuning room and bank room |
| Duration | 12 min, separate from the 486-minute total |
| Scene and level requirements | Tuning room, seven feeds, bank meter at zero, charger breaker, frame path console, Counterweight decision board, window clock |
| Systems | Energy model, frame selection, Counterweight, commitment |
| Objectives | Primary: complete the pre-charge checklist. Primary: select the frame path. Primary: decide the Counterweight. Primary: arm the charger. |
| Triggers | `D12_Open`, `D12_Checklist`, `D12_FramePath`, `D12_Counterweight`, `D12_Arm`, `D12_Close` |
| Dependencies | M28 complete, custody set |
| Official assets placed | Power Cable (charger feed), Military Radio (window clock) |
| NPCs and enemies | Noor; Vask on radio; no enemies |
| Dialogue and cinematics | Noor's checklist; the window closing; the storm arriving |
| Success condition | `D12_Arm` fires before the clock reaches zero |
| Failure and recovery | Missing the window aborts the ending and returns to M28's save; the player can retry D12 |
| Save points | At the window open, before arming |
| Test cases | T-D12-01 checklist, T-D12-02 frame path, T-D12-03 Counterweight, T-D12-04 arm timing |

**Implementation notes.** The pre-charge checklist includes an evidence confirmation. If no qualifying manifest evidence is held (no original and no verified bonded copy), the console reports the bonded-copy route one last time and states that Handover will be unavailable after the breaker closes. A verified bonded copy is reported as Full Evidence eligible with the Ledger. The route closes with the window.

D12 is the point of no return. The charger is armed here and cannot be disarmed without aborting the ending. The window is real time: twelve minutes, in the afternoon, ending as the light turns gold. M29 begins at dusk. The Counterweight decision is made here but executed in M30 Part A. The player sees the full energy arithmetic on the console for the first time.

---

## E.5 ACT V — ONE LAST CHANCE

### M29 — THE LONG NIGHT

| Field | Implementation |
|---|---|
| Act and region | V / Cinder Ridge and Cormorant Tower |
| Duration | 28 min |
| Scene and level requirements | Charger room, bank room, ridge defences, tower stair, gate, three defensive lines, thermal vents, coolant reserve |
| Systems | Combat, stealth, survival, energy management, ally command, defence |
| Objectives | Primary: charge the bank to the frame target. Primary: hold the Tower. Primary: keep the charger alive. Optional: accept Strand's surrender. Optional: keep the coolant reserve. |
| Triggers | `M29_Ramp`, `M29_Wave1`, `M29_Wave2`, `M29_Wave3`, `M29_Thermal`, `M29_Strand`, `M29_ChargeComplete` |
| Dependencies | D12 armed, power route set, ally contingent set |
| Official assets placed | Power Cable (charger), Wooden Crate (defence stores), Military Radio (command net) |
| NPCs and enemies | Noor, Vask, Isha, Nuwan, Kestrel or Cantor, Miri; 8 Warden riflemen, 2 breachers, 1 leader |
| Dialogue and cinematics | Vask's attempt to talk the assault down; Strand's surrender; the bank reaching target |
| Success condition | `M29_ChargeComplete` at or above the frame target |
| Failure and recovery | A bank shortfall does not end the campaign; it forces a retry of M30 Part C's power phase. A destroyed charger is a mission retry. |
| Save points | At the ramp start, after each wave, before the charge completes |
| Test cases | T-M29-01 charging, T-M29-02 wave defence, T-M29-03 thermal event, T-M29-04 surrender |

**Implementation notes.** The charge rate depends on the Switchyard choice: charger route is fast, masts route is slower but keeps Oversight available, cut route is fastest but closes Oversight. Thermal events force venting, which loses charge; the coolant reserve absorbs one event. Vask can end the assault early if the player has kept him alive and has not killed Wardens indiscriminately. Strand's surrender is possible only on the non-lethal path.

---

### M30 — ONE LAST CHANCE

| Field | Implementation |
|---|---|
| Act and region | V / The Hollows, Lumen Station and Cormorant Tower |
| Duration | 45 min total: Part A 10, Part B 8, Part C 27 |
| Scene and level requirements | Throat Shaft, Listeners' Gallery, Counterweight chamber, Lumen Core, operator desk, tuning room, frame console, receipt printer |
| Systems | All systems; the mission is the convergence |
| Objectives | Part A: arm the Counterweight if ordered. Part B: take the Core and choose the mode. Part C: assemble the frame, fire the burst, receive the acknowledgement. |
| Triggers | `M30A_Start` through `M30C_Ack` |
| Dependencies | M29 charge at or above target, D12 commitment, custody set |
| Official assets placed | All four official assets appear across the three parts |
| NPCs and enemies | Noor, Ostrander, Vask, the Cantor, the Choir (if allied), Warden remnants |
| Dialogue and cinematics | The reunion payoff, the Core standoff, the final transmission, four ending cinematics |
| Success condition | A completed burst and a PSN acknowledgement in every ending |
| Failure and recovery | Part C's power phase can be retried; the frame console refuses an illegal frame without penalty; the mission never returns to the menu on failure |
| Save points | At each part boundary, before the burst |
| Test cases | T-M30-01 Part A, T-M30-02 Part B, T-M30-03 Part C, T-M30-04 all endings |

#### M30 Part A — THE GALLERY

| Field | Implementation |
|---|---|
| Duration | 10 min |
| Scene and level requirements | Throat Shaft descent, Gallery threshold, Choir positions, Counterweight mechanism, three arming stages |
| Systems | Traversal, stealth, dialogue, mechanism puzzle |
| Objectives | Primary: descend the shaft. Primary: pass the Choir. Primary: arm the Counterweight. Optional: hear the Cantor's blessing. |
| Triggers | `M30A_Shaft`, `M30A_Choir`, `M30A_Arm1`, `M30A_Arm2`, `M30A_Arm3`, `M30A_Done` |
| Dependencies | D12 Counterweight decision = armed |
| Official assets placed | Bridge (shaft span), Wooden Crate (gallery stores) |
| NPCs and enemies | The Cantor, 2 Choir sentinels |
| Dialogue and cinematics | The Cantor's terms; the Counterweight engaging |
| Success condition | `M30A_Done` with the Counterweight armed |
| Failure and recovery | A hostile Choir can be avoided or fought; a wrong arming order resets the mechanism |
| Save points | At the shaft top, at the Gallery |
| Test cases | T-M30A-01 descent, T-M30A-02 Choir passage, T-M30A-03 arming, T-M30A-04 skip when not ordered |

#### M30 Part B — THE CORE

| Field | Implementation |
|---|---|
| Duration | 8 min |
| Scene and level requirements | Lumen Core, operator desk, Key slot, three mode consoles, Ostrander's position, Warden remnants |
| Systems | Dialogue, authority, custody, combat or social resolution |
| Objectives | Primary: reach the Core. Primary: confront Ostrander. Primary: choose Hostile, Terms or Open Mode. Primary: confirm custody. |
| Triggers | `M30B_Core`, `M30B_Ostrander`, `M30B_ModeChoice`, `M30B_Custody`, `M30B_Done` |
| Dependencies | Part A resolved or skipped by decision |
| Official assets placed | Military Radio (Core audio), Power Cable (Core feed) |
| NPCs and enemies | Ostrander, 2 Warden loyalists, Vask; Noor (radio from the tuning room) |
| Dialogue and cinematics | The standoff; Noor on radio from the tuning room; the Key turn; the mode confirmation |
| Success condition | `M30B_Done` sets the mode and custody |
| Failure and recovery | Violence closes Open Mode but not the mission; the player can still transmit Hostile |
| Save points | On entry, before the mode choice |
| Test cases | T-M30B-01 standoff, T-M30B-02 Key, T-M30B-03 mode gates, T-M30B-04 custody confirmation |

#### M30 Part C — THE BURST

| Field | Implementation |
|---|---|
| Duration | 27 min |
| Scene and level requirements | Tuning room, frame console, seven feed indicators, bank meter, receipt printer, PSN acknowledgement audio |
| Systems | Frame assembly, energy, tuning, signature, burst, acknowledgement |
| Objectives | Primary: power the console. Primary: assemble a legal frame. Primary: authenticate. Primary: fire. Primary: receive the acknowledgement. |
| Triggers | `M30C_Power`, `M30C_Frame`, `M30C_Auth`, `M30C_Burst`, `M30C_Ack`, `M30C_Ending` |
| Dependencies | Part B mode set, bank charged |
| Official assets placed | Military Radio (acknowledgement), Power Cable (console feed) |
| NPCs and enemies | Noor, allies; Warden remnants outside |
| Dialogue and cinematics | The frame count; the burst; the acknowledgement; the ending cinematic |
| Success condition | `M30C_Ack` and the ending resolves by the ending resolution order in Part 1 |
| Failure and recovery | An undercharged bank retries the power phase; an illegal frame is refused without penalty; a wrong ending gate falls through the resolution order |
| Save points | At Part C start, before the burst |
| Test cases | T-M30C-01 power, T-M30C-02 frame assembly, T-M30C-03 burst, T-M30C-04 four endings |

**Implementation notes for M30.** The three parts are one mission with three save boundaries. Part A is skipped entirely if the Counterweight was not ordered at D12; the game does not punish the skip. Part B is the only place where Open Mode can be selected, and the console shows which gates are met and which are not, without revealing hidden flags. Part C is the frame console tutorial completed: the player assembles a frame they have been learning about since M6, and the console refuses any total that is not 64 symbols and 384 bits.

---

## E.6 Matrix coverage check

| Act | Missions | Entries | Test IDs |
|---|---|---|---|
| I | M1–M6 | 6 | 24 |
| II | M7–M12 | 6 | 24 |
| III | M13–M18 | 6 | 24 |
| IV | M19–M28 plus D12 | 10 plus 1 | 44 |
| V | M29–M30 | 2 | 8 plus 12 part tests |
| **Total** | **30 plus D12** | **31** | **136** |

Every entry has all fourteen fields. Every mission has at least four test cases. Every component, custody change and ending gate named in Part 1 appears in at least one row.

---

*End of §E*
# §F. ENVIRONMENT PRODUCTION

## F.0 Design intent

The island is the second antagonist and the first character. It must read as a real place with geology, weather and history, not as a set of mission corridors. At the same time, every region must be buildable by a small team, streamable on an Intel MacBook Pro and legible to a player who has no quest arrow.

Three rules govern environment production:

1. **Geology first.** Every region's shape comes from a plausible physical process: volcanic ridge, eroded coast, drowned valley, karst cave.
2. **One landmark per sense.** Each region has a skyline landmark, a sound landmark and a colour landmark.
3. **Authored, not generated.** Terrain may be sculpted procedurally, but every mission space is hand-finished and validated against §E.

---

## F.1 World layout

### F.1.1 Island schematic

The island is 22 km north–south and 14 km east–west, with 214 km² of land and a 70.3 km² playable envelope. The playable envelope is a connected band running from the southwest coast, through the central highlands, to the northern tower plateau.

```
                    NORTH
        ┌──────────────────────────────┐
        │  Silverfall Dam   Meridian   │
        │       ▲            Annex     │
        │       │              ▲       │
        │  Cinder Ridge ─── Lumen ── Tower
        │       ▲              ▲       │
        │  Wreck Harbor    Greenroof   │
        │       ▲           Jungle     │
        │  Wreck Coast ── Tideline     │
        └──────────────────────────────┘
                    SOUTH
```

### F.1.2 Region table

| Region | Area km² | Elevation m | Dominant surface | Landmark | Act |
|---|---|---|---|---|---|
| Wreck Coast | 6.2 | 0–120 | Sand, basalt, wreck metal | The broken tail fin | I |
| Tideline Camp | 1.4 | 5–30 | Sand, timber, thatch | The water tower | I |
| Greenroof Jungle | 28.0 | 40–340 | Jungle floor, mud, roots | The green canopy ridge | II |
| Silverfall Dam | 4.8 | 180–260 | Concrete, wet rock | The dam wall and spillway | II |
| Meridian Annex | 3.6 | 120–210 | Concrete, glass, moss | The annex dome | II |
| Wreck Harbor | 2.9 | 0–40 | Wet concrete, rust, timber | The crane | IV |
| The Hollows | 9.1 | −40–160 | Limestone, water, crystal | The resonant gallery | III |
| Cinder Ridge | 11.4 | 240–480 | Ash, scree, basalt | The switchyard pylons | IV |
| Lumen Station | 2.1 | 300–340 | Concrete, glass, snow | The resonance dish | IV |
| Cormorant Tower | 0.8 | 340–440 | Rock, steel, cloud | The 96 m tower | IV–V |
| **Total** | **70.3** | | | | |

### F.1.3 Travel times on foot

| Route | Distance | Time at walk | Notes |
|---|---|---|---|
| Crash site to Tideline | 2.4 km | 18 min | Coast path |
| Tideline to Greenroof rim | 4.1 km | 31 min | Jungle trail |
| Greenroof rim to Dam | 3.2 km | 24 min | Ridge switchbacks |
| Dam to Annex | 1.8 km | 14 min | Service road |
| Annex to Harbor | 5.6 km | 42 min | Coast road |
| Harbor to Ridge base | 4.4 km | 33 min | Switchyard road |
| Ridge base to Lumen | 3.0 km | 22 min | Funicular or stair |
| Lumen to Tower | 1.2 km | 9 min | Service path |
| Hollows entrance to Gallery | 1.9 km | 22 min | Cave route |

Times are walking estimates at 2.2 m/s with no load. They are `[ESTIMATE]`, not measurements. Missions use scripted travel compression where the Part 1 duration requires it.

### F.1.4 Acceptance criteria

| # | Criterion |
|---|---|
| F1-AC-01 | Every region is reachable on foot from the crash site |
| F1-AC-02 | Region areas sum to 70.3 km² |
| F1-AC-03 | Every region has a skyline, sound and colour landmark |
| F1-AC-04 | No region boundary is an invisible wall |

---

## F.2 Streaming and world partition

### F.2.1 Partition model

| Level | Unit | Size | Loaded by |
|---|---|---|---|
| World | Persistent core | — | Always |
| Region | 10 region scenes | 0.8–28 km² | Proximity and mission |
| Tile | Terrain tile | 512 × 512 m | Distance and view |
| Sector | Foliage and prop sector | 128 × 128 m | Distance and occlusion |
| Cell | Gameplay cell | 32 × 32 m | Mission state |

### F.2.2 Streaming rules

1. The persistent core holds the player, weather, time, audio buses, UI and save system.
2. A region scene loads additively when the player is within 300 m of its boundary or when a mission requires it.
3. No more than two region scenes are loaded at once, except during a scripted transition.
4. Terrain tiles load within 1.2 km and unload beyond 1.6 km, with hysteresis.
5. Foliage sectors load within 250 m and unload beyond 350 m.
6. A loading screen is permitted only at act transitions and on first load; traversal between regions is seamless.
7. Streaming is asynchronous and budgeted; a frame may not stall for more than 4 ms on streaming.

### F.2.3 Streaming budget

| Resource | Budget |
|---|---|
| Region scenes loaded | 2 |
| Terrain tiles loaded | 9 |
| Foliage sectors loaded | 64 |
| Async load budget | 4 ms per frame |
| Memory reserve | 512 MB `[TARGET]` |
| Unload grace | 2 s |

### F.2.4 Acceptance criteria

| # | Criterion |
|---|---|
| F2-AC-01 | Walking the full island route never shows a loading screen |
| F2-AC-02 | No region transition exceeds the 4 ms streaming budget |
| F2-AC-03 | Unloading never removes a mission-critical object |
| F2-AC-04 | A save during streaming restores the correct region |

---

## F.3 Terrain

### F.3.1 Heightfield

| Property | Value |
|---|---|
| Base resolution | 4096 × 4096 |
| Base texel size | 4 m |
| Playable tile resolution | 1024 × 1024 at 1 m |
| Height range | −60 m to 520 m |
| Terrain layers | 8 |
| Holes | Supported for caves and shafts |

### F.3.2 Terrain layers

| Layer | Surface | Where |
|---|---|---|
| Basalt | Dark rock | Coast, ridge |
| Sand | Beach and dune | Wreck Coast, Tideline |
| Jungle floor | Leaf litter and mud | Greenroof |
| Wet rock | Slick limestone | Hollows, dam |
| Ash | Grey volcanic soil | Cinder Ridge |
| Concrete | Facility aprons | Annex, dam, harbor, Lumen |
| Snow | High plateau | Lumen, Tower |
| Riverbed | Gravel and silt | Streams, spillway |

### F.3.3 Sculpting rules

1. Coastlines are eroded, not extruded: cliffs have talus, beaches have berms.
2. Ridges follow a single dominant direction with secondary fractures.
3. The Tower plateau is a distinct geological block, not a hill.
4. The Throat is a vertical karst shaft, not a tunnel; its walls are water-sculpted.
5. Every mission space is flattened or terraced only where a structure requires it.
6. No terrain normal is left unbroken across a 50 m span; large flat areas receive detail meshes.

### F.3.4 Acceptance criteria

| # | Criterion |
|---|---|
| F3-AC-01 | No terrain seam is visible at a tile boundary |
| F3-AC-02 | Every playable slope has a walkable or climbable state |
| F3-AC-03 | Caves have no light leak from the heightfield |
| F3-AC-04 | Terrain collision matches visual terrain within 0.15 m |

---

## F.4 Jungle

### F.4.1 Foliage palette

| Type | Species analogue | Height | LODs | Collision |
|---|---|---|---|---|
| Canopy tree A | Banyan-like | 18–26 m | 4 | Trunk capsule |
| Canopy tree B | Palm-like | 12–18 m | 4 | Trunk capsule |
| Understory tree | Fern tree | 4–8 m | 3 | None |
| Bush | Broadleaf | 1–2 m | 2 | None |
| Fern | Ground fern | 0.4–1 m | 2 | None |
| Grass | Tall grass | 0.3–0.8 m | 1 | None |
| Vine | Hanging | 2–10 m | 2 | None |
| Root | Buttress | 0.5–2 m | 2 | Box |

### F.4.2 Density targets

| Zone | Trees per hectare | Bushes per hectare | Visible instances |
|---|---|---|---|
| Dense jungle | 180 | 400 | 18,000 |
| Trail edge | 60 | 150 | 6,000 |
| Clearing | 12 | 40 | 1,200 |
| Ridge scrub | 20 | 60 | 2,000 |

The 28 km² jungle is not fully populated at runtime. Distant canopy is an impostor layer; mid-distance is billboard clusters; near foliage is instanced meshes. The player never sees the transition because the canopy closes overhead.

### F.4.3 Rules

1. Foliage never blocks a required route; it may obscure it.
2. Foliage does not cast real-time shadows beyond 40 m; baked shadow is used instead.
3. Wind is a global shader parameter with per-instance phase.
4. Cutting foliage is limited to specific mission props; the jungle is not destructible.
5. Climbing is allowed only on authored trees with a marked route.

### F.4.4 Acceptance criteria

| # | Criterion |
|---|---|
| F4-AC-01 | Dense jungle holds the visible-instance budget |
| F4-AC-02 | No required route is blocked by foliage |
| F4-AC-03 | Canopy transition is invisible at the impostor boundary |
| F4-AC-04 | Wind does not cause visible popping |

---

## F.5 Coast, beaches and water

### F.5.1 Beach profile

| Zone | Width | Surface | Behaviour |
|---|---|---|---|
| Surf | 8–20 m | Wet sand | Foam, tide line |
| Berm | 10–30 m | Dry sand | Footprints, wind |
| Dune | 20–60 m | Sand and grass | Shelter, cover |
| Cliff | 10–80 m | Basalt | Climb routes |

### F.5.2 Water

| Body | Type | Depth | Behaviour |
|---|---|---|---|
| Ocean | Open | 0–40 m | Tide, waves, rip currents |
| Lagoon | Sheltered | 0–3 m | Calm, warm |
| River | Flow | 0.3–2 m | Current, crossings |
| Reservoir | Still | 0–18 m | Dam, spillway |
| Flooded ward | Interior | 0–2 m | Rising water |
| Cave pool | Still | 0–4 m | Cold, dark |

### F.5.3 Water rules

1. Water uses a single URP shader with variants for ocean, river, still and cave.
2. Shoreline foam is a screen-space depth effect, not a particle system.
3. Swimming is allowed in water deeper than 1.2 m; wading below that.
4. Rip currents push the player and are telegraphed by surface streaks.
5. Tide changes are scripted per mission, not simulated continuously.
6. Underwater visibility is short and audio is filtered; the player cannot fight underwater.

### F.5.4 Acceptance criteria

| # | Criterion |
|---|---|
| F5-AC-01 | Shoreline has no hard seam between water and sand |
| F5-AC-02 | Swimming and wading transition without a pop |
| F5-AC-03 | Rip currents are visible before they are felt |
| F5-AC-04 | Tide state is consistent with mission scripting |

---

## F.6 Rivers, dams and spillways

### F.6.1 River system

| River | Length | Source | Outlet |
|---|---|---|---|
| Silverfall | 6.4 km | Ridge springs | Dam reservoir |
| Greenroof | 4.1 km | Basin rain | South coast |
| Ash | 2.8 km | Cinder Ridge | West coast |
| Hollow | 1.6 km | Cave spring | Underground sump |

Rivers are spline-based meshes with flow maps, not simulated fluid. Crossings are authored: ford, log, bridge, rope.

### F.6.2 Dam structure

| Element | Dimension | Function |
|---|---|---|
| Wall | 180 m long, 42 m high | Reservoir |
| Spillway | 60 m wide | Overflow, M9 puzzle |
| Service gallery | 3 m × 2.4 m | Component A |
| Control annex | 24 m × 12 m | M10 |
| Relay house | 6 m × 4 m | Dam relay |

### F.6.3 Acceptance criteria

| # | Criterion |
|---|---|
| F6-AC-01 | Every river crossing has a visible affordance |
| F6-AC-02 | The dam's water level matches the mission state |
| F6-AC-03 | The spillway puzzle's three states are readable from the catwalk |
| F6-AC-04 | No river flow pushes the player into geometry |

---

## F.7 Caves and the Hollows

### F.7.1 Cave kit

| Module | Size | Use |
|---|---|---|
| Passage straight | 3 × 3 × 8 m | Routes |
| Passage bend | 3 × 3 × 8 m | Turns |
| Chamber small | 8 × 6 × 6 m | Encounters |
| Chamber large | 18 × 14 × 12 m | Gallery, settlement |
| Shaft | 4 m diameter, 10–30 m | Vertical |
| Water pool | 6 × 6 m | Hazards |
| Crystal cluster | 1–3 m | Landmarks, light |
| Rubble pile | 2–5 m | Blocked routes |

### F.7.2 Lighting

Caves are lit by three sources: daylight shafts, bioluminescent crystal, and the player's lantern. No cave is lit by an invisible ambient light. Darkness is real; the lantern is a resource.

### F.7.3 Acoustics

The Hollows are the game's audio showcase. Each chamber has a reverb profile and a resonance frequency. The resonance frequency is gameplay: the tuning-fork challenge in M15 and the resonance-pin puzzle in M18 use it.

| Chamber | Reverb | Resonance |
|---|---|---|
| Outer passage | 1.2 s | 90 Hz |
| Settlement | 2.4 s | 120 Hz |
| Gallery | 4.0 s | 60 Hz |
| Lower passage | 1.8 s | 75 Hz |
| Coupling niche | 3.2 s | 110 Hz |

### F.7.4 Acceptance criteria

| # | Criterion |
|---|---|
| F7-AC-01 | No cave has light leaking through geometry |
| F7-AC-02 | Every chamber's reverb matches its size |
| F7-AC-03 | The resonance frequency is audible and usable |
| F7-AC-04 | The lantern is required, not decorative |

---

## F.8 Facilities and structures

### F.8.1 Modular kits

| Kit | Owner | Modules | Used in |
|---|---|---|---|
| Meridian concrete | Meridian | Walls, floors, stairs, doors, vents | Annex, dam, Lumen, Tower base |
| Warden field | Warden Corps | Barricades, tents, checkpoints, towers | M4, M14, M25, M29 |
| Harrow salvage | Harrow | Scaffold, crane, dry dock, containers | Harbor |
| Driftward timber | Driftward | Stilts, thatch, walkways, water tower | Tideline |
| Choir stone | Hollow Choir | Carved walls, platforms, lanterns | Hollows |
| Tide Keeper marker | Precursor | Carved stones, wave marks | Coast, Hollows |

### F.8.2 Structure budget

| Structure | Triangles `[TARGET]` | Materials | Collision |
|---|---|---|---|
| Small hut | 3,000 | 2 | Convex |
| Meridian room | 8,000 | 4 | Mesh |
| Dam wall | 20,000 | 3 | Mesh |
| Tower | 45,000 | 5 | Mesh plus capsule |
| Mast | 12,000 | 3 | Capsule |
| Crane | 18,000 | 4 | Mesh |

### F.8.3 Rules

1. Interiors are built as rooms, not as hollow shells; ceilings and back faces exist.
2. Every door has a frame, a threshold and a collision proxy.
3. Every structure has an interior light probe and an exterior lightmap UV.
4. No structure is scaled non-uniformly after UV baking.
5. Modular pieces snap to a 0.5 m grid.

### F.8.4 Acceptance criteria

| # | Criterion |
|---|---|
| F8-AC-01 | Every interior is sealed against weather |
| F8-AC-02 | Every door is operable or explicitly sealed |
| F8-AC-03 | Modular pieces align without gaps at 0.5 m |
| F8-AC-04 | Structure budgets are met or an exception is approved |

---

## F.9 Traversal network

### F.9.1 Route types

| Type | Speed | Stamina | Risk |
|---|---|---|---|
| Trail | Walk | None | Low |
| Scramble | Climb | 8/s | Medium |
| Ladder | Climb | 4/s | Low |
| Rope | Climb | 6/s | Medium |
| Zipline | Ride | None | Low |
| Funicular | Ride | None | None |
| Throat shaft | Climb and hoist | 10/s | High |
| Swim | Swim | 6/s | Medium |
| Ford | Wade | None | Low |

### F.9.2 Connectivity rules

1. Every region has at least two exits.
2. Every mission route has a fallback if its primary traversal is blocked.
3. No traversal route requires a tool the player cannot have at that point.
4. Ziplines and funiculars are one-way unless authored otherwise.
5. The Tower has three routes: stair, service ladder, exterior climb.

### F.9.3 Acceptance criteria

| # | Criterion |
|---|---|
| F9-AC-01 | No region is a dead end |
| F9-AC-02 | Every mission route has a fallback |
| F9-AC-03 | No route requires a future tool |
| F9-AC-04 | One-way routes are telegraphed before commitment |

---

## F.10 Lighting

### F.10.1 Lighting model

| Type | Technique | Used for |
|---|---|---|
| Sun and moon | Directional, real-time shadow | Exterior |
| Sky | Physically based skybox | All exterior |
| Static interiors | Baked lightmaps | Facilities, caves |
| Dynamic objects | Adaptive Probe Volumes | Characters, props |
| Local lights | Point and spot, mixed | Lamps, fires, crystals |
| Emissive | Bloom, no shadow | Screens, signs, crystals |
| Volumetrics | Height fog, light shafts | Jungle, caves, Tower |

### F.10.2 Lighting rules

1. No more than one real-time shadow-casting directional light.
2. No more than 8 real-time shadow-casting local lights visible at once.
3. Baked lightmaps use 40 texels per metre for hero spaces, 12 for traversal.
4. Adaptive Probe Volumes cover every playable space; no character is lit by a flat ambient.
5. Night is dark enough that the lantern matters, but never so dark that navigation is impossible.
6. The Hard Pulse kills artificial light but not fire or crystal.

### F.10.3 Acceptance criteria

| # | Criterion |
|---|---|
| F10-AC-01 | No playable space is unlit by design |
| F10-AC-02 | Dynamic characters receive probe lighting everywhere |
| F10-AC-03 | Shadow-casting light count stays within budget |
| F10-AC-04 | Night navigation is possible without the lantern at reduced confidence |

---

## F.11 Weather and time of day

### F.11.1 Weather states

| State | Visual | Audio | Gameplay |
|---|---|---|---|
| Clear | High contrast, long shadows | Wind, birds | Baseline |
| Rain | Wet surfaces, streaks, mist | Rain, drips | Noise mask, warmth drain |
| Storm | Dark, lightning, debris | Thunder, roar | Route closures, hazard |
| Fog | Low visibility, soft light | Muffled | Navigation harder |
| Pulse | Lights out, air shimmer | Dropout, hum | Electronics dead |

### F.11.2 Time of day

The campaign spans eleven days. Each mission has an authored time band: dawn, morning, midday, afternoon, dusk, night. Time does not advance continuously within a mission except where a mission requires it (M29, D12).

| Band | Sun angle | Colour | Used in |
|---|---|---|---|
| Dawn | 5–15° | Cold pink | M2, M26, M30 |
| Morning | 20–40° | Clear gold | M5, M13 |
| Midday | 60–80° | Neutral | M8, M25 |
| Afternoon | 30–50° | Warm gold | D12 |
| Dusk | 5–10° | Orange-red | M29 |
| Night | Below horizon | Blue-black | M29 |

### F.11.3 Acceptance criteria

| # | Criterion |
|---|---|
| F11-AC-01 | Every mission's time band matches Part 1 |
| F11-AC-02 | Weather transitions are blended, not cut |
| F11-AC-03 | The pulse visually changes the world for its full duration |
| F11-AC-04 | D12 is afternoon and M29 is dusk |

---

## F.12 Environment optimization

### F.12.1 Techniques

| Technique | Applied to | Target saving |
|---|---|---|
| Occlusion culling | Facilities, caves, jungle sectors | 30% draw calls |
| LOD groups | Foliage, props, structures | 50% triangles at distance |
| HLOD | Distant regions | 70% draw calls beyond 800 m |
| GPU instancing | Foliage, rocks, debris | 80% batches |
| Texture streaming | All 2K and 4K textures | 400 MB memory |
| Lightmap baking | Static geometry | No real-time shadow cost |
| Shader variants stripping | URP | 40% build time |
| Mesh combining | Static props | 25% draw calls |
| Decal pooling | Blood, mud, scorch | Fixed decal budget |
| Particle pooling | Rain, dust, embers | Fixed particle budget |

### F.12.2 Budgets

| Category | Budget `[TARGET]` |
|---|---|
| Draw calls, exterior | 1,800 |
| Draw calls, interior | 1,200 |
| Visible triangles | 2.5 M |
| Shadow casters | 250 |
| Real-time lights | 12 |
| Decals visible | 64 |
| Particles alive | 2,000 |
| Terrain tiles loaded | 9 |

### F.12.3 Acceptance criteria

| # | Criterion |
|---|---|
| F12-AC-01 | Every region meets the draw-call budget on the dev machine |
| F12-AC-02 | HLOD transition is invisible at 800 m |
| F12-AC-03 | Texture streaming never shows an unloaded mip |
| F12-AC-04 | Particle count stays within budget during a storm |

---

## F.13 Environment acceptance summary

| Area | Acceptance |
|---|---|
| Layout | Ten regions, 70.3 km², connected on foot |
| Streaming | Seamless traversal, 4 ms budget |
| Terrain | No seams, correct collision, caves sealed |
| Jungle | Instance budget met, routes clear |
| Water | No shoreline seam, readable hazards |
| Caves | No light leak, correct reverb, usable resonance |
| Facilities | Modular, sealed, budgeted |
| Traversal | Two exits per region, fallbacks |
| Lighting | Probe-lit, shadow budget, night navigable |
| Weather | Blended, mission-correct |
| Optimization | Budgets met or exceptions approved |

---

*End of §F*
# §G. ASSET BIBLE

## G.0 Purpose and rules

This section defines every asset the game needs, how it is named, how large it may be, how it is built and who owns it. It is the reference for artists, technical artists, animators and audio.

Five rules govern all assets:

1. **One asset, one purpose.** An asset with no gameplay or narrative role is cut.
2. **Scale is real.** One Unity unit is one metre. Every asset is authored to scale in Blender before export.
3. **Budget before beauty.** An asset that exceeds its budget needs an approved exception, not a silent overrun.
4. **Naming is contractual.** A wrongly named asset fails the import validator.
5. **Ownership is explicit.** Every asset has one accountable owner and a licence status.

---

## G.1 Naming conventions

### G.1.1 Prefix table

| Prefix | Category | Example |
|---|---|---|
| `CHR_` | Player and named characters | `CHR_Rowan_Body` |
| `ENM_` | Enemy characters | `ENM_Warden_Rifleman` |
| `WLD_` | Wildlife | `WLD_Boar` |
| `PRP_` | Props | `PRP_Crate_Wooden_A` |
| `WPN_` | Weapons | `WPN_Rifle_Warden` |
| `EQP_` | Equipment and tools | `EQP_Tidewatch` |
| `VEH_` | Vehicles | `VEH_Skiff` |
| `STR_` | Structures and modular kits | `STR_Meridian_Wall_A` |
| `MAT_` | Materials | `MAT_Rock_Basalt` |
| `TEX_` | Textures | `TEX_Rock_Basalt_BC` |
| `VFX_` | Visual effects | `VFX_Rain_Heavy` |
| `ANM_` | Animations | `ANM_Rowan_Walk_F` |
| `SFX_` | Sound effects | `SFX_Footstep_Gravel` |
| `MUS_` | Music | `MUS_Act1_Drift` |
| `VO_` | Voice | `VO_Rowan_M01_001` |
| `DAT_` | Data assets | `DAT_Mission_M01` |

### G.1.2 Suffix rules

| Suffix | Meaning |
|---|---|
| `_A`, `_B`, `_C` | Variant |
| `_LOD0` to `_LOD3` | Level of detail |
| `_COL` | Collision mesh |
| `_BC`, `_N`, `_ORM`, `_E` | Base colour, normal, occlusion-roughness-metallic, emissive |
| `_2K`, `_1K`, `_512` | Texture resolution |
| `_SK` | Skeletal mesh |
| `_ST` | Static mesh |

### G.1.3 Folder structure

```
Assets/
  _Project/
    Art/
      Characters/
      Enemies/
      Wildlife/
      Props/
      Weapons/
      Equipment/
      Vehicles/
      Structures/
      Materials/
      Textures/
      VFX/
    Animations/
    Audio/
      SFX/
      VO/
      MUS/
    Data/
      Missions/
      Dialogue/
      Items/
      Encounters/
    Prefabs/
    Scenes/
    Scripts/
    UI/
  ThirdParty/
    GAMORA_Official/
      Wooden_Crate/
      Power_Cable/
      Bridge/
      Military_Radio/
```

Official assets live under `ThirdParty/GAMORA_Official/` and are never edited in place. A modified version is a new prefab under `_Project/Prefabs/Official/`, with the original preserved.

---

## G.2 Characters

### G.2.1 Player character

| Property | Budget `[TARGET]` |
|---|---|
| Triangles, LOD0 | 60,000 |
| Triangles, LOD3 | 6,000 |
| Materials | 4 (body, head, hair, gear) |
| Textures | 4K head, 2K body, 1K gear |
| Bones | 180 |
| Blend shapes | 40 (face) |
| LODs | 4 |
| Collision | Capsule plus 6 hit volumes |
| Rig | Humanoid, Unity Avatar |

### G.2.2 Named characters

| Character | Triangles | Materials | LODs | Notes |
|---|---|---|---|---|
| Noor | 48,000 | 4 | 4 | Reuses Rowan rig |
| Ostrander | 45,000 | 4 | 4 | Coat, key chain |
| Strand | 42,000 | 3 | 4 | Armour |
| Kestrel | 44,000 | 4 | 4 | Work gear |
| Maren | 40,000 | 3 | 3 | Appears in recordings and body |
| Nuwan | 38,000 | 3 | 4 | Elder |
| Isha | 40,000 | 3 | 4 | Scout gear |
| Cantor | 42,000 | 4 | 4 | Robes, mask |
| Pell | 36,000 | 3 | 3 | Optional |
| Vask | 42,000 | 3 | 4 | Uniform, limp |
| Miri | 38,000 | 3 | 4 | Medic |
| Hal | 40,000 | 3 | 4 | Engineer |
| Rusk | 38,000 | 3 | 3 | Recording only |

### G.2.3 Character rules

1. All named characters share the Unity humanoid avatar where possible.
2. Faces use a shared blend-shape set; no character has a unique facial rig.
3. Hair and cloth use a single hair shader and a single cloth shader.
4. No character exceeds four materials; extra detail is baked into the mask.
5. Every character has a 2 m fallback impostor for crowds and distance.

### G.2.4 Acceptance criteria

| # | Criterion |
|---|---|
| G2-AC-01 | Every character meets its triangle and material budget |
| G2-AC-02 | Every character uses the humanoid avatar or a documented exception |
| G2-AC-03 | Every character has four LODs or a documented reason |
| G2-AC-04 | No character has an unbaked unique shader |

---

## G.3 Enemies

### G.3.1 Enemy budgets

| Archetype | Triangles | Materials | LODs | Bones |
|---|---|---|---|---|
| Warden rifleman | 35,000 | 3 | 4 | 90 |
| Warden scout | 32,000 | 3 | 4 | 90 |
| Warden breacher | 40,000 | 3 | 4 | 95 |
| Warden dog | 18,000 | 2 | 3 | 60 |
| Choir sentinel | 34,000 | 3 | 4 | 85 |
| Harrow guard | 30,000 | 3 | 3 | 85 |

### G.3.2 Modular enemy kit

Enemies share a body kit with swappable heads, torsos, legs and gear. This keeps the character count low while allowing visual variety.

| Module | Variants | Shared |
|---|---|---|
| Head | 6 | Rig, blend shapes |
| Torso | 5 | Rig |
| Legs | 4 | Rig |
| Gear | 8 | Attach points |
| Weapon | 4 | Hand socket |

### G.3.3 Acceptance criteria

| # | Criterion |
|---|---|
| G3-AC-01 | Every enemy uses the shared modular rig |
| G3-AC-02 | Every enemy has a clear silhouette at 50 m |
| G3-AC-03 | Enemy materials are shared across variants |
| G3-AC-04 | No enemy exceeds its budget |

---

## G.4 Wildlife

| Creature | Triangles | LODs | Animation set | Behaviour |
|---|---|---|---|---|
| Feral goat | 8,000 | 3 | Idle, graze, walk, run, die | Flee |
| Wild boar | 12,000 | 3 | Idle, root, walk, charge, die | Territorial |
| Reef eel | 4,000 | 2 | Swim, strike | Predatory |
| Rat | 2,000 | 2 | Idle, scurry | Scavenger |
| Gull | 1,500 | 2 | Glide, flap, land, take off | Ambient |
| Crab | 1,200 | 2 | Idle, scuttle | Ambient |

Wildlife uses a shared creature shader and a small animation set. No creature has facial animation.

---

## G.5 Props

### G.5.1 Prop tiers

| Tier | Triangles | Texture | Examples |
|---|---|---|---|
| Hero | 8,000–20,000 | 2K | Radio, Tidewatch, component |
| Standard | 2,000–8,000 | 1K | Crate, tools, lamps |
| Set dressing | 300–2,000 | 512 | Debris, rocks, bottles |
| Impostor | 50–300 | 256 | Distant clutter |

### G.5.2 Prop register

| Prop | Tier | Count | Notes |
|---|---|---|---|
| Wooden crate | Standard | 120 | Official asset variant |
| Barrel | Standard | 60 | Metal and wood |
| Cable spool | Standard | 40 | Official cable variant |
| Bridge plank | Set | 200 | Modular |
| Radio set | Hero | 18 | Official radio variant |
| Tidewatch | Hero | 1 | Unique |
| Component A | Hero | 1 | Unique |
| Component B | Hero | 1 | Unique |
| Component C | Hero | 1 | Unique |
| Component D | Hero | 1 | Unique |
| Lantern | Standard | 30 | Light source |
| Tuning fork | Hero | 1 | Unique |
| Field cutter | Hero | 1 | Unique |
| Faraday pouch | Hero | 1 | Unique |
| Cell | Hero | 6 | Unique set |
| Medkit | Standard | 40 | Consumable |
| Ladder | Standard | 80 | Modular |
| Rope | Set | 60 | Spline |
| Sign | Set | 100 | Narrative |
| Grave marker | Set | 20 | Narrative |

### G.5.3 Acceptance criteria

| # | Criterion |
|---|---|
| G5-AC-01 | Every prop has a tier and a budget |
| G5-AC-02 | Every interactable prop has a collision proxy |
| G5-AC-03 | Every hero prop has a first-person and third-person version where needed |
| G5-AC-04 | No prop is placed without a purpose |

---

## G.6 Weapons and tools

### G.6.1 Weapons

| Weapon | Triangles | Ammo | Damage | Notes |
|---|---|---|---|---|
| Warden rifle | 9,000 | 5.56 analogue | 35 | Enemy and player |
| Warden carbine | 7,000 | 5.56 analogue | 25 | Scout |
| Warden shotgun | 8,000 | 12 gauge analogue | 45 close | Breacher |
| Harrow improvised | 4,000 | mixed | 30 | Salvage |
| Player knife | 2,000 | — | 25 melee | Silent |
| Player rifle | 9,000 | 5.56 analogue | 60 | Rare ammo |

Weapons are fictional analogues. No real manufacturer names, marks or calibres appear in the game or the documentation.

### G.6.2 Tools

| Tool | Triangles | Function | Condition |
|---|---|---|---|
| Multitool | 2,500 | Pry, cut, screws | Durable |
| Tidewatch | 4,000 | Map, scan, decode | Battery, pouch |
| Field Cutter | 6,000 | Hum Zones, brush | Fuel, blade |
| Faraday pouch | 1,500 | Protect electronics | Degrades |
| Lantern | 2,000 | Light | Fuel |
| Tuning fork | 1,000 | Resonance | Fragile |
| Splice kit | 1,500 | Cable repair | Consumable |
| Coupling harness | 2,500 | Component carry | Durable |

### G.6.3 Acceptance criteria

| # | Criterion |
|---|---|
| G6-AC-01 | Every weapon and tool has a first-person model |
| G6-AC-02 | Every tool has a visible condition state |
| G6-AC-03 | No real-world weapon markings appear |
| G6-AC-04 | Every weapon has a distinct sound |

---

## G.7 Equipment and clothing

| Item | Slot | Effect | Variants |
|---|---|---|---|
| Field jacket | Body | Warmth +10 | 3 colours |
| Rain shell | Body | Wetness resistance | 2 |
| Work boots | Feet | Grip, noise −10% | 2 |
| Gloves | Hands | Climb +5% | 2 |
| Pack | Back | 12 slots | 2 |
| Belt | Waist | 4 quick slots | 1 |
| Faraday pouch | Waist | Electronics protection | 1 |
| Coupling harness | Back | Component carry | 1 |
| Headlamp | Head | Light, hands-free | 1 |

Clothing is changed at shelters only. Each item has a worn and a clean material state.

---

## G.8 Vehicles

| Vehicle | Triangles | Use | Movable |
|---|---|---|---|
| Skiff | 12,000 | Harbor, coast | Yes, scripted |
| Warden truck | 18,000 | Convoy, M14 | Yes, scripted |
| Funicular car | 10,000 | Lumen–Tower | Yes, rail |
| Supply cart | 6,000 | Cell transport | Yes, push |
| Wrecked aircraft | 22,000 | M1, M2 | No |
| Crane | 18,000 | Harbor landmark | No |

Vehicles are not drivable in the open world. The skiff and funicular are scripted transports; the cart is pushable. This keeps vehicle physics out of scope while preserving the fiction.

---

## G.9 Structures and modular kits

| Kit | Modules | Grid | Materials |
|---|---|---|---|
| Meridian concrete | 48 | 0.5 m | 4 |
| Warden field | 24 | 0.5 m | 3 |
| Harrow salvage | 32 | 0.5 m | 4 |
| Driftward timber | 20 | 0.5 m | 3 |
| Choir stone | 28 | 0.5 m | 3 |
| Tide Keeper marker | 12 | Free | 2 |
| Cave kit | 36 | 1.0 m | 3 |
| Tower kit | 40 | 0.5 m | 5 |

### G.9.1 Rules

1. Every module has a pivot at its snap point.
2. Every module has a collision mesh separate from the render mesh.
3. Every kit shares one trim sheet where possible.
4. No kit piece is scaled non-uniformly after baking.
5. Every kit has a greybox version for level design.

---

## G.10 Materials and shaders

### G.10.1 Material library

| Material | Shader | Textures | Used on |
|---|---|---|---|
| `MAT_Rock_Basalt` | URP Lit | BC, N, ORM | Coast, ridge |
| `MAT_Rock_Limestone` | URP Lit | BC, N, ORM | Caves |
| `MAT_Sand_Beach` | URP Lit | BC, N, ORM | Coast |
| `MAT_Jungle_Floor` | URP Lit | BC, N, ORM | Greenroof |
| `MAT_Metal_Painted` | URP Lit | BC, N, ORM | Facilities |
| `MAT_Metal_Rust` | URP Lit | BC, N, ORM | Harbor |
| `MAT_Wood_Timber` | URP Lit | BC, N, ORM | Tideline |
| `MAT_Concrete` | URP Lit | BC, N, ORM | Annex, dam |
| `MAT_Glass` | URP Lit transparent | BC, N | Windows |
| `MAT_Water_Ocean` | Custom water | Flow, N | Ocean |
| `MAT_Water_Still` | Custom water | Flow, N | Reservoir |
| `MAT_Foliage` | URP Lit alpha clip | BC, N | Jungle |
| `MAT_Skin` | Custom lit | BC, N, mask | Characters |
| `MAT_Cloth` | URP Lit | BC, N, ORM | Clothing |
| `MAT_Emissive` | URP Unlit | BC, E | Screens, crystals |
| `MAT_Decal` | Decal | BC, N | Blood, mud |

### G.10.2 Shader rules

1. All opaque materials use URP Lit or a documented custom lit shader.
2. No material uses more than four texture samplers.
3. Transparency is limited to glass, water, foliage and VFX.
4. Every material has a mobile-safe variant for the Windows low preset.
5. Shader variants are stripped by keyword, not by hand.

### G.10.3 Acceptance criteria

| # | Criterion |
|---|---|
| G10-AC-01 | No material exceeds four samplers |
| G10-AC-02 | Every transparent material has a sorting strategy |
| G10-AC-03 | Every shader compiles for both platforms |
| G10-AC-04 | Variant count is measured and stripped |

---

## G.11 Textures

### G.11.1 Resolution policy

| Asset class | Resolution | Compression |
|---|---|---|
| Hero character head | 4K | BC7 |
| Hero character body | 2K | BC7 |
| Standard character | 2K | BC7 |
| Hero prop | 2K | BC7 |
| Standard prop | 1K | BC7 |
| Set dressing | 512 | BC7 |
| Terrain layer | 2K | BC7 |
| Foliage atlas | 2K | BC7 alpha |
| UI | 1K | Uncompressed |
| Decal | 1K | BC7 |

### G.11.2 Channel packing

| Texture | Channels |
|---|---|
| `_BC` | RGB base colour, A opacity or mask |
| `_N` | RG normal, B unused, A roughness |
| `_ORM` | R occlusion, G roughness, B metallic |
| `_E` | RGB emissive |
| `_MASK` | R metallic, G ambient occlusion, B detail, A wear |

### G.11.3 Rules

1. No texture is imported at a resolution larger than its on-screen use.
2. Every texture has mipmaps and streaming enabled, except UI.
3. Normal maps are authored in tangent space, +Y.
4. No texture contains baked lighting.
5. Every texture set passes the validator before import.

---

## G.12 Visual effects

| Effect | Type | Budget | Used in |
|---|---|---|---|
| Rain | Particle and shader | 1,500 particles | Weather |
| Storm spray | Particle | 800 | Coast |
| Lightning | Light and mesh | 1 flash | Storm |
| Fog | Volume | 1 | Weather |
| Dust | Particle | 400 | Cinder Ridge |
| Embers | Particle | 300 | Fires |
| Water splash | Particle | 200 | Traversal |
| Blood | Decal and particle | 64 decals | Combat |
| Muzzle flash | Light and mesh | 1 | Weapons |
| Smoke | Particle | 500 | Fires, combat |
| Signal burst | Shader and post | Full screen | M30 |
| Hard Pulse | Post and audio | Full screen | Weather |
| Resonance shimmer | Shader | Local | Hollows |
| Crystal glow | Emissive and light | 8 lights | Caves |
| Component spark | Particle | 100 | Damage |
| Radio static | UI shader | 1 | Radio |

### G.12.1 Rules

1. Every effect has a pooled instance limit.
2. No effect uses a full-screen shader without a photosensitivity review.
3. The burst is a static frame, not a strobe.
4. Blood is stylised and limited; no gore.
5. Effects are culled by distance and importance.

---

## G.13 Animations

### G.13.1 Animation inventory

| Category | Clips `[TARGET]` |
|---|---|
| Player locomotion | 34 |
| Player carry | 14 |
| Player interaction | 18 |
| Player combat | 16 |
| Player injury and state | 12 |
| Named character idles and gestures | 60 |
| Enemy locomotion and combat | 48 |
| Wildlife | 24 |
| Cinematic | 40 |
| **Total** | **266** |

### G.13.2 Rules

1. All humanoid animations are retargetable to the shared avatar.
2. Root motion is used only for authored cinematics and mantles.
3. Loops are seamless at the first and last frame.
4. Every animation has an event track for sound and VFX.
5. No animation is longer than 12 s except cinematics.

---

## G.14 Audio assets

| Category | Format | Sample rate | Naming |
|---|---|---|---|
| SFX | WAV | 48 kHz, 24-bit | `SFX_Category_Name_Variant` |
| Ambience | WAV loop | 48 kHz | `AMB_Region_Layer` |
| Voice | WAV | 48 kHz, 24-bit | `VO_Character_Mission_Line` |
| Music | WAV loop | 48 kHz | `MUS_Act_Mood_Layer` |
| UI | WAV | 48 kHz | `UI_Event_Name` |

### G.14.1 Audio rules

1. Every sound is mono unless it is a music or ambience bed.
2. Every looping sound has a seamless loop point.
3. Every voice line has a transcript for subtitles.
4. No sound is louder than −1 dBFS true peak.
5. Every sound is categorised into a mixer bus.

---

## G.15 Ownership and licence register

| Asset class | Owner | Licence | Notes |
|---|---|---|---|
| Project art | NEXUS FORGE | Original | Created for the project |
| Project audio | NEXUS FORGE | Original | Created or licensed |
| Project code | NEXUS FORGE | Original | — |
| Wooden Crate | Max3d | Fab Standard | Free, Personal |
| Power Cable | Quixel Megascans | Fab Standard | Free, Personal |
| Bridge | TAK0YT0 | CC-BY (disputed flag) | Attribution required until verified |
| Military Radio | DTry | Fab Standard | Free, Personal |
| Engine | Unity | Unity licence | Unity 6 |
| Fonts | Various | Open licence | Recorded per font |
| Music | Various | Licensed | Recorded per track |

### G.15.1 Rules

1. Every third-party asset has a licence row before it enters the project.
2. Attribution-required assets have a credits entry reserved at import.
3. No asset is used outside its licence terms.
4. No asset is claimed as original when it is not.
5. The licence register is audited before submission.

---

## G.16 Asset acceptance summary

| Area | Acceptance |
|---|---|
| Naming | Every asset passes the prefix and suffix validator |
| Scale | One unit equals one metre |
| Characters | Budgets met, humanoid rig, four LODs |
| Enemies | Modular kit, readable silhouette |
| Wildlife | Shared shader, small animation set |
| Props | Tiered, collision, purpose |
| Weapons and tools | First-person models, fictional markings |
| Structures | Modular, snap grid, separate collision |
| Materials | Four samplers, URP compliant |
| Textures | Resolution policy, channel packing |
| VFX | Pooled, photosensitivity reviewed |
| Animation | Retargetable, event tracks |
| Audio | Mono, looped, transcribed |
| Ownership | Licence row for every asset |

---

*End of §G*
# §H. OFFICIAL GAMORA ASSET INTEGRATION

## H.0 Purpose

GAMORA 2026 requires meaningful use of the organizer-provided assets. This section defines exactly how each of the four Fab assets is used, where it appears, what mechanic it serves, what technical risk it carries, what its licence status is, and what happens if it cannot be acquired.

**Status at the time of writing:** none of the four assets has been downloaded. All four listings were fetched and parsed, and their metadata is recorded in `Documentation/Assets/`. The blocker is Epic Games account authentication, not payment. No asset has been purchased, bypassed, substituted or claimed as acquired.

### H.0.1 The rule that governs this section

An asset is "integrated" only when all of the following are true:

1. The file exists in `Assets/ThirdParty/GAMORA_Official/<Asset>/Original/`.
2. Its SHA-256 hash is recorded.
3. Its licence file has been read and recorded.
4. It imports into Unity without errors.
5. It appears in a playable scene with its mechanic working.
6. Its use is recorded in the integration matrix and the credits.

Until all six are true, the status is "planned", not "integrated".

---

## H.1 Shared integration architecture

### H.1.1 Folder contract

```
Assets/ThirdParty/GAMORA_Official/
  Wooden_Crate/
    Original/        ← untouched import
    Extracted/       ← unpacked textures and meshes
    Unity_Ready/     ← prefab with colliders, LODs, materials
  Power_Cable/
  Bridge/
  Military_Radio/
```

### H.1.2 Wrapper prefab rule

The official asset is never edited in place. A wrapper prefab is created under `_Project/Prefabs/Official/` with:

| Component | Purpose |
|---|---|
| Mesh renderers | Point to the original meshes |
| Colliders | Added by the project, not the asset |
| LOD group | Generated if the asset has none |
| Material remap | URP-compatible materials if needed |
| Interaction component | The project's interactable script |
| Provenance component | Asset name, publisher, licence, hash |

### H.1.3 Import validation

| Check | Fail condition |
|---|---|
| Scale | Bounding box differs from documented size by more than 5% |
| Orientation | Up axis is not Y after import |
| Materials | Pink or missing shader |
| Collision | No collider and no generated proxy |
| LOD | No LOD group and no generated LODs |
| Textures | Resolution above policy or missing mipmaps |
| Licence | No licence row |

### H.1.4 Acceptance criteria

| # | Criterion |
|---|---|
| H1-AC-01 | Every official asset has an untouched Original folder |
| H1-AC-02 | Every official asset has a wrapper prefab with provenance |
| H1-AC-03 | Every official asset passes the import validator |
| H1-AC-04 | No official asset is edited in place |

---

## H.2 Wooden Crate Low-poly PBR

### H.2.1 Identity

| Property | Value |
|---|---|
| Publisher | Max3d |
| Listing price | Free |
| Licence | Fab Standard (Personal) |
| Format | FBX |
| Documented size | Not stated in listing; measured on import |
| Status | Not downloaded; Epic login required |

### H.2.2 Intended use

The crate is the game's universal searchable container. It is not decoration. Every crate the player can open is a decision about noise, weight and time.

### H.2.3 Gameplay function

| Function | Implementation |
|---|---|
| Search | Hold interact 1.2 s; loot table rolls; noise 8 m |
| Cover | Crouch behind; blocks sight and low shots |
| Stack | Two crates make a 1.2 m step; three make a 1.8 m climb aid |
| Carry | Empty crate can be carried one-handed; slows movement 10% |
| Evidence | Some crates contain documents, not loot |

### H.2.4 Scene placement

| Mission | Placement | Purpose |
|---|---|---|
| M1 | Wreck cargo | First search tutorial |
| M2 | Cargo pod | Manifest and Tidewatch |
| M4 | Warden supply crate | Rations, radio |
| M5 | Camp stores | Trade and theft consequence |
| M8 | Pell's stores | Crossing materials |
| M9 | Maintenance stores | Dam puzzle parts |
| M11 | Medicine cabinets | Medical supplies |
| M12 | Lab supply crate | Pouch test materials |
| M14 | Truck cargo crate | Route order |
| M17 | Survey team crate | Cave supplies |
| M19 | Dock crates | Cell rack cover |
| M20 | Manifest lockbox | The manifest |
| M21 | Stash crates | Component storage |
| M22 | Kitchen stores | Dinner scene |
| M24 | Survey cache | Component D |
| M25 | Cell crates | Transport |
| M26 | Lumen supply crate | Installation tools |
| M29 | Defence stores | Ammunition and coolant |
| M30 | Gallery stores | Counterweight tools |

### H.2.5 Technical risk

| Risk | Likelihood | Mitigation |
|---|---|---|
| Asset has no collision | High | Generate convex colliders in the wrapper |
| Asset has no LODs | High | Generate three LODs |
| Texture resolution unknown | Medium | Downscale to 1K policy |
| Pivot not at base | Medium | Re-pivot in the wrapper |
| Scale not 1:1 | Medium | Measure and correct in the wrapper |

### H.2.6 Licence obligations

Fab Standard permits commercial use, modification, distribution within a project and any engine, with no credit required. It forbids standalone resale or redistribution. The crate may be used and modified; it may not be sold as a crate asset.

### H.2.7 Fallback

If the crate cannot be acquired, the project uses a custom crate built to the same dimensions and labelled `[NEW DEVELOPMENT]` in the asset register. The fallback is not presented as the official asset.

### H.2.8 Acceptance criteria

| # | Criterion |
|---|---|
| H2-AC-01 | The crate opens, loots and makes noise |
| H2-AC-02 | The crate can be stacked and used as cover |
| H2-AC-03 | The crate appears in at least 15 missions |
| H2-AC-04 | The crate's provenance is recorded in the prefab |

---

## H.3 Power Cable

### H.3.1 Identity

| Property | Value |
|---|---|
| Publisher | Quixel Megascans |
| Listing price | Free |
| Licence | Fab Standard (Personal) |
| Format | FBX plus textures |
| Documented size | 0.32 m × 0.58 m × 0.09 m |
| Texture density | 5,388 px/m |
| Mesh | Closed |
| Status | Not downloaded; Epic login required |

### H.3.2 The constraint

The asset is a **0.58 m plug and cord prop**, not a cable run. It cannot span a room, a dam gallery or a bridge. Stretching it would be a visible failure and a false claim about what the asset is.

### H.3.3 Approved integration design

`[HUMAN DECISION — APPROVED]` The official cable is used as the **connector at each end of a run**, with a custom spline mesh between. The player interacts with the official plug at the socket; the run between plugs is a project-authored cable that matches the official material.

| Element | Source | Function |
|---|---|---|
| Plug A | Official asset | Interaction point at the source |
| Plug B | Official asset | Interaction point at the destination |
| Span | Custom spline | Visual and physical connection |
| Socket | Custom prop | Receives the plug |
| Continuity tester | Custom tool | Confirms the run |

### H.3.4 Gameplay function

| Function | Implementation |
|---|---|
| Connect | Drag plug to socket; hold 0.8 s |
| Trace | Follow the span to find a break |
| Repair | Splice a cut span with the splice kit |
| Route | Choose which socket powers which system |
| Test | Use the multitool to confirm continuity |

### H.3.5 Scene placement

| Mission | Placement | Purpose |
|---|---|---|
| M6 | Relay cable splice | First cable repair |
| M9 | Dam power routing | Component A installation |
| M12 | Grounding strap | Pouch test safety |
| M14 | Truck sabotage | Optional distraction |
| M26 | Charger feed | Diagnostic and charge |
| M29 | Charger feed | Night defence |
| M30 | Console feed | Final burst power |

### H.3.6 Technical risk

| Risk | Likelihood | Mitigation |
|---|---|---|
| Asset is a single closed mesh with no separate plug | High | Use the whole mesh as the plug cap; hide the cord inside the socket |
| 5,388 px/m texture is oversized | High | Downscale to 1K; the asset is small on screen |
| No LODs | High | Generate two LODs |
| Pivot at centre | Medium | Add socket-aligned attach point |
| Material is not URP | Medium | Remap to URP Lit with the same maps |

### H.3.7 Licence obligations

Fab Standard. Commercial use, modification and project distribution permitted; no credit required; no standalone resale. The custom span is project-owned and does not inherit the asset licence.

### H.3.8 Fallback

If the cable cannot be acquired, the project uses a custom plug and span labelled `[NEW DEVELOPMENT]`. The fallback is not presented as the official asset.

### H.3.9 Acceptance criteria

| # | Criterion |
|---|---|
| H3-AC-01 | The official plug appears at both ends of every run |
| H3-AC-02 | No official mesh is stretched beyond 5% |
| H3-AC-03 | The span matches the plug material |
| H3-AC-04 | Continuity testing works on every run |

---

## H.4 Bridge

### H.4.1 Identity

| Property | Value |
|---|---|
| Publisher | TAK0YT0 |
| Listing price | Free |
| Licence | Listing name "CC-BY"; listing flags conflict (`isCc` and `isCc0`) |
| Format | FBX plus 4K textures |
| Status | Not downloaded; Epic login required |

### H.4.2 Licence status

The listing payload contains conflicting flags: one indicates CC-BY and one indicates CC0, while the licence name says CC-BY. Until the package licence file is read, the project treats the asset as **attribution-required**. This is the conservative reading and is recorded as an open item.

### H.4.3 Intended use

The bridge is route authority. It is the physical answer to "can I cross, and what will it cost?" It is never a decorative prop.

### H.4.4 Gameplay function

| State | Behaviour |
|---|---|
| Broken | Cannot cross; repair or bypass |
| Braced | Crossable; weight limit 80 kg |
| Crossed | Stable; weight limit 150 kg |
| Collapsed | Falls; must rebuild or find another route |

| Function | Implementation |
|---|---|
| Repair | Place two planks and a brace; hold 3 s |
| Cross | Weight check against load tier |
| Carry | A component can cross a braced bridge only if the player is not overloaded |
| Cut | The bridge can be cut to deny pursuit, costing access |

### H.4.5 Scene placement

| Mission | Placement | Purpose |
|---|---|---|
| M4 | Broken footbridge | First crossing |
| M8 | Basin crossing | Weight and route |
| M17 | Trade passage span | Cave crossing |
| M24 | Ridge span | Wind and weight |
| M25 | Ridge span | Cell transport |
| M30 | Throat shaft span | Gallery access |

### H.4.6 Technical risk

| Risk | Likelihood | Mitigation |
|---|---|---|
| 4K textures on a small asset | High | Downscale to 1K or 2K by use |
| Licence ambiguity | High | Treat as CC-BY; reserve credits entry |
| Mesh may be a single span with no states | High | Build state variants in the wrapper |
| No collision | Medium | Generate box colliders per plank |
| Scale unknown | Medium | Measure and correct |

### H.4.7 Licence obligations

If CC-BY: attribution required in credits, licence notice included, modifications indicated. If CC0: no obligation, but attribution is still recorded as good practice. The project ships the stricter notice until the package is read.

### H.4.8 Fallback

If the bridge cannot be acquired, the project uses a custom modular bridge labelled `[NEW DEVELOPMENT]`. The fallback is not presented as the official asset.

### H.4.9 Acceptance criteria

| # | Criterion |
|---|---|
| H4-AC-01 | The bridge has four visible states |
| H4-AC-02 | Weight limits are enforced |
| H4-AC-03 | Attribution appears in credits |
| H4-AC-04 | The bridge appears in at least six missions |

---

## H.5 Military Radio

### H.5.1 Identity

| Property | Value |
|---|---|
| Publisher | DTry |
| Listing price | Free at Personal; $10.99 at Professional |
| Licence | Fab Standard (Personal) |
| Format | FBX plus textures |
| Meshes | 11 |
| Triangles | 260 to 23,600 |
| LODs | None |
| Status | Not downloaded; Epic login required |

### H.5.2 Intended use

The radio is the voice interface. It is how the player hears Noor, Maren, Ostrander, Vask and the PSN. It is also a puzzle object: tuning is a skill, not a button.

### H.5.3 Gameplay function

| Function | Implementation |
|---|---|
| Power | Insert battery or connect cable |
| Tune | Rotary control; signal strength and clarity |
| Listen | Hold Listen to isolate a channel |
| Decode | Match a codebook entry to a tone |
| Record | Some radios record; evidence |
| Transmit | Short-range calls; not the final burst |

### H.5.4 Scene placement

| Mission | Placement | Purpose |
|---|---|---|
| M1 | Aircraft set | Damaged, tutorial |
| M2 | Cockpit set | Maren recording |
| M4 | Warden handset | Warning |
| M6 | Relay receiver | First burst |
| M14 | Truck radio | Route order |
| M22 | Ostrander's field set | Noor's transmission |
| M26 | Lumen set | Noor's plan |
| M28 | Ledger terminal audio | Accounting |
| M29 | Command net | Defence |
| M30 | Final set | Acknowledgement |

### H.5.5 Technical risk

| Risk | Likelihood | Mitigation |
|---|---|---|
| No LODs | Certain | Generate three LODs; the 23,600-tri mesh is the hero |
| 11 meshes, unclear hierarchy | High | Use only the four needed variants |
| Materials not URP | Medium | Remap |
| Scale unknown | Medium | Measure and correct |
| Professional tier confusion | Medium | Use Personal only; record the choice |

### H.5.6 Licence obligations

Fab Standard Personal. The Professional tier is not purchased. Commercial use permitted under the Personal tier terms; no standalone resale.

### H.5.7 Fallback

If the radio cannot be acquired, the project uses a custom radio labelled `[NEW DEVELOPMENT]`. The fallback is not presented as the official asset.

### H.5.8 Acceptance criteria

| # | Criterion |
|---|---|
| H5-AC-01 | The radio powers, tunes and plays voice |
| H5-AC-02 | Tuning is a skill, not a single button |
| H5-AC-03 | The radio appears in at least nine missions |
| H5-AC-04 | LODs are generated for the hero mesh |

---

## H.6 Cross-asset integration matrix

| Mission | Crate | Cable | Bridge | Radio |
|---|---|---|---|---|
| M1 | ● | — | — | ○ |
| M2 | ● | — | — | ● |
| M4 | ● | — | ● | ● |
| M5 | ● | — | — | ○ |
| M6 | — | ● | — | ● |
| M8 | ● | — | ● | — |
| M9 | ● | ● | — | ○ |
| M11 | ● | — | — | — |
| M12 | ● | ● | — | — |
| M14 | ● | ● | — | ● |
| M17 | ● | — | ● | ○ |
| M19 | ● | — | — | ○ |
| M20 | ● | — | — | ○ |
| M21 | ● | — | — | — |
| M22 | ● | — | — | ● |
| M24 | ● | — | ● | — |
| M25 | ● | — | ● | ○ |
| M26 | ● | ● | — | ● |
| M28 | ○ | — | — | ● |
| M29 | ● | ● | — | ● |
| M30 | ● | ● | ● | ● |

● = primary use. ○ = ambient or optional use.

### H.6.1 Coverage

| Asset | Primary missions | Total missions |
|---|---|---|
| Crate | 19 | 20 |
| Cable | 7 | 7 |
| Bridge | 6 | 6 |
| Radio | 9 | 10 |

Every asset is used as a mechanic, not as decoration. Every asset has at least one mission where it is the only way to proceed.

---

## H.7 Acquisition and verification plan

### H.7.1 Manual acquisition steps

1. Sign in to the Epic Games account that owns the Fab entitlements.
2. Open each listing in a browser.
3. Add the free Personal licence to the library.
4. Download the package.
5. Place the archive in `Documentation/Assets/_downloads/`.
6. Record the SHA-256 hash.
7. Extract to `Assets/ThirdParty/GAMORA_Official/<Asset>/Original/`.
8. Read the licence file and record it.
9. Run the import validator.
10. Build the wrapper prefab.
11. Update the asset register and the integration matrix.

### H.7.2 Verification checklist

| # | Check | Evidence |
|---|---|---|
| 1 | File exists | Path and size |
| 2 | Hash recorded | SHA-256 in register |
| 3 | Licence read | Licence file path and summary |
| 4 | Import clean | Console log |
| 5 | Scale correct | Bounding box measurement |
| 6 | Materials URP | Screenshot |
| 7 | Collision present | Collider list |
| 8 | LODs present | LOD group |
| 9 | Mechanic works | Test case ID |
| 10 | Provenance recorded | Prefab component |

### H.7.3 What is never done

- The project never claims an asset is downloaded when it is not.
- The project never substitutes a lookalike and calls it official.
- The project never bypasses login, payment or licensing.
- The project never edits the original asset in place.
- The project never omits attribution for an attribution-required asset.

---

## H.8 Acceptance summary

| Asset | Mechanic | Missions | Licence | Status |
|---|---|---|---|---|
| Wooden Crate | Search, cover, stack | 19 primary | Fab Standard | Not downloaded |
| Power Cable | Connect, trace, repair | 7 primary | Fab Standard | Not downloaded |
| Bridge | Route authority, weight | 6 primary | CC-BY (treat as attribution) | Not downloaded |
| Military Radio | Tune, listen, decode | 9 primary | Fab Standard | Not downloaded |

The design is complete. The files are not. That distinction is the whole of this section.

---

*End of §H*
# §I. UI AND UX

## I.0 Design intent

The interface must feel like equipment Rowan carries, not like a game overlay. It is diegetic where it can be and minimal where it cannot. The player should spend most of the game looking at the island, not at the screen furniture.

Three rules govern the UI:

1. **Earn every pixel.** An element that does not change a decision is removed.
2. **Diegetic first.** Tidewatch, the radio dial and the frame console are physical objects with screens, not menus.
3. **Never hide a rule.** If a number decides an outcome, the player can see it before committing.

---

## I.1 Screen inventory

| Screen | Type | Opened by | Blocks gameplay |
|---|---|---|---|
| Boot | Full | Launch | Yes |
| Main menu | Full | Boot, quit to menu | Yes |
| New game | Full | Main menu | Yes |
| Pause | Overlay | Esc or Menu | Yes |
| Settings | Full | Pause, main menu | Yes |
| HUD | Overlay | Always during play | No |
| Tidewatch | Diegetic | Hold Tab or D-pad | Partial |
| Inventory | Full | Tab or Y | Yes |
| Map | Full | M or View | Yes |
| Objectives | Overlay | J or hold View | Partial |
| Radio | Diegetic | Interact with radio | Partial |
| Dialogue | Overlay | Conversation | Partial |
| Frame console | Diegetic | M30 Part C | Partial |
| Ending | Full | Burst complete | Yes |
| Credits | Full | Ending, main menu | Yes |

---

## I.2 Boot and main menu

### I.2.1 Boot sequence

| Step | Duration | Content |
|---|---|---|
| 1 | 1 s | Studio mark |
| 2 | 1 s | Engine and licence notices |
| 3 | 2 s | Title card with wind and a distant signal tone |
| 4 | — | Main menu |

The boot sequence is skippable after the first launch.

### I.2.2 Main menu layout

```
┌──────────────────────────────────────────────┐
│  LAST SIGNAL                                 │
│                                              │
│         [ CONTINUE ]                         │
│         [ NEW GAME ]                         │
│         [ SETTINGS ]                         │
│         [ CREDITS ]                          │
│         [ QUIT ]                             │
│                                              │
│  version 1.0.0        build 2026.11          │
└──────────────────────────────────────────────┘
```

### I.2.3 Main menu rules

1. Continue is disabled when no save exists, with the reason shown.
2. New Game warns if an existing save will be overwritten.
3. Settings are reachable before starting a game.
4. Quit asks for confirmation only if a game is running.
5. The menu background is a live vista of the island, not a video.

### I.2.4 Acceptance criteria

| # | Criterion |
|---|---|
| I2-AC-01 | Every menu item is reachable by keyboard, mouse and controller |
| I2-AC-02 | Disabled items explain why |
| I2-AC-03 | The menu runs at the same frame rate as the game |
| I2-AC-04 | Quit confirmation appears only when a game is running |

---

## I.3 New game and difficulty

### I.3.1 New game flow

```
New Game → Difficulty → Accessibility presets → Confirm → Opening cinematic
```

### I.3.2 Difficulty screen

| Mode | One-line description |
|---|---|
| Story | The island is forgiving; the story is the point |
| Standard | The intended experience |
| Hard | Resources are tight and enemies are lethal |
| Signal Loss | For players who want the island to win |

### I.3.3 Rules

1. Difficulty can be changed later; the screen says so.
2. Accessibility presets are offered, not forced.
3. The confirm step names the save slot.
4. Starting a new game never deletes an existing save without confirmation.

---

## I.4 HUD

### I.4.1 HUD layout

```
┌──────────────────────────────────────────────┐
│  objective (top left, fades)                 │
│                                              │
│                                              │
│                        alert (top right)     │
│                                              │
│  needs (bottom left, only when low)          │
│  quick items (bottom centre)                 │
│  stamina (bottom centre, only when spending) │
│  listen indicator (centre, when active)      │
└──────────────────────────────────────────────┘
```

### I.4.2 HUD elements

| Element | Appears when | Content |
|---|---|---|
| Objective | Objective changes; fades after 8 s | One line, no arrow |
| Alert | Alert above 25 | Icon and direction |
| Needs | A need below 35% | Icon and severity |
| Stamina | Stamina below 100 or spending | Thin bar |
| Quick items | Always | Four slots |
| Listen indicator | Listen held | Directional ring |
| Interaction prompt | Near interactable | Verb and object |
| Subtitles | Voice playing | Speaker and text |
| Damage | Hit | Directional vignette |

### I.4.3 HUD rules

1. No minimap. The map is a screen, not a corner.
2. No quest arrow. Objectives are text and landmarks.
3. No health bar unless health is below 60%.
4. No ammo counter unless a firearm is equipped.
5. The HUD can be set to minimal, standard or off, except for interaction prompts.
6. The Hard Pulse hides the HUD entirely for its duration.

### I.4.4 Acceptance criteria

| # | Criterion |
|---|---|
| I4-AC-01 | The HUD never covers the interaction prompt |
| I4-AC-02 | Every HUD element has a non-colour cue |
| I4-AC-03 | HUD-off is playable with audio and landmarks |
| I4-AC-04 | The pulse hides the HUD without breaking input |

---

## I.5 Tidewatch interface

### I.5.1 What Tidewatch is

Tidewatch is Rowan's wrist device: a map, scanner, decoder and evidence log. It is the game's main diegetic UI.

### I.5.2 Tabs

| Tab | Content | Unlocked |
|---|---|---|
| Map | Regions, landmarks, annotations | M2 |
| Scan | Environmental scan, evidence | M2 |
| Signal | Frequencies, schedules, codebook | M6 |
| Log | Evidence, recordings, notes | M2 |
| Components | Chain status and custody | M9 |

### I.5.3 Tidewatch states

| State | Cause | Effect |
|---|---|---|
| Online | Normal | All tabs |
| Degraded | Low battery, damage | Scan disabled |
| Off | Hard Pulse, no pouch | Screen dark |
| Pouched | In Faraday pouch during pulse | Online, no signal |
| Locked | Scripted | Input ignored |

### I.5.4 Rules

1. Tidewatch opens with a physical wrist raise, not a menu pop.
2. The map shows what the player has seen, not the whole island.
3. The signal tab shows the pulse schedule only after M10.
4. The components tab shows custody and damage, never hidden.
5. Tidewatch cannot be opened during a fall, swim or combat.

### I.5.5 Acceptance criteria

| # | Criterion |
|---|---|
| I5-AC-01 | Tidewatch state matches battery and pouch |
| I5-AC-02 | The map reveals only explored areas |
| I5-AC-03 | Component damage is always visible |
| I5-AC-04 | Tidewatch cannot be opened in invalid states |

---

## I.6 Inventory

### I.6.1 Layout

```
┌──────────────────────────────────────────────┐
│  PACK 12/12          EVIDENCE 4/9            │
│  ┌────┬────┬────┬────┐   ┌────────────────┐  │
│  │    │    │    │    │   │ Cargo manifest │  │
│  ├────┼────┼────┼────┤   │ Flight records │  │
│  │    │    │    │    │   │ Route order    │  │
│  ├────┼────┼────┼────┤   │ Gallery Page   │  │
│  │    │    │    │    │   └────────────────┘  │
│  └────┴────┴────┴────┘                       │
│  BELT  [1] [2] [3] [4]                       │
│  EQUIPPED  hands / back / body               │
└──────────────────────────────────────────────┘
```

### I.6.2 Inventory rules

1. Items are shown as icons with a name on focus.
2. Weight is shown as a load tier, not kilograms.
3. Evidence is a separate column and cannot be dropped.
4. Components are shown in a separate panel with damage and custody.
5. The pack is 12 slots; the belt is 4; the back is 1.
6. Sorting is manual, not automatic, so the player's arrangement persists.

### I.6.3 Item states

| State | Visual | Interaction |
|---|---|---|
| Normal | Full colour | Usable |
| Damaged | Cracked icon | Usable with penalty |
| Quest | Gold border | Cannot drop |
| Evidence | Blue border | Cannot drop |
| Component | Amber border | Carry only |
| Consumable | Count badge | Use |

### I.6.4 Acceptance criteria

| # | Criterion |
|---|---|
| I6-AC-01 | Evidence cannot be dropped or sold |
| I6-AC-02 | Component damage is visible in the panel |
| I6-AC-03 | Load tier updates live |
| I6-AC-04 | Inventory state persists across saves |

---

## I.7 Map

### I.7.1 Map layers

| Layer | Content | Toggle |
|---|---|---|
| Terrain | Coast, ridge, jungle, cave | Always |
| Landmarks | Skyline and sound landmarks | Always |
| Annotations | Player notes, mission marks | After discovery |
| Routes | Known paths, closures | After travel |
| Factions | Territory, checkpoints | After observation |
| Signal | Mast positions, coverage | After M6 |

### I.7.2 Map rules

1. The map is hand-drawn in style, not satellite imagery.
2. Unexplored areas are blank with a paper texture, not blacked out.
3. The player can place three custom markers.
4. The map does not show enemies in real time.
5. The map shows the current objective as a region, not a point.

### I.7.3 Acceptance criteria

| # | Criterion |
|---|---|
| I7-AC-01 | The map reveals only explored areas |
| I7-AC-02 | Custom markers persist |
| I7-AC-03 | The map never shows live enemies |
| I7-AC-04 | The objective is a region, not an arrow |

---

## I.8 Objectives and journal

### I.8.1 Objective panel

| Field | Content |
|---|---|
| Title | One line, verb-first |
| Detail | Two lines maximum |
| Location | Region name, not coordinates |
| Status | Active, optional, complete |

### I.8.2 Journal

The journal holds evidence summaries, recordings and notes. It is the player's understanding made readable.

| Section | Content |
|---|---|
| Case | The wreck pattern and the Array |
| People | Trusted characters and what they want |
| Places | Discovered regions and routes |
| Signal | Frequencies, schedules, frame rules |
| Components | Chain status and custody |

### I.8.3 Rules

1. Objectives never spoil a later act.
2. Optional objectives are labelled optional.
3. Completed objectives remain readable.
4. The journal is written in Rowan's voice, not a system voice.

---

## I.9 Interaction prompts

### I.9.1 Prompt anatomy

```
        [E]  Search crate
             hold
```

| Part | Content |
|---|---|
| Key | Current binding icon |
| Verb | What the player does |
| Object | What they do it to |
| Mode | Tap, hold or rotary |
| Progress | Radial fill for holds |

### I.9.2 Prompt rules

1. Prompts name the object: "Search crate", not "Use".
2. Prompts appear only when the action is possible.
3. A blocked action is explained by the object's state, not a greyed prompt.
4. Prompts fade at 8 m and disappear at 12 m.
5. Prompts never overlap; the nearest valid target wins, with cycling.

### I.9.3 Acceptance criteria

| # | Criterion |
|---|---|
| I9-AC-01 | Every prompt names object and verb |
| I9-AC-02 | No prompt uses "Use" |
| I9-AC-03 | Overlapping prompts can be cycled |
| I9-AC-04 | Prompts respect remapped bindings |

---

## I.10 Radio interface

### I.10.1 Radio panel

```
┌──────────────────────────────────────────────┐
│  FREQ  142.6        [◄──────●──────►]        │
│  SIGNAL  ▮▮▮▮▯▯        CLARITY  ▮▮▮▯▯         │
│                                              │
│  "…quiet window at 14:00. Do not transmit."  │
│                                              │
│  [ SCAN ]   [ STORE ]   [ TRANSMIT ]         │
└──────────────────────────────────────────────┘
```

### I.10.2 Radio rules

1. Tuning is continuous, not stepped; the player turns a dial.
2. Signal strength and clarity are separate; a strong signal can be unclear.
3. Voice plays only when clarity passes a threshold.
4. The transcript appears as subtitles, not as a wall of text.
5. Transmit is available only on short-range sets, never the final burst.

### I.10.3 Acceptance criteria

| # | Criterion |
|---|---|
| I10-AC-01 | Tuning is continuous and audible |
| I10-AC-02 | Clarity and strength are distinct |
| I10-AC-03 | Voice has subtitles |
| I10-AC-04 | Transmit is never the final burst |

---

## I.11 Dialogue interface

### I.11.1 Dialogue layout

```
┌──────────────────────────────────────────────┐
│  NUWAN                                       │
│  "You came in on the north wind. That means   │
│   the Wardens saw you before you saw them."   │
│                                              │
│  ▸ "I saw their checkpoint. Two rifles, a dog."│
│  ▸ "I came in on a plane that broke apart."   │
│  ▸ [Say nothing]                              │
└──────────────────────────────────────────────┘
```

### I.11.2 Dialogue rules

1. Choices are verbs or lines, not "good" and "evil" labels.
2. A silent option exists in every consequential conversation.
3. Timed choices are used only where the fiction demands urgency.
4. Subtitles show speaker names.
5. The camera holds on the speaker, not on the player's back.

### I.11.3 Acceptance criteria

| # | Criterion |
|---|---|
| I11-AC-01 | Every consequential conversation has a silent option |
| I11-AC-02 | Choices are not morally labelled |
| I11-AC-03 | Subtitles show speaker names |
| I11-AC-04 | Timed choices are telegraphed by audio |

---

## I.12 Frame console

### I.12.1 Layout

```
┌──────────────────────────────────────────────┐
│  LAYOUT  [ PLAIN ][ OVERSIGHT ][ DISC ][ HAND ]│
│                                              │
│  ▮▮▮▮ ▮▮ ▮▮▮▮ ▮▮▮▮▮ ▮▮ ▮▮▮ ▮▮ ▮▮▮▮▮ ...      │
│                                              │
│  SYMBOLS  64/64      BITS  384/384           │
│  DEMAND   110 QU     BANK  130 QU            │
│  TIER     SAFE                               │
│                                              │
│  [ ARM ]                                     │
└──────────────────────────────────────────────┘
```

### I.12.2 Frame console rules

1. The strip shows all 64 cells; none are hidden.
2. Totals update live as fields change.
3. The console refuses an illegal frame with the reason, not a locked button.
4. The demand and bank are shown side by side.
5. The tier is shown as a forecast, not a guarantee.
6. The player can inspect any cell to see its field and bit value.

### I.12.3 Acceptance criteria

| # | Criterion |
|---|---|
| I12-AC-01 | All 64 cells are visible |
| I12-AC-02 | Totals update live |
| I12-AC-03 | Illegal frames are refused with a reason |
| I12-AC-04 | Demand and bank are shown together |

---

## I.13 Pause and save

### I.13.1 Pause menu

| Item | Action |
|---|---|
| Resume | Return to play |
| Save | Save to a slot, at shelters only |
| Load | Load a save |
| Settings | Open settings |
| Accessibility | Open accessibility |
| Quit to menu | Confirm if unsaved |

### I.13.2 Rules

1. Pause stops simulation, audio ducking and AI.
2. Save is disabled outside shelters and during missions, with the reason shown.
3. Autosave is announced with a small icon, never a modal.
4. Loading asks for confirmation if progress will be lost.
5. Pause is available during cinematics only as "skip".

---

## I.14 Settings

### I.14.1 Categories

| Category | Settings |
|---|---|
| Video | Resolution, quality, v-sync, FOV, motion blur, film grain |
| Audio | Master, music, SFX, voice, dynamic range, subtitles |
| Controls | Bindings, sensitivity, invert, hold/toggle, dead zones |
| Accessibility | Text scale, colourblind, motion, photosensitivity, audio cues |
| Gameplay | Difficulty, HUD mode, objective hints, auto-sort |

### I.14.2 Rules

1. Every setting applies immediately or on confirm, and says which.
2. Defaults are the intended experience.
3. A reset-to-defaults button exists per category.
4. Settings persist across saves and platforms where possible.

---

## I.15 Accessibility interface

`[HUMAN DECISION — APPROVED]` The accessibility scope below was approved by the project owner on 29 November 2026 under P-06. It is a production commitment, not a wish list. Everything in §I.15.1 is mandatory for the competition build; everything in §I.15.2 is explicitly deferred and must not be described as present.

The principle is simple: accessibility options change how the game is presented, never what the game requires. No setting may disable an ending, bypass a mission gate, solve a puzzle, or reduce the Quiet Limit arithmetic to an answer.

### I.15.1 Mandatory for the competition build

| # | Feature | Specification | Implemented in | Test |
|---|---|---|---|---|
| A-01 | Subtitles | All voiced content; speaker names on by default; three sizes; three background opacities | §I.11 dialogue, §J audio | T-ACC-01 |
| A-02 | Subtitle timing | Minimum 2 s and maximum 6 s per line, or a hold control; no line advances before it can be read | Subtitle system | T-ACC-01 |
| A-03 | Directional audio cues | Eight-sector visual ring for every gameplay-critical sound; colour plus shape | HUD, §I.4 | T-ACC-02 |
| A-04 | Colour independence | Every colour state also carries a shape, icon or text label | HUD, Tidewatch, frame console | T-ACC-03 |
| A-05 | Colourblind presets | Protan, deutan, tritan and custom; applied to UI, Tidewatch, map and frame console | Rendering, UI | T-ACC-03 |
| A-06 | Motion reduction | Camera shake, sway, FOV kick, blend and head bob each independently scalable to zero | Camera rig | T-ACC-04 |
| A-07 | Photosensitivity | Flash reduction; burst rendered as a static pattern; no full-screen luminance change above 3 Hz | Post-processing, §J.6 | T-ACC-04 |
| A-08 | Text scale | 100–150% with UI reflow and no clipping at 1280×720 | UI layout system | T-ACC-05 |
| A-09 | Contrast | High-contrast theme; body text at 4.5:1 or better; prompts at 3:1 | UI theme | T-ACC-05 |
| A-10 | Input remap | Every action remappable on keyboard, mouse and gamepad; conflicts flagged | §E input map | T-ACC-06 |
| A-11 | Hold or toggle | Sprint, aim, interact, crouch, Listen and tune each selectable | Input layer | T-ACC-06 |
| A-12 | Motor tolerance | No action requires more than two inputs per second; no mandatory rapid repeat; timed interactions have a hold alternative | Interaction layer | T-ACC-07 |
| A-13 | Difficulty independence | Combat, survival and puzzle-hint difficulty are separate; changing either does not lock content or achievements | §I.3 | T-ACC-07 |
| A-14 | Audio mix | Separate master, music, SFX, voice and UI buses; mono downmix; dynamic-range compression | §J | T-ACC-08 |
| A-15 | Pause anywhere | Pause available in gameplay and in every cutscene except the skippable C01 | Game state | T-ACC-08 |
| A-16 | Readable frame console | Demand, bank charge and forecast tier are shown as numbers and words, not only as a gauge | §I.12 | T-ACC-03 |
| A-17 | Menu screen reader | Menu labels, settings names and objective text are exposed to the platform screen reader | UI | T-ACC-09 |

### I.15.2 Deferred to post-competition

These are not in the competition build. They may be described as planned, never as present.

| Feature | Why deferred | Dependency |
|---|---|---|
| Gameplay screen reader | Requires a full navigation graph and per-object descriptions | Post-slice content lock |
| Text-to-speech for dialogue | Voice acting is the intended experience; TTS needs a separate mix | Audio budget |
| One-hand and switch-control modes | Needs a full input abstraction layer and playtesting | Input refactor |
| Subtitles for non-speech events | The directional ring covers the critical cases | A-03 telemetry |
| Localisation | Source language only at competition | Text pipeline |
| Cognitive-load presets | Needs difficulty telemetry that does not exist yet | Playtest data |
| Haptic cue set | Controller support is unverified on the competition hardware | Hardware access |

### I.15.3 What accessibility must not do

| Constraint | Reason | Enforcement |
|---|---|---|
| Must not disable or gate an ending | Every ending must be reachable with every setting combination | I15-AC-04, automated route check |
| Must not auto-solve the frame console | The Quiet Limit choice is the game | Console shows numbers; it never recommends |
| Must not change mission availability | Accessibility is presentation, not difficulty | §E mission matrix unaffected |
| Must not require a separate build | One build, settings-driven | Build checklist |
| Must not silently alter the tier forecast | The forecast is canon (§K.1.3) | Console reads the same rule |
| Must not be hidden behind progression | Available from first boot | Boot test |

### I.15.4 Implementation requirements

1. Settings are data-driven assets, not hard-coded branches.
2. Every setting applies immediately or on confirm, and says which.
3. Settings persist in the save file and in a platform profile.
4. Defaults are the intended experience; no accessibility option is on by default except subtitles.
5. Every category has a reset-to-defaults control.
6. A single accessibility preset row exposes the four most-used options without opening the full menu.
7. Settings are validated against the UI at 1280×720 and at the highest supported resolution.

### I.15.5 Test requirements

| ID | Test | Pass condition |
|---|---|---|
| T-ACC-01 | Subtitle coverage | Every voiced line in the slice has a subtitle; no line clips its box |
| T-ACC-02 | Cue parity | Every gameplay-critical sound has a visual equivalent |
| T-ACC-03 | Colour independence | Greyscale screenshot review of HUD, Tidewatch, map and frame console |
| T-ACC-04 | Motion and flash | All motion values at zero; flash-reduction mode reviewed frame by frame |
| T-ACC-05 | Text and contrast | 150% scale at 1280×720 with no clipping; contrast measured |
| T-ACC-06 | Input | Full remap on keyboard and gamepad; every action reachable |
| T-ACC-07 | Motor and difficulty | No action exceeds two inputs per second; difficulty sliders independent |
| T-ACC-08 | Audio and pause | Bus separation, mono downmix, pause in every cutscene |
| T-ACC-09 | Screen reader | Menu labels announced in the platform reader |
| T-ACC-10 | Ending reachability | All four endings reachable with all accessibility options at maximum |

### I.15.6 Acceptance criteria

| # | Criterion |
|---|---|
| I15-AC-01 | Every audio navigation cue has a visual equivalent |
| I15-AC-02 | Every colour state has a shape or text |
| I15-AC-03 | All settings are reachable by controller |
| I15-AC-04 | No accessibility setting disables an ending |
| I15-AC-05 | Every mandatory feature in §I.15.1 has a passing test in §I.15.5 |
| I15-AC-06 | No deferred feature in §I.15.2 is described as present anywhere in the documentation set |
| I15-AC-07 | Settings persist across save, load and platform restart |
| I15-AC-08 | The frame console remains fully readable with every visual option at its extreme |

---

## I.16 UI states and feedback

| State | Visual | Audio |
|---|---|---|
| Default | Neutral | None |
| Hover | Brightness +10% | Soft tick |
| Focus | Outline | Tick |
| Pressed | Scale 0.97 | Click |
| Disabled | 40% opacity | None |
| Warning | Amber pulse | Low tone |
| Error | Red text | Buzz |
| Success | Green check | Chime |

### I.16.1 Rules

1. No state relies on colour alone.
2. Every interactive element has a focus state.
3. Every error states what happened and what to do.
4. No modal blocks the game for more than 2 s without a dismiss.

---

## I.17 UI acceptance summary

| Area | Acceptance |
|---|---|
| Screens | Every screen reachable by all inputs |
| HUD | Minimal, non-colour cues, playable when off |
| Tidewatch | Diegetic, stateful, honest |
| Inventory | Evidence protected, components visible |
| Map | Explored only, no live enemies |
| Prompts | Object and verb, cyclable |
| Radio | Continuous tuning, subtitles |
| Dialogue | Silent option, no moral labels |
| Frame console | Full accounting, live totals |
| Pause and save | Simulation stopped, reasons shown |
| Settings | Immediate or confirmed, persistent |
| Accessibility | Complete, non-blocking |

---

*End of §I*
# §J. AUDIO

## J.0 Design intent

LAST SIGNAL is a game about listening. Audio is not decoration; it is the primary navigation and detection channel. The mix must make the island legible to a player with their eyes closed, and it must never punish a player who cannot hear it.

Four rules govern audio:

1. **The signal is the melody.** Music supports the Array; it does not compete with it.
2. **Silence is an asset.** The Hard Pulse is defined by what stops.
3. **Every cue has a source.** No sound plays without a visible or implied emitter.
4. **The Listen verb changes the mix, not just the volume.** It rebalances the world.

---

## J.1 Music direction

### J.1.1 Palette

| Element | Description |
|---|---|
| Core instrument | Detuned analogue drone |
| Secondary | Prepared piano, bowed metal, low strings |
| Rhythm | None in exploration; pulse-like in tension |
| Vocals | Wordless female voice, used sparingly |
| Electronics | Radio static, carrier tones, tape wow |
| Silence | Frequent; music is absent more often than present |

### J.1.2 Music structure

Music is built as vertical layers, not as tracks that start and stop.

| Layer | Content | Trigger |
|---|---|---|
| Bed | Low drone | Region enter |
| Pulse | Rhythmic low tone | Alert or Hard Pulse approach |
| Melody | Bowed metal motif | Emotional beat |
| Choir | Wordless voice | Choir territory |
| Resolution | Major third | Ending only |

### J.1.3 Cue list

| Cue | Length | Used in |
|---|---|---|
| `MUS_Title_Wind` | 2:10 | Main menu |
| `MUS_Act1_Drift` | 3:20 | Act I exploration |
| `MUS_Act2_Green` | 3:40 | Act II jungle |
| `MUS_Act3_Stone` | 4:00 | Act III Hollows |
| `MUS_Act4_Claim` | 3:30 | Act IV politics |
| `MUS_Act5_Charge` | 4:20 | M29 |
| `MUS_Reunion` | 2:40 | M26 |
| `MUS_Ledger` | 3:10 | M28 |
| `MUS_Burst` | 1:30 | M30 Part C |
| `MUS_Ending_Clear` | 2:00 | Clear Sky |
| `MUS_Ending_Black` | 2:00 | Black Box |
| `MUS_Ending_Open` | 2:20 | Open Channel |
| `MUS_Ending_Watch` | 2:20 | Standing Watch |

### J.1.4 Rules

1. Music never plays during a radio voice line.
2. Music ducks 6 dB under dialogue and 12 dB under the Listen verb.
3. No cue exceeds four minutes without a loop point.
4. The ending cues are the only cues with a resolved major harmony.
5. Music is mixed to be felt, not heard: −18 dB under ambience at rest.

---

## J.2 Ambience

### J.2.1 Region beds

| Region | Bed layers |
|---|---|
| Wreck Coast | Surf, wind, gull, wreck creak |
| Tideline | Surf, voices, fire, timber |
| Greenroof | Canopy drip, insects, birds, distant water |
| Silverfall | Water, concrete hum, wind |
| Meridian Annex | Wind through glass, drip, electrical buzz |
| Wreck Harbor | Water, crane, gulls, metal |
| The Hollows | Drip, resonance, low stone |
| Cinder Ridge | Wind, scree, pylon hum |
| Lumen | Wind, dish hum, snow |
| Cormorant Tower | Wind, cable, height |

### J.2.2 Ambience rules

1. Every region has at least three layers: weather, wildlife and place.
2. Layers are spatialised where the source is local and stereo where it is environmental.
3. No bed loops audibly; each has a 60 s variation cycle.
4. Ambience ducks under dialogue by 4 dB and under Listen by 8 dB.
5. Interior reverb is authored per room, not global.

### J.2.3 Acceptance criteria

| # | Criterion |
|---|---|
| J2-AC-01 | Every region has a distinct bed |
| J2-AC-02 | No bed has an audible loop point |
| J2-AC-03 | Interior reverb matches room size |
| J2-AC-04 | Ambience ducks under voice |

---

## J.3 Wildlife and weather

### J.3.1 Wildlife cues

| Creature | Cue | Behaviour |
|---|---|---|
| Gull | Call, wing flap | Rises when disturbed |
| Boar | Snort, charge | Territorial |
| Goat | Bleat, hoof | Flee |
| Rat | Scurry, squeak | Scavenge |
| Eel | Splash, strike | Water hazard |
| Insects | Layer | Jungle density |

### J.3.2 Weather cues

| Weather | Layers |
|---|---|
| Clear | Wind, distant surf, birds |
| Rain | Rain on surfaces, drips, runoff |
| Storm | Rain, thunder, wind gusts, debris |
| Fog | Muffled wind, distant horn |
| Pulse | Dropout, carrier hum, then silence |

### J.3.3 Rules

1. Wildlife cues are the player's early warning system; they must be reliable.
2. Rain masks footsteps by 50%, and the mix says so.
3. Thunder is delayed by distance and never used as a jump scare.
4. The pulse cuts all electronic ambience and leaves only wind and blood.
5. Weather transitions crossfade over 8 s.

---

## J.4 Footsteps and surfaces

### J.4.1 Surface set

| Surface | Material | Noise radius |
|---|---|---|
| Sand | Soft, shifting | 3 m |
| Gravel | Crunch | 6 m |
| Wet rock | Slick, slap | 4 m |
| Dry rock | Hard | 7 m |
| Mud | Suck | 5 m |
| Metal grating | Ring | 10 m |
| Timber | Hollow | 8 m |
| Vegetation | Rustle | 5 m |
| Water | Splash | 8 m |
| Snow | Crunch | 6 m |

### J.4.2 Rules

1. Every footstep is chosen by surface, speed and load.
2. Load adds a gear rattle layer.
3. Injury adds a limp rhythm and a breath layer.
4. Crouch reduces volume by 12 dB, not just radius.
5. Footsteps are the player's main noise source and must be readable.

### J.4.3 Acceptance criteria

| # | Criterion |
|---|---|
| J4-AC-01 | Every surface has a distinct footstep |
| J4-AC-02 | Speed changes the step rhythm |
| J4-AC-03 | Load and injury add layers |
| J4-AC-04 | Crouch is audibly quieter |

---

## J.5 Combat audio

### J.5.1 Layers

| Event | Sound |
|---|---|
| Melee swing | Whoosh, impact |
| Gunshot | Crack, tail, shell |
| Suppression | Whiz, impact |
| Hit | Body impact, grunt |
| Downed | Breath, crawl |
| Death | Fall, silence |
| Reload | Mechanical |
| Alarm | Siren, radio |

### J.5.2 Rules

1. Gunshots are the loudest player-made sound and are audible at 80 m.
2. Combat music is a pulse layer, not a theme.
3. Enemy voice barks communicate state: contact, flank, reload, retreat.
4. No gore sounds; impact and breath carry the weight.
5. Combat ends with a silence that lasts at least 3 s.

---

## J.6 Radio and signal audio

### J.6.1 Radio chain

```
Voice → band-pass → compression → carrier tone → static layer → speaker
```

### J.6.2 Parameters

| Parameter | Range | Effect |
|---|---|---|
| Frequency | 100–180 MHz | Selects channel |
| Signal strength | 0–1 | Volume and noise floor |
| Clarity | 0–1 | Band-pass width and distortion |
| Interference | 0–1 | Static and dropout |
| Distance | — | Delay and attenuation |

### J.6.3 Rules

1. A strong but unclear signal is intelligible only in fragments.
2. The carrier tone is always present under voice.
3. Tuning produces a heterodyne whistle that resolves at the channel centre.
4. The PSN acknowledgement is two tones, 1,200 Hz and 1,800 Hz, 0.6 s each.
5. The final burst is a 0.4 s data scream, not a voice.

### J.6.4 Acceptance criteria

| # | Criterion |
|---|---|
| J6-AC-01 | Tuning is continuous and audible |
| J6-AC-02 | Clarity and strength are independent |
| J6-AC-03 | The acknowledgement is recognisable |
| J6-AC-04 | The burst is distinct from all other audio |

---

## J.7 Voice acting

### J.7.1 Cast

| Character | Lines `[TARGET]` | Priority |
|---|---|---|
| Rowan | 620 | P0 |
| Noor | 380 | P0 |
| Ostrander | 260 | P0 |
| Nuwan | 210 | P0 |
| Isha | 190 | P0 |
| Miri | 150 | P0 |
| Vask | 170 | P0 |
| Strand | 140 | P1 |
| Kestrel | 160 | P1 |
| Cantor | 140 | P1 |
| Hal | 120 | P1 |
| Pell | 90 | P2 |
| Maren | 80 | P1 |
| Rusk | 40 | P2 |
| **Total** | **2,750** | |

### J.7.2 Recording rules

1. Record in a treated room at 48 kHz, 24-bit.
2. Every line has a slate, a transcript and a scene reference.
3. Alternate takes are kept for emotional lines.
4. Pronunciation guide for invented names: Vessa (VESS-ah), Ostrander (OH-strander), Nuwan (noo-WAHN), Isha (EE-shah), Cormorant (KOR-muh-rant).
5. No voice is synthesised for a principal character.

### J.7.3 Performance direction

| Character | Direction |
|---|---|
| Rowan | Dry, precise, tired; never sarcastic |
| Noor | Fast, clipped, warm underneath |
| Ostrander | Calm, unhurried, never shouts |
| Nuwan | Measured, formal, kind |
| Isha | Blunt, practical |
| Miri | Warm, direct |
| Vask | Controlled, guilty |
| Strand | Procedural, not sadistic |
| Kestrel | Businesslike, amused |
| Cantor | Ritual cadence, not creepy |
| Hal | Quiet, fast, nervous |
| Pell | Storyteller |
| Maren | Professional, calm under pressure |
| Rusk | Academic, urgent |

---

## J.8 Implementation

### J.8.1 Architecture

| Layer | Technology |
|---|---|
| Engine | Unity Audio |
| Mixer | Unity Audio Mixer with snapshot system |
| Spatialisation | Unity spatialiser, HRTF off by default |
| Reverb | Per-room reverb zones |
| Music | Layered stems with horizontal re-sequencing |
| Voice | Event-driven, subtitle-synced |
| Middleware | None in v1.0; FMOD is a stretch goal |

### J.8.2 Mixer buses

```
Master
 ├─ Music
 ├─ Ambience
 ├─ SFX
 │   ├─ World
 │   ├─ Player
 │   └─ Combat
 ├─ Voice
 ├─ UI
 └─ Radio
```

### J.8.3 Snapshots

| Snapshot | Change |
|---|---|
| Exploration | Baseline |
| Listen | Wind −12 dB, music −12 dB, signal +6 dB |
| Dialogue | Ambience −4 dB, music −6 dB |
| Combat | Music +3 dB, world −3 dB |
| Pulse | All electronic buses muted, wind +6 dB |
| Underwater | Low-pass 800 Hz, reverb large |
| Cinematic | Dialogue priority, dynamic range reduced |

### J.8.4 Rules

1. Every sound is assigned to exactly one bus.
2. Snapshots blend over 0.5 s, except Pulse, which cuts in 0.1 s.
3. Voice priority is highest; nothing ducks voice except the Listen verb.
4. The radio bus has its own compressor and band-pass.
5. No sound bypasses the mixer.

---

## J.9 Mixing and loudness

### J.9.1 Targets

| Metric | Target |
|---|---|
| Integrated loudness | −18 LUFS |
| True peak | −1 dBTP |
| Dialogue | −24 LUFS short-term |
| Music | −26 LUFS short-term |
| Ambience | −30 LUFS short-term |
| SFX | −20 LUFS short-term |
| Dynamic range | 14 LU |

Targets are `[TARGET]`, not measurements. No loudness meter reading is claimed until a build is measured.

### J.9.2 Dynamic range options

| Option | Effect |
|---|---|
| Full | Cinematic dynamic range |
| Medium | Compressed 6 dB |
| Night | Compressed 12 dB, dialogue boosted |

### J.9.3 Rules

1. Dialogue is always intelligible at the Night setting.
2. No sound clips the master.
3. The Listen verb never boosts a sound above dialogue.
4. The pulse silence is absolute on electronic buses.
5. Loudness is measured on the final build, not on stems.

---

## J.10 Audio accessibility

| Feature | Implementation |
|---|---|
| Subtitles | Speaker, text, sound description |
| Visual cues | Directional ring for key sounds |
| Mono mix | Option |
| Dynamic range | Three presets |
| Frequency shift | Option for hearing loss |
| Vibration | Controller cues for impacts |
| Captions | Music and ambience described |

### J.10.1 Rules

1. Every navigation cue has a visual equivalent.
2. Every voice line has a subtitle.
3. Captions describe non-speech sound.
4. The Listen verb has a visual mode.
5. No accessibility option changes the story.

---

## J.11 Audio acceptance summary

| Area | Acceptance |
|---|---|
| Music | Layered, ducks under voice, resolved only at endings |
| Ambience | Three layers per region, no audible loops |
| Wildlife | Reliable early warning |
| Weather | Rain masks, pulse silences |
| Footsteps | Surface, speed, load, injury |
| Combat | Loud, readable, ends in silence |
| Radio | Continuous tuning, carrier, acknowledgement |
| Voice | 2,750 lines, recorded, transcribed |
| Implementation | One bus per sound, snapshots, no bypass |
| Mixing | −18 LUFS target, three dynamic ranges |
| Accessibility | Visual cues, captions, mono |

---

*End of §J*
# §K. CINEMATICS

## K.0 Design intent

Cinematics are used sparingly. The game tells most of its story through play, and a cutscene that could be a playable moment is a design failure. When a cinematic is used, it exists for one of four reasons:

1. **To establish scale** the player cannot see in gameplay (the island, the Tower, the storm).
2. **To hold a face** at a moment where the player must read a person, not a room.
3. **To mark a threshold** between acts, where control would blur the change.
4. **To deliver the ending** the player earned, without asking them to perform it again.

Every cinematic is in-engine, real-time, skippable after first view, and subtitled.

---

## K.1 Cinematic inventory

| ID | Title | Duration | Trigger | Skippable | Type |
|---|---|---|---|---|---|
| C01 | The Fall | 2:10 | New game | No (first), yes after | In-engine |
| C02 | The Island | 0:45 | M1 end | Yes | In-engine |
| C03 | Tideline | 0:50 | M5 entry | Yes | In-engine |
| C04 | The Pulse | 0:40 | M10 mid | No | In-engine |
| C05 | The Choir | 0:55 | M16 entry | Yes | In-engine |
| C06 | The Reunion | 1:40 | M26 entry | Yes | In-engine |
| C07 | The Ledger | 1:20 | M28 mid | Yes | In-engine |
| C08 | The Window | 0:35 | D12 open | Yes | In-engine |
| C09 | The Long Night | 0:50 | M29 start | Yes | In-engine |
| C10 | The Burst | 1:10 | M30 Part C | No | In-engine |
| C11 | Clear Sky | 2:00 | Ending | Yes | In-engine |
| C12 | Black Box | 2:00 | Ending | Yes | In-engine |
| C13 | Open Channel | 2:20 | Ending | Yes | In-engine |
| C14 | Standing Watch | 2:20 | Ending | Yes | In-engine |
| C15 | Act I transition | 0:30 | M6 end | Yes | In-engine |
| C16 | Act II transition | 0:30 | M12 end | Yes | In-engine |
| C17 | Act III transition | 0:30 | M18 end | Yes | In-engine |
| C18 | Act IV transition | 0:30 | M28 end | Yes | In-engine |

**Total runtime:** approximately 21.6 minutes, about 4.4% of the 486-minute campaign. `[ESTIMATE]`

---

## K.2 Opening — C01 The Fall

### K.2.1 Purpose

Establish Rowan, Maren, the crash and the island in one continuous sequence, and teach the player that the game will not explain everything.

### K.2.2 Shot list

| Shot | Duration | Camera | Action |
|---|---|---|---|
| 1 | 0:20 | Exterior, wide | Aircraft in a squall, coast below |
| 2 | 0:15 | Cockpit, handheld | Rowan and Maren, instruments failing |
| 3 | 0:25 | Cockpit, close | Maren's decision; Rowan's objection |
| 4 | 0:20 | Exterior, tracking | Descent through cloud |
| 5 | 0:30 | Interior, chaos | Impact sequence, water |
| 6 | 0:20 | Underwater, slow | Rowan pulled free |

### K.2.3 Rules

1. No dialogue explains the Array, the island or the mission.
2. Maren is given a name, a voice and a decision; he is not a disposable pilot.
3. The crash is violent but not gory.
4. The last shot hands control to the player in the flooding cockpit.
5. The sequence is skippable only after first viewing.

### K.2.4 Technical method

Real-time in-engine. The aircraft is a hero prop with a scripted destruction pass. Water is the URP water shader with a scripted rise. The cockpit is a separate set from the M1 playable cockpit, matched by camera and lighting.

---

## K.3 Act transitions

### K.3.1 Purpose

Mark the change of act with a short, wordless passage that shows time passing and the island changing.

| Transition | Image | Sound |
|---|---|---|
| C15 Act I | Dawn over the ridge, smoke from Tideline | Wind, distant gull |
| C16 Act II | Rain on the dam, spillway running | Water, concrete hum |
| C17 Act III | The Hollows breathing, lantern light | Drip, low resonance |
| C18 Act IV | The Tower at dusk, lights coming on | Wind, cable hum |

### K.3.2 Rules

1. No dialogue.
2. No new information; only mood and time.
3. Each transition is under 30 s.
4. The player's current equipment and injuries are visible in the frame.

---

## K.4 The Pulse — C04

### K.4.1 Purpose

Show the Hard Pulse once, from inside, so that every later pulse is recognised by the player rather than explained by the HUD.

### K.4.2 Structure

| Beat | Duration | Event |
|---|---|---|
| 1 | 0:05 | Lights flicker |
| 2 | 0:10 | HUD dies; sound drops |
| 3 | 0:15 | The world goes silent; dust rises |
| 4 | 0:10 | The pulse passes; sound returns |

### K.4.3 Rules

1. No cutaway; the camera stays on Rowan.
2. The silence is absolute on electronic buses.
3. The sequence is not skippable the first time; it is a rule, not a treat.
4. Photosensitivity: no strobe; the pulse is a pressure, not a flash.

---

## K.5 The Choir — C05

### K.5.1 Purpose

Introduce the Hollow Choir as people with a ritual, not as monsters in a cave.

### K.5.2 Shot list

| Shot | Duration | Camera | Action |
|---|---|---|---|
| 1 | 0:15 | Wide, cave | Lanterns in the dark |
| 2 | 0:15 | Medium | Choir singing; faces lit |
| 3 | 0:15 | Close | The Cantor's mask |
| 4 | 0:10 | Wide | The path opens |

### K.5.3 Rules

1. The Choir is never framed as threatening.
2. The song is diegetic and continues into gameplay.
3. The Cantor is seen before he speaks.

---

## K.6 The Reunion — C06

### K.6.1 Purpose

Pay off eleven days of pursuit in ninety seconds, and refuse the easy embrace.

### K.6.2 Shot list

| Shot | Duration | Camera | Action |
|---|---|---|---|
| 1 | 0:15 | Corridor | Rowan enters the Resonance Lab |
| 2 | 0:20 | Two-shot | Noor turns; she is thinner, angrier |
| 3 | 0:25 | Close | Noor checks the door, not Rowan |
| 4 | 0:20 | Two-shot | The first exchange; no embrace |
| 5 | 0:20 | Wide | The Array behind them |

### K.6.3 Rules

1. No hug. No music swell until the last five seconds.
2. Noor's first line is practical, not emotional.
3. Rowan's first line is a question about the crash, not about Noor's health.
4. The scene ends with work, not reconciliation.

---

## K.7 The Ledger — C07

### K.7.1 Purpose

Make the accounting visible. The player must see the wrecks, the windows and the payments as a list, not as a monologue.

### K.7.2 Structure

| Beat | Duration | Content |
|---|---|---|
| 1 | 0:20 | The vault opens |
| 2 | 0:30 | The wreck list scrolls; names and dates |
| 3 | 0:20 | Noor's Retune Model appears |
| 4 | 0:10 | Rowan's face |

### K.7.3 Rules

1. The list is readable; no speed-scrolling text.
2. At least three wreck names from Part 1 appear.
3. No voice-over explains the list; the player reads it.
4. The scene can be paused to read.

---

## K.8 The Window — C08

### K.8.1 Purpose

Mark the point of no return.

### K.8.2 Structure

| Beat | Duration | Event |
|---|---|---|
| 1 | 0:10 | The tuning room; the clock |
| 2 | 0:10 | The charger breaker |
| 3 | 0:10 | Noor's nod |
| 4 | 0:05 | The handle turns |

### K.8.3 Rules

1. No dialogue after the handle turns.
2. The player's frame choice is visible on the console.
3. The scene ends with control, not a fade.

---

## K.9 The Long Night — C09

### K.9.1 Purpose

Establish the assault's scale before the player has to survive it.

### K.9.2 Structure

| Beat | Duration | Event |
|---|---|---|
| 1 | 0:15 | The ridge at dusk; lights |
| 2 | 0:20 | Warden vehicles on the road |
| 3 | 0:15 | The Tower; the bank meter |

### K.9.3 Rules

1. The enemy is shown as organised, not as a horde.
2. Vask is visible among them, not yet committed.
3. The scene ends with the first charger ramp tone.

---

## K.10 The Burst — C10

### K.10.1 Purpose

Deliver the mechanical payoff: 64 symbols, 384 bits, 0.4 seconds.

### K.10.2 Structure

| Beat | Duration | Event |
|---|---|---|
| 1 | 0:20 | Frame assembly; cells fill |
| 2 | 0:15 | Authentication; signature and tag |
| 3 | 0:10 | The breaker closes |
| 4 | 0:05 | The burst; white frame |
| 5 | 0:20 | Silence; the acknowledgement |

### K.10.3 Rules

1. The frame strip is visible and counts up to 64.
2. The burst is a single static white frame, not a strobe.
3. The acknowledgement is the two-tone PSN signal.
4. No dialogue during the burst.
5. The scene is not skippable the first time.

---

## K.11 Endings

### K.11.1 Shared structure

All four endings use the same five-beat structure, with different content.

| Beat | Duration | Function |
|---|---|---|
| 1 | 0:20 | The tuning room, after |
| 2 | 0:30 | The acknowledgement |
| 3 | 0:30 | The island, from above |
| 4 | 0:30 | One character's outcome |
| 5 | 0:10 | Title card |

### K.11.2 Clear Sky — C11

| Beat | Content |
|---|---|
| 1 | Rowan alone on the floor |
| 2 | PSN receipt code |
| 3 | The island, unchanged or damaged |
| 4 | A Tideline resident looking at the sky |
| 5 | "CLEAR SKY" |

### K.11.3 Black Box — C12

| Beat | Content |
|---|---|
| 1 | Rowan at the console, evidence sealed |
| 2 | PSN acknowledgement, slower |
| 3 | The island, with the Throat visible |
| 4 | Ostrander in custody, or absent |
| 5 | "BLACK BOX" |

### K.11.4 Open Channel — C13

| Beat | Content |
|---|---|
| 1 | The Counterweight engaged; the Throat closing |
| 2 | The PSN receiving the handover |
| 3 | The island, Sealed |
| 4 | Noor transmitting the archive |
| 5 | "OPEN CHANNEL" |

### K.11.5 Standing Watch — C14

| Beat | Content |
|---|---|
| 1 | The oversight block written |
| 2 | The PSN acknowledgement with an inspector's code |
| 3 | The island, masts live |
| 4 | Ostrander signing, or Vask |
| 5 | "STANDING WATCH" |

### K.11.6 Rules

1. No ending is visually punished.
2. Each ending shows the island's physical state honestly.
3. Each ending names one character's outcome, not all.
4. The title card is the last frame.
5. Credits follow all four.

---

## K.12 Camera and performance

### K.12.1 Camera language

| Shot type | Use |
|---|---|
| Wide establishing | Island, Tower, dam |
| Handheld medium | Crash, combat aftermath |
| Static two-shot | Dialogue |
| Slow push-in | Realisation |
| High angle | Scale, helplessness |
| Low angle | The Tower, the Array |

### K.12.2 Rules

1. No Dutch angle unless the world is literally tilted.
2. No whip pans.
3. No camera shake in dialogue.
4. Cuts are motivated by look or movement.
5. The camera never crosses the 180-degree line in a conversation.

### K.12.3 Performance capture

Cinematics use keyframed animation, not performance capture. Faces use the shared blend-shape set. Body language carries the performance; the voice carries the emotion.

---

## K.13 Technical method

### K.13.1 Pipeline

| Step | Tool |
|---|---|
| Layout | Unity scene with greybox |
| Animation | Blender, exported as FBX |
| Camera | Unity Timeline with Cinemachine |
| Lighting | Baked plus probe |
| Audio | Timeline audio tracks |
| Subtitles | Localisation table |
| Render | Real-time, no pre-render |

### K.13.2 Rules

1. Every cinematic is a Timeline asset with a playable director.
2. Every cinematic has an entry and exit camera blend.
3. Every cinematic can be skipped with one input after first view.
4. Skipping jumps to the post-cinematic state, never to a broken state.
5. No cinematic loads a new scene mid-sequence.

### K.13.3 Acceptance criteria

| # | Criterion |
|---|---|
| K13-AC-01 | Every cinematic plays in-engine on both platforms |
| K13-AC-02 | Skipping never breaks mission state |
| K13-AC-03 | Every cinematic has subtitles |
| K13-AC-04 | No cinematic exceeds its budgeted duration by more than 10% |

---

## K.14 Cinematic acceptance summary

| Area | Acceptance |
|---|---|
| Inventory | 18 cinematics, ~21 minutes |
| Opening | Establishes character, crash and island without exposition |
| Transitions | Wordless, under 30 s |
| Pulse | Teaches the rule once |
| Reunion | Refuses the easy embrace |
| Ledger | Readable accounting |
| Burst | Full frame accounting, static flash |
| Endings | Four, shared structure, honest island state |
| Camera | Classical, motivated, no gimmicks |
| Method | Real-time, Timeline, skippable, subtitled |

---

*End of §K*
# §L. UNITY 6 URP ARCHITECTURE

## L.0 Principles

The architecture exists to make a small team fast and a large game maintainable. Five principles govern it:

1. **Data over code.** Missions, dialogue, items, enemies and frames are data assets, not hard-coded classes.
2. **One event bus.** Systems communicate through typed events, not through direct references to each other.
3. **Scenes are spaces.** A scene is a place, not a feature. Missions are data that run inside places.
4. **Save everything that matters.** If a choice can be remembered, it is in the save schema.
5. **Test the seams.** The parts most likely to break are the boundaries between systems, so those boundaries have tests.

---

## L.1 Project structure

### L.1.1 Folder layout

```
Assets/
  _Project/
    Art/
    Animations/
    Audio/
    Data/
      Missions/
      Objectives/
      Dialogue/
      Items/
      Enemies/
      Encounters/
      Frames/
      Weather/
      Difficulty/
    Prefabs/
      Player/
      AI/
      Props/
      Official/
      UI/
    Scenes/
      Bootstrap.unity
      MainMenu.unity
      World.unity
      Region_WreckCoast.unity
      Region_Tideline.unity
      Region_Greenroof.unity
      Region_Silverfall.unity
      Region_Annex.unity
      Region_Harbor.unity
      Region_Hollows.unity
      Region_CinderRidge.unity
      Region_Lumen.unity
      Region_Tower.unity
    Scripts/
      Core/
      Data/
      Gameplay/
      AI/
      UI/
      Audio/
      Editor/
    Settings/
      URP/
      Input/
      Addressables/
    UI/
  ThirdParty/
  Tests/
    EditMode/
    PlayMode/
```

### L.1.2 Assemblies

| Assembly | Depends on | Contains |
|---|---|---|
| `NexusForge.Core` | — | Event bus, service locator, save primitives, utilities |
| `NexusForge.Data` | Core | ScriptableObject definitions, IDs, validation |
| `NexusForge.Gameplay` | Core, Data | Player, interaction, inventory, missions, puzzles |
| `NexusForge.AI` | Core, Data, Gameplay | Perception, behaviour, navigation |
| `NexusForge.UI` | Core, Data, Gameplay | Screens, HUD, binding |
| `NexusForge.Audio` | Core, Data | Mixer, snapshots, radio |
| `NexusForge.Editor` | All | Validators, inspectors, build tools |
| `NexusForge.Tests` | All | Edit and play mode tests |

**Rule.** Gameplay never references UI. UI observes events. AI never references UI or Audio directly.

---

## L.2 Bootstrap and services

### L.2.1 Bootstrap scene

The Bootstrap scene loads once and persists. It contains:

| Object | Service |
|---|---|
| `GameManager` | Game state, pause, scene flow |
| `SaveManager` | Save and load |
| `AudioManager` | Mixer, snapshots, music |
| `InputManager` | Input actions, rebinding |
| `UIManager` | Screen stack, HUD |
| `MissionManager` | Mission state machine |
| `WorldState` | Persistent world flags |
| `EventBus` | Typed events |
| `AddressablesLoader` | Async asset loading |

### L.2.2 Service access

Services are registered in a lightweight locator during Bootstrap and resolved through interfaces. No gameplay class uses `FindObjectOfType`.

```csharp
public interface IGameService { }
public interface ISaveService : IGameService { void Save(int slot); void Load(int slot); }
public interface IMissionService : IGameService { void Start(string missionId); void Complete(string missionId); }
```

### L.2.3 Acceptance criteria

| # | Criterion |
|---|---|
| L2-AC-01 | Bootstrap is the only persistent scene |
| L2-AC-02 | No gameplay class calls FindObjectOfType |
| L2-AC-03 | Every service has an interface |
| L2-AC-04 | Services survive region loads |

---

## L.3 Scenes and world streaming

### L.3.1 Scene roles

| Scene | Role | Loaded |
|---|---|---|
| Bootstrap | Services | Always |
| MainMenu | Menu | On boot |
| World | Persistent world root | With gameplay |
| Region_* | Playable spaces | Additive by proximity |
| Mission overlays | Scripted set pieces | Additive by mission |

### L.3.2 Region load flow

```
Player enters trigger
  → RegionStreamer.Request(regionId)
  → Addressables.LoadSceneAsync(region, Additive)
  → OnRegionLoaded event
  → MissionManager checks mission prerequisites
  → AI warm tier activates
```

### L.3.3 Rules

1. Region scenes contain no services and no player.
2. Region scenes expose spawn points and bounds.
3. Only one region unloads at a time to avoid hitches.
4. Mission overlays are additive and unloaded on completion.
5. The World scene holds shared lighting, weather and audio zones.

---

## L.4 Data model

### L.4.1 Core ScriptableObjects

| Asset | Purpose | Key fields |
|---|---|---|
| `MissionDefinition` | One mission | id, title, act, region, duration, objectives, triggers, dependencies, savePoints |
| `ObjectiveDefinition` | One objective | id, text, type, target, optional, completion |
| `DialogueGraph` | One conversation | nodes, choices, conditions, effects |
| `ItemDefinition` | One item | id, name, weight, stack, category, icon |
| `EnemyDefinition` | One archetype | stats, perception, behaviour, loot |
| `EncounterDefinition` | One encounter | spawns, waves, triggers, exit |
| `FrameDefinition` | One frame layout | fields, symbols, bits, demand, gates |
| `WeatherProfile` | One weather state | VFX, audio, gameplay modifiers |
| `DifficultyProfile` | One difficulty | multipliers |

### L.4.2 Mission definition example

```csharp
[CreateAssetMenu(menuName = "LAST SIGNAL/Mission")]
public class MissionDefinition : ScriptableObject
{
    public string id;                 // "M01"
    public string title;              // "DEAD AIR"
    public int act;                   // 1
    public string regionId;           // "WreckCoast"
    public int estimatedMinutes;      // 12
    public ObjectiveDefinition[] objectives;
    public MissionTrigger[] triggers;
    public string[] dependencies;     // ["M00"]
    public SavePointDefinition[] savePoints;
    public string[] testCaseIds;
}
```

### L.4.3 Validation

An editor validator checks every mission on import:

| Check | Fail |
|---|---|
| Unique id | Duplicate id |
| Title matches Part 1 | Mismatch |
| Duration present | Zero |
| Objectives non-empty | Empty |
| Test cases present | Empty |
| Region exists | Missing scene |
| Dependencies resolve | Missing mission |

### L.4.4 Acceptance criteria

| # | Criterion |
|---|---|
| L4-AC-01 | Every mission is a data asset, not a scene script |
| L4-AC-02 | Every data asset has a stable string id |
| L4-AC-03 | The validator runs on import and in CI |
| L4-AC-04 | No mission id is hard-coded in gameplay |

---

## L.5 Mission runtime

### L.5.1 Mission state machine

```
Dormant → Available → Active → Completed
                    ↘ Failed → Retry → Active
```

### L.5.2 Mission runner

```csharp
public class MissionRunner : MonoBehaviour
{
    MissionDefinition mission;
    MissionState state;
    Dictionary<string, ObjectiveState> objectives;

    public void StartMission(MissionDefinition def) { ... }
    public void CompleteObjective(string id) { ... }
    public void FailMission(FailureReason reason) { ... }
    public void RetryFromCheckpoint() { ... }
}
```

### L.5.3 Trigger system

| Trigger type | Fires when |
|---|---|
| `OnEnter` | Player enters a volume |
| `OnInteract` | Player interacts with an object |
| `OnItem` | Item added to inventory |
| `OnFlag` | World flag set |
| `OnTimer` | Mission timer elapses |
| `OnDialogue` | Dialogue node completes |
| `OnCombat` | Encounter resolved |

### L.5.4 Rules

1. Triggers are data, not code.
2. A trigger fires once unless marked repeatable.
3. A mission can have at most one active checkpoint.
4. Failure never destroys the save.
5. Completion writes flags before the next mission loads.

---

## L.6 Player architecture

### L.6.1 Components

| Component | Responsibility |
|---|---|
| `PlayerController` | Movement state machine |
| `PlayerCamera` | Third and first person, blending |
| `PlayerInteraction` | Target selection, hold, prompts |
| `PlayerInventory` | Pack, belt, equipment |
| `PlayerHealth` | Health, injuries, pain |
| `PlayerNeeds` | Hydration, calories, warmth, rest |
| `PlayerCarry` | Load tier, component carry |
| `PlayerAnimator` | Animation state and events |
| `PlayerInput` | Input System wrapper |

### L.6.2 Movement state machine

```csharp
public enum LocomotionState { Idle, Walk, Run, Crouch, Climb, Mantle, Swim, Fall, Downed }
```

Transitions are guarded by a `CanTransition` method that checks load, injury, stamina and context. No transition is allowed from a scripted state without an explicit release.

### L.6.3 Interaction flow

```
Raycast or sphere cast
  → IInteractable found
  → CanInteract?
  → Show prompt
  → Input held
  → Progress
  → Complete → IInteractable.Interact(player)
```

### L.6.4 Acceptance criteria

| # | Criterion |
|---|---|
| L6-AC-01 | Movement is a single state machine |
| L6-AC-02 | Interaction uses an interface, not type checks |
| L6-AC-03 | Camera blending is time-based, not frame-based |
| L6-AC-04 | Input is read only through the Input System |

---

## L.7 Inventory and items

### L.7.1 Model

```csharp
[Serializable] public class ItemStack { public string itemId; public int count; public float condition; }
public class Inventory {
    ItemStack[] pack = new ItemStack[12];
    ItemStack[] belt = new ItemStack[4];
    ItemStack back;
    List<string> evidence;
}
```

### L.7.2 Rules

1. Items are referenced by string id, resolved through an `ItemDatabase`.
2. Evidence is a separate list and cannot be removed by normal operations.
3. Components are not `ItemStack`; they are `ComponentState` objects with damage and custody.
4. The inventory raises `OnInventoryChanged` after every mutation.
5. The save schema stores ids and counts, not object references.

---

## L.8 Dialogue

### L.8.1 Graph model

| Node type | Fields |
|---|---|
| Line | speaker, text, audio, next |
| Choice | options, conditions, effects |
| Branch | condition, trueNode, falseNode |
| Event | eventName, payload |
| End | — |

### L.8.2 Runtime

```csharp
public class DialogueRunner {
    DialogueGraph graph;
    DialogueNode current;
    public void Start(string graphId) { ... }
    public void Choose(int index) { ... }
    public event Action<string> OnLine;
}
```

### L.8.3 Rules

1. Dialogue never blocks the main thread; audio is async.
2. Conditions are evaluated against `WorldState`, not against UI.
3. Effects are typed commands, not arbitrary code.
4. Every line has a stable id for localisation.
5. Skipping a line completes its events.

---

## L.9 Save and load

### L.9.1 Save flow

```
SaveManager.Save(slot)
  → Gather: player, world, story, social, signal, meta
  → Serialize to JSON
  → Write temp file
  → Verify hash
  → Replace slot
  → Raise OnSaved
```

### L.9.2 Load flow

```
SaveManager.Load(slot)
  → Read file
  → Verify version
  → Migrate if needed
  → Deserialize
  → Restore services
  → Load region
  → Restore player and world
  → Raise OnLoaded
```

### L.9.3 Rules

1. Saves are versioned integers.
2. A save is never overwritten until the new file verifies.
3. Migration is a chain of pure functions.
4. Corrupt saves fall back to the previous slot.
5. No save is written during a cinematic or a scene load.

### L.9.4 Save schema

The full schema is in Appendix D. The top-level sections are `meta`, `player`, `world`, `story`, `social`, `signal`.

---

## L.10 AI architecture

### L.10.1 Components

| Component | Responsibility |
|---|---|
| `AIBrain` | Decision tick, blackboard |
| `AIPerception` | Sight, hearing, memory |
| `AIPatrol` | Route following |
| `AICombat` | Cover, fire, retreat |
| `AIGroup` | Alert bus, coordination |
| `AINavigation` | NavMesh and off-mesh |
| `AIAnimation` | State-driven animation |

### L.10.2 Decision model

Utility scoring chooses between behaviours; a small behaviour tree executes the chosen one. This avoids a giant tree and keeps tuning readable.

```csharp
float ScorePatrol() => basePatrol + threatPenalty;
float ScoreInvestigate() => suspicion * 2f;
float ScoreCombat() => alert * 3f + healthFactor;
float ScoreFlee() => (1f - health) * 4f;
```

### L.10.3 Alert bus

```csharp
public class AlertBus {
    public void Report(AlertMessage msg);
    public event Action<AlertMessage> OnAlert;
}
```

Messages carry position, source, confidence and timestamp. Receivers never get the player's true position.

---

## L.11 Audio architecture

### L.11.1 Components

| Component | Responsibility |
|---|---|
| `AudioManager` | Mixer, snapshots |
| `MusicDirector` | Layered stems, transitions |
| `AmbienceZone` | Region beds, reverb |
| `RadioSystem` | Tuning, carrier, voice |
| `FootstepSystem` | Surface, speed, load |
| `VoicePlayer` | Dialogue audio, subtitles |

### L.11.2 Snapshot flow

```
Listen pressed → AudioManager.SetSnapshot("Listen", 0.5s)
Dialogue start → AudioManager.PushSnapshot("Dialogue")
Pulse start → AudioManager.SetSnapshot("Pulse", 0.1s)
```

### L.11.3 Rules

1. Audio never loads synchronously during gameplay.
2. Voice lines are Addressable by id.
3. Radio audio is routed through its own bus.
4. Snapshot changes are idempotent.

---

## L.12 UI architecture

### L.12.1 Model

| Layer | Responsibility |
|---|---|
| `UIManager` | Screen stack, input mode |
| `ScreenBase` | Show, hide, focus |
| `HudBinder` | Observes gameplay events |
| `InventoryView` | Binds inventory model |
| `MapView` | Binds explored regions |
| `DialogueView` | Binds dialogue runner |
| `FrameConsoleView` | Binds frame model |

### L.12.2 Rules

1. UI never mutates gameplay state directly; it sends commands.
2. UI observes events and polls models only on show.
3. Every screen has a focus target for controller input.
4. UI is canvas-based, with a separate world-space canvas for diegetic screens.
5. No UI allocates per frame.

---

## L.13 Addressables

### L.13.1 Groups

| Group | Content | Load |
|---|---|---|
| `Core` | Bootstrap, services, shared UI | Always |
| `Region_WreckCoast` | Region assets | Proximity |
| `Region_*` | Region assets | Proximity |
| `Characters` | Named characters | Mission |
| `Enemies` | Enemy archetypes | Region |
| `Audio_VO` | Voice lines | On demand |
| `Audio_Music` | Music stems | Act |
| `Official` | Four Fab assets | Region |

### L.13.2 Rules

1. Every Addressable has a stable address equal to its asset id.
2. No direct `Resources.Load`.
3. Handles are released on region unload.
4. Preload is budgeted; no preload exceeds 200 ms.
5. The build report lists every group and its size.

---

## L.14 Input System

### L.14.1 Actions

| Map | Actions |
|---|---|
| Player | Move, Look, Sprint, Crouch, Jump, Interact, Listen, Tune, Melee, Aim, Fire, Reload |
| UI | Navigate, Submit, Cancel, Tab |
| Dialogue | Advance, Choice1–4 |
| Photo | None |

### L.14.2 Rules

1. One `InputActionAsset` for the whole game.
2. Control schemes: KeyboardMouse, Gamepad.
3. Rebinding is persisted in the save's meta section.
4. UI and gameplay maps are switched, not layered.
5. No legacy `Input.GetKey`.

---

## L.15 Build configuration

### L.15.1 Player settings

| Setting | Windows | macOS |
|---|---|---|
| Scripting backend | IL2CPP | IL2CPP |
| API compatibility | .NET Standard 2.1 | .NET Standard 2.1 |
| Architecture | x86_64 | x86_64 and ARM64 |
| Graphics API | DirectX 12, Vulkan fallback | Metal |
| Colour space | Linear | Linear |
| Compression | LZ4HC | LZ4HC |
| Managed stripping | Medium | Medium |

### L.15.2 Quality tiers

| Tier | Target |
|---|---|
| Low | 1080p, shadows off, foliage reduced |
| Medium | 1080p, shadows low, foliage standard |
| High | 1440p, shadows high, foliage full |

### L.15.3 Build scripts

```bash
Unity -batchmode -quit -projectPath . \
  -executeMethod NexusForge.Editor.BuildPipeline.BuildWindows
Unity -batchmode -quit -projectPath . \
  -executeMethod NexusForge.Editor.BuildPipeline.BuildMacOS
```

### L.15.4 Rules

1. Every build is versioned `major.minor.patch+build`.
2. Every build writes a manifest of scenes, Addressables and settings.
3. No build ships with development cheats enabled.
4. Both platforms are built from the same commit.

---

## L.16 Event flow

### L.16.1 Core events

| Event | Publisher | Subscribers |
|---|---|---|
| `OnMissionStarted` | MissionManager | UI, Audio, Save |
| `OnObjectiveCompleted` | MissionRunner | UI, Audio |
| `OnItemAdded` | Inventory | UI, Mission |
| `OnEvidenceAdded` | Inventory | UI, Ending |
| `OnComponentMoved` | CarrySystem | UI, Mission |
| `OnAlertChanged` | AlertBus | UI, Audio, AI |
| `OnFrameArmed` | FrameConsole | Audio, Mission |
| `OnBurstFired` | FrameConsole | Cinematic, Save |
| `OnEndingResolved` | EndingResolver | UI, Save |

### L.16.2 Sequence — final burst

```
Player arms console
  → FrameConsole validates 64/384
  → OnFrameArmed
  → MissionRunner sets phase
  → Cinematic C10 plays
  → OnBurstFired
  → EndingResolver evaluates gates
  → OnEndingResolved
  → Save writes ending flag
  → Ending cinematic plays
```

### L.16.3 Rules

1. Events are structs or immutable classes.
2. No event carries a MonoBehaviour reference.
3. Subscribers unsubscribe on disable.
4. An event that changes save state is raised after the change, not before.

---

## L.17 Class diagram — core

```
┌─────────────────┐      ┌──────────────────┐
│   GameManager   │─────▶│  MissionManager  │
└────────┬────────┘      └────────┬─────────┘
         │                        │
         ▼                        ▼
┌─────────────────┐      ┌──────────────────┐
│   SaveManager   │      │  MissionRunner   │
└────────┬────────┘      └────────┬─────────┘
         │                        │
         ▼                        ▼
┌─────────────────┐      ┌──────────────────┐
│   WorldState    │◀────▶│  ObjectiveState  │
└─────────────────┘      └──────────────────┘
         ▲
         │
┌────────┴────────┐      ┌──────────────────┐
│    EventBus     │◀────▶│    UIManager     │
└─────────────────┘      └──────────────────┘
```

## L.18 Class diagram — player

```
PlayerController
 ├─ PlayerInput
 ├─ PlayerCamera
 ├─ PlayerInteraction ──▶ IInteractable
 ├─ PlayerInventory ───▶ ItemDatabase
 ├─ PlayerHealth
 ├─ PlayerNeeds
 ├─ PlayerCarry ───────▶ ComponentState
 └─ PlayerAnimator
```

## L.19 Class diagram — AI

```
AIBrain
 ├─ AIPerception ──▶ AlertBus
 ├─ AIPatrol
 ├─ AICombat
 ├─ AIGroup ───────▶ AlertBus
 ├─ AINavigation
 └─ AIAnimation
```

---

## L.20 Testing seams

| Seam | Test type |
|---|---|
| Mission data validation | Edit mode |
| Save round trip | Edit mode |
| Dialogue conditions | Edit mode |
| Frame accounting | Edit mode |
| Interaction | Play mode |
| AI perception | Play mode |
| Region streaming | Play mode |
| Ending resolution | Play mode |

### L.20.1 Acceptance criteria

| # | Criterion |
|---|---|
| L20-AC-01 | Every seam has at least one automated test |
| L20-AC-02 | Tests run in CI on both platforms |
| L20-AC-03 | No test depends on frame rate |
| L20-AC-04 | A failing test blocks the build |

---

## L.21 Architecture acceptance summary

| Area | Acceptance |
|---|---|
| Structure | Assemblies separated, no circular references |
| Bootstrap | Single persistent scene, services by interface |
| Scenes | Regions additive, missions data-driven |
| Data | ScriptableObjects validated on import |
| Missions | State machine, data triggers |
| Player | One movement state machine |
| Inventory | Id-based, evidence protected |
| Dialogue | Graph, typed effects |
| Save | Versioned, verified, migratable |
| AI | Utility plus tree, alert bus |
| Audio | Mixer snapshots, Addressables |
| UI | Observe, command, no direct mutation |
| Addressables | No Resources.Load |
| Input | One action asset, rebinding |
| Build | IL2CPP, both platforms, one commit |

---

*End of §L*
# §M. BLENDER PIPELINE

## M.0 Purpose

Blender is the only 3D content creation tool in the documented pipeline. This section defines how a model, rig, animation or prop travels from Blender to Unity without surprises. It is written for artists and technical artists, and it is enforced by an export validator.

Five rules govern the pipeline:

1. **Apply transforms before export.** Scale, rotation and location are applied unless the object is a rig root.
2. **One metre is one unit.** Blender units are metres; Unity units are metres.
3. **Quads for deformation, triangles for export.** The exporter triangulates; the artist keeps quads for editing.
4. **No procedural materials in the export.** Bake to textures.
5. **Name before export.** The validator rejects unnamed or misnamed objects.

---

## M.1 Units and scale

### M.1.1 Scene settings

| Setting | Value |
|---|---|
| Unit system | Metric |
| Unit scale | 1.0 |
| Length | Meters |
| Grid floor | 1 m |
| Clip start | 0.01 m |
| Clip end | 1,000 m |

### M.1.2 Character scale

| Character | Height |
|---|---|
| Rowan | 1.72 m |
| Noor | 1.68 m |
| Ostrander | 1.75 m |
| Strand | 1.86 m |
| Kestrel | 1.70 m |
| Nuwan | 1.66 m |
| Isha | 1.64 m |
| Cantor | 1.80 m |
| Vask | 1.82 m |
| Miri | 1.62 m |
| Hal | 1.74 m |
| Pell | 1.69 m |

### M.1.3 Prop scale

Every prop is modelled at real size. A crate is 0.9 m × 0.6 m × 0.6 m. A cell is 0.4 m × 0.2 m × 0.25 m. The official Power Cable is 0.58 m long and is not rescaled.

### M.1.4 Acceptance criteria

| # | Criterion |
|---|---|
| M1-AC-01 | Every object has applied scale of 1,1,1 |
| M1-AC-02 | Every character matches its height |
| M1-AC-03 | Every prop matches its documented dimensions |
| M1-AC-04 | No object is authored in centimetres |

---

## M.2 Topology

### M.2.1 Rules

1. Deforming meshes use quad-dominant topology with edge loops at joints.
2. Hard-surface meshes may use ngons during modelling but must be triangulated before export.
3. No non-manifold geometry on watertight props.
4. No zero-area faces.
5. No duplicate vertices within 0.001 m.
6. Every mesh has a single UV set unless a second is documented.
7. Triangle budget is checked before export.

### M.2.2 Character topology

| Area | Loop density |
|---|---|
| Face | 8–12 loops around eyes and mouth |
| Shoulder | 4–6 loops |
| Elbow | 3–4 loops |
| Hip | 4–6 loops |
| Knee | 3–4 loops |
| Hand | 3 loops per finger |

### M.2.3 Hard-surface topology

| Area | Rule |
|---|---|
| Bevels | 2–3 segments on hero edges |
| Panel gaps | Modelled, not textured |
| Bolts | Geometry on hero, normal map on standard |
| Windows | Separate mesh with glass material |

### M.2.4 Acceptance criteria

| # | Criterion |
|---|---|
| M2-AC-01 | No non-manifold geometry on props |
| M2-AC-02 | No zero-area faces |
| M2-AC-03 | Every deforming mesh has joint loops |
| M2-AC-04 | Triangle budgets are met |

---

## M.3 UVs

### M.3.1 Rules

1. UVs are in the 0–1 space.
2. No overlapping UVs except mirrored parts with identical texture.
3. Texel density is consistent within an asset.
4. Seams are placed on hidden or hard edges.
5. Lightmap UVs are generated in Unity, not Blender, for static geometry.
6. Every UV island has at least 4 px padding at 1K.

### M.3.2 Texel density

| Asset class | Density |
|---|---|
| Hero character | 1,024 px/m |
| Standard character | 512 px/m |
| Hero prop | 1,024 px/m |
| Standard prop | 512 px/m |
| Set dressing | 256 px/m |
| Structure | 256–512 px/m |

### M.3.3 Acceptance criteria

| # | Criterion |
|---|---|
| M3-AC-01 | No UVs outside 0–1 |
| M3-AC-02 | No unintended overlap |
| M3-AC-03 | Texel density matches class |
| M3-AC-04 | Islands have padding |

---

## M.4 Materials and baking

### M.4.1 Material rules

1. Every material uses Principled BSDF.
2. No procedural noise, Voronoi or Musgrave nodes in the export.
3. Every material has a base colour, roughness and metallic value.
4. Emission is limited to screens, crystals and signs.
5. Transparency is limited to glass, foliage and water.
6. No material has more than four texture inputs.

### M.4.2 Bake pipeline

| Map | Source | Resolution |
|---|---|---|
| Base colour | Material colour or texture | 2K or 1K |
| Normal | High-poly to low-poly | 2K or 1K |
| ORM | Occlusion, roughness, metallic | 2K or 1K |
| Emissive | Emission | 1K |
| Mask | Wear, detail | 1K |

### M.4.3 Bake rules

1. High-poly source is kept in a `_High` collection, excluded from export.
2. Cage distance is 0.05 m for props, 0.02 m for characters.
3. Normal maps are baked in tangent space, +Y.
4. Every bake is checked for seams and skew.
5. No baked lighting in base colour.

### M.4.4 Acceptance criteria

| # | Criterion |
|---|---|
| M4-AC-01 | No procedural nodes in exported materials |
| M4-AC-02 | Every map is baked and named |
| M4-AC-03 | Normal maps are +Y |
| M4-AC-04 | No baked lighting in albedo |

---

## M.5 Rigging

### M.5.1 Humanoid rig

| Property | Value |
|---|---|
| Bone count | 180 max |
| Root | `Root` at origin |
| Hips | `Hips` |
| Spine chain | 4 bones |
| Neck and head | 2 bones |
| Arms | 4 bones each |
| Hands | 3 per finger, 5 fingers |
| Legs | 4 bones each |
| Feet | 2 bones each |
| Twist bones | Optional, 4 |
| Facial bones | 0; blend shapes instead |

### M.5.2 Rig rules

1. The rig is built at the character's real height.
2. The root bone is at world origin, not at the hips.
3. No constraints are exported; bake them to keyframes.
4. No IK handles in the export.
5. Bone names follow the Unity humanoid mapping.
6. Every character shares the same bone naming convention.

### M.5.3 Skin weights

| Rule | Value |
|---|---|
| Influences per vertex | 4 max |
| Weight normalisation | On |
| Unweighted vertices | 0 |
| Weight painting | Smooth, no hard seams |

### M.5.4 Acceptance criteria

| # | Criterion |
|---|---|
| M5-AC-01 | Bone count within budget |
| M5-AC-02 | No unweighted vertices |
| M5-AC-03 | No constraints in the export |
| M5-AC-04 | Bone names match the humanoid map |

---

## M.6 Animation

### M.6.1 Settings

| Setting | Value |
|---|---|
| Frame rate | 30 fps |
| Root motion | Only for mantles and cinematics |
| Interpolation | Bezier, baked to 30 fps |
| Loop | First and last frame identical |
| NLA | One action per clip |

### M.6.2 Clip naming

```
ANM_<Character>_<Action>_<Direction>_<Variant>
ANM_Rowan_Walk_F
ANM_Rowan_CarryTwoHand_Idle
ANM_Warden_Rifleman_Reload
```

### M.6.3 Rules

1. Every clip is baked before export.
2. Every loop is seamless.
3. Every clip has an event track in Unity, not in Blender.
4. No clip has a zero-length key.
5. No clip exceeds 12 s except cinematics.
6. In-place animation is the default; root motion is explicit.

### M.6.4 Acceptance criteria

| # | Criterion |
|---|---|
| M6-AC-01 | Every clip is 30 fps and baked |
| M6-AC-02 | Every loop is seamless |
| M6-AC-03 | Every clip is named by convention |
| M6-AC-04 | Root motion is explicit |

---

## M.7 Export

### M.7.1 FBX settings

| Setting | Value |
|---|---|
| Selected objects | Yes |
| Apply scale | All local |
| Apply transform | Yes |
| Forward | −Z |
| Up | Y |
| Geometry | Smoothing: face, tangent space |
| Armature | Primary bone axis Y, secondary X |
| Animation | Baked, 30 fps, no constraints |
| Materials | Embed textures off; copy textures on |

### M.7.2 Export checklist

| # | Check |
|---|---|
| 1 | Transforms applied |
| 2 | Only intended objects selected |
| 3 | High-poly collection excluded |
| 4 | Materials assigned |
| 5 | Armature at origin |
| 6 | Animation baked |
| 7 | Name matches convention |
| 8 | File saved to `_Exports/` |

### M.7.3 Acceptance criteria

| # | Criterion |
|---|---|
| M7-AC-01 | Every export uses the standard settings |
| M7-AC-02 | No high-poly geometry is exported |
| M7-AC-03 | Every file is named by convention |
| M7-AC-04 | Every export is reproducible |

---

## M.8 Unity import

### M.8.1 Model import settings

| Tab | Setting | Value |
|---|---|---|
| Scene | Scale factor | 1 |
| Scene | Convert units | On |
| Scene | Import blendshapes | On |
| Rig | Animation type | Humanoid |
| Rig | Avatar definition | Create from this model |
| Animation | Import animation | On |
| Animation | Bake root transform | Off |
| Materials | Material creation | Standard |
| Materials | Extract textures | On |

### M.8.2 Post-import steps

1. Assign the shared avatar where possible.
2. Configure the animation clips and events.
3. Generate LODs if missing.
4. Add colliders.
5. Assign the URP material.
6. Add the provenance component for third-party assets.
7. Run the import validator.

### M.8.3 Acceptance criteria

| # | Criterion |
|---|---|
| M8-AC-01 | Every model imports at scale 1 |
| M8-AC-02 | Every humanoid uses the shared avatar |
| M8-AC-03 | Every clip has events |
| M8-AC-04 | The validator passes |

---

## M.9 LODs

### M.9.1 Ratios

| LOD | Triangles | Screen height |
|---|---|---|
| LOD0 | 100% | 1.0 |
| LOD1 | 50% | 0.5 |
| LOD2 | 25% | 0.25 |
| LOD3 | 10% | 0.1 |

### M.9.2 Rules

1. LODs are generated by decimation, then cleaned by hand.
2. UVs are preserved across LODs.
3. Materials are shared across LODs.
4. LOD transitions are set by screen height, not distance.
5. Every LOD has a collider or shares the LOD0 collider.

### M.9.3 Acceptance criteria

| # | Criterion |
|---|---|
| M9-AC-01 | Every asset has at least two LODs |
| M9-AC-02 | No LOD has broken UVs |
| M9-AC-03 | LOD transitions are invisible |
| M9-AC-04 | Colliders are present at all LODs |

---

## M.10 Collision

### M.10.1 Naming

| Prefix | Type |
|---|---|
| `UCX_` | Convex |
| `UBX_` | Box |
| `USP_` | Sphere |
| `UCP_` | Capsule |
| `MESH_` | Mesh collider |

### M.10.2 Rules

1. Collision meshes are separate objects, hidden from render.
2. Convex hulls have 32 vertices or fewer.
3. Mesh colliders are static and non-convex only for terrain and structures.
4. No collision mesh has a material.
5. Every interactable has a collider on the interaction layer.

### M.10.3 Acceptance criteria

| # | Criterion |
|---|---|
| M10-AC-01 | Every prop has a collider |
| M10-AC-02 | Convex hulls are within vertex limit |
| M10-AC-03 | No collision mesh is rendered |
| M10-AC-04 | Interactables are on the correct layer |

---

## M.11 Validation checklist

| # | Check | Tool |
|---|---|---|
| 1 | Units and scale | Blender scene check |
| 2 | Applied transforms | Export validator |
| 3 | Triangle budget | Export validator |
| 4 | Non-manifold geometry | Mesh check |
| 5 | Zero-area faces | Mesh check |
| 6 | UV range and overlap | UV check |
| 7 | Texel density | UV check |
| 8 | Material nodes | Material check |
| 9 | Bake completeness | Texture check |
| 10 | Bone count and weights | Rig check |
| 11 | Animation bake and loop | Animation check |
| 12 | Naming convention | Name check |
| 13 | LOD presence | Import validator |
| 14 | Collision presence | Import validator |
| 15 | Provenance for third-party | Prefab check |

### M.11.1 Failure handling

A failed check blocks import. The artist fixes the source, re-exports and re-runs the validator. No exception is granted for naming, scale or transforms. Exceptions for triangle budget require the Technical Artist's approval and a recorded reason.

---

## M.12 Pipeline acceptance summary

| Area | Acceptance |
|---|---|
| Units | Metric, 1 unit = 1 m |
| Topology | Quads for deformation, no non-manifold |
| UVs | 0–1, no overlap, consistent density |
| Materials | Principled, baked, four inputs |
| Rigging | 180 bones, 4 influences, no constraints |
| Animation | 30 fps, baked, seamless loops |
| Export | Standard FBX settings |
| Import | Humanoid, shared avatar, validator |
| LODs | Four levels, shared materials |
| Collision | Separate, named, within limits |
| Validation | Fifteen checks, blocking |

---

*End of §M*
# §N. PERFORMANCE

## N.0 Honesty statement

No frame rate, load time, memory figure or build size in this document is a measurement. The build does not exist at the time of writing. Every number in this section is a **budget**, a **target** or an **estimate**, and is labelled as such.

The project promises to measure, not to hit a number it has not measured. If the build misses a budget, the budget is reported as missed and the cause is documented.

---

## N.1 Target hardware

### N.1.1 Development machine

| Component | Specification |
|---|---|
| Model | MacBook Pro 2019, 16-inch |
| CPU | Intel Core i9, 8-core |
| RAM | 64 GB |
| GPU | AMD Radeon Pro 5500M, 8 GB |
| Storage | SSD |
| OS | macOS |
| Graphics API | Metal |

### N.1.2 Competition machine

| Component | Specification |
|---|---|
| Platform | Windows PC |
| CPU | Not supplied; assume mid-range 2022 |
| GPU | Not supplied; assume 8 GB VRAM |
| RAM | Not supplied; assume 16 GB |
| Graphics API | DirectX 12 |

The Windows specification is unknown. The Windows build must scale down, not assume. A machine without a discrete GPU is not a supported target, but the Low preset should remain playable.

### N.1.3 Target envelope

| Metric | Target `[TARGET]` | Minimum `[TARGET]` |
|---|---|---|
| Resolution | 1080p | 720p |
| Frame rate, Medium | 60 fps | 30 fps |
| Frame rate, Low | 60 fps | 30 fps |
| Load to menu | 20 s | 40 s |
| Region transition | 1.5 s | 3 s |
| Save time | 0.5 s | 1.5 s |

These are targets. They are not verified.

---

## N.2 Frame budget

### N.2.1 60 fps budget

| Category | Budget `[TARGET]` |
|---|---|
| CPU frame, concurrent | 8.0 ms |
| GPU frame, critical path | 12.0 ms |
| Present and sync overhead | 4.0 ms |
| **Budgeted frame** | **16.0 ms** |
| Frame limit at 60 fps | 16.6 ms |
| Margin | 0.6 ms |

CPU and GPU work overlap. The frame is bounded by the longer of the two, not by their sum, so the budgeted frame is the GPU path plus present overhead.

### N.2.2 CPU breakdown

| System | Budget |
|---|---|
| Gameplay | 2.0 ms |
| AI active tier | 1.5 ms |
| Physics | 1.0 ms |
| Animation | 1.0 ms |
| Audio | 0.5 ms |
| UI | 0.5 ms |
| Streaming | 0.5 ms |
| Rendering submission | 1.0 ms |
| **Total** | **8.0 ms** |

### N.2.3 GPU breakdown

| Pass | Budget |
|---|---|
| Shadows | 1.5 ms |
| Opaque | 4.0 ms |
| Transparent | 1.0 ms |
| Foliage | 1.5 ms |
| Post-processing | 2.0 ms |
| UI | 0.5 ms |
| Overhead | 1.5 ms |

### N.2.4 30 fps budget

At 30 fps the frame budget is 33.3 ms. The project does not simply double every category; it raises the rendering budgets and keeps gameplay and AI fixed, because those are correctness-bound, not presentation-bound.

| Category | Budget at 30 fps |
|---|---|
| CPU frame, concurrent | 12.0 ms |
| GPU frame, critical path | 30.0 ms |
| Present and sync overhead | 1.3 ms |
| **Budgeted frame** | **31.3 ms** |
| Frame limit at 30 fps | 33.3 ms |
| Margin | 2.0 ms |

---

## N.3 Rendering budgets

| Metric | Exterior | Interior |
|---|---|---|
| Draw calls | 1,800 | 1,200 |
| Visible triangles | 2.5 M | 1.8 M |
| Shadow casters | 250 | 150 |
| Real-time lights | 12 | 16 |
| Shadow-casting lights | 4 | 6 |
| Decals visible | 64 | 64 |
| Particles alive | 2,000 | 1,500 |
| Terrain tiles | 9 | 2 |
| Foliage instances | 25,000 | 2,000 |
| Transparent layers | 6 | 6 |

### N.3.1 Rules

1. Draw calls are measured with the Frame Debugger, not estimated from the hierarchy.
2. Shadow casters are counted per camera, not per scene.
3. Foliage instances are counted after culling, not before.
4. Transparent layers are sorted and limited; no transparent material without a documented reason.
5. Overdraw is measured in the scene view, not guessed.

---

## N.4 Memory budgets

### N.4.1 VRAM

| Category | Budget `[TARGET]` |
|---|---|
| Textures | 3.5 GB |
| Meshes | 1.0 GB |
| Render targets | 1.0 GB |
| Shaders and variants | 0.5 GB |
| Audio | 0.2 GB |
| Overhead | 0.3 GB |
| **Total** | **6.5 GB** |

### N.4.2 System RAM

| Category | Budget |
|---|---|
| Managed heap | 1.5 GB |
| Native | 2.5 GB |
| Audio | 0.3 GB |
| Streaming cache | 1.0 GB |
| OS reserve | 4.0 GB |
| **Total** | **9.3 GB** |

### N.4.3 Rules

1. Texture streaming is mandatory for all textures above 1K.
2. No scene loads more than 9 terrain tiles.
3. Addressables handles are released on region unload.
4. The managed heap is measured after a 10-minute play session, not at boot.
5. No per-frame allocation in gameplay systems.

---

## N.5 Quality tiers

### N.5.1 Tier table

| Setting | Low | Medium | High |
|---|---|---|---|
| Resolution scale | 0.7–1.0 | 1.0 | 1.0–1.25 |
| Shadow distance | 30 m | 60 m | 90 m |
| Shadow resolution | 1024 | 2048 | 4096 |
| Foliage density | 40% | 70% | 100% |
| Foliage draw distance | 120 m | 200 m | 300 m |
| Texture quality | Half | Full | Full |
| Post-processing | Minimal | Standard | Full |
| Anti-aliasing | FXAA | SMAA | TAA |
| Volumetrics | Off | Low | Full |
| Decals | 32 | 64 | 96 |
| Particles | 50% | 100% | 100% |
| LOD bias | 0.5 | 1.0 | 1.5 |

### N.5.2 Rules

1. Low must be playable, not a slideshow.
2. Medium is the default and the intended experience.
3. High is for hardware that can afford it; it is not required.
4. The tier can be changed at runtime without a restart.
5. The tier is saved per machine, not per save.

---

## N.6 Profiling method

### N.6.1 Tools

| Tool | Use |
|---|---|
| Unity Profiler | CPU, memory, rendering |
| Frame Debugger | Draw calls, passes |
| Memory Profiler | Managed and native snapshots |
| RenderDoc | GPU captures |
| Xcode Instruments | Metal, thermals |
| PIX | DirectX 12 |
| Unity Test Framework | Automated performance tests |

### N.6.2 Benchmark scenes

| Scene | Purpose |
|---|---|
| `BENCH_Jungle` | Foliage, transparency, streaming |
| `BENCH_Harbor` | Structures, reflections, water |
| `BENCH_Hollows` | Baked lighting, reverb, occlusion |
| `BENCH_Ridge` | Draw distance, shadows, weather |
| `BENCH_Tower` | Verticality, wind, final burst |

### N.6.3 Protocol

1. Boot the machine cold.
2. Run the scene for 60 s to reach thermal steady state.
3. Capture 3 runs of 60 s each.
4. Report median and 1% low.
5. Rest 5 minutes between runs on the Intel Mac.
6. Record ambient temperature.
7. Record the build hash and settings.

### N.6.4 Rules

1. A performance claim without a captured trace is not a claim.
2. Thermal throttling is reported, not hidden.
3. Results are reported per scene, not as a single average.
4. The 1% low is reported alongside the median.
5. No benchmark runs on a machine that is also compiling.

---

## N.7 Degradation strategy

### N.7.1 Dynamic systems

| System | Trigger | Response |
|---|---|---|
| Dynamic resolution | GPU over budget for 2 s | Lower scale by 10% |
| LOD bias | GPU over budget | Increase bias |
| Shadow distance | GPU over budget | Reduce by 10 m |
| Foliage density | CPU over budget | Reduce by 10% |
| Particle limit | GPU over budget | Cull oldest |
| Streaming | Memory pressure | Unload distant tiles |

### N.7.2 Rules

1. Degradation is gradual, not a cliff.
2. The player is not told; the game simply holds its target.
3. Degradation never removes gameplay objects.
4. Recovery is slower than degradation to avoid oscillation.
5. A degraded state is logged for QA.

---

## N.8 Platform-specific notes

### N.8.1 macOS and Metal

1. Metal is validated first.
2. Shader compilation stutters are pre-warmed with a shader variant collection.
3. The Intel Mac throttles; benchmark runs are short and repeated.
4. The notch and Retina scaling are handled by the resolution scale, not by a fixed resolution.
5. macOS builds are notarised for distribution.

### N.8.2 Windows and DirectX 12

1. DirectX 12 is the primary API; Vulkan is a fallback.
2. Shader compilation is pre-warmed at boot.
3. The Windows build is tested on real hardware, not only in a VM.
4. GPU driver version is recorded with every benchmark.
5. The build is signed if distribution requires it.

---

## N.9 Performance acceptance

| # | Criterion |
|---|---|
| N9-AC-01 | Every benchmark scene has a captured trace |
| N9-AC-02 | Medium holds the target on the dev machine or the miss is documented |
| N9-AC-03 | Low is playable on the minimum Windows assumption |
| N9-AC-04 | No scene exceeds its draw-call budget without an approved exception |
| N9-AC-05 | No per-frame allocation in gameplay |
| N9-AC-06 | Thermal throttling is recorded on the Intel Mac |
| N9-AC-07 | No frame rate is claimed without a measurement |

---

*End of §N*
# §O. TESTING

## O.0 Purpose

Testing exists to prove that the game does what the documents say, and to find the places where it does not. It is not a phase at the end; it is a set of gates that every milestone must pass.

Five rules govern testing:

1. **Test the rule, not the implementation.** A test that passes after a refactor is a good test.
2. **Every failure is reproducible.** A bug without steps is a rumour.
3. **Every ending is tested.** Four endings, four save states, four acknowledgement paths.
4. **Every platform is tested.** macOS and Windows, not one and a hope.
5. **No test depends on frame rate.** Tests use fixed timestep or event waits.

---

## O.1 Test levels

| Level | Scope | Tool | Runs |
|---|---|---|---|
| Unit | One class or pure function | NUnit EditMode | Every commit |
| Integration | Two or more systems | NUnit PlayMode | Every commit |
| Mission | One mission end to end | Automated plus manual | Every build |
| Save and load | Persistence across states | NUnit plus manual | Every build |
| Branching | Choice and ending gates | Matrix tests | Every build |
| Performance | Frame, memory, load | Profiler captures | Every milestone |
| Platform | Both builds | Manual | Every milestone |
| Regression | Previously fixed bugs | Suite | Every build |
| Accessibility | Cues, settings, input | Manual plus automated | Every milestone |
| Playtest | Human experience | Observed sessions | M3, M5, M7 |

---

## O.2 Unit tests

### O.2.1 Coverage targets

| Assembly | Line coverage `[TARGET]` |
|---|---|
| Core | 80% |
| Data | 80% |
| Gameplay | 60% |
| AI | 50% |
| UI | 30% |
| Audio | 30% |

Coverage is a guide, not a goal. A system with 100% coverage and no assertions is worse than one with 60% and good ones.

### O.2.2 Required unit tests

| Area | Test |
|---|---|
| Frame accounting | Every layout sums to 64 symbols and 384 bits |
| Energy model | Demand formulas at d = 0 to 7 |
| Disclosure gate | d ≥ 1 required |
| Tier thresholds | 5–7 Safe, 3–4 Strain, 0–2 Fracture |
| Save round trip | Serialize and deserialize equality |
| Save migration | v1 to v2 preserves fields |
| Dialogue conditions | Conditions evaluate against state |
| Inventory | Evidence cannot be removed |
| Load tier | Weight thresholds produce tiers |
| Alert decay | Alert falls when contact is broken |

### O.2.3 Example — frame accounting

```csharp
[Test]
public void PlainFrame_SumsTo64SymbolsAnd384Bits()
{
    var frame = FrameDatabase.Get("plain");
    Assert.AreEqual(64, frame.Symbols.Sum());
    Assert.AreEqual(384, frame.Bits.Sum());
}
```

### O.2.4 Acceptance criteria

| # | Criterion |
|---|---|
| O2-AC-01 | Every frame layout has an accounting test |
| O2-AC-02 | Every save migration has a test |
| O2-AC-03 | Every rule in §J has a unit test |
| O2-AC-04 | Unit tests run in under 30 s |

---

## O.3 Integration tests

### O.3.1 Required integration tests

| Test | Systems |
|---|---|
| Interact with crate | Interaction, inventory, noise, save |
| Splice cable | Interaction, puzzle, power, audio |
| Cross bridge | Traversal, weight, animation, save |
| Tune radio | UI, audio, dialogue, evidence |
| Install component | Carry, custody, mission, save |
| Trigger alert | AI, alert bus, audio, UI |
| Enter pulse | Weather, HUD, electronics, audio |
| Resolve ending | Frame, gates, save, cinematic |

### O.3.2 Rules

1. Integration tests use a fixed timestep.
2. Integration tests do not depend on a specific scene layout beyond a test scene.
3. Integration tests clean up spawned objects.
4. A flaky integration test is quarantined within one day.

---

## O.4 Mission tests

### O.4.1 Mission test template

Every mission in §E has at least four tests. Each test records:

| Field | Content |
|---|---|
| ID | `T-Mnn-XX` |
| Preconditions | Mission state, inventory, flags |
| Steps | Ordered actions |
| Expected | Observable result |
| Actual | Filled at run time |
| Pass or fail | — |
| Evidence | Screenshot or log |

### O.4.2 Mission test categories

| Category | What it proves |
|---|---|
| Entry | The mission starts from its dependency state |
| Objective | Each objective can be completed |
| Failure | Each failure path recovers |
| Exit | The mission closes and writes its flags |
| Persistence | Reloading preserves the mission state |

### O.4.3 Sample — M1

| ID | Test | Expected |
|---|---|---|
| T-M01-01 | Escape the cockpit | Control returns on the beach |
| T-M01-02 | Treat the forearm | Bleeding stops, animation plays |
| T-M01-03 | Climb to high ground | Island reveal triggers |
| T-M01-04 | Drown in the cockpit | Respawn at `M01_Wake`, no soft-lock |

### O.4.4 Sample — M30 Part C

| ID | Test | Expected |
|---|---|---|
| T-M30C-01 | Undercharged bank | Power phase fails, retry offered |
| T-M30C-02 | Illegal frame | Console refuses, no penalty |
| T-M30C-03 | Legal plain frame | Burst fires, acknowledgement plays |
| T-M30C-04 | Four endings | Each resolves by the gate order |

---

## O.5 Save and load tests

### O.5.1 Matrix

| State | Save | Load | Verify |
|---|---|---|---|
| New game | Auto | Manual | Position, inventory |
| Mid-mission | Manual | Manual | Objectives, flags |
| Component damaged | Auto | Manual | Damage value |
| Trust changed | Auto | Manual | Trust value |
| Evidence taken | Auto | Manual | Evidence list |
| Mast disabled | Auto | Manual | Mast state |
| Frame selected | Auto | Manual | Frame id |
| Ending reached | Auto | Manual | Ending flag |

### O.5.2 Rules

1. A save is tested at every act boundary.
2. A save is tested before and after every major choice.
3. A save is tested after a component handoff.
4. A save is tested after a death and respawn.
5. A save is tested across a version migration.

### O.5.3 Corruption tests

| Test | Expected |
|---|---|
| Truncated file | Load previous slot |
| Wrong version | Migration or previous slot |
| Missing section | Defaults applied, warning logged |
| Disk full | Save fails with a message, old save intact |
| Concurrent save | Second save waits, no corruption |

---

## O.6 Branching and ending tests

### O.6.1 Ending matrix

| Ending | Mode | Frame | Evidence | Masts | Counterweight | Expected |
|---|---|---|---|---|---|---|
| Clear Sky | Hostile | Plain | Any | Any | Optional | Clear Sky |
| Black Box | Hostile | Disclosure | Any | d ≥ 1 | Optional | Black Box |
| Open Channel | Open | Handover | Full | d ≥ 1 | Armed | Open Channel |
| Standing Watch | Terms | Oversight | Any | 5–7 | Optional | Standing Watch |
| Standing Watch low | Terms | Oversight | Any | <5 | Armed | Standing Watch |
| No Open Mode | Hostile | Handover | Full | d ≥ 1 | Armed | Black Box |
| No Terms | Hostile | Oversight | Any | 5–7 | Optional | Clear Sky |

### O.6.2 Rules

1. Every ending has a save state fixture.
2. Every ending has a test that reaches it from a clean save.
3. Every gate has a negative test.
4. The resolution order is tested with conflicting states.
5. No ending can be reached by accident.

### O.6.3 Acceptance criteria

| # | Criterion |
|---|---|
| O6-AC-01 | All four endings reachable |
| O6-AC-02 | Every gate has a negative test |
| O6-AC-03 | Resolution order is deterministic |
| O6-AC-04 | Ending flags persist |

---

## O.7 Performance tests

### O.7.1 Automated

| Test | Metric | Fail |
|---|---|---|
| Frame time, benchmark scene | Median and 1% low | Over budget |
| Draw calls | Count | Over budget |
| Memory | Managed and native | Over budget |
| Load time | Seconds | Over target |
| Save time | Seconds | Over target |
| Allocation | Bytes per frame | Non-zero in gameplay |

### O.7.2 Manual

| Test | Method |
|---|---|
| Thermal throttling | 10-minute session on Intel Mac |
| Platform parity | Same scene on Windows |
| Streaming hitch | Walk the island route |
| Combat stress | M29 wave 3 |

### O.7.3 Rules

1. Performance tests run on the build, not in the editor.
2. Performance tests record the build hash.
3. A regression over 10% is a defect.
4. No performance test runs while another build is compiling.

---

## O.8 Platform tests

### O.8.1 Checklist

| # | Test | Windows | macOS |
|---|---|---|---|
| 1 | Launch from clean install | Required | Required |
| 2 | Main menu and new game | Required | Required |
| 3 | Full vertical slice | Required | Required |
| 4 | Save and load | Required | Required |
| 5 | Controller | Required | Required |
| 6 | Keyboard and mouse | Required | Required |
| 7 | Resolution change | Required | Required |
| 8 | Alt-tab or focus loss | Required | Required |
| 9 | Audio device change | Required | Required |
| 10 | Quit and relaunch | Required | Required |

### O.8.2 Rules

1. Both platforms are tested on real hardware.
2. A virtual machine is not a platform test.
3. Platform-specific bugs are labelled by platform.
4. A platform blocker stops release.

---

## O.9 Regression suite

### O.9.1 Contents

| Area | Tests |
|---|---|
| Missions | One smoke test per mission |
| Endings | Four fixtures |
| Save | Eight states |
| Interaction | Five core interactions |
| AI | Perception, alert, search |
| UI | Every screen opens and closes |
| Audio | Every bus audible |
| Input | Every action bound |

### O.9.2 Rules

1. Every fixed bug gets a regression test.
2. The suite runs on every build.
3. A failing regression blocks the build.
4. The suite is pruned when a feature is cut.

---

## O.10 Accessibility tests

| Test | Expected |
|---|---|
| Subtitles on | Every voice line subtitled |
| Visual audio cues | Directional ring for key sounds |
| Colourblind mode | No state relies on colour |
| Reduced motion | No shake, cuts instead of blends |
| Remap | Every action rebindable |
| Text scale | No clipping at 150% |
| HUD off | Game playable with audio and landmarks |
| Photosensitivity | No strobe in burst or pulse |

### O.10.1 Rules

1. Accessibility tests are manual and scripted.
2. A tester who does not use the feature tests it with the feature on.
3. No accessibility setting blocks an ending.
4. Accessibility bugs are release blockers.

---

## O.11 Playtest plan

### O.11.1 Sessions

| Session | Milestone | Participants | Focus |
|---|---|---|---|
| P1 | M3 | 5 | First 30 minutes, controls, survival |
| P2 | M5 | 8 | Act I–II, wayfinding, signal |
| P3 | M7 | 8 | Full campaign, endings, difficulty |

### O.11.2 Protocol

1. No coaching unless the player is stuck for 3 minutes.
2. Think-aloud encouraged.
3. Session recorded with consent.
4. Observer notes timestamps, confusion, delight and frustration.
5. Post-session interview, 15 minutes.

### O.11.3 Questions

| Area | Question |
|---|---|
| Comprehension | What is the Array? Who is Noor? Why does the island matter? |
| Wayfinding | How did you find the next place? |
| Systems | What did you carry, and why? |
| Emotion | When did you feel responsible? |
| Endings | Which ending did you get, and why? |
| Friction | Where did you stop having fun? |

### O.11.4 Metrics

| Metric | Type |
|---|---|
| Time to first meaningful choice | Quantitative |
| Mission completion time | Quantitative |
| Deaths per mission | Quantitative |
| Hints requested | Quantitative |
| Comprehension answers | Qualitative |
| Frustration events | Qualitative |

### O.11.5 Rules

1. Playtests are not demos; the observer does not defend the game.
2. A playtest finding is a hypothesis, not a verdict.
3. No balance change is made from one session.
4. Findings are recorded in the test log, not in chat.

---

## O.12 Defect management

### O.12.1 Severity

| Severity | Definition | Response |
|---|---|---|
| S1 | Crash, save corruption, progression blocker | Fix before next build |
| S2 | Major feature broken, ending unreachable | Fix before milestone |
| S3 | Incorrect behaviour with workaround | Fix before release |
| S4 | Cosmetic or minor | Fix if time permits |

### O.12.2 Report template

| Field | Content |
|---|---|
| ID | `BUG-nnn` |
| Title | One line |
| Severity | S1–S4 |
| Platform | Windows, macOS, both |
| Build | Version and hash |
| Steps | Numbered |
| Expected | — |
| Actual | — |
| Evidence | Log, screenshot, video |
| Status | New, triaged, fixed, verified, closed |

### O.12.3 Rules

1. No bug is closed without verification.
2. A fixed S1 gets a regression test.
3. Duplicate bugs are linked, not deleted.
4. A known issue that ships is listed in §P.

---

## O.13 Test coverage matrix

| System | Unit | Integration | Mission | Save | Performance |
|---|---|---|---|---|---|
| Movement | Yes | Yes | Yes | Yes | Yes |
| Survival | Yes | Yes | Yes | Yes | — |
| Carry | Yes | Yes | Yes | Yes | — |
| Inventory | Yes | Yes | Yes | Yes | — |
| Crafting | Yes | Yes | Yes | Yes | — |
| Puzzles | Yes | Yes | Yes | Yes | — |
| Stealth | Yes | Yes | Yes | Yes | Yes |
| Combat | Yes | Yes | Yes | Yes | Yes |
| Weather | Yes | Yes | Yes | Yes | Yes |
| AI | Yes | Yes | Yes | — | Yes |
| Signal | Yes | Yes | Yes | Yes | Yes |
| Endings | Yes | Yes | Yes | Yes | — |
| UI | Yes | Yes | Yes | — | Yes |
| Audio | — | Yes | Yes | — | Yes |

---

## O.14 Release gates

| Gate | Requirement |
|---|---|
| M3 | Act I playable, no S1 |
| M5 | All missions playable, all endings reachable |
| M7 | Both platforms pass, performance measured |
| M8 | Regression suite green, known issues listed |
| M9 | Submission package verified |

### O.14.1 Sign-off

| Role | Signs |
|---|---|
| QA Lead | Test coverage and results |
| Producer | Schedule and known issues |
| Creative Director | Content and canon |
| Technical Artist | Performance |
| Engineering Lead | Build stability |

---

*End of §O*
# §P. BUILD AND RELEASE

## P.0 Status

No build has been produced at the time of writing. This section describes the intended build and release process. It does not claim that an executable exists, that it has been tested, or that it has been submitted.

---

## P.1 Build pipeline

### P.1.1 Stages

```
Commit → Validate → Compile → Build Windows → Build macOS
      → Smoke test → Package → Sign → Upload → Verify
```

### P.1.2 Stage gates

| Stage | Gate | Owner |
|---|---|---|
| Commit | Compiles, unit tests pass | Engineering |
| Validate | Data validator passes | Technical Artist |
| Compile | IL2CPP succeeds both platforms | Engineering |
| Build | Both players produced | Engineering |
| Smoke | Menu, new game, save, quit | QA |
| Package | Archive and manifest | Producer |
| Sign | Windows and macOS signing | Engineering |
| Upload | Artifact stored with hash | Producer |
| Verify | Clean-install test | QA |

### P.1.3 Rules

1. Both platforms are built from the same commit.
2. A build that fails validation is not packaged.
3. A build without a smoke test is not released.
4. Every artifact has a SHA-256 hash.
5. The build hash is printed on the main menu.

---

## P.2 Versioning

### P.2.1 Format

```
MAJOR.MINOR.PATCH+BUILD
```

| Part | Meaning |
|---|---|
| Major | Campaign or platform milestone |
| Minor | Feature set |
| Patch | Fix release |
| Build | Monotonic build number |

### P.2.2 Examples

| Version | Meaning |
|---|---|
| `1.0.0+001` | First playable vertical slice |
| `1.1.0+014` | Act I complete |
| `1.2.0+031` | Systems complete |
| `1.3.0+048` | Content complete |
| `1.4.0+062` | Release candidate |
| `1.4.1+067` | Submission build |

### P.2.3 Rules

1. The version is set in one file, not in several.
2. The build number increments automatically.
3. The save schema version is separate from the game version.
4. A hotfix increments patch, not minor.
5. The version appears in the menu, the log and the artifact name.

---

## P.3 Windows build

### P.3.1 Settings

| Setting | Value |
|---|---|
| Target | Windows x86_64 |
| Scripting backend | IL2CPP |
| API compatibility | .NET Standard 2.1 |
| Graphics API | DirectX 12, Vulkan fallback |
| Architecture | x86_64 |
| Compression | LZ4HC |
| Full screen mode | Fullscreen window |
| Resizable | Yes |

### P.3.2 Output

```
LAST_SIGNAL_Windows_v1.4.0/
  LAST_SIGNAL.exe
  UnityPlayer.dll
  LAST_SIGNAL_Data/
  MonoBleedingEdge/ (if needed)
  README.txt
  LICENSES.txt
```

### P.3.3 Rules

1. The build runs from a folder, not an installer, for competition submission.
2. The folder contains a README with controls and known issues.
3. The folder contains all licence notices.
4. The build is tested from a path with spaces and non-ASCII characters.
5. The build is tested on a machine without Unity installed.

---

## P.4 macOS build

### P.4.1 Settings

| Setting | Value |
|---|---|
| Target | macOS Universal |
| Architecture | x86_64 and ARM64 |
| Scripting backend | IL2CPP |
| Graphics API | Metal |
| Bundle identifier | `games.rkvantage.lastsignal` |
| Signing | Developer ID |
| Notarisation | Required for distribution |

### P.4.2 Output

```
LAST_SIGNAL_macOS_v1.4.0.app
LAST_SIGNAL_macOS_v1.4.0.dmg
```

### P.4.3 Rules

1. The app is signed and notarised for distribution.
2. The DMG contains the app and the licence notices.
3. The app runs from a user folder without admin rights.
4. Gatekeeper is tested on a clean machine.
5. The build is tested on both Intel and Apple Silicon if available.

---

## P.5 Packaging

### P.5.1 Artifact contents

| Item | Required |
|---|---|
| Executable or app | Yes |
| Data folder | Yes |
| README | Yes |
| Controls sheet | Yes |
| Licence notices | Yes |
| Known issues | Yes |
| Version file | Yes |
| SHA-256 manifest | Yes |

### P.5.2 Naming

```
LAST_SIGNAL_<Platform>_v<Version>_<Build>.<ext>
LAST_SIGNAL_Windows_v1.4.0_067.zip
LAST_SIGNAL_macOS_v1.4.0_067.dmg
```

### P.5.3 Rules

1. No debug symbols in the release artifact.
2. No development cheats enabled.
3. No editor-only assets included.
4. The artifact size is recorded, not promised.
5. The artifact is stored in two locations.

---

## P.6 QA before release

### P.6.1 Checklist

| # | Check | Pass |
|---|---|---|
| 1 | Clean install on Windows | — |
| 2 | Clean install on macOS | — |
| 3 | Main menu loads | — |
| 4 | New game starts | — |
| 5 | Vertical slice completes | — |
| 6 | Save and load | — |
| 7 | All four endings reachable | — |
| 8 | Controller works | — |
| 9 | Keyboard and mouse work | — |
| 10 | Settings persist | — |
| 11 | No S1 or S2 defects | — |
| 12 | Known issues listed | — |
| 13 | Licences included | — |
| 14 | Version correct | — |
| 15 | Hash recorded | — |

### P.6.2 Rules

1. QA signs before the Producer signs.
2. A known S1 blocks release.
3. A known S2 blocks release unless an explicit waiver is recorded.
4. The waiver names the risk and the owner.
5. No release is signed from a build that was not tested.

---

## P.7 Known issues

### P.7.1 Template

| ID | Issue | Severity | Platform | Workaround |
|---|---|---|---|---|
| KI-001 | — | — | — | — |

### P.7.2 Rules

1. Every shipping known issue has an ID.
2. Every known issue has a workaround or a statement that there is none.
3. Known issues are included in the artifact.
4. Known issues are not hidden in a forum post.
5. A known issue that affects an ending is a release blocker.

---

## P.8 Submission checklist

### P.8.1 GAMORA deliverables

| # | Deliverable | Status |
|---|---|---|
| 1 | Playable build, Windows | Not produced |
| 2 | Playable build, macOS | Not produced |
| 3 | Story Bible Part 1, DOCX and PDF | Documentation complete; files pending |
| 4 | Production Bible Part 2, DOCX and PDF | Documentation complete; files pending |
| 5 | Complete Master, DOCX and PDF | Pending |
| 6 | Asset register and reports | Complete |
| 7 | Source recovery register | Complete |
| 8 | Audit reports | Pending Phase 4 |
| 9 | Credits and licences | Draft |
| 10 | Known issues | Pending build |

### P.8.2 Pre-submission checks

| # | Check |
|---|---|
| 1 | All required files present |
| 2 | All files open without error |
| 3 | No blank or truncated pages |
| 4 | No table overflow |
| 5 | Content parity between DOCX and PDF |
| 6 | Version numbers match |
| 7 | Licences correct |
| 8 | Credits correct |
| 9 | Build hash recorded |
| 10 | Submission form complete |

---

## P.9 Rollback

### P.9.1 When to roll back

| Condition | Action |
|---|---|
| S1 in release candidate | Roll back to last green build |
| Save corruption | Roll back and patch |
| Platform blocker | Roll back and fix |
| Licence error | Roll back and correct |

### P.9.2 Rules

1. Every release keeps the previous artifact.
2. Rollback is a decision by the Producer and QA Lead.
3. The reason is recorded in the build log.
4. The rolled-back build is not deleted.
5. The fix is tested before the next release.

---

## P.10 Release acceptance

| # | Criterion |
|---|---|
| P10-AC-01 | Both platforms build from one commit |
| P10-AC-02 | Both artifacts pass clean-install smoke |
| P10-AC-03 | Version and hash are recorded |
| P10-AC-04 | Licences and known issues are included |
| P10-AC-05 | QA and Producer have signed |
| P10-AC-06 | No S1 or unwaived S2 ships |
| P10-AC-07 | No build claim exceeds what was tested |

---

*End of §P*
# §Q. PRODUCTION SCHEDULE

## Q.0 Basis

The schedule is relative. W0 is the first production week after documentation sign-off. No calendar dates are invented, because no start date is guaranteed and a false date becomes a false promise.

The schedule assumes the roles in §A.5 and the scope in §A.2. If the team is smaller, the schedule lengthens; it does not compress by working faster.

---

## Q.1 Work breakdown

| Workstream | Owner | Weeks | Output |
|---|---|---|---|
| Documentation baseline | Producer | W0 | Part 1 and Part 2 signed |
| Vertical slice skeleton | Engineering | W1–W2 | One region, movement, save |
| Signal prototype | Systems Engineer | W2–W5 | Frame console, energy model |
| Act I content | Design and Environment | W3–W8 | M1–M6 playable |
| Systems implementation | Engineering | W5–W12 | All §B systems |
| Act II–III content | Design and Environment | W8–W13 | M7–M18 playable |
| Act IV content | Design and Environment | W11–W16 | M19–M28 and D12 |
| Act V content | Design and Environment | W14–W16 | M29–M30 |
| Art and audio pass | Art and Audio | W12–W19 | Final quality for slice |
| Performance | Technical Art | W16–W21 | Budgets measured |
| Testing | QA | W3–W23 | Continuous |
| Build and release | Engineering and Producer | W18–W24 | Both platforms |
| Submission | Producer | W24 | Deliverables uploaded |

---

## Q.2 Milestones

### Q.2.1 M0 — Documentation baseline (W0)

| Deliverable | Owner | Exit |
|---|---|---|
| Part 1 signed | Narrative Lead | All sections complete |
| Part 2 signed | Design Lead | All sections complete |
| Registers populated | Producer | §S complete |
| Asset register | Producer | Four assets recorded |
| Risk register | Producer | Top risks owned |

**Fallback.** If documentation is incomplete, W1 starts on the vertical slice skeleton while the remaining sections are finished in parallel. Documentation is not cut.

### Q.2.2 M1 — Vertical slice skeleton (W2)

| Deliverable | Owner | Exit |
|---|---|---|
| One region loads | Environment | Wreck Coast playable |
| Player moves and interacts | Engineering | Walk, run, crouch, interact |
| Save and load | Engineering | Round trip works |
| HUD and Tidewatch shell | UI | Map and log tabs |

**Fallback.** If the region is not ready, use a greybox scene. The skeleton is about systems, not art.

### Q.2.3 M2 — Signal prototype (W5)

| Deliverable | Owner | Exit |
|---|---|---|
| Frame console | Systems Engineer | 64/384 accounting |
| Energy model | Systems Engineer | Demand, bank, tiers |
| One frame fires | Engineering | Burst and acknowledgement |
| Radio tuning | Audio and UI | Continuous dial |

**Fallback.** If the console is too complex, cut the per-cell inspection and keep the totals. Never cut the accounting.

### Q.2.4 M3 — Act I playable (W8)

| Deliverable | Owner | Exit |
|---|---|---|
| M1–M6 playable | Design | Start to finish |
| Temporary art acceptable | Art | Greybox plus temp |
| Act I tests pass | QA | 24 mission tests |
| First playtest | QA and Design | P1 complete |

**Fallback.** If M5 or M6 slips, ship M1–M4 and finish M5–M6 in W9. Act I is the demo's backbone.

### Q.2.5 M4 — Systems complete (W12)

| Deliverable | Owner | Exit |
|---|---|---|
| All §B systems | Engineering | Unit and integration tests |
| AI archetypes | Engineering | Six archetypes |
| Weather and pulse | Engineering | Five states |
| Accessibility | UI and Engineering | All settings |

**Fallback.** If a system slips, cut its optional depth, not its core rule. Example: cut animal variety, keep animal noise.

### Q.2.6 M5 — Content complete (W16)

| Deliverable | Owner | Exit |
|---|---|---|
| M1–M30 and D12 | Design | All playable |
| Four endings | Design and Engineering | All reachable |
| All dialogue and barks | Narrative and Audio | Recorded or temp |
| Second playtest | QA | P2 complete |

**Fallback.** If Act IV slips, cut optional objectives first, then M23 or M27's optional content. Never cut a component mission.

### Q.2.7 M6 — Art and audio pass (W19)

| Deliverable | Owner | Exit |
|---|---|---|
| Environment final for slice | Art | Ten regions at target |
| Characters final | Art | Fourteen characters |
| VFX final | Technical Art | All effects |
| Audio final | Audio | Mix and VO |
| Third playtest | QA | P3 complete |

**Fallback.** If art slips, protect the vertical slice and the four endings; leave secondary regions at high-quality stand-in.

### Q.2.8 M7 — Performance and platform (W21)

| Deliverable | Owner | Exit |
|---|---|---|
| Benchmarks captured | Technical Art | Five scenes |
| Both builds run | Engineering | Windows and macOS |
| Budgets met or waived | Technical Art | Exception log |
| Platform tests | QA | Ten checks per platform |

**Fallback.** If the Windows machine is unavailable, borrow one or use a cloud GPU instance for a smoke test. A VM is not sufficient.

### Q.2.9 M8 — Release candidate (W23)

| Deliverable | Owner | Exit |
|---|---|---|
| Regression green | QA | Suite passes |
| Known issues listed | QA | Every issue has an ID |
| Artifacts packaged | Producer | Both platforms |
| Submission docs | Producer | DOCX and PDF |

**Fallback.** If a regression fails, delay submission by one week or cut the feature that broke. Never ship a save corruption bug.

### Q.2.10 M9 — Submission (W24)

| Deliverable | Owner | Exit |
|---|---|---|
| Upload complete | Producer | All files |
| Receipt recorded | Producer | Confirmation |
| Final delivery report | Producer | Signed |

---

## Q.3 Critical path

```
M0 → M1 → M2 → M4 → M5 → M7 → M8 → M9
          ↘ M3 ↗
```

The critical path runs through the signal prototype, because the ending depends on it. Content can slip around it; the frame console cannot.

### Q.3.1 Critical dependencies

| Dependency | Blocks | Mitigation |
|---|---|---|
| Frame console | M30, all endings | Prototype at M2 |
| Save schema | Every mission | Define at M1 |
| Region streaming | Full island | Skeleton at M1 |
| AI perception | Stealth missions | Prototype at M4 |
| Official assets | Four missions | Fallback custom assets |
| Windows hardware | Platform test | Borrow or cloud |
| Voice recording | Dialogue pass | Temp VO until W16 |

---

## Q.4 Responsibilities by milestone

| Milestone | Creative | Producer | Narrative | Design | Engineering | Art | Audio | QA |
|---|---|---|---|---|---|---|---|---|
| M0 | Sign | Own | Sign | Sign | Review | Review | Review | Review |
| M1 | Review | Track | — | Review | Own | Own | — | Test |
| M2 | Review | Track | — | Review | Own | — | Review | Test |
| M3 | Review | Track | Review | Own | Support | Support | Support | Own |
| M4 | Review | Track | — | Review | Own | — | Support | Test |
| M5 | Review | Track | Own | Own | Support | Support | Support | Own |
| M6 | Sign | Track | Sign | Review | Support | Own | Own | Test |
| M7 | Review | Track | — | — | Own | Own | — | Own |
| M8 | Sign | Own | Review | Review | Own | Review | Review | Own |
| M9 | Sign | Own | — | — | Support | — | — | Sign |

---

## Q.5 Buffer and contingency

### Q.5.1 Buffer

| Buffer | Weeks | Use |
|---|---|---|
| Content buffer | 2 | Mission overruns |
| Polish buffer | 1 | Art and audio |
| Release buffer | 1 | Platform and submission |
| **Total** | **4** | |

The schedule above uses 24 weeks including the four-week buffer. Without buffer, the plan is 20 weeks and has no room for error.

### Q.5.2 Contingency rules

1. Buffer is spent by the Producer, not by individual leads.
2. A buffer spend is recorded with its cause.
3. Buffer is not used to add scope.
4. If buffer is exhausted, scope is cut in the order below.

### Q.5.3 Cut order

| Order | Cut | Impact |
|---|---|---|
| 1 | Optional objectives | Less content, same story |
| 2 | Secondary barks | Less texture, same scenes |
| 3 | Wildlife variety | Less atmosphere |
| 4 | One mid-act mission (M23 or M27 optional content) | Shorter act |
| 5 | High quality tier | Visual downgrade |
| 6 | Vertical slice length | Shorter demo |
| Never | A component mission | Story breaks |
| Never | An ending | Requirement breaks |
| Never | The frame console | Requirement breaks |

---

## Q.6 Risk and fallback

| Risk | Trigger | Fallback | Owner |
|---|---|---|---|
| Asset acquisition blocked | No files by W4 | Custom assets labelled new | Producer |
| Frame console too complex | Playtest confusion at M3 | Simplify UI, keep accounting | Design |
| Act IV overruns | M5 slips by 2 weeks | Cut optional objectives, merge M23 into M24 | Design |
| Windows hardware unavailable | No machine by W18 | Cloud GPU smoke test, document limitation | Producer |
| Voice recording slips | No VO by W16 | Temp VO, ship with subtitles | Audio |
| Performance misses | Benchmarks over budget at M7 | Lower default tier, reduce foliage | Technical Art |
| Save corruption | Any S1 | Stop feature work, fix save | Engineering |
| Team member unavailable | Any week | Merge roles per §A.5.2, extend schedule | Producer |

---

## Q.7 Schedule acceptance

| # | Criterion |
|---|---|
| Q7-AC-01 | Every milestone has a demonstrable exit |
| Q7-AC-02 | The critical path is identified |
| Q7-AC-03 | Every role has milestone responsibilities |
| Q7-AC-04 | Buffer is explicit and owned |
| Q7-AC-05 | Cut order protects canon and requirements |
| Q7-AC-06 | No calendar date is invented |
| Q7-AC-07 | Risks have fallbacks and owners |

---

*End of §Q*
# §R. COMPETITION VERTICAL SLICE

## R.0 Purpose

The vertical slice is the build judges play. It must be short enough to finish in a session, polished enough to feel like a game, and honest enough to represent the full campaign. It is not a demo reel and not a trailer; it is a playable argument.

**Target length:** 45–60 minutes. **Target content:** Act I, compressed. **Target quality:** final art, audio and UI for the included content.

`[HUMAN DECISION — APPROVED]` The slice definition below was approved by the project owner on 29 November 2026 under P-07. It is the competition build, and it is not the campaign.

### R.0.1 Scope boundary

| Is | Is not |
|---|---|
| A 53-minute playable argument for the full game | A shortened version of the eight-hour campaign |
| Act I content with final presentation | A greybox or a vertical cut of Acts II–V |
| One continuous new-game path plus a judge save | A mission-select build |
| Four official assets used mechanically | A showcase of every asset in the register |
| One ending state: the signal decodes | Four playable endings |

If a feature is not listed in §R.1.1 or §R.9, it is not in the slice. Adding content to the slice requires a change record under §A.10.

---

## R.1 Content selection

### R.1.1 Included

| Content | Minutes | Why |
|---|---|---|
| Boot and menu | 1 | Title, new game, first load |
| Opening cinematic C01 | 2 | Establishes Rowan, Maren, the crash |
| M1 Dead Air | 12 | Teaches movement, injury, treatment |
| M2 The Watch That Washed Ashore | 10 | Teaches search, evidence, Tidewatch, radio |
| M4 Footprints in the Salt (shortened) | 8 | Teaches stealth, bridge, crate, radio |
| Tideline hub (compressed M3 and M5) | 5 | Teaches camp, trust, water, the photograph |
| M6 The First Relay | 14 | Teaches cable, tuning, Listen, the signal |
| Closing beat | 1 | The burst decodes; the island answers |
| **Total** | **53** | |

### R.1.2 Excluded

| Content | Why excluded |
|---|---|
| M3 full survival loop | Compressed into the hub; the full loop is slower than a demo allows |
| M5 full camp politics | Compressed to the photograph and Nuwan's test |
| M7–M30 | Out of scope for a 53-minute slice |
| Four endings | Represented by the M6 signal decode, not played |
| Full inventory depth | Two tools and six item types only |

### R.1.3 What the slice must prove

| # | Claim | Evidence in slice |
|---|---|---|
| 1 | The island is explorable | Coast, wreck, salt flats, camp, ridge |
| 2 | Survival is a route constraint | Injury, water, warmth, stamina |
| 3 | Stealth is readable | Warden checkpoint, dog, noise |
| 4 | The signal is the game | Radio, cable, tuning, burst decode |
| 5 | The official assets are mechanical | Crate, bridge, radio, cable |
| 6 | The story has a human core | Maren's recording, Noor's photograph |
| 7 | The UI is diegetic | Tidewatch, radio dial, prompts |

---

## R.2 Slice flow

### R.2.1 Minute-by-minute

| Minute | Beat | Player does |
|---|---|---|
| 0:00 | Boot and menu | Starts new game |
| 0:01 | C01 The Fall | Watches, then controls Rowan |
| 0:03 | M1 cockpit | Cuts harness, escapes |
| 0:08 | M1 beach | Treats arm, climbs |
| 0:13 | M1 end | Sees the island |
| 0:15 | M2 wreck | Returns, powers recorder |
| 0:20 | M2 recording | Hears Maren |
| 0:24 | M2 pod | Finds Tidewatch |
| 0:25 | M4 trail | Follows footprints |
| 0:28 | M4 checkpoint | Avoids or passes Wardens |
| 0:31 | M4 bridge | Crosses the channel |
| 0:32 | M4 contact | Meets Isha |
| 0:33 | Hub | Enters Tideline, repairs water, sees photo |
| 0:38 | M6 ridge | Climbs, splices cable |
| 0:43 | M6 search | Survives the patrol |
| 0:48 | M6 burst | Decodes "quiet window" |
| 0:52 | Closing | Title, prompt to wishlist or read more |

### R.2.2 Rules

1. No tutorial pop-up lasts more than 4 s.
2. Every tutorial is a prompt on an object, not a modal.
3. The player can skip C01 after first view.
4. The slice autosaves at each mission boundary.
5. The slice ends with a clear "end of demo" screen, not a crash.

---

### R.2.3 Start and completion conditions

| Condition | Definition |
|---|---|
| **Start state** | New game, default difficulty, no carried progress. Rowan is in the cockpit at 0:00 of C01. |
| **Start inventory** | None. The harness knife is picked up in M1. |
| **Start flags** | All flags default. No judge-only state in the new-game path. |
| **Completion trigger** | The M6 burst decodes and the "quiet window" line is displayed, followed by the end-of-demo card. |
| **Completion state** | `SliceComplete = true`; the save is retained and can be reloaded. |
| **Failure states** | Death returns to the last checkpoint, not to the menu. A crash returns to the menu with the last autosave intact. |
| **Time to completion** | 45–60 minutes for a first-time player; 20–30 minutes for a returning player using the skip. |
| **What the player must have done** | Escaped the cockpit, treated the injury, recovered Maren's recording, found Tidewatch, crossed the bridge, reached Tideline, spliced the M6 cable and decoded the burst. |

**Why these are fixed.** A judge who cannot tell whether they finished cannot judge the build. The completion card states what was demonstrated, what was cut and where the full game continues.

## R.3 Demo flow for judges

### R.3.1 Curated path

The judge build includes a "Judge Mode" save that starts at M6 with the cable, the Tidewatch and the bridge already known. This lets a judge see the signal mechanic within five minutes.

| Step | Time | What to show |
|---|---|---|
| 1 | 0:00 | Menu and title |
| 2 | 0:30 | Load Judge Mode |
| 3 | 1:00 | Climb the ridge, Listen |
| 4 | 3:00 | Splice the cable with the official plug |
| 5 | 5:00 | Tune the radio, decode the burst |
| 6 | 7:00 | Return to the camp, see the photograph |
| 7 | 9:00 | End of demo, credits |

### R.3.2 Rules

1. Judge Mode is a save file, not a separate build.
2. Judge Mode is labelled clearly.
3. Judge Mode does not skip the mechanics; it skips the travel.
4. The full slice remains playable from a new game.
5. No judge-only content appears in the campaign.

---

## R.4 Judge-facing moments

| Moment | Why it matters | Where |
|---|---|---|
| The crash | Immediate scale and stakes | C01 |
| Maren's recording | The story has a person in it | M2 |
| The crate search | The official asset is a mechanic | M2, M4 |
| The checkpoint | Stealth is readable | M4 |
| The bridge | Weight and route are real | M4 |
| The photograph | Noor is a person, not a goal | Hub |
| The cable splice | The official asset is a mechanic | M6 |
| The tuning dial | The signal is a skill | M6 |
| The burst decode | The campaign's promise | M6 |
| The island reveal | The world is the product | M1 |

---

## R.5 Slice acceptance criteria

| # | Criterion | Test |
|---|---|---|
| R5-AC-01 | Completes in 45–60 minutes | Timed playtest, 5 players |
| R5-AC-02 | Runs on Windows and macOS | Platform checklist |
| R5-AC-03 | No S1 or S2 defects | QA sign-off |
| R5-AC-04 | All four official assets appear mechanically | Asset audit |
| R5-AC-05 | Save and load work at every boundary | Save matrix |
| R5-AC-06 | Controller and keyboard both work | Input test |
| R5-AC-07 | No unverified frame rate is claimed | Documentation audit |
| R5-AC-08 | The demo ends cleanly | End screen test |
| R5-AC-09 | Every §I.15.1 accessibility feature passes its test | Accessibility test set |
| R5-AC-10 | No campaign content outside §R.1.1 is reachable | Content audit |
| R5-AC-11 | The judge save reaches the burst in under 5 minutes | Timed judge run |
| R5-AC-12 | No mission in the slice depends on a system excluded in §R.10 | Dependency audit |

## R.6 Slice production plan

### R.6.1 Build order

| Order | Task | Week |
|---|---|---|
| 1 | Greybox M1 and M2 | W1–W2 |
| 2 | Player, interaction, save | W2–W3 |
| 3 | M4 stealth and bridge | W3–W4 |
| 4 | Hub and photograph | W4–W5 |
| 5 | M6 cable and tuning | W5–W6 |
| 6 | Art pass, audio pass | W6–W8 |
| 7 | Polish and bug fix | W8–W9 |
| 8 | Platform builds | W9 |

### R.6.2 Rules

1. The slice is built alongside the campaign, not after it.
2. Every system added to the campaign is tested in the slice first.
3. The slice is frozen at M6; no new content after that.
4. Polish is scheduled, not hoped for.
5. The slice is the first thing QA tests every build.

---

## R.7 Slice risks

| Risk | Impact | Mitigation |
|---|---|---|
| Slice too long | Judges do not finish | 53-minute target, Judge Mode |
| Slice too short | Does not feel like a game | Include the full M6 payoff |
| Art not final | Looks unfinished | Protect slice art budget |
| Audio not final | Feels flat | Record Maren and Isha first |
| Performance | Stutter in the demo | Benchmark the slice weekly |
| Asset absence | Requirement unmet | Fallback assets labelled new |

---

## R.8 Slice acceptance summary

| Area | Acceptance |
|---|---|
| Length | 45–60 minutes |
| Content | C01, M1, M2, M4, hub, M6 |
| Story | Crash, Maren, Noor, the signal |
| Systems | Movement, survival, stealth, carry, radio, cable, bridge |
| Assets | All four official assets mechanical |
| Platforms | Windows and macOS |
| Quality | Final art and audio for included content |
| Honesty | No claim beyond what is built |

---

## R.9 Required content for the slice

### R.9.1 Missions and scenes

| Item | Required | Notes |
|---|---|---|
| Boot and menu | Yes | 1 minute; title, new game, first load |
| C01 The Fall | Yes | 2:10, skippable after first view |
| M1 Dead Air | Yes | Full, 12 minutes |
| M2 The Watch That Washed Ashore | Yes | Full, 10 minutes |
| M4 Footprints in the Salt | Yes | Shortened to 8 minutes; checkpoint, bridge, Isha contact |
| Tideline hub | Yes | Compressed M3 and M5; water repair, photograph, Nuwan's test |
| M6 The First Relay | Yes | Full, 14 minutes; cable splice, tuning, burst decode |
| Closing card | Yes | 1 minute; what was shown, what was cut |

### R.9.2 Environments

| Region | Extent | Purpose |
|---|---|---|
| Wreck coast | Playable | M1, M2 |
| Salt flats and channel | Playable | M4 |
| Tideline camp | Playable | Hub |
| Cinder Ridge approach | Playable | M6 |
| Lumen, Hollows, Warden yards | Not built | Named in the closing card only |

### R.9.3 Characters and voice

| Character | Appears | Voice |
|---|---|---|
| Rowan | Yes, player | Full |
| Maren | Recording (M1, M2) | Full |
| Isha | Yes (M4, M6 radio) | Full |
| Nuwan | Yes (hub/M5) | Full |
| Miri | Yes (hub/M5) | Full |
| Noor | Photograph; M1 radio fragment (unidentified) | One line (2.1 s) |
| Vask | M4 radio | One line |

Seven voiced performers, matching §D.16. Ostrander and Strand are not in the slice; they are full-campaign roles. Non-voiced gameplay characters (Warden patrol, dog, background islanders) do not add performers.

### R.9.4 Systems

| System | Required depth |
|---|---|
| Movement and traversal | Walk, run, crouch, climb, vault, swim |
| Injury and treatment | One wound type, one treatment, one infection timer |
| Survival | Water, warmth, stamina; no hunger system in the slice |
| Stealth | Crouch noise, cover, one dog, one patrol route |
| Carry | Two-handed crate carry, one bridge crossing |
| Radio | Continuous tuning, one band, one burst decode |
| Cable and relay | One splice, one official plug, one continuity test |
| Tidewatch | Three tabs: map, objectives, evidence |
| Save | Autosave at each mission boundary, manual save at the hub |

### R.9.5 UI and audio

| Item | Required |
|---|---|
| Screens | Boot, main menu, new game, pause, settings, end-of-demo |
| HUD | Minimal; objective, interaction prompt, injury, stamina |
| Accessibility | Every §I.15.1 feature |
| Music | One exploration bed, one tension bed, one decode sting |
| Ambience | Coast, wreck interior, salt flat wind, camp, ridge |
| SFX | Footsteps by surface, crate, cable, radio, water |
| Mix | Five buses per §I.15.1 A-14 |

### R.9.6 Testing

| Test | Scope |
|---|---|
| Timed run | Five first-time players, 45–60 minutes |
| Save matrix | Every boundary, plus quit-and-resume |
| Input matrix | Keyboard/mouse, gamepad, remap |
| Accessibility set | T-ACC-01 to T-ACC-10 |
| Content audit | No mission outside §R.1.1 reachable |
| Platform | Windows competition hardware and the Intel Mac |

---

## R.10 What is excluded, and why

| Excluded | Reason | Consequence for the slice |
|---|---|---|
| Acts II–V | Would triple the build and dilute the polish | The closing card states that the campaign continues |
| All four endings | Each needs its own M30 content and a charged bank | One ending state: the signal decodes |
| The full survival loop | Slower than a demo allows | Compressed into the hub |
| Component chain and custody | Depends on Acts II–IV | Referenced, not played |
| The frame console | Requires the bank, the masts and D12 | Shown as a still in the closing card |
| The Quiet Limit arithmetic | Not reachable before the bank exists | Named in the closing card, not simulated |
| Save migration | No prior version exists | Not applicable |
| Localisation | Source language only | Not applicable |
| Multiplayer, co-op, online | Out of genre | Not applicable |

**Why the frame console is excluded.** It is the campaign's central system, and showing it without the bank, the masts and D12 would teach the player a rule the slice cannot demonstrate. The closing card shows one frame still and says where it is played. This is honest, and it is cheaper than a fake console.

---

## R.11 Definition of a complete slice

The slice is complete when all of the following are true:

1. A new game reaches the end-of-demo card in 45–60 minutes without a crash.
2. The judge save reaches the burst in under five minutes.
3. All four official assets are used mechanically and are recorded in the asset audit.
4. Every mandatory accessibility feature in §I.15.1 passes its test.
5. Save and load work at every boundary and after a quit.
6. The build runs on Windows competition hardware and on the Intel Mac.
7. The closing card accurately states what was shown and what was cut.
8. No document claims a frame rate, a playtest result or an asset ownership that the build cannot support.

The slice is not complete when it merely runs. It is complete when it argues for the game and tells the truth about its own scope.

---

*End of §R*
# §S. IMPLEMENTATION REGISTERS

## S.0 Purpose

The registers are the single source of truth for what is being built, in what order, and how completion is judged. Every row has a priority, a dependency, an implementation description and an acceptance criterion. A feature without a row is not in scope.

---

## S.1 Priority definitions

| Priority | Meaning | Rule |
|---|---|---|
| P0 | Required for the vertical slice or a competition requirement | Cannot be cut |
| P1 | Required for the campaign to be complete | Cut only with Creative Director approval |
| P2 | Important for quality, not for completion | Cut first under schedule pressure |
| P3 | Stretch or polish | Cut without approval |

P0 protects the slice and the seven requirements. P1 protects the story. P2 protects the feel. P3 protects the ambition.

---

## S.2 Mission register

| ID | Title | Act | Priority | Depends on | Systems | Acceptance |
|---|---|---|---|---|---|---|
| M01 | Dead Air | I | P0 | New game | Movement, injury, treatment | Player reaches the ridge |
| M02 | The Watch That Washed Ashore | I | P0 | M01 | Search, evidence, radio | Tidewatch equipped |
| M03 | A Place to Breathe | I | P1 | M02 | Survival, crafting, rest | Player sleeps and wakes |
| M04 | Footprints in the Salt | I | P0 | M03 | Stealth, bridge, radio | Isha contact |
| M05 | The People of Tideline | I | P0 | M04 | Dialogue, trust, crafting | Nuwan agrees to help |
| M06 | The First Relay | I | P0 | M05 | Cable, tuning, stealth | Burst decoded |
| M07 | The Cutter | II | P1 | M06 | Repair, tool, HUD | Shortcut opened |
| M08 | Green Roof | II | P1 | M07 | Bridge, foraging, wildlife | Basin crossed |
| M09 | The Silverfall Spillway | II | P1 | M08 | Puzzle, carry, install | Component A installed |
| M10 | The Hard Pulse | II | P1 | M09 | Evidence, weather | Schedule copied |
| M11 | The Flooded Ward | II | P1 | M10 | Swimming, evidence | Transfer log found |
| M12 | The Faraday Pouch | II | P1 | M11 | Puzzle, tool, stealth | Pouch equipped |
| M13 | Vault 9 | III | P1 | M12 | Stealth, puzzle, custody | B handed to Isha |
| M14 | The Quiet Wardens | III | P1 | M13 | Stealth, evidence, radio | Route order obtained |
| M15 | The Listeners' Path | III | P1 | M14 | Listen, hazard | Choir admits player |
| M16 | The Cantor's Terms | III | P1 | M15 | Dialogue, puzzle | Passage granted |
| M17 | The Water Under Stone | III | P1 | M16 | Cave, bridge, evidence | Page recovered |
| M18 | The Coupling Niche | III | P1 | M17 | Puzzle, carry, custody | C at Tideline |
| M19 | The Dry Dock | IV | P1 | M18 | Dialogue, stealth, trade | Route chosen |
| M20 | The Manifest | IV | P1 | M19 | Stealth, evidence, carry | Cells and manifest out |
| M21 | The Second Stash | IV | P1 | M20 | Custody, storage | Components stored |
| M22 | The Dinner | IV | P1 | M21 | Dialogue, social | Response resolved |
| M23 | The Withdrawal | IV | P2 | M22 | Custody, stealth, combat | At least one component safe |
| M24 | The Ash Trail | IV | P1 | M23 | Climb, carry, custody | D at trailhead |
| M25 | The Ridge Line | IV | P1 | M24 | Carry, power, combat | Cells at Tower road |
| M26 | The Reunion | IV | P1 | M25 | Dialogue, install, diagnostic | Diagnostic complete |
| M27 | The Mast Head | IV | P1 | M26 | Climb, install | Seven feeds addressable |
| M28 | The Ledger | IV | P1 | M27 | Evidence, custody | Custody chosen |
| D12 | The Quiet Window | IV | P1 | M28 | Energy, frame, commitment | Charger armed |
| M29 | The Long Night | V | P1 | D12 | Combat, energy, defence | Bank at target |
| M30A | The Gallery | V | P1 | M29 | Traversal, Choir | Counterweight armed |
| M30B | The Core | V | P1 | M30A | Dialogue, authority | Mode and custody set |
| M30C | The Burst | V | P1 | M30B | Frame, burst, ending | Acknowledgement |

### S.2.1 Mission register rules

1. P0 missions are the slice and the first act.
2. No mission is P0 unless it is in the vertical slice or a requirement.
3. A mission's dependencies must be earlier in the campaign or a valid optional branch.
4. A mission with a component is never P3.
5. Every mission row has a matching §E entry.

---

## S.3 Asset register

### S.3.1 Official assets

| Asset | Priority | Depends on | Implementation | Acceptance |
|---|---|---|---|---|
| Wooden Crate | P0 | Download, import | Wrapper prefab, collider, LODs, loot | Opens, loots, makes noise |
| Power Cable | P0 | Download, import | Plug prefab, custom span, socket | Connects, traces, repairs |
| Bridge | P0 | Download, import | Four state variants, weight limit | Crosses with weight check |
| Military Radio | P0 | Download, import | Tune, voice, transcript | Tunes, plays, decodes |

### S.3.2 Custom key assets

| Asset | Priority | Depends on | Implementation | Acceptance |
|---|---|---|---|---|
| Rowan | P0 | Rig | Body, gear, 4 LODs | Animates, carries |
| Noor | P0 | Rowan rig | Body, lab coat | Reunion scene |
| Ostrander | P0 | Rig | Coat, Key chain | Dinner, Core |
| Tidewatch | P0 | UI | Wrist device, tabs | Opens, maps, logs |
| Component A | P1 | Prop | Cradle, install socket | Installs at dam |
| Component B | P1 | Prop | Fragile, calibration | Installs at Tower |
| Component C | P1 | Prop | Heavy, coupling | Installs at Tower |
| Component D | P1 | Prop | Mast coupling | Installs at mast head |
| Six cells | P1 | Prop | Rack, carry, charge | Charges bank |
| Frame console | P1 | UI | 64-cell strip, totals | Refuses illegal frames |
| Counterweight | P1 | Structure | Three-stage arming | Seals the Throat |
| Ledger Core | P1 | UI | Three partitions | Reads, custody |
| Radio set | P0 | Official radio | Wrapper, tuning | Plays voice |

---

## S.4 Character register

| Character | Priority | Depends on | Implementation | Acceptance |
|---|---|---|---|---|
| Rowan | P0 | Rig, animation | Player character | Full movement set |
| Noor | P0 | Rowan rig | NPC, dialogue | Reunion, final |
| Ostrander | P0 | Rig | NPC, antagonist | Dinner, Core |
| Strand | P1 | Rig | NPC, combat leader | M29 surrender |
| Kestrel | P1 | Rig | NPC, harbour | M19–M23 |
| Maren | P1 | Rig, VO | Recording, body | M1, M2 |
| Nuwan | P0 | Rig | NPC, ally | M5, M24 |
| Isha | P0 | Rig | NPC, scout | M4–M30 |
| Cantor | P1 | Rig | NPC, Choir | M16, M30A |
| Pell | P2 | Rig | NPC, optional | M8, M28 |
| Vask | P1 | Rig | NPC, officer | M22–M30 |
| Miri | P0 | Rig | NPC, medic | M5, M29 |
| Hal | P1 | Rig | NPC, engineer | M19–M23 |
| Rusk | P2 | VO only | Audio logs | M17, M28 |

---

## S.5 Location register

| Region | Priority | Depends on | Implementation | Acceptance |
|---|---|---|---|---|
| Wreck Coast | P0 | Terrain | Coast, wreck, shelter | Slice playable |
| Tideline Camp | P0 | Structures | Camp, clinic, water tower | Hub playable |
| Greenroof Jungle | P1 | Foliage | Basin, trails, listening post | M7–M8 playable |
| Silverfall Dam | P1 | Structures | Dam, spillway, gallery | M9–M10 playable |
| Meridian Annex | P1 | Structures | Perimeter, vault, lab | M11–M13 playable |
| Wreck Harbor | P1 | Structures | Yard, dry dock, office | M19–M20 playable |
| The Hollows | P1 | Cave kit | Passages, settlement, gallery | M15–M18 playable |
| Cinder Ridge | P1 | Terrain | Ridge, switchyard, trail | M24–M25 playable |
| Lumen Station | P1 | Structures | Lab, dorm, vault | M26, M28 playable |
| Cormorant Tower | P1 | Structure | Tower, mast head, tuning room | M27–M30 playable |

### S.5.1 Sub-location register

| Sub-location | Priority | Region | Acceptance |
|---|---|---|---|
| Tideline Stash | P1 | Wreck Coast | Component C stored |
| Second Stash | P1 | Tideline | B and C stored |
| Switchyard | P1 | Cinder Ridge | Power choice works |
| Ridge Line | P1 | Cinder Ridge | Cells cross |
| Listeners' Gallery | P1 | Hollows | Counterweight arms |
| Transmitter Hall | P1 | Tower | B installs |
| Coupling Vault | P1 | Tower | C installs |
| Bank Room | P1 | Tower | Cells charge |
| Operator Desk | P1 | Lumen | Key slot works |
| Vault 9 | P1 | Annex | B recovered |
| Ash Trail hut | P1 | Cinder Ridge | D recovered |
| Service funicular | P2 | Lumen–Tower | Travel works |
| Throat Shaft | P1 | Hollows–Lumen | Part A route works |

---

## S.6 Gameplay systems register

| System | Priority | Depends on | Implementation | Acceptance |
|---|---|---|---|---|
| Movement | P0 | Input | State machine | All states blend |
| Camera | P0 | Movement | Third, first, hybrid | No clipping, no snap |
| Interaction | P0 | Camera | Interface, prompts | Every prompt names verb |
| Survival | P0 | Time | Four needs | No need kills directly |
| Stamina | P0 | Movement | Pool, drain, recovery | Exhaustion works |
| Carry | P0 | Inventory | Load tiers, component | Overload blocks climb |
| Injury | P0 | Health | Localised injuries | Treatment works |
| Inventory | P0 | Data | 12 slots, belt, back | Evidence protected |
| Evidence | P0 | Inventory | Named items, conceal | Full Evidence gate |
| Crafting | P1 | Inventory | Eight recipes | Four ingredients max |
| Tools | P0 | Inventory | Eight tools | Condition tracked |
| Custody | P1 | Carry | Per-component state | Handoffs persist |
| Progression | P1 | Missions | Knowledge, trust | No XP |
| Stealth | P0 | AI | Cone, noise, alert | No wall detection |
| Combat | P1 | AI | Melee, firearm, cover | Every fight avoidable |
| Weather | P0 | Time | Five states | Pulse hides HUD |
| Save | P0 | All | Versioned JSON | Round trip works |
| Difficulty | P1 | All | Four profiles | Endings unaffected |
| Accessibility | P0 | UI | Settings, cues | Every cue visual |
| Signal energy | P0 | Data | Demand, bank, tiers | Formulas exact |
| Frame console | P0 | Signal | 64 cells, totals | 64/384 enforced |
| Radio | P0 | Audio | Tuning, voice | Continuous dial |
| Dialogue | P0 | Data | Graph, choices | Silent option |
| Custody choice | P1 | Ledger | Four options | Ending gate |
| Counterweight | P1 | Signal | Three stages | Seals Throat |
| Ledger | P1 | Evidence | Three partitions | Custody set |
| Endings | P1 | All | Four gates | All reachable |
| UI screens | P0 | Data | Menus, HUD, map | All input paths |
| Audio mixer | P0 | Audio | Buses, snapshots | Listen ducks |
| Streaming | P0 | Scenes | Region load | Seamless |
| AI perception | P0 | AI | Sight, hearing | Meter-based |
| AI patrol | P0 | AI | Nodes, edges | No teleport |
| AI combat | P1 | AI | Cover, roles | No friendly fire |

---

## S.7 Technical dependency register

| Dependency | Priority | Depends on | Risk | Mitigation |
|---|---|---|---|---|
| Unity 6 URP | P0 | Licence | Version changes | Pin version |
| Blender | P0 | Install | Export differences | Standard settings |
| IL2CPP | P0 | Unity | Build time | CI cache |
| Addressables | P0 | Unity | Handle leaks | Release on unload |
| Input System | P0 | Unity | Rebinding bugs | One action asset |
| TextMeshPro | P0 | Unity | Font atlas | Shared atlas |
| Timeline | P0 | Unity | Skip bugs | State restore |
| Cinemachine | P0 | Unity | Camera snap | Blend tests |
| macOS notarisation | P1 | Apple account | Delay | Start early |
| Windows signing | P2 | Certificate | Cost | Optional for jam |
| Fab assets | P0 | Epic login | Blocked | Fallback assets |
| Git LFS | P0 | Repo | Large files | Configure early |
| CI runner | P1 | Machine | No automation | Manual builds |

---

## S.8 Testing register summary

| Area | Test IDs | Owner | Gate |
|---|---|---|---|
| Missions | 136 | QA | M3, M5 |
| Save | 8 states | Engineering | M5 |
| Endings | 7 cases | Design | M5 |
| Performance | 5 scenes | Technical Art | M7 |
| Platform | 10 checks | QA | M7 |
| Accessibility | 8 checks | UI | M6 |
| Regression | Full suite | QA | M8 |

### S.8.1 Test register rules

1. Every P0 system has at least one test.
2. Every mission has at least four tests.
3. Every ending has a fixture.
4. Every fixed S1 has a regression test.
5. The register is updated with every build.

---

## S.9 Change log

The authoritative Part 2 change log is §A.10.3. It records the version-level history from v1.0 to v1.3. The table below records only register-level changes that affect §S; the IDs are prefixed `SR-` so they cannot collide with the version log.

| ID | Date | Class | Change | Sections | Approved |
|---|---|---|---|---|---|
| SR-001 | 29 Nov 2026 | C1 | D12 timing clarified as afternoon | §E, §Q | Design Lead |
| SR-002 | 29 Nov 2026 | C1 | Asset mission counts aligned to matrix | §H, §S | Producer |
| SR-003 | 29 Nov 2026 | C1 | Phase 4 audit: C01 duration, island dimensions, performance arithmetic, asset coverage, frame-console example and slice total corrected | §B, §E, §F, §H, §I, §N, §R, App. F | Creative Director |
| SR-004 | 30 Nov 2026 | C1 | v1.3 correction pass: slice total and performer count corrected; M30B Noor classified as radio; evidence-register cross-references aligned | §B, §E, §R, §S | Documentation lead |

---

## S.10 Register acceptance

| # | Criterion |
|---|---|
| S10-AC-01 | Every mission has a row |
| S10-AC-02 | Every row has a priority and dependency |
| S10-AC-03 | Every row has an acceptance criterion |
| S10-AC-04 | Every P0 row is in the vertical slice or a requirement |
| S10-AC-05 | Every asset and character has an owner |
| S10-AC-06 | The change log records every post-baseline change |

---

*End of §S*
# PART 2 — APPENDICES

## Appendix A — Priority definitions

| Priority | Meaning | Cut rule |
|---|---|---|
| P0 | Required for the vertical slice or a GAMORA requirement | Never cut |
| P1 | Required for the campaign to be complete | Cut only with Creative Director approval |
| P2 | Important for quality, not completion | Cut first under schedule pressure |
| P3 | Stretch or polish | Cut without approval |

### A.1 Assignment rules

1. A system is P0 if the vertical slice cannot run without it.
2. A mission is P0 if it is in the slice or demonstrates a requirement.
3. An asset is P0 if a P0 mission uses it as a mechanic.
4. A P0 item may depend only on P0 items.
5. If a P1 item becomes a dependency of a P0 item, it is promoted to P0.

---

## Appendix B — Naming conventions

### B.1 Prefixes

| Prefix | Category |
|---|---|
| `CHR_` | Named character |
| `ENM_` | Enemy |
| `WLD_` | Wildlife |
| `PRP_` | Prop |
| `WPN_` | Weapon |
| `EQP_` | Equipment or tool |
| `VEH_` | Vehicle |
| `STR_` | Structure |
| `MAT_` | Material |
| `TEX_` | Texture |
| `VFX_` | Visual effect |
| `ANM_` | Animation |
| `SFX_` | Sound effect |
| `AMB_` | Ambience |
| `MUS_` | Music |
| `VO_` | Voice |
| `UI_` | Interface |
| `DAT_` | Data asset |
| `BENCH_` | Benchmark scene |

### B.2 Suffixes

| Suffix | Meaning |
|---|---|
| `_A`, `_B` | Variant |
| `_LOD0`–`_LOD3` | Level of detail |
| `_COL` | Collision |
| `_BC` | Base colour |
| `_N` | Normal |
| `_ORM` | Occlusion, roughness, metallic |
| `_E` | Emissive |
| `_MASK` | Mask |
| `_2K`, `_1K`, `_512` | Texture size |
| `_SK` | Skeletal |
| `_ST` | Static |

### B.3 Examples

```
CHR_Rowan_Body_LOD0
ENM_Warden_Rifleman_LOD2
PRP_Crate_Wooden_A
TEX_Crate_Wooden_BC_1K
MAT_Crate_Wooden
ANM_Rowan_Walk_F
VO_Rowan_M01_001
DAT_Mission_M01
BENCH_Jungle
```

### B.4 Rules

1. No spaces in asset names.
2. No version numbers in asset names; versions live in the repository.
3. No personal names in asset names.
4. Names are ASCII.
5. The validator rejects violations.

---

## Appendix C — ScriptableObject schemas

### C.1 MissionDefinition

```csharp
[CreateAssetMenu(menuName = "LAST SIGNAL/Mission")]
public class MissionDefinition : ScriptableObject
{
    [Header("Identity")]
    public string id;
    public string title;
    public int act;
    public string regionId;
    public int estimatedMinutes;

    [Header("Content")]
    public ObjectiveDefinition[] objectives;
    public MissionTrigger[] triggers;
    public string[] dependencies;
    public SavePointDefinition[] savePoints;
    public string[] requiredAssets;
    public string[] testCaseIds;
}
```

### C.2 ObjectiveDefinition

```csharp
[CreateAssetMenu(menuName = "LAST SIGNAL/Objective")]
public class ObjectiveDefinition : ScriptableObject
{
    public string id;
    public string text;
    public ObjectiveType type;   // Primary, Optional
    public string targetId;
    public string completionFlag;
    public bool optional;
}
```

### C.3 MissionTrigger

```csharp
[Serializable]
public class MissionTrigger
{
    public string id;
    public TriggerType type;     // Enter, Interact, Item, Flag, Timer, Dialogue, Combat
    public string targetId;
    public string eventName;
    public bool repeatable;
}
```

### C.4 DialogueGraph

```csharp
[CreateAssetMenu(menuName = "LAST SIGNAL/Dialogue")]
public class DialogueGraph : ScriptableObject
{
    public string id;
    public string startNodeId;
    public DialogueNode[] nodes;
}

[Serializable]
public class DialogueNode
{
    public string id;
    public NodeType type;        // Line, Choice, Branch, Event, End
    public string speaker;
    public string text;
    public string audioId;
    public string nextId;
    public DialogueChoice[] choices;
    public string condition;
    public string effect;
}
```

### C.5 ItemDefinition

```csharp
[CreateAssetMenu(menuName = "LAST SIGNAL/Item")]
public class ItemDefinition : ScriptableObject
{
    public string id;
    public string displayName;
    public ItemCategory category; // Resource, Tool, Evidence, Key, Component
    public float weight;
    public int maxStack;
    public Sprite icon;
    public bool droppable;
    public bool concealable;
}
```

### C.6 EnemyDefinition

```csharp
[CreateAssetMenu(menuName = "LAST SIGNAL/Enemy")]
public class EnemyDefinition : ScriptableObject
{
    public string id;
    public string displayName;
    public float health;
    public float speed;
    public float sightRange;
    public float hearingRange;
    public float damage;
    public float accuracy;
    public float morale;
    public LootEntry[] loot;
}
```

### C.7 FrameDefinition

```csharp
[CreateAssetMenu(menuName = "LAST SIGNAL/Frame")]
public class FrameDefinition : ScriptableObject
{
    public string id;
    public string displayName;
    public FrameField[] fields;
    public int totalSymbols;     // must be 64
    public int totalBits;        // must be 384
    public string demandFormula; // "110-10d" or "140-10d"
    public string requiredEvidence;
    public int minimumDisabledMasts;
    public bool requiresCounterweight;
}
```

### C.8 WeatherProfile

```csharp
[CreateAssetMenu(menuName = "LAST SIGNAL/Weather")]
public class WeatherProfile : ScriptableObject
{
    public string id;
    public float visibility;
    public float noiseMask;
    public float warmthDrain;
    public bool electronicsDead;
    public bool routesClosed;
    public AudioSnapshot snapshot;
}
```

### C.9 DifficultyProfile

```csharp
[CreateAssetMenu(menuName = "LAST SIGNAL/Difficulty")]
public class DifficultyProfile : ScriptableObject
{
    public string id;
    public float needsMultiplier;
    public float enemyDamageMultiplier;
    public float detectionMultiplier;
    public float resourceMultiplier;
}
```

### C.10 Validation rules

| Asset | Rule |
|---|---|
| Mission | Unique id, title, act, duration, objectives, tests |
| Objective | Unique id within mission, text, type |
| Dialogue | Start node exists, all next ids resolve |
| Item | Unique id, category, weight |
| Enemy | Unique id, positive health |
| Frame | 64 symbols, 384 bits, valid formula |
| Weather | Valid snapshot |
| Difficulty | Positive multipliers |

---

## Appendix D — Save schema

### D.1 Top level

```json
{
  "schemaVersion": 1,
  "gameVersion": "1.4.0",
  "build": "067",
  "savedAt": "2026-11-29T14:00:00Z",
  "playtimeSeconds": 18420,
  "meta": {},
  "player": {},
  "world": {},
  "story": {},
  "social": {},
  "signal": {}
}
```

### D.2 meta

| Field | Type | Notes |
|---|---|---|
| slot | int | 0–9 |
| difficulty | string | story, standard, hard, signalLoss |
| hudMode | string | minimal, standard, off |
| bindings | object | action to binding array |
| accessibility | object | settings |
| lastRegion | string | region id |

### D.3 player

| Field | Type | Notes |
|---|---|---|
| position | float[3] | world position |
| rotation | float[4] | quaternion |
| health | float | 0–100 |
| injuries | object[] | type, limb, severity |
| pain | float | 0–100 |
| needs | object | hydration, calories, warmth, rest |
| stamina | float | 0–100 |
| loadTier | string | light, loaded, heavy, overloaded |
| inventory | object[] | itemId, count, condition |
| belt | object[] | four slots |
| equipped | object | hands, back, body |
| pouchCondition | float | 0–100 |

### D.4 world

| Field | Type | Notes |
|---|---|---|
| region | string | current region |
| containers | object[] | id, searched |
| doors | object[] | id, state |
| routes | object[] | id, open |
| masts | object[] | id, live |
| weather | string | state |
| timeBand | string | dawn to night |
| fires | object[] | id, lit |

### D.5 story

| Field | Type | Notes |
|---|---|---|
| missionId | string | current mission |
| missionState | string | dormant to completed |
| objectives | object[] | id, complete |
| checkpoints | object[] | id, reached |
| flags | object[] | name, value |
| evidence | string[] | evidence ids |
| dialogueSeen | string[] | node ids |
| cinematicsSeen | string[] | cinematic ids |

### D.6 social

| Field | Type | Notes |
|---|---|---|
| trust | object | faction to 0–100 |
| allies | object[] | character, status |
| alert | int | 0–100 |
| killed | string[] | enemy ids |
| promises | object[] | id, kept |

### D.7 signal

| Field | Type | Notes |
|---|---|---|
| bankCharge | float | QU |
| componentDamage | object | A–D to 0–100 |
| custody | object | A–D to holder |
| frameSelected | string | frame id |
| counterweight | string | notOrdered, ordered, armed |
| coreCustody | string | tidewatch, noor, ostrander, psn |
| mode | string | hostile, terms, open |
| ending | string | clearSky, blackBox, openChannel, standingWatch |

### D.8 Migration

| From | To | Change |
|---|---|---|
| 1 | 2 | Add `pouchCondition` |
| 2 | 3 | Add `promises` |
| 3 | 4 | Add `coreCustody` |

### D.9 Rules

1. Every field has a default.
2. Missing sections are filled with defaults and logged.
3. Unknown fields are preserved, not discarded.
4. Migration is a pure function chain.
5. A save that fails migration falls back to the previous slot.

---

## Appendix E — Input map

### E.1 Keyboard and mouse

| Action | Primary | Secondary |
|---|---|---|
| Move | W A S D | Arrows |
| Look | Mouse | — |
| Sprint | Left Shift | — |
| Crouch | Left Ctrl | C |
| Jump or mantle | Space | — |
| Interact | E | — |
| Listen | Q | — |
| Tune left | Wheel down | Z |
| Tune right | Wheel up | X |
| Inventory | Tab | I |
| Map | M | — |
| Objectives | J | — |
| Quick 1–4 | 1 2 3 4 | — |
| Melee | Left Mouse | — |
| Aim | Right Mouse | — |
| Fire | Left Mouse | — |
| Reload | R | — |
| Pause | Esc | — |
| Skip | Space | — |

### E.2 Gamepad

| Action | Xbox | PlayStation |
|---|---|---|
| Move | Left stick | Left stick |
| Look | Right stick | Right stick |
| Sprint | L3 | L3 |
| Crouch | B | Circle |
| Jump | A | Cross |
| Interact | X | Square |
| Listen | LB | L1 |
| Tune | Right stick rotate | Right stick rotate |
| Inventory | Y | Triangle |
| Map | View | Touchpad |
| Objectives | Hold View | Hold Touchpad |
| Quick | D-pad | D-pad |
| Melee | RB | R1 |
| Aim | LT | L2 |
| Fire | RT | R2 |
| Reload | X hold | Square hold |
| Pause | Menu | Options |

### E.3 Rules

1. Every action is rebindable.
2. Two bindings per action.
3. Prompts swap on last input.
4. Sensitivity is separate for camera, aim and tuning.
5. Invert Y is per camera mode.

---

## Appendix F — Performance budget tables

### F.1 Frame

| Budget | 60 fps | 30 fps |
|---|---|---|
| CPU frame, concurrent | 8.0 ms | 12.0 ms |
| GPU frame, critical path | 12.0 ms | 30.0 ms |
| Present and sync overhead | 4.0 ms | 1.3 ms |
| Budgeted frame | 16.0 ms | 31.3 ms |
| Frame limit | 16.6 ms | 33.3 ms |
| Margin | 0.6 ms | 2.0 ms |

### F.2 Rendering

| Metric | Exterior | Interior |
|---|---|---|
| Draw calls | 1,800 | 1,200 |
| Triangles | 2.5 M | 1.8 M |
| Shadow casters | 250 | 150 |
| Real-time lights | 12 | 16 |
| Decals | 64 | 64 |
| Particles | 2,000 | 1,500 |
| Foliage | 25,000 | 2,000 |

### F.3 Memory

| Pool | Budget |
|---|---|
| VRAM | 6.5 GB |
| System RAM | 9.3 GB |
| Managed heap | 1.5 GB |
| Streaming cache | 1.0 GB |

### F.4 Load

| Operation | Target |
|---|---|
| Boot to menu | 20 s |
| Region transition | 1.5 s |
| Save | 0.5 s |
| Load | 2.0 s |

All values are targets, not measurements.

---

## Appendix G — Risk register

| # | Risk | Likelihood | Impact | Mitigation | Owner |
|---|---|---|---|---|---|
| R01 | Official assets not acquired | High | High | Manual path, fallback assets | Producer |
| R02 | Scope exceeds team | High | High | Slice protected, cut order | Producer |
| R03 | Frame console too complex | Medium | High | Physical UI, live totals, tutorial | Design |
| R04 | Performance below target | Medium | Medium | Budgets, tiers, profiling | Technical Art |
| R05 | Windows untested | Medium | High | Borrow hardware, cloud smoke | Producer |
| R06 | Narrative drift | Medium | High | §E matrix, dual sign-off | Narrative |
| R07 | Save corruption | Low | High | Versioned schema, migration tests | Engineering |
| R08 | Audio masks Listen | Medium | Medium | Snapshot mix, accessibility mode | Audio |
| R09 | Docs outrun build | Medium | High | Provenance labels, audit | Creative |
| R10 | Bridge licence breach | Low | High | Treat as attribution, credits | Producer |
| R11 | Voice recording slips | Medium | Medium | Temp VO, subtitles | Audio |
| R12 | Streaming hitch | Medium | Medium | Budgets, hysteresis | Technical Art |
| R13 | AI feels unfair | Medium | High | Readable states, no wall sight | Design |
| R14 | Mission soft-lock | Medium | High | Fallback routes, test matrix | QA |
| R15 | Ending unreachable | Low | High | Gate tests, fixtures | Design |
| R16 | Asset scale wrong | Medium | Medium | Import validator | Technical Art |
| R17 | Shader variant explosion | Medium | Medium | Stripping, measurement | Technical Art |
| R18 | Controller rebinding bug | Low | Medium | One action asset, tests | Engineering |
| R19 | Cinematic skip breaks state | Medium | High | Post-state restore tests | Engineering |
| R20 | Team member unavailable | Medium | High | Role merge, schedule extension | Producer |

### G.1 Review cadence

Risks are reviewed at every milestone and whenever a dependency changes. A risk without an owner is removed from the register or assigned one.

---

## Appendix H — Glossary

| Term | Meaning |
|---|---|
| Array | The seven-mast communication system and the Tower that drives it |
| Bank | The 130 QU energy store: 10 QU buffer plus six 20 QU cells |
| Burst | The 0.4 s transmission of one 64-symbol frame |
| Cell | One 20 QU storage unit; six exist |
| Component | One of four Relay Chain parts A–D |
| Counterweight | The mechanism that seals the Throat |
| Custody | Who holds a component or the Ledger Core |
| D12 | The twelve-minute quiet window between M28 and M29 |
| Demand | The energy a frame requires, 110 − 10d or 140 − 10d |
| d | Number of disabled masts, 0–7 |
| Disclosure | The frame that carries a claim digest and a 56-bit signature |
| Envelope | The bank's 130 QU delivery capacity |
| FEC | Forward error correction; 18/36, 22/88, 14/56 |
| Frame | One 64-symbol, 384-bit transmission unit |
| Handover | The disclosure frame with an evidence tag and authority block |
| Hard Pulse | The 40 s electronic silence that recurs four times a day |
| Ledger Core | The Meridian record of wrecks, windows and payments |
| Listen | The verb that rebalances the mix toward signal |
| Open Mode | The lawful handover that requires the Counterweight |
| Oversight | The supervision block in the Standing Watch frame |
| PSN | Postal Signals Network, the fictional rescue authority |
| QU | Quanta Unit, a fictional unit of energy only |
| Quiet Limit | The frame's demand on the island, expressed in QU |
| Quiet window | A scheduled period when the Hard Pulse is absent |
| Relay Chain | The four components that restore the Array |
| Sealed | The island state produced by the Counterweight |
| Signature | A 28-bit or 56-bit identifier, not cryptographic proof |
| Tag | A 32-bit evidence index, not a seal |
| Terms | The supervised mode that leads to Standing Watch |
| Throat | The resonant karst shaft under the Tower |
| Tier | Safe, Strain, Fracture or Sealed |
| Tidewatch | Rowan's wrist device: map, scan, log, signal |
| Vessa | The island |

---

*End of Part 2 appendices*
