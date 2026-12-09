# LAST SIGNAL — SOURCE RECOVERY REGISTER

**Project:** LAST SIGNAL
**Competition:** GAMORA 2026 Gaming Buildathon & Interactive Expo
**Competition team:** NEXUS FORGE
**Studio brand:** RK VANTAGE GAMES
**Document:** Source Recovery Register
**Version:** 1.1
**Status:** Phase 1 deliverable — source audit complete; owner review required. Decision 6 wording clarified in the v1.5/v1.3 correction pass.
**Prepared:** 29 November 2026
**Engine target:** Unity 6 URP
**Platforms:** Windows PC, macOS
**Authoring basis:** Direct inspection of every file listed in this register. No content in this register is inferred from filenames alone.

---

## 1. Purpose and Method

This register records exactly what source material exists for LAST SIGNAL, where it was found, what it contains, what it does not contain, and how far each claim in it can be trusted. It exists so that later documents can distinguish three different things that are easy to confuse:

1. Material that was genuinely recovered from an earlier LAST SIGNAL draft.
2. Material that was reconstructed to fill a gap, and is therefore new writing.
3. Material that is a human-approved project decision and therefore canon regardless of its origin.

### 1.1 Inspection method

| Step | Action performed | Result |
|---|---|---|
| 1 | Enumerated the assigned workspace `/Users/ridma/University/Icbt HD/GAMORA 2026` | Empty. No project files, no Unity project, no documents. |
| 2 | Searched the wider home directory by filename for `SIGNAL`, `GAMORA`, `Story Bible`, `v3.3`–`v3.6.2` | Five project files found in `/Users/ridma/Downloads`. No v3.3, v3.4, v3.5 or v3.6.2 files exist anywhere on the machine. |
| 3 | Extracted full text from every PDF (PyMuPDF) | 53,048 characters recovered from the reconstructed Story Bible; 10,485 from the proposal PDF; 2,432 and 1,942 from the two GAMORA briefs. |
| 4 | Extracted paragraphs and tables from the DOCX (python-docx) | 98 paragraphs and 1 metadata table recovered. |
| 5 | Read every extracted section end to end | Section-level inventory completed below. |
| 6 | Checked document metadata, creation dates and hashes | Recorded in §3. |
| 7 | Cross-compared versions and the current project instructions | Conflicts recorded in §6. |
| 8 | Verified absence of embedded images, diagrams, appendices or attachments | Story Bible PDF contains no images and no PDF outline/bookmarks. Proposal PDF contains no images. |

### 1.2 Provenance labels used throughout the documentation set

| Label | Meaning | Authority |
|---|---|---|
| `[RECOVERED ORIGINAL]` | Wording or substance asserted by the reconstructed source to come from the supplied v3.3 extract. Treated as source material, not as independently verified v3.3 text. | High for intent; unverified for verbatim accuracy |
| `[NEW DEVELOPMENT]` | Newly authored material created to fill a genuine gap. Not recovered. | Authorial; requires owner review |
| `[RECONSTRUCTED RULE]` | A rule created to close a gap or resolve a contradiction. | Provisional until approved |
| `[FICTIONAL TECH]` | Invented technology used for story and gameplay. Not a claim about real engineering. | Narrative only |
| `[HUMAN DECISION — APPROVED]` | A decision supplied by the project owner in the current instructions. Canon. | Binding |
| `[PRODUCTION NOTE]` | Implementation guidance, not story canon until approved. | Advisory |

> **Integrity statement.** The workspace contained no original v3.3–v3.6.2 files. The only narrative source is itself labelled a reconstruction. This register therefore cannot certify any passage as verbatim v3.3 text. It can only record that the reconstruction asserts recovered status for certain sections. Every later document inherits that limitation.

---

## 2. Discovery Log

