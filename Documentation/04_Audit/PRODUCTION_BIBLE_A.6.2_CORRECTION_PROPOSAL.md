# PRODUCTION BIBLE §A.6.2 — CORRECTION PROPOSAL

**Project:** LAST SIGNAL
**Document:** GAMORA-P4-CORR-A62-001
**Date:** 1 December 2026
**Status:** `PENDING_OWNER_APPROVAL`
**Target:** `Documentation/03_Production_Bible/LAST_SIGNAL_Production_Implementation_Bible_Part_2_v1.3.md`, §A.6.2

> This is a proposal, not an edit. The v1.3 Production Bible remains the signed
> historical document and must not be silently rewritten. If approved, the
> replacement text below becomes the §A.6.2 body of v1.4 and the change is
> recorded in the document change log.

---

## 1. Current text (v1.3)

> ### A.6.2 The asset constraint
>
> All four official assets are free at the Personal tier. The Military Radio
> Professional tier at $10.99 is not required and is not purchased. The blocker
> is account authentication, not money. This is recorded in §H and in the asset
> reports. Production must not proceed on the assumption that the assets are in
> the project until the files exist and have been hashed.

## 2. Why it needs correction

The paragraph conflates four different facts and is no longer current:

1. **Three assets are acquired, not merely free.** The Wooden Crate, Power
   Cable and Bridge were acquired after the Phase 1 login block was resolved,
   verified and imported into Unity 6 URP. They exist and are hashed. The
   Phase 1 report records the original block; the Phase 1 completion report
   records the later acquisition.
2. **The Military Radio is not acquired.** Its status is
   `PAID_NOT_ACQUIRED` / Unity `NOT_IMPORTED`. No cart, checkout, payment
   method or EULA acceptance was performed. The in-project radio is an
   original in-house prop, not the Fab asset, and must never be presented as
   the official item.
3. **The radio's storefront is not simply "free at the Personal tier".** The
   embedded listing payload contains a USD 0.00 Personal tier and a USD 10.99
   Professional tier, but the storefront presented `Buy now`, `Add to cart`,
   `Select a license` and no `Free` badge. The Phase 1 instruction therefore
   recorded the item as paid/not acquired. The precise evidence is in
   `PHASE_1_ASSET_ACQUISITION_REPORT.md` §5.2 and the Phase 1 completion
   report §4.4.
4. **The blocker is no longer authentication for all four.** Authentication was
   the original blocker for the three free assets. For the radio the blocker
   is the unresolved owner decision on the zero-price Personal tier versus the
   paid Professional checkout. Treating both as one authentication problem is
   misleading.

## 3. Proposed replacement text

> ### A.6.2 The asset constraint
>
> Three of the four official GAMORA Fab assets — the Wooden Crate, Power Cable
> and Bridge — are acquired, verified and imported. Their files, hashes,
> licences and Unity import status are recorded in the Phase 1 completion
> report and the asset registers. The original Phase 1 report is retained as
> the anonymous-session listing/login evidence; it is not the current
> acquisition record.
>
> The fourth asset, the Military Radio, remains `PAID_NOT_ACQUIRED` and
> `NOT_IMPORTED`. Its embedded listing payload contains a USD 0.00 Personal
> tier and a USD 10.99 Professional tier, but the storefront presented a paid
> purchase flow with no `Free` badge. No cart, checkout, payment method or EULA
> acceptance was performed. This is a project status decision, not a claim that
> Fab offers no zero-price tier. If the owner later elects to acquire the
> Personal tier at USD 0.00, that is a new decision and must be recorded as
> such; it must not be described as a free Phase 1 acquisition.
>
> The field radio in the project is an original in-house asset. It is labelled
> as such and must never be presented as a copy of the Fab Military Radio. The
> official radio slot remains open until a licensed file exists, has been
> hashed and is confirmed imported.
>
> Production must not proceed on the assumption that an unacquired asset is in
> the project. A slot is satisfied only when the file exists, its licence is
> recorded, and its import and tests pass.

## 4. Evidence

| Claim | Evidence |
|---|---|
| Three free assets acquired, verified, imported | `Documentation/04_Audit/PHASE_1_COMPLETION_AND_PHASE_2_PROGRESS_REPORT.md` §§4.1–4.3, 5 |
| Radio status `PAID_NOT_ACQUIRED` | `Documentation/04_Audit/PHASE_1_ASSET_ACQUISITION_REPORT.md` §5.2; Phase 1 completion report §4.4 |
| Radio price tiers and storefront treatment | Phase 1 acquisition report §§5.2, 6.3 and listing table |
| In-project radio is original and labelled | `Assets_Custom/Blender/Communication/PROP_Radio_FieldReceiver_A.blend`; provenance under `UnityProject/Assets/_Project/Data/Provenance/Phase4/` |
| No checkout or EULA accepted | Phase 1 acquisition report §5.2 and §8 disclosure |

## 5. Impact if approved

- §A.6.2 stops implying that the radio is simply free and merely login-blocked.
- The asset constraint matches the register: 3 acquired + 1 paid/not acquired.
- No change to Story Bible v1.5, mission content, C01, or the Phase 5 gate.
- The original v1.3 file is preserved; v1.4 carries the new paragraph and a
  change-log entry.

## 6. Approval

| Role | Name | Decision | Date |
|---|---|---|---|
| Owner / Creative Director |  | ☐ Approve ☐ Reject ☐ Revise |  |
| Producer |  | ☐ Approve ☐ Reject ☐ Revise |  |
| Technical Director |  | ☐ Approve ☐ Reject ☐ Revise |  |

**Approval note:**
