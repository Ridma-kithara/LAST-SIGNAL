# LAST SIGNAL — FINAL OWNER APPROVAL AND RELEASE REPORT

**Project:** LAST SIGNAL
**Team:** NEXUS FORGE
**Studio brand:** RK VANTAGE GAMES
**Competition:** GAMORA 2026 Gaming Buildathon & Interactive Expo
**Release:** Story Bible Part 1 v1.4 · Production & Implementation Bible Part 2 v1.2
**Approval date:** 29 November 2026
**Report date:** 29 November 2026
**Report status:** `[OWNER-APPROVED]` release, documentation complete, external items open
**Prepared by:** Documentation lead, NEXUS FORGE
**Verification:** `04_Audit/final_verification.py` (43 checks) and `04_Audit/deliverable_checks.py` (5 volumes)

---

## 1. Executive summary

On 29 November 2026 the project owner approved all seven open proposals, P-01 to P-07. This report records the single controlled pass that integrated them, closed the four open audit items (M-01 to M-04) and the three narrative items (D-01 to D-03), re-verified the documentation set, and rebuilt every deliverable.

**Result:** the documentation is complete and internally consistent. All 43 automated checks pass. All five PDF/DOCX pairs pass integrity checks. No mission, duration, ending, faction, location, component, frame layout, energy constant or tier threshold changed. The ten previously approved decisions are unchanged.

**What this report does not claim:** the game is not built, no playtest has been run, no performance has been measured, 0 of 4 Fab assets have been downloaded, and GAMORA has not signed off. Those are disclosed as `[BLOCKED]` or `[UNVERIFIED]` in §8 and §9. They are not defects in the documentation and no edit can close them.

---

## 2. Approval basis

| Item | Decision | Date | Status |
|---|---|---|---|
| P-01 | Safe / Strain / Fracture / Sealed consequences | 29 Nov 2026 | `[OWNER-APPROVED]` `[IMPLEMENTED]` `[VERIFIED]` |
| P-02 | Reconstructed frame layouts | 29 Nov 2026 | `[OWNER-APPROVED]` `[IMPLEMENTED]` `[VERIFIED]` |
| P-03 | M26 diagnostic service-feed rule | 29 Nov 2026 | `[OWNER-APPROVED]` `[IMPLEMENTED]` `[VERIFIED]` |
| P-04 | Supporting cast: Vask, Tal, Pike, Rusk | 29 Nov 2026 | `[OWNER-APPROVED]` `[IMPLEMENTED]` `[VERIFIED]` |
| P-05 | Manifest fallback acquisition | 29 Nov 2026 | `[OWNER-APPROVED]` `[IMPLEMENTED]` `[VERIFIED]` |
| P-06 | Accessibility scope | 29 Nov 2026 | `[OWNER-APPROVED]` `[IMPLEMENTED]` `[VERIFIED]` |
| P-07 | Vertical slice content | 29 Nov 2026 | `[OWNER-APPROVED]` `[IMPLEMENTED]` `[VERIFIED]` |

Two conditions were attached to the approval and are recorded in Part 1 §A.5.6:

| # | Condition | Effect |
|---|---|---|
| AC-1 | P-02 and P-03 are approved as fiction. No real-world engineering, cryptography or radio-standard validation is claimed. | The `[FICTIONAL TECH]` labels stay. No external claim may cite them as validated. |
| AC-2 | P-04 is approved as new development. No recovered-source claim may be made for the four characters. | §D.17 and Appendix E keep the `[NEW DEVELOPMENT]` label. |

---

## 3. What was integrated

### 3.1 P-01 — Ending consequences

| Where | What was added |
|---|---|
| Part 1 §K.1.3 | Deterministic `determineTier(liveMasts, counterweightArmed, burstCompleted)` rule, an eight-row mast table and a Counterweight override row |
| Part 1 §K.1.4 | The four console readouts and the statement that the forecast is physical, not moral |
| Part 1 §K.8.1 | Consequences for island, people, rescue operation and final transmission, per tier |
| Unchanged | §J.2.5, §K.6, §K.8, every threshold and every formula |

**Verification:** the rule table agrees with §J.2.5 for all eight mast counts. Safe = 5–7 live, Strain = 3–4, Fracture = 0–2, Sealed = Counterweight armed. A failed burst returns a retry and no ending.

