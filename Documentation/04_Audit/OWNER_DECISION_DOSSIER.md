# LAST SIGNAL — OWNER DECISION DOSSIER

| Field | Value |
|---|---|
| Project | LAST SIGNAL |
| Team | NEXUS FORGE |
| Studio | RK VANTAGE GAMES |
| Competition | GAMORA 2026 |
| Document ID | GAMORA-MSR-OWN-001 |
| Version | 1.0 |
| Date of record | 3 December 2026 |
| Status | AWAITING OWNER DECISION |
| Scope | The five owner decisions that block canon, asset, radio, competition and Phase 7A sequencing closure, plus the Phase 7A activation decision. |
| Authority | Decision support only. No decision in this dossier has been taken. The owner signs each decision separately. |
| Purpose | Give the owner a precise choice, evidence, consequences, recommendation and signature block. |
| Supersedes | None |
| Classification | Internal competition record |

> **Read-only revalidation boundary.** No Unity scene, script, prefab, material,
> texture, Blender model, Story Bible v1.5, Production Bible v1.3, Phase 4/5
> frozen asset, Phase 6 report or Phase 6 verdict was modified to produce this
> document. New files are confined to `Documentation/04_Audit/`. Phase 7A has
> not been implemented.

## 1. How to use this dossier

Each decision is independent unless stated. None is a request to change canon by
stealth. Where a decision would change the signed Bibles, the change is described
as a formal revision with a version number and change log; it is not implemented
here. The owner may approve, reject, revise or defer each item. A deferral is a
decision and must be recorded.

| # | Decision | Requirement | Recommendation | Status | Blocks |
|---|---|---|---|---|---|
| O-01 | Island scale | GOV-13 | Preserve canon (Option A), staged world | **Open** | 7B, TEC-03, world/faction placement |
| O-02 | §A.6.2 correction | GOV-10 | Approve controlled replacement for v1.4 | **Open** | Documentation currency; GOV-11 |
| O-03 | Asset register reissue | GOV-11 | Approve v1.1 (3 acquired + 1 blocked) | **Open** | GOV-08, TUL-13/14/15/06 |
| O-04 | Military Radio | GOV-09 | Acquire Personal tier if checkout confirms USD 0.00; no purchase now | **Open** | Official 4/4; requirement 7 |
| O-05 | GAMORA clarification | GOV-12 | Send written request; keep S-04 binding | **Open** | Final compliance certainty |
| O-06 | Phase 7A sequencing | New planning decision | Approve dependency-aware activation order | **Open** | Phase 7A start/close |

## 2. O-01 — Island scale (GOV-13)

### 2.1 Decision required

Does the project build the canon island — **214 km² total land, ~22 km N–S ×
14 km E–W, 780 m Mount Vessa, 70.3 km² playable envelope** — or does the owner
formally revise the target in a new Story/Production Bible version?

### 2.2 Evidence

| Fact | Value | Source |
|---|---|---|
| Island land area | 214 km² | SB §C.1 (PDF p.16) |
| Bounding extent | ~22 km × 14 km | SB §C.1 (PDF p.16) |
| Mount Vessa | 780 m | SB §C.1 (PDF p.16) |
| Playable envelope | 70.3 km² | SB §M.2.2 (PDF p.155) |
| Non-playable | 143.7 km² | SB §M.2.2 (PDF p.155) |
| Production region maximum | 480 m | PB §F.1.2 (PDF p.72) |
| Production terrain maximum | 520 m | PB §F.3.1 (PDF p.74) |
| Current slice | 260 m × 260 m = 0.0676 km²; 48 m maximum | `IslandLayout.cs` |

The current slice is 1/3,166th of the canon land area and 1/1,040th of the
playable envelope. It is a southern slice, not a reduced canon island.

### 2.3 Options

**Option A — preserve canon.** Build the canon area and the canon playable
envelope. Keep the 780 m Mount Vessa silhouette. Two implementation variants
are available: **A-1**, author the full 214 km² at production density (highest
cost); or **A-2**, author the 70.3 km² playable envelope at production density
and represent the 143.7 km² non-playable land, including the 780 m summit mass,
with HLOD/impostor terrain (recommended). A-2 still requires the Production
Bible's height and terrain-resolution statements to be corrected in v1.4; it
does not pretend that the entire 214 km² is hand-authored playable space.

