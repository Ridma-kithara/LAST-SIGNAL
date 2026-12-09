# TEST AND PERFORMANCE EVIDENCE SUMMARY

Source: `Documentation/04_Audit/PHASE_6_COMPLETION_REPORT.md`, `PHASE_6_VALIDATION_REPORT.txt`, `PHASE_6_MACOS_SMOKE_TEST.txt`, and earlier phase reports.

## Phase 6 gates (preserved, not re-run as a claim)

| Gate | Result |
|---|---|
| Validation | 154 / 154 passed |
| EditMode | 63 / 63 passed |
| PlayMode | 29 / 29 passed |
| Built-player smoke | 69 / 69 passed |

## Regression gates recorded in Phase 6

| Gate | Result |
|---|---|
| Phase 2 regression | 44 / 44 passed |
| Phase 3 regression | 91 / 91 passed |
| Phase 4 regression | 224 / 224 passed |
| Phase 5 regression | 148 / 148 passed |

## Performance (macOS x86_64 development player)

| Resolution | Preset | FPS |
|---|---|---:|
| 1080p | Low | 64.7 |
| 1080p | Medium | 58.7 |
| 1080p | High | 45.5 |
| 1080p | Ultra | 34.1 |
| 720p | Ultra | 34.4 |

Target: 1080p Medium 60 fps. Medium is 1.3 fps short. High and Ultra are well below. No Unity Profiler or GPU trace was captured, so the bottleneck is unknown.

## Builds

- Phase 4 Windows build: 680,568,495 bytes, never executed.
- Phase 6 macOS build: 735,435,865 bytes, executed for the 69/69 smoke test.
- macOS player architecture: x86_64 only; Unity warns Intel macOS support is deprecated.

## Memory

- Shutdown `MemoryLeaks` report: approximately 831,160 bytes.
- No per-scene budget, 10-minute soak or leak trend.

## Unavailable evidence

- Windows / RTX 5050 execution and performance.
- True 4K capture and performance.
- Physical controller test.
- Unity Profiler / GPU frame capture.
- Localisation or screen-reader test.
