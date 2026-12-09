# LAST SIGNAL — GAMORA COMPETITION EVIDENCE STATUS

| Field | Value |
|---|---|
| Project | LAST SIGNAL |
| Team | NEXUS FORGE |
| Studio | RK VANTAGE GAMES |
| Competition | GAMORA 2026 |
| Document ID | GAMORA-MSR-GAMORA-001 |
| Version | 1.0 |
| Date of record | 3 December 2026 |
| Status | PARTIALLY AVAILABLE — CORE BRIEF AVAILABLE; RULES MISSING |
| Scope | The available, stale and unavailable GAMORA 2026 evidence, the seven minimum requirements, conflict C-01 and the exact compliance limits. |
| Authority | Evidence status record. It does not invent competition rules and does not certify compliance. |
| Purpose | Separate organiser evidence from project-side evidence and state precisely what can and cannot be claimed. |
| Supersedes | None |
| Classification | Internal competition record |

> **Read-only revalidation boundary.** No Unity scene, script, prefab, material,
> texture, Blender model, Story Bible v1.5, Production Bible v1.3, Phase 4/5
> frozen asset, Phase 6 report or Phase 6 verdict was modified to produce this
> document. New files are confined to `Documentation/04_Audit/`. Phase 7A has
> not been implemented.

## 1. Rule of this document

Only evidence that exists is recorded as evidence. The absence of a rule is
recorded as **unavailable**, not filled with an assumption. The original
six-page brief remains the compliance source until the organiser clarifies the
amended brief in writing.

## 2. Evidence classification

| Class | Item | Status | Use |
|---|---|---|---|
| Available — primary | Original brief S-04, 6 pages | **Available** | Authoritative seven minimum requirements |
| Available — primary | Amended brief S-05, 5 pages | **Available but structurally incomplete** | Newer export; omits the core-requirements page |
| Available — project-side | `Source_Recovery_Register.md` | **Available** | Records S-04/S-05 and conflict C-01 |
| Available — project-side | `GAMORA_Compliance_Checklist.md` | **Available but stale** | Design-level self-assessment; predates the build and asset acquisition |
| Stale — project-side | `GAMORA_Asset_Acquisition_Report.md` v1.0 | **Stale** | 29 Nov pre-acquisition; says no file exists |
| Stale — project-side | `GAMORA_Asset_Integration_Matrix.md` v1.0 | **Stale** | Design only; says blocked on acquisition |
| Stale — project-side | `GAMORA_Asset_Technical_Audit.md` v1.0 | **Stale** | Metadata only; says no files acquired |
| Unavailable — organiser | Judging rubric / weights | **Unavailable** | No document found |
| Unavailable — organiser | Submission deadline | **Unavailable** | No document found |
| Unavailable — organiser | File-size limits | **Unavailable** | No document found |
| Unavailable — organiser | Engine restrictions | **Unavailable** | No document found |
| Unavailable — organiser | Content/age rating rules | **Unavailable** | No document found |
| Unavailable — organiser | Horror/violence limits | **Unavailable** | No document found |
| Unavailable — organiser | Asset licensing/credits rules | **Unavailable** | No document found |
| Unavailable — organiser | Presentation format | **Unavailable** | No document found |
| Unavailable — organiser | Team-size rules | **Unavailable** | No document found |

## 3. Original brief S-04

| Field | Value |
|---|---|
| File | `/Users/ridma/Downloads/GAMORA Official Game Topic.pdf` |
| Size | 2,979,862 bytes |
| SHA-256 | `94a1ebf9667fcdcb94e4face4e7412ea3d244a57ae1b41bf45091262c75fac30` |
| Pages | 6 |
| Created (metadata) | 28 Nov 2026 06:11 UTC |
| Authority | Organiser's original brief; primary compliance source |
| Structure | Title; game concept; game story; **core requirements (minimum)**; mission/tagline; closing |

The seven requirements are on PDF page 4 (printed page 03), quoted verbatim:

1. A single-player game that can be played offline.
2. An explorable island environment.
3. At least one meaningful challenge, such as a puzzle, hazard, or enemy.
4. Item collection and interaction.
5. A communication-restoration objective (e.g., repairing a radio tower).
6. A clear and successful ending.
7. Meaningful use of the organizer-provided assets.

## 4. Amended brief S-05

| Field | Value |
|---|---|
| File | `/Users/ridma/Downloads/GAMORA Official Game Topic-Amended.pdf` |
| Size | 1,521,528 bytes |
| SHA-256 | `6f6776c26833edf353be5b661c97b1271d2be1203a5e770e117e183918ea4259` |
| Pages | 5 |
| Created (metadata) | 29 Nov 2026 06:16 UTC (24 hours after S-04) |
| Authority | Organiser's amended brief; newer, but structurally incomplete |
| Structure | Title; game concept; game story; mission/tagline; closing |
| Missing | The entire **CORE REQUIREMENTS (MINIMUM)** page present in S-04 |

The amended brief is not a complete replacement. It contains no changelog and no
statement that the seven requirements are withdrawn. The safe and documented
position is **C-01**: the original seven requirements remain binding until the
organiser says otherwise in writing.

## 5. Seven requirements and current project position

This table is a status record, not a compliance certificate.