### 3.2 P-02 — Frame layouts

| Where | What was added |
|---|---|
| Part 1 §J.5 | Section-level `[FICTIONAL TECH]` label and a no-validation clause |
| Part 1 §J.5.4 | The 14/56 block now records 9.33 symbols explicitly and pads to ten symbols with four declared zero bits |
| Unchanged | All four layout tables, 64 symbols, 6 bits per symbol, 384 bits, 160 baud, 0.4 s |

**Verification:** all four layouts re-add to 64 symbols and 384 bits. FEC is 18/36, 22/88 and 14/56. Padding is two zero bits for Disclosure and four for Handover.

### 3.3 P-03 — M26 diagnostic

| Where | What was added |
|---|---|
| Part 1 §J.2.8 | "Diagnostic energy is never credited to the bank", three physical conditions, an arithmetic check and an anti-transfer rule |
| Part 1 M26 | Mission text already correct; retained |
| Part 2 §E M26 | Bank meter read-only; must read 0 before, during and after |

**Verification:** 13 QU draw from the dam feed into a 15 QU dummy load leaves 2 QU of headroom and no charge. The charger breaker is open and its handle is removed.

### 3.4 P-04 — Supporting cast

| Where | What was added |
|---|---|
| Part 1 §D.17 | Register of Vask, Miri, Hal and Rusk, plus six continuity constraints |
| Part 1 §L.3.14 | Rusk dialogue profile |
| Part 1 M11 | Rusk's 1997 objection surfaced in the ward log |
| Part 1 M28 | Retune Model header names Rusk |
| Part 1 Appendix E | Provenance restated: all four remain `[NEW DEVELOPMENT]` |

**Verification:** ages agree across §D and §L.2 (Vask 36, Miri 44, Hal 46, Rusk 46). No recovered-source claim is made for any of the four.

### 3.5 P-05 — Manifest fallback

| Where | What was added |
|---|---|
| Part 1 M20.1 | Single-attempt bonded-copy rule: who, when, where, cost, yield and limits |
| Part 1 M22 | Ostrander's bonded-copy route under an accepted truce |
| Part 1 D12 | Evidence confirmation and last-chance route before the breaker closes |
| Part 2 §E M20, M22, D12 | Implementation notes; no second original; Partial Evidence only |

**Verification:** the fallback sets `ManifestFallback = true`, leaves `ManifestOriginal = false`, yields Partial Evidence, is single-attempt and closes when D12's window closes.

### 3.6 P-06 — Accessibility

| Where | What was added |
|---|---|
| Part 2 §I.15.1 | 17 mandatory features with implementation location and test ID |
| Part 2 §I.15.2 | 7 explicitly deferred features |
| Part 2 §I.15.3 | Six things accessibility must not do |
| Part 2 §I.15.4 | Seven implementation requirements |
| Part 2 §I.15.5 | Ten tests, T-ACC-01 to T-ACC-10 |
| Part 2 §I.15.6 | Eight acceptance criteria |

**Verification:** the mandatory set is numbered A-01 to A-17 with no gap. No setting may disable an ending, auto-solve the console, or alter mission availability.

### 3.7 P-07 — Vertical slice

| Where | What was added |
|---|---|
| Part 2 §R.0.1 | Scope boundary: what the slice is and is not |
| Part 2 §R.2.3 | Start and completion conditions, failure states and time to completion |
| Part 2 §R.5 | Twelve acceptance criteria |
| Part 2 §R.9 | Required missions, environments, characters, systems, UI, audio and tests |
| Part 2 §R.10 | Exclusions and their reasons |
| Part 2 §R.11 | Definition of a complete slice |

**Verification:** the slice remains Act I at 53 minutes and is explicitly not the campaign. The frame console is excluded and shown as a still, because the slice cannot demonstrate it honestly.

---

## 4. Open items closed