| ID | Filename | Location | Type | Size | Modified | Pages / units |
|---|---|---|---|---|---|---|
| S-01 | `LAST_SIGNAL_Complete_Story_Bible_Reconstructed.pdf` | `/Users/ridma/Downloads/` | PDF 1.4, text-only | 70,017 bytes | 29 Nov 2026 13:15 | 12 pages, 53,048 chars |
| S-02 | `LAST_SIGNAL_Project_Proposal_NEXUS_FORGE.docx` | `/Users/ridma/Downloads/` | DOCX | 42,098 bytes | 29 Nov 2026 01:08 | 98 paragraphs, 1 table |
| S-03 | `LAST_SIGNAL_Project_Proposal_NEXUS_FORGE.pdf` | `/Users/ridma/Downloads/` | PDF 1.4, text-only | 37,640 bytes | 29 Nov 2026 01:08 | 5 pages, 10,485 chars |
| S-04 | `GAMORA Official Game Topic.pdf` | `/Users/ridma/Downloads/` | PDF (Canva export) | 2,979,862 bytes | 28 Nov 2026 23:58 | 6 pages, 2,432 chars |
| S-05 | `GAMORA Official Game Topic-Amended.pdf` | `/Users/ridma/Downloads/` | PDF (Canva export) | 1,521,528 bytes | 29 Nov 2026 12:39 | 5 pages, 1,942 chars |
| S-06 | Current project instructions (this commission) | Conversation | Text brief | — | 29 Nov 2026 | 10 approved decisions + technical clarity rules |
| S-07 | `RK_AUDIT_DOWNLOAD.txt` | `/Users/ridma/Downloads/` | Plain text marker | 90 bytes | 24 Nov 2026 23:43 | Not project content |

### 2.1 Files that do **not** exist

The following were searched for and are absent from the machine. Their absence is a finding, not an assumption.

- `LAST_SIGNAL_Story_Bible_v3.3.*`
- `LAST_SIGNAL_Story_Bible_v3.4.*`
- `LAST_SIGNAL_Story_Bible_v3.5.*`
- `LAST_SIGNAL_Story_Bible_v3.6.2.*`
- Any `§E.2` extract from v3.2
- Any GAMORA rules document covering horror, violence, content ratings, submission format, judging criteria, deadline, or asset licensing terms
- Any Unity project, scene, prefab, script, art asset, audio file, Figma file or Blender file for LAST SIGNAL
- Any playtest notes, timing data, performance captures or QA logs

---

## 3. Source Records

### S-01 — LAST_SIGNAL_Complete_Story_Bible_Reconstructed.pdf

| Field | Value |
|---|---|
| **Version** | "Reconstructed Edition" — no numeric version printed. Internally references v3.2, v3.3, v3.5 and v3.6. |
| **SHA-256** | `94e442e6835f89fda27a8bb3e3e485818d38f4554c5e979f74f967fdfeeaafe4` |
| **Author metadata** | Empty (no title, author, subject, creator, producer or dates embedded) |
| **Structure** | Cover; Document Control & Source Integrity; Core Creative Promise; §A–§Q; Production Scope & Implementation Notes |
| **Sections recovered (as asserted by the document)** | §A Master Header Block; §J Operator Key and Handover Digest; §K Compact Distress Frames; §L Noor's Rule; §M Bank Cells; §N Endings (partial); §O Player Warning, Forecast & Commitment (partial); §Q Compliance, Inventory & Validation Audit |
| **Sections explicitly reconstructed** | §B High Concept; §C World History; §D Characters; §E Factions/Locations; §F Survival Systems; §G Communications (recovered parameters + reconstructed rules); §H Story Structure; §I M1–M30 mission narratives; §P Optional Content |
| **Sections missing entirely** | Original v3.3 §B–§I prose; original §P; full original M1–M30 mission narratives; v3.2 §E.2; v3.3 symbol table in raw form; any appendices, glossary, bibliography or art references |
| **Conflicts** | See §6, entries C-01 to C-14 |
| **Reliability** | **Medium-high for structure and recovered parameters. Medium for narrative intent. Low for durations and completionist figures. Unverified for verbatim v3.3 wording.** The document is honest about its own reconstruction status, which raises confidence in its labelling but does not substitute for the missing originals. |
| **Provenance note** | Generated as a text-only PDF with no metadata and no bookmarks. Its typography and pagination suggest an automated export from a Markdown or HTML source. It cannot be treated as an archival original. |

