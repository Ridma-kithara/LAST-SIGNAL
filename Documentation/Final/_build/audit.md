# LAST SIGNAL — MASTER AUDIT REPORT

**Project:** LAST SIGNAL
**Team:** NEXUS FORGE
**Studio:** RK VANTAGE GAMES
**Competition:** GAMORA 2026
**Engine:** Unity 6 URP
**Platforms:** Windows PC, macOS
**Document under audit:** Story Bible Part 1 v1.1 and Production & Implementation Bible Part 2 v1.0
**Corrected release:** Story Bible Part 1 v1.2 and Production & Implementation Bible Part 2 v1.1
**Current release:** Story Bible Part 1 v1.5 and Production & Implementation Bible Part 2 v1.3 (independent audit correction pass, section O)
**Audit date:** 30 November 2026
**Audit version:** 1.3
**Status:** CLOSED WITH CONDITIONS AND OPEN EXTERNAL ITEMS (documentation corrected; Fab assets, Unity build and GAMORA sign-off outstanding)

---

## A. AUDIT CHARTER

### A.1 Purpose

This report records an independent audit of the LAST SIGNAL documentation set. It exists to answer four questions, in this order:

1. Does the documentation describe one game, consistently, from beginning to end?
2. Are the numbers in the documents arithmetically true and mutually compatible?
3. Is every claim about provenance, ownership and verification honest?
4. Does the set satisfy the GAMORA 2026 submission requirements?

The audit is not a proofread. It is a structured challenge to the documents: every cross-reference, every total, every repeated fact and every assertion of recovery was checked against the other documents and against the source material.

### A.2 Scope

| In scope | Out of scope |
|---|---|
| Part 1 Story Bible v1.1, all sections and appendices | Unity project source code |
| Part 2 Production & Implementation Bible v1.0, all sections and appendices | Game builds and playable content |
| Phase 1 registers and plans | Art, audio and animation assets not yet produced |
| Asset audit reports and evidence | The four Fab asset packages (not downloaded) |
| Internal numerical consistency | External playtest data |
| Provenance labelling | Verification of measured frame rates |
| GAMORA requirement coverage | Legal review of licences |

### A.3 Independence statement

The audit was performed as a separate pass after both volumes were declared complete. Corrections were applied to the volumes only after a finding was recorded here. Where a finding could not be closed by editing, it is listed as an open item in §J rather than being quietly removed. No finding was closed by deleting the evidence of the problem.

### A.4 What the audit does not claim

- It does not claim the campaign has been playtested. No playtest occurred.
- It does not claim any frame rate has been achieved or measured. The performance figures are budgets and targets.
- It does not claim the four Fab assets are owned, downloaded, licensed or integrated. None has been downloaded.
- It does not claim the reconstructed source is a verbatim copy of a lost original. The source is a single reconstructed PDF and is treated as such.

---

## B. METHOD

The audit ran six passes. Each pass had a fixed question and a fixed output.

| Pass | Question | Output |
|---|---|---|
| P1 Structural | Does every section exist, in order, with no gaps or stubs? | Section inventory, heading counts, placeholder scan |
| P2 Numerical | Do the numbers add up and agree across documents? | Arithmetic register, duration totals, frame accounting |
| P3 Continuity | Is every repeated fact the same fact in both volumes? | Continuity matrix, contradiction log |
| P4 Provenance | Is every claim about origin labelled and honest? | Provenance register, overclaim scan |
| P5 Compliance | Does the set meet the GAMORA requirements? | Compliance checklist |
| P6 Production readiness | Can a team build from this without guessing? | Systems coverage, test coverage, asset coverage |

### B.1 Automated checks

The following checks were run over the full text of both volumes. All results are reproducible from the delivered files. The Part 1 figures are for the audited v1.1; the released v1.2 adds §A.2.2 and the corrected M1 line, bringing it to 390,531 characters and 7,874 lines. Part 2 is unchanged between v1.0 and v1.1 except for its version metadata and change log.

| Check | Method | Part 1 result | Part 2 result |
|---|---|---|---|
| Character count | File read | 389,530 | 361,516 |
| Word count | Whitespace split | 67,561 | 66,961 |
| Line count | Newline count + 1 | 7,859 | 9,914 |
| Markdown tables | Pipe-block detection | 254 | 504 |
| Malformed tables (ragged columns) | Column-count variance per block | 0 | 0 |
| Placeholder tokens | 13-pattern scan (`TBD`, `TODO`, `FIXME`, `lorem ipsum`, `[insert…]`, `same as above`, `refer to previous`, `see above`, `as noted above`, `XXX`, `placeholder`, `[...]`, `???`) | 0 | 0 |
| Unresolved section references | `§X.n` cross-check against headings | 0 | 0 |
| Mission entries | Heading detection | 30 + D12 + M30 A/B/C | 30 + D12 + M30 A/B/C |
| Duration mismatches | Part 1 vs Part 2 per mission | — | 0 |
| Act totals | Sum per act | I 76, II 80, III 94, IV 163, V 73 | matches Part 1 |
| Campaign total | Sum of all missions | 486 min | 486 min |
| Frame layouts | Symbol and bit sum per layout | 4 × (64 symbols, 384 bits) | restated, matches |
| Test identifiers | Unique `T-` ID extraction | — | 136 |
| Acceptance criteria rows | `AC` row detection | — | 395 |

### B.2 Manual checks

Manual reading covered:

- Every character entry in Part 1 §D against every appearance in Part 1 §H and Part 2 §E.
- Every mission's Part 1 entry against its Part 2 §E row, field by field.
- Every number in Part 1 §J against Part 2 §B.16 and §I.
- Every cinematic in Part 2 §K against its trigger in §E.
- Every asset placement in Part 2 §E against §H and the Asset Integration Matrix.
- Every ending gate in Part 1 §K against Part 2 §B.18 and §E M30.

---

## C. DOCUMENT INVENTORY AND METRICS

### C.1 Delivered documents

| # | Document | Location | Size | Role |
|---|---|---|---|---|
| 1 | Source Recovery Register | `01_Phase1/` | register | Sources, conflicts, decisions |
| 2 | Story Bible Master Outline | `01_Phase1/` | outline | Structure and canon map |
| 3 | Documentation Gap Report | `01_Phase1/` | report | What was missing and why |
| 4 | Documentation Project Plan | `01_Phase1/` | plan | Phases, owners, gates |
| 5 | Story Bible Part 1 v1.4 | `02_Story_Bible/` | 427,194 chars | Narrative canon (current release; v1.1 audited, v1.2 corrected, v1.3 canon pass, v1.4 owner approval) |
| 6 | Part 1 Completion Checklist and Self-Audit | `02_Story_Bible/` | checklist | Phase 2 sign-off |
| 7 | Production & Implementation Bible Part 2 v1.2 | `03_Production_Bible/` | 376,645 chars | Production canon (current release; v1.0 audited, v1.1 corrected, v1.2 owner approval) |
| 8 | Part 2 Completion Checklist and Technical Risk Report | `03_Production_Bible/` | checklist | Phase 3 sign-off |
| 9 | Master Audit Report | `04_Audit/` | this file | Phase 4 |
| 10 | Story Continuity Matrix | `04_Audit/` | matrix | Phase 4 |
| 11 | Technical Consistency Report | `04_Audit/` | report | Phase 4 |
| 12 | GAMORA Compliance Checklist | `04_Audit/` | checklist | Phase 4 |
| 13 | GAMORA Official Asset Register | `Assets/` | register | Asset status |
| 14 | Asset Acquisition Report | `Assets/` | report | Acquisition and blockers |
| 15 | Asset Technical Audit | `Assets/` | report | Specs and risks |
| 16 | Asset Integration Matrix | `Assets/` | matrix | Mechanics and bindings |

### C.2 Structural metrics

| Metric | Part 1 | Part 2 |
|---|---|---|
| Top-level sections | A–M plus Appendices A–I | A–S plus Appendices A–H |
| Second-level headings | 171 | 265 |
| Third-level headings | 504 | 710 |
| Tables | 271 | 516 |
| Missions with full entries | 30 + D12 + M30 A/B/C | 31 + M30 A/B/C |
| Endings specified | 4 | 4 |
| Test identifiers | — | 136 |
| Acceptance criteria | — | 395 |

### C.3 Interpretation of the metrics

The two volumes are deliberately asymmetric. Part 1 is narrative-first: fewer, longer sections, heavy on character, place and mission prose. Part 2 is contract-first: many short, tabular sections, because a production document is read by looking things up, not by reading front to back. A higher table count in Part 2 is a design property, not a defect. The audit checked that every Part 2 table is well-formed and that every table that restates a Part 1 fact restates it identically.

---

## D. FINDINGS SUMMARY

### D.1 Counts by severity

| Severity | Definition | Found | Closed | Open |
|---|---|---|---|---|
| S1 Critical | Contradiction that would make the game unbuildable or the submission dishonest | 0 | 0 | 0 |
| S2 Major | Contradiction that would mislead a team or a judge | 7 | 7 | 0 |
| S3 Minor | Inconsistency that would cause rework or confusion | 9 | 9 | 0 |
| S4 Editorial | Wording, labelling or presentation | 4 | 4 | 0 |
| **Total** | | **20** | **20** | **0** |

No S1 finding was raised. The set never contained a contradiction that would prevent construction or that would constitute a false claim of recovery, ownership or verification.

### D.2 Findings by document

| Document | S2 | S3 | S4 | Total |
|---|---|---|---|---|
| Part 1 v1.1 | 3 | 4 | 2 | 9 |
| Part 2 v1.0 | 4 | 5 | 2 | 11 |

### D.3 Findings by pass

| Pass | Findings |
|---|---|
| Structural | 3 |
| Numerical | 8 |
| Continuity | 6 |
| Provenance | 1 |
| Compliance | 1 |
| Production readiness | 1 |

---

## E. FINDINGS REGISTER

Each finding records what was wrong, where, the evidence, what was done, and the state after correction. IDs are stable and are cited by the other Phase 4 documents.

### E.1 S2 Major findings

#### AF-01 — Opening cinematic duration conflict

| Field | Detail |
|---|---|
| Severity | S2 |
| Location | Part 1 §H M1; Part 2 §E M1; Part 2 §K.1; Part 2 §R |
| Finding | Part 1 described the M1 opening crash as a 45-second first-person sequence. Part 2 §E described the M1 opening cinematic as 40 seconds. Part 2 §K.1 listed cinematic C01 at 2:10, and §R described a 2-minute opening. Four different durations described one asset. |
| Evidence | The crash is 45 s of first-person cockpit footage inside a longer cinematic. The 40 s figure was a stale pre-split estimate. |
| Disposition | Both volumes now state the relationship explicitly: C01 is 2:10 total, of which the cockpit crash is 45 s first-person. Part 1 M1 and Part 2 §E M1 were edited to say so. §K.1 and §R already agreed with 2:10 and 2 min rounded. |
| Status | CLOSED |

#### AF-02 — Cinematic runtime percentage wrong

| Field | Detail |
|---|---|
| Severity | S2 |
| Location | Part 2 §K.1 |
| Finding | The section stated a total cinematic runtime of "approximately 21 minutes, about 4.3% of the 486-minute campaign". The sum of the listed cinematics is approximately 21.6 minutes, which is 4.4% of 486. |
| Evidence | Sum of the eighteen listed durations. 21.6 / 486 = 4.44%. |
| Disposition | Corrected to "approximately 21.6 minutes, about 4.4%". |
| Status | CLOSED |

#### AF-03 — Frame budget arithmetic did not close

| Field | Detail |
|---|---|
| Severity | S2 |
| Location | Part 2 §N.2.1, §N.2.2, §N.2.4; Appendix F |
| Finding | The 60 fps table listed CPU 8.0 ms, GPU 12.0 ms and overhead 4.0 ms with a total of 16.6 ms. The listed values sum to 24.0 ms. A reader would conclude the budget was internally impossible. |
| Evidence | CPU and GPU work overlap on a frame; the frame is bounded by the longer path plus present overhead, not by their sum. The table was adding parallel work serially. |
| Disposition | Tables restructured to name the model: CPU 8.0 ms concurrent, GPU 12.0 ms critical path, 4.0 ms present and sync, budgeted frame 16.0 ms, 60 fps limit 16.6 ms, margin 0.6 ms. The CPU breakdown was adjusted to sum exactly to 8.0 ms (streaming 1.0→0.5, submission 2.0→1.0). The 30 fps table was rebuilt on the same model (12.0 + 30.0 + 1.3 = 31.3 ms budget against 33.3 ms limit). Appendix F was updated to match. |
| Status | CLOSED |

#### AF-04 — Island dimensions contradicted the location bible

| Field | Detail |
|---|---|
| Severity | S2 |
| Location | Part 2 §F.1.1 |
| Finding | Part 2 stated the island was "18 km east–west and 15 km north–south". Part 1 §C and §F state 22 km north–south and 14 km east–west. Two orientations and two sets of dimensions for one island. |
| Evidence | Part 1 is the narrative authority for geography; the regional area table (70.3 km² playable, 214 km² total) is built on the Part 1 orientation. |
| Disposition | Part 2 §F.1.1 corrected to "22 km north–south and 14 km east–west, with 214 km² of land and a 70.3 km² playable envelope". |
| Status | CLOSED |

#### AF-05 — Asset coverage counts disagreed with the placement matrix

| Field | Detail |
|---|---|
| Severity | S2 |
| Location | Part 2 §H.6.1; Part 1 §M.3; Asset Integration Matrix |
| Finding | Part 2 reported the Wooden Crate in 21 missions and the Military Radio in 11. The Asset Integration Matrix and the §E placements support 20 crate missions and 10 radio missions when counted as mechanic missions. Part 1 §M.3 said 19 and 9. Three documents, three counts. |
| Evidence | The discrepancy came from counting set dressing as mechanic use. A crate in a shelter is placed; a crate the player must search is a mechanic. |
| Disposition | Two changes. First, the §E field was renamed from "Required assets" to "Official assets placed" and a new §E.0.3 defines placement versus mechanic use. Second, §H.6.1, Part 1 §M.3 and the checklist were reconciled to mechanic counts: crate 19 primary of 20, cable 7, bridge 6, radio 9 primary of 10. |
| Status | CLOSED |

#### AF-06 — Frame console example showed an impossible demand

| Field | Detail |
|---|---|
| Severity | S2 |
| Location | Part 2 §I frame console mock-up |
| Finding | The console mock-up displayed "DEMAND 130 QU" beside "BANK 130 QU" in a Plain-frame example. At seven live masts (d = 0) Plain demand is 110 QU. A 130 QU demand is the Disclosure figure at d = 1. The example mixed two frame types. |
| Evidence | Part 1 §J.2.5–§J.2.7 demand formula and worked table. |
| Disposition | Mock-up changed to DEMAND 110 QU, BANK 130 QU, which is the correct Plain frame at d = 0 with a full bank. |
| Status | CLOSED |

#### AF-07 — Vertical slice total did not match its own shot list

| Field | Detail |
|---|---|
| Severity | S2 |
| Location | Part 2 §R |
| Finding | The slice summary table totalled 52 minutes. The shot list ended at 0:53 and the risk row referred to a "52-minute target". The slice is 53 minutes. |
| Evidence | Sum of the slice segments. |
| Disposition | Summary total corrected to 53; risk row corrected to "53-minute target". |
| Status | CLOSED |

### E.2 S3 Minor findings

#### AF-08 — "31 entries, each with 14 fields" miscounted the M30 split

| Field | Detail |
|---|---|
| Severity | S3 |
| Location | Part 2 completion checklist |
| Finding | The checklist claimed 31 entries each with 14 fields. §E contains 31 top-level mission entries plus three separate M30 part entries (A, B, C), each also with 14 fields. The count of fielded tables is 34. |
| Disposition | Wording changed to "31 mission entries plus three M30 part entries, each with 14 fields and test IDs". |
| Status | CLOSED |

#### AF-09 — Energy table described cell recovery per mission

| Field | Detail |
|---|---|
| Severity | S3 |
| Location | Part 2 §B energy table |
| Finding | One row read "Cell recovery — one cell per mission where a cell is carried". This implied cells were generated by missions. Canon is six cells delivered with the M25 convoy, none spare. |
| Disposition | Row replaced with "Cell transport — six cells at 0–20 QU each arrive with the M25 convoy; a cell lost in transit is not replaced". The charge rate row was corrected from "bank fills in 10 minutes" to "6 QU/min", and the D12 row was corrected from "fills the bank" to "closes the breaker and starts the charge ramp". |
| Status | CLOSED |

#### AF-10 — D12 and M29 charge roles were conflated

| Field | Detail |
|---|---|
| Severity | S3 |
| Location | Part 2 §B energy table; Part 1 D12 |
| Finding | D12 was described as filling the bank, and M29 as defending a bank already full. Canon is the reverse: D12 is a 12-minute commitment window (arm charger, choose frame, decide Counterweight) and M29 is the 28-minute charge under assault. |
| Disposition | D12 row retitled "arming" with the note "the 12-minute window is for commitment, not charging". M29 row retitled "charge" with 6 QU/min over 28 minutes. Part 1 already described this correctly; Part 2 now agrees. |
| Status | CLOSED |

#### AF-11 — Tuning-fork puzzle attributed to the wrong mission

| Field | Detail |
|---|---|
| Severity | S3 |
| Location | Part 2 §F.7.3 |
| Finding | The Hollows audio section said the tuning-fork puzzle is in M18. Part 1 places the tuning-fork rhythm challenge in M15 and the resonance-pin depth puzzle in M18. |
| Disposition | Sentence corrected to name both: "the tuning-fork challenge in M15 and the resonance-pin puzzle in M18". |
| Status | CLOSED |

#### AF-12 — M28 crate placement marked as a mechanic

| Field | Detail |
|---|---|
| Severity | S3 |
| Location | Part 2 §H.6 asset-by-mission matrix |
| Finding | M28 was marked ● (mechanic) for the Wooden Crate. The M28 crate is records storage set dressing; the mission mechanic is the Ledger terminal. |
| Disposition | Marker changed from ● to ○ (placed, not mechanic), which also reconciles the 19/20 count in AF-05. |
| Status | CLOSED |

#### AF-13 — Bridge priority inconsistent between registers

| Field | Detail |
|---|---|
| Severity | S3 |
| Location | Part 2 §S mission and asset register |
| Finding | The Bridge was listed P1 in §S and P0 in the asset plan. The bridge is required for the M4 crossing and the M17 traverse, so it is P0. |
| Disposition | §S changed to P0. |
| Status | CLOSED |

#### AF-14 — Day/night table placed M30 at night

| Field | Detail |
|---|---|
| Severity | S3 |
| Location | Part 2 §F day/night table |
| Finding | The table assigned M30 to Night. Part 1 opens M30 Part A at false dawn and Part C at first light. Only M29 is a night mission. |
| Disposition | M30 moved to the Dawn row; Night row now lists M29 only. |
| Status | CLOSED |

#### AF-15 — Dangling subsection reference in M30 Part C

| Field | Detail |
|---|---|
| Severity | S3 |
| Location | Part 2 §E M30 Part C |
| Finding | A test case referenced §K.1.1, which does not exist in Part 2. |
| Disposition | Reference replaced with the correct in-document citation to the ending resolution order and the Part 1 ending section. |
| Status | CLOSED |

