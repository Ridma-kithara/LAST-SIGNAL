# PART 1 — OWNER APPROVAL RECORD

**Project:** LAST SIGNAL
**Team:** NEXUS FORGE
**Studio brand:** RK VANTAGE GAMES
**Document:** Story Bible — Part 1, version 1.4
**Approval date:** 29 November 2026
**Status:** `[OWNER-APPROVED]` — all seven proposals approved and integrated. **Nothing in this file remains pending.**

---

## 1. What this file is

This file was created as an approval request for seven proposals in Part 1 §A.5.5. On 29 November 2026 the project owner approved all seven in a single instruction. It is now the record of that approval, not a request for one.

| Category | Meaning | Current state |
|---|---|---|
| Approved owner decision | Binding; outranks every other tier | Ten decisions (§A.9) and seven proposals (this file) |
| Reconstructed canon | Accepted working canon, derived from the reconstructed source | §A.5.3 |
| New development | Added by NEXUS FORGE; binding but not recovered | §A.5.4, §D.17 |
| Pending owner approval | Canon for documentation only, provisional for production | **None** |

The ten decisions in §A.9 were already approved and were not reopened. The seven proposals below were approved on the date shown and are now production canon.

---

## 2. The seven approvals

| # | Proposal | Decision | Date | Integrated in | Verification |
|---|---|---|---|---|---|
| P-01 | Safe / Strain / Fracture / Sealed consequences | **APPROVED** | 29 Nov 2026 | §K.1.3, §K.1.4, §K.6, §K.8.1 | Deterministic rule table matches §J.2.5 for all eight mast counts; Counterweight override stated; consequences for island, people, rescue and transmission stated |
| P-02 | Reconstructed frame layouts | **APPROVED** | 29 Nov 2026 | §J.5, §J.5.0–§J.5.5 | Four layouts close at 64 symbols and 384 bits; FEC 18/36, 22/88, 14/56; padding 2 and 4 zero bits declared; `[FICTIONAL TECH]` at section level |
| P-03 | M26 diagnostic service-feed rule | **APPROVED** | 29 Nov 2026 | §J.2.8, M26, Part 2 §E M26 | 13 QU from the dam feed, 15 QU dummy load, charger open and handle removed, bank 0 before/during/after; anti-transfer rule stated |
| P-04 | Supporting cast: Vask, Tal, Pike, Rusk | **APPROVED** | 29 Nov 2026 | §D.11–§D.14, §D.17, §L.2, §L.3.14 | Register with role, faction, age and coverage; ages 36 / 44 / 46 / 46; all four stay `[NEW DEVELOPMENT]` |
| P-05 | Manifest fallback acquisition | **APPROVED** | 29 Nov 2026 | M20.1, M22, D12, Part 2 §E M20/M22/D12 | Single-attempt bonded copy before D12; Partial Evidence only; no second original; chronology guard stated |
| P-06 | Accessibility scope | **APPROVED** | 29 Nov 2026 | Part 2 §I.15 | 17 mandatory features, 7 deferred, 10 tests, 8 acceptance criteria, six non-goals |
| P-07 | Vertical slice content | **APPROVED** | 29 Nov 2026 | Part 2 §R | Scope boundary, start and completion conditions, required content, exclusions, completion definition, 12 acceptance criteria |

---

## 3. What changed for each proposal

### P-01 — Ending consequences

Before approval the four tiers existed in §J.2.5 and were shown in the §K.6 matrix, but no single section stated how the tier is computed or what it does to the island, the people, the rescue and the transmission. §K.1.3 now gives the determination function and a nine-row truth table; §K.1.4 lists the four console readouts; §K.8.1 states all four consequences per tier. The four tiers remain meaningfully different: Safe changes nothing permanent, Strain opens a spring and shifts the acoustics, Fracture closes the lower Hollows, Sealed closes the Throat. The tier never changes whether rescue comes, only what it finds. No ending, mission or formula changed.

### P-02 — Frame layouts

The layouts were already closed arithmetically. Approval added the label at section level and a no-validation clause, and completed the padding statement: the 14/56 block now records 9.33 symbols explicitly, matching the 14.67 figure already given for the 22/88 block. Nothing in the four tables changed. The 64-symbol, 6-bit, 384-bit, 160-baud, 0.4-second frame is unchanged.

