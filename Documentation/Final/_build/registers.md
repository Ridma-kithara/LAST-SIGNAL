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

<<<PAGEBREAK>>>

# GAMORA OFFICIAL ASSET REGISTER
## LAST SIGNAL — NEXUS FORGE

| Field | Value |
|---|---|
| Document ID | GAMORA-REG-001 |
| Version | 1.0 |
| Date of record | 2026-11-29 |
| Project | LAST SIGNAL |
| Team | NEXUS FORGE |
| Studio | RK VANTAGE GAMES |
| Engine | Unity 6 URP |
| 3D pipeline | Blender → Unity |
| Register owner | NEXUS FORGE technical art |
| Scope | The four GAMORA-mandated Fab assets only |
| Evidence location | `LAST_SIGNAL/Documentation/Assets/_evidence/` |

---

## 1. Purpose and authority

This register is the authoritative record of the four official GAMORA assets. It records what the listings actually say, what was actually obtained, and what remains unverified. It does not record intent as fact.

Three rules govern every entry:

1. **A listing page is evidence of a listing, not of a file.** Price, format and licence data below come from the live listing pages captured on 2026-11-29. They are not evidence that a file was downloaded.
2. **No asset is marked owned, licensed, downloaded or integrated without a file on disk and a hash.** At the time of this version, no asset file exists on disk. Every acquisition field therefore reads `NOT ACQUIRED`.
3. **No substitute is an official asset.** Nothing generated, modelled or downloaded from elsewhere may be placed in `Assets/GAMORA_Official/` and labelled official.

The register is the parent document for:

- `GAMORA_Asset_Acquisition_Report.md` — what happened during acquisition and why.
- `GAMORA_Asset_Technical_Audit.md` — file-level condition, once files exist.
- `GAMORA_Asset_Integration_Matrix.md` — how each asset is used in gameplay.

---

## 2. Verification method

| Step | Method | Result |
|---|---|---|
| Listing reachable | HTTPS GET of each official URL, HTTP 200 | All four reachable |
| Listing metadata | Embedded `js-json-data-prefetched-data` JSON parsed from each page | All four parsed |
| Session state | Listing payload reports `/i/users/me` → `isAnonymous: true` | Not authenticated |
| Licence terms | `https://www.fab.com/eula` fetched and read | Fab Standard License summary captured |
| Local library | Search of `~/Library/Application Support/Epic`, `~/Downloads`, `~/Documents`, `~/Desktop` for `.fbx`, `.blend`, `.zip` | No Fab asset archives found |
| Download attempt | None performed | Would require authentication; deliberately not attempted |

Evidence files and their SHA-256 hashes are listed in Appendix A.

---

## 3. Summary table

| # | Asset | Publisher | Licence tiers | Price (USD) | Download formats | Acquisition | Unity status |
|---|---|---|---|---|---|---|---|
| 1 | Wooden Crate Low-poly PBR | Max3d | Personal, Professional | 0.00 / 0.00 | FBX, GLB, glTF, USDZ | NOT ACQUIRED | NOT IMPORTED |
| 2 | Power Cable | Quixel Megascans | Personal, Professional | 0.00 / 0.00 | FBX, glTF, GLB, USDZ, ZBrush | NOT ACQUIRED | NOT IMPORTED |
| 3 | Bridge | TAK0YT0 | CC-BY | 0.00 | FBX, OBJ, glTF, GLB, USDZ | NOT ACQUIRED | NOT IMPORTED |
| 4 | Military Radio | DTry | Personal, Professional | 0.00 / 10.99 | FBX, Blender, Unreal Engine | NOT ACQUIRED | NOT IMPORTED |

**All four are free at the Personal tier.** No purchase is required for any of the four. The Military Radio's 10.99 USD figure applies only to the Professional tier, which grants the same rights as Personal under the Fab Standard License and is not required for this project.

---

## 4. Asset records

### 4.1 Wooden Crate Low-poly PBR

| Field | Record |
|---|---|
| **Official URL** | https://www.fab.com/listings/22727fd0-7c3d-4a4b-9925-60fab76f7abb |
| **Fab listing ID** | `22727fd0-7c3d-4a4b-9925-60fab76f7abb` |
| **Exact asset name** | Wooden Crate Low-poly PBR |
| **Publisher** | Max3d |
| **Listing type** | 3D model |
| **First published** | 2024-10-03 |
| **Licence options** | Personal (0.00 USD), Professional (0.00 USD) |
| **Licence family** | Fab Standard License |
| **CC variant** | No (`isCc: false`, `isCc0: false`) |
| **Price** | Free at both tiers |
| **Download formats offered** | FBX; converted GLB, glTF, USDZ |
| **Source formats in package** | 3ds Max, Blender, Cinema 4D, Maya, ZBrush, FBX, OBJ, GLB, glTF, USD, USDZ, Unity, Unreal Engine, UEFN source and reference, additional files |
| **FBX available** | Yes — FBX is the primary downloadable format |
| **Acquisition status** | ACCESSIBLE, NOT DOWNLOADED — Epic account login required |
| **Downloaded filename** | None |
| **File format on disk** | None |
| **File size** | Not published on listing; not determinable before download |
| **SHA-256 of original** | None — no file |
| **Technical condition** | Not assessed at file level. Listing claims: low-poly, PNG textures, PBR metalness workflow, one texture set, "optimized for mobile games". Polygon count, scale, pivot and UV layout are unpublished and unverified. |
| **Processing requirements** | URP material conversion; collider generation; LOD decision; pivot and scale verification; texture import settings |
| **Gameplay use** | Searchable supply container; resource cache; camp storage; salvage crate |
| **Relevant missions** | M1, M2, M5, M11, M19, M20, M21, M22, M26, M29, M30 |
| **Unity integration status** | NOT IMPORTED |

**Notes.** The listing description is four short lines and publishes no dimensions, triangle count or LOD information. Because it is described as mobile-optimised, the likely triangle budget is low enough for a hero-adjacent prop, but this must be confirmed from the FBX. The "PBR metalness" note implies separate metallic and roughness maps rather than a Unity-packed mask; the URP conversion step is therefore mandatory, not optional.

---

### 4.2 Power Cable

| Field | Record |
|---|---|
| **Official URL** | https://www.fab.com/listings/629d72bb-c265-44ee-be42-9b943465eaa7 |
| **Fab listing ID** | `629d72bb-c265-44ee-be42-9b943465eaa7` |
| **Exact asset name** | Power Cable |
| **Publisher** | Quixel Megascans |
| **Listing type** | 3D model |
| **First published** | 2026-11-06 |
| **Licence options** | Personal (0.00 USD), Professional (0.00 USD) |
| **Licence family** | Fab Standard License (Megascans terms via Fab) |
| **CC variant** | No (`isCc: false`, `isCc0: false`) |
| **Price** | Free at both tiers |
| **Download formats offered** | FBX; glTF; GLB; USDZ; ZBrush |
| **Source formats in package** | ZBrush, FBX, glTF, GLB, USDZ |
| **FBX available** | Yes |
| **Acquisition status** | ACCESSIBLE, NOT DOWNLOADED — Epic account login required |
| **Downloaded filename** | None |
| **File format on disk** | None |
| **File size** | Not published on listing; not determinable before download |
| **SHA-256 of original** | None — no file |
| **Technical condition** | Not assessed at file level. Listing publishes: texel density 5388 px/m; physical size 0.32 m × 0.58 m × 0.09 m; closed mesh; maps AO, Displacement (high tier only), Specular, Basecolor, Bump, Cavity, Gloss, Normal, Roughness. |
| **Processing requirements** | URP conversion from Megascans map set; LOD generation; collider simplification; **scale reinterpretation — see note** |
| **Gameplay use** | Power-routing connector; relay splice; generator repair; radio restoration; electrical puzzle |
| **Relevant missions** | M6, M9, M12, M14, M26, M29, M30 |
| **Unity integration status** | NOT IMPORTED |

**Critical technical note — the asset is a plug, not a cable run.** The published physical size is 0.32 m × 0.58 m × 0.09 m. That is a short cord with a plug, consistent with the listing tags (`plug`, `adapter`, `cord`, `office`). It is **not** a multi-metre cable span. Any integration plan that assumes a long cable will fail at first import.

Two viable responses, both documented in the integration matrix:

1. Use the asset as the **connector prop** at each end of a run, with a custom tiled cable spline between them. This preserves the official asset in the role it was authored for.
2. Use the asset as a **short jumper lead** in tight spaces (cabinet, truck, relay hut) where 0.58 m is the correct scale.

The 0.58 m dimension must be confirmed in Blender before any prefab is authored. If the FBX imports at a different unit scale, the dimension check is the first validation gate.

---

### 4.3 Bridge

| Field | Record |
|---|---|
| **Official URL** | https://www.fab.com/listings/71b99663-eed6-40e0-9674-96b218efc974 |
| **Fab listing ID** | `71b99663-eed6-40e0-9674-96b218efc974` |
| **Exact asset name** | Bridge |
| **Publisher** | TAK0YT0 |
| **Listing type** | 3D model |
| **First published** | 2026-07-08 |
| **Licence options** | CC-BY (0.00 USD) |
| **Licence family** | Creative Commons Attribution |
| **CC variant** | Yes (`isCc: true`). The listing payload also sets `isCc0: true`, which conflicts with the licence name CC-BY. |
| **Price** | Free |
| **Download formats offered** | FBX; OBJ; glTF; GLB; USDZ |
| **Source formats in package** | FBX, OBJ, glTF, GLB, USDZ |
| **FBX available** | Yes |
| **Acquisition status** | ACCESSIBLE, NOT DOWNLOADED — Epic account login required |
| **Downloaded filename** | None |
| **File format on disk** | None |
| **File size** | Not published on listing; not determinable before download |
| **SHA-256 of original** | None — no file |
| **Technical condition** | Not assessed at file level. Listing publishes: full PBR texture set at 4096 × 4096. Triangle count, span dimensions, modularity and collision structure are unpublished. |
| **Processing requirements** | Attribution record; 4K → 2K/1K texture downscale; URP conversion; LOD generation; collider construction; span measurement; modular split if single mesh |
| **Gameplay use** | Ravine and river traversal; route unlock; mission progression gate; component transport route |
| **Relevant missions** | M4, M8, M17, M24, M25, M30 |
| **Unity integration status** | NOT IMPORTED |