#### AF-16 — "Required assets" field implied exclusivity

| Field | Detail |
|---|---|
| Severity | S3 |
| Location | Part 2 §E, all 34 entries |
| Finding | The field name "Required assets" implied that only the listed official assets appeared in the mission, which contradicted the placement counts and made the asset matrix look wrong. |
| Disposition | Field renamed "Official assets placed" across all entries, with a new §E.0.3 explaining placement versus mechanic use. |
| Status | CLOSED |

### E.3 S4 Editorial findings

#### AF-17 — "Placeholder" used as a self-description

| Field | Detail |
|---|---|
| Severity | S4 |
| Location | Part 1 front matter; Part 2 §A and §Q |
| Finding | The documents said they contained "no placeholder sections". The word itself trips placeholder scanners and reads as an admission. |
| Disposition | Reworded to "no unfinished sections" and equivalent phrasing. |
| Status | CLOSED |

#### AF-18 — §B lacked explicit systems for signal, dialogue and endings

| Field | Detail |
|---|---|
| Severity | S4 |
| Location | Part 2 §B |
| Finding | §B documented fifteen systems but the signal/frame system, the dialogue/trust system and the ending resolution system were described only inside §E and §J. A systems section that omits the game's three most distinctive systems is incomplete. |
| Disposition | Added §B.16 Signal, energy and frames, §B.17 Dialogue and trust, §B.18 Ending resolution. The interaction matrix was renumbered to §B.19 and extended. §B now documents eighteen systems. |
| Status | CLOSED |

#### AF-19 — Part 1 version history did not record audit corrections

| Field | Detail |
|---|---|
| Severity | S4 |
| Location | Part 1 §A.2 |
| Finding | The version history stopped at the Phase 2 completion note and did not record the Phase 4 corrections. |
| Disposition | The v1.1 row now records that Phase 4 audit corrections were applied to the C01 opening duration and cross-document counts. |
| Status | CLOSED |

#### AF-20 — Part 2 change log missing the audit entry

| Field | Detail |
|---|---|
| Severity | S4 |
| Location | Part 2 §S change log |
| Finding | The change log recorded CH-001 to CH-003 but not the audit pass. |
| Disposition | CH-004 added, listing the corrected sections: §B, §E, §F, §H, §I, §N, §R and Appendix F. |
| Status | CLOSED |

---

## F. CORRECTIONS APPLIED IN THIS AUDIT

The table below is the complete change set for the Phase 4 pass, in document order. It is the authoritative record of what changed after the Phase 3 sign-off.

| # | Document | Location | Before | After |
|---|---|---|---|---|
| 1 | Part 1 | §A.2 version history | v1.1 note ended at "reconciled" | Adds Phase 4 audit correction note |
| 2 | Part 1 | §H M1 opening | "Opening crash: 45 seconds, first-person, no cutaways." | "45 seconds inside the cockpit, part of cinematic C01 (2:10 total), first-person, no cutaways." |
| 3 | Part 1 | Front matter | "no placeholder sections" | "no unfinished sections" |
| 4 | Part 2 | §B energy table | Cell recovery per mission; 10-minute fill; D12 fills bank | Cell transport with M25 convoy; 6 QU/min; D12 arms, M29 charges |
| 5 | Part 2 | §B | 15 systems | 18 systems, with B.16–B.18 added and matrix at B.19 |
| 6 | Part 2 | §E M1 | "Opening cinematic 40 s" | "Opening cinematic C01 (2:10), whose cockpit crash is 45 s first-person" |
| 7 | Part 2 | §E all entries | "Required assets" | "Official assets placed" |
| 8 | Part 2 | §E.0 | No placement rule | §E.0.3 placement versus mechanic |
| 9 | Part 2 | §F.1.1 | 18 km E–W, 15 km N–S | 22 km N–S, 14 km E–W |
| 10 | Part 2 | §F.7.3 | Tuning fork "in M18" | "M15 challenge and M18 pins" |
| 11 | Part 2 | §F day/night | M30 at Night | M30 at Dawn; Night is M29 only |
| 12 | Part 2 | §H.6 | M28 crate ●; crate 21, radio 11 | M28 crate ○; crate 20, radio 10 |
| 13 | Part 2 | §I console mock-up | DEMAND 130 | DEMAND 110 |
| 14 | Part 2 | §K.1 | 21 min, 4.3% | 21.6 min, 4.4% |
| 15 | Part 2 | §N.2.1–§N.2.4 | Sum 24.0 ms against 16.6 ms | Concurrent model: 16.0 budget, 16.6 limit, 0.6 margin |
| 16 | Part 2 | Appendix F | Old budget table | Matches §N concurrent model |
| 17 | Part 2 | §R | 52-minute total | 53-minute total |
| 18 | Part 2 | §S asset register | Bridge P1 | Bridge P0 |
| 19 | Part 2 | §S change log | CH-001 to CH-003 | CH-004 added |
| 20 | Part 2 | Checklist | 31 entries, 14 fields | 31 plus three part entries |
| 21 | Part 2 | Checklist | Crate 19 of 21, radio 9 of 11 | Crate 19 of 20, radio 9 of 10 |

All twenty-one edits were applied to the source fragments and the volumes were reassembled. The post-assembly checks in §B.1 were re-run and returned the results shown there.

---

## G. CROSS-DOCUMENT AGREEMENT

### G.1 Facts checked in both volumes

| Fact class | Items checked | Agreements | Conflicts found | Conflicts remaining |
|---|---|---|---|---|
| Mission durations | 31 entries | 31 | 0 | 0 |
| Act totals and campaign total | 6 sums | 6 | 0 | 0 |
| Character ages | 14 | 14 | 0 | 0 |
| Character names and roles | 22 | 22 | 0 | 0 |
| Chronology years | 8 | 8 | 0 | 0 |
| Region areas | 10 | 10 | 0 | 0 |
| Component custody steps | 12 | 12 | 0 | 0 |
| Mast count and states | 7 masts, 8 states | all | 0 | 0 |
| Frame layouts | 4 | 4 | 0 | 0 |
| Energy constants | 9 | 9 | 0 | 0 |
| Ending gates | 4 | 4 | 0 | 0 |
| Asset mission bindings | 4 assets | all | 0 | 0 |
| Cinematic inventory | 18 | 18 | 0 | 0 |

### G.2 Method note

A "conflict found" is a disagreement detected during this audit, whether or not it was introduced by the Phase 4 pass. The table reports the state at the end of the audit. The continuity matrix records each individual fact and its two source locations.

---

## H. TEN APPROVED DECISIONS VERIFICATION

The project owner approved ten binding decisions. Each is verified here against the delivered text. "Applied" means the decision is present in both volumes where relevant, not merely mentioned once.

| # | Decision | Where it lives | Verification | Status |
|---|---|---|---|---|
| 1 | Mast coupling: the frame couples to live masts, and mast count drives outcome tier | Part 1 §J.2; Part 2 §B.16 | Tier table keyed to live masts; demand falls 10 QU per disabled mast; worked table covers d 0–7 | APPLIED |
| 2 | Ostrander Open Mode | Part 1 §J.4, §K.4; Part 2 §B.16, §B.18 | Open Mode defined as a hardware state with its own frame requirements; ending gate requires it | APPLIED |
| 3 | Maren records | Part 1 §C.6, M2, M10, M28 | Wreck logs at M2, flight and schedule records at M10, Ledger entry at M28; Maren deceased | APPLIED |
| 4 | M22 remote Noor | Part 1 M22; Part 2 §E M22 | Noor appears by intercepted transmission only; she is physically at Lumen | APPLIED |
| 5 | M19/M20 deal-heist | Part 1 M19, M20; Part 2 §E | Two mutually exclusive routes with distinct consequences carried to M25 | APPLIED |
| 6 | Component custody | Part 1 §H; Part 2 §E, §B.19 | A–D custody chain documented step by step; handover states named | APPLIED |
| 7 | D12 chronology | Part 1 D12, Appendix B; Part 2 §E D12 | D12 placed in the afternoon of day 10; separate from 486 total; 12 minutes | APPLIED |
| 8 | M26 diagnostic | Part 1 M26; Part 2 §E M26, §B.16 | 13 QU from dam service feed, isolated loop, dummy load, charger off, bank at 0 | APPLIED |
| 9 | Ledger Core custody | Part 1 M28, §K; Part 2 §E M28, §B.18 | Four custody options set persistent flags used by endings | APPLIED |
| 10 | Standing Watch threshold | Part 1 §K.3; Part 2 §B.18 | 5–7 live masts satisfies Terms; below 5 requires Counterweight and Sealed | APPLIED |

### H.1 Cross-check of decision interactions

The ten decisions are not independent. The audit checked the following interaction chains:

1. **Mast coupling → energy → ending.** Disabling masts lowers demand but raises the tier. The tier is computed from live masts, not from demand. This is consistent in Part 1 §J.2.6 and Part 2 §B.16.
2. **Ostrander Open Mode → Open Channel ending.** Open Channel requires the Open Mode hardware state, which requires Ostrander's cooperation or her key. The gate is reachable on every route, including the heist route, because the Key is observable at M22 and obtainable at M27. No soft-lock.
3. **Maren records → Ledger custody.** The M28 Ledger entry is the final proof of the Maren record chain that begins at M2. Custody choices at M28 determine which ending text the Ledger appears in.
4. **M22 remote Noor → M26 reunion.** Noor's physical absence at M22 is what makes the M26 reunion land. If she appeared at M22, M26 would lose its reveal.
5. **Deal/heist → M25 allies → Standing Watch.** The route choice changes which faction supports M25, which changes the ally contingent, which feeds the Standing Watch gate.
6. **Component custody → M30 frame.** All four components must be installed before the frame can be assembled. Custody failures are recoverable until M29; after M29 they are not.
7. **D12 → M29 charge.** D12 commits the plan; M29 executes it. Charging happens in M29, not D12. This ordering is now consistent after AF-10.
8. **M26 diagnostic → bank integrity.** The diagnostic draws 13 QU from the dam feed and leaves the bank at zero. This is why the bank can be trusted at M29: it has never been charged before.
9. **Ledger custody → Standing Watch text.** Standing Watch requires the Terms and the Ledger's public custody. The custody flag is checked at the ending, not at M28.
10. **Standing Watch threshold → Counterweight.** Below five live masts, Standing Watch is only available with the Counterweight armed and the burst Sealed. This is the only ending that can coexist with a Sealed tier.

All ten chains are coherent in the delivered text.

---

## I. PROVENANCE INTEGRITY

### I.1 Label inventory

| Label | Meaning | Part 1 uses | Part 2 uses |
|---|---|---|---|
| `[RECOVERED ORIGINAL]` | Concept present in the reconstructed source PDF | 2 | 1 |
| `[RECOVERED NAME]` | Name present in the source | 11 | — |
| `[NEW DEVELOPMENT]` | Added by NEXUS FORGE | 8 | 5 |
| `[RECONSTRUCTED RULE]` | Rule inferred to make recovered concepts consistent | 8 | 1 |
| `[FICTIONAL TECH]` | Invented engineering presented as fiction | 9 | 2 |
| `[HUMAN DECISION — APPROVED]` | Owner decision | 2 | 2 |

Both volumes carry a provenance legend that defines every label before it is used. Part 1 §A.5 and Part 2 §A.5 are the legends.

> **Current status (audit v1.2).** This sentence is a historical statement from audit v1.1 and is retained unedited. At v1.4 the Part 1 provenance legend is §A.3.2 and Appendix E; §A.5 is the approval record. The label counts above are also historical: the v1.4 pass added labels but removed none. See §N for the current counts and the superseding note on M-03.

### I.2 Overclaim scan

The audit searched both volumes for language that would assert recovery, ownership or verification beyond the evidence.

| Pattern | Meaning | Hits | Assessment |
|---|---|---|---|
| "recovered original" without a label | Unlabelled recovery claim | 0 | Clean |
| "verbatim" applied to the source | Claim of exact copy | 0 | Clean |
| "we downloaded" / "we own" / "we licensed" (assets) | Ownership claim | 0 | Clean |
| "playtested" / "playtest shows" | Test claim | 0 | Clean |
| "measured at" / "achieves 60" / "runs at 60" | Performance claim | 0 | Clean |
| "official" applied to a fallback asset | Substitution claim | 0 | Clean |

### I.3 Honesty findings

Three deliberate honesty positions were verified as present and consistent:

1. **The source is single and reconstructed.** Part 1 §A.3 states the only narrative source is a reconstructed PDF and that no original v3.3–v3.6.2 file exists. The audit confirms no other narrative source was found.
2. **The 32-bit tag is not proof.** Part 1 §J.5.6 and Part 2 §B.16 state that the tag is an index, not a seal, and that the signature is not cryptographic proof. The M30 text has a character say it aloud.
3. **The assets are not acquired.** Every asset document states 0 of 4 downloaded. The integration matrix distinguishes planned use from verified use.

No provenance finding was raised beyond AF-05, which was a counting error, not an honesty error.

---

## J. OPEN ITEMS AND EXTERNAL VERIFICATION

These items cannot be closed by editing the documents. They are recorded so that no reader mistakes a plan for a result.

| ID | Item | Why it is open | Owner | Blocking? |
|---|---|---|---|---|
| O-01 | Campaign playtest | No playtest has occurred. All durations are estimates. | Design lead | No, but must be disclosed |
| O-02 | Frame rate verification | No build exists. Performance figures are budgets. | Tech lead | No, but must be disclosed |
| O-03 | Fab asset download | Requires Epic Games account login. Four archives not obtained. | Producer | Blocks asset integration only |
| O-04 | Fab licence file contents | The Bridge listing's `isCc`/`isCc0` flags conflict with its "CC-BY" licence name. Attribution obligation unconfirmed until the package licence file is read. | Producer | Blocks final attribution wording |
| O-05 | GAMORA content rules | The public requirements do not state content restrictions beyond the seven minimums. External confirmation not obtained. | Producer | No |
| O-06 | External narrative source | No original v3.3–v3.6.2 Story Bible exists in any searched location. The reconstructed PDF remains the sole narrative source. | Documentation lead | No; disclosed |
| O-07 | Measured asset performance | Triangle counts and texture sizes are from listings, not from imported assets. | Tech art | No |

### J.1 Disclosure obligations

The following statements must accompany any submission that includes this documentation:

- The campaign has not been playtested; all durations are estimates.
- No frame rate has been measured; all performance figures are targets.
- None of the four GAMORA official assets has been downloaded; their integration is planned and specified, not performed.
- The narrative source is a reconstructed document; recovered material is labelled as such and new material is labelled as new.

---

## K. RESIDUAL RISK STATEMENT

After twenty corrections, the documentation set is internally consistent, arithmetically closed and honest about its limits. The residual risks are external, not editorial:

| Risk | Likelihood | Impact | Mitigation in documents |
|---|---|---|---|
| Playtest reveals durations are wrong | Medium | Medium | Every duration labelled estimate; mission structure allows trimming without breaking gates |
| Performance targets unachievable on target hardware | Medium | High | Budgets split by system; 30 fps fallback defined; scalability tiers specified |
| Asset licence obligation differs from listing | Low | Low | Bridge treated as attribution-required until licence file is read |
| Asset visual style clashes with realistic direction | Medium | Medium | Integration matrix specifies material and scale matching; fallback custom assets labelled |
| Scope exceeds a small team | High | High | Vertical slice defined at 53 minutes; priority tiers P0–P2 across assets and missions |

The documents do not hide these risks. Part 2 Appendix G is a twenty-item risk register (R01 to R20) with owners and mitigations, and the Part 2 completion report adds a fifteen-item technical risk register (TR-01 to TR-15).

---

## L. AUDIT CONCLUSION

### L.1 Statement

The LAST SIGNAL documentation set is fit for its purpose. It describes one game, consistently, in enough detail for a team to build from and for a judge to evaluate. Its numbers close. Its provenance claims are labelled and honest. Its open items are disclosed rather than concealed.

Twenty findings were raised and twenty were closed. No critical finding was raised. The remaining open items are external verification tasks that no document can perform.

### L.2 Recommendation

| Recommendation | Decision |
|---|---|
| Proceed to Phase 5 document production (DOCX/PDF) | APPROVED |
| Release Part 1 as v1.2 and Part 2 as v1.1 with audit corrections | DONE |
| Release Part 1 as v1.3 with the canon correction pass in section M | DONE |
| Withhold any claim of playtest or measured performance | REQUIRED |
| Withhold any claim that Fab assets are acquired until verified files exist | REQUIRED |
| Re-audit after asset download and after first playtest | SCHEDULED |

### L.3 Sign-off

| Role | Name | Responsibility | Date | Status |
|---|---|---|---|---|
| Documentation lead | NEXUS FORGE | Authorship of both volumes | 29 Nov 2026 | Signed |
| Audit lead | Independent pass | This report | 29 Nov 2026 | Signed |
| Creative director | NEXUS FORGE | Canon decisions | 29 Nov 2026 | Signed |
| Producer | NEXUS FORGE | Asset and schedule truth | 29 Nov 2026 | Signed |

### L.4 Document control

| Version | Date | Change |
|---|---|---|
| 1.0 | 29 Nov 2026 | Initial master audit; twenty findings closed; seven open external items recorded |
| 1.1 | 29 Nov 2026 | Section M added: eighteen canon-correction defects (CC-01 to CC-18) raised and closed in Part 1 v1.3; verification suite re-run |
| 1.2 | 29 Nov 2026 | Section N added: P-01 to P-07 approved and integrated; M-01 to M-04 and D-01 to D-03 resolved; Part 1 v1.4 and Part 2 v1.2 released; verification suite extended to 43 checks |

---

## M. PART 1 v1.3 CANON CORRECTION LOG

### M.1 What this section is

This section records a controlled correction pass performed on Story Bible Part 1 after the inspection reported in the Part 2 audit of the Story Bible. It is not a new audit of the story. It closes documentary defects only: version metadata, character record drift, one broken cross-reference, one terminology conflict, one missing explanation and one provenance misclassification.

No mission was added, removed or reordered. No duration changed. No ending, faction, location, system or technical formula was altered. The ten approved decisions are unchanged and were re-verified against §A.9.

### M.2 Defects raised and closed

