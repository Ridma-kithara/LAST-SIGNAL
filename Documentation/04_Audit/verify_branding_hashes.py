#!/usr/bin/env python3
"""Recompute every SHA-256 in the LAST SIGNAL branding manifest.

Writes a machine-readable verification record next to the Phase 4 reports.
The script never rewrites a hash; it only reports mismatches.
"""
from __future__ import annotations

import hashlib
import json
from datetime import datetime, timezone
from pathlib import Path

ROOT = Path(__file__).resolve().parents[2]
MANIFEST = ROOT / "Logos" / "branding_manifest.json"
OUTPUT = Path(__file__).resolve().parent / "PHASE_4_FINAL_BRANDING_HASH_VERIFICATION.json"


def sha256(path: Path) -> str:
    digest = hashlib.sha256()
    with path.open("rb") as handle:
        for chunk in iter(lambda: handle.read(1 << 20), b""):
            digest.update(chunk)
    return digest.hexdigest()


def main() -> int:
    manifest = json.loads(MANIFEST.read_text())
    entries = manifest["sha256"]
    checked = []
    missing = []
    mismatched = []
    for rel, expected in sorted(entries.items()):
        path = ROOT / rel
        if not path.is_file():
            missing.append(rel)
            continue
        actual = sha256(path)
        checked.append(rel)
        if actual != expected:
            mismatched.append({"file": rel, "expected": expected, "actual": actual})

    identity_manifests = {}
    for name, folder in (
        ("studio", "Logos/Studio_RK_Vantage"),
        ("team", "Logos/Team_Nexus_Forge"),
        ("game", "Logos/Game_LastSignal"),
    ):
        path = ROOT / folder / "identity_manifest.json"
        data = json.loads(path.read_text())
        identity_manifests[name] = {
            "path": str(path.relative_to(ROOT)),
            "entries": len(data.get("sha256", {})),
            "identity": data.get("identity") or data.get("name"),
        }

    report = {
        "generatedUtc": datetime.now(timezone.utc).strftime("%Y-%m-%dT%H:%M:%SZ"),
        "manifest": str(MANIFEST.relative_to(ROOT)),
        "hashAlgorithm": "SHA-256",
        "records": len(entries),
        "verified": len(checked),
        "missing": missing,
        "mismatched": mismatched,
        "identityManifests": identity_manifests,
        "typography": manifest.get("typography", {}),
        "result": "PASS" if not missing and not mismatched else "FAIL",
    }
    OUTPUT.write_text(json.dumps(report, indent=2) + "\n")
    print(json.dumps({k: report[k] for k in
                      ("result", "records", "verified", "missing", "mismatched")},
                     indent=2))
    return 0 if report["result"] == "PASS" else 1


if __name__ == "__main__":
    raise SystemExit(main())