**Licence note.** CC-BY requires attribution. The conflicting `isCc0` flag in the listing payload does not override the named licence. Until the downloaded package's `LICENSE` file is read, treat this asset as **attribution-required** and record the credit line in the project credits and in `GAMORA_Asset_Acquisition_Report.md` §6.

**Technical note.** A 4096 × 4096 texture set is disproportionate for a bridge viewed at 10–80 m in a performance-balanced game. Downscaling to 2048 for the hero bridge and 1024 for background instances is expected. The asset may be a single non-modular mesh; if so, it cannot be stretched to arbitrary ravine widths and must be used at its authored span, or split in Blender on copies.

---

### 4.4 Military Radio

| Field | Record |
|---|---|
| **Official URL** | https://www.fab.com/listings/3ede1715-cfb0-4645-9afa-0e3122e733ab |
| **Fab listing ID** | `3ede1715-cfb0-4645-9afa-0e3122e733ab` |
| **Exact asset name** | Military Radio |
| **Publisher** | DTry |
| **Listing type** | 3D model |
| **First published** | 2026-05-07 |
| **Licence options** | Personal (0.00 USD), Professional (10.99 USD) |
| **Licence family** | Fab Standard License |
| **CC variant** | No (`isCc: false`, `isCc0: false`) |
| **Price** | **Free at Personal tier.** Professional is 10.99 USD and grants identical rights. |
| **Download formats offered** | FBX; Blender; Unreal Engine |
| **Source formats in package** | FBX, `.blend`, Unreal Engine assets |
| **FBX available** | Yes |
| **Acquisition status** | ACCESSIBLE, NOT DOWNLOADED — Epic account login required. **Not payment-blocked at the Personal tier.** |
| **Downloaded filename** | None |
| **File format on disk** | None |
| **File size** | Not published on listing; not determinable before download |
| **SHA-256 of original** | None — no file |
| **Technical condition** | Not assessed at file level. Listing publishes: 2K–4K textures, no UDIMs, 11 meshes, triangulated, polycount 260–23,600 triangles, no LODs. |
| **Processing requirements** | LOD generation (none supplied); collider setup; interactive part separation; URP conversion; texture downscale for 4K maps; prefab assembly |
| **Gameplay use** | Fixed-station and vehicle radio; relay receiver; Warden radio; signal restoration and tuning interaction |
| **Relevant missions** | M2, M4, M6, M14, M22, M26, M28, M30 |
| **Unity integration status** | NOT IMPORTED |

**Licence note.** The Personal tier is free and, per the Fab Standard License summary, grants the same scope of rights as Professional: commercial use, modification, distribution inside a project, use with any compatible tool, and no credit obligation. The 10.99 USD Professional tier is therefore **not required**. Choosing Personal is a legitimate, non-bypassing path, not a workaround.

**Technical note.** Eleven meshes is a useful structure: knobs, handset, antenna and casing can be separated for interaction without cutting geometry. The absence of LODs is the main optimisation debt. A 23,600-triangle hero prop is acceptable for a single interactive radio; it is not acceptable for repeated set dressing, which should use the low-poly end of the 260-triangle range or an LOD1.

**Preview note.** The publisher's description links a Sketchfab viewer (`sketchfab.com/3d-models/rs-military-radio-e47a8919a7ae432eb91cc744a287e9f8`) for 3D inspection. That link is a preview, not an acquisition route. The official download remains the Fab listing above.

---

## 5. Cross-asset status matrix

| Check | Crate | Cable | Bridge | Radio |
|---|---|---|---|---|
| Listing reachable | Yes | Yes | Yes | Yes |
| Metadata captured | Yes | Yes | Yes | Yes |
| Free at Personal | Yes | Yes | Yes | Yes |
| FBX offered | Yes | Yes | Yes | Yes |
| Login required to download | Yes | Yes | Yes | Yes |
| Payment required | No | No | No | No (Personal) |
| File downloaded | No | No | No | No |
| File hashed | No | No | No | No |
| Mesh inspected | No | No | No | No |
| Imported into Unity | No | No | No | No |
| Used in a scene | No | No | No | No |

---

## 6. Ownership and licence status statement

No asset in this register is owned by NEXUS FORGE. No licence has been accepted. No file has been downloaded. What exists is a verified record of four public listings that are free to acquire at the Personal tier, and a documented, non-bypassing path to acquire them.

The following statements are **not** made anywhere in this documentation and must not be inferred:

- That the assets are downloaded.
- That the assets are licensed to the project.
- That the assets are imported.
- That the assets are integrated.
- That the assets are optimised.
- That the assets have been tested in Unity 6 URP.

---

## 7. Change control

| Version | Date | Change | Author |
|---|---|---|---|
| 1.0 | 2026-11-29 | Initial register; four listings verified; no files acquired | NEXUS FORGE |

Any future entry that changes an acquisition field must attach the file hash and the download timestamp. A register entry without a hash is not an acquisition.

---

## Appendix A — Evidence inventory

| File | Contents | SHA-256 |
|---|---|---|
| `_evidence/crate.html` | Captured listing page, Wooden Crate | `fe34c2aa867075f4eb6fc3581fe1d30b37babfcb72f09e0baa2720bfba65089b` |
| `_evidence/cable.html` | Captured listing page, Power Cable | `a5f55ec021af038568d64e6fd6f973a592845e63ff5098e1b4c32a08af725874` |
| `_evidence/bridge.html` | Captured listing page, Bridge | `c2c6ab78ad71840b02b0ebd9f66edf9d3b28efc7edd2018b9aa32d7b39d4602c` |
| `_evidence/radio.html` | Captured listing page, Military Radio | `94cf4704da3381d5953710be2b1ee600525da5b37e2e0f5cb54ddb94b06f31ff` |
| `_evidence/eula.html` | Captured Fab EULA and licence summary | `ff3c1def07c03416617f3f2353ec83621464fdcb9615fcd35ac6df6bddd75a32` |
| `_evidence/crate.json` | Parsed listing payload, Wooden Crate | `59e1b0d199d63abdd6454412abcc792789c7299a9ec684c9ffd6c93241536928` |
| `_evidence/cable.json` | Parsed listing payload, Power Cable | `4c29a717a61b896d43eae0f8360c54dc8aa8f7c3bc7ff66932be483c6705a999` |
| `_evidence/bridge.json` | Parsed listing payload, Bridge | `8383ba672f61516ae2cd545083baae4374fc707389b4154ba39cb6e6caa4e625` |
| `_evidence/radio.json` | Parsed listing payload, Military Radio | `5f943b6a1278d1530cc07e0fa64bf68f56ed62a296be7710b9fc32d128a95afe` |

Captures were taken on 2026-11-29. Listing content can change; re-verify before any future download.

<<<PAGEBREAK>>>

# GAMORA ASSET ACQUISITION REPORT
## LAST SIGNAL — NEXUS FORGE

| Field | Value |
|---|---|
| Document ID | GAMORA-ACQ-001 |
| Version | 1.0 |
| Date | 2026-11-29 |
| Project | LAST SIGNAL |
| Team | NEXUS FORGE |
| Scope | Acquisition of four GAMORA-mandated Fab assets |
| Result | 0 of 4 downloaded; 4 of 4 verified accessible and free; all 4 login-gated |
| Purchase made | None |
| Access control bypassed | None |

---

## 1. Executive summary

All four official assets exist, are published, are reachable, and are **free at the Personal licence tier**. None requires payment. None is region-locked in the captured listing data. None has been withdrawn.

None has been downloaded, because Fab requires an authenticated Epic Games account to add an asset to a library and retrieve its files. The session used for this audit was anonymous. Downloading was therefore not possible without either credentials or a manual step by the project owner.

This is a **login gate, not a payment gate**. That distinction matters: the project does not need a budget to complete this task. It needs one authenticated browser session.

No attempt was made to bypass the gate. No scraping of protected download endpoints, no cookie reuse, no third-party mirror, no substitute model.

---

## 2. What was done

| # | Action | Outcome |
|---|---|---|
| 1 | Requested each of the four official listing URLs over HTTPS | HTTP 200 for all four |
| 2 | Captured the full listing HTML as evidence | 4 files, 491 KB–514 KB each |
| 3 | Parsed the embedded listing payload JSON | Title, publisher, licence tiers, prices, formats, descriptions extracted |
| 4 | Checked session state in the payload | `isAnonymous: true` — no Epic account session |
| 5 | Read the Fab EULA licence summary | Confirmed Personal and Professional grant identical rights |
| 6 | Searched the local machine for prior Fab downloads | No `.fbx`, `.blend` or asset `.zip` found in Downloads, Documents, Desktop or Epic support folders |
| 7 | Hashed all evidence files | Recorded in the register, Appendix A |
| 8 | Created the asset folder contract | `Assets/GAMORA_Official/` with per-asset `Original`, `Extracted`, `Unity_Ready` |
| 9 | Attempted download | Not attempted — would require authentication |