**Option B — formally revise canon.** Issue Story Bible v1.6 and Production
Bible v1.4 with a smaller island and/or lower peak, a new region table, revised
distances, revised mission travel and a change log. This is lawful only with the
owner's signature; it is not a silent production shortcut.

The full technical and production consequences are in
`GOV_13_ISLAND_SCALE_DECISION_ANALYSIS.md`. In summary:

| Consequence | Option A (canon) | Option B (revision) |
|---|---|---|
| Canon fidelity | Preserved | Knowingly changed |
| World data | 214 km² total; 70.3 km² playable; 143.7 km² scenic/HLOD | New target, new tables, new distances |
| Terrain/streaming | 43 × 28 = 1,204 potential 512 m tiles across the bounding rectangle; 816 land tiles; 268 playable tiles; streaming/HLOD mandatory | Smaller, but still requires a full rebuild |
| Production effort | Highest; cannot be absorbed by the existing 24-week baseline without a new plan | Lower than A, but still a full canon revision |
| Competition risk | Strongest canon claim; schedule risk | Canon drift; all downstream docs re-audited |
| Reversibility | Reversible only by formal revision | Irreversible without another revision |

### 2.4 Recommendation

**Approve Option A, implemented as A-2 (playable envelope at production density
plus a 780 m scenic summit mass and HLOD for the non-playable 143.7 km²).** The
canon numbers are the project's identity and the competition premise. The
alternative is not cheaper in documentation: it requires a full Bible revision
and re-audit. The 24-week baseline must be re-planned; it is not evidence that
214 km² can be authored at final density.

### 2.5 Owner signature

| Role | Name | Decision | Date |
|---|---|---|---|
| Owner / Creative Director |  | ☐ Approve A-1 ☐ Approve A-2 ☐ Approve B ☐ Defer |  |
| Producer |  | ☐ Approve A-1 ☐ Approve A-2 ☐ Approve B ☐ Defer |  |
| Technical Director |  | ☐ Approve A-1 ☐ Approve A-2 ☐ Approve B ☐ Defer |  |

**Conditions / notes:**

## 3. O-02 — Production Bible §A.6.2 correction (GOV-10)

### 3.1 Decision required

Approve the controlled replacement text for §A.6.2 in a new Production Bible
v1.4, preserving v1.3 byte-identically and recording the change in the v1.4
change log.

### 3.2 Evidence

The current §A.6.2 says all four assets are free at Personal, the Professional
tier is not required, and the blocker is account authentication. Three assets
are now acquired; the radio is not. The full defect analysis and replacement
text are in `PRODUCTION_BIBLE_A6_2_CONTROLLED_CORRECTION_PROPOSAL.md` and the
earlier `PRODUCTION_BIBLE_A.6.2_CORRECTION_PROPOSAL.md`.

### 3.3 Options

- **Approve** the replacement text as drafted.
- **Revise** the wording (the owner may edit the replacement before v1.4).
- **Reject** and retain v1.3 as the historical text; then a separate supersession
  note is required so the register and Phase 7A are not blocked by a stale
  paragraph.

### 3.4 Recommendation

**Approve.** The correction is factual, does not change story canon, and removes
a contradiction that currently blocks GOV-11 and Phase 7A asset closure.

### 3.5 Owner signature

| Role | Name | Decision | Date |
|---|---|---|---|
| Owner / Creative Director |  | ☐ Approve ☐ Revise ☐ Reject |  |
| Producer |  | ☐ Approve ☐ Revise ☐ Reject |  |
| Technical Director |  | ☐ Approve ☐ Revise ☐ Reject |  |

**Approved replacement text / revisions:**

## 4. O-03 — Official asset register reissue (GOV-11)

### 4.1 Decision required

Approve the reissue of `Documentation/Assets/GAMORA_Official_Asset_Register.md`
as v1.1, recording **3 acquired + 1 not acquired**, or approve a signed
supersession note that achieves the same reconciliation.

### 4.2 Evidence