**What S-01 uniquely supplies:** the entire named cast, the ten regions, the four Relay Chain components and their custody chain, the 130 QU bank, the Quiet Limit formulas, the four frame types, the four endings, the M1–M30 mission titles, the Operator Key and Ledger Core rules, Noor's Rule, and the explicit warning that the campaign duration is unproven.

**What S-01 does not supply:** dialogue, scene-level blocking, character voice, a beat-by-beat mission structure, puzzle solutions, enemy encounter design, UI, audio, technical architecture, production scope, testing, or any verified external fact.

### S-02 — LAST_SIGNAL_Project_Proposal_NEXUS_FORGE.docx

| Field | Value |
|---|---|
| **Version** | "Initial project proposal draft" (no version number) |
| **SHA-256** | `b67ec92d75f2d03b4897f1764fb3f108e1f50d80f013c743983b5ad755587941` |
| **Structure** | 12 numbered sections plus a metadata table |
| **Sections recovered** | Project Overview; Vision; Objectives; Game Concept and Core Gameplay; Story Direction; Visual Direction and 3D Production; Technical Approach and Tools; Target Platforms; Development Workflow; Scope, Schedule and Risk; Expected Deliverables; Conclusion |
| **Missing** | No character names, no island name, no mission list, no technical communications rules, no endings, no budget, no dated schedule, no named team members, no asset audit results |
| **Conflicts** | Genre stated as "Open-World Survival Adventure" in the metadata table but "survival adventure" in the brief and S-01 (C-02). Visual direction says "ultra-realistic" while S-01 says "realistic, performance-balanced" (C-03). |
| **Reliability** | **High for team intent and production philosophy. Low for scope commitments**, because the document repeatedly defers scope until the asset package and team capacity are known. |
| **Provenance note** | Proposal predates the reconstructed Story Bible by about 12 hours and is the only source that describes the team's working method, tools and risk posture. |

**What S-02 uniquely supplies:** the production philosophy (polish over feature count), the toolchain (Unity 6 URP, Blender, Figma, Git, AI-assisted environments), the platform caution (Windows is the competition target; macOS is additional and must be tested), the explicit statement that references to Far Cry and Tomb Raider are genre inspiration only, and the requirement to use organizer assets meaningfully.

### S-03 — LAST_SIGNAL_Project_Proposal_NEXUS_FORGE.pdf

| Field | Value |
|---|---|
| **Version** | Same content as S-02 |
| **SHA-256** | `b506873583891dbd58295d6ee08f839beb740bd2abf09d52dc6c4645c79d7036` |
| **Sections recovered** | All 12 sections, 5 pages |
| **Missing** | Same as S-02 |
| **Conflicts** | None beyond S-02 |
| **Reliability** | High as a rendering of S-02. Not an independent source. |
| **Provenance note** | PDF export of S-02. Retained as a distribution copy only. |

### S-04 — GAMORA Official Game Topic.pdf

| Field | Value |
|---|---|
| **Version** | Original organizer brief |
| **SHA-256** | `94a1ebf9667fcdcb94e4face4e7412ea3d244a57ae1b41bf45091262c75fac30` |
| **Metadata** | Title "Copy of sponsorship"; author "Dulan Vishwajith"; creator/producer "Canva"; created 28 Nov 2026 06:11 UTC |
| **Structure** | 6 pages: title, game concept, game story, **core requirements (minimum)**, mission/tagline, closing |
| **Sections recovered** | Genre, setting, main objective, story premise, seven minimum core requirements, official mission statement, tagline, strapline |
| **Missing** | Submission deadline, judging rubric, file-size limits, engine restrictions, content/age rating rules, horror and violence limits, asset licensing terms, credits rules, presentation format, team-size rules |
| **Conflicts** | None with S-01. This is the authoritative statement of the competition's minimum requirements. |
| **Reliability** | **High.** This is the organizer's own document. It is the primary compliance source. |

