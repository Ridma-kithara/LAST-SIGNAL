# D25 video preservation record

**Date:** 11 December 2026
**Scope:** read-only until an explicit owner approval. No video was recorded,
generated, exported, edited, moved or renamed. The only deletion is the
owner-approved removal of the two agent test captures in §2.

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

## 2. The two D25 gameplay captures — deleted on owner approval

Both captures were recorded by the agent on 10 December, before the recording
task was closed. On **11 December 2026 the owner explicitly authorised deletion
of these two files and nothing else**. Identity was re-verified immediately
before deletion and matched the audit record byte-for-byte:

| File | Bytes | Duration | Resolution | SHA-256 |
|---|---:|---:|---|---|
| `D25_CAPTURE_20261210_182512.mov` | 803,341,331 | 320.04 s | 2304×1440 | `0a0da8863c853f01…c59e1e57` |
| `D25_CAPTURE_20261210_185539.mov` | 1,040,595,143 | 335.03 s | 2304×1440 | `470ce0bb461631bd…3e9e524a` |

Location before deletion:
`/private/var/folders/43/y5krjqg950s10t6ms9qph6rr0000gn/T/opencode/`

**Deleted permanently, no backup made:**

```
total deleted: 1,843,936,474 bytes = 1.717 GiB = 1.843 GB
free space gain measured: 1,816,800 KB
```

Post-deletion verification: both paths are absent and the directory now contains
only `D22_ENDINGS_REVIEW_960x540.mov` (255,910,722 bytes, preserved).

## 3. Recording tools

`record_d25.sh`, `lsinput`, `screcrec`, `probe` and `extract_frames` remain on
disk. They were not executed for capture in this pass; `probe` was used
read-only to read the metadata in §2.

## 4. Recording artefacts deleted earlier in cleanup

The storage cleanup removed four abandoned recorder *validation* clips (2–6 MB
each), listed with hashes in `Documentation/04_Audit/D25_CLEANUP_MANIFEST.txt`:
`cap_test.mov`, `sc_test.mov`, `sck_test.mov`, `sck_test2.mov`.

## 5. Scope guarantee

- The owner's separately created personal final gameplay video was **not**
  present on this machine and was **not** touched.
- No unrelated video was deleted: the D22 endings review and all project
  branding/ident clips and cinematic exports remain.
- No copy or backup of the two deleted captures was created anywhere.
