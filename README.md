# LAST SIGNAL

**A single-player survival-mystery campaign set on a drowned island that decides who can be heard.**

RK VANTAGE GAMES · in association with NEXUS FORGE
Master production build **D25** · 9 December 2026

![Last Signal main menu](Documentation/04_Audit/Evidence/D25/D25_INSTALLED_MENU.png)

*The installed D25 build, `/Applications/LAST SIGNAL.app`, showing the `MASTER PRODUCTION · D25` label.*

---

## 1. What this repository is

The complete source of **LAST SIGNAL** as delivered at the D25 master production build
(the D24 release candidate is preserved in the same history and build archive):

- the full Unity project (scripts, scenes, prefabs, materials, shaders, audio, resources),
- every Blender source file for the island, the structures, the props, the vegetation,
  the wildlife and all fourteen characters,
- the exported FBX/PNG asset derivatives used by Unity,
- the owner-supplied startup idents,
- the production bibles, the preserved D24 audit record and the D25 production matrix, defect register and evidence captures.

This repository is **not** a storefront or a demo package. It is the working project:
a reviewer can open it, read it, rebuild it and re-run the verification harness.

The game itself is delivered as a master production build with documented production
gaps. Section 8 lists, without softening, what is finished and what is not.

---

## 2. Studio and credits

| Role | Credit |
|---|---|
| Studio | **RK VANTAGE GAMES** |
| Production partner | **NEXUS FORGE** |
| Project | LAST SIGNAL |
| Release | D25 master production build, 9 December 2026 |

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

The campaign runs five acts, thirty standard missions (M1–M30) and the separate
twelve-minute D12 quiet window in Act IV. The crash is not the inciting incident; the
signal is. Six factions, four endings, one question: whether the network that was built
to protect the coast should be switched back on, handed over, or let go quiet.

Locations, regions, landmarks, characters and the full approved story are documented in
`Documentation/02_Story_Bible/` and `Documentation/03_Production_Bible/`, and are
reproduced with evidence in the D25 project report.

---

## 4. Feature summary