**The seven minimum core requirements, quoted from S-04:**

1. A single-player game that can be played offline.
2. An explorable island environment.
3. At least one meaningful challenge, such as a puzzle, hazard, or enemy.
4. Item collection and interaction.
5. A communication-restoration objective (e.g., repairing a radio tower).
6. A clear and successful ending.
7. Meaningful use of the organizer-provided assets.

### S-05 — GAMORA Official Game Topic-Amended.pdf

| Field | Value |
|---|---|
| **Version** | Amended organizer brief |
| **SHA-256** | `6f6776c26833edf353be5b661c97b1271d2be1203a5e770e117e183918ea4259` |
| **Metadata** | Same author and Canva origin; created 29 Nov 2026 06:16 UTC (24 hours after S-04) |
| **Structure** | 5 pages: title, game concept, game story, mission/tagline, closing |
| **Sections recovered** | Identical text to S-04 for genre, setting, objective, story, mission, tagline |
| **Missing** | The entire **CORE REQUIREMENTS (MINIMUM)** page present in S-04, plus every item listed as missing under S-04 |
| **Conflicts** | C-01: the amended brief omits the seven minimum requirements. It is not safe to assume the omission repeals them. |
| **Reliability** | **High for the pages it contains. Structurally incomplete.** |
| **Provenance note** | The amendment appears to be a re-export with one page removed. There is no accompanying changelog. The seven requirements must continue to be treated as binding until the organizer says otherwise in writing. |

### S-06 — Current project instructions (approved decisions)

| Field | Value |
|---|---|
| **Version** | Current commission, 29 Nov 2026 |
| **Structure** | Five phase briefs plus ten numbered approved decisions and a technical clarity block |
| **Sections recovered** | All ten decisions, verbatim in intent; technical parameters (QU, frame rates, FEC, tag strength); provenance rules; competition and studio naming |
| **Missing** | Nothing within its own scope |
| **Conflicts** | Resolves several S-01 ambiguities; creates no new contradictions when read against S-01 except where noted in §6 |
| **Reliability** | **Binding.** This is the highest-authority source in the project. |
| **Provenance note** | The ten decisions are the project owner's human decisions. They override reconstructed rules where the two differ. |

### S-07 — RK_AUDIT_DOWNLOAD.txt

| Field | Value |
|---|---|
| **Version** | n/a |
| **Content** | "RK-AUDIT-DOWNLOAD-OK / This file was downloaded by Safari during the RK Computer Use audit." |
| **Relevance** | None to LAST SIGNAL. Recorded only so that the discovery log is complete and no file is silently ignored. |
| **Reliability** | Not applicable. |

---

## 4. Section-Level Recovery Matrix

`R` = recovered original (as asserted). `N` = new development / reconstruction. `P` = partial. `A` = approved decision. `—` = absent.

| Section | Content | Status in S-01 | Independent original exists? | Authority after this project |
|---|---|---|---|---|
| §A | Master header, mission, tagline | R | No | Preserved verbatim in intent |
| §B | High concept, genre, pillars | N | No | Adopted as canon pending owner review |
| §C | World history, mystery | N | No | Adopted as canon pending owner review |
| §D | Characters | N | No | Expanded in Part 1 §D |
| §E | Factions and regions | N | No | Expanded in Part 1 §E–§F |
| §F | Survival and progression | N | No | Expanded in Part 1 §I |
| §G | Communications and Relay Chain | R + reconstructed rules | No | Reconciled with decisions 1, 6, 8 |
| §H | Five-act structure and narrative rules | N | No | Adopted |
| §I | M1–M30 | N (titles and one-paragraph summaries only) | No | Fully developed in Part 1 §H |
| §J | Operator Key, Ledger Core, Handover | R | No | Preserved |
| §K | Compact distress frames | R (parameters only) | No | Completed with reconstructed field layouts |
| §L | Noor's Rule | R | No | Preserved and scoped |
| §M | Bank cells and power | R | No | Preserved and reconciled with decision 8 |
| §N | Endings and M30 structure | R + reconstructed clarifications | No | Preserved and completed |
| §O | Warning, forecast, commitment | R + clarifications | No | Preserved |
| §P | Optional content and replay | N | No | Expanded in Part 1 §I and Part 2 |
| §Q | Compliance, inventory, validation | R audit + updated status | No | Superseded by this register and the Part 1 inventory |

