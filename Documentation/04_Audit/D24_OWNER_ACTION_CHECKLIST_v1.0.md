# D24 — Owner Action Checklist (v1.0)

**Record date:** 8 December 2026
**Project:** LAST SIGNAL — RK VANTAGE GAMES / NEXUS FORGE
**Purpose:** everything the owner must do that this build host could not do, plus the
optional steps to finish distribution.

---

## A. Mandatory before treating D24 as platform-complete

### A.1 Windows x64 runtime test

1. Copy `Builds/Release/LAST_SIGNAL_D24_Windows_x64.zip` (423,093,057 bytes, SHA-256
   `566de7e3...a84bc0`) to a Windows 10/11 x64 PC.
2. Extract and run `LAST SIGNAL.exe`; approve SmartScreen if prompted.
3. Verify: three idents in order → animated menu → New Game → C01 → M1; Continue;
   Load Game; Settings/Graphics; Credits; Quit.
4. Return to the menu from Settings/Credits and confirm the idents do **not** replay.
5. Play at least M7 (Field Cutter + Quiet Limit) and trigger one ending (or use a
   prepared save) to confirm C11 starts.
6. Record OS build, CPU, GPU, resolution, quality preset and approximate frame rate.
7. If anything fails, attach the log from
   `%USERPROFILE%\AppData\LocalLow\RK VANTAGE GAMES\LAST SIGNAL\Player.log`.

### A.2 Apple Silicon runtime test

1. Copy `Builds/macOS/AppleSilicon.noindex/LAST SIGNAL.app` to an Apple Silicon Mac.
2. Right-click → Open the first time (unsigned build).
3. Verify startup, menu, New Game, M1 and one wildlife sighting; check audio.
4. Record macOS version, chip, resolution and frame rate.

### A.3 Signing (only if distributing outside the owner's machines)

- macOS builds are unsigned/not notarised; Windows is unsigned. For public
  distribution, sign/notarise with the studio's certificates. No signing material is
  present in this project.

## B. Content / production decisions

| Item | Decision needed |
|---|---|
| Voice cast, score, final mix | Approve budget/source. All dialogue is subtitle-led until then. |
| Character quality | Approve an art pass for scanned/unique sculpts, costume sculpts, lip-sync and Rowan's facial keys. |
| C01-A and C03–C10/C16–C18 | Approve cockpit set, performances and cinematic production. |
| `GOV-09` Military Radio paid asset | Acquire or formally waive; the in-house prop does not satisfy it. |
| Key rebinding | Approve a controls-remap screen if required by the submission brief. |
| Reef eel density | Optional: add more eels/habitat. |

## C. Release/distribution

1. Keep `Builds/macOS/Intel/LAST SIGNAL.app` as the single Spotlight app. The Apple
   Silicon bundle stays under `.noindex`.
2. Keep `Builds/Archive.noindex/` intact (obsolete bundles + `ARCHIVE_MANIFEST.txt`); do not
   delete it while D23 evidence is still required.
3. If Spotlight shows stale entries on another Mac, run `sudo mdutil -E /` once.
4. Distribute the Windows ZIP and the macOS apps from `Builds/`; no
   `/Applications` install was performed.
5. Verify checksums before distribution:
   - `Builds/Release/D24_RELEASE_SHA256.txt` — 436 entries (distribution). The
     942-entry `D24_BUILD_TREE_SHA256_942.txt` is a historical build record, not a
     live check: 506 debug entries from the original tree were not carried over.
   - `Builds/Release/prior_release_checksums/D23_RELEASE_SHA256.txt` — 316 entries (D23 preserved).

## D. Documentation approvals

- Review the D24 audit set in `Documentation/04_Audit/D24_*.md`.
- Review the Word report and PowerPoint in `Project Reports/`.
- Approve or amend the stated limitations; do not remove them without the
  corresponding production work.
- The report and slides intentionally state that voice/score, C01-A, AAA character
  quality, Windows/ARM runtime and 60 fps are not delivered.

## E. GitHub (blocked on owner authentication)

The project source is prepared for a private repository, but **no GitHub
authentication is available on this host** (`gh` is not installed, no credential
helper, no usable SSH key/token). To publish:

1. Install GitHub CLI (`brew install gh`) or use an existing authenticated machine.
2. `gh auth login` — choose GitHub.com, HTTPS, and authenticate in the browser.
3. From the project root:
   ```
   git remote add origin https://github.com/<owner>/LAST-SIGNAL.git
   git push -u origin main
   ```
4. Create the Wiki from the prepared pages (see `GitHub/wiki/` in the project) via
   the repository Wiki tab, or with `gh`/the API once authenticated.

Do not make the repository public without owner approval. The prepared repository is
private-by-default in intent; visibility is set at creation time.

## F. Optional polish

- Menu diorama silhouette/shading-band art pass.
- Gull landing blend to remove the height snap.
- Rowan facial shape keys.
- Add animal vocalisations when audio production exists.
- A controls-remapping screen.
