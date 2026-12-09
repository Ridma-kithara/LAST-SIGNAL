# Verification

All results below were produced on the final D24 macOS Intel build (2304×1440,
macOS Intel test host) unless stated otherwise. Every run exited 0.

| Suite | Result | What it asserts |
|---|---|---|
| `-verifyD24` | **41 / 41** | 13 cast prefabs with Animator, LODGroup, three skinned LODs, URP materials and four shape keys; Rowan's live rig; menu and campaign startup; save/Continue; Field Cutter |
| `-verifyStartup` | **14 / 14** | Three ident stages, skip path, no ident replay on menu return, menu options present |
| `-verifyD23` | **110 / 110** | 30-mission catalogue, M1–M30 chain, M7 stations, M8 Pell spawn, M30 → C11 resolution, D23 regression |
| Release checksums (distribution) | **436 / 436 OK** | `Builds/Release/D24_RELEASE_SHA256.txt` |
| Build-tree manifest (build time) | **942 / 942 at build** | `Builds/Release/D24_BUILD_TREE_SHA256_942.txt` — historical record; 506 debug entries were not carried into the release |
| D23 baseline checksums | **316 / 316 OK** | `Builds/Release/prior_release_checksums/D23_RELEASE_SHA256.txt` |
| D24 evidence manifest | **63 / 63 OK** | `Documentation/04_Audit/Evidence/D24/D24_EVIDENCE_MANIFEST.sha256` |

## Performance

Reference host, 2304×1440, island scene:

| Metric | Value |
|---|---|
| Average frame rate | 32.5 fps |
| Mean frame time | 30.74 ms |
| p95 / p99 | 38.63 ms / 41.05 ms |
| Longest frame | 44.02 ms |
| Script time | 10.02 ms |
| Frames sampled | 859 |

The performance report states plainly that this is below 60 fps on the 2019 Intel host.

## What verification does not prove

- It is assertion-based, not human acceptance testing of every mission branch.
- No full M1–M30 narrative playthrough was performed in D24.
- Windows and Apple Silicon builds were never launched.
- The 14 prefabs resolving is a coverage check, not evidence of AAA character quality.

Reproduce:

```bash
cd LAST_SIGNAL
shasum -a 256 -c Builds/Release/D24_RELEASE_SHA256.txt
APP="Builds/macOS/Intel/LAST SIGNAL.app/Contents/MacOS/LAST SIGNAL"
"$APP" -verifyD24 ; "$APP" -verifyStartup ; "$APP" -verifyD23
```

Full record: [`D24_VERIFICATION_AND_CHECKSUMS_REPORT_v1.0.md`](https://github.com/Ridma-kithara/LAST-SIGNAL/blob/main/Documentation/04_Audit/D24_VERIFICATION_AND_CHECKSUMS_REPORT_v1.0.md)