| Area | Delivered in D25 |
|---|---|
| Campaign | Five acts, M1–M30 + D12, four endings, credits |
| Characters | 14 canonical characters rebuilt in Blender 4.5.17 LTS (13 cast prefabs + Rowan's live rig) |
| Island | 10 regions, 15 landmark anchors, streamed terrain, weather, tides |
| Wildlife | 4 species, 51 animals, procedural behaviour |
| Menu | Emblem → cinematic title → interactive menu over the realtime 3D island diorama: ocean, storm sky, forest passes, gulls, rain, six-shot camera choreography |
| Startup | RK VANTAGE → NEXUS FORGE → LAST SIGNAL idents, skippable, never replayed on return to menu |
| Loading | Asynchronous island transition with a LAST SIGNAL loading screen, real milestone progress, blocked input until ready |
| Combat | Melee light/heavy strikes with a three-hit chain, guard, stamina-priced dodge with i-frames, Warden health/stagger and non-lethal defeat |
| Audio | 119 original project-owned WAVs (menu, island, weather, wildlife, movement, interaction, combat, cinematic), three ident stings, four persisted buses (Master / Music / Sound Effects / Ambience), one listener enforced in every scene |
| Presentation | Letterboxed cinematic player, 14 in-engine clips (C01-A, C02–C10, C15–C18) plus C11–C14 endings, subtitle-led dialogue, campaign archive |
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
| Light strike | `LMB` or `F` | Right trigger |
| Heavy strike | `RMB` | Right bumper |
| Guard (hold) | `Ctrl` | Left trigger |
| Dodge | `Alt` | B / Circle |
| Toggle combat card | `F1` | — |

There is no full key-rebinding screen. Look sensitivity and Y-inversion are
configurable in **Settings**, and the standalone **Controls** page lists every action
including combat. That limitation is recorded in the audit rather than presented as a
remap feature.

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
│   ├── macOS/Intel/               Build output; the playable copy is installed in /Applications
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

D25 is a **master production build**. The distinction matters, so it is stated plainly.

### Verified in the built player

- Campaign: M1→M30 + D12 walked end to end in the built player; 31/31 entries complete.
- D12 gate: charger armed, a legal Disclosure frame committed in the shipped console,
  Counterweight and final PSN decisions taken in the real two-option panel,
  `d12_complete` raised, and the gate sits immediately between M28 and M29.
- Menu: emblem → cinematic title → interactive menu, skippable and reduced-motion aware.
- Startup idents play once, skip correctly, and do not replay on return to the menu.
- 61/61 D25 built-player checks, plus 39/39 audio/gameplay checks (one AudioListener per
  scene, active island music, built ambience, 43/43 new clips, four persisted buses),
  with the preserved startup and D23/D24 suites re-run; 434/434 build-tree checksums.
- 14 in-engine cinematic clips (C01-A, C02–C10, C15–C18) and the C11–C14 endings with
  the canon precedence Open Channel → Standing Watch → Black Box → Clear Sky.
- 14 canonical characters resolve; 13/13 distinct appearance signatures; 13/13 cast
  heads carry facial shape keys. Four wildlife species, 51 animals, live state machines.
- Performance on the reference host (macOS Intel, 2304×1440, D24 measurement preserved):
  32.5 fps average, 30.74 ms mean frame, p95 38.63 ms, p99 41.05 ms.

### Complete in source and build, not runtime-verified here

- **Windows x64** and **Apple Silicon** D25 player builds were produced and their
  integrity was verified statically, but they could not be launched on the Intel Mac
  used for this release. Every build record says `runtime_tested_on_host: false`; no
  runtime claim is made for either target.

### Not delivered

| Gap | Status |
|---|---|
| Voice cast and dialogue performance | Not supplied; dialogue is subtitle-led |
| Original score and final mix | No composed score; procedural music beds only |
| Lip-sync takes | Not produced |
| C01-A, C03–C10, C16–C18 character performance | In-engine camera/subtitle presentations exist; rendered character acting and voice are not produced |
| `GOV-09` Military Radio | Paid asset not acquired |
| Character fidelity | 13 characters share the P01 topology and pose; identity comes from garment, silhouette, hair, palette and proportion, not unique sculpts. Not AAA parity. |
| Open-world traversal | The campaign is played in the 260 m slice, not the full 70.3 km² envelope |
| M20.1 bonded-copy route | `evidence_full` is not raised in normal play, so Handover cannot be unlocked from a real bonded copy; disclosed as a canon gap |

The audit record in `Documentation/04_Audit/` documents each of these with the same
frankness; nothing here is claimed as complete when it is not.

---

## 9. Verification and evidence

The release audit is reproducible from the repository:

```bash
# built-player verification (macOS)
"/path/to/LAST SIGNAL.app/Contents/MacOS/LAST SIGNAL" -verifyD25
"/path/to/LAST SIGNAL.app/Contents/MacOS/LAST SIGNAL" -verifyD24
"/path/to/LAST SIGNAL.app/Contents/MacOS/LAST SIGNAL" -verifyStartup
"/path/to/LAST SIGNAL.app/Contents/MacOS/LAST SIGNAL" -verifyD23
```

| Report | Contents |
|---|---|
| `Documentation/07_D25_Production/D25_PRODUCTION_MATRIX.md` | D25 audit, implementation and verification record |
| `Documentation/07_D25_Production/D25_DEFECT_REGISTER.md` | Every open D25 defect, dependency and canon gap |
| `Documentation/07_D25_Production/D25_EVIDENCE_INDEX.md` | D25 evidence files and their limits |
| `Documentation/04_Audit/D24_CONSOLIDATED_EXECUTION_REPORT_v1.0.md` | Preserved D24 release summary and held limitations |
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

Evidence captures live under `Documentation/04_Audit/Evidence/`; the D25 set is in
`Evidence/D25/` and the D24 manifest remains preserved in `Evidence/D24/`. The D25
machine-readable result is `D25_BUILT_PLAYER_VERIFICATION.json`; the Intel runtime note
is `D25_RUNTIME_INTEL.json`.

---

## 10. Repository layout and storage

- **Git LFS** holds Unity scene files, archives, audio, video and EXR/PSD/TIFF masters
  (see `.gitattributes`). Run `git lfs pull` after cloning, or LFS files arrive as
  pointer text.
- **Blender `.blend` sources** are committed in the standard object store. All 107
  project `.blend` files outside local backups are tracked; `.blend1` autosave copies
  are excluded.
- **Generated players** are published on the GitHub **D25 release**. Complete macOS
  `.app` bundles and the Windows x64 tree are not stored as Git blobs: the Free plan's
  Git LFS quota (1 GB, with 354 MB already used) cannot hold the 2.7 GB build set, and
  GitHub rejects any single file over 100 MB outside LFS. The same verified binaries
  are attached to the release in full, with SHA-256 sums. The local checkout keeps them
  under `Builds/` so the release is one directory:

  ```text
  LAST_SIGNAL/
  ├── Builds/
  │   ├── Windows/x64/                     Windows x64 player
  │   ├── macOS/Intel/LAST SIGNAL.app      Build output (archived after install)
  │   ├── Archive.noindex/                 Preserved earlier builds, incl. the installed-app backup
  │   ├── macOS/AppleSilicon/              Apple Silicon build (symlink into a .noindex folder)
  │   ├── Release/                         ZIP, checksums, build notes, prior manifests
  │   └── Archive.noindex/                 Obsolete bundles, preserved
  └── Project Reports/                     The three deliverables: .docx, .pdf, .pptx
  ```

  `Builds/` remains ignored by Git and is verified by
  `Builds/Release/D25_RELEASE_SHA256.txt`. The three report deliverables in
  `Project Reports/` are tracked so a reader can open them without a build. The
  preserved D24 manifest records 436 files.
- Commit messages follow a plain `area: summary` convention.

---

## 11. Licensing and third-party material

All code, 3D art, Blender sources, textures generated by the project tooling and the 119
WAV files are original work created for LAST SIGNAL and are owned by the project. The
startup idents are owner-supplied. Third-party packages are limited to Unity's own
registry packages and the assets described in `NOTICE.md`.

No paid asset pack, no downloaded sound library, no scanned likeness and no
licence-restricted material is shipped. If a future contribution adds third-party
material, it must be recorded in `NOTICE.md` with its licence before merge.

---

## 12. Wiki

The 58-page project wiki is published live:

**https://github.com/Ridma-kithara/LAST-SIGNAL/wiki**

It covers the project home, all 14 character pages, M1–M30 + D12, startup and menu,
builds and platforms, audio and licence, verification, defects, installation and the
release. The Markdown source is versioned in
`Documentation/07_D25_Production/wiki/` (the preserved D24 set remains in
`Documentation/06_D24_Release/wiki/`).

---

## 13. Public source and licence

This repository is the public, legally distributable source release. Original project
work — code, Blender sources, Unity project, 119 WAVs, the LAST SIGNAL Display typeface —
is included. Third-party material is recorded in
[`NOTICE.md`](NOTICE.md):

- **Included:** Poly Haven textures (CC0 1.0), the Bridge by kakoyto (CC BY 4.0, with
  attribution), and the owner-supplied branding idents.
- **Excluded by licence:** Wooden Crate (Max3d, Fab) and Power Cable (Quixel Megascans,
  Fab) are Fab Standard License (Personal), which forbids standalone redistribution.
  Their editable sources are not in this repository or its history; lawful installation
  steps are in
  [`Documentation/Assets/EXCLUDED_FAB_ASSETS_AND_INSTALL.md`](Documentation/Assets/EXCLUDED_FAB_ASSETS_AND_INSTALL.md).
  The finished games still contain them as part of the product, which the licence allows.
- **Not acquired:** the official GOV-09 Military Radio. No claim is made that it exists.
- No credentials, tokens, keys or personal documents are tracked.

## 14. D25 release downloads

The complete D25 distributables are attached to the repository's
[**D25 release**](https://github.com/Ridma-kithara/LAST-SIGNAL/releases/tag/D25):

| Package | Platform | Contents | Runtime status |
|---|---|---|---|
| `LAST_SIGNAL_D25_macOS_Intel.zip` | macOS Intel x86_64 | Full `LAST SIGNAL.app` | **Runtime-tested** on the Intel host and installed at `/Applications/LAST SIGNAL.app`: 39/39 audio, 61/61 D25, 41/41 D24, 14/14 startup, 113/113 D23 |
| `LAST_SIGNAL_D25_macOS_AppleSilicon.zip` | macOS Apple Silicon ARM64 | Full `LAST SIGNAL.app` | Built and manifest-verified; **not runtime-tested** (no ARM host) |
| `LAST_SIGNAL_D25_Windows_x64.zip` | Windows x64 | Full player tree (`LAST SIGNAL.exe`, `UnityPlayer.dll`, `_Data`) | Built and manifest-verified; **not runtime-tested** (Intel macOS host) |
| `D25_RELEASE_SHA256.txt` | — | SHA-256 for the shipped trees | Verified locally |

All players are unsigned and not notarised. On macOS, right-click → Open. On Windows,
approve SmartScreen if prompted. The repository also records the exact local paths,
sizes and build records under `Releases/D25/` and
`Documentation/04_Audit/Evidence/D25/`.

The binaries are release assets rather than Git blobs because of the plan's Git LFS
quota; that limit is reported exactly, not hidden.

## 15. Status

**D25 MASTER PRODUCTION BUILD — 9 December 2026.**

Playable end to end: startup → emblem/title → menu → New Game → opening → M1–M30 + D12 →
correct ending → credits. Verified in the built macOS Intel player. Windows x64 and
Apple Silicon builds exist and verify statically; their runtime is unproven on the
release host.

It is a complete master production build, not a finished commercial release. The
difference is documented in section 8, the D25 defect register and the production
matrix.