---

## 3. Per-asset acquisition outcome

### 3.1 Wooden Crate Low-poly PBR — Max3d

**Outcome: accessible, free, not downloaded.**

The listing is live. Both licence tiers are priced at 0.00 USD. FBX is the primary downloadable format. The page offers no anonymous download path.

- Blocker: Epic account login.
- Payment required: no.
- Manual action needed: yes — add to library and download the FBX package.

### 3.2 Power Cable — Quixel Megascans

**Outcome: accessible, free, not downloaded.**

The listing is live. Both tiers are 0.00 USD. FBX is available. Megascans assets are distributed through Fab and are subject to the same account gate.

- Blocker: Epic account login.
- Payment required: no.
- Manual action needed: yes.
- Additional note: the published physical size (0.32 × 0.58 × 0.09 m) identifies this as a plug-and-cord prop, not a cable run. This affects integration, not acquisition.

### 3.3 Bridge — TAK0YT0

**Outcome: accessible, free, not downloaded.**

The listing is live under CC-BY at 0.00 USD. FBX and OBJ are both offered. CC-BY does not remove the account gate; it changes the obligations after acquisition.

- Blocker: Epic account login.
- Payment required: no.
- Manual action needed: yes.
- Additional obligation: attribution.

### 3.4 Military Radio — DTry

**Outcome: accessible, free at Personal tier, not downloaded.**

This is the asset most likely to be assumed paid. It is not. The listing carries two tiers:

| Tier | Price | Rights |
|---|---|---|
| Personal | 0.00 USD | Full Fab Standard License scope |
| Professional | 10.99 USD | Identical scope |

The Fab EULA summary states: *"Both pricing tiers (Personal and Professional) grant you the same scope of rights."* The Professional tier is a support-the-publisher option, not a capability unlock.

- Blocker: Epic account login.
- Payment required: **no**, if the Personal tier is selected.
- Manual action needed: yes.

**UI note.** Unlike the other three listings, which display a plain "Free" label, the Military Radio page presents a licence selector with a cart and a "Buy now" control, because it carries two price tiers. Selecting **Personal (0.00 USD)** completes at zero cost. A checkout screen may still ask for account details and, depending on region, a billing address for tax purposes. No card is charged and no payment method is required for a 0.00 USD line item. Do not select Professional.

---

## 4. Why no download occurred

Fab's download flow is:

1. An authenticated Epic Games account.
2. The listing added to the account's library (a zero-value transaction for free assets).
3. Licence acceptance.
4. Retrieval of the package from the library, either in the browser or through the Epic Games Launcher / Fab integration.

Step 1 was absent. Steps 2–4 cannot occur without it. There is no public, unauthenticated file URL on a Fab listing page, and constructing one would be an access-control bypass. That was not attempted.

The audit environment also had no stored Epic session: the listing payload reported an anonymous user, and no Epic library directory containing Fab content was present on disk.

---

## 5. Manual acquisition instructions

These steps are for the project owner. They require no purchase.

### 5.1 One-time setup

1. Open a browser and go to `https://www.fab.com`.
2. Sign in with an Epic Games account, or create one. A free account is sufficient.
3. Accept the Fab terms if prompted.

### 5.2 For each of the four listings

1. Open the official URL from the table below.
2. Confirm the page title matches the expected asset name.
3. Select the **Personal** licence tier. Do not select Professional.
4. Use the listing's acquisition control to add the asset to your library. For a free asset this completes at 0.00 USD; no card is charged.
   - For the Military Radio the control is a licence selector plus cart. Choose **Personal (0.00 USD)**, not Professional (10.99 USD). The checkout total must read 0.00 before you confirm.
5. Accept the licence when prompted.
6. Open **My Library**, locate the asset, and choose **Download**.
7. In the download dialog, select **FBX** as the format where a choice is offered. For the Military Radio, FBX is included alongside Blender and Unreal Engine formats; download the package and use the FBX inside it.
8. Save the downloaded archive **unmodified** into the matching `Original/` folder using the exact filenames below.

### 5.3 Destination paths

| Asset | Official URL | Save archive to |
|---|---|---|
| Wooden Crate | https://www.fab.com/listings/22727fd0-7c3d-4a4b-9925-60fab76f7abb | `LAST_SIGNAL/Assets/GAMORA_Official/Wooden_Crate/Original/` |
| Power Cable | https://www.fab.com/listings/629d72bb-c265-44ee-be42-9b943465eaa7 | `LAST_SIGNAL/Assets/GAMORA_Official/Power_Cable/Original/` |
| Bridge | https://www.fab.com/listings/71b99663-eed6-40e0-9674-96b218efc974 | `LAST_SIGNAL/Assets/GAMORA_Official/Bridge/Original/` |
| Military Radio | https://www.fab.com/listings/3ede1715-cfb0-4645-9afa-0e3122e733ab | `LAST_SIGNAL/Assets/GAMORA_Official/Military_Radio/Original/` |

### 5.4 Naming convention for saved archives

Keep the filename Fab supplies. If Fab supplies a UUID-style name, prefix it for legibility without altering the file:

```
Wooden_Crate__<fab-filename>.zip
Power_Cable__<fab-filename>.zip
Bridge__<fab-filename>.zip
Military_Radio__<fab-filename>.zip
```

Renaming an archive is acceptable. Renaming files *inside* the archive is not, until they are copied to `Extracted/`.

### 5.5 After download

Tell the assistant that the four archives are in place. The next steps are:

1. Hash each archive and record it in the register.
2. Extract to `Extracted/` without modifying the originals.
3. Run the file-level technical audit.
4. Produce `Unity_Ready/` outputs and record the Unity import result.

---

## 6. Licence obligations to carry forward

| Asset | Licence | Attribution required | Redistribution limits |
|---|---|---|---|
| Wooden Crate | Fab Standard License (Personal) | No | May not resell or redistribute the asset standalone |
| Power Cable | Fab Standard License (Personal) | No | Same |
| Bridge | CC-BY | **Yes** | Governed by Creative Commons Attribution terms |
| Military Radio | Fab Standard License (Personal) | No | May not resell or redistribute the asset standalone |

### 6.1 Permitted under the Fab Standard License

- Use commercially or privately.
- Modify and adapt for the project.
- Distribute the finished project containing the assets.
- Use with any compatible tool, including Unity. The licence is not limited to Unreal Engine.
- Share with collaborators working on the project.

### 6.2 Not permitted

- Reselling or redistributing the asset on a standalone basis.
- Redistributing the raw asset files as an asset pack.
- Claiming authorship of the original asset.

### 6.3 Bridge attribution line

Until the downloaded package's licence file is read, use this credit:

> Bridge model by TAK0YT0, licensed under CC-BY, obtained via Fab.

If the package ships a CC0 deed instead, the credit becomes optional but should be retained. The listing payload contains conflicting flags (`isCc: true`, `isCc0: true`) against a licence named CC-BY; the package licence file is the tiebreaker.

### 6.4 What the project must not say

The project must not describe these assets as "created by NEXUS FORGE". They are third-party assets used under licence. Credits must reflect that.

---

## 7. Classification of the four assets

As requested, the four buckets:

### 7.1 Verified and downloaded

**None.**

No file exists on disk. No hash exists. Nothing in `Original/`, `Extracted/` or `Unity_Ready/` is populated.

### 7.2 Accessible but not downloaded

**All four.**

| Asset | Accessible | Free | FBX | Blocker |
|---|---|---|---|---|
| Wooden Crate | Yes | Yes | Yes | Epic login |
| Power Cable | Yes | Yes | Yes | Epic login |
| Bridge | Yes | Yes | Yes | Epic login |
| Military Radio | Yes | Yes (Personal) | Yes | Epic login |

### 7.3 Login or payment blocked

**Login-blocked: all four. Payment-blocked: none.**

This is the important finding. The task anticipated that the Military Radio might require payment. It does not, at the Personal tier. The only gate on any of the four is authentication.

### 7.4 Awaiting manual upload

**None yet.** Manual upload becomes the required path only if the project owner cannot authenticate in the audit environment. In that case, all four move to this bucket simultaneously.

---

## 8. Risk register

| ID | Risk | Likelihood | Impact | Mitigation |
|---|---|---|---|---|
| A-01 | No Epic account available to the team | Low | Blocks all four assets | Create a free account; one account suffices for all four |
| A-02 | Fab UI changes and the Personal tier is not obvious | Medium | Delay | Select the 0.00 USD tier; the 10.99 USD tier is never required |
| A-03 | Asset delisted between audit and download | Low | Loss of official asset | Captured evidence preserves the record; download promptly |
| A-04 | Bridge licence ambiguity (CC-BY vs CC0 flag) | Medium | Attribution dispute | Read the package licence file; default to attribution |
| A-05 | Power Cable is mistaken for a long cable run | High | Rework of power puzzles | Recorded in register and technical audit; design around connector role |
| A-06 | 4K textures imported without downscale | High | Performance and memory cost | Enforce texture budget in the technical audit |
| A-07 | Radio imported with no LODs into dense set dressing | Medium | Draw call and triangle cost | LOD0 hero only; low-poly variant elsewhere |
| A-08 | Asset used as decoration only | Medium | Fails the GAMORA gameplay requirement | Integration matrix binds each asset to a mechanic and a mission |

---

## 9. Compliance statement

This acquisition process did not:

- Purchase anything.
- Enter payment details.
- Bypass a login, paywall, licence acceptance or regional restriction.
- Use a third-party mirror, torrent, rip or reupload.
- Generate a substitute model and present it as official.
- Modify or overwrite any original file, because no original file exists.

This acquisition process did:

- Verify all four listings directly.
- Record publisher, licence, price and format data from the live pages.
- Preserve timestamped evidence with hashes.
- Create the folder contract required for a clean pipeline.
- Identify the single blocker precisely.
- Provide exact, lawful manual steps.

---

## 10. Sign-off condition

This report can move from `BLOCKED — AUTHENTICATION` to `COMPLETE` only when all four of the following are true:

1. Four archives exist in the four `Original/` folders.
2. Each archive has a recorded SHA-256.
3. Each archive has been extracted to `Extracted/` with originals untouched.
4. The technical audit has file-level findings, not listing-level claims.

Until then, the correct status of this task is: **audit complete, acquisition pending authentication.**

<<<PAGEBREAK>>>

# GAMORA ASSET TECHNICAL AUDIT
## LAST SIGNAL — NEXUS FORGE

| Field | Value |
|---|---|
| Document ID | GAMORA-TEC-001 |
| Version | 1.0 |
| Date | 2026-11-29 |
| Engine target | Unity 6 URP |
| Pipeline | Blender → FBX → Unity |
| Assets in scope | 4 |
| Files inspected | 0 |
| File-level checks passed | 0 |
| File-level checks failed | 0 |
| Checks not performed | All — no files acquired |
| Status | **PRE-ACQUISITION AUDIT — METADATA ONLY** |

---

## 1. Audit status statement

This document is an honest technical audit of an empty asset folder.

No mesh, texture, material or archive has been inspected, because none has been downloaded. Every check that requires a file is marked `NOT PERFORMED` with the reason. Nothing in this document should be read as a measurement.

What this document *does* provide:

1. A verified record of what each listing publishes about its own technical content.
2. A structured checklist that will be executed the moment files arrive.
3. A pre-emptive risk analysis derived from the published data.
4. The conversion and optimisation standard the assets must meet before they enter `Unity_Ready/`.

### Status legend

| Status | Meaning |
|---|---|
| `PUBLISHED` | Stated by the listing itself. Treated as a claim, not a measurement. |
| `NOT PERFORMED` | Could not be checked; no file. |
| `PASS` | Measured and acceptable. |
| `CONDITIONAL` | Measured and acceptable only with the stated processing. |
| `FAIL` | Measured and requires rework or rejection. |

At version 1.0, there are no `PASS`, `CONDITIONAL` or `FAIL` results. Any future version that reports one must cite the file and the measurement.

---

## 2. Method

| Step | Detail |
|---|---|
| Listing metadata | Parsed from each listing's embedded JSON payload, captured 2026-11-29 |
| Description text | Extracted from listing body |
| Format availability | Extracted from the listing's "Included formats" tabs and badge labels |
| File inspection | Not possible — no download |
| Scene inspection | Not possible — no import |
| Performance measurement | Not possible — no scene |

---

## 3. Global technical standard

Every asset must satisfy the following before it is copied into `Unity_Ready/`. This standard applies to all four and is not repeated per asset except where an asset has a specific exception.

### 3.1 Scale and orientation

| Requirement | Standard |
|---|---|
| Unit scale | 1 Blender unit = 1 metre |
| Unity import scale factor | 1.0 |
| Up axis | Y-up in Unity; Blender Z-up handled by FBX exporter |
| Forward axis | −Z forward in Unity |
| Applied transforms | Location, rotation and scale applied in Blender before export |
| Pivot | Base-centre for props placed on ground; origin at the functional pivot for interactive parts |
| Ground contact | Mesh sits at y = 0 with no offset fudge in the prefab |

**Verification.** Import the FBX into an empty Unity scene with a 1 m cube. Compare bounding boxes. A mismatch greater than 2% is a `FAIL` and requires a Blender rescale on a copy.

### 3.2 Mesh integrity

| Check | Acceptance |
|---|---|
| Non-manifold geometry | None on visible surfaces |
| Degenerate faces | Zero |
| Flipped normals | Zero on exterior |
| Duplicate vertices | Merged where they do not break UV seams |
| Interior geometry | Removed if never visible |
| Ngons | Triangulated or quads only; no ngons at export |
| UV seams | Present where needed; no stretched islands |
| Lightmap UVs | Generated in Unity, not authored |

### 3.3 Materials and URP conversion

All four assets ship with PBR map sets authored for a generic or Unreal workflow. Unity 6 URP/Lit expects a packed mask map, not separate metallic and roughness textures. Conversion is mandatory.

| Source map | URP destination | Channel |
|---|---|---|
| Base Color / Albedo | `_BaseMap` | RGB |
| Normal | `_BumpMap` | RGB (OpenGL or DirectX — must be set correctly) |
| Metallic | `_MetallicMap` | R |
| Roughness / Gloss | `_MetallicMap` | A (smoothness = 1 − roughness) |
| Ambient Occlusion | `_OcclusionMap` | G |
| Height / Displacement | Not used at runtime | — |
| Specular | Not used in URP/Lit metallic workflow | — |
| Cavity | Optional detail mask | — |

**Two valid conversion routes:**

1. **Unity Importer route.** Use the URP material upgrader or a custom `AssetPostprocessor` that packs metallic/smoothness/AO into a single mask texture on import. Keeps the source textures untouched.
2. **Blender bake route.** Repack in Blender or an image tool, export a `_MaskMap` PNG, and author the URP material in Unity. Produces a cleaner artefact but adds a manual step per asset.

For four assets, route 1 is preferred: it is repeatable and keeps provenance clean.

**Normal map convention.** The Military Radio and Bridge are likely authored for DirectX (Unreal) normal maps. Unity expects OpenGL convention by default. If lighting looks inverted on import, flip the green channel in the importer settings rather than editing the texture.

### 3.4 Texture budget

The project targets realistic but performance-balanced presentation on Windows PC and macOS. Proposed caps:

| Asset | Authored | Target max | Rationale |
|---|---|---|---|
| Wooden Crate | PNG, size unpublished | 1024 | Small prop, repeated frequently |
| Power Cable | Megascans set, 5388 px/m | 1024 | Small prop, close inspection only |
| Bridge | 4096 × 4096 | 2048 hero / 1024 background | Large surface, mid-distance |
| Military Radio | 2K–4K | 2048 hero | Interactive hero prop |

Compression: BC7 on desktop, ASTC 6×6 if a mobile or Mac Apple Silicon variant is produced. Mipmaps on. Streaming on for the 2048 sets. sRGB off for mask and normal maps.

These caps are a proposal. They are not measurements, and they are not yet validated against a running build.

### 3.5 LOD policy

| Asset | LOD0 | LOD1 | LOD2 | Notes |
|---|---|---|---|---|
| Wooden Crate | Source | 50% | 20% + billboard optional | Crate is small; LOD1 may be unnecessary |
| Power Cable | Source | 50% | 25% | Only needed if many instances |
| Bridge | Source | 50% | 25% | Required; large screen coverage at distance |
| Military Radio | Source (hero only) | 40% | 15% | Required for set dressing; hero radio may run LOD0 only |

The Military Radio listing explicitly states "no LODs". LOD generation is therefore mandatory, not optional. The Wooden Crate is mobile-optimised and may already be light enough to skip LODs; that decision waits for a triangle count.

### 3.6 Collision policy

| Asset | Collider | Rationale |
|---|---|---|
| Wooden Crate | Box collider, one per crate | Cheap, exact enough for a rectangular prop |
| Power Cable | Capsule or box per segment; no mesh collider | Thin geometry; mesh colliders are wasteful and unstable |
| Bridge | Mesh collider on the walkable deck only; box colliders on rails | Player must walk on it; rails must block falls |
| Military Radio | Box collider on casing; separate small colliders on interactive controls | Interaction needs precise hits on knobs and handset |

Convex mesh colliders are acceptable for the crate only if the box proves insufficient. Never use a non-convex mesh collider on a dynamic rigidbody.

### 3.7 Naming and folder output

```
Unity_Ready/
  <AssetName>/
    <AssetName>_LOD0.fbx
    <AssetName>_LOD1.fbx
    <AssetName>_LOD2.fbx
    Textures/
      T_<AssetName>_BaseColor.png
      T_<AssetName>_Normal.png
      T_<AssetName>_MaskMap.png
    Materials/
      M_<AssetName>.mat
    Prefabs/
      PF_<AssetName>.prefab
```

---

## 4. Asset 1 — Wooden Crate Low-poly PBR

### 4.1 Published technical claims

| Property | Value | Source |
|---|---|---|
| Style | Low-poly | Description |
| Texture format | PNG | Description |
| Workflow | PBR metalness, one set | Description |
| Optimisation claim | "optimized for mobile games" | Description |
| Triangle count | Not published | — |
| Dimensions | Not published | — |
| LODs | Not stated | — |
| Rig | None expected | — |
| Animations | None expected | — |

### 4.2 Check results

| Check | Status | Reason / finding |
|---|---|---|
| File formats present | NOT PERFORMED | No archive |
| Mesh integrity | NOT PERFORMED | No mesh |
| Scale | NOT PERFORMED | No dimensions published |
| Orientation | NOT PERFORMED | — |
| UVs | NOT PERFORMED | — |
| Materials | NOT PERFORMED | — |
| Textures present | NOT PERFORMED | — |
| Missing dependencies | NOT PERFORMED | — |
| Polygon count | NOT PERFORMED | Not published |
| Normals | NOT PERFORMED | — |
| Collision suitability | NOT PERFORMED | — |
| URP compatibility | NOT PERFORMED | — |
| Optimisation need | NOT PERFORMED | — |
| Blender conversion needed | NOT PERFORMED | — |

