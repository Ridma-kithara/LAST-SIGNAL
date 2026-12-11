# LAST SIGNAL — D25 final handoff report

**Date:** 11 December 2026
**Phase:** D25 master production, audio completion and storage consolidation
**Installed build:** `/Applications/LAST SIGNAL.app` (macOS Intel x86_64)
**Binary SHA-256:** `8b75cc1106a34c235ddd7f843c80ff74fc29de7ae55e060296355a5f4cbc7ef1`
**Repository:** https://github.com/Ridma-kithara/LAST-SIGNAL — **public**

Legend: **VERIFIED COMPLETE** · **IMPLEMENTED, NOT RUNTIME VERIFIED** ·
**PARTIALLY COMPLETE** · **BLOCKED** · **NOT STARTED**

---

## 1. Audio: the silence defect and its fix

**Status: VERIFIED COMPLETE on macOS Intel.**

| Item | Detail |
|---|---|
| Reported symptom | Menu music and idents played; the island, combat and interactions were silent |
| Root cause | `MainMenu.unity` held the only `AudioListener`; `Island_Phase5`/`Island_Phase6` had none, so unloading the menu left every island source inaudible |
| Fix | `Audio/AudioListenerGuard.cs` installs one listener on the active/main camera after each scene load and removes duplicates; `AudioDirector` re-asserts it every 2 s |
| Secondary fix | Island ambience was a quiet 2D wash; many events had no clip at all |

### 1.1 Coverage delivered

119 original WAVs (all project-generated procedural synthesis; **no** sampled,
licensed or extracted commercial audio):

| Bus | Files | Examples |
|---|---:|---|
| Boot stings | 3 | RK VANTAGE, NEXUS FORGE, LAST SIGNAL |
| Music | 4 | Menu, island, tension, ending |
| Ambience | 7 | Day/night jungle, coast waves, stream, frogs, insects, dread |
| Weather | 5 | Waves, thunder, rain loop, storm loop, wind loop |
| Wildlife | 7 | Bird ×3, goat ×2, rat, eel — spatial one-shots |
| Combat | 20 | Light/heavy swing, impact, guard, dodge, blocked, player pain/death, enemy alert/footsteps ×3, Warden melee, gunshot, disengage, victory |
| Foley | 37 | Grass/dirt/rock/wood/water steps, jump, land, heavy land, breath, pain, swim, crouch, door, station, craft, equip, crate, save, pickup, interact, bandage, drink, eat |
| UI | 10 | Menu, confirm, error, prompt |
| Radio | 4 | Static, beacon |
| Cinematic | 4 | Transition, ending calm, ending tense, credits |
| Survival | 18 | Injury, shelter, water, location beds |

Wiring: startup idents → menu music/UI/waves → loading transition → island
music/ambience/weather → footsteps, jump, land, crouch, breathing, swim →
pickups, inventory, equipment, cutter, crate, door, station, radio, objectives,
crafting, save/load → melee, heavy, impact, enemy hit/attack/footsteps, block,
dodge, player damage, encounter cues, Warden ranged, victory → opening
cinematic, ending beds C11–C14, credits. Music and ambience duck under dialogue
and cinematics and resume. No dialogue audio was invented; text-only dialogue
intentionally has none.

Master / Music / SFX / Ambience apply immediately and persist
(`AudioBusSettings` + `PlayerPrefs`); Master scales the listener. One
`AudioDirector`, one listener per scene, no duplicate music source; audio
survives New Game, Continue and Load.

### 1.2 Audio verification

`-verifyD25Play` on the installed build: **39 passed, 0 failed, 39 checks**,
including:

```
island has exactly one AudioListener (1)
island music track is active
island ambience is built
day/night/coast/stream/dread beds are assigned
D25 audio library loads (43/43)
music/SFX/ambience buses change the real sources
volumes persist to PlayerPrefs
master listener volume is audible (0.89)
no duplicate audio director
```

