# LAST SIGNAL — GOV-13 ISLAND-SCALE DECISION ANALYSIS

| Field | Value |
|---|---|
| Project | LAST SIGNAL |
| Team | NEXUS FORGE |
| Studio | RK VANTAGE GAMES |
| Competition | GAMORA 2026 |
| Document ID | GAMORA-MSR-GOV13-001 |
| Version | 1.0 |
| Date of record | 3 December 2026 |
| Status | AWAITING OWNER DECISION |
| Scope | The canon island scale (214 km² total, 70.3 km² playable, 780 m Mount Vessa) versus a formal revision, with technical and production consequences. |
| Authority | Decision support only. No canon change is made or implemented. |
| Purpose | Give the owner a complete, honest choice between preserving canon and formally revising it. |
| Supersedes | None |
| Classification | Internal competition record |

> **Read-only revalidation boundary.** No Unity scene, script, prefab, material,
> texture, Blender model, Story Bible v1.5, Production Bible v1.3, Phase 4/5
> frozen asset, Phase 6 report or Phase 6 verdict was modified to produce this
> document. New files are confined to `Documentation/04_Audit/`. Phase 7A has
> not been implemented.

## 1. Decision required

`GOV-13` requires the owner to confirm the canon-scale world target or formally
descope it. The decision is not a mood: it fixes the terrain extent, the region
table, the streaming architecture, the content budget and the production plan.

## 2. Canon facts

| Fact | Value | Source |
|---|---|---|
| Island land area | 214 km² | SB §C.1 (PDF p.16) |
| Bounding extent | approximately 22 km N–S × 14 km E–W | SB §C.1 (PDF p.16) |
| Highest peak | Mount Vessa, 780 m | SB §C.1 (PDF p.16) |
| Playable envelope | 70.3 km² | SB §M.2.2 (PDF p.155) |
| Non-playable land | 143.7 km² | SB §M.2.2 (PDF p.155) |
| Ten regions | 6.2 + 1.4 + 28.0 + 4.8 + 3.6 + 2.9 + 9.1 + 11.4 + 2.1 + 0.8 = 70.3 km² | SB §M.2.2; PB §F.1.2 |
| Cormorant Tower | 96 m | SB §B (PDF p.9) |
| Seven relay masts | Seven | SB §J.1.2 |
| Population | approximately 280 residents | SB §B (PDF p.9) |
| Campaign time | eleven days | SB §B (PDF p.9) |

The numbers are internally consistent at the area level: 70.3 + 143.7 = 214.0.

## 3. Current implementation

| Property | Current value | Source |
|---|---|---|
| Terrain size | 260 m × 260 m | `IslandLayout.cs` |
| Half size | 130 m | `IslandLayout.cs` |
| Maximum height | 48 m | `IslandLayout.cs` |
| Heightmap resolution | 1025² | `IslandLayout.cs` |
| Playable area | 0.0676 km² | 260 × 260 m |
| Area ratio to canon land | 1 / 3,165.7 | 214 / 0.0676 |
| Area ratio to playable envelope | 1 / 1,039.9 | 70.3 / 0.0676 |
| Linear ratio N–S | 1 / 84.6 | 22 km / 0.26 km |
| Linear ratio E–W | 1 / 53.8 | 14 km / 0.26 km |
| Height ratio | 1 / 16.25 | 780 / 48 |

This is a southern slice, not a small canon island. The Phase 5/6 reports say so
explicitly.

## 4. Conflicts inside the canon/production set

### 4.1 Height conflict (C-02)

- Story Bible §C.1: the central ridge rises to **780 m at Mount Vessa**.
- Production Bible §F.1.2: the highest listed region is **Cinder Ridge at
  240–480 m**; Cormorant Tower is 340–440 m.
- Production Bible §F.3.1: terrain height range is **−60 m to 520 m**.

There is no production region row for Mount Vessa. Either Mount Vessa is a
non-playable scenic peak outside the ten-region playable envelope, or the
Production Bible is missing a region/height entry. The owner must decide which
reading is canon. The Story Bible wins on narrative geography; the Production
Bible wins on implementation detail only if it is internally consistent, which
this height set is not.

### 4.2 Terrain-resolution conflict (C-03)