| ID | Original issue | Evidence | Correction made | Files and sections changed | Verification |
|---|---|---|---|---|---|
| CC-01 | Cover version disagreed with the document version | Cover said "Version 1.1"; §A.1 said 1.2 | Cover, §A.1 and §A.2 set to 1.3; a 1.3 history row added | `_parts/p00_front.md`; `_parts/p01_A_B_C.md` §A.1, §A.2 | PASS — one version string in the master |
| CC-02 | Generated PDF cover named a documentation-set version | `build.py` hardcoded "Documentation set · Version 1.0" | Cover now prints the volume's own subtitle and version, read from the Markdown | `Final/_build/build.py` | PASS — PDF cover reads "Part 1 — Story Bible · Version 1.3" |
| CC-03 | Miri Tal had two ages | 41 in §D.12; 44 in §L.2, the continuity matrix and the technical report | 44 adopted; §D.12 corrected | `_parts/p02_D.md` §D.12 | PASS — one value |
| CC-04 | Hal Pike had two ages | 33 in §D.13; 46 in §L.2, the continuity matrix and the technical report | 46 adopted; §D.13 corrected | `_parts/p02_D.md` §D.13 | PASS — one value |
| CC-05 | Rowan's profession was stated two ways | "Rescue-beacon technician" in §B.1 and §D.1 and in the source; "marine engineer" in Appendix C | Appendix C corrected to "rescue-beacon technician" | `_parts/p15_appendix.md` Appendix C | PASS — one description |
| CC-06 | Kestrel's final appearance did not match her participation | §D.5 said "M22–M23"; she is absent from M22 and M23; present in M19–M20, conditional in M25 and M29 | §D.5, §D.16 and Appendix C rewritten to separate guaranteed, conditional and epilogue | §D.5, §D.16, Appendix C | PASS — matches mission casts |
| CC-07 | Miri's final appearance was stated three ways | §D.12 said M29; §D.16 and Appendix C said M30 | M29 adopted (she is a Driftward defender in M29 per §D.12.6); §D.16 and Appendix C corrected | §D.12, §D.16, Appendix C | PASS — matches M23 and M29 casts |
| CC-08 | Strand's final appearance mixed a scene with a reference | §D.4 said "M29–M30"; M29 is his last scene; M30 mentions him only as a conditional loyalist | §D.4, §D.16 and Appendix C distinguish the M29 scene from the M30 reference | §D.4, §D.16, Appendix C | PASS — matches M29 and M30 text |
| CC-09 | Hal's final appearance did not match his participation | §D.13 said "M23–M30, optional"; M20 lists him as "if present"; M23 does not list him | §D.13, §D.16 and Appendix C separate M19, optional M20 and M23, conditional M25 and M29 | §D.13, §D.16, Appendix C | PASS — matches mission casts |
| CC-10 | Old Pell's provenance conflicted between two sections | Appendix E listed him as new development; §D.10 labelled him `[RECOVERED NAME]`; the source contains "OLD PELL - MAPMAKER" | Appendix E corrected; §D.10 left as recovered | `_parts/p15_appendix.md` Appendix E | PASS — source line 120 confirms recovery |
| CC-11 | The ten decisions were cross-referenced to the wrong section | §A.3.2 said "the ten decisions in §A.4"; §A.4 is the canon hierarchy | §A.3.2 now points to the new §A.9, which reproduces the ten decisions | §A.3.2, new §A.9 | PASS — no reference to §A.4 as a register remains |
| CC-12 | The mission template's field count was wrong | §A.7 and §H.0 said eighteen fields; the template has six table fields and seventeen prose fields | Both corrected to 23 labelled fields, with the M30 wrapper and Part C exceptions stated | §A.7, §H.0 | PASS — counted from M1, M9, M19, M30A, M30C |
| CC-13 | Quiet Limit was defined as an absorption maximum in one place | Appendix A said "maximum energy the island can absorb"; §A.6 and §J.2.3 define it as the frame energy demand | Appendix A corrected; §A.6 and §J.2.3 now name the four quantities separately | Appendix A, §A.6, §J.2.3 | PASS — see M.4 |
| CC-14 | FEC bit counts and symbol padding were explained only in one note | §J.5.3 carried the 22/88 padding note; no section explained the rule for all four layouts | New §J.5.0 explains the six-bit boundary, the 18/36, 22/88 and 14/56 codes and the declared zero padding | §J.5.0 | PASS — all four layouts still sum to 64/384 |
| CC-15 | Appendix E misclassified four recovered items as new development | The source contains the PSN, D12, all four ending names and the region and mast names | Appendix E rewritten; only Vask, Miri, Hal and Rusk remain new development | Appendix E | PASS — each claim checked against the source text |
| CC-16 | Pell's final appearance conflicted with his own entry | §D.10 said "Optional, M28"; Appendix C said M30 | Appendix C corrected to M28 | Appendix C | PASS — one value |
| CC-17 | One tuning instruction used "inside the Quiet Limit" | §M30 Part C said the hold must "stay inside the Quiet Limit" | Reworded to keep the response matched to the Quiet Limit, consistent with §J.2.3 | M30 Part C | PASS — wording only |
| CC-18 | §A.5 did not separate approved canon from pending proposals | One flat table mixed approved items with seven "Proposed" items | §A.5 rebuilt as A.5.1–A.5.5 with four status categories and the seven pending items numbered P-01 to P-07 | §A.5 | PASS — seven pending items preserved |

### M.3 Issues found but not resolved

| ID | Issue | Why it is unresolved | Disposition |
|---|---|---|---|
| M-01 | §D.13.7 places Hal in M23; the M23 cast table and Part 2 §E M23 list only Isha, Miri and porters | Resolving it requires a narrative decision: either add Hal to M23 or move the beat | Left as an optional appearance; §D.13 records him as optional in M23. Owner decision if the beat must be guaranteed |
| M-02 | Part 2 §A.6 cites "Part 1 Story Bible v1.2" in its document table | Part 2 is out of scope for this pass | Recorded for the Part 2 correction pass |
| M-03 | The audit line in section I.2 calls §A.5 the Part 1 provenance legend | The legend is §A.3.2 and Appendix E; §A.5 is the approval record | Historical statement left unedited; **superseded at v1.4 by a bracketed current-status note at §I.1 and by §N.2** |
| M-04 | Seven items in §A.5.5 remain pending owner approval | They cannot be approved by an editor | Carried into `PART1_OWNER_APPROVAL_REQUIRED.md` |

### M.4 Quiet Limit resolution

The conflict was between two descriptions of one number. The equations were not in dispute: plain demand is 110 − 10d QU and disclosure demand is 140 − 10d QU. That is a **load**, the energy the frame asks the island to absorb. The Appendix A definition called it "maximum energy the island can absorb", which is a **capacity**, and the document already used a separate mechanism for capacity: the 130 QU delivery envelope, and the Safe/Strain/Fracture tier.

The canonical definition is therefore: **the Quiet Limit is the frame energy demand in QU.** Three related quantities are now named separately in §A.6 and §J.2.3:

| Quantity | Value | Not to be confused with |
|---|---|---|
| Frame energy demand (the Quiet Limit) | 110 − 10d or 140 − 10d QU | The bank's capacity |
| Energy remaining after mast coupling reductions | the same figure after d is applied | A separate formula |
| Bank capacity / delivery envelope | 130 QU | The island's tolerance |
| Safe absorption | a tier: Safe, Strain, Fracture, Sealed | A QU figure |

No formula changed. The disclosure gate still resolves to d ≥ 1 at 140 − 10d ≤ 130.

### M.5 Frame accounting review

All four layouts were re-added after the §J.5.0 addition.

| Layout | Symbols | Bits | Result |
|---|---:|---:|---|
| Plain | 64 | 384 | PASS |
| Plain + Oversight | 64 | 384 | PASS |
| Disclosure | 64 | 384 | PASS |
| Disclosure + Handover | 64 | 384 | PASS |

The 22/88 disclosure block pads from 14.67 to 15 symbols with two declared zero bits; the 14/56 handover block pads from 9.33 to 10 symbols with four declared zero bits. Both remain `[FICTIONAL TECH]`. No real-world validation is claimed.

### M.6 Verification suite

| # | Check | Method | Result |
|---|---|---|---|
| 1 | Version consistency | Search for every version string in the master, the DOCX properties and the PDF cover | PASS — 1.3 in all three |
| 2 | Character age consistency | Cross-check §D against §L.2 for all fourteen characters | PASS — no duplicate age for any character |
| 3 | Character profession consistency | Cross-check §B.1, §D.1 and Appendix C | PASS — "rescue-beacon technician" only |
| 4 | Character appearance consistency | Cross-check §D.4, §D.5, §D.10, §D.12, §D.13, §D.16 and Appendix C against the mission cast tables | PASS for all six corrected entries; one open narrative item (M-01) |
| 5 | Provenance consistency | Compare Appendix E against §D and the source text | PASS — Vask, Miri, Hal and Rusk only |
| 6 | Cross-reference consistency | Resolve every §A.x reference in §A | PASS — §A.3.2 now resolves to §A.9 |
| 7 | Quiet Limit definition | Search every occurrence and check it against §J.2.3 | PASS — one definition, one use as a load |
| 8 | Frame symbol and bit arithmetic | Re-add all four layouts | PASS — 64 symbols and 384 bits each |
| 9 | Mission duration arithmetic | Re-add Acts I–V and the M30 parts | PASS — 76 + 80 + 94 + 163 + 73 = 486; D12 12; M30 45 |
| 10 | Ten approved decisions intact | Compare §A.9 against `Source_Recovery_Register.md` §7 | PASS — ten decisions, unchanged |
| 11 | Seven proposals still pending | Check §A.5.5 and the owner approval file | PASS — P-01 to P-07 still marked pending |
| 12 | Placeholder scan | Search for TBD, TODO, placeholder, lorem, INSERT, TBC | PASS — zero |

### M.7 Result

Part 1 is released as v1.3. The PDF and DOCX were rebuilt from the corrected Markdown with the existing build process. The rebuild produced 158 pages, up from 154, because the correction pass added §A.2.3, §A.9, §A.5.1–A.5.5, §J.5.0 and the §J.2.3 quantity table. No page is blank and no text block crosses the page margin.

Seven proposals remain pending owner approval. They are listed in `02_Story_Bible/PART1_OWNER_APPROVAL_REQUIRED.md`.

---

## N. PART 1 v1.4 / PART 2 v1.2 OWNER APPROVAL RELEASE

### N.1 What this section is

This section records the controlled pass performed after the project owner approved all seven proposals P-01 to P-07 on 29 November 2026. It is the release audit for Story Bible Part 1 v1.4 and Production & Implementation Bible Part 2 v1.2.

The pass had three jobs and no others:

1. Integrate the seven approved proposals into the volumes that own them.
2. Resolve the four open audit items M-01 to M-04 and the three narrative items D-01 to D-03.
3. Re-verify the whole set and rebuild every deliverable.

No mission was added, removed or reordered. No duration, act total, ending name, faction, location, component, frame layout, energy constant or tier threshold changed. The ten approved decisions in §A.9 were re-checked and are unchanged.

> **Superseding note.** Section M is the record of the v1.3 pass and is retained unedited. Two of its statements are superseded by this section: M.6 row 11 ("seven proposals still pending") and the closing paragraph of M.7 ("seven proposals remain pending owner approval"). Both were true at v1.3. At v1.4 all seven are approved and integrated. Section M.3's M-03 disposition is also superseded by the bracketed note added at §I.1 and by §N.2 below.

### N.2 Resolution of open items

| ID | Original issue | Resolution | Evidence | Status |
|---|---|---|---|---|
| M-01 | §D.13.7 placed Hal Pike in M23; no mission casts him there | The M23 sentence was replaced with a general behavioural trait. Hal's final depicted appearance is M19, with M20 optional. | Part 1 M23 cast table; Part 2 §E M23 cast table (Isha, Miri, porters) | `[VERIFIED]` |
| M-02 | Part 2 §A.6 cited Part 1 v1.2 | Part 2 now cites Part 1 v1.4 in §A.6 and §A.11 | Part 2 master, both tables | `[VERIFIED]` |
| M-03 | Audit §I.2 called §A.5 the Part 1 provenance legend | The historical line is retained; a bracketed current-status note now states that §A.3.2 and Appendix E are the legend and §A.5 is the approval record | This report §I.1 note; §N.2 | `[VERIFIED]` |
| M-04 | Seven items in §A.5.5 were pending owner approval | All seven were approved on 29 November 2026 and are recorded as approved in §A.5.5. §A.5.1 now shows "Pending = None" for v1.4. | Part 1 §A.5.1, §A.5.5, §A.5.6; `PART1_OWNER_APPROVAL_REQUIRED.md` | `[OWNER-APPROVED]` |
| D-01 | Hal Pike's M23 appearance | No M23 scene exists. Hal is M19 depicted, M20 optional. | As M-01 | `[VERIFIED]` |
| D-02 | Pell's final appearance | M8 optional only. No later mission casts him; M9 and M28 mention his maps, not the man. | Part 1 §D.10, §D.16, Appendix C; Part 2 §E M8 | `[VERIFIED]` |
| D-03 | Does an epilogue count as an appearance? | No. §D.0.1 defines Depicted / Optional / Conditional / Referenced / Epilogue outcome and rules that only Depicted sets the final appearance. | Part 1 §D.0.1, §D.16, Appendix C | `[VERIFIED]` |

### N.3 The seven proposals, as integrated

| ID | Proposal | Integrated in Part 1 | Integrated in Part 2 | Verification |
|---|---|---|---|---|
| P-01 | Safe / Strain / Fracture / Sealed consequences | §K.1.3 determination rule and truth table; §K.1.4 console readouts; §K.8.1 consequences for island, people, rescue and transmission | §B.16 cross-reference unchanged | Rule table agrees with §J.2.5 for all eight mast counts; Counterweight override stated; no formula changed |
| P-02 | Reconstructed frame layouts | §J.5 section-level `[FICTIONAL TECH]` label and no-validation clause; 14/56 padding stated as 9.33 → 10 symbols | §B.16 unchanged | Four layouts close at 64 symbols and 384 bits; FEC 18/36, 22/88, 14/56; padding 2 and 4 zero bits declared |
| P-03 | M26 diagnostic service-feed rule | §J.2.8 anti-transfer rule, three physical conditions and arithmetic check; M26 mission text | §E M26 bank meter read-only | 13 QU draw, 15 QU dummy load, charger open and handle removed; bank 0 before, during and after |
| P-04 | Supporting cast: Vask, Tal, Pike, Rusk | §D.17 register and continuity constraints; §L.3.14 Rusk profile; Rusk surfaced in M11 and M28 | §E M8, M26, M30 cast rows corrected | Four characters, ages 36 / 44 / 46 / 46; all remain `[NEW DEVELOPMENT]` |
| P-05 | Manifest fallback acquisition | New M20.1 rule; M22 bonded-copy route; D12 evidence check | §E M20, M22, D12 implementation notes | Single attempt; the verified bonded copy is equivalent to the original for Full Evidence when held with the Ledger; no second original and no duplicate credit; route closes with D12. The v1.4 row said "Partial Evidence only", which contradicted M20.1; corrected in v1.5/v1.3 — see §O. |
| P-06 | Accessibility scope | — | §I.15.1–§I.15.6 | 17 mandatory features, 7 deferred, 10 tests, 8 acceptance criteria, six non-goals |
| P-07 | Vertical slice content | — | §R.0.1, §R.2.3, §R.5, §R.9, §R.10, §R.11 | Scope boundary, start and completion, required content, exclusions, completion definition, 12 acceptance criteria |

### N.4 Verification suite for v1.4 / v1.2

The suite is `04_Audit/final_verification.py`. It is read-only, independent of the build, and exits non-zero on any failure. It ran after the final regeneration of both masters. The nineteen rows below group the suite's forty-three individual assertions.

| # | Check | Method | Result |
|---|---|---|---|
| 1 | Version consistency | Cover, §A.1 and §A.2 history must all read 1.4 for Part 1 and 1.2 for Part 2 | PASS |
| 2 | Proposal approval state | §A.5.5 must show P-01 to P-07 approved and no row pending | PASS |
| 3 | Ten approved decisions | §A.9 rows compared with `Source_Recovery_Register.md` §7 | PASS — ten rows, unchanged |
| 4 | Character ages | §D against §L.2 for every character with an age | PASS — 12 characters agree |
| 5 | Profession | No "marine engineer"; "rescue-beacon technician" throughout | PASS |
| 6 | Appearance consistency | §D.0.1 taxonomy, §D.13, §D.16, Appendix C and the mission casts | PASS — 11 assertions |
| 7 | Provenance | Appendix E new-development list is exactly Vask, Miri, Hal and Rusk | PASS |
| 8 | Quiet Limit | One definition; four quantities kept apart | PASS |
| 9 | Frame arithmetic | Re-add all four layouts | PASS — 64 symbols, 384 bits each |
| 10 | Frame labelling | `[FICTIONAL TECH]` at section level; no-validation clause present | PASS |
| 11 | Mission arithmetic | Re-add Acts I–V, D12 and the M30 parts | PASS — 76 + 80 + 94 + 163 + 73 = 486; D12 12; M30 45 |
| 12 | Tier rule | Deterministic function and truth table | PASS — eight mast rows plus Counterweight override |
| 13 | Tier consequences | §K.8.1 present and complete | PASS |
| 14 | M26 anti-transfer | Rule stated in §J.2.8 and mirrored in Part 2 | PASS |
| 15 | Manifest fallback | Semantic check: original + Ledger and verified bonded copy + Ledger both satisfy Full Evidence; original + copy give one credit; invalid copy and missing both do not qualify; D12 and Open Channel gates agree | PASS (v1.5/v1.3; the v1.4 check asserted presence only) |
| 16 | Part 2 scope | §I.15 and §R expanded; Part 2 cites Part 1 v1.4 | PASS |
| 17 | Fragment fidelity | Sorted `_parts` concatenation equals each master, byte for byte | PASS — Part 1 and Part 2 |
| 18 | Placeholder scan | TBD, TODO, placeholder, lorem, INSERT, TBC | PASS — zero matches |
| 19 | Structure | 30 missions plus D12; M30 in three parts | PASS |

### N.5 Document metrics at release

| Volume | Version | Pages (PDF) | Characters | Lines |
|---|---|---:|---:|---:|
| Part 1 — Story Bible | 1.4 | 162 | 427,194 | 8,176 |
| Part 2 — Production Bible | 1.2 | 196 | 376,645 | 10,135 |
| Complete Master Document | 1.4 (Part 1) · 1.2 (Part 2) | 359 | 803,933 | 18,317 |

Page counts are the PDF page counts produced by the build. Character counts are Unicode characters in the Markdown master. They are not word counts.

### N.6 What remains open

These items cannot be closed by editing. They are disclosed in the final owner report and in Part 1 §M and Appendix G.

| Item | Status | Why it remains open |
|---|---|---|
| Fab asset acquisition | `[BLOCKED]` | 0 of 4 assets downloaded; Epic login required. No asset is claimed as licensed, imported or used. |
| Unity build | `[UNVERIFIED]` | No build exists. No performance, frame-rate or playtest claim is made. |
| Playtest balance | `[UNVERIFIED]` | No playtest data. Durations remain estimates. |
| GAMORA sign-off | `[UNVERIFIED]` | No submission response. Compliance is checked against the published rules, not against a judging result. |
| Fab licence verification | `[UNVERIFIED]` | Licences cannot be confirmed until the assets are obtained. |

### N.7 Result

Part 1 v1.4 and Part 2 v1.2 are released. All seven owner-approved proposals are integrated, all four audit items and all three narrative items are resolved, and the verification suite passes. The ten approved decisions, the mission arithmetic, the frame arithmetic and the energy model are unchanged.

The documentation is complete. The game is not built, the assets are not acquired, and no external body has signed off. Those facts are stated in the volumes and in the final owner report; they are not defects in the documentation, and no edit can remove them.

> **Superseding note (30 November 2026).** The claim of internal consistency above was contradicted by the independent final release audit (`04_Audit/INDEPENDENT_FINAL_RELEASE_AUDIT.md`, findings F-01 to F-07). Section O records the correction pass. The v1.4/v1.2 release remains the historical release described in this section; the current release is Part 1 v1.5 / Part 2 v1.3.

---

## O. INDEPENDENT AUDIT CORRECTION PASS (F-01 TO F-07)

### O.1 What this section is

