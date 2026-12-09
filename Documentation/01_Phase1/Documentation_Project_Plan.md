# LAST SIGNAL — DOCUMENTATION PROJECT PLAN

**Project:** LAST SIGNAL
**Competition:** GAMORA 2026 Gaming Buildathon & Interactive Expo
**Team:** NEXUS FORGE
**Studio brand:** RK VANTAGE GAMES
**Document:** Documentation Project Plan
**Version:** 1.0
**Status:** Phase 1 deliverable
**Prepared:** 29 November 2026

---

## 1. Objective

Produce a complete, internally consistent, professionally formatted documentation set for LAST SIGNAL that can be handed to a build team without further explanation, and that tells the truth about what is known, what is reconstructed and what is unverified.

The plan covers documentation only. It does not authorise Unity implementation, code changes or asset production.

---

## 2. Scope

### 2.1 In scope

- Source discovery, extraction and provenance audit.
- Full Part 1 Story Bible: world, characters, factions, locations, five acts, M1–M30, systems, communications, endings, dialogue reference, competition alignment.
- Full Part 2 Production and Implementation Bible: design, player, AI, mission matrix, environment, assets, official Fab assets, UI, audio, cinematics, Unity architecture, Blender pipeline, performance, testing, build, schedule, vertical slice, registers.
- Independent audit and correction pass.
- DOCX and PDF production, combined Master Bible, registers and delivery report.

### 2.2 Out of scope

- Unity project creation, scenes, prefabs, scripts or builds.
- Blender modelling, rigging or animation.
- Audio recording, voice casting or music production.
- Fab asset download, purchase or licence acquisition.
- Playtesting, performance profiling or platform certification.
- Marketing, trailer, pitch deck or store page.

### 2.3 Constraints

| Constraint | Effect |
|---|---|
| No original v3.3–v3.6.2 files | Reconstruction must be labelled; no verbatim claims |
| No official GAMORA content rules | Conservative content posture; compliance marked unverified |
| No asset licence evidence | No ownership claims; fallbacks defined |
| No build or playtest | All durations and frame rates unverified |
| Documentation-only phase | No Unity or Blender output |
| Single authoring session | Consistency enforced by canon map and automated checks |

---

## 3. Deliverables

### 3.1 Phase 1 — Discovery and audit

| # | Deliverable | Path | Acceptance |
|---|---|---|---|
| 1 | Source Recovery Register | `01_Phase1/Source_Recovery_Register.md` | Every source listed with version, sections, gaps, conflicts, reliability |
| 2 | Story Bible Master Outline | `01_Phase1/Story_Bible_Master_Outline.md` | Part 1 and Part 2 outlines, mission map, canon map |
| 3 | Documentation Gap Report | `01_Phase1/Documentation_Gap_Report.md` | Every gap classified, with owner and action |
| 4 | Documentation Project Plan | `01_Phase1/Documentation_Project_Plan.md` | Phases, roles, QA, acceptance, risks |

### 3.2 Phase 2 — Part 1 Story Bible

| # | Deliverable | Path | Acceptance |
|---|---|---|---|
| 5 | Story Bible Part 1 v1.1 | `02_Story_Bible/LAST_SIGNAL_Story_Bible_Part_1_v1.1.md` | Sections A–M complete; 30 missions + D12; four endings; four frame layouts |
| 6 | Part 1 checklist and self-audit | `02_Story_Bible/PART1_COMPLETION_CHECKLIST_AND_SELF_AUDIT.md` | Every required element checked; gaps admitted |

### 3.3 Phase 3 — Part 2 Production Bible

| # | Deliverable | Path | Acceptance |
|---|---|---|---|
| 7 | Production & Implementation Bible Part 2 v1.0 | `03_Production/LAST_SIGNAL_Production_Implementation_Bible_Part_2_v1.0.md` | Sections A–S complete; 30-mission matrix; registers |
| 8 | Part 2 checklist and technical risk report | `03_Production/PART2_COMPLETION_CHECKLIST_AND_TECHNICAL_RISK_REPORT.md` | Every feature has priority, dependency, acceptance criteria |

