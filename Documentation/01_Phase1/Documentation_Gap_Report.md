# LAST SIGNAL — DOCUMENTATION GAP REPORT

**Project:** LAST SIGNAL
**Team:** NEXUS FORGE
**Studio brand:** RK VANTAGE GAMES
**Document:** Documentation Gap Report
**Version:** 1.0
**Status:** Phase 1 deliverable
**Prepared:** 29 November 2026

---

## 1. Summary

The project has a usable narrative skeleton but not a complete source archive. The single narrative source is a self-declared reconstruction. It supplies names, regions, components, power rules, frame parameters and endings, but it does not supply scene-level story, dialogue, character arcs, production design, technical architecture or verification of any external dependency.

This report lists every gap found, separates gaps that documentation can close from gaps that require a human decision or an outside party, and records what was done about each. Nothing in this report is invented evidence.

**Headline findings**

| Finding | Severity | Status |
|---|---|---|
| No original v3.3–v3.6.2 file exists on the machine | CRITICAL for provenance | Open — only the owner can supply originals |
| The only narrative source is a reconstruction | HIGH | Mitigated: every new passage is labelled |
| GAMORA content, licensing and submission rules are absent | HIGH | Open — external verification required |
| No playtest, timing or performance data exists | HIGH | Open — cannot be closed by writing |
| Fab asset access and licence are unverified | HIGH | Open — external verification required |
| Mission-level detail was absent | MEDIUM | Closed by Part 1 §H |
| Frame field layouts were absent | MEDIUM | Closed by reconstructed layouts |
| M26 diagnostic energy source was contradictory | HIGH | Closed by decision 8 and a reconstructed rule |
| Supporting character arcs were absent | MEDIUM | Closed by Part 1 §D |
| Production architecture, testing and schedule were absent | HIGH | Closed by Part 2 |

---

## 2. Gap Classification

| Class | Meaning | Who can close it |
|---|---|---|
| **D** | Documentation gap — can be closed by writing, using existing canon | Documentation lead |
| **H** | Human decision gap — requires the project owner to choose | Project owner |
| **X** | External verification gap — requires an outside party or a real test | Producer / tech lead |
| **E** | Evidence gap — the artifact simply does not exist and cannot be reconstructed truthfully | Project owner |

---

## 3. Detailed Gap Register

### G-01 — Original v3.3, v3.4, v3.5 and v3.6.2 sources are absent

| Field | Value |
|---|---|
| Class | E |
| Severity | CRITICAL |
| Evidence | Full-disk filename search returned no matching files. Only `LAST_SIGNAL_Complete_Story_Bible_Reconstructed.pdf` exists. |
| Impact | No passage can be certified as verbatim recovered text. Version comparison is impossible. The project cannot prove provenance to a judge or collaborator. |
| What was done | The Source Recovery Register records the absence, rates all "recovered" claims as single-source, and preserves the reconstruction's own labels. |
| Remaining action | Owner to supply originals if they exist. If they do not, accept reconstruction status permanently and stop describing the bible as recovered. |
| Blocking? | No for production. Yes for any claim of archival accuracy. |

### G-02 — No scene-level mission content

| Field | Value |
|---|---|
| Class | D |
| Severity | HIGH |
| Evidence | S-01 §I gives each mission four to six lines: location, story, gameplay, discovery, outcome. |
| Impact | Cannot build missions, estimate asset needs, or write dialogue from the source. |
| What was done | Part 1 §H supplies an eighteen-field entry for all thirty missions plus D12. |
| Remaining action | Owner review of new mission content; then full script. |
| Blocking? | No. |

### G-03 — No dialogue or character voice

| Field | Value |
|---|---|
| Class | D |
| Severity | HIGH |
| Evidence | S-01 contains no dialogue lines except three quoted fragments: "The Window obeys one key", "Only one exists", "Don't shout, Rowan". |
| Impact | Voice casting, cinematic timing and localisation cannot start. |
| What was done | Part 1 §L defines voice, register, sample scenes and dialogue-system rules. |
| Remaining action | Commission a full script (approximately 8,000–12,000 words for the vertical slice). |
| Blocking? | No for prototype; yes for final audio. |

### G-04 — Supporting characters have no arcs