| Asset | Register v1.0 | Observed |
|---|---|---|
| Wooden Crate | `NOT ACQUIRED` / `NOT IMPORTED` | Acquired, verified, imported, wrapper GUID `d4135ee3cadc2445d9c161a3a139a1f1` |
| Power Cable | `NOT ACQUIRED` / `NOT IMPORTED` | Acquired, verified, imported, wrapper GUID `6fcf5a5a5aa6d45a59d2085df9ddeabb` |
| Bridge | `NOT ACQUIRED` / `NOT IMPORTED` | Acquired, verified, imported, wrapper GUID `80d4f3304ee0044a0aa834f701b5f6eb` |
| Military Radio | `NOT ACQUIRED` / `NOT IMPORTED` | Still `PAID_NOT_ACQUIRED`; no file |

The register also carries a bridge publisher/attribution conflict (`TAK0YT0`
vs `kakoyto`) and a blanket “no licence has been accepted” statement that is
stale for the three downloaded assets. The reissue must correct the acquisition
fields and record the licence position without inventing facts.

### 4.3 Options

- **Approve v1.1** with the exact hash/licence/import evidence in
  `OFFICIAL_ASSET_REGISTER_REVALIDATION.md`.
- **Approve a signed supersession note** that leaves v1.0 as the historical
  record and points to the Phase 1 completion report/provenance records.
- **Reject** and keep v1.0; then GOV-08 and TUL-13/14/15/06 cannot close against
  an authoritative register.

### 4.4 Recommendation

**Approve v1.1.** The evidence is already in the manifest, provenance records,
Phase 1 completion report and Phase 3 validation. The reissue is a reconciliation,
not a new acquisition claim.

### 4.5 Owner signature

| Role | Name | Decision | Date |
|---|---|---|---|
| Owner / Creative Director |  | ☐ Approve v1.1 ☐ Approve supersession ☐ Reject |  |
| Producer |  | ☐ Approve v1.1 ☐ Approve supersession ☐ Reject |  |
| Technical Art |  | ☐ Approve v1.1 ☐ Approve supersession ☐ Reject |  |

**Bridge attribution decision (TAK0YT0 / kakoyto):**

## 5. O-04 — Military Radio (GOV-09)

### 5.1 Decision required

Authorise acquisition of the official Fab Military Radio (listing
`3ede1715-cfb0-4645-9afa-0e3122e733ab`, publisher DTry) at the Personal tier if
the checkout confirms USD 0.00, or authorise a lawful alternative and accept the
competition consequence.

### 5.2 Evidence

| Fact | Value |
|---|---|
| Embedded listing price | USD 0.00 Personal; USD 10.99 Professional |
| Storefront observed | `Buy now`, `Add to cart`, `Select a license`; no `Free` badge |
| Current project status | `PAID_NOT_ACQUIRED`; `NOT_IMPORTED` |
| Purchase / cart / checkout / EULA | None performed |
| Official slot | Empty |
| In-project radio | In-house field receiver; not official |
| Poly Haven radio | CC0; `ALTERNATIVE_FOR_PROTOTYPE_ONLY`; not official |

### 5.3 Options

- **Option A — acquire the official radio.** Owner signs in, selects the Personal
  tier if USD 0.00, completes the lawful Fab flow, records the licence/price
  evidence, and provides the archive. The team then hashes, imports, wraps and
  integrates it in a playable scene.
- **Option B1 — Poly Haven CC0 prototype.** Ship with the three acquired
  official assets and the clearly labelled CC0 prototype. This does not satisfy
  the official radio slot or the full “meaningful use” claim; the submission must
  declare 3/4.
- **Option B2 — in-house field receiver.** Fully controlled and art-directable,
  but still not the organiser asset; the same 3/4 disclosure applies.
- **Option B3 — commission an original radio.** Visually valid, but still not
  the organiser asset; the same compliance gap and disclosure remain.

### 5.4 Recommendation

**Option A, Personal tier, only if the checkout confirms USD 0.00.** If the
checkout requires payment, the owner must separately authorise USD 10.99; the
team must not pay or accept a EULA on the owner's behalf. If the owner declines,
choose B and state the 3/4 position honestly.

The full analysis is in `MILITARY_RADIO_ACQUISITION_DECISION.md`.