### 3.4 Phase 4 — Audit

| # | Deliverable | Path | Acceptance |
|---|---|---|---|
| 9 | Master Audit Report | `04_Audit/Master_Audit_Report.md` | 25 audit areas; every issue rated |
| 10 | Story Continuity Matrix | `04_Audit/Story_Continuity_Matrix.md` | M1–M30 continuity, custody, travel, branches |
| 11 | Technical Consistency Report | `04_Audit/Technical_Consistency_Report.md` | QU, frames, Quiet Limit, thresholds, M26 topology |
| 12 | GAMORA Compliance Checklist | `04_Audit/GAMORA_Compliance_Checklist.md` | Seven requirements + asset + content status |
| 13 | Corrected Part 1 and Part 2 | same paths, version bumped | Safe corrections applied; human decisions preserved |

### 3.5 Phase 5 — Final production

| # | Deliverable | Path | Acceptance |
|---|---|---|---|
| 14 | Part 1 DOCX | `Final/…Part_1_v1.1.docx` | Opens; styled; TOC; page numbers; no blank pages |
| 15 | Part 1 PDF | `Final/…Part_1_v1.1.pdf` | Renders; readable; page count verified |
| 16 | Part 2 DOCX | `Final/…Part_2_v1.0.docx` | As above |
| 17 | Part 2 PDF | `Final/…Part_2_v1.0.pdf` | As above |
| 18 | Master Bible DOCX | `Final/…Master_Bible_v1.0.docx` | Contains both parts in full |
| 19 | Master Bible PDF | `Final/…Master_Bible_v1.0.pdf` | As above |
| 20 | Master Audit PDF | `Final/Master_Audit_Report.pdf` | As above |
| 21 | Registers | `05_Registers/*.md` + PDFs | Mission, asset, character, location, dependency, testing |
| 22 | Final Delivery Report | `Final/FINAL_DELIVERY_REPORT.md` | Every file, size, status, limitation |

---

## 4. Work Breakdown and Sequence

| Phase | Work | Depends on | Output |
|---|---|---|---|
| 1.1 | Discover and extract sources | — | Extracted text, hashes |
| 1.2 | Build recovery register | 1.1 | Register |
| 1.3 | Build outline | 1.2 | Outline |
| 1.4 | Build gap report and plan | 1.2 | Gap report, plan |
| 2.1 | Part 1 front matter, A–C | 1.3 | Canon foundation |
| 2.2 | Part 1 D–G | 2.1 | Cast, factions, locations, acts |
| 2.3 | Part 1 H (M1–M30) | 2.2 | Mission canon |
| 2.4 | Part 1 I–L | 2.3 | Systems, endings, dialogue |
| 2.5 | Part 1 M and appendices | 2.4 | Compliance, tables |
| 2.6 | Part 1 self-audit | 2.5 | Checklist |
| 3.1 | Part 2 A–D | 2.6 | Production and design |
| 3.2 | Part 2 E | 3.1 | Mission matrix |
| 3.3 | Part 2 F–H | 3.2 | Environment, assets, Fab |
| 3.4 | Part 2 I–K | 3.3 | UI, audio, cinematics |
| 3.5 | Part 2 L–N | 3.4 | Architecture, Blender, performance |
| 3.6 | Part 2 O–S | 3.5 | Testing, build, schedule, slice, registers |
| 3.7 | Part 2 risk report | 3.6 | Checklist |
| 4.1 | Continuity matrix | 3.7 | Matrix |
| 4.2 | Technical report | 4.1 | Report |
| 4.3 | Compliance checklist | 4.2 | Checklist |
| 4.4 | Master audit | 4.3 | Audit |
| 4.5 | Apply corrections | 4.4 | v1.1 / v1.0 corrected |
| 5.1 | Markdown → DOCX | 4.5 | DOCX set |
| 5.2 | Markdown → PDF | 5.1 | PDF set |
| 5.3 | Verification | 5.2 | Page counts, text parity |
| 5.4 | Delivery report | 5.3 | Report |

