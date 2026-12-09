# LAST SIGNAL — D25 build notes

**Built:** 2026-12-09 20:53 (host time)
**Engine:** Unity 6000.6.7f1, URP
**Configuration:** release (no development build)

## Outputs

| Platform | Path | Runtime tested on this host |
|---|---|---|
| macOS Intel x86_64 | `Builds/macOS/Intel/LAST SIGNAL.app` | yes — launched after build, see `D25_RUNTIME_INTEL.json` |
| macOS Apple Silicon ARM64 | `Builds/macOS/AppleSilicon.noindex/LAST SIGNAL.app` | no |
| Windows x64 | `Builds/Windows/x64/LAST SIGNAL.exe` | no |
| Windows package | `Builds/Release/LAST_SIGNAL_D25_Windows_x64.zip` | no |

Windows and Apple Silicon were built and manifest-verified but never launched: there is no Windows or Apple Silicon host in this environment. They are not claimed as runtime-tested.

## Verification commands shipped in the player

```
./"LAST SIGNAL.app/Contents/MacOS/LAST SIGNAL" -verifyD25
./"LAST SIGNAL.app/Contents/MacOS/LAST SIGNAL" -verifyD23
./"LAST SIGNAL.app/Contents/MacOS/LAST SIGNAL" -verifyD24
```

Signing: the macOS builds are unsigned and not notarised. No certificate or owner approval is available here.