- PB §F.2.1: terrain tile = **512 × 512 m**.
- PB §F.3.1: playable tile = **1024 × 1024 at 1 m** = 1,024 × 1,024 m.
- PB §F.3.1: base = **4096 × 4096 at 4 m** = 16.384 × 16.384 km, less than the
  22 km north–south extent.

These cannot all be true for a 22 × 14 km island without a tiling scheme that
the Bible does not state. Option A therefore requires a production-data correction
(the terrain scheme), not a canon change. Option B would also require a new
terrain scheme, because the current one is not tied to a specific area.

### 4.3 What is not in conflict

The 214 km² total and 70.3 km² playable envelope agree between the Story Bible
and the Production Bible. The ten-region table sums correctly. The disagreement
is height and terrain resolution, not the area or the region list.

## 5. Option A — preserve canon

### 5.1 Definition

Build the canon island at **214 km² total land**, **~22 × 14 km**, **780 m Mount
Vessa**, with the **70.3 km² playable envelope** across the ten regions and the
remaining **143.7 km²** as non-playable coast, cliffs, ocean, and scenic terrain.

Two implementation variants:

- **A-1 — full terrain.** Author the full 214 km² at production density. Highest
  cost; not recommended for the current team/schedule.
- **A-2 — playable envelope + scenic mass (recommended).** Author the 70.3 km²
  playable envelope at production density, represent the 143.7 km² non-playable
  land with HLOD/impostor terrain and a 780 m Mount Vessa scenic mass, and stream
  the envelope in 512 m tiles. This preserves the canon numbers and silhouette
  without claiming that every non-playable hectare is hand-sculpted.

### 5.2 Technical consequences

| Area | Consequence |
|---|---|
| Terrain extent | 22,000 m × 14,000 m bounding rectangle = 308 km²; 214 km² land |
| 512 m tiles | 43 N–S × 28 E–W = 1,204 potential tiles across the bounding rectangle; 816 land tiles; 268 playable tiles |
| Heightfield data | 70.3 km² at 1 m = 70.3 million samples; R16 ≈ 140.6 MB if fully resident; 214 km² at 4 m = 13.375 million samples; R16 ≈ 26.75 MB. These are sizing estimates, not measurements. |
| Streaming | The PB §F.2 budget (2 regions, 9 tiles, 64 foliage sectors, 4 ms) is a starting constraint, not a proven capacity. The full world must stream, or memory will fail. |
| HLOD | Mandatory for the 143.7 km² non-playable land and for distant playable regions. A 780 m scenic peak needs a dedicated HLOD/impostor. |
| Collision | Playable envelope only; scenic mass uses coarse/no collision. The boundary must be authored, not an invisible wall (PB F1-AC-04). |
| Build size | The current 0.0676 km² scene is 65.2 MB; content cannot scale linearly. Streaming, addressables and HLOD are mandatory. |
| Performance | The Mac is development hardware only. Ultra is the visual reference; the target is not lowered to fit the Mac. Windows/RTX evidence is a Phase 11 optional verification, not a Phase 7A gate. |
| Save/streaming | Region state, save-during-streaming and unload safety must be designed before content is authored (PB F2-AC-04). |

### 5.3 Production consequences

| Area | Consequence |
|---|---|
| World content | Ten regions, 70.3 km² playable; 143.7 km² scenic; 43 × 28 tile grid |
| Art | Full production density for the envelope; HLOD/impostor budget for the scenic mass; a 780 m peak silhouette |
| Narrative | The 22 × 14 km distances and travel times in SB §C.2.2 / PB §F.1.3 stay valid; mission placement can use the canon map |
| Missions | M1–M30 + D12 must be placed across the ten regions; the current slice supports only M1/M2 |
| Audio | Ambience/weather zones must cover ten regions, not one slice |
| Testing | Streaming, traversal, save/load, region boundaries and performance need new test suites |
| Schedule | The 24-week M0–M9 baseline in PB §A.7 cannot absorb 214 km² at final density without a new production estimate. A re-plan is mandatory. |
| Risk | Highest scope risk; mitigated by A-2, HLOD, region reuse and a protected vertical slice |

### 5.4 Acceptance criteria for Option A

1. The world data defines 214 km² total land, ~22 × 14 km, 780 m Mount Vessa.
2. The playable envelope is 70.3 km² and the ten region areas sum to 70.3.
3. The 143.7 km² non-playable land is represented by HLOD/scenic mass, not a
   flat backdrop that breaks the silhouette.