---

## 5. Roles

| Role | Responsibility | Current assignment |
|---|---|---|
| Project owner | Canon approval, human decisions, asset licence | Not named in sources |
| Narrative director | Story, characters, missions, dialogue reference | Documentation lead |
| Technical writer | Structure, consistency, terminology | Documentation lead |
| Game systems architect | Rules, power, frames, progression | Documentation lead |
| Production lead | Scope, schedule, risk, vertical slice | Documentation lead |
| Art lead | Environment, characters, asset budgets | To be assigned |
| Tech lead | Unity architecture, performance, builds | To be assigned |
| QA lead | Test plan, regression, platform | To be assigned |
| Producer | External verification, GAMORA liaison | To be assigned |

> **Note:** the sources name no team members. Role assignment is a production action, not a recovered fact.

---

## 6. Documentation Standards

### 6.1 Structure

- One `#` title per document.
- Numbered `##` sections matching the commission's required letters.
- `###` for subsections; no deeper than `####`.
- Every table has a header row.
- No empty sections, no "TBD", no "refer to previous document".

### 6.2 Provenance

- Every claim that is not a direct competition fact carries a label.
- Reconstructed rules are named as rules, not slipped into prose.
- Durations carry "(estimated, unverified)".
- External dependencies carry "EXTERNAL VERIFICATION REQUIRED".

### 6.3 Terminology

| Term | Rule |
|---|---|
| QU | Energy unit. Never current, power or voltage. |
| Mast | One of seven Array coupling masts. The Tower mast head is not one of the seven. |
| Burst | One 0.4-second, 64-symbol transmission. |
| Frame | The logical content carried by one burst. |
| Chain | The four components A–D plus their installation path. |
| Bank | 10 QU buffer plus six 20 QU cells. |
| D12 | Decision gate after M28, before M29. Not a mission. |
| PSN | Off-island signals authority. Fictional. |
| Hard Pulse | Scheduled high-energy interference event. |
| Quiet window | Deliberate suppression period. |

### 6.4 Length targets

| Document | Target | Rationale |
|---|---|---|
| Source Recovery Register | 3,000–5,000 words | Audit detail |
| Master Outline | 2,500–4,000 words | Structure |
| Gap Report | 2,500–4,000 words | Honest gap accounting |
| Project Plan | 2,000–3,000 words | Execution |
| Part 1 Story Bible | 28,000–36,000 words | Full narrative document |
| Part 2 Production Bible | 24,000–32,000 words | Full production document |
| Audit set | 8,000–12,000 words | Independent review |
| Registers | 6,000–9,000 words | Traceability |

---

## 7. Quality Assurance

### 7.1 Automated checks

| Check | Method | Pass condition |
|---|---|---|
| Required section presence | Script scans headings against a required list | 100% present |
| Empty section detection | Script flags heading followed by another heading | 0 |
| Placeholder detection | Search for "TBD", "TODO", "refer to", "same as above", "[…]" | 0 |
| Mission count | Count `### M1` … `### M30` | 30 + D12 |
| Frame totals | Script sums symbols and bits per layout | 64 symbols; 128 or 256 bits |
| Duration sum | Script sums mission minutes | 486 |
| Ending count | Count ending headings | 4 |
| Character count | Count character entries | 14 |
| Cross-reference | Every mission in Part 1 exists in Part 2 | 30/30 |
| Markdown table integrity | Every table row has consistent pipe count | 0 mismatches |

### 7.2 Manual checks

- Read every mission opening and ending for continuity.
- Read every character arc against the mission outcomes.
- Check component custody against decision 6.
- Check every ending gate against the Quiet Limit table.
- Check that no reconstructed passage is labelled recovered.
- Check that no external fact is asserted as verified.