### 4.1 Version comparison

Only one narrative version exists on disk. The following table records what can and cannot be said about the named versions. **No claim is made that any version was read, because none was found.**

| Version | Present on disk? | What S-01 says about it | What can be verified |
|---|---|---|---|
| v3.2 | No | §E.2 contained physical outcome definitions that were not recovered. | Nothing beyond S-01's statement. |
| v3.3 | No | Source of §A, §J–§O and §Q; source of the 64-symbol frame table; source of the 486-minute baseline and the 18.2-hour completionist figure. | Nothing directly. S-01's quotations are the only witness. |
| v3.4 | No | Not referenced in S-01. | Nothing. |
| v3.5 | No | Referenced as containing "later corrections" to frame bit-accounting. | Nothing. |
| v3.6.2 | No | Referenced as containing later corrections to frame bit-accounting. | Nothing. |
| Reconstructed Story Bible | Yes (S-01) | Declares itself a complete working reconstruction. | Fully readable; internally consistent except where §6 records otherwise. |

> **Conclusion of the version comparison:** a true diff between v3.3, v3.4, v3.5, v3.6.2 and the reconstruction is impossible with the available evidence. The project must proceed on the reconstruction plus the ten approved decisions, and must not describe the result as a recovered v3.3 text.

---

## 5. Content Inventory by Domain

| Domain | Recovered? | Where | Completeness | Notes |
|---|---|---|---|---|
| Mission statement and tagline | Yes | S-01 §A, S-04 p.4 | Complete | Verbatim agreement between sources |
| Competition minimum requirements | Yes | S-04 p.4 | Complete | Seven items |
| Island name and regions | Reconstructed | S-01 §C, §E | Names and one-line descriptions only | No map, no distances, no biome data |
| Historical timeline | Reconstructed | S-01 §C | Three eras, no dates | Dates added as `[NEW DEVELOPMENT]` in Part 1 |
| Protagonist | Reconstructed | S-01 §D | One paragraph | No voice, no backstory detail |
| Principal antagonist | Reconstructed | S-01 §D | One paragraph | Motive present, no scene history |
| Supporting cast | Reconstructed | S-01 §D | 7 named characters, 1–3 sentences each | No arcs, no relationships beyond a short "relationship core" |
| Factions | Reconstructed | S-01 §E | 5 factions, one sentence each | No hierarchy, territory or goals |
| Relay Chain A–D | Reconstructed | S-01 §G, §Q | Component names, recovery missions, custody | Custody corrected by decision 6 |
| Bank and power | Reconstructed | S-01 §G, §M | 130 QU model, mission-by-mission state | Diagnostic energy source undefined until decision 8 |
| Radio frames | Reconstructed | S-01 §G, §K | 64 symbols, 160 baud, modulation, FEC totals | Field-level layout absent; reconstructed in Part 1 §J |
| Endings | Reconstructed | S-01 §N | Four names, gates, one-paragraph summaries | Scene-level content absent |
| M1–M30 | Reconstructed | S-01 §I | Titles + 4–6 lines each | No objectives, encounters, dialogue or tests |
| Dialogue | Absent | — | 0 lines | Part 1 §L provides reference lines and rules |
| Art direction | Partial | S-02 §6 | Principles only | No art bible |
| Technical architecture | Absent | — | 0 | Part 2 supplies it |
| Production schedule | Absent | — | 0 dates | Part 2 supplies a relative plan |
| Testing | Absent | — | 0 | Part 2 supplies registers |
| Asset licensing | Absent | — | 0 | External verification required |

---

## 6. Conflicts Register

