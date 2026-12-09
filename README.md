# LAST SIGNAL

**A single-player survival-mystery campaign set on a drowned island that decides who can be heard.**

RK VANTAGE GAMES · in association with NEXUS FORGE
Release candidate **D24** · 8 December 2026

![Last Signal](Documentation/04_Audit/Evidence/D24/D24_MAIN_MENU.png)

---

## 1. What this repository is

The complete source of **LAST SIGNAL** as delivered at the D24 release candidate:

- the full Unity project (scripts, scenes, prefabs, materials, shaders, audio, resources),
- every Blender source file for the island, the structures, the props, the vegetation,
  the wildlife and all fourteen characters,
- the exported FBX/PNG asset derivatives used by Unity,
- the owner-supplied startup idents,
- the production bibles and the D24 audit record with its evidence captures and checksums.

This repository is **not** a storefront or a demo package. It is the working project:
a reviewer can open it, read it, rebuild it and re-run the verification harness.

The game itself was delivered as a release candidate. Section 8 lists, without
softening, what is finished and what is not.

---

## 2. Studio and credits

| Role | Credit |
|---|---|
| Studio | **RK VANTAGE GAMES** |
| Production partner | **NEXUS FORGE** |
| Project | LAST SIGNAL |
| Release | D24 release candidate, 8 December 2026 |