### 4.3 Pre-emptive risk analysis

| ID | Risk | Reasoning | Mitigation |
|---|---|---|---|
| CR-01 | Unknown scale | No dimensions published; low-poly props are often authored at arbitrary scale | Measure bounding box against a 1 m reference on import |
| CR-02 | Pivot at world origin | Common in marketplace props | Re-pivot to base-centre in Blender on a copy |
| CR-03 | Separate metallic and roughness maps | "PBR metalness" implies unpacked maps | Pack to URP mask map |
| CR-04 | Texture resolution unknown | Mobile-optimised suggests 512–1024, but unconfirmed | Measure and cap at 1024 |
| CR-05 | Lid not separable | A single mesh cannot open | If the crate must open, cut the lid in Blender on a copy, or use a static closed crate and animate a separate lid mesh |
| CR-06 | UV layout not tileable | Crate faces may share a single atlas | Acceptable; do not attempt tiling |

### 4.4 Required processing

1. Measure bounding box and triangle count.
2. Re-pivot to base-centre if needed.
3. Pack textures to URP mask map.
4. Cap texture at 1024.
5. Add box collider.
6. Author `PF_Wooden_Crate` prefab with an optional lid variant.
7. Produce `LOD1` only if triangle count exceeds 3,000.

### 4.5 Acceptance criteria

- Imports at 1:1 scale within 2%.
- Sits at y = 0 with no offset.
- Renders correctly under URP/Lit with no magenta.
- Triangle count recorded and within budget.
- Prefab has a working collider.
- No missing texture references.

---

## 5. Asset 2 — Power Cable

### 5.1 Published technical claims

| Property | Value | Source |
|---|---|---|
| Texel density | 5388 px/m | Description |
| Physical size | 0.32 m × 0.58 m × 0.09 m | Description |
| Mesh type | Closed mesh | Description |
| Maps | AO, Displacement (high tier only), Specular, BaseColor, Bump, Cavity, Gloss, Normal, Roughness | Description |
| Publisher | Quixel Megascans | Listing |
| Triangle count | Not published | — |
| LODs | Not stated | — |

### 5.2 Check results

| Check | Status | Reason / finding |
|---|---|---|
| File formats present | NOT PERFORMED | No archive |
| Mesh integrity | NOT PERFORMED | Listing claims closed mesh; unverified |
| Scale | NOT PERFORMED | Listing states 0.32 × 0.58 × 0.09 m; unverified in file |
| Orientation | NOT PERFORMED | — |
| UVs | NOT PERFORMED | — |
| Materials | NOT PERFORMED | — |
| Textures present | NOT PERFORMED | — |
| Missing dependencies | NOT PERFORMED | — |
| Polygon count | NOT PERFORMED | Not published; Megascans props are often high |
| Normals | NOT PERFORMED | — |
| Collision suitability | NOT PERFORMED | Closed mesh is a good sign |
| URP compatibility | NOT PERFORMED | — |
| Optimisation need | NOT PERFORMED | Likely high; Megascans source is dense |
| Blender conversion needed | NOT PERFORMED | Likely yes for decimation and LODs |

### 5.3 The scale finding

This is the most consequential pre-acquisition finding in the whole audit.

The asset measures **0.58 m in its longest axis**. It is a plug with a short cord. It is not a cable run, not a span, not a reel.

The integration brief asks for "generator repair, radio restoration, electrical connection puzzles, power-routing interactions". Those mechanics imply cables that reach between two points several metres apart. The official asset cannot do that on its own.

**Design response — approved approach for planning:**

| Role | Implementation |
|---|---|
| Connector at each end | The official asset, used at authored scale |
| Span between connectors | A separate tiled cable spline or a simple tube mesh, authored in-house as `Custom_Assets`, clearly labelled as custom |
| Short jumper runs | The official asset alone, where 0.58 m is correct |

This preserves the official asset in a meaningful gameplay role (the plug is the thing the player interacts with and the thing that visibly connects) while not pretending a 0.58 m cord is a 12 m power run. The custom span is not an official asset and must never be labelled as one.

### 5.4 Pre-emptive risk analysis

| ID | Risk | Reasoning | Mitigation |
|---|---|---|---|
| PC-01 | Asset is far shorter than the mechanic needs | Published 0.58 m length | Connector-plus-spline design; do not stretch the mesh |
| PC-02 | High triangle density | Megascans source quality | Decimate on a copy; target under 5,000 tris for a prop |
| PC-03 | 8K or 4K textures | Megascans default | Downscale to 1024; texel density is already generous |
| PC-04 | Displacement map absent in free tier | Listing says "high tier only" | Do not rely on displacement; use normal map |
| PC-05 | Specular and gloss maps do not map to URP/Lit metallic | Different workflow | Convert gloss to smoothness; discard specular |
| PC-06 | Pivot at plug or at cord midpoint | Unknown | Re-pivot to the plug face for snapping |
| PC-07 | Non-uniform scaling artifacts if stretched | Thin cylindrical geometry | Never non-uniformly scale; tile instead |

### 5.5 Required processing

1. Measure actual bounding box; confirm 0.58 m.
2. Count triangles; decimate to under 5,000 if above.
3. Re-pivot to the plug mating face.
4. Convert gloss to smoothness; pack mask map.
5. Downscale textures to 1024.
6. Build a socket-snap prefab with a defined connection transform.
7. Author a separate custom cable-span prefab for runs.
8. Add capsule colliders along the cord; no mesh collider.

### 5.6 Acceptance criteria

- Plug mates visually with the custom socket at 1:1 scale.
- No stretching in any prefab instance.
- Triangle count under 5,000.
- Textures at or below 1024.
- Mask map present; no magenta under URP.
- Snap transform aligns within 1 cm.

---

## 6. Asset 3 — Bridge

### 6.1 Published technical claims

| Property | Value | Source |
|---|---|---|
| Texture resolution | 4096 × 4096 | Description |
| Material | PBR, "all necessary textures" | Description |
| Formats | FBX, OBJ, glTF, GLB, USDZ | Listing |
| Span | Not published | — |
| Triangle count | Not published | — |
| Modularity | Not published | — |
| LODs | Not stated | — |
| Collision | Not stated | — |

### 6.2 Check results

| Check | Status | Reason / finding |
|---|---|---|
| File formats present | NOT PERFORMED | No archive |
| Mesh integrity | NOT PERFORMED | — |
| Scale | NOT PERFORMED | Span not published |
| Orientation | NOT PERFORMED | — |
| UVs | NOT PERFORMED | — |
| Materials | NOT PERFORMED | — |
| Textures present | NOT PERFORMED | 4K claimed |
| Missing dependencies | NOT PERFORMED | — |
| Polygon count | NOT PERFORMED | — |
| Normals | NOT PERFORMED | — |
| Collision suitability | NOT PERFORMED | Walkable deck required |
| URP compatibility | NOT PERFORMED | — |
| Optimisation need | NOT PERFORMED | 4K textures are the main concern |
| Blender conversion needed | NOT PERFORMED | Likely for modular splitting and LODs |

### 6.3 Pre-emptive risk analysis

| ID | Risk | Reasoning | Mitigation |
|---|---|---|---|
| BR-01 | Single non-modular mesh | Most marketplace bridges are one object | Measure span; if fixed, design ravines to the asset, not the reverse |
| BR-02 | 4K textures on a mid-distance object | Published 4096 | Downscale to 2048 hero, 1024 background |
| BR-03 | No collision | Not stated | Author deck mesh collider plus rail box colliders |
| BR-04 | Walkable surface has gaps or steps | Plank geometry | Add an invisible collision ramp over the deck if needed |
| BR-05 | Span too short for the ravine | Unknown | Scale the environment, or split and repeat a module on a copy |
| BR-06 | CC-BY attribution missed | Licence | Record credit before the asset enters a build |
| BR-07 | High triangle count on repeated instances | Unknown | LOD1 and LOD2 mandatory |

### 6.4 Required processing

1. Measure span, width, deck height and triangle count.
2. Determine whether the mesh is modular; document the result.
3. Split into modules on a copy if needed for variable spans.
4. Downscale textures.
5. Author deck and rail colliders.
6. Generate LOD1 and LOD2.
7. Add the attribution line to project credits.

### 6.5 Acceptance criteria

- Player can walk across the deck without snagging.
- Rails prevent falling.
- Span documented in metres.
- Textures at or below 2048 hero.
- LODs present and visually acceptable at 40 m.
- Attribution recorded.

---

## 7. Asset 4 — Military Radio

### 7.1 Published technical claims

| Property | Value | Source |
|---|---|---|
| Textures | 2K–4K, no UDIMs | Description |
| Meshes | 11 | Description |
| Topology | Triangulated | Description |
| Polycount | 260 – 23,600 triangles | Description |
| LODs | None | Description |
| Formats | FBX, Blender, Unreal Engine | Listing |
| Rig | Not stated | — |
| Animations | Not stated | — |

### 7.2 Check results

| Check | Status | Reason / finding |
|---|---|---|
| File formats present | NOT PERFORMED | No archive |
| Mesh integrity | NOT PERFORMED | — |
| Scale | NOT PERFORMED | Dimensions not published |
| Orientation | NOT PERFORMED | — |
| UVs | NOT PERFORMED | No UDIMs claimed; good |
| Materials | NOT PERFORMED | — |
| Textures present | NOT PERFORMED | — |
| Missing dependencies | NOT PERFORMED | — |
| Polygon count | NOT PERFORMED | Range published, per-mesh split unknown |
| Normals | NOT PERFORMED | — |
| Collision suitability | NOT PERFORMED | — |
| URP compatibility | NOT PERFORMED | — |
| Optimisation need | NOT PERFORMED | LODs absent |
| Blender conversion needed | NOT PERFORMED | Likely for LODs and part separation |