4. No region boundary is an invisible wall (PB F1-AC-04).
5. Streaming meets the PB §F.2 budget or a signed exception.
6. The production plan and schedule are re-baselined before content authoring.

## 6. Option B — formally revise canon

### 6.1 Definition

Issue **Story Bible v1.6** and **Production Bible v1.4** with a smaller island
and/or lower peak. The exact new target is the owner's decision; this document
does not invent it. The revision must include:

- a new total land area and bounding extent;
- a new playable envelope and region table with areas that sum correctly;
- a new highest peak and terrain height range;
- revised travel distances/times and mission placements;
- a change log and owner signature;
- a re-audit of every dependent requirement, document and competition claim.

### 6.2 Technical consequences

| Area | Consequence |
|---|---|
| Terrain extent | Smaller, but the terrain scheme must still be corrected (C-03) |
| Streaming | Simpler, but still requires region/tile streaming if the new area is more than a slice |
| Content | Fewer regions/hectares, but all ten regions and the campaign still need authoring unless the region count is also revised |
| Save/version | Existing canon references, maps, distances and mission placements change |
| Build size | Lower, but not free: the new world still needs production art |

### 6.3 Production consequences

| Area | Consequence |
|---|---|
| Documentation | Two signed Bibles, a change log, a new audit, a new compliance mapping |
| Narrative | Island identity, travel times, mission geography and the “22 × 14 km” premise change |
| Competition | The submission no longer matches the signed canon; judges may see a smaller island |
| Downstream | Every reference to 214/70.3/780 must be found and updated; prior approvals are invalidated |
| Risk | Canon drift and rework; the revision can cost more documentation time than it saves in terrain |

### 6.4 What Option B cannot do

Option B cannot be implemented silently. It cannot be a scene-scale change
without a Bible revision. It cannot be used to avoid the terrain-resolution
defect in C-03; the new target still needs a valid terrain scheme.

## 7. Comparison

| Criterion | Option A (canon) | Option B (revision) |
|---|---|---|
| Canon fidelity | **Preserved** | Knowingly changed |
| Area/height | 214 km² / 70.3 km² / 780 m | Owner-defined new values |
| Technical risk | High; streaming/HLOD mandatory | Medium–high; full re-authoring and re-audit |
| Production cost | Highest | Lower terrain, higher documentation/rework |
| Schedule | Requires re-baseline | Requires re-baseline and re-approval |
| Competition | Strongest canon match | Weaker match; must be declared |
| Reversibility | Reversible only by a formal revision | Irreversible without another revision |
| Recommendation | **A-2** | Only if the owner formally accepts the change |

## 8. Recommendation

**Approve Option A, implemented as A-2.** Preserve 214 km² total, 70.3 km²
playable, 143.7 km² scenic/HLOD and the 780 m Mount Vessa silhouette. Correct the
Production Bible's height and terrain-resolution statements in v1.4 through the
controlled change process. Re-baseline the production plan before authoring the
full envelope.

The recommendation is not a claim that the current team can build 214 km² at
final density on the existing 24-week plan. It is a claim that canon should not
be silently shrunk to fit an unproven schedule. If the owner cannot fund the
canon scope, Option B is the honest alternative — with a signed revision, not a
quiet scene resize.

## 9. Owner decision

| Role | Name | Decision | Date |
|---|---|---|---|
| Owner / Creative Director |  | ☐ Option A (A-1 ☐ / A-2 ☐) ☐ Option B ☐ Defer |  |
| Producer |  | ☐ Option A (A-1 ☐ / A-2 ☐) ☐ Option B ☐ Defer |  |
| Technical Director |  | ☐ Option A (A-1 ☐ / A-2 ☐) ☐ Option B ☐ Defer |  |

**If Option B, the approved new values are:**

| Field | Approved value |
|---|---|
| Total land area |  |
| Bounding extent |  |
| Highest peak |  |
| Playable envelope |  |
| Region table revision |  |
| Story Bible version |  |
| Production Bible version |  |

## 10. What happens next

No implementation follows from this document alone. On a signed Option A, the
next action is a production re-plan and the controlled Bible correction; on a
signed Option B, the next action is a formal Bible revision and re-audit. Phase
7B world work must not start before the signature.
