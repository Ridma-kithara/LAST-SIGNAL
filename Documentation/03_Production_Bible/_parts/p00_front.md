# LAST SIGNAL

## PRODUCTION AND IMPLEMENTATION BIBLE — PART 2

### UNITY 6 URP PRODUCTION, SYSTEMS, CONTENT PIPELINE AND DELIVERY

**Version 1.3**

---

**Competition:** GAMORA 2026 Gaming Buildathon & Interactive Expo
**Competition team:** NEXUS FORGE
**Studio brand:** RK VANTAGE GAMES
**Engine target:** Unity 6 URP
**Platforms:** Windows PC and macOS
**Genre:** Single-player survival adventure
**Visual direction:** Realistic, performance-balanced
**Camera:** Hybrid third-person / first-person

---

> **BUILD THE ISLAND. THEN LET IT SPEAK.**

---

**Document status:** Authoritative production and implementation source, subordinate to Part 1 where narrative canon is concerned.
**Classification:** Internal production document.
**Prepared:** 29 November 2026.

---

*This document describes how LAST SIGNAL is built, not what happens in it. Where it conflicts with Part 1 on story, character, mission content or ending logic, Part 1 wins. Where it conflicts with Part 1 on implementation detail, this document wins, because it is the one the build follows.*

*No frame rate, load time, memory figure or build size in this document is a measurement. Every such number is a target, a budget or an estimate, and is labelled as one.*

---

## How to read this document

Part 2 is organised so that each section can be handed to one discipline and used without reading the whole volume.

| Reader | Start at | Then |
|---|---|---|
| Producer | §A, §Q | §P, §S |
| Design lead | §B, §E | §R, §S |
| Gameplay engineer | §C, §D, §L | §B, §O |
| Level designer | §F, §E | §G, §M |
| Artist / technical artist | §G, §F, §M | §N, §H |
| Audio lead | §J, §K | §G, §L |
| UI/UX designer | §I, §C | §B, §O |
| QA lead | §O, §E | §P, §S |
| Judge / reviewer | §A, §R | §E, §N |

Every section states its inputs, its outputs and its acceptance criteria. A section without acceptance criteria is not finished.

---

## Provenance and honesty rules

Part 2 inherits Part 1's provenance labels and adds two production labels:

| Label | Meaning |
|---|---|
| `[RECOVERED ORIGINAL]` | Concept asserted by the reconstructed source |
| `[NEW DEVELOPMENT]` | Added by NEXUS FORGE |
| `[RECONSTRUCTED RULE]` | Rule inferred to make recovered concepts consistent |
| `[FICTIONAL TECH]` | Invented engineering presented as fiction |
| `[HUMAN DECISION — APPROVED]` | Owner decision |
| `[TARGET]` | A budget or goal, not a measurement |
| `[ESTIMATE]` | A planning figure, not a measurement |

The build does not exist at the time of writing. No section may imply otherwise.

---

*End of front matter*