| Field | Value |
|---|---|
| Class | D |
| Severity | MEDIUM |
| Evidence | S-01 §D gives one to three sentences per character. |
| Impact | Characters risk becoming quest-givers rather than people. |
| What was done | Part 1 §D gives biography, motivation, secret, relationships, arc, behaviour, voice and outcome for fourteen characters. |
| Remaining action | Owner approval of new supporting cast (Vask, Tal, Pike, Rusk). |
| Blocking? | No. |

### G-05 — Island geography has no map or distances

| Field | Value |
|---|---|
| Class | D |
| Severity | MEDIUM |
| Evidence | S-01 lists ten regions and key locations but gives no topology, scale or travel times. |
| Impact | Mission travel continuity and level streaming cannot be planned. |
| What was done | Part 1 §C and §F define relative topology, routes, travel modes and a schematic map; Part 2 §F defines world layout and streaming. |
| Remaining action | Produce a measured world map in-engine once terrain blocking begins. |
| Blocking? | No. |

### G-06 — M26 diagnostic energy source was undefined and contradictory

| Field | Value |
|---|---|
| Class | H/D |
| Severity | HIGH |
| Evidence | S-01 §M says "conditioning only, charger OFF". Decision 8 assigns a 13 QU diagnostic budget while insisting the bank remains at 0 QU. A 13 QU draw from a 0 QU bank is impossible. |
| Impact | A technically literate player or judge can break the logic. |
| What was done | `[RECONSTRUCTED RULE]` The 13 QU is drawn from the Dam service feed through an isolated diagnostic loop and dissipated in a dummy load. The bank cells remain isolated and at 0 QU. The bulk charger is physically locked out. |
| Remaining action | Owner approval of the rule; implementation validation in the M26 test case. |
| Blocking? | No. |

### G-07 — Frame field layouts were absent

| Field | Value |
|---|---|
| Class | D |
| Severity | MEDIUM |
| Evidence | S-01 fixes 64 symbols, 160 baud, 0.4 s, modulation order, signature width and FEC symbol counts, but not the field-by-field allocation. |
| Impact | The radio interface cannot display a frame; the bit accounting cannot be checked. |
| What was done | Part 1 §J.15 defines four complete 64-symbol layouts that satisfy every recovered total, labelled `[RECONSTRUCTED RULE]`. |
| Remaining action | Owner approval; keep the recovered totals unchanged. |
| Blocking? | No. |

### G-08 — Physical outcome tiers were named but undefined

| Field | Value |
|---|---|
| Class | H |
| Severity | HIGH |
| Evidence | S-01 §N names Safe, Strain, Fracture and Sealed and states that their consequences "must be shown in the story and gameplay before final approval". |
| Impact | The ending payload is unclear; the player cannot make an informed choice. |
| What was done | Part 1 §K defines narrative, environmental, gameplay and epilogue consequences for each tier. |
| Remaining action | Owner approval. This is a genuine creative decision, not a documentation fix. |
| Blocking? | No for documentation; yes for final ending production. |

### G-09 — GAMORA content and violence rules are absent

| Field | Value |
|---|---|
| Class | X |
| Severity | HIGH |
| Evidence | Neither GAMORA PDF contains age rating, horror, violence, gore or content-restriction rules. |
| Impact | The game could be disqualified or asked to change content late. |
| What was done | Part 1 §M and the GAMORA Compliance Checklist state the gap and define a conservative content posture: atmospheric tension, no graphic gore, no torture, no harm to minors. |
| Remaining action | Obtain the official rules in writing. |
| Blocking? | Potentially, for final content lock. |

### G-10 — Fab asset access and licensing are unverified

| Field | Value |
|---|---|
| Class | X |
| Severity | HIGH |
| Evidence | Four Fab URLs are supplied. No file, receipt, licence or download record exists on the machine. |
| Impact | The competition requires meaningful use of organizer assets. If an asset is paid, incompatible or unavailable, the submission is at risk. |
| What was done | Part 2 §H defines intended use, technical risk and fallbacks for each asset. No ownership or licence is claimed. |
| Remaining action | Open each listing, record price and licence, download legally, keep proof. |
| Blocking? | Yes, for final asset lock. |

### G-11 — No playtest or timing data