Waveform check: all 119 WAVs decoded, non-silent; zero duplicate SHA-256 pairs.

**Honest limit:** this is an in-build probe plus waveform inspection, not a
human audition, loudness standard, dynamic mix or surround pass. Those remain
PARTIALLY COMPLETE / blocked on the owner.

---

## 2. Gameplay and UI defects

| Defect | Status | Evidence |
|---|---|---|
| Off-camera Warden attacks with no feedback | **VERIFIED COMPLETE** | `ThirdPersonCameraRig.FramePoint`/`AutoFraming`; damage frames the attacker; mouse input cancels |
| Target bar lost after a hit | **VERIFIED COMPLETE** | Threat scan runs before the input gate |
| Harsh M1 bleed (0.7 HP/s) | **VERIFIED COMPLETE (balance)** | 0.45 HP/s, bandage flow unchanged; automated + earlier manual play |
| ESC menu behaviour | **VERIFIED COMPLETE** | ESC opens Settings, closes modals; time-scale restored |
| Dialogue Space/Enter selection | **VERIFIED COMPLETE** | First choice selected |
| Crate placement conflicts | **PARTIALLY COMPLETE** | support/overlap checks present; no dedicated automated regression |
| Heavy attack live proof | **PARTIALLY COMPLETE** | assertion-level only; not separately proven live |

---

## 3. Full storage audit, duplicates and cleanup

**Status: VERIFIED COMPLETE.** Read-only audit first, then explicit-path
cleanup; nothing was deleted before classification.

| Item | Before | After |
|---|---:|---:|
| Project | 41,220,544 KB (≈39.3 GiB) | 24,874,040 KB (≈23.7 GiB) |
| Free disk | 84 GB | 94 GB (87 GB after rebuilding three players and re-zipping) |
| Deleted paths | — | **256 paths, 15.61 GB** |

Reclaimed by category: superseded D25 install snapshots 10,650.6 MB; Unity
`Library/Bee` 2,312.0 MB; player build cache 1,492.4 MB; build history
1,185.9 MB; Burst cache 219.6 MB; shader cache 73.9 MB; superseded logs 29.1 MB;
4 abandoned recorder-validation clips 17.2 MB.

Every path, byte count and SHA-256 prefix is in
`Documentation/04_Audit/D25_CLEANUP_MANIFEST.txt`.

Duplicates found: `pre_r8`/`pre_r9` byte-identical (one removed); no duplicate
audio hashes; no duplicate `.blend`/FBX/large assets; release ZIPs all distinct.

**Preserved untouched:** Unity assets/`.meta`/scenes/scripts/prefabs,
`ProjectSettings`, Blender originals (107 `.blend`), exports, `Builds/Release`
ZIPs, `D24_builds`, D23/D24/D25 evidence, `Documentation/Final`, registers,
`.git` + all LFS objects, the installed app, one rollback install
(`pre_r13`). The two five-minute D25 test captures were later deleted under explicit
owner approval (§4).

**OWNER APPROVAL REQUIRED (not deleted):**
`Builds/Archive.noindex/Project_Builds` (7.3 GB) and
`Builds/Archive.noindex/D23` (780 MB).

---

## 4. Owner video and the temporary captures

**Status: owner video preserved; the two agent test captures deleted on explicit owner approval.**

No owner-supplied gameplay video exists on this machine (project, Desktop,
Movies, Documents, iCloud Drive, Downloads, plus an `mdfind` duration sweep). It
was never touched.

The two agent-recorded five-minute D25 captures were verified against the audit
(byte size, duration and SHA-256 all matched) and then permanently deleted under
the owner's explicit instruction, with no backup made:

| File (in `/private/var/folders/43/y5krjqg950s10t6ms9qph6rr0000gn/T/opencode/`) | Bytes | Duration | SHA-256 |
|---|---:|---:|---|
| `D25_CAPTURE_20261210_182512.mov` | 803,341,331 | 320.04 s | `0a0da886…c59e1e57` |
| `D25_CAPTURE_20261210_185539.mov` | 1,040,595,143 | 335.03 s | `470ce0bb…3e9e524a` |

