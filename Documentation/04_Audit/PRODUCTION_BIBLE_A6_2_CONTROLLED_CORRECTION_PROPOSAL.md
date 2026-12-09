# LAST SIGNAL — PRODUCTION BIBLE §A.6.2 CONTROLLED CORRECTION PROPOSAL

| Field | Value |
|---|---|
| Project | LAST SIGNAL |
| Team | NEXUS FORGE |
| Studio | RK VANTAGE GAMES |
| Competition | GAMORA 2026 |
| Document ID | GAMORA-MSR-A62-001 |
| Version | 1.0 |
| Date of record | 3 December 2026 |
| Status | PENDING_OWNER_APPROVAL |
| Scope | A controlled replacement for Production Bible v1.3 §A.6.2, preserving v1.3 byte-identically. |
| Authority | Proposal only. It does not edit v1.3. The owner must approve the replacement for v1.4. |
| Purpose | Correct the stale asset-constraint paragraph with exact evidence and a minimal, reviewable change. |
| Supersedes | None |
| Classification | Internal competition record |

> **Read-only revalidation boundary.** No Unity scene, script, prefab, material,
> texture, Blender model, Story Bible v1.5, Production Bible v1.3, Phase 4/5
> frozen asset, Phase 6 report or Phase 6 verdict was modified to produce this
> document. New files are confined to `Documentation/04_Audit/`. Phase 7A has
> not been implemented.

## 1. Target and constraint

| Field | Value |
|---|---|
| Target document | `Documentation/03_Production_Bible/LAST_SIGNAL_Production_Implementation_Bible_Part_2_v1.3.md` |
| Target section | §A.6.2 “The asset constraint” |
| Target lines | 330–332 of `Documentation/Final/_build/part2.md` |
| Target PDF page | p.9 |
| Target hash | `9cf216b8bafe3895ac252c83af8082e714ba0246fd6ce7f2e895baca7e732624` |
| Current status | `PENDING_OWNER_APPROVAL` |
| Proposed version | Production Bible v1.4 |
| v1.3 preservation | Byte-identical; never edited in place |

This proposal revalidates the earlier
`Documentation/04_Audit/PRODUCTION_BIBLE_A.6.2_CORRECTION_PROPOSAL.md` (SHA-256
`20ca8f571d4a84d6dd793b34311949f89ff32fe1e47bea40a9a83cbe78103b10`, status `PENDING_OWNER_APPROVAL`). Both proposals
recommend the same correction. If both are approved, they should be consolidated
into one v1.4 change-log entry; the earlier proposal remains the antecedent
record and is not overwritten.

## 2. Current text (v1.3, verbatim)

> ### A.6.2 The asset constraint
>
> All four official assets are free at the Personal tier. The Military Radio
> Professional tier at $10.99 is not required and is not purchased. The blocker
> is account authentication, not money. This is recorded in §H and in the asset
> reports. Production must not proceed on the assumption that the assets are in
> the project until the files exist and have been hashed.

## 3. Defects

| # | Defect | Evidence |
|---:|---|---|
| 1 | It implies all four assets are still outside the project and blocked on authentication. Three are acquired, verified and imported. | Phase 1 completion report §§4.1–4.3; `PROV_Wooden_Crate`, `PROV_Power_Cable`, `PROV_Bridge`; manifest `ACQUIRED_AND_VERIFIED` |
| 2 | It does not record that the Military Radio is not acquired. | `PROV_Radio_Prototype`; manifest `PAID_NOT_ACQUIRED` / `NOT_IMPORTED`; Phase 1 completion report §4.4 |
| 3 | It states the radio is “free at the Personal tier” as a flat fact, while the storefront presented `Buy now`, `Add to cart`, `Select a license` and no `Free` badge. The embedded payload also shows USD 0.00 Personal / USD 10.99 Professional. | Phase 1 acquisition report §5.2; Phase 1 completion report §4.4 |
| 4 | It treats authentication as the only blocker. For the radio, the blocker is an unresolved owner decision on the Personal/Professional flow, not authentication alone. | Same evidence; `GOV-09` |
| 5 | It does not distinguish the official radio from the in-house field receiver or the Poly Haven CC0 prototype. | `PROP_Radio_FieldReceiver_A.blend`; `PROV_Radio_Prototype`; Phase 3 report §11 |

The paragraph is not wrong about the original Phase 1 login block; it is wrong
as a current statement of the asset position. The historical block is already
recorded in the Phase 1 acquisition report and must not be erased.

## 4. Proposed replacement text

> ### A.6.2 The asset constraint
>
> Three of the four official GAMORA Fab assets — the Wooden Crate, Power Cable
> and Bridge — are acquired, verified and imported. Their files, hashes,
> licences and Unity import status are recorded in the Phase 1 completion
> report and the asset registers. The original Phase 1 report is retained as the
> anonymous-session listing/login evidence; it is not the current acquisition
> record.
>
> The fourth asset, the Military Radio, remains `PAID_NOT_ACQUIRED` and
> `NOT_IMPORTED`. Its embedded listing payload contains a USD 0.00 Personal tier
> and a USD 10.99 Professional tier, but the storefront presented a paid purchase
> flow with no `Free` badge. No cart, checkout, payment method or EULA acceptance
> was performed. This is a project status decision, not a claim that Fab offers
> no zero-price tier. If the owner later elects to acquire the Personal tier at
> USD 0.00, that is a new decision and must be recorded as such; it must not be
> described as a free Phase 1 acquisition.
>
> The field radio in the project is an original in-house asset. It is labelled as
> such and must never be presented as a copy of the Fab Military Radio. The
> official radio slot remains open until a licensed file exists, has been hashed
> and is confirmed imported.
>
> Production must not proceed on the assumption that an unacquired asset is in
> the project. A slot is satisfied only when the file exists, its licence is
> recorded, and its import and tests pass.

## 5. Proposed v1.4 change-log entry

| Field | Value |
|---|---|
| Version | 1.4 |
| Section | §A.6.2 |
| Change class | Controlled factual correction; no story change |
| Summary | Replaced the stale “all four free / authentication-only” paragraph with the current 3 acquired + 1 not acquired position, the radio price/storefront evidence, and the official/in-house/prototype distinction. |
| Basis | Phase 1 completion report; Phase 1 acquisition report §5.2; provenance records; GOV-09 |
| Approval | Owner / Producer / Technical Director |

## 6. Impact

| Area | Impact |
|---|---|
| Story Bible v1.5 | None |
| Mission content | None |
| Phase 4/5/6 scenes | None |
| Official asset register | Supports GOV-11 reissue |
| GOV-08 | Removes the documentation contradiction blocking closure |
| GOV-09 | Records the radio as an owner decision, not a hidden purchase |
| Competition | No claim that the radio is acquired; 3/4 official position is explicit |

## 7. Approval

| Role | Name | Decision | Date |
|---|---|---|---|
| Owner / Creative Director |  | ☐ Approve ☐ Revise ☐ Reject |  |
| Producer |  | ☐ Approve ☐ Revise ☐ Reject |  |
| Technical Director |  | ☐ Approve ☐ Revise ☐ Reject |  |

**Approved text / revisions:**

**Change-log entry approved:** ☐ Yes ☐ No

## 8. What this proposal does not do

- It does not edit v1.3.
- It does not purchase or download the radio.
- It does not change the Story Bible or any mission.
- It does not close GOV-10 without the owner's signature.