| ID | Issue | Resolution | Status |
|---|---|---|---|
| M-01 | Hal Pike was placed in M23 by §D.13.7; no mission casts him there | M23 beat replaced with general behaviour. Hal is M19 depicted, M20 optional | `[VERIFIED]` |
| M-02 | Part 2 §A.6 cited Part 1 v1.2 | Part 2 now cites Part 1 v1.4 in §A.6 and §A.11 | `[VERIFIED]` |
| M-03 | Audit §I.2 called §A.5 the provenance legend | Historical line retained with a bracketed current-status note; §N.2 records it | `[VERIFIED]` |
| M-04 | Seven proposals were pending owner approval | All seven approved and recorded in §A.5.5; §A.5.1 shows Pending = None | `[OWNER-APPROVED]` |
| D-01 | Hal's M23 appearance | No M23 scene; resolved by mission-cast evidence | `[VERIFIED]` |
| D-02 | Pell's final appearance | M8 optional only; M9 and M28 mention his maps, not the man | `[VERIFIED]` |
| D-03 | Does an epilogue count as an appearance? | No. §D.0.1 taxonomy; only Depicted sets the final appearance | `[VERIFIED]` |

---

## 5. Automated validation

### 5.1 Documentation checks — 43 of 43 pass

`04_Audit/final_verification.py` reads the authoritative Markdown, the fragment sources and the approval record. It does not trust the build. Result:

| Group | Checks | Result |
|---|---|---|
| Versions | Part 1 cover, §A.1 and §A.2 all 1.4; Part 2 1.2 | PASS |
| Approval state | P-01 to P-07 approved; no row pending | PASS |
| Ten decisions | §A.9 matches `Source_Recovery_Register.md` §7 | PASS |
| Character ages | §D against §L.2 | PASS — 12 characters agree |
| Profession | "rescue-beacon technician" only | PASS |
| Appearances | Taxonomy, §D.13, §D.16, Appendix C, mission casts | PASS — 11 assertions |
| Provenance | New development is exactly Vask, Miri, Hal, Rusk | PASS |
| Quiet Limit | One definition; four quantities separated | PASS |
| Frame arithmetic | Four layouts re-added | PASS — 64 symbols / 384 bits each |
| Fictional-tech label | Section-level label and no-validation clause | PASS |
| Mission arithmetic | Acts, D12 and M30 parts | PASS — 486 min, D12 12, M30 45 |
| Tier rule | Function and truth table | PASS |
| Tier consequences | §K.8.1 present and complete | PASS |
| M26 anti-transfer | Rule in Part 1 and mirrored in Part 2 | PASS |
| Manifest fallback | M20.1 and the D12 check | PASS |
| Part 2 scope | §I.15, §R, Part 1 v1.4 reference | PASS |
| Fragment fidelity | Sorted `_parts` concatenation equals each master | PASS — both volumes |
| Placeholder scan | TBD, TODO, placeholder, lorem, INSERT, TBC | PASS — zero |
| Structure | 30 missions plus D12; M30 in three parts | PASS |

### 5.2 Deliverable checks — 5 of 5 pass

`04_Audit/deliverable_checks.py` opens every PDF and DOCX and checks page count, blank pages, out-of-bounds text, DOCX readability and the cover version string.

| Volume | Pages | Blank | Out-of-bounds | DOCX words | Cover |
|---|---:|---:|---:|---:|---|
| Part 1 — Story Bible | 162 | 0 | 0 | 46,228 | OK |
| Part 2 — Production Bible | 196 | 0 | 0 | 20,372 | OK |
| Complete Master Document | 359 | 0 | 0 | 66,612 | OK |
| Master Audit Report | 55 | 0 | 0 | 6,727 | OK |
| Registers and Compliance | 52 | 0 | 0 | 7,040 | OK |

All five pass. No page is blank and no text block crosses the margin.

### 5.3 Arithmetic re-checks

| Invariant | Result |
|---|---|
| Acts I–V | 76 + 80 + 94 + 163 + 73 = 486 minutes |
| D12 | 12 minutes, separate from the campaign total |
| M30 | 10 + 8 + 27 = 45 minutes |
| Frame | 64 symbols × 6 bits = 384 bits; 64 / 160 baud = 0.4 s |
| Plain FEC | 18 info + 18 parity |
| Disclosure FEC | 22 info + 66 parity; 88 bits = 14.67 → 15 symbols, 2 zero bits |
| Handover FEC | 14 info + 42 parity; 56 bits = 9.33 → 10 symbols, 4 zero bits |
| Bank | 10 + 6 × 20 = 130 QU |
| Plain demand | 110 − 10d QU |
| Disclosure / Handover demand | 140 − 10d QU |
| Disclosure gate | d ≥ 1 |
| Tier thresholds | Safe 5–7, Strain 3–4, Fracture 0–2, Sealed override |
| M26 diagnostic | 13 QU draw, bank 0 |