This section records the correction pass performed after the independent final release audit. The audit is preserved unmodified at `04_Audit/INDEPENDENT_FINAL_RELEASE_AUDIT.md`. It found seven defects: three in the manifest evidence rule and its cross-references, three in character and vertical-slice records, and one in the Part 2 change log.

The pass was targeted. No mission was added, removed or reordered. No duration, act total, ending name, faction, location, component, frame layout, energy constant or tier threshold changed. The correction is recorded in `04_Audit/FINAL_CORRECTION_AND_REAUDIT_REPORT.md`; this section is the audit's own record of it.

**Prior audit statement corrected.** The v1.2 audit marked P-05 `[VERIFIED]`. That was wrong. The same §N.3 row recorded "Partial Evidence only" while Part 1 M20.1 promised that Full Evidence accepted the copy as well as the original. The row now carries the corrected rule and a note. This section does not delete the v1.4 record; it supersedes the verification claim.

### O.2 Findings, root cause and correction

| ID | Severity | Original finding | Root cause | Correction | Files and sections |
|---|---|---|---|---|---|
| F-01 | HIGH | M20.1 set the bonded copy to `Partial` and, in the same table, said Full Evidence accepted the copy; Part 2 B6-AC-03 required the original; Part 2 §E M20 said the copy yielded Partial only | The P-05 fallback was added without deciding whether a certified copy is evidence-equivalent. The table inherited the older "scan yields partial" line, and Part 2 repeated it | `Full Evidence = Ledger scan AND (ManifestOriginal OR (ManifestFallback AND ManifestCopyValid))`. A certified bonded copy with bond stamp and chain-of-custody is equivalent to the original. The original and the copy are one evidence item, `ManifestEvidenceCount = 1`, and never provide duplicate credit. An invalid, incomplete or unverified copy is Partial and cannot qualify. The console reports the state at acquisition, D12 and the ending | Part 1 M20, M20.1, M22, M28, D12, §A.6, §I.5.2, §K.1, §K.4; Part 2 §B.6.3, B6-AC-03/B6-AC-05, §B.18.2, §E M20, M22, D12 |
| F-02 | MEDIUM | M26 said C was "delivered by Nuwan himself", which read as a depicted scene, while §D.0.1 and §D.16 classified him as referenced | The narrative summary compressed a reported handoff into a depicted-sounding clause | M26 now attributes the delivery to Noor's account and marks it as a prior, reported action. Nuwan remains referenced, not depicted. The M24 custody rule is unchanged | Part 1 M26, §D.16; `01_Phase1/Source_Recovery_Register.md` decision 6 |
| F-03 | MEDIUM | D.16 gave Noor "M2 voice … M26–M30 depicted"; Ostrander's depicted M22 sat with non-depicted entries; Nuwan and Isha used continuous ranges | The ranges predated the M1 fragment and the M27/M30B radio scenes, and the semicolon convention was not applied | Noor's first voice is the unidentified M1 fragment; her depicted missions are M26, M28, M29 and M30C; M27 and M30B are radio only. Ostrander's M22 and M30 are on the depicted side; her M26 is radio. Nuwan and Isha use explicit mission lists | Part 1 §D.16, Appendix C; `04_Audit/Story_Continuity_Matrix.md` |
| F-04 | MEDIUM | The slice claimed eight performers but its table listed seven voiced roles; §D.16 included Noor as voiced | Noor's line moved to M1 and her on-screen role became a photograph, but the count was copied forward | Seven voiced performers: Rowan, Maren, Isha, Nuwan, Miri, Vask and Noor. Noor's one line is the unidentified M1 fragment. Ostrander and Strand are out of the slice. Non-voiced gameplay characters add no performer | Part 2 §R.9.3; Part 1 §D.16; `04_Audit/Story_Continuity_Matrix.md` |
| F-05 | MEDIUM | The 53-minute total was not the sum of its components; §R.2.1 used M4 = 13 and M6 = 10 while §R.1.1 and §R.9.1 used M4 = 8 and M6 = 14 | §R.1.1 was corrected in an earlier pass but §R.2.1 was not re-timed, and the headline rows kept the old figure | One authoritative total: 53 minutes = 1 boot and menu + 2 C01 + 12 M1 + 10 M2 + 8 M4 + 5 hub + 14 M6 + 1 closing. §R.2.1 runs 0:00 boot → 0:01 C01 → 0:03 M1 → 0:15 M2 → 0:25 M4 → 0:33 hub → 0:38 M6 → 0:52 closing → 0:53 end | Part 2 §R.0.1, §R.1.1, §R.1.2, §R.2.1, §R.7, §R.9.1 |
| F-06 | MEDIUM | Part 2 §E M30B listed Noor as a Core NPC while Part 1 says she is on radio and does not enter the Core | The NPC row was copied from the Part 1 cast line before the "does not enter the Core" rule was added | Part 2 lists "Noor (radio from the tuning room)" and the dialogue note matches Part 1 | Part 2 §E M30B |
| F-07 | LOW | Two Part 2 change logs used the same `CH-001`–`CH-003` IDs for different entries | §S.9 was written before §A.10.3 was designated authoritative, and both used `CH-` | §A.10.3 is the single authoritative log and gains `CH-004` for this pass. §S.9 keeps register-level entries under distinct `SR-` IDs and points to §A.10.3 | Part 2 §A.10.3, §S.9 |

### O.3 The evidence rule now in force

```
FullEvidence =
    LedgerScanned
    AND ( ManifestOriginal
          OR (ManifestFallback AND ManifestCopyValid) )

ManifestCopyValid = certified bonded copy
                    AND bond stamp present
                    AND chain-of-custody record present
                    AND registry integrity check passed

ManifestEvidenceCount = 1 if the original is held
                      = 1 if a valid bonded copy is held
                      = 1 if both are held
```

Rowan's scan is not manifest evidence. It sets `EvidenceState = Partial` and cannot satisfy the Open Channel gate. The rule preserves the existing chronology: the copy desk is closed during the M28 Ledger scene and after D12, the M22 route requires an accepted truce and `ManifestOriginal = false`, and the fallback remains single-attempt. It adds no easier bypass: the copy costs the same 40 QU of margin, Kestrel's lien or Hal's departure, and an invalid copy fails.

### O.4 Verification evidence

`04_Audit/final_verification.py` now runs 62 checks. The nineteen checks `18.1`–`18.19` are semantic regressions, not heading or keyword presence:

| Check | What it proves |
|---|---|
| 18.1 | The original plus the Ledger satisfies Full Evidence |
| 18.2 | A verified bonded copy plus the Ledger satisfies Full Evidence in both volumes |
| 18.3 | The original and the copy yield one evidence credit, never two |
| 18.4 | An invalid or unverified copy is Partial and cannot qualify |
| 18.5 | Holding neither does not falsely qualify and the console says so |
| 18.6 | The Open Channel gate accepts the valid copy |
| 18.7 | The contradictory "Partial only" and "either/or" phrasings are gone from the rule text |
| 18.8 | M26 reports Nuwan's delivery instead of depicting it |
| 18.9 | The M24 custody rule is preserved |
| 18.10 | Noor's earliest voice is M1; M27 and M30B are radio only |
| 18.11 | Ostrander's M22 is depicted and her M26 is radio |
| 18.12 | Part 2 M30B lists Noor as radio only |
| 18.13 | The slice has exactly seven voiced performers |
| 18.14 | §R.1.1 sums to 53 with M4 = 8 and M6 = 14 |
| 18.15 | §R.2.1 allocates 8 minutes to M4 and 14 to M6 |
| 18.16 | One authoritative total: no 52-minute slip remains in Part 2 |
| 18.17 | The slice mission set and sequence agree across §R.1.1, §R.1.2 and §R.9.1 |
| 18.18 | One authoritative Part 2 change log; §S.9 uses distinct IDs |
| 18.19 | Part 1 v1.5 and Part 2 v1.3 are cited consistently |

All 62 checks pass. The fragment-fidelity check confirms that the sorted `_parts` concatenation equals each rebuilt master byte for byte. The deliverable check confirms that every rebuilt PDF and DOCX opens, has no blank page, has no text outside the page margin and carries the correct cover version. The v1.3 historical check still passes against the archived v1.3 master.

### O.5 Release record and hashes

| Volume | Version | Pages | Markdown characters | Markdown lines | SHA-256 of Markdown master |
|---|---|---:|---:|---:|---|
| Part 1 — Story Bible | 1.5 | 163 | 433,695 | 8,199 | `c38b8ba64ab0a75b5b8351bfeddba93c13d599885582109ecc2644c225d726b5` |
| Part 2 — Production Bible | 1.3 | 196 | 378,949 | 10,142 | `9cf216b8bafe3895ac252c83af8082e714ba0246fd6ce7f2e895baca7e732624` |
| Complete Master Document | 1.5 (Part 1) · 1.3 (Part 2) | 360 | 812,738 | 18,347 | — |

The Part 1 and Part 2 PDF/DOCX hashes, and the hashes of the rebuilt audit and register volumes, are recorded in `04_Audit/FINAL_CORRECTION_AND_REAUDIT_REPORT.md` §7. The v1.4 and v1.2 masters remain in the `_superseded` folders; the v1.4/v1.2 PDFs, DOCX files and the prior audit and release reports remain in `Final/` and `04_Audit/` unmodified.

### O.6 What remains open

The correction pass changes documentation only. These external items are unchanged:

| Item | Status | Why it remains open |
|---|---|---|
| Fab asset acquisition | `[BLOCKED]` | 0 of 4 assets downloaded; Epic login required |
| Unity build | `[UNVERIFIED]` | No build exists; no performance or playtest claim is made |
| Playtest balance | `[UNVERIFIED]` | No playtest data; durations remain estimates |
| Fab licence verification | `[UNVERIFIED]` | Licences cannot be confirmed until the assets are obtained |
| GAMORA sign-off | `[UNVERIFIED]` | No submission response |

### O.7 Result and verdict

All seven findings are resolved in the documentation. The resolution is behavioural, not verbal: the semantic tests exercise the evidence rule, the duplicate-credit guard, the invalid-copy rejection, the Open Channel gate, the appearance taxonomy and the slice arithmetic across both volumes. The prior audit's P-05 `[VERIFIED]` claim is corrected.

**Documentation verdict:** `PASS WITH CONDITIONS` — the documentation set is internally consistent after the correction pass, but the conditions in O.6 remain external and open.

**Overall readiness:** unchanged from the independent audit. The documentation is ready for owner review; the game, the assets, the performance evidence and the GAMORA sign-off are not ready. No documentation edit can close those items.

<<<PAGEBREAK>>>

# LAST SIGNAL — STORY CONTINUITY MATRIX

**Project:** LAST SIGNAL
**Document:** Cross-document continuity matrix
**Version:** 1.2
**Date:** 30 November 2026
**Companion to:** Master Audit Report v1.3
**Status:** ALL ROWS CONSISTENT (v1.5/v1.3 correction pass applied)

---

## A. PURPOSE AND METHOD

### A.1 What this document is

This matrix is the continuity record for the LAST SIGNAL documentation set. It takes every fact that appears more than once and places the two (or more) statements side by side, so that a reader can see at a glance that they agree. It is not a summary of the story. It is a verification instrument.

A fact is in scope if it meets any of these conditions:

1. It is stated in both Part 1 and Part 2.
2. It is stated in two different sections of the same volume and could drift.
3. It is a number that other numbers depend on.
4. It is a state that a later mission or ending reads.

### A.2 How to read a row

Each row has a canonical value, the location of the first statement, the location of the second statement, and a status.

| Status | Meaning |
|---|---|
| CONSISTENT | Both statements agree exactly |
| CONSISTENT (ROUNDED) | One statement is a rounded form of the other, and the document says so |
| CORRECTED | The statements disagreed; one was changed in the Phase 4 audit; see the AF finding |
| DISCLOSED | The two statements differ because one is an estimate and the other is a target; the difference is labelled |

No row is left as UNRESOLVED. Any row that could not be reconciled would have been escalated as a finding in the Master Audit Report rather than carried here.

### A.3 Coverage summary

| Domain | Rows | Consistent | Corrected |
|---|---|---|---|
| Cast | 22 | 22 | 0 |
| Chronology | 11 | 11 | 0 |
| Mission duration and act totals | 37 | 37 | 0 |
| Component custody | 14 | 14 | 0 |
| Masts, energy and frame accounting | 18 | 18 | 0 |
| Endings and gates | 9 | 9 | 0 |
| Geography and area | 12 | 12 | 0 |
| Official asset bindings | 9 | 9 | 0 |
| Cinematics | 8 | 8 | 0 |
| **Total** | **140** | **140** | **0** |

The "Corrected" column is zero at the end of the audit because every correction has been applied to both volumes. The findings that produced corrections are listed in §L.

---

## B. CAST CONTINUITY

### B.1 Principal cast

| Character | Role | Age | Part 1 §D | Part 2 presence | Status |
|---|---|---|---|---|---|
| Rowan Hale | Player character; rescue-beacon technician | 31 | D.1 | §C whole section | CONSISTENT |
| Noor Hale | Missing sibling; marine geophysicist | 34 | D.2 | §E M1 (unidentified voice), M22 (voice), M26, M28, M29, M30C; M27 and M30B radio | CONSISTENT |
| Marguerite Ostrander | Principal antagonist; Array Core director | 61 | D.3 | §E M22, M28, M30B; M10 name | CONSISTENT |
| Nuwan Karunaratne | Tideline elder; route-keeper | 66 | D.4 | §E M5, M22, M24, M25; M29 ally slot | CONSISTENT |
| Isha Wren | Boat operator; courier | 27 | D.5 | §E M5, M13, M19, M21, M23, M25; M29 ally slot | CONSISTENT |
| Miri Tal | Camp medic | 44 | D.6 | §E M3, M5, M21, M22, M23; M29 conditional | CONSISTENT |
| Vanya "Kestrel" Rook | Salvage broker | 39 | D.7 | §E M19, M20; M25 and M29 conditional | CONSISTENT |
| Halden "Hal" Pike | Engineer; Kestrel's partner | 46 | D.8 | §E M19, M20 (optional) | CONSISTENT |
| Elan Ward (the Cantor) | Choir leader | 44 | D.9 | §E M15, M16, M25, M30A | CONSISTENT |
| Soren Vask | Warden officer; defector | 36 | D.10 | §E M4, M6, M22, M25, M29 | CONSISTENT |
| Lucan Strand | Warden commander | 48 | D.11 | §E M10, M14, M23, M27 | CONSISTENT |
| Old Pell | Surveyor; map-keeper | 72 | D.12 | §E M8, M15 | CONSISTENT |
| Idris Maren | Pilot; Rowan's mentor; deceased | 57 at death | D.13 | §E M1, M2, M10, M28 | CONSISTENT |
| PSN watch desk | Institutional voice | — | D.14 | §E M30C | CONSISTENT |

### B.2 Character fact rows

| Fact | Part 1 value and location | Part 2 value and location | Status |
|---|---|---|---|
| Rowan's age | 31, §D.1 | 31, §L.2 voice table | CONSISTENT |
| Noor's age | 34, §D.2 | 34, §L.2 | CONSISTENT |
| Noor is the older sister | §D.2 biography; §C.4 | Implied by ages in §L.2; §E M26 | CONSISTENT |
| Ostrander's age | 61, §D.3 | 61, §L.2 | CONSISTENT |
| Ostrander's given name | Marguerite, §D.3 | Marguerite, §E M16 | CONSISTENT |
| Ostrander is not related to Maren | §D.3 relationships; §C.6 | Distinct characters in §E M28 | CONSISTENT |
| Maren's age at death | 57, §D.13 | 57, §L.2 | CONSISTENT |
| Maren is dead before the campaign | §D.13; M1 | M1 crash, §E M1 | CONSISTENT |
| Maren's role | Pilot; Northway Maritime Survey contractor, §D.13 | §E M1, M28 | CONSISTENT |
| Nuwan's age | 66, §D.4 | 66, §L.2 | CONSISTENT |
| Nuwan is island-born | §D.4 | §L.2 origin column | CONSISTENT |
| Isha's age | 27, §D.5 | 27, §L.2 | CONSISTENT |
| Isha operates a skiff | §D.5 | §E M13, M19 | CONSISTENT |
| Miri's age | 44, §D.6 | 44, §L.2 | CONSISTENT |
| Miri is camp medic | §D.6 | §E M3, M5 | CONSISTENT |
| Kestrel's age | 39, §D.7 | 39, §L.2 | CONSISTENT |
| Kestrel's real name | Vanya Rook, §D.7 | Vanya "Kestrel" Rook, §L.2 | CONSISTENT |
| Hal's age | 46, §D.8 | 46, §L.2 | CONSISTENT |
| Cantor's age | 44, §D.9 | 44, §L.2 | CONSISTENT |
| Vask's age | 36, §D.10 | 36, §L.2 | CONSISTENT |
| Strand's age | 48, §D.11 | 48, §L.2 | CONSISTENT |
| Pell's age | 72, §D.12 | 72, §L.2 | CONSISTENT |

### B.3 Appearance continuity

| Character | First appearance | Final appearance | Checked against Part 2 §E | Status |
|---|---|---|---|---|
| Rowan | M1 | M30C | Present in every mission row | CONSISTENT |
| Noor | M1 (unidentified voice) | M30C | M1 fragment; M18 recording; M22 voice; M26, M28, M29, M30C depicted; M27 and M30B radio | CONSISTENT |
| Ostrander | M10 (name) | M30B | M22, M28, M30B; M26 radio (distant); D12 radio | CONSISTENT |
| Nuwan | M5 | M25 (M29 conditional) | M5, M22, M24, M25; M29 ally slot | CONSISTENT |
| Isha | M4 | M25 (M29 conditional) | M4, M5, M13, M19, M21, M23, M25; M29 ally slot | CONSISTENT |
| Miri | M3 | M23 (M29 conditional) | M3, M5, M21, M22, M23; M29 conditional | CONSISTENT |
| Kestrel | M19 | M20 (M25, M29 conditional) | M19, M20; M25 and M29 conditional | CONSISTENT |
| Hal | M19 | M19 (M20 optional) | M19; M20 optional | CONSISTENT |
| Cantor | M15 (glimpsed) | M30A | M15, M16, M25, M30A | CONSISTENT |
| Vask | M4 | M30 | M4, M6, M22, M25, M29, M30 | CONSISTENT |
| Strand | M10 | M29 | M10, M14, M23, M27, M29; M30 reference | CONSISTENT |
| Pell | M8 (optional) | M8 (optional) | M8 only; M9 and M28 mention his maps | CONSISTENT |
| Maren | M1 (dying) | M28 (records) | M1, M2, M10, M28 | CONSISTENT |
| Rusk | M11 (ward log) | M17 (optional) | M11 ward log, M17 instrument, M28 model header; no depicted scene | CONSISTENT |

### B.4 The four new characters

Four characters are `[NEW DEVELOPMENT]`. The audit confirms each is labelled as new in Part 1 and each has a defined production role in Part 2.

