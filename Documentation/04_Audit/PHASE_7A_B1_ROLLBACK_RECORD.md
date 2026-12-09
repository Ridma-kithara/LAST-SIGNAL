# LAST SIGNAL — PHASE 7A B1 ROLLBACK RECORD

| Field | Value |
|---|---|
| Project | LAST SIGNAL |
| Team | NEXUS FORGE |
| Studio | RK VANTAGE GAMES |
| Competition | GAMORA 2026 |
| Document ID | GAMORA-7A-B1-ROLLBACK-001 |
| Version | 1.0 |
| Date of record | 3 December 2026 |
| Status | VERIFIED ROLLBACK POINT — NOT EXERCISED |
| Scope | Pre-B1 Unity project, audit documentation and macOS development player |
| Classification | Internal competition record |

## 1. Purpose

This record identifies the verified rollback point created before the first B1
edit, states exactly what it covers, and defines the safe restore procedure. The
rollback point was created and verified but has **not** been exercised, because
B1 passed its verification gates.

No Git repository exists at the project root or at `UnityProject`. Rollback
therefore relies on the archive and the separate pre-B1 application backup, not
on commits, resets or checkouts.

## 2. Rollback point

| Item | Value |
|---|---|
| Archive | `_backups/phase7a_b1_pre_20261203_165116.tar.gz` |
| Created | 3 December 2026, 16:51:16 local record time |
| Format | gzip-compressed tar archive |
| Size | 159 MB |
| Entries | 771 |
| SHA-256 | `1c9d140d4d75a1f4cb6a50ad5cfdbbccb589a5060f9f4166c117140af14c293e` |
| Verification | Archive listing succeeded; 771 entries counted; SHA-256 recorded and re-checked |
| Pre-B1 player backup | `_backups/phase6_macos_pre_p7a.app` (702 MB) |
| Pre-B1 player executable SHA-256 | `5770422556188b172844dfd3c215fa2c8c65f5c1852ccd7fdf2e35ddc453eba6` |

The archive was created before any B1 source, asset, scene or documentation edit.
No B1 edit began before the archive existed and its hash was recorded.

## 3. Exact coverage

The archive contains:

| Root | Content |
|---|---|
| `UnityProject/Assets` | 535 entries: the full pre-B1 Unity asset tree, including the Phase 4/5/6 scenes, scripts, tests and metadata |
| `UnityProject/Packages` | 3 entries: package manifest and lock data |
| `UnityProject/ProjectSettings` | 27 entries: project settings and Unity version |
| `Documentation/04_Audit` | 206 entries: the pre-B1 audit record |

The archive does **not** contain:

- `Assets_Custom/` (the Blender sources and exports, including the B1 multitool);
- `Builds/` (the development player output);
- `Documentation/02_Story_Bible/`, `Documentation/03_Production_Bible/`,
  `Documentation/05_Production/` or other documentation roots;
- the root-level project files outside the listed roots.

Those omissions are intentional for a B1 rollback: the Bibles, registers and
dataset were not edited by B1, and the player has its own backup. The rollback
procedure must handle new B1-only files separately; extraction alone does not
remove files that did not exist when the archive was made.

## 4. Pre-B1 reference hashes

These values identify the pre-B1 state and are used to verify a restore.

| Artifact | Pre-B1 SHA-256 |
|---|---|
| `UnityProject/Assets/_Project/Scripts/Phase6/MissionService.cs` | `bc5d155a42d10731753054ed783a3ac79b0808661e1f91940ea8c52a8a0e531a` |
| `UnityProject/Assets/Scenes/Island_Phase6.unity` | `483727f4af14b08f7c11fa18158214ea50e2cf5aef4878db9994b5531b46a1bc` |
| `UnityProject/Assets/_Project/Scripts/Phase6/Phase6SaveState.cs` | `42e838b8316589b96033c4c4485161463b0e179875222a5590b180aac714e16d` |

Current B1 values, for contrast:

| Artifact | Current B1 SHA-256 |
|---|---|
| `MissionService.cs` | `a65648fc60a07ecfc7bfe0eef69f86af83c50885f97ab600037a56d1c07b754c` |
| `Island_Phase6.unity` | `d32feab53082a889fef43f6d52aa175449286978360d59782280db4bd27632d2` |
| `Phase6SaveState.cs` | `b4715478070e6c7c75837956b7842abd87007c87d724e8c390acd9801a6c5c50` |