| Field | Value |
|---|---|
| Class | X |
| Severity | HIGH |
| Evidence | No build, no capture, no notes. |
| Impact | The 486-minute baseline and 45–60 minute slice are estimates. |
| What was done | All durations are labelled "estimated, unverified". Part 2 §O defines the playtest protocol. |
| Remaining action | Time real playthroughs. |
| Blocking? | No for documentation; yes for any public duration claim. |

### G-12 — No performance data

| Field | Value |
|---|---|
| Class | X |
| Severity | HIGH |
| Evidence | No Unity project exists. |
| Impact | MacBook Pro 2019 and Windows performance are unknown. |
| What was done | Part 2 §N defines budgets, quality tiers and a profiling method without promising frame rates. |
| Remaining action | Build and profile. |
| Blocking? | No. |

### G-13 — No production architecture

| Field | Value |
|---|---|
| Class | D |
| Severity | HIGH |
| Evidence | S-01 has four paragraphs of production notes; S-02 has principles only. |
| Impact | Engineering could diverge, causing rework. |
| What was done | Part 2 §L defines folder structure, scenes, prefabs, script layers, data-driven missions, dialogue, interaction, inventory, save/load, AI, audio, UI, Addressables, Input System and build configuration. |
| Remaining action | Technical review before implementation. |
| Blocking? | No. |

### G-14 — No testing plan or acceptance criteria

| Field | Value |
|---|---|
| Class | D |
| Severity | HIGH |
| Evidence | S-01 §Q lists validation gaps but no tests. |
| Impact | Branching and custody bugs would be found late. |
| What was done | Part 2 §O and the Testing Checklist define test classes, IDs and acceptance criteria; Part 2 §E gives per-mission test cases. |
| Remaining action | Execute once a build exists. |
| Blocking? | No. |

### G-15 — No schedule, team roles or capacity

| Field | Value |
|---|---|
| Class | H |
| Severity | HIGH |
| Evidence | S-02 says scope will be adjusted after team capacity is known. No names, roles, hours or dates exist. |
| Impact | The plan cannot be resourced. |
| What was done | Part 2 §A and §Q define a role model, milestone sequence, dependencies and fallbacks in relative weeks. |
| Remaining action | Owner to assign real people and dates. |
| Blocking? | No for documentation; yes for delivery planning. |

### G-16 — No art bible or visual references

| Field | Value |
|---|---|
| Class | D |
| Severity | MEDIUM |
| Evidence | Only broad direction: realistic, performance-balanced, tropical island, abandoned research infrastructure. |
| Impact | Asset drift and inconsistent lighting. |
| What was done | Part 1 §F and Part 2 §F–§G define palette, materials, silhouettes, lighting states and asset budgets. |
| Remaining action | Produce a visual reference board and colour script. |
| Blocking? | No. |

### G-17 — Genre and visual-direction inconsistencies

| Field | Value |
|---|---|
| Class | D |
| Severity | LOW |
| Evidence | "Open-World Survival Adventure" vs "single-player survival adventure"; "ultra-realistic" vs "realistic, performance-balanced". |
| Impact | Marketing and design drift. |
| What was done | Canon set to single-player survival adventure; realistic and performance-balanced with selective high detail. |
| Remaining action | None. |
| Blocking? | No. |

### G-18 — M30 duration conflict

| Field | Value |
|---|---|
| Class | D |
| Severity | LOW |
| Evidence | Planning language implied 40 minutes; Parts A+B+C total 45. |
| Impact | Schedule and pacing tables disagree. |
| What was done | M30 fixed at 45 minutes; campaign baseline kept at 486 minutes by adjusting earlier estimates. |
| Remaining action | Validate in playtest. |
| Blocking? | No. |

### G-19 — Terms and Standing Watch gating ambiguity

| Field | Value |
|---|---|
| Class | H |
| Severity | HIGH |
| Evidence | Terms requires a Safe or Sealed forecast; Sealed requires an armed Counterweight; Part A was described as optional. |
| Impact | Standing Watch could be unreachable at low mast counts. |
| What was done | Decision 10 applied: below five masts, Part A and an armed Counterweight are mandatory for a Terms qualification. |
| Remaining action | None; decision is binding. |
| Blocking? | No. |

### G-20 — Ledger Core and Operator Key custody after rescue