---

## 6. Manual review

These were read and checked by a person, not only by a script.

| Area | What was reviewed | Result |
|---|---|---|
| Proposal integration | Every P-01 to P-07 target section was read after editing | `[VERIFIED]` |
| Appearance taxonomy | All fourteen character entries re-read against §D.0.1 | `[VERIFIED]` |
| Mission casts | Every M1–M30 and D12 primary-character row read to test the appearance claims | `[VERIFIED]` |
| Narrative voice | Rusk's added lines checked against her profile and the §C record | `[VERIFIED]` |
| Fallback logic | M20.1, M22 and D12 read as one chain for contradictions | `[VERIFIED]` |
| Accessibility scope | Mandatory and deferred sets checked for overlap | `[VERIFIED]` |
| Slice scope | §R read against §E to confirm no out-of-scope content is required | `[VERIFIED]` |
| Historical record | Sections M and I.2 left unedited; superseding notes added instead | `[VERIFIED]` |
| Build output | Cover pages, page breaks and table rendering spot-checked in the PDFs | `[VERIFIED]` |

**What manual review cannot establish:** that the game is fun, that the durations are accurate, that the frame arithmetic corresponds to any real radio system, or that the assets will work in Unity. Those are not reviewable from the documents.

---

## 7. Deliverable inventory

| File | Pages | SHA-256 (PDF) |
|---|---:|---|
| `LAST_SIGNAL_Part_1_Story_Bible.pdf` | 162 | `4727f9c5bee0de333851a0cbf3bb0bce321faf159ac7d04ec665d1cc6ee3bd20` |
| `LAST_SIGNAL_Part_2_Production_Bible.pdf` | 196 | `aee9db15a3dc9f9bae5d73722f81611a5a989afbf4a54645716158613b7d7c99` |
| `LAST_SIGNAL_Complete_Master_Document.pdf` | 359 | `6ab116b51ed83f20587530b5ffe28b499ed6a7885acf5545869a90a5024967ba` |
| `LAST_SIGNAL_Master_Audit.pdf` | 55 | `87f76066c151cfbed8f08d1049ba75b71d242aa2ee3c436433c444bdbd98bc53` |
| `LAST_SIGNAL_Registers_and_Compliance.pdf` | 52 | `6e33cb644e133f2295727cd418118ec95a275d599d5e6d083cd5ce41b67da61b` |

| File | SHA-256 (DOCX) |
|---|---|
| `LAST_SIGNAL_Part_1_Story_Bible.docx` | `85ab99f4727e4c1512246e5cdfc7a0e1ee16fd8b70255422989fe02fc34b9d1d` |
| `LAST_SIGNAL_Part_2_Production_Bible.docx` | `9e1895171a9c96e9c2742eb0020645cb9813db12de87ac402b86728e9c17be1d` |
| `LAST_SIGNAL_Complete_Master_Document.docx` | `e6938171ec13ab190d6288a1c816d723c0cbd6d45fcc84fce72eef0a8b3fac92` |
| `LAST_SIGNAL_Master_Audit.docx` | `359f7bc6dc34acf51d345e1917b536f39a2ef11dd8566767e7bce86fd96e6c5f` |
| `LAST_SIGNAL_Registers_and_Compliance.docx` | `e2fdebb17fc194d6edef833a27ef5ad28badd88210e58755d28127c8f739f125` |

**Markdown sources**

| File | SHA-256 |
|---|---|
| `02_Story_Bible/LAST_SIGNAL_Story_Bible_Part_1_v1.4.md` | `d17e4fa33db487dea7ac9935045d3246b0378b8116cc5996737e10858c7cf54b` |
| `03_Production_Bible/LAST_SIGNAL_Production_Implementation_Bible_Part_2_v1.2.md` | `388a517a5d2cf43d96fdde474a84a4bc162d16a4d5f1d49507ec16bd0094d79d` |
| `04_Audit/Master_Audit_Report.md` | `b0191f90c6e2efbd9b36d3328245e6b07b92dd56a35db6feaafc6f0efa0949f6` |

All hashes above are from the final rebuild, after every edit. See §10 for the reproduction command.

---