## 5. Restore procedure

This procedure is for a written owner rollback decision. It must be executed
with Unity and the built player closed.

1. **Quarantine, do not delete, B1-only work.** Move the following to a
   timestamped folder such as `_backups/phase7a_b1_removed_<timestamp>/`:
   - `UnityProject/Assets/_Project/Data/Phase7A/`
   - `UnityProject/Assets/_Project/Resources/Phase7A/`
   - `UnityProject/Assets/_Project/Prefabs/Phase7A/`
   - `UnityProject/Assets/_Project/Art/Custom/Models/Tools/PROP_Multitool_A.fbx`
     and its `.meta`
   - the B1-added data scripts under
     `UnityProject/Assets/_Project/Scripts/Data/`
   - `CampaignStateService.cs`, `MultitoolService.cs`, `MultitoolView.cs`,
     `ToolState.cs`, and their `.meta` files
   - `Phase7AB1Tests.cs`, `Phase7AToolPlayModeTests.cs`,
     `Phase7AContentBuilder.cs`, `Phase7AToolBuilder.cs`, and their `.meta` files
   - `Documentation/04_Audit/Evidence/Phase7A/` and the ten B1 controller
     deliverables listed in `PHASE_7A_OWNER_REVIEW_STOP.md`
   - `Assets_Custom/Blender/Tools/PROP_Multitool_A.blend`,
     `Assets_Custom/Exports/Tools/PROP_Multitool_A.fbx`,
     `Assets_Custom/Previews/PROP_Multitool_A.png` and the record JSON.
2. **Extract the archive over the project root.** From `LAST_SIGNAL/`, extract
   `_backups/phase7a_b1_pre_20261203_165116.tar.gz`. This restores the pre-B1
   `UnityProject/Assets`, `Packages`, `ProjectSettings` and
   `Documentation/04_Audit`.
3. **Verify the reference hashes.** Confirm the three pre-B1 hashes in §4 and
   confirm the archive hash in §2. Do not proceed if any hash differs.
4. **Restore the pre-B1 player, if the player must be rolled back.** Move the
   current `Builds/Phase6/macOS/LAST SIGNAL.app` aside and restore
   `_backups/phase6_macos_pre_p7a.app` to the same path, or launch the backup in
   place for comparison.
5. **Reopen Unity and let it reimport.** Run the pre-B1 EditMode and PlayMode
   suites and the pre-B1 Phase 6 validation. Record their executed counts; do not
   assume the B1 counts still apply.
6. **Record the rollback outcome** in this document with the operator, time,
   restored hashes and test results.

## 6. Prohibited actions

- Do **not** run `git reset`, `git clean` or `git checkout --force`; there is no
  repository, and such commands could destroy uncommitted work.
- Do **not** delete B1 source assets, Blender sources or captures. Quarantine
  them so the work can be reviewed or recovered.
- Do **not** extract the archive over a running Unity editor or a running
  player.
- Do **not** use the archive to “restore” the Story Bible, Production Bible,
  official asset register or requirement dataset; those were not edited by B1
  and are outside its coverage.
- Do **not** treat a rollback as a canon or governance decision.

## 7. Rollback triggers

| Trigger | Action |
|---|---|
| Owner rejects the B1 result | Execute §5 after written instruction. |
| A B1 acceptance claim is found to be unsupported by evidence | Stop, preserve evidence, assess; roll back if the defect is not correctable in B1. |
| A canon or governance violation is found | Stop affected work; roll back only on owner instruction. |
| An unrecoverable Phase 6 regression is introduced | Restore the pre-B1 archive and player, then re-run the pre-B1 suites. |
| The O-05 organiser clarification conflicts with S-04 | Stop affected work; do not invent a rule; escalate before any rollback. |

## 8. Status

| Check | Result |
|---|---|
| Rollback point created before B1 edits | Yes |
| Archive listing verified | Yes — 771 entries |
| Archive SHA-256 recorded | Yes — `1c9d140d…c293e` |
| Pre-B1 player backed up | Yes — 702 MB |
| Pre-B1 player executable hash recorded | Yes — `57704225…eba6` |
| Restore exercised | **No** — B1 passed; the restore remains a contingency |
| Git repository | **No** — archive/backup rollback only |

The rollback point remains available. It must not be removed or overwritten
until the owner accepts B1 and the next controlled phase begins.