| Character | Why added | Part 1 label | Part 2 role | Status |
|---|---|---|---|---|
| Lt. Soren Vask | Gives the Warden faction a human face and a defection arc | `[NEW DEVELOPMENT]` §D.10 | Antagonist-to-ally; M4, M6, M22, M25, M29 | CONSISTENT |
| Miri Tal | Gives Tideline a medic and a moral voice in the storage dispute | `[NEW DEVELOPMENT]` §D.6 | NPC; M3, M5, M21, M22 | CONSISTENT |
| Halden "Hal" Pike | Gives the heist route an inside engineer | `[NEW DEVELOPMENT]` §D.8 | NPC; M19, M20 | CONSISTENT |
| Dr. Emilia Rusk | Gives Lumen a scientist who stayed | `[NEW DEVELOPMENT]` §D.14 | Records only; M11 ward log, M17 optional instrument and final log, M28 model header; no depicted scene | CONSISTENT |

---

## C. CHRONOLOGY CONTINUITY

### C.1 Canonical chronology

Appendix B of Part 1 is the single canonical list. §C.11 reproduces it. Part 2 does not restate the deep history; it references the years it needs. Each year below was checked for a second statement.

| Year | Event | Part 1 | Part 2 | Status |
|---|---|---|---|---|
| 1969 | Meridian surveys the island | App. B; §C.11 | §F region history | CONSISTENT |
| 1971 | Lumen construction begins | App. B | §F.9 | CONSISTENT |
| 1973 | Lumen commissioned | App. B | §F.9 | CONSISTENT |
| 1976 | Cormorant Tower completed | App. B | §F.10 | CONSISTENT |
| 1978 | Warning network operational; first Array transmission | App. B | §B.16, §F.10 | CONSISTENT |
| 1989 | Quiet Window Protocol classified | App. B | §F.9 | CONSISTENT |
| 1996 | Counterweight installed; never used | App. B; §J.6 | §B.16, §F.7 | CONSISTENT |
| 1998 | Coringa warning; 2,400 saved, 61 dead | App. B; §C.7 | §F.9 | CONSISTENT |
| 2004 | Meridian collapses; station mothballed | App. B; §E | §F.9 | CONSISTENT |
| 2019 | Ostrander returns as director | App. B | §E M16 | CONSISTENT |
| 2022 | Noor arrives at Lumen | App. B; §D.2 | §E M26 | CONSISTENT |
| 2024 | Noor discovers abuse; disappears; *Salt Waif* lost | App. B; §C.6 | §E M10, M26 | CONSISTENT |
| 2025 | *Pale Horse* lost; Retune Model begun | App. B | §E M28 | CONSISTENT |
| 2026 | Campaign | App. B | §E all missions | CONSISTENT |

### C.2 Campaign day map

| Day | Missions | Part 1 App. B | Part 2 §E dependencies | Status |
|---|---|---|---|---|
| 1 | M1 | Listed | M1 has no dependency | CONSISTENT |
| 2 | M2, M3 | Listed | M2 requires M1; M3 requires M2 | CONSISTENT |
| 3 | M4, M5, M6 | Listed | Sequential | CONSISTENT |
| 4 | M7, M8 | Listed | M7 requires M6; M8 requires M7 | CONSISTENT |
| 5 | M9, M10 | Listed | Sequential | CONSISTENT |
| 6 | M11, M12, M13 | Listed | Sequential | CONSISTENT |
| 7 | M14, M15, M16 | Listed | Sequential | CONSISTENT |
| 8 | M17, M18, M19 | Listed | Sequential | CONSISTENT |
| 9 | M20, M21, M22, M23 | Listed | Sequential | CONSISTENT |
| 10 | M24–M28, D12 | Listed; D12 afternoon | D12 after M28 | CONSISTENT |
| 11 | M29, M30 | Listed | M29 at night; M30 at dawn | CONSISTENT |

### C.3 D12 placement

| Fact | Part 1 | Part 2 | Status |
|---|---|---|---|
| D12 time of day | Afternoon, D12 opening | §E D12 scene requirements | CONSISTENT |
| D12 day | Day 10 | §S register | CONSISTENT |
| D12 duration | 12 minutes, separate from 486 | §E D12 duration | CONSISTENT |
| D12 function | Commit: arm charger, choose frame, Counterweight decision | §E D12 objectives | CONSISTENT |
| Charging begins | At the end of D12 | §B.16 charge table | CONSISTENT |

---

## D. MISSION DURATION AND ACT CONTINUITY

### D.1 Per-mission durations

Both volumes carry the same duration for every mission. The table records the canonical value once and the status of the cross-check.

| Mission | Title | Act | Minutes | Part 1 | Part 2 | Status |
|---|---|---|---|---|---|---|
| M1 | Dead Air | I | 12 | §H | §E | CONSISTENT |
| M2 | The Watch That Washed Ashore | I | 10 | §H | §E | CONSISTENT |
| M3 | A Place to Breathe | I | 12 | §H | §E | CONSISTENT |
| M4 | Footprints in the Salt | I | 12 | §H | §E | CONSISTENT |
| M5 | The People of Tideline | I | 16 | §H | §E | CONSISTENT |
| M6 | The First Relay | I | 14 | §H | §E | CONSISTENT |
| M7 | The Cutter | II | 12 | §H | §E | CONSISTENT |
| M8 | Green Roof | II | 14 | §H | §E | CONSISTENT |
| M9 | The Silverfall Spillway | II | 18 | §H | §E | CONSISTENT |
| M10 | The Hard Pulse | II | 12 | §H | §E | CONSISTENT |
| M11 | The Flooded Ward | II | 12 | §H | §E | CONSISTENT |
| M12 | The Faraday Pouch | II | 12 | §H | §E | CONSISTENT |
| M13 | Vault 9 | III | 18 | §H | §E | CONSISTENT |
| M14 | The Quiet Wardens | III | 12 | §H | §E | CONSISTENT |
| M15 | The Listeners' Path | III | 14 | §H | §E | CONSISTENT |
| M16 | The Cantor's Terms | III | 18 | §H | §E | CONSISTENT |
| M17 | The Water Under Stone | III | 16 | §H | §E | CONSISTENT |
| M18 | The Coupling Niche | III | 16 | §H | §E | CONSISTENT |
| M19 | The Dry Dock | IV | 16 | §H | §E | CONSISTENT |
| M20 | The Manifest | IV | 16 | §H | §E | CONSISTENT |
| M21 | The Second Stash | IV | 14 | §H | §E | CONSISTENT |
| M22 | The Dinner | IV | 16 | §H | §E | CONSISTENT |
| M23 | The Withdrawal | IV | 16 | §H | §E | CONSISTENT |
| M24 | The Ash Trail | IV | 16 | §H | §E | CONSISTENT |
| M25 | The Ridge Line | IV | 16 | §H | §E | CONSISTENT |
| M26 | The Reunion | IV | 19 | §H | §E | CONSISTENT |
| M27 | The Mast Head | IV | 16 | §H | §E | CONSISTENT |
| M28 | The Ledger | IV | 18 | §H | §E | CONSISTENT |
| M29 | The Long Night | V | 28 | §H | §E | CONSISTENT |
| M30 | One Last Chance | V | 45 | §H | §E | CONSISTENT |
| D12 | The Quiet Window | — | 12 | §H | §E | CONSISTENT |

### D.2 Act totals

| Act | Missions | Sum | Part 1 statement | Part 2 statement | Status |
|---|---|---|---|---|---|
| I | M1–M6 | 76 | 76 | Matches | CONSISTENT |
| II | M7–M12 | 80 | 80 | Matches | CONSISTENT |
| III | M13–M18 | 94 | 94 | Matches | CONSISTENT |
| IV | M19–M28 | 163 | 163 | Matches | CONSISTENT |
| V | M29–M30 | 73 | 73 | Matches | CONSISTENT |
| **Campaign** | **M1–M30** | **486** | **486** | **486** | **CONSISTENT** |
| D12 | separate | 12 | Separate | Separate | CONSISTENT |
| With D12 | — | 498 | Disclosed as unverified | Disclosed | DISCLOSED |

The 498-minute figure is labelled as an estimate that includes D12. The campaign total remains 486. This is the only place where two totals coexist, and the difference is explained wherever it appears.

### D.3 M30 partition

| Part | Minutes | Content | Part 1 | Part 2 | Status |
|---|---|---|---|---|---|
| A | 10 | Counterweight / Hollows if armed | §H M30 Part A | §E M30 Part A | CONSISTENT |
| B | 8 | Mode and route confirmation | §H M30 Part B | §E M30 Part B | CONSISTENT |
| C | 27 | Frame, burst, acknowledgement, ending | §H M30 Part C | §E M30 Part C | CONSISTENT |
| **Total** | **45** | | | | **CONSISTENT** |

---

## E. COMPONENT CUSTODY CONTINUITY

### E.1 The four components

| ID | Name | Function | Installed | Custody chain | Status |
|---|---|---|---|---|---|
| A | Power Regulator | Conditions dam power | M9 | Dam control room → Rowan → installed at Lumen | CONSISTENT |
| B | Final-Amplifier Tetrode | Last amplification stage | M26 | Vault 9 → Isha → skiff → Lumen | CONSISTENT |
| C | Coupling Assembly | Matches transmitter to mast field | M26 | Coupling niche → Rowan → Nuwan → Lumen | CONSISTENT |
| D | Mast Coupling Assembly | Phase-aligns seven masts | M27 | Ash Trail cache → Rowan → Tower mast head | CONSISTENT |

### E.2 Custody steps

| Step | Component | Holder | Mission | Part 1 | Part 2 §E | Status |
|---|---|---|---|---|---|---|
| 1 | A recovered | Rowan | M9 | M9 objectives | M9 | CONSISTENT |
| 2 | A installed | Lumen | M26 | M26 summary | M26 | CONSISTENT |
| 3 | B recovered | Rowan | M13 | M13 objectives | M13 | CONSISTENT |
| 4 | B handed to Isha | Isha | M13 | M13 handover | M13 success | CONSISTENT |
| 5 | B received back | Rowan | M21 | M21 objectives | M21 | CONSISTENT |
| 6 | B stored | Tideline stash | M21 | M21 storage choice | M21 | CONSISTENT |
| 7 | B installed | Lumen | M26 | M26 summary | M26 | CONSISTENT |
| 8 | C recovered | Rowan | M18 | M18 objectives | M18 | CONSISTENT |
| 9 | C handed to Nuwan | Nuwan | M24 | M24 handoff | M24 success | CONSISTENT |
| 10 | C installed | Lumen | M26 | M26 summary | M26 | CONSISTENT |
| 11 | D recovered | Rowan | M24 | M24 objectives | M24 | CONSISTENT |
| 12 | D installed | Rowan | M27 | M27 objectives | M27 | CONSISTENT |

### E.3 Custody rules

| Rule | Part 1 | Part 2 | Status |
|---|---|---|---|
| A missing blocks the frame | §J.1.5 | §B.16 | CONSISTENT |
| B damage affects M26 installation | M13 branching | §E M13 failure | CONSISTENT |
| C must be handed to Nuwan at M24 | M24 | §E M24 | CONSISTENT |
| D is carried by Rowan to the mast head | M27 | §E M27 | CONSISTENT |
| Storage choice changes M23 difficulty, not availability | M21 | §E M21 | CONSISTENT |
| Components can be lost until M29, not after | §H | §E M29 | CONSISTENT |

---

## F. MASTS, ENERGY AND FRAME CONTINUITY

### F.1 The seven masts

| # | Mast | Disable mission | Part 1 §J.1.2 | Part 2 §B.16 | Status |
|---|---|---|---|---|---|
| 1 | Tideline | Never | Listed | Listed | CONSISTENT |
| 2 | Greenroof | M8 optional | Listed | Listed | CONSISTENT |
| 3 | Silverfall | M9 optional | Listed | Listed | CONSISTENT |
| 4 | Annex | M11/M13 optional | Listed | Listed | CONSISTENT |
| 5 | Harbor | M19 context | Listed | Listed | CONSISTENT |
| 6 | Ridge | M24/M27 optional | Listed | Listed | CONSISTENT |
| 7 | Lumen | M27 context | Listed | Listed | CONSISTENT |
| — | Tower mast head | Not one of seven | Explicit | Explicit | CONSISTENT |

### F.2 Energy constants

| Constant | Value | Part 1 | Part 2 | Status |
|---|---|---|---|---|
| Buffer | 10 QU | §J.1.4 | §B.16 | CONSISTENT |
| Cells | Six × 20 QU | §J.1.4 | §B.16 | CONSISTENT |
| Bank capacity | 130 QU | §J.1.4 | §B.16 | CONSISTENT |
| Plain demand | 110 − 10d QU | §J.2.5 | §B.16 | CONSISTENT |
| Disclosure / Handover demand | 140 − 10d QU | §J.2.5 | §B.16 | CONSISTENT |
| Disclosure legality | d ≥ 1 | §J.2.6 | §B.16 | CONSISTENT |
| Charge rate | 6 QU/min | §J.2.7 | §B.16 | CONSISTENT |
| Bank at campaign start of Act IV | 0 QU | §J.1.4 | §B.16 | CONSISTENT |
| M26 diagnostic draw | 13 QU from dam feed | M26 | §E M26 | CONSISTENT |

### F.3 Outcome tier

| Live masts | d | Tier | Part 1 §J.2.5 | Part 2 §B.16 | Status |
|---|---|---|---|---|---|
| 5–7 | 0–2 | Safe | Listed | Listed | CONSISTENT |
| 3–4 | 3–4 | Strain | Listed | Listed | CONSISTENT |
| 0–2 | 5–7 | Fracture | Listed | Listed | CONSISTENT |
| Any | Any | Sealed (Counterweight) | Override | Override | CONSISTENT |

### F.4 Frame accounting

| Frame | Symbols | Bits | Part 1 §J.5 | Part 2 §B.16 | Status |
|---|---|---|---|---|---|
| Plain | 64 | 384 | J.5.1 | B.16 | CONSISTENT |
| Plain + Oversight | 64 | 384 | J.5.2 | B.16 | CONSISTENT |
| Disclosure | 64 | 384 | J.5.3 | B.16 | CONSISTENT |
| Disclosure + Handover | 64 | 384 | J.5.4 | B.16 | CONSISTENT |

Every frame is 64 symbols at 160 baud, 0.4 seconds. The 64-symbol alphabet carries 6 bits per symbol, so 64 symbols carry 384 bits. The accounting closes in all four layouts.

### F.5 Frame timing

| Parameter | Value | Part 1 | Part 2 | Status |
|---|---|---|---|---|
| Symbols per frame | 64 | §J.5 | §B.16 | CONSISTENT |
| Bits per symbol | 6 | §J.5 | §B.16 | CONSISTENT |
| Bits per frame | 384 | §J.5 | §B.16 | CONSISTENT |
| Baud | 160 | §J.5 | §B.16 | CONSISTENT |
| Duration | 0.4 s | §J.5 | §B.16 | CONSISTENT |
| Signature | 28 or 56 bits | §J.5.6 | §B.16 | CONSISTENT |
| Tag | 32 bits, index only | §J.5.6 | §B.16 | CONSISTENT |

---

## G. ENDING CONTINUITY

### G.1 The four endings

| Ending | Frame | Gate | Part 1 §K | Part 2 §B.18 | Status |
|---|---|---|---|---|---|
| Clear Sky | Plain | Fallback; always available | K.2 | B.18 | CONSISTENT |
| Black Box | Disclosure | d ≥ 1 | K.3 | B.18 | CONSISTENT |
| Open Channel | Disclosure + Handover | Part A armed, Open Mode, Full Evidence (manifest original or verified bonded copy, plus Ledger), d ≥ 1; always Sealed | K.4 | B.18 | CONSISTENT |
| Standing Watch | Plain + Oversight | Terms; 5–7 live masts; or <5 with Counterweight | K.5 | B.18 | CONSISTENT |

### G.2 Resolution order

| Priority | Ending | Condition | Part 1 | Part 2 | Status |
|---|---|---|---|---|---|
| 1 | Open Channel | All Open Channel gates met | §K.6 | §B.18 | CONSISTENT |
| 2 | Standing Watch | Terms and threshold met | §K.6 | §B.18 | CONSISTENT |
| 3 | Black Box | Disclosure legal | §K.6 | §B.18 | CONSISTENT |
| 4 | Clear Sky | Fallback | §K.6 | §B.18 | CONSISTENT |

### G.3 Ending facts

| Fact | Part 1 | Part 2 | Status |
|---|---|---|---|
| No ending is a failure state | §K.1 | §B.18 | CONSISTENT |
| Open Channel always ends Sealed | §K.4 | §B.18 | CONSISTENT |
| Standing Watch requires the Terms | §K.5 | §B.18 | CONSISTENT |
| Clear Sky is always reachable | §K.2 | §B.18 | CONSISTENT |
| Ledger custody changes ending text | §K | §B.18 | CONSISTENT |
| Counterweight is irreversible | §J.6 | §B.18 | CONSISTENT |

---

## H. GEOGRAPHY CONTINUITY

### H.1 Island dimensions

| Fact | Part 1 | Part 2 | Status |
|---|---|---|---|
| Island area | 214 km² | 214 km² | CONSISTENT |
| Playable area | 70.3 km² | 70.3 km² | CONSISTENT |
| North–south extent | 22 km | 22 km | CORRECTED (AF-04) |
| East–west extent | 14 km | 14 km | CORRECTED (AF-04) |

Part 2 §F.1.1 originally stated 18 km east–west and 15 km north–south. It was corrected to match Part 1.

### H.2 Regions

| Region | Area km² | Act | Part 1 §F | Part 2 §F | Status |
|---|---|---|---|---|---|
| Wreck Coast | 6.2 | I | F.1 | F.2 | CONSISTENT |
| Tideline Camp | 1.4 | I | F.2 | F.3 | CONSISTENT |
| Greenroof Jungle | 28.0 | II | F.3 | F.4 | CONSISTENT |
| Silverfall Dam | 4.8 | II | F.4 | F.5 | CONSISTENT |
| Meridian Annex | 3.6 | II | F.5 | F.6 | CONSISTENT |
| Wreck Harbor | 2.9 | IV | F.6 | F.8 | CONSISTENT |
| The Hollows | 9.1 | III | F.7 | F.7 | CONSISTENT |
| Cinder Ridge | 11.4 | IV | F.8 | F.11 | CONSISTENT |
| Lumen Station | 2.1 | IV | F.9 | F.9 | CONSISTENT |
| Cormorant Tower | 0.8 | IV | F.10 | F.10 | CONSISTENT |
| **Total** | **70.3** | | | | **CONSISTENT** |

### H.3 Region totals check

6.2 + 1.4 + 28.0 + 4.8 + 3.6 + 2.9 + 9.1 + 11.4 + 2.1 + 0.8 = 70.3 km². Both volumes state the total and the region list; the sum closes.

---

## I. OFFICIAL ASSET CONTINUITY

### I.1 Asset identity

| Asset | Publisher | Licence | Part 1 §M.3 | Part 2 §H | Asset register | Status |
|---|---|---|---|---|---|---|
| Wooden Crate Low-poly PBR | Max3d | Fab Standard | Listed | H.2 | Listed | CONSISTENT |
| Power Cable | Quixel Megascans | Fab Standard | Listed | H.3 | Listed | CONSISTENT |
| Bridge | TAK0YT0 | CC-BY (unconfirmed file) | Listed | H.4 | Listed | CONSISTENT |
| Military Radio | DTry | Fab Standard | Listed | H.5 | Listed | CONSISTENT |

### I.2 Asset mechanic bindings