## 8. Unverified assumptions

These are assumptions the documentation relies on. They are reasonable, but no evidence has been produced to confirm them.

| # | Assumption | Why unverified | Effect if wrong |
|---|---|---|---|
| U-01 | Mission durations are close to the estimates | No playtest | Campaign length and pacing claims shift |
| U-02 | 45–60 minutes for the slice | No playtest | The slice may overrun the judging window |
| U-03 | The frame arithmetic is internally closed and learnable | No player test | The console may be harder to read than assumed |
| U-04 | The four tiers are distinguishable in play | No playtest | Endings may feel less different than the text claims |
| U-05 | The accessibility feature set is implementable in Unity 6 URP | No build | Some features may need a different implementation |
| U-06 | The slice's nine systems can ship at final quality in the time available | No production data | Scope may need to be cut |
| U-07 | The four Fab assets will suit their assigned mechanics | 0 of 4 downloaded | Placeholder or substitution may be needed |
| U-08 | The Intel Mac can run the built slice | No build | A second target may need to be dropped |

None of these assumptions is stated as a fact in the volumes. Each is flagged where it matters.

---

## 9. Remaining risks and blocked items

| ID | Item | Status | Owner action |
|---|---|---|---|
| R-01 | Fab assets not downloaded (0 of 4); Epic login required | `[BLOCKED]` | Complete Epic login, download, record licences |
| R-02 | No Unity build exists | `[BLOCKED]` | Build the slice; then measure, do not estimate |
| R-03 | No playtest data | `[UNVERIFIED]` | Run the five-player timed test in Part 2 §R.9.6 |
| R-04 | No performance measurement | `[UNVERIFIED]` | Profile on the competition hardware |
| R-05 | GAMORA sign-off not received | `[UNVERIFIED]` | Submit and record the response |
| R-06 | Fab licence terms not verified | `[UNVERIFIED]` | Confirm on acquisition |
| R-07 | Bridge asset licence flag (CC-BY vs CC0) unresolved | `[UNVERIFIED]` | Treat as attribution until confirmed |
| R-08 | The documentation cannot prove the game is fun | `[UNVERIFIED]` | Only play can establish it |

**Disclosure position.** Every one of these is stated in the volumes. No document claims that an asset was downloaded, licensed, imported or used; that a playtest happened; that a frame rate was measured; or that GAMORA approved anything. The build is a plan, not a product.

---

## 10. Reproduction

```bash
cd "LAST_SIGNAL/Documentation/Final/_build"
python3 build.py part1.md "LAST_SIGNAL_Part_1_Story_Bible" \
  "LAST SIGNAL" "Part 1 — Story Bible"
python3 build.py part2.md "LAST_SIGNAL_Part_2_Production_Bible" \
  "LAST SIGNAL" "Part 2 — Production Bible"
python3 build.py master.md "LAST_SIGNAL_Complete_Master_Document" \
  "LAST SIGNAL" "Complete Master Document" "1.4 (Part 1) · 1.2 (Part 2)"
python3 build.py audit.md "LAST_SIGNAL_Master_Audit" \
  "LAST SIGNAL" "Master Audit Report" "1.2"
python3 build.py registers.md "LAST_SIGNAL_Registers_and_Compliance" \
  "LAST SIGNAL" "Registers and Compliance"
```

Before rebuilding, regenerate `part1.md`, `part2.md`, `master.md` and `audit.md` from their sources. Then run:

```bash
cd "LAST_SIGNAL/Documentation/04_Audit"
python3 final_verification.py
python3 deliverable_checks.py
```

Both must exit zero. A rebuild without the regeneration step will ship stale snapshots.

---

## 11. Sign-off

| Role | Name | Date | Status |
|---|---|---|---|
| Project owner (approval authority) | Owner | 29 Nov 2026 | Approved |
| Documentation lead | NEXUS FORGE | 29 Nov 2026 | Integrated |
| Audit lead | Independent pass | 29 Nov 2026 | Verified |
| Build verification | Automated suite | 29 Nov 2026 | 43/43 checks, 5/5 volumes |

**Statement.** The documentation set is complete, internally consistent and honest about what it does not contain. It is ready to be used as the production reference for the vertical slice and as the narrative canon for the full campaign. It is not a built game, a playtest report or a GAMORA submission result.

*End of report.*