### 5.5 Owner signature

| Role | Name | Decision | Amount authorised | Date |
|---|---|---|---|---|
| Owner / Creative Director |  | ☐ A Personal ☐ A Professional ☐ B1 ☐ B2 ☐ B3 ☐ Defer | USD  |  |
| Producer |  | ☐ A Personal ☐ A Professional ☐ B1 ☐ B2 ☐ B3 ☐ Defer | USD  |  |

**Licence acceptance:** ☐ I will accept the Fab licence in my own account.

## 6. O-05 — GAMORA clarification (GOV-12)

### 6.1 Decision required

Approve sending a written clarification request to the GAMORA 2026 organisers and
confirm that the original six-page brief (S-04) remains binding until a written
answer is received.

### 6.2 Evidence

| Fact | Value |
|---|---|
| S-04 original brief | 6 pages; SHA-256 `94a1ebf9667fcdcb94e4face4e7412ea3d244a57ae1b41bf45091262c75fac30`; contains seven core requirements |
| S-05 amended brief | 5 pages; SHA-256 `6f6776c26833edf353be5b661c97b1271d2be1203a5e770e117e183918ea4259`; omits the entire core-requirements page |
| Time gap | S-05 created 24 hours after S-04; no changelog |
| Existing conflict record | `Source_Recovery_Register.md` C-01 |
| Missing rules | Judging rubric, deadline, file limits, engine restrictions, rating/violence, asset licensing, credits, presentation, team size |

### 6.3 Recommendation

**Approve the clarification request and keep S-04 binding.** Do not infer that
the omission repeals the seven requirements. Do not invent the missing rules.

### 6.4 Owner signature

| Role | Name | Decision | Date |
|---|---|---|---|
| Owner / Creative Director |  | ☐ Approve request ☐ Revise ☐ Defer |  |
| Producer |  | ☐ Approve request ☐ Revise ☐ Defer |  |

**Clarification request sent / response:**

## 7. O-06 — Phase 7A sequencing

### 7.1 Decision required

Phase 7A cannot be executed as a strict sequential phase. 31 of its 45
requirements have an open dependency on 8A, 7B, 7C or an owner decision; six
cycles touch 7A. The owner must choose one of:

- **Option 1 — dependency-aware activation.** Approve an activation order that
  starts the intra-7A foundation (`TUL-01`, `TEC-04`, the `MIS-32`/`TEC-01`
  pair, the `CHR-22`/`UAC-11`/`STO-07` cluster, and the `GOV-08`/`TUL-13/14/15`
  chain after GOV-11) while the forward-gated IDs remain open. Phase 7A closes
  only when all 45 are verified.
- **Option 2 — formal reallocation.** Move the forward-gated IDs to the phases
  that supply their dependencies. This changes the 45/87/64 allocation and
  requires a register revision.
- **Option 3 — hold.** Do not start 7A until 8A/7B/7C foundations exist. This
  preserves the phase gate but delays all canon-foundation work.

### 7.2 Recommendation

**Option 1.** It preserves the register, starts the intra-7A foundation and the
joint seams, and does not pretend that the 31 forward-gated IDs are ready. It
does require the owner to accept a non-sequential phase plan and to treat the
six cycles as joint deliveries rather than as tickets that can be closed one
side at a time.

### 7.3 Owner signature

| Role | Name | Decision | Date |
|---|---|---|---|
| Owner / Creative Director |  | ☐ Option 1 ☐ Option 2 ☐ Option 3 |  |
| Producer |  | ☐ Option 1 ☐ Option 2 ☐ Option 3 |  |

## 8. Decision status summary

| Decision | Status | Signed by | Date |
|---|---|---|---|
| O-01 Island scale | **PENDING** |  |  |
| O-02 §A.6.2 correction | **PENDING** |  |  |
| O-03 Asset register reissue | **PENDING** |  |  |
| O-04 Military Radio | **PENDING** |  |  |
| O-05 GAMORA clarification | **PENDING** |  |  |
| O-06 Phase 7A sequencing | **PENDING** |  |  |

No decision is recorded as approved by this dossier. The dossier is complete
when the owner signs the relevant blocks; it is not a substitute for the
approval record.