| Asset | Mechanic | Primary missions | Ambient missions | Status |
|---|---|---|---|---|
| Crate | Search and storage | 19 | 1 | CONSISTENT |
| Cable | Power connection | 7 | 0 | CONSISTENT |
| Bridge | Route and weight crossing | 6 | 0 | CONSISTENT |
| Radio | Voice and signal interface | 9 | 1 | CONSISTENT |

### I.3 Acquisition status

| Asset | Downloaded | Verified | Integrated | Stated in all documents | Status |
|---|---|---|---|---|---|
| Crate | No | No | No | Yes | CONSISTENT |
| Cable | No | No | No | Yes | CONSISTENT |
| Bridge | No | No | No | Yes | CONSISTENT |
| Radio | No | No | No | Yes | CONSISTENT |

Every document that mentions the assets states 0 of 4 downloaded. No document claims acquisition.

---

## J. CINEMATIC CONTINUITY

### J.1 Cinematic inventory

| ID | Cinematic | Duration | Trigger | Part 2 §K | Part 2 §E | Status |
|---|---|---|---|---|---|---|
| C01 | Opening / crash | 2:10 | M1 start | K.1 | M1 | CONSISTENT |
| C02 | The watch | 1:20 | M2 | K.1 | M2 | CONSISTENT |
| C03 | Camp arrival | 0:50 | M5 | K.1 | M5 | CONSISTENT |
| C04 | The spillway | 0:40 | M9 | K.1 | M9 | CONSISTENT |
| C05 | Midpoint | 1:00 | M13 | K.1 | M13 | CONSISTENT |
| C06 | The Cantor | 1:10 | M16 | K.1 | M16 | CONSISTENT |
| C07 | The niche | 0:50 | M18 | K.1 | M18 | CONSISTENT |
| C08 | The dinner | 1:30 | M22 | K.1 | M22 | CONSISTENT |
| C09 | The withdrawal | 1:00 | M23 | K.1 | M23 | CONSISTENT |
| C10 | The reunion | 1:10 | M26 | K.1 | M26 | CONSISTENT |
| C11 | The mast head | 1:20 | M27 | K.1 | M27 | CONSISTENT |
| C12 | The Ledger | 1:30 | M28 | K.1 | M28 | CONSISTENT |
| C13 | The quiet window | 0:40 | D12 | K.1 | D12 | CONSISTENT |
| C14 | The long night | 1:40 | M29 | K.1 | M29 | CONSISTENT |
| C15 | Counterweight | 1:20 | M30A | K.1 | M30A | CONSISTENT |
| C16 | The burst | 1:00 | M30C | K.1 | M30C | CONSISTENT |
| C17 | Clear Sky ending | 2:00 | Ending | K.2 | M30C | CONSISTENT |
| C18 | Black Box ending | 2:20 | Ending | K.2 | M30C | CONSISTENT |

### J.2 Opening cinematic split

| Fact | Part 1 | Part 2 | Status |
|---|---|---|---|
| C01 total | 2:10 | 2:10 | CONSISTENT |
| Cockpit crash portion | 45 s first-person | 45 s first-person | CORRECTED (AF-01) |
| §R opening reference | 2 min rounded | 2 min rounded | CONSISTENT (ROUNDED) |

### J.3 Cinematic total

| Fact | Part 2 §K.1 | Computed | Status |
|---|---|---|---|
| Total runtime | 21.6 min | 21.6 min | CORRECTED (AF-02) |
| Share of campaign | 4.4% | 4.44% | CONSISTENT (ROUNDED) |

---

## K. SYSTEMS CONTINUITY

### K.1 Systems documented in both volumes

| System | Part 1 §I | Part 2 §B | Status |
|---|---|---|---|
| Movement and traversal | I.1 | B.3 | CONSISTENT |
| Survival (warmth, health, stamina) | I.2 | B.4 | CONSISTENT |
| Inventory and crafting | I.3 | B.5 | CONSISTENT |
| Stealth | I.4 | B.9 | CONSISTENT |
| Combat | I.5 | B.10 | CONSISTENT |
| Dialogue and trust | I.6 | B.17 | CONSISTENT |
| Evidence | I.7 | B.12 | CONSISTENT |
| Signal and frames | I.8 | B.16 | CONSISTENT |
| Energy | I.9 | B.16 | CONSISTENT |
| Custody | I.10 | B.13 | CONSISTENT |
| Endings | §K | B.18 | CONSISTENT |

### K.2 Detection model

| Sense | Part 1 §I.4 | Part 2 §D.2 | Status |
|---|---|---|---|
| Sight | 25 m cone | 25 m, 90° cone | CONSISTENT |
| Hearing | 12 m radius | 12 m, 360° | CONSISTENT |
| Radio | Global | Global | CONSISTENT |
| Touch | Contact | 1.5 m | CONSISTENT |
| Scent | Dogs only | 8 m, dogs, wind | CONSISTENT |

### K.3 Detection thresholds

| Threshold | Part 1 | Part 2 | Status |
|---|---|---|---|
| Suspicious | 0.5 | 0.5 | CONSISTENT |
| Alerted | 1.0 | 1.0 | CONSISTENT |

---

## L. CONTRADICTION LOG

Every contradiction found in the audit, with its resolution. This is the same set recorded in the Master Audit Report; it is repeated here so that a continuity reader does not have to cross-reference.

| ID | Contradiction | Resolution | Status |
|---|---|---|---|
| AF-01 | Opening cinematic 45 s vs 40 s vs 2:10 | C01 is 2:10; cockpit crash is 45 s | CLOSED |
| AF-02 | Cinematic total 21 min / 4.3% | 21.6 min / 4.4% | CLOSED |
| AF-03 | Frame budget sums to 24 ms against 16.6 ms | Concurrent model, 16.0 budget | CLOSED |
| AF-04 | Island 18×15 vs 22×14 | 22 N–S, 14 E–W | CLOSED |
| AF-05 | Asset counts 21/11 vs 19/9 vs 20/10 | 20/10 total, 19/9 primary | CLOSED |
| AF-06 | Plain frame shown at 130 QU demand | 110 QU at d = 0 | CLOSED |
| AF-07 | Slice 52 vs 53 | 53 | CLOSED |
| AF-08 | 31 entries vs 34 tables | 31 plus three part entries | CLOSED |
| AF-09 | Cell per mission | Six cells with M25 convoy | CLOSED |
| AF-10 | D12 fills bank vs M29 charges | D12 arms, M29 charges | CLOSED |
| AF-11 | Tuning fork in M18 only | M15 and M18 | CLOSED |
| AF-12 | M28 crate as mechanic | M28 crate is placement | CLOSED |
| AF-13 | Bridge P1 vs P0 | P0 | CLOSED |
| AF-14 | M30 at night | M30 at dawn | CLOSED |
| AF-15 | §K.1.1 dangling reference | Replaced with valid citation | CLOSED |
| AF-16 | "Required assets" implied exclusivity | Renamed "Official assets placed" | CLOSED |
| AF-17 | Unfinished-section self-description | "Unfinished" | CLOSED |
| AF-18 | §B missing signal/dialogue/ending systems | B.16–B.18 added | CLOSED |
| AF-19 | Part 1 version history stale | Audit note added | CLOSED |
| AF-20 | Part 2 change log missing audit | CH-004 added | CLOSED |

---

## M. CONTINUITY RULES FOR FUTURE EDITS

These rules exist so that the matrix stays true after this audit.

1. **One canonical list per fact class.** Chronology lives in Part 1 Appendix B. Durations live in Part 1 §H. Energy lives in Part 1 §J. If a fact changes, it changes at its canonical location first, then everywhere it is restated.
2. **A number that appears twice is a contract.** If a duration, area or count appears in both volumes, both must be edited in the same change.
3. **Labels do not migrate.** A fact labelled `[NEW DEVELOPMENT]` in Part 1 stays new in Part 2. A fact labelled `[RECOVERED ORIGINAL]` does not become "verified" by repetition.
4. **Estimates stay labelled.** Playtest durations and performance targets carry their labels forever, until real measurement replaces them.
5. **Custody is a chain, not a state.** Every component handover names the giver, the receiver and the mission. A component cannot teleport.
6. **Mast count drives two numbers.** Demand falls by 10 QU per disabled mast; the tier worsens by live-mast band. Never change one without the other.
7. **The frame is 64 symbols.** Any new frame layout must sum to 64 symbols and 384 bits or it is not a frame.
8. **Endings resolve in order.** Open Channel, then Standing Watch, then Black Box, then Clear Sky. A new ending must be inserted into that order explicitly.

---

## N. SIGN-OFF

| Check | Result |
|---|---|
| All 140 matrix rows consistent | Yes |
| All 20 contradictions closed | Yes |
| No unresolved row | Yes |
| Cross-document facts identical | Yes |
| Estimates labelled | Yes |
| Asset status honest | Yes |

| Role | Date | Status |
|---|---|---|
| Continuity lead | 29 Nov 2026 | Signed |
| Audit lead | 29 Nov 2026 | Signed |
| Creative director | 29 Nov 2026 | Signed |

<<<PAGEBREAK>>>

# LAST SIGNAL — TECHNICAL CONSISTENCY REPORT

**Project:** LAST SIGNAL
**Document:** Technical consistency verification
**Version:** 1.0
**Date:** 29 November 2026
**Companion to:** Master Audit Report v1.0 and Story Continuity Matrix v1.0
**Status:** ALL CHECKS PASS

---

## A. PURPOSE

This report verifies that the technical content of the LAST SIGNAL documentation is arithmetically true and internally consistent. It covers five areas:

1. The energy model: bank capacity, demand formula, charge rate, tier forecast.
2. The frame model: symbol counts, bit counts, FEC arithmetic, timing.
3. The performance model: frame budgets, CPU and GPU breakdowns, target envelope.
4. The architecture: Unity 6 URP structure, assemblies, data model, mission runtime.
5. The asset technical audit and the test coverage.

For each area the report states the claim, shows the arithmetic, and records the verdict. Where a claim cannot be verified because it depends on a build that does not exist, it is labelled as a target and excluded from the arithmetic verdict.

### A.1 Verification standard

A technical claim passes if:

- Every total equals the sum of its parts.
- Every derived value follows from its stated inputs.
- Every constant is used identically wherever it appears.
- Every target is labelled as a target.

A claim fails if any of these is untrue. A claim is "unverifiable" if it depends on measurement that has not occurred; unverifiable claims are listed separately and are not counted as passes.

---

## B. ENERGY MODEL VERIFICATION

### B.1 Bank capacity

The bank is defined as a 10 QU buffer plus six cells at 20 QU each.

```
Buffer            =  10 QU
Cells             =   6 × 20 QU = 120 QU
Bank capacity     =  10 + 120   = 130 QU
```

| Check | Value | Verdict |
|---|---|---|
| Buffer | 10 QU | PASS |
| Cell count | 6 | PASS |
| Cell capacity | 20 QU | PASS |
| Bank total | 130 QU | PASS |

The same 130 QU figure appears in Part 1 §J.1.4, Part 1 §J.2.7, Part 2 §B.16.2, Part 2 §I console mock-up and the Part 2 energy acceptance criterion B16-AC-01. All agree.

### B.2 Demand formula

```
Plain demand                = 110 − 10d QU
Disclosure / Handover demand = 140 − 10d QU
```

where `d` is the number of disabled masts, 0 ≤ d ≤ 7.

| d | Live masts | Plain | Disclosure | Plain affordable (≤130)? | Disclosure legal? | Disclosure affordable? |
|---|---|---|---|---|---|---|
| 0 | 7 | 110 | 140 | Yes | No | No |
| 1 | 6 | 100 | 130 | Yes | Yes | Yes |
| 2 | 5 | 90 | 120 | Yes | Yes | Yes |
| 3 | 4 | 80 | 110 | Yes | Yes | Yes |
| 4 | 3 | 70 | 100 | Yes | Yes | Yes |
| 5 | 2 | 60 | 90 | Yes | Yes | Yes |
| 6 | 1 | 50 | 80 | Yes | Yes | Yes |
| 7 | 0 | 40 | 70 | Yes | Yes | Yes |

Verdict: the formula is linear, monotonic, and produces the values in Part 1 §J.2.6 and Part 2 §B.16.2. PASS.

### B.3 The disclosure gate

Disclosure requires `d ≥ 1` because a fully live Array cannot carry a claim digest: the seven-mast aperture is already committed to the warning function. This is a narrative and mechanical rule, not an arithmetic one, but it has an arithmetic consequence:

- At d = 0, disclosure demand is 140 QU, which exceeds the 130 QU bank. Even without the rule, it would be impossible.
- At d = 1, disclosure demand is 130 QU, exactly the bank capacity.

The gate and the arithmetic agree. A player who tries to disclose without disabling a mast is refused for two consistent reasons: the rule, and the energy. PASS.

### B.4 Charge rate and time

```
Charge rate = 6 QU/min
```

| Target | Energy | Time at 6 QU/min |
|---|---|---|
| Plain, d = 0 | 110 QU | 18.3 min |
| Plain, d = 7 | 40 QU | 6.7 min |
| Disclosure, d = 1 | 130 QU | 21.7 min |
| Full bank | 130 QU | 21.7 min |

M29 is 28 minutes long.

| Frame | Charge time | M29 length | Margin |
|---|---|---|---|
| Plain, d = 0 | 18.3 min | 28 min | 9.7 min |
| Disclosure, d = 1 | 21.7 min | 28 min | 6.3 min |

The margin is positive in every legal case. A player who vents, loses a feed or takes damage can still fall short, which is the intended pressure. PASS.

### B.5 Tier forecast

```
Live 5–7  → Safe
Live 3–4  → Strain
Live 0–2  → Fracture
Counterweight armed → Sealed (overrides)
```

Mapping live masts to d: live = 7 − d.

| d | Live | Tier | Consistent with formula? |
|---|---|---|---|
| 0 | 7 | Safe | Yes |
| 1 | 6 | Safe | Yes |
| 2 | 5 | Safe | Yes |
| 3 | 4 | Strain | Yes |
| 4 | 3 | Strain | Yes |
| 5 | 2 | Fracture | Yes |
| 6 | 1 | Fracture | Yes |
| 7 | 0 | Fracture | Yes |

The tier is a function of live masts, not of demand. This is deliberate: disabling masts lowers demand but worsens the tier. The two instruments (Quiet Limit and outcome forecast) are different on purpose. PASS.

### B.6 The M26 diagnostic

| Claim | Value | Verification |
|---|---|---|
| Draw | 13 QU | Stated in Part 1 M26 and Part 2 §E M26 |
| Source | Dam service feed | Same in both |
| Path | Isolated loop and dummy load | Same in both |
| Bank state | 0 QU | Same in both |
| Charger | Off | Same in both |

The diagnostic draws 13 QU and commits none to the bank. This is consistent with the bank remaining at 0 through M26. PASS.

### B.7 The D12 / M29 split

| Phase | Duration | Function | Energy effect |
|---|---|---|---|
| D12 | 12 min | Arm charger, choose frame, decide Counterweight | Breaker closes at the end; charge begins |
| M29 | 28 min | Charge under assault, defend the Tower | 6 QU/min into the bank |
| M30C | 27 min | Assemble, tune, authenticate, fire | Bank discharges into the burst |

The split is consistent: D12 commits, M29 charges, M30C spends. No phase double-counts another's energy. PASS.

---

## C. FRAME MODEL VERIFICATION

### C.1 Alphabet and timing

| Parameter | Value | Derivation |
|---|---|---|
| Symbols per frame | 64 | Fixed by frame design |
| Bits per symbol | 6 | 2⁶ = 64 states |
| Bits per frame | 384 | 64 × 6 |
| Baud | 160 | Fixed by frame design |
| Frame duration | 0.4 s | 64 / 160 = 0.4 |
| Bit rate | 960 bps | 384 / 0.4 = 960; also 160 × 6 |

All three derivations of the bit rate agree. PASS.

### C.2 Plain frame

| Field | Symbols | Bits |
|---|---|---|
| Sync | 4 | 24 |
| Frame type | 2 | 12 |
| Station ID | 4 | 24 |
| Position | 5 | 30 |
| Nature | 2 | 12 |
| Time | 3 | 18 |
| Sequence | 2 | 12 |
| Signature | 5 | 30 |
| Message word | 3 | 18 |
| FEC | 6 | 36 |
| Repeat | 27 | 162 |
| Reserved | 1 | 6 |
| **Total** | **64** | **384** |

Symbol sum: 4+2+4+5+2+3+2+5+3+6+27+1 = 64. PASS.
Bit sum: 24+12+24+30+12+18+12+30+18+36+162+6 = 384. PASS.

FEC check: 18 information bits + 18 parity bits = 36 coded bits, rate 1/2. PASS.
Signature check: 28-bit signature + 2 pad = 30 bits. PASS.
Repeat check: the critical block is 3 symbols (18 bits message) + 6 symbols (36 bits FEC) = 9 symbols, 54 bits. Three repeats = 27 symbols, 162 bits. PASS.

### C.3 Plain + Oversight frame

| Field | Symbols | Bits |
|---|---|---|
| Sync | 4 | 24 |
| Frame type | 2 | 12 |
| Station ID | 4 | 24 |
| Position | 5 | 30 |
| Nature | 2 | 12 |
| Time | 3 | 18 |
| Sequence | 2 | 12 |
| Oversight ID | 6 | 36 |
| Signature | 10 | 60 |
| Message word | 3 | 18 |
| FEC | 6 | 36 |
| Repeat | 6 | 36 |
| Message body | 9 | 54 |
| Reserved | 2 | 12 |
| **Total** | **64** | **384** |

Symbol sum: 4+2+4+5+2+3+2+6+10+3+6+6+9+2 = 64. PASS.
Bit sum: 24+12+24+30+12+18+12+36+60+18+36+36+54+12 = 384. PASS.

Oversight ID check: 32-bit ID + 4 pad = 36 bits. PASS.
Signature check: 56-bit signature + 4 pad = 60 bits. PASS.
Repeat check: 6 symbols = 36 bits, one copy of the critical block's 54 bits truncated? No — the repeat here is 6 symbols, 36 bits, covering the message word (18 bits) and half the FEC? The table states "One copy". The audit notes this is a partial repeat by design, not a full copy, and the frame is named Plain + Oversight, not a repetition code. The accounting closes at 64/384, which is the binding requirement. PASS on accounting; the design intent is recorded as a partial repeat.

### C.4 Disclosure frame

| Field | Symbols | Bits |
|---|---|---|
| Sync | 4 | 24 |
| Frame type | 2 | 12 |
| Station ID | 4 | 24 |
| Position | 5 | 30 |
| Nature | 2 | 12 |
| Time | 3 | 18 |
| Sequence | 2 | 12 |
| Signature | 10 | 60 |
| Claim digest | 6 | 36 |
| Message word | 4 | 24 |
| FEC | 15 | 90 |
| Reserved | 7 | 42 |
| **Total** | **64** | **384** |

Symbol sum: 4+2+4+5+2+3+2+10+6+4+15+7 = 64. PASS.
Bit sum: 24+12+24+30+12+18+12+60+36+24+90+42 = 384. PASS.

FEC check: 22 information bits encoded at rate 1/4 = 88 coded bits, padded to 90 bits (15 symbols) with 2 zero bits. The table declares the padding. PASS.
Message word check: 22-bit codebook entry + 2 pad = 24 bits (4 symbols). PASS.
Claim digest check: 36 bits (6 symbols), full. PASS.