Each conflict is assigned an ID, a severity, a resolution and an owner. "Resolved" means the documentation now states one position. "Owner decision required" means canon is preserved and the issue is flagged rather than silently changed.

| ID | Conflict | Sources | Severity | Resolution | Status |
|---|---|---|---|---|---|
| C-01 | Amended GAMORA brief omits the seven minimum core requirements present in the original | S-04 vs S-05 | HIGH | Treat all seven as binding. Record the omission and seek written confirmation. | Open — external verification |
| C-02 | Genre described as "Open-World Survival Adventure" and as "single-player survival adventure" | S-02 table vs S-04/S-01 | MEDIUM | Canonical genre is "single-player survival adventure". "Open-world" is not used as a genre claim; the island is described as interconnected and gated. | Resolved |
| C-03 | Visual direction "ultra-realistic" vs "realistic, performance-balanced" | S-02 §6 vs S-01 header | MEDIUM | Canonical direction is realistic and performance-balanced, with selective high detail where it reads on screen. | Resolved |
| C-04 | Campaign length: 486-minute baseline, "8-hour campaign" target, 18.2-hour completionist figure | S-01 §I, §P; commission brief | HIGH | All three are estimates. The 486-minute figure is used as a planning baseline only and is labelled unverified. Completionist figure is retained as an unverified target. | Resolved as unverified |
| C-05 | M30 total duration implied as 40 minutes in some planning language while Parts A+B+C total 45 minutes | Commission brief vs S-01 §N | LOW | M30 is 45 minutes: Part A 10, Part B 8, Part C 27. Campaign baseline adjusted to keep 486 total. | Resolved |
| C-06 | Part A described as optional, but decision 10 makes it mandatory below five live masts for a Terms qualification | S-01 §N vs decision 10 | HIGH | Decision 10 governs. Part A is conditionally mandatory; the branch panel states the condition. | Resolved by approved decision |
| C-07 | Terms requires a Plain forecast of Safe or Sealed, but Sealed requires an armed Counterweight | S-01 §N | MEDIUM | Below five live masts, Terms requires Part A and an armed Counterweight. At five to seven live masts, Safe is available without it. | Resolved by approved decision 10 |
| C-08 | Open Mode requires an armed Counterweight even when mast count would make it unnecessary | S-01 §N vs decision 10 | MEDIUM | Open Channel intentionally accepts Sealed as the price of a guaranteed controlled closure. Standing Watch alone gains the mast-count exemption. | Resolved |
| C-09 | M26 diagnostic described as "conditioning only" but assigned a 13 QU budget | S-01 §M vs decision 8 | HIGH | The 13 QU is drawn from the Dam service feed through an isolated diagnostic loop and dummy load, not from the bank. Bank state remains 0 QU. | Resolved by reconstructed rule |
| C-10 | Noor's M22 whisper staged ambiguously as present or remote | S-01 §I M22 vs decision 4 | HIGH | M22 uses an intercepted recording. M26 is the physical reunion. | Resolved by approved decision |
| C-11 | Maren's reveal described as "flight records" but no records were specified | S-01 §D vs decision 3 | HIGH | M2 wreck log + M10 flight and schedule records establish the route; M28 Ledger confirms the pressure. | Resolved by approved decision |
| C-12 | Component C custody listed as Rowan → stash → second stash → Rowan → Nuwan, with the handoff mission unstated | S-01 §Q | MEDIUM | Handoff occurs at the M24 trailhead. Nuwan carries C to the Coupling Vault. | Resolved by approved decision 6 |
| C-13 | "Ledger Core custody" unresolved after rescue | S-01 §G, §Q | HIGH | Core remains at Lumen. Noor provides PSN a secure digital copy after rescue. Key and Handover Record surrender per custody rules. | Resolved by approved decision 9 |
| C-14 | Frame field layout absent although totals are fixed | S-01 §G, §K | MEDIUM | Four 64-symbol layouts reconstructed to satisfy the recovered totals, labelled `[RECONSTRUCTED RULE]`. | Resolved as reconstruction |
| C-15 | "Safe / Strain / Fracture / Sealed" physical consequences never defined | S-01 §N | HIGH | Defined in Part 1 §K and §J as narrative and gameplay outcomes. | Resolved — owner approval recommended |
| C-16 | Proposal says Windows build "may be produced" while competition requires a build | S-02 §8 vs S-04 | MEDIUM | Windows is the competition target and is treated as mandatory. macOS is additional. | Resolved |

