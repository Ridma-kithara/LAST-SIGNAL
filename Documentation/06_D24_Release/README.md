# D24 release folder — documentation set

This folder holds the D24 documentation that supports the three deliverables in
`LAST_SIGNAL/Project Reports/`. It is inside the project so the whole release lives in
one directory; nothing here is a second copy of the game project.

## Deliverables (in `Project Reports/`)

| File | What it is |
|---|---|
| `LAST_SIGNAL_COMPLETE_PROJECT_REPORT.docx` | 111-page editable Word report (39 figures, 64 tables, live table of contents) |
| `LAST_SIGNAL_COMPLETE_PROJECT_REPORT.pdf` | PDF export of the same report, produced from the final `.docx` |
| `LAST_SIGNAL_COMPLETE_PROJECT_PRESENTATION.pptx` | 33-slide editable deck (16:9, dark cinematic) |

`Project Reports/` contains exactly those three files and no subfolders.

## Supporting material (in this folder)

| Path | Contents |
|---|---|
| `media/` | 77 curated images used by the report and the deck, plus the derived crops documented in the media index |
| `source/` | The Python builders (`build_report.py`, `build_presentation.py`), the canon extract and its extractor — the documents are regenerable |
| `D24_DOCUMENT_QA_REPORT.md` | Document QA: method, 13 defects found by inspection, resolutions, known limits |
| `D24_REPORT_EVIDENCE_INDEX.md` | Maps every numbered report figure (1–39) to its evidence file |
| `D24_PRESENTATION_MEDIA_INDEX.md` | Maps every slide (1–33) to its imagery and its provenance, and lists derived crops |
| `D24_SINHALA_SUMMARY.md` | Sinhala summary of the release |
| `qa_presentation_preview.pdf` | The deck as exported for the visual QA pass (33 slides) |

## Where the rest of the release lives

| Deliverable | Path |
|---|---|
| Windows x64 player | `LAST_SIGNAL/Builds/Windows/x64/` |
| Windows x64 package | `LAST_SIGNAL/Builds/Release/LAST_SIGNAL_D24_Windows_x64.zip` |
| macOS Intel player | `LAST_SIGNAL/Builds/macOS/Intel/LAST SIGNAL.app` |
| macOS Apple Silicon player | `LAST_SIGNAL/Builds/macOS/AppleSilicon.noindex/LAST SIGNAL.app` (reached through the `AppleSilicon` symlink) |
| Checksums, build notes, prior-release manifests | `LAST_SIGNAL/Builds/Release/` |
| Audit reports (13 D24 reports) and evidence | `LAST_SIGNAL/Documentation/04_Audit/` |
| Archived obsolete bundles (not deleted) | `LAST_SIGNAL/Builds/Archive.noindex/` |

## Consolidation note

D24 was first staged outside the project. On 9 December 2026 the release was
consolidated here and the staging root was removed after verifying every artefact by
hash. See `Builds/Release/BUILD_NOTES_D24.md` and §D of
`Documentation/04_Audit/D24_VERIFICATION_AND_CHECKSUMS_REPORT_v1.0.md`.

Only `LAST_SIGNAL/Builds/macOS/Intel/LAST SIGNAL.app` is indexed by Spotlight; the
Apple Silicon build and the archive are excluded. See
`Documentation/04_Audit/D24_SPOTLIGHT_AND_DISTRIBUTION_REPORT_v1.0.md`.