The project is owned and directed by the repository owner
([@Ridma-kithara](https://github.com/Ridma-kithara)). The startup idents — RK VANTAGE,
NEXUS FORGE and LAST SIGNAL — are owner-supplied 1920×1080 H.264 animations and are
included under `UnityProject/Assets/_Project/Resources/Branding/Video/`, with the
matching stings in `Resources/Boot/`.

---

## 3. Premise

A storm flood drowns an island research network. The player, **Rowan Hale**, is washed
ashore on Vessa's coast with a wound, no radio and no idea why the island's emergency
network answered a call that was never made.

The campaign runs five acts and thirty missions. The crash is not the inciting
incident; the signal is. Six factions, four endings, one question: whether the network
that was built to protect the coast should be switched back on, handed over, or
let go quiet.

Locations, regions, landmarks, characters and the full approved story are documented in
`Documentation/02_Story_Bible/` and `Documentation/03_Production_Bible/`, and are
reproduced with evidence in the D24 project report.

---

## 4. Feature summary

| Area | Delivered in D24 |
|---|---|
| Campaign | Five acts, M1–M30, four endings, credits |
| Characters | 14 canonical characters rebuilt in Blender 4.5.17 LTS (13 cast prefabs + Rowan's live rig) |
| Island | 10 regions, 15 landmark anchors, streamed terrain, weather, tides |
| Wildlife | 4 species, 51 animals, procedural behaviour |
| Menu | Realtime 3D island diorama: ocean, storm sky, forest passes, gulls, rain, six-shot camera choreography |
| Startup | RK VANTAGE → NEXUS FORGE → LAST SIGNAL idents, skippable, never replayed on return to menu |
| Audio | 51 original project-owned WAVs, three ident stings |
| Presentation | Letterboxed cinematic player, subtitle-led dialogue, campaign archive |
| Platforms | Windows x64, macOS Intel, macOS Apple Silicon |

---

## 5. Requirements

| Tool | Version used |
|---|---|
| Unity Editor (URP) | **6000.6.7f1** |
| Blender | **4.5.17 LTS** (source only; not needed to run the game) |
| OS for editing | macOS 14+ or Windows 11 |
| Disk | ~10 GB for the checkout plus Unity `Library/` |

Unity must be installed through Unity Hub. The project targets the Universal Render
Pipeline; there is no built-in-pipeline fallback.

---

## 6. Opening the project

```bash
git clone https://github.com/Ridma-kithara/LAST-SIGNAL.git
cd LAST-SIGNAL
git lfs pull
```

1. In Unity Hub choose **Add → Add project from disk** and select
   `LAST-SIGNAL/UnityProject`. The repository root is **not** a Unity project; the
   project lives one level down.
2. Open with Unity **6000.6.7f1**. Allow the first import to finish (several minutes).
3. Open `Assets/_Project/Scenes/MainMenu.unity` and press **Play**.
4. Build order is stored in `ProjectSettings/EditorBuildSettings.asset`:
   `MainMenu`, `Island_Phase4`, `AssetVerification`, `Island_Phase5`, `Island_Phase6`.

The player entry point is the startup sequence, which runs the three idents, then the
realtime menu diorama, then hands off to the campaign when **New Game** is chosen.

### Controls

| Action | Keyboard / mouse | Gamepad |
|---|---|---|
| Move | `W A S D` | Left stick |
| Look | Mouse | Right stick |
| Sprint | `Shift` | Left stick click |
| Jump | `Space` | A / Cross |
| Interact | `E` | X / Square |
| Cycle target | `Q` | Bumpers |
| Radio | `Tab` | D-pad |
| Map / Journal / Crafting | `M` / `J` / `C` | Menu |
| Pause | `Esc` | Start |
| Skip cutscene | `Esc`, `Space` or right mouse | A / Cross |

There is no full key-rebinding screen. Look sensitivity and Y-inversion are
configurable in **Settings → Controls**. That limitation is recorded in the audit
rather than presented as a remap feature.

---

## 7. Repository layout

```text
LAST-SIGNAL/
├── UnityProject/                  The Unity 6000.6.7f1 URP project
│   ├── Assets/
│   │   ├── _Project/              Game code, scenes, prefabs, data, audio, resources
│   │   │   ├── Scripts/           Runtime systems (startup, menu, campaign, wildlife…)
│   │   │   ├── Scenes/            MainMenu, Island_Phase4/5/6, AssetVerification
│   │   │   ├── Resources/         Boot idents, runtime-loaded assets, D24 characters
│   │   │   ├── Art/               Materials, textures, terrain and prop art
│   │   │   ├── Audio/             Source audio
│   │   │   └── Data/              Mission, dialogue, region and character data
│   │   ├── ThirdParty/            Owner-supplied GAMORA asset bridge
│   │   └── Tests/                 Edit-mode and play-mode tests
│   ├── ProjectSettings/           URP, input, quality and build configuration
│   └── Packages/                  Package manifest and lock
├── Assets_Custom/
│   ├── Blender/                   Blender sources: D23, D24, vegetation, structures…
│   ├── Exports/                   FBX/texture derivatives imported by Unity
│   └── Previews/                  Asset preview renders
├── Assets_External/               Owner-supplied external asset archives
├── Documentation/
│   ├── 02_Story_Bible/            Approved narrative canon
│   ├── 03_Production_Bible/       Systems, regions, characters, mission design
│   ├── 03_Production/, 05_Production/
│   ├── Assets/                    Asset registers
│   ├── Final/                     Preserved final documentation set
│   ├── 04_Audit/                  Per-release audit reports and 63-file evidence set
│   └── 06_D24_Release/            Document sources, media, evidence indexes, QA report
├── Builds/                        Release players (not in version control)
│   ├── Windows/x64/               Windows x64 player
│   ├── macOS/Intel/               Playable macOS Intel build — the single Spotlight app
│   ├── macOS/AppleSilicon/        Apple Silicon build (symlink into a .noindex folder)
│   ├── Release/                   Windows ZIP, checksums, build notes, prior manifests
│   └── Archive.noindex/           Obsolete bundles, archived not deleted
├── Project Reports/               The three deliverables: .docx, .pdf, .pptx
├── Logos/                         Studio logo source material
└── README.md, NOTICE.md, SECURITY.md
```

`Builds/`, `Project Reports/`, `_backups/`, `Library/`, `Logs/` and `UserSettings/` are
deliberately excluded from version control — see `.gitignore`. They still live inside
the checkout, not in a separate staging tree.

---

## 8. What is finished, and what is not

D24 is a **release candidate**. The distinction matters, so it is stated plainly.

### Verified in the built player

- Campaign start: menu → New Game → opening cinematic → M1 with the wound objective and
  cockpit prompt live.
- Startup idents play once, skip correctly, and do not replay on return to the menu.
- Menu navigation: keyboard, mouse and controller; every listed option opens.
- 41/41 D24 built-player checks, 14/14 startup checks, 110/110 D23 regression checks.
- 436/436 distribution checksums, 316/316 preserved D23 checksums and 63/63 evidence
  files verified. The 942-entry build-time manifest is kept as the builder's record.
- Performance on the reference host (macOS Intel, 2304×1440): 32.5 fps average,
  30.74 ms mean frame, p95 38.63 ms, p99 41.05 ms.

### Complete in source and build, not runtime-verified here

- **Windows x64** and **Apple Silicon** player builds were produced and their integrity
  was verified statically, but they could not be launched on the Intel Mac used for
  this release. No runtime claim is made for either target.

### Not delivered

| Gap | Status |
|---|---|
| Voice cast and dialogue performance | Not supplied; dialogue is subtitle-led |
| Original score and final mix | No composed score; four procedural music beds only |
| Lip-sync takes | Not produced |
| C01-A cockpit prelude, C03–C10, C16–C18 | Cinematics not produced (sets, performance and voice missing) |
| `GOV-09` Military Radio | Paid asset not acquired |
| Character fidelity | 13 characters share the P01 topology and pose; identity comes from garment, silhouette, hair, palette and proportion, not unique sculpts. Not AAA parity. |
| Menu diorama | Purpose-built low-cost menu scene, not the playable island |

The audit record in `Documentation/04_Audit/` documents each of these with the same
frankness; nothing here is claimed as complete when it is not.

---

## 9. Verification and evidence

The release audit is reproducible from the repository:

```bash
# built-player verification (macOS)
"/path/to/LAST SIGNAL.app/Contents/MacOS/LAST SIGNAL" -verifyD24
"/path/to/LAST SIGNAL.app/Contents/MacOS/LAST SIGNAL" -verifyStartup
"/path/to/LAST SIGNAL.app/Contents/MacOS/LAST SIGNAL" -verifyD23
```

| Report | Contents |
|---|---|
| `Documentation/04_Audit/D24_CONSOLIDATED_EXECUTION_REPORT_v1.0.md` | Release summary and held limitations |
| `Documentation/04_Audit/D24_MISSION_AND_CAMPAIGN_REPORT_v1.0.md` | M1–M30 implementation status |
| `Documentation/04_Audit/D24_CANONICAL_CHARACTER_REGISTER_v1.0.md` | All 14 characters, sources, rigs, limits |
| `Documentation/04_Audit/D24_STARTUP_AND_MENU_REPORT_v1.0.md` | Idents, menu diorama, choreography |
| `Documentation/04_Audit/D24_PERFORMANCE_AND_HARDWARE_REPORT_v1.0.md` | Frame data and capture method |
| `Documentation/04_Audit/D24_PLATFORM_BUILD_REPORT_v1.0.md` | Three builds, hashes, sizes |
| `Documentation/04_Audit/D24_AUDIO_AND_LICENCE_REGISTER_v1.0.md` | Every shipped WAV and its provenance |
| `Documentation/04_Audit/D24_WILDLIFE_REGISTER_v1.0.md` | Species, counts, behaviour |
| `Documentation/04_Audit/D24_DEFECT_REGISTER_v1.0.md` | Open defects and their severity |
| `Documentation/04_Audit/D24_VERIFICATION_AND_CHECKSUMS_REPORT_v1.0.md` | Test matrix and hash policy |
| `Documentation/04_Audit/D24_OWNER_ACTION_CHECKLIST_v1.0.md` | What the owner must supply or approve |

Evidence captures live under `Documentation/04_Audit/Evidence/` with a SHA-256
manifest at `Documentation/04_Audit/Evidence/D24/…` so a reviewer can confirm that a
figure in a report is the frame that was actually captured.

---

## 10. Repository layout and storage

- **Git LFS** holds unity scene files, archives, audio, video, EXR/PSD/TIFF masters
  (see `.gitattributes`). Run `git lfs pull` after cloning, or LFS files arrive as
  pointer text.
- **Blender `.blend` sources** are stored in the standard object store to stay inside
  the account's LFS quota; `.blend1` autosave backups are excluded entirely.
- **Generated players** (`Builds/`), Unity caches (`Library/`), logs, local backups and
  the Word/PowerPoint deliverables (`Project Reports/`) are intentionally not in this
  repository, but they *do* live inside the project checkout so the release is one
  directory:

  ```text
  LAST_SIGNAL/
  ├── Builds/
  │   ├── Windows/x64/                     Windows x64 player
  │   ├── macOS/Intel/LAST SIGNAL.app      Playable macOS Intel build (the Spotlight app)
  │   ├── macOS/AppleSilicon/              Apple Silicon build (symlink into a .noindex folder)
  │   ├── Release/                         ZIP, checksums, build notes, prior manifests
  │   └── Archive.noindex/                 Obsolete bundles, preserved
  └── Project Reports/                     The three deliverables: .docx, .pdf, .pptx
  ```

  `Builds/` and `Project Reports/` are ignored by Git; they are verified by
  `Builds/Release/D24_RELEASE_SHA256.txt` (436 files, all OK).
- Commit messages follow a plain `area: summary` convention.

---

## 11. Licensing and third-party material

All code, 3D art, Blender sources, textures generated by the project tooling and the 51
WAV files are original work created for LAST SIGNAL and are owned by the project. The
startup idents are owner-supplied. Third-party packages are limited to Unity's own
registry packages and the assets described in `NOTICE.md`.

No paid asset pack, no downloaded sound library, no scanned likeness and no
licence-restricted material is shipped. If a future contribution adds third-party
material, it must be recorded in `NOTICE.md` with its licence before merge.

---

## 12. Wiki

The project Wiki mirrors the documentation for readers who do not want to clone:

- Home — project overview and navigation
- 14 character pages — one per canonical character, with role, status and source
- M1–M30 pages — one per mission, with act, region, objectives and implementation status
- Systems and evidence pages — startup, menu, wildlife, audio, builds, defects

Start at the
[Wiki home](https://github.com/Ridma-kithara/LAST-SIGNAL/wiki).

---

## 13. Status

**D24 RELEASE CANDIDATE — 8 December 2026.**

Playable end to end: startup → menu → New Game → opening → M1–M30 → correct ending →
credits. Verified in the built macOS Intel player. Windows x64 and Apple Silicon builds
exist and verify statically; their runtime is unproven on the release host.

It is a complete release candidate, not a finished commercial release. The difference is
documented in section 8 and in the audit record.