Total reclaimed: **1,843,936,474 bytes = 1.717 GiB = 1.843 GB** (measured free-space
gain 1,816,800 KB). Both paths confirmed absent afterwards. The preserved
`D22_ENDINGS_REVIEW_960x540.mov` and every branding/cinematic video remain.
Details: `Documentation/04_Audit/D25_VIDEO_PRESERVATION.md`.

## 5. Builds and installation

| Platform | Binary SHA-256 | Size | Runtime status |
|---|---|---:|---|
| macOS Intel x86_64 | `8b75cc1106a34c235ddd7f843c80ff74fc29de7ae55e060296355a5f4cbc7ef1` | 768 MB | **runtime tested 39/39** |
| macOS Apple Silicon arm64 | `dcf3387d364b4ba888577a8186cca9a79b5d72b71e3729a334e53e7f85ef418f` | 768 MB | built + `file`-verified only |
| Windows x64 | `fb0c712f30d435af802571a154a93b24f6f7e4a4c1b422c9f6540a62ebb15d6e` | 787 MB | built + `file`-verified only |

Installation: previous app archived intact as `LAST SIGNAL_pre_r13.app`, then
the verified Intel build installed and hashed. Build-tree checksums
**434/434 OK**; package checksums **3/3 OK**. Builds are unsigned and not
notarised.

### 5.1 Regression suites on the installed build

| Suite | Result |
|---|---|
| `-verifyD25Play` | **39 / 39** |
| `-verifyD25` | **61 / 61** |
| `-verifyD24` | **41 / 41** |
| `-verifyStartup` | **14 / 14** |
| `-verifyD23` | **113 / 113** |

All five exited 0. D24-vs-D25: D24 remains 41/41 (no regression); D25 adds the
audio assertions, camera/combat feedback and the 44 new cues.

---

## 6. GitHub publication

**Status: see §6.3.**

| Check | Result |
|---|---|
| Visibility (authenticated + anonymous API) | `private: false`, `visibility: public`, `has_wiki: true` |
| Anonymous README | HTTP 200 |
| Anonymous repository page | HTTP 200 |
| Anonymous D25 release page | HTTP 200 |
| Secret scan of all changed text | no tokens, keys or passwords |
| Paid assets in HEAD | none (only the exclusion notice is tracked) |
| Owner video uploaded | no |

### 6.1 Release packages (uploaded and digest-verified)

| Package | Bytes | SHA-256 |
|---|---:|---|
| `LAST_SIGNAL_D25_macOS_Intel.zip` | 443,724,749 | `29f26ca59dca41776030556837e5d3ddef68e34a892dd9b6b8919ec6ce98c987` |
| `LAST_SIGNAL_D25_macOS_AppleSilicon.zip` | 440,622,001 | `2738130e0bef4999f9c1a5ba2c43b5f59270b00b985af878d74d5d8d97977717` |
| `LAST_SIGNAL_D25_Windows_x64.zip` | 450,827,217 | `7779120e4cd3ccb2d6bb833dc88fb1459838c85c61ce1b55de22bf1e8a50c21c` |

### 6.2 Wiki

All **55 public pages** (plus sidebar and footer) are prepared, link-checked (0 broken
internal links) and in the repository, and the wiki feature is publicly enabled.
Publishing is **BLOCKED** by GitHub: the wiki git repository is created lazily by
the first page saved in a signed-in browser; there is no wiki API and no signed-in
web session on this machine. `Tools/publish_wiki.sh` completes the publish in one
command after a single manual page creation.
See `Documentation/07_D25_Production/D25_WIKI_PUBLICATION.md`.

### 6.3 Push and history rewrite

The approved Fab-purge rewrite is now on the remote:

```
LFS upload   137/137 objects, 393 MB
main         2e7c404 -> fae2da8 (forced) -> documentation commits up to the live tip
tag D25      216e6be -> new annotated tag on the current tip
```

Anonymous checks after the push: repository page HTTP 200, README HTTP 200,
`AUDIO_REGISTER_D25.md` HTTP 200 ("119 WAV assets"), `AudioListenerGuard.cs`
HTTP 200, D25 release page HTTP 200. A new audio LFS object answers an anonymous
batch request with a valid download href (3,528,044 B). Details in
`D25_GITHUB_PUBLICATION.md`. Release-asset upload state is recorded there in
§4.1.

---

## 7. Reports and registers

| Deliverable | Status |
|---|---|
| Complete project report, DOCX (42 figures, 1,921 paragraphs, 68 tables) | **VERIFIED COMPLETE**, regenerated 11 Dec with 119-audio coverage and the listener fix |
| Complete project report, PDF (47 MB) | **VERIFIED COMPLETE**, exported from the regenerated DOCX |
| Project presentation, PPTX (34 slides) | **VERIFIED COMPLETE**, audio slide now 119 cues |
| Audio register | **VERIFIED COMPLETE** (119 files, wiring, bus map) |
| Asset licence register, build register, mission/character/cinematic/wildlife registers | **VERIFIED COMPLETE** for D25 scope |
| Defect and dependency register | **VERIFIED COMPLETE**, D25-F01…F06 recorded |
| Storage audit, cleanup manifest, file-management guide, video preservation | **VERIFIED COMPLETE** |

---

## 8. What remains open (honest)

| Item | Status | Owner/dependency |
|---|---|---|
| Wiki pages live | **BLOCKED** | one manual first-page creation in a signed-in browser |
| Release ZIP uploads to GitHub | **VERIFIED COMPLETE** | all five D25 assets uploaded; GitHub digest matches local SHA-256; anonymous ranged download HTTP 206 |
| Voice acting, lip-sync, dialogue bus | **BLOCKED** | no approved voice assets exist |
| Original orchestral score, final loudness/surround mix, human audition | **NOT STARTED / PARTIALLY COMPLETE** | owner/audio engineer |
| Apple Silicon and Windows runtime testing | **IMPLEMENTED, NOT RUNTIME VERIFIED** | no ARM/Windows host here |
| Code signing / notarisation | **BLOCKED** | no certificate |
| GOV-09 Military Radio | **BLOCKED** | paid asset never acquired; lawful in-house prop in use |
| M20.1 bonded-copy route / `evidence_full` canon gap | **DISCLOSED, NOT PATCHED** | owner/content decision |
| Crate placement and heavy-attack live proof | **PARTIALLY COMPLETE** | additional playtest |
| Day cycle ~20 min/day, dark nights, synthetic input limits | **KNOWN LIMITATION** | design/QA tuning |

---

## 9. Exact verification artefacts

- `Documentation/04_Audit/D25_STORAGE_AUDIT.md`
- `Documentation/04_Audit/D25_CLEANUP_MANIFEST.txt` (256 paths)
- `Documentation/04_Audit/D25_VIDEO_PRESERVATION.md`
- `Documentation/04_Audit/D25_FILE_MANAGEMENT_GUIDE.md`
- `Documentation/07_D25_Production/D25_AUDIO_COMPLETION_REPORT.md`
- `Documentation/07_D25_Production/D25_WIKI_PUBLICATION.md`
- `Documentation/07_D25_Production/D25_GITHUB_PUBLICATION.md`
- `Builds/Release/BUILD_NOTES_D25.md`
- `Builds/Release/D25_RELEASE_SHA256.txt` (434 entries)
- `Builds/Release/D25_RELEASE_ASSETS_SHA256.txt` (3 packages)
- `Tools/health_check.sh` — repeatable integrity check
- `Tools/publish_wiki.sh` — one-command wiki publish