### 7.3 Pre-emptive risk analysis

| ID | Risk | Reasoning | Mitigation |
|---|---|---|---|
| MR-01 | No LODs | Explicitly stated | Generate LOD1 and LOD2 |
| MR-02 | 23,600 tri upper bound | Stated range | Use the high-poly only as the hero prop |
| MR-03 | 4K textures | Stated 2K–4K | Cap hero at 2048 |
| MR-04 | Eleven meshes with unclear hierarchy | Stated count | Map the hierarchy before prefabbing; name parts |
| MR-05 | Interactive parts not separated | Unknown | Separate knobs, handset and antenna on a copy |
| MR-06 | Unreal material instances in the UE package | Format offered | Use the FBX, not the `.uasset` |
| MR-07 | Scale unknown | Not published | Measure against a 1 m reference |
| MR-08 | Antenna thin geometry | Typical | Capsule collider, not mesh |

### 7.4 Required processing

1. Import FBX, not the Unreal package.
2. Map the eleven meshes and name them by function.
3. Measure scale and re-pivot.
4. Separate interactive parts on a copy: tuning knob, volume knob, handset, antenna, power switch.
5. Generate LOD1 and LOD2.
6. Cap textures at 2048 hero.
7. Author box collider on the casing plus small colliders on controls.
8. Build `PF_Military_Radio` with animation hooks for knob rotation and handset lift.

### 7.5 Acceptance criteria

- Eleven meshes accounted for and named.
- Interactive parts animate without intersecting the casing.
- LOD1 and LOD2 present.
- Hero texture at or below 2048.
- Triangle count recorded per mesh.
- Radio reads clearly at interaction distance under URP lighting.

---

## 8. Cross-asset findings

### 8.1 What the four assets have in common

| Finding | Consequence |
|---|---|
| All are static PBR props | No rigging, animation or shader dependency to resolve |
| All offer FBX | One import path for all four; no format divergence |
| All are free at Personal | No budget approval needed |
| All are login-gated | One blocker for the whole set |
| None publishes triangle counts except the Radio | Four unknowns until download |
| None publishes dimensions except the Cable | Scale is the top technical risk across the set |
| None ships URP materials | Conversion is mandatory for all four |

### 8.2 The three real technical risks

1. **Scale.** Only the Power Cable publishes a size. The other three must be measured, and marketplace props frequently import at 100× or 0.01× scale.
2. **Texture weight.** Two assets publish 4K. In a performance-balanced game, 4K on a crate-sized prop or a mid-distance bridge is waste. Downscaling is a certainty, not a maybe.
3. **The Power Cable's role.** The asset is a 0.58 m plug. The mechanic wants a cable run. This is a design constraint discovered before import, which is the cheapest possible time to discover it.

### 8.3 What is *not* a risk

- Shader complexity. These are opaque PBR props.
- Rigging. None required.
- Animation. None shipped; all interaction animation is authored in Unity.
- Licence cost. Zero for all four.
- Format lock-in. FBX is universal.

---

## 9. Blender conversion requirements

| Asset | Blender work required | Estimated effort |
|---|---|---|
| Wooden Crate | Re-pivot, optional lid cut, optional decimate | Low |
| Power Cable | Decimate, re-pivot, optional span authoring (separate custom asset) | Medium |
| Bridge | Measure, possible modular split, decimate for LODs, collider proxy | Medium to high |
| Military Radio | Part separation, LOD generation, decimate | Medium |

Rules:

1. Never open the file in `Original/`.
2. Copy to `Extracted/`, work there.
3. Save Blender sources in `Extracted/` as `<AssetName>_work.blend`.
4. Export only final meshes to `Unity_Ready/`.
5. Keep a written note of every destructive operation (decimate ratio, cut, merge).

---

## 10. URP conversion matrix

| Asset | Base map | Normal | Mask map needed | Emission | Transparency | Double-sided |
|---|---|---|---|---|---|---|
| Wooden Crate | Yes | Yes | Yes | No | No | No |
| Power Cable | Yes | Yes | Yes | No | No | No |
| Bridge | Yes | Yes | Yes | No | No | Maybe on rails |
| Military Radio | Yes | Yes | Yes | Optional dial glow | No | No |

All four use `Universal Render Pipeline/Lit`. None requires a custom shader. None requires Shader Graph. If a dial glow is added to the radio, use emission on the Lit material rather than a separate shader.

---

## 11. Performance budget proposal

Not validated. Proposed only.

| Asset | Tris LOD0 | Tris LOD1 | Tris LOD2 | Texture | Draw calls |
|---|---|---|---|---|---|
| Wooden Crate | ≤ 3,000 | ≤ 1,500 | ≤ 600 | 1024 | 1 |
| Power Cable | ≤ 5,000 | ≤ 2,500 | ≤ 1,000 | 1024 | 1 |
| Bridge | ≤ 20,000 | ≤ 10,000 | ≤ 4,000 | 2048 | 1–3 |
| Military Radio | ≤ 24,000 | ≤ 9,000 | ≤ 3,500 | 2048 | 1–2 |

These figures are targets for the audit to test against, not measurements. A build must confirm them before any performance claim is made.

---

## 12. Execution checklist for the day files arrive

Run in this order. Record every result in a new version of this document.

1. Hash each archive; add to register.
2. Extract to `Extracted/`; confirm original archive untouched.
3. List every file in the package; record formats, texture counts, texture sizes.
4. Open each FBX in Blender on a copy; record bounding box in metres.
5. Record triangle count per mesh.
6. Check normals and non-manifold geometry.
7. Check UV presence and obvious stretching.
8. Identify every material and its texture slots.
9. Identify missing dependencies.
10. Decide LOD strategy per asset.
11. Perform conversion and export to `Unity_Ready/`.
12. Import into a Unity 6 URP test scene.
13. Verify scale against a 1 m cube.
14. Verify materials render without magenta.
15. Assign colliders.
16. Build prefabs.
17. Capture screenshots as evidence.
18. Update this audit with `PASS` / `CONDITIONAL` / `FAIL` per check.
19. Update the register's acquisition and integration fields.
20. Only then mark any asset as integrated.

---

## 13. Sign-off

| Question | Answer |
|---|---|
| Were the four assets technically audited? | No. Their listings were audited; their files were not. |
| Is any asset ready for Unity? | No. |
| Is any asset verified against URP? | No. |
| Is the audit useful anyway? | Yes — it converts four listing pages into a risk register, a conversion standard and a 20-step execution plan, and it catches the Power Cable scale problem before any work is done. |
| What unblocks it? | Four downloaded archives in the four `Original/` folders. |

**Status: PRE-ACQUISITION AUDIT COMPLETE. FILE-LEVEL AUDIT NOT STARTED.**

<<<PAGEBREAK>>>

# GAMORA ASSET INTEGRATION MATRIX
## LAST SIGNAL — NEXUS FORGE

| Field | Value |
|---|---|
| Document ID | GAMORA-INT-001 |
| Version | 1.0 |
| Date | 2026-11-29 |
| Assets covered | 4 |
| Missions touched | 21 |
| Integration status | DESIGN ONLY — no asset imported |
| Governing rule | No asset may exist only as decoration |

---

## 1. The rule

GAMORA requires the four official assets to have meaningful gameplay roles. This document defines those roles so precisely that a reviewer can point at any instance of an asset in a level and name the mechanic it serves.

**Test for compliance.** For every placed instance, answer three questions:

1. What can the player *do* to it or *with* it?
2. What changes in the game state when they do?
3. Which mission objective or system does that change serve?

If any answer is "nothing", the instance is decoration and must be removed or given a function.

### 1.1 Three legitimate roles

| Role | Definition | Example |
|---|---|---|
| **Systemic** | The asset is the physical interface to a game system | Crate opens a loot table; radio opens a frequency |
| **Route** | The asset enables or blocks traversal | Bridge spans a ravine the player cannot otherwise cross |
| **State** | The asset visually communicates a state the player caused | Cable powered vs unpowered; crate searched vs unsearched |

### 1.2 One illegitimate role

| Role | Why it fails | What to do instead |
|---|---|---|
| Decoration | Contributes nothing to play | Give it a function, or move it to `Custom_Assets` as scenery |

---

## 2. Integration principles

| # | Principle | Consequence |
|---|---|---|
| P1 | **Diegetic first.** Interaction happens in the world, not in a menu. | Search a crate by holding on the lid, not by opening an inventory panel. |
| P2 | **Every interaction has a cost.** Time, noise, exposure or resource. | Searching a crate takes four seconds and makes noise. |
| P3 | **State persists.** What the player did remains true. | A searched crate stays searched across the session. |
| P4 | **Failure is legible.** A wrong action produces a clear, non-punitive result. | A mis-wired cable sparks and resets; it does not kill. |
| P5 | **The asset is the interface.** The official mesh is what the player touches. | Do not replace the radio with a UI panel; the player turns its knob. |
| P6 | **No new canon.** Integration must not contradict the Story Bible. | The radio is a fixed station, not Tidewatch. |
| P7 | **Performance-aware.** Instances are budgeted, not sprayed. | Crates are pooled and LOD'd; bridges are few. |

---

## 3. Summary matrix