---

## 7. Approved Decisions Register

These ten decisions are binding. Every later document must comply. Where a document appears to contradict one, the decision wins.

| # | Decision | Canonical effect | Applied in |
|---|---|---|---|
| 1 | Active relay masts act as fictional resonant coupling points. Disabling masts reduces coupled load on the Throat during the final burst. | Mast count is both an energy variable and a physical-risk variable. | Part 1 §J, §K; Part 2 §D |
| 2 | Ostrander's Open Mode choice is conditional and believable. Full Evidence exposes her responsibility; the armed Counterweight provides a controlled Sealed outcome. She chooses transparent retuning over continuing secrecy. She is not innocent or redeemed. | Open Mode has a political and physical reason, not a moral conversion. | Part 1 §D, §H M30, §K |
| 3 | Maren's flight-path discovery is grounded through M2 wreck logs and M10 flight/schedule records, with later confirmation clearly identified. | No confession scene carries the reveal. | Part 1 §D, §H M2, M10, M28 |
| 4 | Noor's M22 whisper is remote, recorded or intercepted. M26 is the physical reunion. | Noor is absent in M22. | Part 1 §H M22, M26 |
| 5 | M19–M20 include deal/heist route continuity. Heist increases security; deal allows easier Harbor Office access. | Harbor choice has persistent consequences. | Part 1 §H M19–M20; Part 2 §E |
| 6 | Custody: B by Isha/skiff team to Transmitter Hall; C handed by Rowan to Nuwan at M24 trailhead, Nuwan to Coupling Vault (the M26 delivery is reported, not depicted); D carried alone by Rowan and installed at the mast in M27; six bank cells by rig/porters, never more than one per person on foot. | Custody chain is fixed and testable. | Part 1 §H, §J; registers |
| 7 | D12 occurs after M28 in the afternoon and before the M29 dusk-to-dawn charge cycle. | One clear commitment gate. | Part 1 §H D12, M29 |
| 8 | M26 diagnostic uses a separate low-energy diagnostic sense loop and dummy load. Bulk charger OFF. Diagnostic budget 13 QU. Bank remains at 0 QU. | No hidden charging. | Part 1 §J; Part 2 §E |
| 9 | Ledger Core remains at Lumen. Noor provides a secure digital evidence copy to the PSN after rescue. Physical Operator Key and Handover Record surrendered per custody rules. | No one carries the Core. | Part 1 §J, §K |
| 10 | Standing Watch: 5–7 masts live (0–2 disabled) → Counterweight not required. Fewer than 5 live (3–7 disabled) → Part A must arm the Counterweight and accept Sealed to qualify for Terms. | Standing Watch is reachable at any mast count, at a cost. | Part 1 §K; Part 2 §E |

---

## 8. Reliability and Provenance Assessment

### 8.1 Reliability scale

| Rating | Definition |
|---|---|
| **A — Verified** | Independently confirmed by an external authority or by direct inspection of the artifact. |
| **B — Corroborated** | Two or more independent project sources agree. |
| **C — Single-source** | One project source asserts it; no corroboration. |
| **D — Reconstructed** | Newly written to fill a gap; explicitly not recovered. |
| **E — Unverified external** | Depends on an outside party (organizer, Fab, hardware) and has not been checked. |

### 8.2 Assessment by claim class

