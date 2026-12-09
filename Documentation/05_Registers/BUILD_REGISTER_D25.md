# Build Register — D25

| Target | Path | Bytes | Build result | Runtime tested |
|---|---|---|---|---|
| Windows x64 | `Builds/Windows/x64/LAST SIGNAL.exe` | 817,725,393 | SUCCESS, 0 errors | No (this host is Intel macOS) |
| macOS Intel x86_64 | `Builds/macOS/Intel/LAST SIGNAL.app` | 797,510,681 | SUCCESS, 1 audited warning | **Yes — 61/61 D25 checks, exit 0** |
| macOS Apple Silicon ARM64 | `Builds/macOS/AppleSilicon.noindex/LAST SIGNAL.app` | 1,769,996,597 | SUCCESS, 0 errors | No (no ARM host) |
| Windows ZIP | `Builds/Release/LAST_SIGNAL_D25_Windows_x64.zip` | 444,150,520 | Packaged | No |

Every build JSON keeps `runtime_tested_on_host: false`. Intel runtime proof is the
separate `Documentation/04_Audit/Evidence/D25/D25_RUNTIME_INTEL.json`.
Builds are unsigned and not notarised.