### P-03 — M26 diagnostic

The rule was already correct in M26. Approval made it enforceable: §J.2.8 now states three physical conditions that keep the diagnostic off the bank, an arithmetic check (13 QU into a 15 QU load leaves 2 QU of headroom and no charge), and a rule that a later draft needing charge at M26 must remove the diagnostic rather than make it charge. Part 2 §E M26 now requires the bank meter to be read-only and to read 0 throughout.

### P-04 — Supporting cast

Approval added §D.17, a single register for the four characters, and a dialogue profile for Rusk in §L.3.14. It also surfaced established facts into the missions that were missing them: Rusk's 1997 objection now appears in the M11 ward log, and the Retune Model header in M28 names her. No new backstory was invented; every added line restates material already in §C and §D.14. All four remain labelled `[NEW DEVELOPMENT]`.

### P-05 — Manifest fallback

Before approval, Part 2 said only that the manifest "can be copied later", with no rule. M20.1 now defines who can obtain the bonded copy, when, where, at what cost, what it yields and what it cannot yield. M22 provides the social route through Ostrander under an accepted truce. D12 checks the flag and closes the route when the window closes. The copy never creates a second original and never upgrades Partial Evidence to Full on its own.

### P-06 — Accessibility

The eight-row table and four criteria became a specification: 17 mandatory features with implementation location and test ID, 7 explicitly deferred features, six things accessibility must not do, seven implementation requirements, ten tests and eight acceptance criteria. The hard constraint is unchanged: no accessibility setting may disable an ending.

### P-07 — Vertical slice

The slice was already defined by included content, flow and acceptance criteria. Approval added the scope boundary (what the slice is and is not), fixed start and completion conditions, the required content list across missions, environments, characters, systems, UI, audio and testing, an exclusion table with reasons, and a definition of a complete slice. The slice remains Act I at 53 minutes; it is explicitly not the campaign.

---

## 4. Conditions attached to the approval

| # | Condition | Effect |
|---|---|---|
| AC-1 | P-02 and P-03 are approved as fiction. No real-world engineering, cryptography or radio-standard validation is claimed. | The `[FICTIONAL TECH]` labels stay. No external claim may cite them as validated. |
| AC-2 | P-04 is approved as new development. No recovered-source claim may be made for the four characters. | §D.17 and Appendix E keep the `[NEW DEVELOPMENT]` label. |

---

## 5. The three narrative items, now resolved

These were recorded as D-01 to D-03 in the previous version of this file. They were resolved by evidence, not by approval.

| # | Item | Resolution | Basis |
|---|---|---|---|
| D-01 | Hal Pike in M23 | Hal has **no M23 scene**. §D.13.7's M23 sentence was replaced with a general behavioural trait, and his final appearance is M19 with an optional M20. | The M23 cast table and Part 2 §E M23 list only Rowan, Isha, Miri, Vask (radio) and Strand (radio). No text places Hal there. |
| D-02 | Pell's final appearance | **M28, optional.** The D.16 range "M8–M30" was wrong and is corrected. | §D.10 records "Optional, M28"; no mission after M28 casts him. |
| D-03 | Does an epilogue count as an appearance? | **No.** §D.0.1 defines five appearance classes and rules that only a depicted scene moves the final appearance. | Applying the rule corrected Nuwan and Isha (no M30 scene), Kestrel (M25 conditional was missing), Hal (M23 and M29 unsupported) and Rusk (records only). |

---

## 6. Recording future changes

If a later change reverses any approved item, record it as a new change class under Part 2 §A.10, bump the Part 1 version, and add a row to the Master Audit Report. Do not edit this record: it states what was approved on 29 November 2026.

---

## 7. Sign-off

| Role | Name | Date | Status |
|---|---|---|---|
| Project owner (approval authority) | Owner | 29 Nov 2026 | Approved |
| Documentation lead | NEXUS FORGE | 29 Nov 2026 | Integrated |
| Audit lead | Independent pass | 29 Nov 2026 | Verified |

*End of approval record.*
