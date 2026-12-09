# Full Story Mode and Final Folder Delivery Requirement v1.0

| Field | Value |
|---|---|
| Record date | 2026-12-05 |
| Status | Planning requirement recorded; **not authorized for execution during P01-VIS** |
| Authority | Owner clarification supplied in the active session |
| Current execution scope | P01-VIS character work only (`CHR-01`, `CHR-02`, `CHR-03`, `CHR-24`, `CHR-26`) |

## 1. Product objective

LAST SIGNAL is intended to ship as a complete, coherent, fully playable
single-player story-mode survival game — not a character demo or an asset
collection. The final product must integrate, at minimum:

- main menu, new game, continue and settings;
- player movement, camera and exploration;
- island environment and world interaction;
- survival, inventory and item collection;
- tools, combat and enemies where specified;
- wildlife and environmental systems where specified;
- missions, objectives and progression;
- radio restoration and story progression;
- dialogue, cinematics and ending;
- save/load, pause menu and gameplay UI.

No disconnected prototype, placeholder progression or uncompletable mission is
acceptable at final delivery.

## 2. Final delivery location

The project contains `Documentation/Final` (not `Documents/Final`). This is the
designated final delivery folder. Existing contents are to be preserved unless a
change is explicitly authorized.

Current contents include the Complete Master Document, Story Bible, Production
Bible, Master Audit, Registers and Compliance documents, and
`FINAL_DELIVERY_REPORT.md`, plus a `_build` source folder.

The eventual delivery must contain:

- complete playable game build and runtime files;
- Unity 6 project source and dependencies needed to reopen and rebuild;
- original Blender source assets;
- final documentation and player instructions;
- test and verification reports;
- SHA-256 integrity manifest.

Organize clearly; do not overwrite existing final deliverables without a
verified backup.

## 3. Final verification standard

A successful Unity build alone does not prove the game is complete. Before final
delivery:

- verify the packaged game launches;
- verify the complete story campaign from beginning to ending;
- verify missions, progression, save/load and required gameplay systems;
- verify required assets and dependencies are included;
- test the macOS build where supported;
- prepare and verify a Windows build when a suitable Windows build environment
  is available.

## 4. Scope control

This record does **not** authorize P02–P23 to start during P01-VIS. The current
batch remains limited to the five P01 character rows. This planning record is
preserved for the later full-game delivery phase.

Canon preserved: 214 km² total island, 70.3 km² playable area, 143.7 km²
scenic/HLOD area, Mount Vessa at 780 m, approved story, production scope and
realistic AAA visual target.