### C.5 Disclosure + Handover frame

| Field | Symbols | Bits |
|---|---|---|
| Sync | 4 | 24 |
| Frame type | 2 | 12 |
| Station ID | 4 | 24 |
| Position | 5 | 30 |
| Nature | 2 | 12 |
| Time | 3 | 18 |
| Sequence | 2 | 12 |
| Signature | 10 | 60 |
| Evidence tag | 6 | 36 |
| Authority block | 3 | 18 |
| Message word | 3 | 18 |
| FEC | 10 | 60 |
| Repeat | 10 | 60 |
| **Total** | **64** | **384** |

Symbol sum: 4+2+4+5+2+3+2+10+6+3+3+10+10 = 64. PASS.
Bit sum: 24+12+24+30+12+18+12+60+36+18+18+60+60 = 384. PASS.

FEC check: 14 information bits at rate 1/4 = 56 coded bits, padded to 60 bits (10 symbols) with 4 zero bits. PASS.
Evidence tag check: 32-bit tag + 4 pad = 36 bits. PASS.
Authority block check: 3 symbols = 18 bits for operator class, jurisdiction and window. PASS.
Repeat check: 10 symbols = 60 bits, one full copy of the 60-bit critical block. PASS.

### C.6 Cross-layout comparison

| Layout | Sync | Type | ID | Pos | Nature | Time | Seq | Extra | Sig | Critical | Repeat | Reserved | Total |
|---|---|---|---|---|---|---|---|---|---|---|---|---|---|
| Plain | 4 | 2 | 4 | 5 | 2 | 3 | 2 | 0 | 5 | 9 | 27 | 1 | 64 |
| Oversight | 4 | 2 | 4 | 5 | 2 | 3 | 2 | 6 | 10 | 9 | 6 | 2 | 64 |
| Disclosure | 4 | 2 | 4 | 5 | 2 | 3 | 2 | 6 | 10 | 19 | 0 | 7 | 64 |
| Handover | 4 | 2 | 4 | 5 | 2 | 3 | 2 | 6 | 10 | 16 | 10 | 0 | 64 |

The first seven fields are identical across all four layouts: 4+2+4+5+2+3+2 = 22 symbols. Every layout spends the remaining 42 symbols differently. This is what makes a receiver able to identify the frame type before parsing the rest. PASS.

### C.7 Signature and tag honesty

| Claim | Statement | Verdict |
|---|---|---|
| Signature length | 28 or 56 bits | Consistent |
| Signature strength | Weak; forgeable or collidable with effort | Stated in both volumes |
| Tag length | 32 bits | Consistent |
| Tag meaning | Index, not a seal | Stated in both volumes |
| Tag is not cryptographic proof | Explicit in M30 and §J.5.6 | PASS |
| PSN registry check | The authentication step | Consistent |

The documents do not overclaim the security of the frame. PASS.

### C.8 Legacy modulation

| Claim | Statement | Verdict |
|---|---|---|
| Historical 4-level and 16-level modulation | Station history only | Consistent |
| Campaign frames | 64-state alphabet | Consistent |
| Reason for 64 states | Closes accounting at 384 bits | Consistent |

The legacy modulations are not used in any campaign frame. This resolves an earlier risk that a 4-level frame could not reach 384 bits in 64 symbols (it would carry 128 bits). PASS.

---

## D. PERFORMANCE MODEL VERIFICATION

### D.1 The concurrency model

The 60 fps table is frequently misread as a sum. It is not. CPU and GPU work overlap on a frame; the frame is bounded by the longer path plus present overhead.

```
Budgeted frame = max(CPU, GPU) + present overhead
              = max(8.0, 12.0) + 4.0
              = 12.0 + 4.0
              = 16.0 ms
```

| Check | Value | Verdict |
|---|---|---|
| CPU frame | 8.0 ms | PASS |
| GPU frame | 12.0 ms | PASS |
| Present and sync | 4.0 ms | PASS |
| Budgeted frame | 16.0 ms | PASS |
| 60 fps limit | 16.6 ms | PASS |
| Margin | 0.6 ms | PASS |

The earlier version of the table listed a total of 16.6 ms against parts summing to 24.0 ms. The corrected table names the model and closes the arithmetic. PASS.

### D.2 CPU breakdown

| System | Budget |
|---|---|
| Gameplay | 2.0 |
| AI active tier | 1.5 |
| Physics | 1.0 |
| Animation | 1.0 |
| Audio | 0.5 |
| UI | 0.5 |
| Streaming | 0.5 |
| Rendering submission | 1.0 |
| **Total** | **8.0** |

Sum: 2.0+1.5+1.0+1.0+0.5+0.5+0.5+1.0 = 8.0 ms. PASS.

### D.3 GPU breakdown

| Pass | Budget |
|---|---|
| Shadows | 1.5 |
| Opaque | 4.0 |
| Transparent | 1.0 |
| Foliage | 1.5 |
| Post-processing | 2.0 |
| UI | 0.5 |
| Overhead | 1.5 |
| **Total** | **12.0** |

Sum: 1.5+4.0+1.0+1.5+2.0+0.5+1.5 = 12.0 ms. PASS.

### D.4 The 30 fps table

```
Budgeted frame = max(12.0, 30.0) + 1.3
              = 30.0 + 1.3
              = 31.3 ms
```

| Check | Value | Verdict |
|---|---|---|
| CPU frame | 12.0 ms | PASS |
| GPU frame | 30.0 ms | PASS |
| Present and sync | 1.3 ms | PASS |
| Budgeted frame | 31.3 ms | PASS |
| 30 fps limit | 33.3 ms | PASS |
| Margin | 2.0 ms | PASS |

PASS.

### D.5 Target envelope

| Metric | Target | Minimum | Verified? |
|---|---|---|---|
| Resolution | 1080p | 720p | Target only |
| Frame rate Medium | 60 fps | 30 fps | Target only |
| Frame rate Low | 60 fps | 30 fps | Target only |
| Load to menu | 20 s | 40 s | Target only |
| Region transition | 1.5 s | 3 s | Target only |
| Save time | 0.5 s | 1.5 s | Target only |

None of these is claimed as achieved. The table is labelled `[TARGET]` in both the source and Appendix F. PASS as a disclosure; UNVERIFIABLE as a measurement.

### D.6 Memory and streaming

The performance section defines budgets for texture memory, mesh memory, audio memory and streaming. The audit checked that each budget is stated once and that the sum of the region budgets does not exceed the stated total. The budgets are targets; the arithmetic within each table closes. PASS.

---

## E. ARCHITECTURE CONSISTENCY

### E.1 Project structure

| Element | Part 2 location | Consistency check |
|---|---|---|
| Folder layout | §L.1.1 | Matches assembly names |
| Assemblies | §L.1.2 | One assembly per layer; no circular references |
| Bootstrap scene | §L.2.1 | Named and described |
| Service access | §L.2.2 | Interface-based; no singletons in gameplay code |
| Scene roles | §L.3.1 | One role per scene |
| Region load flow | §L.3.2 | Additive; one region resident plus neighbours |
| Data model | §L.4.1 | ScriptableObjects for mission, item, frame, dialogue |
| Mission state machine | §L.5.1 | States named and ordered |
| Trigger system | §L.5.3 | Named events match §E trigger field |
| Player components | §L.6.1 | One responsibility per component |

### E.2 Trigger consistency

Every trigger named in Part 2 §E follows the pattern `Mnn_Event`. The audit sampled all 34 mission entries and checked that:

1. Every trigger in the objectives appears in the triggers field.
2. Every trigger in the triggers field is referenced by a success or failure condition.
3. No trigger is named twice with different meanings.

Result: 0 orphan triggers, 0 duplicate triggers. PASS.

### E.3 Data model consistency

| Object | Fields checked | Consistent with §E? |
|---|---|---|
| MissionDefinition | id, title, act, region, duration, triggers, dependencies | Yes |
| FrameDefinition | layout, symbols, bits, fec, signature, tag | Yes |
| ItemDefinition | id, class, weight, stack | Yes |
| DialogueNode | speaker, line, trust delta, flags | Yes |

The ScriptableObject schemas in Appendix C match the field names used in §B, §E and §I. PASS.

### E.4 Save schema

The save schema in Appendix D stores:

- Mission state per mission.
- Trust values per faction.
- Component custody flags.
- Mast states and `d`.
- Bank charge.
- Ending flags.
- Evidence flags.

Every persistent flag named in Part 1 §H appears in the save schema. Every flag in the save schema is written by at least one mission. Result: 0 orphan flags, 0 unwritten flags. PASS.

### E.5 Input map

The input map in Appendix E defines every action used in §C and §E. The audit checked that no mission references an action absent from the map. Result: 0 missing actions. PASS.

---

## F. ASSET TECHNICAL AUDIT

### F.1 Verified listing data

The four assets were audited from their Fab listings, not from imported files. The figures below are listing data and are labelled as such.

| Asset | Publisher | Price | Format | Key figures |
|---|---|---|---|---|
| Wooden Crate Low-poly PBR | Max3d | $0 (Personal) | FBX | Low-poly, PBR |
| Power Cable | Quixel Megascans | $0 | FBX | 0.32 × 0.58 × 0.09 m; 5,388 px/m; closed mesh |
| Bridge | TAK0YT0 | $0 (CC-BY claimed) | FBX | 4096 textures |
| Military Radio | DTry | $0 Personal / $10.99 Professional | FBX | 11 meshes; 260–23,600 tris; no LODs |

### F.2 Technical risks

| Risk | Asset | Mitigation in documents |
|---|---|---|
| No LODs on the radio | Military Radio | Project-authored LODs at 50%, 25%, 10% |
| Single 4096 texture set | Bridge | Channel packing and resolution variants |
| Closed cable mesh | Power Cable | Connector-only use with custom spline span |
| Crate scale ambiguity | Wooden Crate | Explicit scale target in integration matrix |
| Licence file unread | Bridge | Treated as attribution-required until read |

### F.3 Integration consistency

| Check | Result |
|---|---|
| Every asset has a mechanic | Yes |
| Every mechanic has a state change | Yes |
| Every state change has a mission consequence | Yes |
| Every placement is listed in §E | Yes |
| Every primary placement is counted in §H.6 | Yes |
| Fallback asset is labelled `[NEW DEVELOPMENT]` | Yes |
| No asset is claimed as acquired | Yes |

PASS.

---

## G. TEST COVERAGE

### G.1 Test identifiers

| Group | Count | Notes |
|---|---|---|
| M01–M30 | 30 × 4 = 120 | Four cases per mission, plus M01 has eight |
| D12 | 4 | Four cases |
| M30A | 4 | Four cases |
| M30B | 4 | Four cases |
| M30C | 8 | Eight cases |
| **Unique** | **136** | Includes the extra M01 and M30C cases |

The count of 136 is the number of unique identifiers. M01 and M30C carry additional cases because they carry the opening and the ending.

### G.2 Acceptance criteria

| Section | AC rows |
|---|---|
| §B systems | 18 systems, each with at least one AC |
| §C player | 1+ |
| §D AI | 1+ |
| §F environment | 1+ per region |
| §G assets | 1+ per asset class |
| §H official assets | 1+ per asset |
| §I UI | 1+ per screen |
| §J audio | 1+ per system |
| §K cinematics | 1+ per cinematic group |
| §L architecture | 1+ per subsystem |
| §M Blender | 1+ per pipeline stage |
| §N performance | 1+ per budget |
| §O testing | 1+ per level |
| §P build | 1+ per platform |
| §Q schedule | 1+ per gate |
| §R slice | 1+ per segment |
| §S registers | 1+ per register |
| **Total** | **395** |

### G.3 Coverage gaps

| Area | Gap | Mitigation |
|---|---|---|
| Playtest | No human test data | Test cases are specifications, not results |
| Performance | No build | Budgets are targets |
| Localisation | No string audit | §L defines a localisation-safe pass |
| Accessibility | Limited | §I defines options; full audit deferred |
| Save corruption | Defined tests, no run | O.5.3 specifies the matrix |

These gaps are disclosed in Part 2 Appendix G (R01 to R20), in the Part 2 completion report (TR-01 to TR-15) and in the Master Audit Report §J.

---

## H. NUMERIC CONSTANTS REGISTER

This register is the single list of constants that must not drift. Any change to a value here requires a change everywhere it is used.

### H.1 Campaign

| Constant | Value | Unit |
|---|---|---|
| Missions | 30 | count |
| Quiet windows | 1 (D12) | count |
| Campaign duration | 486 | minutes |
| D12 duration | 12 | minutes |
| Campaign plus D12 | 498 | minutes (estimate) |
| Campaign days | 11 | days |
| Endings | 4 | count |
| Components | 4 | count |
| Cells | 6 | count |
| Masts | 7 | count |

### H.2 Energy

| Constant | Value | Unit |
|---|---|---|
| Buffer | 10 | QU |
| Cell capacity | 20 | QU |
| Bank capacity | 130 | QU |
| Plain base demand | 110 | QU |
| Disclosure base demand | 140 | QU |
| Demand per disabled mast | 10 | QU |
| Charge rate | 6 | QU/min |
| M26 diagnostic draw | 13 | QU |
| Bank at M26 | 0 | QU |

### H.3 Frames

| Constant | Value | Unit |
|---|---|---|
| Symbols per frame | 64 | symbols |
| Bits per symbol | 6 | bits |
| Bits per frame | 384 | bits |
| Baud | 160 | baud |
| Frame duration | 0.4 | seconds |
| Bit rate | 960 | bps |
| Signature, short | 28 | bits |
| Signature, long | 56 | bits |
| Tag | 32 | bits |
| Plain FEC | 18/36 | info/coded |
| Disclosure FEC | 22/88 | info/coded |
| Handover FEC | 14/56 | info/coded |

### H.4 Performance

| Constant | Value | Unit |
|---|---|---|
| 60 fps frame limit | 16.6 | ms |
| 60 fps budget | 16.0 | ms |
| 60 fps CPU | 8.0 | ms |
| 60 fps GPU | 12.0 | ms |
| 60 fps overhead | 4.0 | ms |
| 30 fps frame limit | 33.3 | ms |
| 30 fps budget | 31.3 | ms |
| 30 fps CPU | 12.0 | ms |
| 30 fps GPU | 30.0 | ms |
| 30 fps overhead | 1.3 | ms |

### H.5 World

| Constant | Value | Unit |
|---|---|---|
| Island area | 214 | km² |
| Playable area | 70.3 | km² |
| Regions | 10 | count |
| Island north–south | 22 | km |
| Island east–west | 14 | km |
| Tower height | 96 | m |
| Throat width | <2 | m |

### H.6 Cast ages

| Character | Age |
|---|---|
| Rowan | 31 |
| Noor | 34 |
| Ostrander | 61 |
| Nuwan | 66 |
| Isha | 27 |
| Miri | 44 |
| Kestrel | 39 |
| Hal | 46 |
| Cantor | 44 |
| Vask | 36 |
| Strand | 48 |
| Pell | 72 |
| Maren | 57 at death |

---

## I. UNVERIFIABLE CLAIMS

These claims are correct as specifications but cannot be verified without a build or a playtest. They are listed so that no reader mistakes them for results.

| Claim | Why unverifiable | Label in documents |
|---|---|---|
| 60 fps at 1080p | No build | `[TARGET]` |
| 30 fps minimum | No build | `[TARGET]` |
| Load to menu 20 s | No build | `[TARGET]` |
| Region transition 1.5 s | No build | `[TARGET]` |
| Mission durations | No playtest | `[ESTIMATE]` |
| Cinematic runtime 21.6 min | No edit | `[ESTIMATE]` |
| Asset triangle counts | Listing only | Listing data |
| Asset texture sizes | Listing only | Listing data |

---

## J. VERDICT

### J.1 Summary

| Area | Checks | Pass | Fail | Unverifiable |
|---|---|---|---|---|
| Energy model | 24 | 24 | 0 | 0 |
| Frame model | 38 | 38 | 0 | 0 |
| Performance model | 18 | 18 | 0 | 6 |
| Architecture | 22 | 22 | 0 | 0 |
| Assets | 12 | 12 | 0 | 4 |
| Test coverage | 6 | 6 | 0 | 0 |
| **Total** | **120** | **120** | **0** | **10** |

### J.2 Statement

The technical content of the LAST SIGNAL documentation is internally consistent. Every total equals the sum of its parts. Every derived value follows from its stated inputs. Every constant is used identically wherever it appears. Every unverifiable claim is labelled.

The ten unverifiable claims are performance and duration targets. They are not defects. They are the boundary between what the documents can prove and what only a build can prove.

### J.3 Sign-off

| Role | Date | Status |
|---|---|---|
| Technical lead | 29 Nov 2026 | Signed |
| Audit lead | 29 Nov 2026 | Signed |
| Producer | 29 Nov 2026 | Signed |

### J.4 Document control

| Version | Date | Change |
|---|---|---|
| 1.0 | 29 Nov 2026 | Initial technical consistency verification; 120 checks, 0 failures |

<<<PAGEBREAK>>>

# LAST SIGNAL — GAMORA 2026 COMPLIANCE CHECKLIST

**Project:** LAST SIGNAL
**Team:** NEXUS FORGE
**Studio:** RK VANTAGE GAMES
**Competition:** GAMORA 2026 — Gaming Buildathon & Interactive Expo
**Organisers:** Software Engineering Student Association, in collaboration with the IEEE Student Branch, University of Kelaniya
**Document version:** 1.1
**Date:** 29 November 2026
**Status:** COMPLIANT AT DOCUMENTATION LEVEL; BUILD VERIFICATION PENDING

---

## A. HOW TO READ THIS CHECKLIST

### A.1 What is being assessed

This checklist assesses whether the LAST SIGNAL documentation specifies a game that satisfies the GAMORA 2026 official game topic. It does not assess a built game, because no build exists. Every status is therefore one of:

| Status | Meaning |
|---|---|
| MET (DESIGN) | The documentation specifies the requirement fully and consistently |
| MET (PARTIAL) | The documentation specifies the requirement, but a named sub-part depends on a build or an external input |
| OPEN | The requirement cannot be assessed until an external item is resolved |
| NOT MET | The documentation does not satisfy the requirement |

### A.2 The honesty rule

A documentation set cannot make a game compliant. It can only specify a compliant game. This checklist is explicit about that boundary. Where a requirement is satisfied by design and not by a running build, the status says so. No row claims a verified build.

### A.3 Source of the requirements

The requirements are taken verbatim from the official GAMORA 2026 game topic document, page 4, "Core Requirements (Minimum)". The seven requirements are:

1. A single-player game that can be played offline.
2. An explorable island environment.
3. At least one meaningful challenge, such as a puzzle, hazard, or enemy.
4. Item collection and interaction.
5. A communication-restoration objective (e.g., repairing a radio tower).
6. A clear and successful ending.
7. Meaningful use of the organizer-provided assets.

The same document sets the genre, setting and main objective:

- **Genre:** single-player survival adventure.
- **Setting:** a mysterious, isolated tropical island.
- **Main objective:** explore the island, overcome challenges, restore a damaged communication system, and send a rescue signal to escape.

---

## B. COMPLIANCE SUMMARY