| Asset | Primary mechanic | Secondary mechanic | Missions | System touched |
|---|---|---|---|---|
| Wooden Crate | Searchable container | Carry and stack for cover | M1, M2, M4, M5, M8, M9, M11, M12, M14, M17, M19, M20, M21, M22, M24, M25, M26, M29, M30 | Inventory, trust, evidence |
| Power Cable | Socket-to-socket connection | Cable tracing and continuity test | M6, M9, M12, M14, M26, M29, M30 | Power routing, relay repair, charger |
| Bridge | Route unlock across a gap | Weight-limited component transport | M4, M8, M17, M24, M25, M30 | Traversal, mission gating |
| Military Radio | Frequency tuning and receiving | Audio-log playback and two-way call | M2, M4, M6, M14, M22, M26, M28, M29, M30 | Communications, evidence, narrative |

### 3.1 Mission coverage table

| Mission | Crate | Cable | Bridge | Radio |
|---|---|---|---|---|
| M1 Dead Air | ● search wreck cargo | — | — | ○ aircraft set, damaged |
| M2 The Watch That Washed Ashore | ● cargo pod crate | — | — | ● cockpit set, recorder playback |
| M4 Footprints in the Salt | ● Warden supply crate | — | ● broken footbridge | ● Warden handset in pouch |
| M5 The People of Tideline | ● camp stores, stash | — | — | ○ camp receiver, ambient |
| M6 The First Relay | — | ● cable splice | — | ● relay receiver |
| M8 Green Roof | ● Pell's stores | — | ● basin crossing | — |
| M9 The Silverfall Spillway | ● maintenance stores | ● dam power routing | — | ○ dam intercom |
| M11 The Flooded Ward | ● medicine cabinets as crates | — | — | — |
| M12 The Faraday Pouch | ● lab supply crate | ● grounding strap | — | — |
| M14 The Quiet Wardens | ● truck cargo crate | ● truck sabotage | — | ● truck radio |
| M17 The Water Under Stone | ● survey team crate | — | ● trade passage span | ○ survey team set |
| M19 The Dry Dock | ● dock crates | — | — | ○ Kestrel's office set |
| M20 The Manifest | ● manifest lockbox | — | — | ○ harbor office set |
| M21 The Second Stash | ● stash crates | — | — | — |
| M22 The Dinner | ● kitchen stores | — | — | ● Ostrander's set |
| M24 The Ash Trail | ● survey hut crate | — | ● ridge crossing | — |
| M25 The Ridge Line | ● porter loads | — | ● switchyard bridge | ○ convoy radio |
| M26 The Reunion | ● Tower stores | ● charger link | — | ● Lumen comms |
| M28 The Ledger | — | — | — | ● Ledger terminal audio |
| M29 The Long Night | ● ammunition and medical crates | ● breaker and bank isolation | — | ● defence coordination |
| M30 Part A/B/C | ● Tower final stores | ● bank isolation | ● sea cave approach | ● PSN acknowledgement |

● primary use  ○ secondary or ambient use  — not used

---

## 4. Wooden Crate

### 4.1 Role

The crate is the game's **universal container interface**. It is how the player converts the world into resources. Every crate is a small decision: spend time and make noise to gain supplies, or move on.

### 4.2 Mechanic specification

| Property | Specification |
|---|---|
| Interaction | Hold interact for 1.5 s to open; 2.5 s to fully search |
| Camera | Third-person default; first-person inspection optional on open |
| Noise | Emits a search noise radius of 8 m; attracts patrols within that radius |
| Loot | Weighted table by crate tag: `medical`, `tools`, `food`, `electrical`, `warden`, `salvage` |
| Capacity | 2–4 items per crate |
| State | `Closed` → `Opening` → `Searched` → `Empty` |
| Persistence | State saved per instance ID |
| Failure | None; searching cannot fail, only cost time |
| Cancellation | Releasing interact before 1.5 s cancels with no noise |

### 4.3 Variants

| Variant | Tag | Loot bias | Visual state |
|---|---|---|---|
| Supply crate | `food` | Rations, water, salt | Intact |
| Medical crate | `medical` | Bandages, antiseptic, painkillers | White cross stencil |
| Tool crate | `tools` | Multitool parts, wire, tape | Open lid, tools visible |
| Electrical crate | `electrical` | Fuses, cells, cable ends | Scorched |
| Warden crate | `warden` | Rations, batteries, radio parts | Stencilled serial |
| Salvage crate | `salvage` | Scrap, components, manifest fragments | Weathered, rope-bound |

Variants are material and decal changes on the same mesh, not new geometry. This keeps the draw call and memory cost to one asset with a small material set.

### 4.4 Mission bindings

| Mission | Placement | Function | Why it matters |
|---|---|---|---|
| M1 | Wreck cargo nodes | First scavenging tutorial | Teaches the core loop |
| M2 | Cargo pod | Contains the manifest and Noor's letter | Story-critical evidence |
| M4 | Warden supply crate | Alternative to the pouch | Rewards exploration, risks alert |
| M5 | Camp stores | Food and water for the road | Establishes camp economy |
| M11 | Medicine cabinets | Driftward medicine supply | Raises Driftward trust |
| M19 | Dry dock crates | Salvage trade goods | Supports the deal route |
| M20 | Harbor Office lockbox | Manifest fragment | Evidence chain |
| M21 | Second Stash | Consolidated supplies | Logistics for Act IV |
| M22 | Kitchen stores | Dinner scene props | Social texture with function |
| M26 | Tower stores | Charger components | Feeds M29 |
| M29 | Defensive crates | Ammunition and medical resupply | Combat sustain |
| M30 | Final stores | Last resupply before the burst | Tension relief |

### 4.5 Anti-patterns

| Anti-pattern | Why it fails | Correction |
|---|---|---|
| A crate that cannot be opened | Pure decoration | Give it a loot table or remove it |
| Fifty crates in one room | Noise and time cost become meaningless | Cap at 4–6 per room |
| Every crate contains something | No decision | 30% empty, and show emptiness quickly |
| Loot appears in a UI list | Breaks P1 | Items drop into the world or into the hand |

### 4.6 Acceptance criteria

- Player can open and search a crate within 2.5 s.
- Searching emits noise that a patrol can hear.
- Crate state persists across a save and load.
- Empty crates read as empty within 0.5 s of looking.
- No crate exists in a shipping level without a loot table.

---

## 5. Power Cable

### 5.1 Role

The cable is the game's **connection primitive**. It is how the player turns a dead system into a live one. It appears wherever power, signal or continuity must be restored.

### 5.2 The scale constraint, restated

The official asset is **0.58 m long**. It is a plug with a short cord. It cannot span a room.

The integration therefore uses a **two-part visual grammar**:

| Part | Source | Function |
|---|---|---|
| Plug and cord end | Official Power Cable asset | The thing the player grabs, drags and inserts |
| Span | Custom tiled cable mesh in `Custom_Assets` | The visual distance between two plugs |

The player interacts with the official asset. The custom span is the wire between. This is honest, it keeps the official asset central, and it does not require stretching a 0.58 m prop into a 12 m lie.

### 5.3 Mechanic specification

| Property | Specification |
|---|---|
| Interaction | Grab plug, drag to socket, release to snap |
| Snap tolerance | 0.25 m radius; visual highlight on valid socket |
| Cable path | Spline from plug to socket, sagging under gravity |
| Validation | Continuity check: correct socket pair, correct polarity |
| Success | Material swaps to powered; hum audio; system state changes |
| Failure | Spark VFX, brief screen shake, plug pops out, no damage |
| Time cost | 2–4 s per connection |
| Noise | Small; 4 m radius |
| Persistence | Connection state saved |

### 5.4 Cable puzzle grammar

| Puzzle type | Description | Used in |
|---|---|---|
| **Direct link** | One plug, one socket | M12 grounding |
| **Pair matching** | Two plugs, two sockets, one correct pairing | M9 power routing |
| **Sequence** | Three connections in the correct order | M26 charger link |
| **Polarity** | Two sockets look identical; one is correct | M14 truck sabotage |
| **Continuity trace** | Follow a cable through a wall to find the break | M6 relay splice |

### 5.5 Mission bindings

| Mission | Placement | Function | Why it matters |
|---|---|---|---|
| M6 | Relay hut | Splice the cut cable | Proves the silence is deliberate |
| M9 | Dam control room | Route power to the lower gallery | Opens the component route |
| M12 | Shielded cabinet | Grounding strap before opening | Teaches safe procedure |
| M14 | Warden truck | Sabotage or restore the radio | Creates a diversion |
| M26 | Tower charger | Link the bank to the charger | Enables M29 |
| M29 | Bank room | Manual isolation lever and cable | Survive the assault |
| M30 | Bank room | Final isolation before the burst | Prevents a catastrophic discharge |

### 5.6 Anti-patterns

| Anti-pattern | Why it fails | Correction |
|---|---|---|
| Cable as static scenery | Decoration | Make at least one end interactive |
| Stretching the 0.58 m mesh | Visible texture distortion | Use the custom span |
| A cable puzzle with no feedback | Player cannot tell success from failure | Powered material, hum, and a HUD continuity icon |
| Instant connection | No cost, no tension | Require a hold and a snap |

### 5.7 Acceptance criteria

- Plug snaps to a valid socket within 0.25 m.
- Invalid socket produces a spark and a reset, never a soft-lock.
- Powered state is visually unmistakable at 5 m.
- Cable span follows terrain without clipping through walls.
- Every cable in a level is part of a puzzle or a state change.

---

## 6. Bridge

### 6.1 Role

