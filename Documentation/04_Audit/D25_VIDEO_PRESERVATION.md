# D25 video preservation record

**Date:** 11 December 2026
**Scope:** read-only. No video was recorded, generated, exported, edited, moved,
renamed or deleted during this task.

## 1. Owner-supplied final video

No owner-supplied gameplay video exists inside the project tree, `~/Desktop`,
`~/Movies`, `~/Documents`, iCloud Drive or `~/Downloads`. Searches performed:

- `find` for `*.mov|*.mp4|*.m4v` across the whole project (excluding
  `Library/`) — only branding/ident clips and the D22 endings review.
- `find` for video files larger than 10 MB on Desktop, Movies and Documents —
  none.
- `mdfind 'kMDItemContentTypeTree == "public.movie" && duration 180–420 s'` —
  only an unrelated IEEE event video.
- Manual review of the Chrome/machine Downloads and iCloud folders — no game
  capture.

**Result:** there is no separate owner-created five-minute video on this
machine. Nothing could be located, so nothing was touched. If the owner holds it
on another device or drive, it was never in scope of any cleanup and no cleanup
path referenced video.

## 2. The two D25 gameplay captures found

These were recorded by the agent on 10 December, before the recording task was
closed. They are the only game captures on the machine and both are intact:

| File | Size (bytes) | Duration | Resolution | FPS | Audio | Created (UTC) | SHA-256 prefix |
|---|---:|---:|---|---:|---|---|---|
| `/private/var/folders/43/y5krjqg950s10t6ms9qph6rr0000gn/T/opencode/D25_CAPTURE_20261210_182512.mov` | 803,341,331 | 320.04 s | 2304×1440 | 42.39 | 48 kHz stereo | 2026-12-10 12:55:20 | `0a0da8863c853f01` |
| `/private/var/folders/43/y5krjqg950s10t6ms9qph6rr0000gn/T/opencode/D25_CAPTURE_20261210_185539.mov` | 1,040,595,143 | 335.03 s | 2304×1440 | 37.40 | 48 kHz stereo | 2026-12-10 13:25:46 | `470ce0bb461631bd` |

They are not duplicates (different duration and SHA-256). Neither is the
owner's video, and neither was uploaded to GitHub. Both remain untouched.

Preserved for reference: `/private/var/folders/43/y5krjqg950s10t6ms9qph6rr0000gn/T/opencode/D22_ENDINGS_REVIEW_960x540.mov`
(255,910,722 bytes, 2026-12-07, endings review).

## 3. Recording tools

`record_d25.sh`, `lsinput`, `screcrec`, `probe` and `extract_frames` remain on
disk. They were not executed for capture in this pass; `probe` was used
read-only to read the metadata in §2.

## 4. Deleted recording artefacts

The cleanup removed four abandoned recorder *validation* clips (2–6 MB each,
3.4/7.0/4.9/2.7 MB), listed with hashes in
`Documentation/04_Audit/D25_CLEANUP_MANIFEST.txt`:

- `cap_test.mov`, `sc_test.mov`, `sck_test.mov`, `sck_test2.mov`

They were seconds long, contained no gameplay, and were generated while testing
the recorder before it was abandoned. No gameplay capture was deleted.