| Field | Value |
|---|---|
| Class | H |
| Severity | HIGH |
| Evidence | S-01 left post-rescue custody open and flagged it as a validation gap. |
| Impact | Ending evidence chain could contradict itself. |
| What was done | Decision 9 applied: Core stays at Lumen; Noor gives PSN a secure digital copy; Key and Handover Record surrendered per branch rules. |
| Remaining action | None. |
| Blocking? | No. |

### G-21 — No accessibility target

| Field | Value |
|---|---|
| Class | H |
| Severity | MEDIUM |
| Evidence | No accessibility requirement in any source. |
| Impact | Avoidable exclusion and late rework. |
| What was done | Part 2 §I defines a baseline: remapping, subtitles with speaker IDs, scalable UI, colour-independent cues, hold/toggle options, motion reduction, camera shake control, difficulty assists. |
| Remaining action | Owner to confirm scope. |
| Blocking? | No. |

### G-22 — No localisation plan

| Field | Value |
|---|---|
| Class | D |
| Severity | LOW |
| Evidence | English only in all sources. |
| Impact | Text expansion could break UI. |
| What was done | Part 2 §I and §L define string tables, speaker tags and a 30% expansion allowance. |
| Remaining action | None for the competition build. |
| Blocking? | No. |

### G-23 — Amended GAMORA brief omits the core requirements page

| Field | Value |
|---|---|
| Class | X |
| Severity | HIGH |
| Evidence | S-04 page 4 contains seven minimum requirements; S-05 has five pages and no such page. |
| Impact | Compliance ambiguity. |
| What was done | All seven treated as binding; omission recorded. |
| Remaining action | Written confirmation from organizers. |
| Blocking? | No, if the conservative reading is followed. |

### G-24 — No credits, attribution or third-party notice list

| Field | Value |
|---|---|
| Class | D |
| Severity | MEDIUM |
| Evidence | None exists. |
| Impact | Submission and legal risk if assets are used without attribution. |
| What was done | Part 2 §P defines a credits and notices deliverable. |
| Remaining action | Compile after asset lock. |
| Blocking? | Yes, for submission. |

### G-25 — No save/checkpoint design

| Field | Value |
|---|---|
| Class | D |
| Severity | MEDIUM |
| Evidence | S-01 only says "save checkpoints". |
| Impact | Long missions could lose progress unfairly. |
| What was done | Part 2 §B.10 and §L.7 define save schema, checkpoint rules and branch-safe state. |
| Remaining action | Implement and test. |
| Blocking? | No. |

---

## 4. Gaps That Documentation Cannot Close

These are stated plainly so that no later report implies they were solved.

1. **The original drafts may never be recoverable.** If the owner does not hold them, the project's provenance is permanently "reconstruction plus approved decisions".
2. **No amount of writing proves the game is fun.** Only playtesting does.
3. **No amount of writing proves performance.** Only profiling does.
4. **No amount of writing proves licence compliance.** Only the licence text and a receipt do.
5. **No amount of writing proves GAMORA content compliance.** Only the organizer's rules do.
6. **The 486-minute and 18.2-hour figures are planning fictions until measured.** They are useful for scheduling and must never be presented as facts.

---

## 5. Gap Closure Summary

| Class | Count | Closed by this documentation | Still open |
|---|---|---|---|
| D — Documentation | 12 | 12 | 0 |
| H — Human decision | 6 | 4 (decisions 2, 6, 9, 10) | 2 (outcome tiers, accessibility scope) |
| X — External verification | 6 | 0 | 6 |
| E — Evidence | 1 | 0 | 1 |

**Interpretation:** the documentation set can be made complete and internally consistent. It cannot be made externally verified. Any final report must say so.

---

## 6. Recommended Owner Decisions

| # | Decision needed | Options | Recommendation |
|---|---|---|---|
| 1 | Approve Safe/Strain/Fracture/Sealed consequences | Accept Part 1 §K as written, or revise | Accept, then playtest |
| 2 | Approve supporting cast additions | Accept Vask, Tal, Pike, Rusk, or cut | Accept; they carry faction and evidence scenes |
| 3 | Confirm accessibility scope | Baseline set in Part 2 §I, or reduced | Baseline |
| 4 | Confirm competition slice content | M1–M3 + condensed M6, or M1–M2 + M6 + M9 | M1–M3 + M6; it shows survival, story and the relay objective |
| 5 | Confirm whether v3.3 originals exist | Yes / no | Answer in writing for the record |

---

*End of Documentation Gap Report v1.0*