### 7.3 Document production checks

| Check | Pass condition |
|---|---|
| DOCX opens in a word processor | Opens without repair prompt |
| PDF opens and text extracts | Non-empty text on every page |
| Page count | Matches generator log; no zero-page file |
| Blank pages | 0 |
| Table overflow | No table wider than the text frame |
| TOC | Present and matches headings |
| Headers/footers | Present on body pages |
| Cover | Present, no page number |
| Content parity | Section headings in DOCX/PDF match Markdown |

---

## 8. Schedule

The schedule is expressed in relative working blocks because no competition deadline is recorded in any source.

| Block | Duration | Work | Gate |
|---|---|---|---|
| B1 | 1 session | Discovery, extraction, register | Sources accounted for |
| B2 | 1 session | Outline, gap report, plan | Phase 1 signed off |
| B3 | 3 sessions | Part 1 A–G | Canon stable |
| B4 | 3 sessions | Part 1 H | 30 missions drafted |
| B5 | 2 sessions | Part 1 I–M, appendices | Part 1 complete |
| B6 | 3 sessions | Part 2 A–H | Design and assets complete |
| B7 | 2 sessions | Part 2 I–N | Implementation complete |
| B8 | 2 sessions | Part 2 O–S, registers | Part 2 complete |
| B9 | 2 sessions | Audit and corrections | Audit signed off |
| B10 | 1 session | DOCX/PDF production | Files verified |
| B11 | 1 session | Delivery report | Handover |

**Critical path:** Part 1 §H → Part 2 §E → audit → corrections → document production. A delay in mission canon delays everything downstream.

---

## 9. Risks

| # | Risk | Likelihood | Impact | Mitigation |
|---|---|---|---|---|
| R1 | Original drafts never surface | High | High | Permanent reconstruction labelling; no verbatim claims |
| R2 | GAMORA rules contradict planned content | Medium | High | Conservative content posture; early organizer query |
| R3 | Fab assets are paid or incompatible | Medium | High | Fallbacks defined; verify before asset lock |
| R4 | Scope exceeds team capacity | High | High | Vertical slice is the primary deliverable; full campaign is documentation |
| R5 | Mission canon drifts between documents | Medium | High | Canon map + automated cross-reference |
| R6 | Technical rules contradict under scrutiny | Medium | Medium | Technical consistency report; single source of truth for QU and frames |
| R7 | Document generation fails | Low | Medium | Two independent paths: DOCX via python-docx, PDF via Chrome print |
| R8 | Duration claims are challenged | High | Medium | Every duration labelled unverified |
| R9 | Accessibility added too late | Medium | Medium | Baseline defined now |
| R10 | Single-author bias in audit | High | Medium | Audit uses fixed checklists and explicit pass/fail criteria |

---

## 10. Change Control

1. Any change to canon after Part 1 v1.1 requires a change note with an ID, reason and affected sections.
2. The ten approved decisions cannot be changed by the documentation team. Only the owner can amend them.
3. A reconstructed rule may be promoted to canon only by explicit owner approval.
4. Any change to mission count, component count, bank capacity, frame parameters or ending count is a **major** change and requires a full continuity re-run.
5. Corrections that do not alter meaning (typos, table alignment, terminology) are applied directly and logged in the audit.

---

## 11. Definition of Done

The documentation set is done when:

- All 22 deliverables exist at their stated paths.
- Automated checks pass.
- Every mission, character, faction, location and ending has a complete entry.
- Every Part 1 mission has a Part 2 implementation entry.
- The audit has no unexplained CRITICAL issue.
- All DOCX and PDF files open, contain text, and have verified page counts.
- The Final Delivery Report lists every file with size and verification status.
- The remaining limitations are stated without euphemism.

---

*End of Documentation Project Plan v1.0*