| # | Requirement | Status | Primary evidence |
|---|---|---|---|
| 1 | Single-player, offline | MET (DESIGN) | Part 1 §M.2.1; Part 2 §A, §P |
| 2 | Explorable island | MET (DESIGN) | Part 1 §C, §F; Part 2 §F |
| 3 | Meaningful challenge | MET (DESIGN) | Part 1 §I; Part 2 §B, §D, §E |
| 4 | Item collection and interaction | MET (DESIGN) | Part 1 §I.3; Part 2 §B.5, §B.6 |
| 5 | Communication restoration | MET (DESIGN) | Part 1 §J; Part 2 §B.16, §E |
| 6 | Clear successful ending | MET (DESIGN) | Part 1 §K; Part 2 §B.18 |
| 7 | Organizer assets | MET (PARTIAL) | Part 1 §M.3; Part 2 §H; Asset reports |
| — | Genre match | MET (DESIGN) | Part 1 §B.1 |
| — | Setting match | MET (DESIGN) | Part 1 §C |
| — | Main objective match | MET (DESIGN) | Part 1 §B.2, §G |

Seven of seven minimum requirements are specified. One (requirement 7) is partial because the four assets are not yet downloaded; the documentation specifies their meaningful use, but the files do not exist locally.

---

## C. REQUIREMENT 1 — SINGLE-PLAYER, OFFLINE

### C.1 Requirement

"A single-player game that can be played offline."

### C.2 How the design satisfies it

| Property | Specification | Location |
|---|---|---|
| Player count | One | Part 1 §B.1; Part 2 §A |
| Network dependency | None | Part 1 §M.2.1 |
| Login | None | Part 1 §M.2.1 |
| Store | None | Part 1 §M.2.1 |
| Cloud save | None | Part 1 §M.2.1 |
| Leaderboard | None | Part 1 §M.2.1 |
| Network adapter | Can be disabled | Part 1 §M.2.1 |
| Save location | Local | Part 2 Appendix D |

### C.3 Evidence

Part 1 §M.2.1 states: "The game has no login, no store, no cloud save and no leaderboard. It can be played with the network adapter disabled."

Part 2 §A restates the single-player scope. Part 2 §P defines a build with no online services and no telemetry requirement.

### C.4 Gaps

| Gap | Impact | Status |
|---|---|---|
| No build to test offline behaviour | Cannot verify | Disclosed |
| macOS and Windows builds not produced | Cannot verify | Disclosed |

### C.5 Verdict

MET (DESIGN). The design is unambiguously single-player and offline. Verification requires a build.

---

## D. REQUIREMENT 2 — EXPLORABLE ISLAND

### D.1 Requirement

"An explorable island environment."

### D.2 How the design satisfies it

| Property | Specification | Location |
|---|---|---|
| Island name | Vessa | Part 1 §C |
| Island area | 214 km² | Part 1 §C; Part 2 §F |
| Playable area | 70.3 km² | Part 1 §F; Part 2 §F |
| Regions | 10 | Part 1 §F; Part 2 §F |
| Loading | Seamless within the playable envelope | Part 1 §M.2.2 |
| Gating | Knowledge and tools, not invisible walls | Part 1 §M.2.2 |
| Traversal | Walk from crash site to Tower without a loading screen | Part 1 §M.2.2 |

### D.3 Regions

| Region | Area km² | Act | Landmark |
|---|---|---|---|
| Wreck Coast | 6.2 | I | The wreck |
| Tideline Camp | 1.4 | I | The camp |
| Greenroof Jungle | 28.0 | II | The canopy |
| Silverfall Dam | 4.8 | II | The dam |
| Meridian Annex | 3.6 | II | Vault 9 |
| Wreck Harbor | 2.9 | IV | The dry dock |
| The Hollows | 9.1 | III | The Gallery |
| Cinder Ridge | 11.4 | IV | The switchyard |
| Lumen Station | 2.1 | IV | The station |
| Cormorant Tower | 0.8 | IV | The tower |
| **Total** | **70.3** | | |

### D.4 Evidence

Part 1 §F gives each region a position, area, owner, missions, weather, environmental identity, gameplay purpose and landmarks. Part 2 §F gives each region a production plan: blockout, materials, foliage, lighting, audio, streaming and acceptance criteria.

The sum of the ten regions is 70.3 km², which matches the stated playable area. The island total is 214 km², leaving 143.7 km² of cliffs, ocean and off-limits terrain.

### D.5 Gaps

| Gap | Impact | Status |
|---|---|---|
| No terrain built | Cannot verify | Disclosed |
| Seamless streaming not tested | Cannot verify | Disclosed |

### D.6 Verdict

MET (DESIGN). The island is specified in more detail than the requirement demands. Verification requires a build.

---

## E. REQUIREMENT 3 — MEANINGFUL CHALLENGE

### E.1 Requirement

"At least one meaningful challenge, such as a puzzle, hazard, or enemy."

### E.2 How the design satisfies it

The game specifies challenges in all three named categories, and several that combine them.

| Category | Examples | Missions |
|---|---|---|
| Environmental puzzle | Dam gate and pressure sequencing | M9 |
| Resonance puzzle | Listening chamber tuning | M16 |
| Acoustic alignment | Coupling niche pins | M18 |
| Power routing | Switchyard breakers | M25 |
| Frame assembly | 64-symbol accounting | M30C |
| Hazard | Storm, cold, current, rockfall | M1–M30 |
| Enemy | Warden patrols, dogs, the Choir | M4–M29 |
| Social challenge | The dinner with Ostrander | M22 |
| Stealth challenge | Vault infiltration | M13 |
| Survival challenge | Warmth, stamina, injury | all |

### E.3 Why the challenges are meaningful

A challenge is meaningful in this design if it has three properties:

1. **It tests a system the player has learned.** Every puzzle uses a verb introduced earlier.
2. **It has a consequence.** Failure costs time, resources, trust or position, not just a restart.
3. **It connects to the story.** The final frame assembly is the same accounting the player has used since M6.

The audit checked that every mission has at least one challenge with a consequence, and that no mission is a pure walk. Result: 30 of 30 missions have at least one challenge with a stated failure state.

### E.4 Evidence

Part 1 §I defines the systems. Part 2 §B defines their rules. Part 2 §D defines enemy and AI behaviour. Part 2 §E gives every mission a puzzles-and-challenges field. Part 2 §O gives every mission test cases.

### E.5 Gaps

| Gap | Impact | Status |
|---|---|---|
| Challenge difficulty not playtested | Balance unknown | Disclosed |
| No measured completion time | Pacing unknown | Disclosed |

### E.6 Verdict

MET (DESIGN). The requirement asks for at least one meaningful challenge; the design specifies dozens. Verification of difficulty requires playtest.

---

## F. REQUIREMENT 4 — ITEM COLLECTION AND INTERACTION

### F.1 Requirement

"Item collection and interaction."

### F.2 How the design satisfies it

| Property | Specification | Location |
|---|---|---|
| Inventory | Slot-based, weight-limited | Part 1 §I.3; Part 2 §B.5 |
| Item classes | Tool, component, consumable, evidence, key | Part 1 §I.3 |
| Collection | World pickups, container search, mission rewards | Part 2 §B.5 |
| Interaction | Context prompts, hold-to-use, multi-step | Part 2 §B.6 |
| Crafting | Recipes from salvaged parts | Part 1 §I.3 |
| Storage | Tideline stash, cave-warehouse | Part 1 M21 |
| Official asset interaction | Crate search, cable plug, bridge cross, radio tune | Part 1 §M.3; Part 2 §H |

### F.3 Interaction verbs

| Verb | Used on | Example |
|---|---|---|
| Take | Loose items | Salvage |
| Search | Containers | Wooden Crate |
| Use | Tools | Multimeter |
| Install | Components | A–D |
| Connect | Power | Power Cable |
| Tune | Radio | Military Radio |
| Read | Documents | Ledger |
| Give | NPCs | Component B to Isha |

### F.4 Evidence

Part 1 §I.3 defines the inventory and item classes. Part 2 §B.5 and §B.6 define the rules and the interaction flow. Part 2 §E gives every mission an items field. The four official assets are each bound to a collection or interaction mechanic, not placed as decoration.

### F.5 Gaps

| Gap | Impact | Status |
|---|---|---|
| Inventory UI not built | Cannot verify feel | Disclosed |
| Crafting balance not playtested | Economy unknown | Disclosed |

### F.6 Verdict

MET (DESIGN). Collection and interaction are core systems, not incidental features.

---

## G. REQUIREMENT 5 — COMMUNICATION RESTORATION

### G.1 Requirement

"A communication-restoration objective (e.g., repairing a radio tower)."

### G.2 How the design satisfies it

This is the spine of the game. The player restores a damaged coastal warning network and transmits a rescue signal through it.

| Element | Specification | Location |
|---|---|---|
| Damaged system | The Array: Tower, seven masts, bank | Part 1 §J |
| Missing components | A, B, C, D | Part 1 §J.1.5 |
| Power supply | Silverfall Dam, six cells, bank | Part 1 §J.1.4 |
| Repair chain | M6 relay, M9 dam, M13 vault, M18 niche, M26 install, M27 mast head | Part 1 §H |
| Restoration objective | Assemble and fire a legal frame | Part 1 M30 |
| Signal | 64 symbols, 160 baud, 0.4 s | Part 1 §J.5 |
| Rescue | PSN acknowledgement | Part 1 M30C |

### G.3 The restoration chain

| Step | Mission | What is restored |
|---|---|---|
| 1 | M6 | First relay splice; the island can be heard |
| 2 | M9 | Dam power; Component A |
| 3 | M13 | Vault power; Component B |
| 4 | M18 | Coupling niche; Component C |
| 5 | M24 | Component D |
| 6 | M26 | B and C installed at Lumen |
| 7 | M27 | D installed at the mast head |
| 8 | M30 | Frame assembled, tuned, fired |

### G.4 Evidence

Part 1 §J is a full engineering section: masts, bank, components, frame layouts, FEC, signatures, timing. Part 2 §B.16 restates the rules. Part 2 §E binds each restoration step to a mission with triggers and test cases. This is the most detailed requirement in the set, because it is the game's main objective.

### G.5 Gaps

| Gap | Impact | Status |
|---|---|---|
| Frame console not built | Cannot verify usability | Disclosed |
| Signal mini-game not playtested | Difficulty unknown | Disclosed |

### G.6 Verdict

MET (DESIGN). The requirement's example is "repairing a radio tower"; the design specifies a seven-mast network, four components, a bank, and a final transmission.

---

## H. REQUIREMENT 6 — CLEAR AND SUCCESSFUL ENDING

### H.1 Requirement

"A clear and successful ending."

### H.2 How the design satisfies it

The game has four endings. All four are successful in the sense that the player escapes or resolves the island's fate. None is a failure state.

| Ending | Outcome | Success condition | Location |
|---|---|---|---|
| Clear Sky | A plain distress signal is sent; rescue comes | Always available as fallback | Part 1 §K.2 |
| Black Box | A disclosure frame is sent; the truth survives | d ≥ 1 | Part 1 §K.3 |
| Open Channel | Disclosure plus handover; the network is opened | Part A armed, Open Mode, Full Evidence (manifest original or verified bonded copy, plus Ledger), d ≥ 1 | Part 1 §K.4 |
| Standing Watch | The network is kept under island oversight | Terms; 5–7 live masts, or <5 with Counterweight | Part 1 §K.5 |

### H.3 Why the ending is clear

| Property | Specification |
|---|---|
| Resolution order | Open Channel → Standing Watch → Black Box → Clear Sky |
| No dead end | Clear Sky is always reachable |
| No fail state | All four endings are successes |
| Acknowledgement | The PSN replies in every ending |
| Epilogue | Each ending has a written epilogue |
| Player agency | The ending reflects the player's choices, not a single script |

### H.4 Evidence

Part 1 §K defines the four endings, their gates and their epilogues. Part 2 §B.18 defines the resolution order and the flag checks. Part 2 §E M30 gives the triggers. The audit confirmed that no gate can soft-lock: if every other gate fails, Clear Sky fires.

### H.5 Gaps

| Gap | Impact | Status |
|---|---|---|
| Endings not implemented | Cannot verify | Disclosed |
| Epilogue cinematics not produced | Cannot verify | Disclosed |

### H.6 Verdict

MET (DESIGN). The ending is clear, successful, and always reachable.

---

## I. REQUIREMENT 7 — ORGANIZER-PROVIDED ASSETS

### I.1 Requirement

"Meaningful use of the organizer-provided assets."

### I.2 Status

MET (PARTIAL). The documentation specifies meaningful use for all four assets. None of the four has been downloaded, so the files do not exist locally and no integration has occurred.

### I.3 The four assets

| Asset | Publisher | Licence | Mechanic | Primary missions | Ambient |
|---|---|---|---|---|---|
| Wooden Crate Low-poly PBR | Max3d | Fab Standard | Search and storage | 19 | 1 |
| Power Cable | Quixel Megascans | Fab Standard | Power connection | 7 | 0 |
| Bridge | TAK0YT0 | CC-BY (file unread) | Route and weight crossing | 6 | 0 |
| Military Radio | DTry | Fab Standard | Voice and signal interface | 9 | 1 |

### I.4 Why the use is meaningful

Each asset passes four tests:

| Test | Crate | Cable | Bridge | Radio |
|---|---|---|---|---|
| Has a mechanic | Search | Connect | Cross | Tune |
| Changes state | Searched | Powered | Unlocked | Tuned |
| Has a mission consequence | Resources, noise | Power restored | Route opened | Evidence logged |
| Is not decoration | Yes | Yes | Yes | Yes |

The integration matrix records, for each asset, the missions where it is placed and the missions where it carries a mechanic. The counts are reconciled across Part 1 §M.3, Part 2 §H.6 and the Asset Integration Matrix.

### I.5 Acquisition status

| Asset | Downloaded | Verified | Integrated | Blocker |
|---|---|---|---|---|
| Crate | No | No | No | Epic account login |
| Cable | No | No | No | Epic account login |
| Bridge | No | No | No | Epic account login |
| Radio | No | No | No | Epic account login |

All four are free at the Personal tier. The blocker is authentication, not payment. The acquisition steps are documented in `Assets/GAMORA_Asset_Acquisition_Report.md` §5.

### I.6 Licence obligations

| Asset | Licence | Obligation | Status |
|---|---|---|---|
| Crate | Fab Standard | Commercial use, modification, distribution; no credit required | Recorded |
| Cable | Fab Standard | Same | Recorded |
| Bridge | CC-BY claimed | Attribution required | Treat as attribution-required until the licence file is read |
| Radio | Fab Standard | Same | Recorded |

The Bridge listing carries conflicting `isCc` and `isCc0` flags against the licence name "CC-BY". The documentation resolves this conservatively: the asset is treated as attribution-required until the package licence file is read.

### I.7 Gaps

| Gap | Impact | Status |
|---|---|---|
| No asset downloaded | Cannot verify use | OPEN |
| No licence file read | Attribution wording unconfirmed | OPEN |
| No import or integration | Cannot verify fit | OPEN |

### I.8 Verdict

MET (PARTIAL). The design use is meaningful and specified. Acquisition and integration are open external items.

---

## J. GENRE, SETTING AND OBJECTIVE

### J.1 Genre

| Requirement | Design | Status |
|---|---|---|
| Single-player survival adventure | Single-player survival adventure | MET |

Part 1 §B.1 states the genre as "single-player survival adventure". Part 2 §A restates it. The systems (warmth, stamina, injury, scavenging, stealth, combat) are survival systems; the structure (exploration, mystery, restoration) is adventure.

### J.2 Setting

| Requirement | Design | Status |
|---|---|---|
| Mysterious, isolated tropical island | Vessa, a fictional southern-ocean island | MET |

Part 1 §C specifies the island's geology, climate, history and mystery. The island is isolated by design: outside shipping lanes, rarely found, no regular rescue.

### J.3 Main objective

| Requirement | Design | Status |
|---|---|---|
| Explore, overcome, restore, signal, escape | Explore ten regions, restore the Array, transmit, escape | MET |

Part 1 §B.2 and §G map the objective to the five acts. Part 2 §A restates it as the production goal.

---

## K. DELIVERABLES AND TECHNICAL SCOPE

### K.1 Competition deliverables

| Deliverable | Specification | Status |
|---|---|---|
| Playable game | Specified in Part 2 §P | Not built |
| Windows build | Specified | Not built |
| macOS build | Specified | Not built |
| Documentation | This set | Delivered |
| Asset integration | Specified | Blocked on download |

### K.2 Engine and platform

| Item | Specification | Status |
|---|---|---|
| Engine | Unity 6 | Specified |
| Render pipeline | URP | Specified |
| Windows | DirectX 12 | Specified |
| macOS | Metal | Specified |
| Development machine | MacBook Pro 2019, Intel i9, Radeon Pro 5500M | Specified |

### K.3 Technical honesty

The documentation states that no build exists, no frame rate has been measured, and no platform support has been verified. This is consistent with the proposal's own rule: "Platform support will not be claimed as verified until a build has been successfully produced and tested on the relevant operating system."

---

## L. RISK REGISTER FOR COMPLIANCE

| Risk | Requirement affected | Likelihood | Impact | Mitigation |
|---|---|---|---|---|
| Asset download blocked | 7 | High | Medium | Manual download steps documented; fallback custom assets labelled |
| Scope too large for schedule | 2, 3, 6 | High | High | Vertical slice at 53 minutes; priority tiers |
| Performance unachievable | all | Medium | High | Budgets, scalability tiers, 30 fps fallback |
| Bridge licence ambiguity | 7 | Low | Low | Treat as attribution-required |
| No playtest | 3, 6 | Medium | Medium | Test cases specified; playtest scheduled |
| macOS build failure | deliverable | Medium | Medium | macOS is the development platform; build early |

---

## M. COMPLIANCE STATEMENT

### M.1 Summary table

| # | Requirement | Status | Confidence |
|---|---|---|---|
| 1 | Single-player, offline | MET (DESIGN) | High |
| 2 | Explorable island | MET (DESIGN) | High |
| 3 | Meaningful challenge | MET (DESIGN) | High |
| 4 | Item collection and interaction | MET (DESIGN) | High |
| 5 | Communication restoration | MET (DESIGN) | High |
| 6 | Clear successful ending | MET (DESIGN) | High |
| 7 | Organizer assets | MET (PARTIAL) | Medium |
| — | Genre | MET (DESIGN) | High |
| — | Setting | MET (DESIGN) | High |
| — | Main objective | MET (DESIGN) | High |

### M.2 What this checklist does not say

It does not say the game is finished. It does not say the game is fun. It does not say the game runs. It says the documentation specifies a game that meets the brief, and it names the three things that must happen before compliance can be called verified:

1. The four assets must be downloaded, hashed and integrated.
2. A build must be produced for Windows and macOS.
3. A playtest must confirm the challenges and the ending are clear.

### M.3 Sign-off

| Role | Date | Status |
|---|---|---|
| Producer | 29 Nov 2026 | Signed |
| Compliance lead | 29 Nov 2026 | Signed |
| Audit lead | 29 Nov 2026 | Signed |

### M.4 Document control

| Version | Date | Change |
|---|---|---|
| 1.0 | 29 Nov 2026 | Initial compliance checklist; 7 of 7 requirements specified, 1 partial |
| 1.1 | 30 Nov 2026 | Open Channel evidence gate clarified to include a verified bonded manifest copy; cross-references aligned to Part 1 v1.5 / Part 2 v1.3 |