| # | Requirement | Current position | Status |
|---:|---|---|---|
| 1 | Single-player, offline | Design specifies one player, no login, no store, no cloud save, no leaderboard. The Phase 6 macOS build runs locally; a dedicated network-disabled launch test is not separately recorded. | Design satisfied; build verification partial |
| 2 | Explorable island | The build has a playable southern slice of 260 m × 260 m (0.0676 km²), 7 survey regions and M1/M2. Canon is 214 km² total / 70.3 km² playable. | Partial — slice only, not canon scale |
| 3 | At least one meaningful challenge | M1/M2 are playable; survival hazards, wildlife defence, environmental hazard volumes and resource pressure exist. | Met in the slice; canon breadth partial |
| 4 | Item collection and interaction | 31 item definitions, 12-slot pack, 4-slot belt, pickups, storage, consumables and three recipes exist. | Met in the slice |
| 5 | Communication-restoration objective | The narrative objective and prototype signal work exist; the full tower/relay restoration and end-to-end signal chain are not playable. | Partial |
| 6 | Clear successful ending | Four canon endings are designed; none is implemented or playable. | Not met |
| 7 | Meaningful use of organiser-provided assets | Crate, cable and bridge are acquired and imported; the radio is not acquired. All official wrappers appear only in `AssetVerification.unity`; none is used in playable content. | Not met — 3/4 acquired, 0 in playable use |

Requirement 7 is the most important distinction: acquisition is not meaningful
use. The official prefabs must be placed in a playable scene and exercised before
this requirement can be claimed.

## 6. Stale project-side GAMORA documents

These files are preserved unchanged but must not be used as current status:

| File | Version / date | Stale statement | Current evidence |
|---|---|---|---|
| `Documentation/04_Audit/GAMORA_Compliance_Checklist.md` | 1.1 / 29 Nov 2026 | “No build exists”; requirement 7 partial because no asset downloaded | Phase 6 build exists; 3/4 assets acquired |
| `Documentation/Assets/GAMORA_Asset_Acquisition_Report.md` | 1.0 / 29 Nov 2026 | “Accessible, free, not downloaded”; “no file exists” | 3 archives acquired 30 Nov; radio still not acquired |
| `Documentation/Assets/GAMORA_Asset_Integration_Matrix.md` | 1.0 / 29 Nov 2026 | “Design only — no asset imported” | 3 official prefabs imported and hardened |
| `Documentation/Assets/GAMORA_Asset_Technical_Audit.md` | 1.0 / 29 Nov 2026 | “No files acquired”; metadata only | 3 archives inspected, hashed and imported |

The stale documents must not be edited to force consistency with this report.
They remain historical records; the current evidence is in the Phase 1 completion
report, the asset manifest and `OFFICIAL_ASSET_REGISTER_REVALIDATION.md`.

## 7. What cannot be inferred

The following are **not** known and must not be invented:

- a judging weight or scoring formula;
- a submission deadline;
- a maximum build size or repository size;
- an engine or platform restriction;
- an age rating, horror limit or violence limit;
- a required credits format or asset-licensing term beyond Fab/CC terms;
- a required presentation format or pitch length;
- a team-size limit;
- any rule implied by the omission in S-05.

“No rule was found” is not “no rule exists”. It is an evidence gap that the
organiser must close.

## 8. Clarification request (draft — not sent)

> To the GAMORA 2026 organisers:
>
> We hold two versions of the official game topic brief. The original six-page
> brief (28 November 2026) contains the seven “Core Requirements (Minimum)”.
> The amended five-page brief (29 November 2026) omits that page and contains no
> changelog. Please confirm in writing:
>
> 1. whether the seven core requirements in the original brief remain binding;
> 2. whether the amended brief intentionally removes or replaces any of them;
> 3. the submission deadline, build/file-size limits, engine/platform
>    restrictions, content/age-rating rules, horror/violence limits, asset
>    licensing and credits rules, presentation format and team-size rules.
>
> Until we receive that confirmation, we will treat the original seven
> requirements as binding.

No request has been sent by this revalidation. Sending it is owner decision O-05.

## 9. Evidence links

| Evidence | Path | Hash / fact |
|---|---|---|
| S-04 original | `/Users/ridma/Downloads/GAMORA Official Game Topic.pdf` | `94a1ebf9667fcdcb94e4face4e7412ea3d244a57ae1b41bf45091262c75fac30`; 6 pages; 2,979,862 B |
| S-05 amended | `/Users/ridma/Downloads/GAMORA Official Game Topic-Amended.pdf` | `6f6776c26833edf353be5b661c97b1271d2be1203a5e770e117e183918ea4259`; 5 pages; 1,521,528 B |
| Extracted S-04 text | `Documentation/_extracted/GAMORA Official Game Topic.txt` | `a28cdf55d5cb42accec3770c82eda5eb74641ff5d7b256aa33faaed774b5e58c` |
| Extracted S-05 text | `Documentation/_extracted/GAMORA Official Game Topic-Amended.txt` | `f3c20c3ba7b5c58bcacf29f804f4f945afb9c0120bb2e7dcf7a604b43b3133da` |
| Source recovery register | `Documentation/01_Phase1/Source_Recovery_Register.md` | `1fe701da490a269684334d583a49585e47d8ea782a002f953fa657b41bbe233e`; C-01 |
| Compliance checklist | `Documentation/04_Audit/GAMORA_Compliance_Checklist.md` | `9f18b99b4b2bb82ac5235f9cf36498048724be9560995b5c5a65f9a69eff9a7a`; stale |
| Phase 6 report | `Documentation/04_Audit/PHASE_6_COMPLETION_REPORT.md` | `97e210f7ca6ac2d6881865e58567787a08ecd477c42432ea9da922aa160a0678`; build status |

## 10. Verdict

**PARTIALLY AVAILABLE — CORE BRIEF AVAILABLE; RULES MISSING.**

The seven minimum requirements are available and remain binding under C-01. The
project cannot certify compliance because the organiser's judging, submission
and content rules are unavailable, and because requirement 7 is not met in
playable content.