The bridge is the game's **route authority**. It converts a gap from impassable to passable. It is the clearest expression of the game's repair theme: the player does not fight the island, she reconnects it.

### 6.2 Mechanic specification

| Property | Specification |
|---|---|
| Function | Traversal across a gap |
| States | `Intact` / `Damaged` / `Collapsed` / `Repaired` |
| Traversal | Walk, run, crouch; no jump required |
| Weight rule | Carrying a component slows movement by 40% and adds a sway |
| Fall | Falling from the deck triggers a respawn at the last safe point with a stamina cost |
| Repair | Requires planks, lashings and a hold interaction |
| Persistence | State saved |

### 6.3 State behaviour

| State | Player experience |
|---|---|
| Intact | Cross freely; the bridge is a shortcut |
| Damaged | Cross slowly; one section sags; sprinting causes a stumble |
| Collapsed | Cannot cross; must repair or find another route |
| Repaired | Cross freely; the repair is visible and permanent |

### 6.4 Mission bindings

| Mission | Placement | Function | Why it matters |
|---|---|---|---|
| M4 | Collapsed footbridge | Repair or wade | First route choice under patrol pressure |
| M8 | Rain basin | Build a temporary crossing | Teaches construction |
| M17 | Trade passage span | Cross a flooded gap | Escape route |
| M24 | Ridge crossing | Reach the survey hut | Component D route |
| M25 | Switchyard approach | Move the cells across | Logistics climax |
| M30 | Sea cave approach | Reach the Tower's base | Final approach |

### 6.5 The component transport rule

Bridges are where the game's custody rules become physical. Carrying Component C across a damaged bridge:

- Movement speed drops.
- The camera sways.
- A stumble risks a damage roll on the component.
- The player can set the component down, cross, and return for it — at a time cost.

This makes the bridge a decision, not a corridor.

### 6.6 Anti-patterns

| Anti-pattern | Why it fails | Correction |
|---|---|---|
| A bridge over nothing | Decoration | Every bridge spans a real gap with a real consequence |
| A bridge that cannot be crossed | Frustration | Provide a repair path or an alternate route |
| Invisible collision mismatch | Player snags or falls unfairly | Author a collision ramp over the deck |
| Bridge spam | Visual noise, performance cost | One bridge per gap; reuse the module |

### 6.7 Acceptance criteria

- Player crosses without snagging at any speed.
- Falling is possible and survivable.
- Repair is visible and permanent.
- Component carry is slower and riskier on a damaged bridge.
- No bridge exists without a gap and a destination.

---

## 7. Military Radio

### 7.1 Role

The radio is the game's **voice interface**. It is how the island speaks, how the player listens, and how the final acknowledgement arrives. It is the thematic centre of a game about signal.

### 7.2 Continuity guard

Tidewatch is the player's field terminal. It is not this asset. The Military Radio is used for:

- Fixed stations (relay hut, Lumen, Tower).
- Vehicle sets (Warden truck, skiff).
- The aircraft's comm set in the wreck.

This distinction preserves the Story Bible's technology hierarchy and prevents the radio from becoming a magic omni-device.

### 7.3 Mechanic specification

| Property | Specification |
|---|---|
| Interaction | Approach, hold to power, then tune |
| Tuning | Rotary control with a frequency band; static resolves into voice at the correct band |
| Bands | 4 bands; 1 correct per objective |
| Feedback | Static, heterodyne whine, then a clear carrier |
| Audio logs | Some bands play a recorded log instead of a live voice |
| Two-way | A few bands open a dialogue prompt |
| Power | Some sets need a cable connection first |
| Persistence | Tuned band saved per set |

### 7.4 Interaction loop

1. Player approaches the set.
2. Prompt: `Hold to power`.
3. Set hums; static plays.
4. Player turns the tuning knob; the static changes pitch.
5. Near the correct band, a heterodyne whine appears.
6. On the correct band, the carrier locks and audio plays.
7. A subtitle and a log entry are added.
8. The objective updates.

### 7.5 Mission bindings

| Mission | Placement | Function | Why it matters |
|---|---|---|---|
| M1 | Aircraft comm set | Damaged; produces the first voice fragment | Inciting incident |
| M2 | Cockpit set | Plays Maren's recorder | Confirms his death |
| M4 | Warden handset | Overheard order | Reveals the cover-up |
| M6 | Relay receiver | Decodes the quiet-window burst | Act I turn |
| M14 | Truck radio | Strand and Vask argument | Reveals the hunt |
| M22 | Ostrander's set | Noor's recorded whisper | Act IV turn |
| M26 | Lumen comms | Noor's live voice | Reunion |
| M28 | Ledger terminal | Wreck accounting audio | Evidence |
| M30 | PSN receiver | The acknowledgement | Resolution |

### 7.6 Anti-patterns

| Anti-pattern | Why it fails | Correction |
|---|---|---|
| Radio as a menu | Breaks P1 | Tune the physical knob |
| Instant correct band | No tension | Require a search across four bands |
| Radio that works without power | Ignores the cable system | Require a cable connection first |
| Every radio says something | No silence, no meaning | Some bands are dead; silence is content |

### 7.7 Acceptance criteria

- Tuning produces continuous audio feedback.
- Correct band locks within 0.5 s of alignment.
- Subtitle appears with the audio.
- Log entry is created.
- Radio without power produces no audio and a clear prompt.
- The M30 acknowledgement is delivered through this asset, not a cutscene overlay.

---

## 8. Cross-asset combinations

The strongest integrations use two or more assets in one beat. These are the moments that justify the set.

### 8.1 The relay (M6)

| Step | Asset | Action |
|---|---|---|
| 1 | Crate | Search the relay hut stores for a splice kit |
| 2 | Cable | Trace the cut, connect the splice |
| 3 | Radio | Power the receiver, tune to the burst |

Three assets, one mission, one act turn.

### 8.2 The dam (M9)

| Step | Asset | Action |
|---|---|---|
| 1 | Crate | Find the maintenance key and seals |
| 2 | Cable | Route power to the lower gallery |
| 3 | Bridge | Cross the spillway catwalk |

### 8.3 The truck (M14)

| Step | Asset | Action |
|---|---|---|
| 1 | Crate | Search the truck bed for tools |
| 2 | Cable | Pull the ignition or radio lead |
| 3 | Radio | Listen to the patrol's response |

### 8.4 The charger (M26 → M29)

| Step | Asset | Action |
|---|---|---|
| 1 | Crate | Recover charger components from Tower stores |
| 2 | Cable | Link the bank to the charger |
| 3 | Radio | Confirm the link with Noor |

### 8.5 The final hour (M30)

| Step | Asset | Action |
|---|---|---|
| 1 | Bridge | Cross the sea cave approach |
| 2 | Cable | Isolate the bank |
| 3 | Crate | Final resupply |
| 4 | Radio | Receive the acknowledgement |

---

## 9. System integration

| Existing system | How the assets plug in |
|---|---|
| Tidewatch | Remains the player's terminal; radios are separate fixed sets |
| Quiet Limit gauge | Unaffected; the cable and radio do not change d |
| Component custody | Crates store components; bridges test the carry rule |
| Evidence chain | Crates hold manifest fragments; radios play recordings |
| Faction trust | Crate loot can be shared or hoarded; radio eavesdropping raises alert |
| Warden alert | Crate noise and radio use raise alert |
| Hard Pulse | Radios go dead during a pulse; this is a designed beat |

---

## 10. Implementation phasing

| Phase | Assets | Deliverable | Dependency |
|---|---|---|---|
| 0 | None | Folder contract and prefab naming | Complete |
| 1 | Crate | Searchable container prefab and loot tables | Asset download |
| 2 | Cable | Plug, socket, span and continuity system | Asset download |
| 3 | Radio | Tuning, audio and log system | Asset download |
| 4 | Bridge | Traversal, states and repair | Asset download |
| 5 | All | Cross-asset beats in M6, M9, M14, M26, M30 | Phases 1–4 |

Crate first because it is the simplest and touches the most missions. Bridge last because it needs level geometry to span.

---

## 11. Verification plan

| Test | Method | Pass condition |
|---|---|---|
| Crate search | Manual, 20 repetitions | Completes in under 2.5 s; noise triggers a patrol |
| Cable snap | Manual, 20 attempts | Snaps within 0.25 m; no soft-lock on invalid socket |
| Cable span | Visual, 10 placements | No clipping through walls or terrain |
| Bridge traversal | Manual, 20 crossings | No snag; fall is survivable |
| Bridge carry | Manual, 10 crossings with component | Speed reduction and sway present |
| Radio tuning | Manual, 20 tunes | Correct band locks; audio and subtitle match |
| Radio power | Manual, 5 sets | No audio without cable |
| Cross-asset | M6, M9, M14, M26, M30 | All three or four assets usable in sequence |

No test in this table has been run. The table defines what must be run once assets exist.

---

## 12. Compliance statement

| GAMORA requirement | How this matrix satisfies it |
|---|---|
| Crate: searchable supply containers, resource collection, abandoned camps | §4 — loot tables, search mechanic, camp placements |
| Cable: generator repair, radio restoration, electrical puzzles, power routing | §5 — five puzzle types, six missions |
| Bridge: ravine/river traversal, environmental challenges, route access | §6 — four states, six missions, carry rule |
| Radio: communication restoration, radio interaction, signal objectives | §7 — tuning loop, nine missions, final acknowledgement |
| Not decoration only | §1 rule, §4.5, §5.6, §6.6, §7.6 anti-patterns |

**Status: design complete, implementation blocked on asset acquisition.**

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