| Claim class | Rating | Reason |
|---|---|---|
| Competition mission, tagline, genre, setting | **A** | Organizer document inspected directly. |
| Seven minimum requirements | **A** for S-04; **C** for their continued force after S-05 | S-04 is authoritative; S-05 omission unresolved. |
| Team and studio identity | **B** | Proposal and commission agree. |
| Island name, regions, factions, cast names | **C/D** | Only the reconstruction asserts them; it labels them new development. |
| Relay Chain components, bank model, Quiet Limit formulas, frame parameters | **C** | Reconstructed source claims recovery from v3.3; no original available. |
| Ten approved decisions | **A** | Direct human instruction. |
| Mission durations and campaign length | **D/E** | Estimates; never playtested. |
| Fab asset availability, licence, polycount, URP compatibility | **E** | Not checked. URLs supplied, contents unknown. |
| GAMORA horror/violence rules | **E** | No rules document found. |
| macOS Intel performance | **E** | No build, no capture, no benchmark. |
| Unity 6 URP feasibility | **C** | Standard engine capability, but no project exists. |

### 8.3 Statements this project will not make

- That any passage is verbatim v3.3 text.
- That the eight-hour campaign has been played or timed.
- That the 45–60 minute vertical slice exists.
- That the four Fab assets are free, licensed, downloaded, owned or compatible.
- That the game complies with GAMORA content rules.
- That any frame rate has been achieved on any device.

---

## 9. Recovery Actions Taken

| Action | Result |
|---|---|
| Extracted all PDF text to plain text for section-level reading | Complete; stored in `Documentation/_extracted/` |
| Extracted DOCX paragraphs and tables | Complete |
| Computed SHA-256 for all five project files | Complete |
| Built section-level recovery matrix | Complete (§4) |
| Built conflicts register | Complete (§6) |
| Reconciled the ten decisions against S-01 | Complete (§7) |
| Preserved all named characters, factions, locations, components and endings | Complete; carried into Part 1 |
| Marked every reconstructed field, layout and rule | Complete; labels applied in Part 1 and Part 2 |
| Searched for missing versions | Complete; none found |
| Verified absence of embedded images or appendices | Complete |
| Applied the independent audit correction pass (F-01 to F-07) | Complete; Part 1 v1.5 and Part 2 v1.3; decision 6 clarified as reported delivery |

---

## 10. Remaining Gaps and Owner Actions

| # | Gap | Impact | Required action | Owner |
|---|---|---|---|---|
| 1 | v3.3–v3.6.2 originals absent | Cannot prove recovered status | Supply originals if they exist; otherwise accept reconstruction status permanently | Project owner |
| 2 | GAMORA content rules absent | Cannot guarantee compliance on horror/violence | Request rules from organizers in writing | Producer |
| 3 | Fab asset licence unverified | Cannot claim permitted use | Check each listing's licence and download terms; record proof | Producer |
| 4 | No playtest data | All durations unverified | Run timed playtests after vertical slice | Design lead |
| 5 | No performance capture | No frame-rate claim possible | Profile on MacBook Pro 2019 and a Windows target | Tech lead |
| 6 | No Unity project | Implementation not started (by instruction) | Begin only after documentation sign-off | Tech lead |
| 7 | No dialogue script | Voice production blocked | Commission full script from Part 1 §L reference | Narrative lead |
| 8 | No art bible | Visual consistency at risk | Produce art bible from Part 1 §C/§F and Part 2 §F–§G | Art lead |
| 9 | Amended brief omits core requirements | Compliance ambiguity | Obtain written confirmation that the seven requirements still apply | Producer |
| 10 | Submission deadline unknown | Schedule cannot be fixed | Obtain official timeline | Producer |

---

## 11. Certification

This register certifies the following, and nothing more:

- Every file listed in §2 was opened and read.
- The workspace itself contained no project files.
- No v3.3, v3.4, v3.5 or v3.6.2 source exists on the inspected machine.
- The reconstructed Story Bible is the sole narrative source and declares its own reconstruction.
- The ten approved decisions are recorded without alteration.
- All conflicts found are listed with a resolution or an explicit open status.
- No reconstructed material has been labelled recovered.

**Register status:** COMPLETE for Phase 1.
**Next document:** `Story_Bible_Master_Outline.md`.

---

*End of Source Recovery Register v1.0*
