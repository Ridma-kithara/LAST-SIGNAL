#!/usr/bin/env python3
"""Verify the Poly Haven CC0 provenance record against the files on disk."""
from __future__ import annotations

import hashlib
import json
from datetime import datetime, timezone
from pathlib import Path

ROOT = Path(__file__).resolve().parents[2]
SOURCES = ROOT / "Assets_External" / "PolyHaven" / "LICENCE_AND_SOURCES.json"
REGISTER = ROOT / "Assets_Custom" / "Exports" / "PHASE4_EXTERNAL_ASSET_REGISTER.json"
OUTPUT = Path(__file__).resolve().parent / "PHASE_4_FINAL_EXTERNAL_ASSET_VERIFICATION.json"


def sha256(path: Path) -> str:
    digest = hashlib.sha256()
    with path.open("rb") as handle:
        for chunk in iter(lambda: handle.read(1 << 20), b""):
            digest.update(chunk)
    return digest.hexdigest()


def main() -> int:
    sources = json.loads(SOURCES.read_text())
    register = json.loads(REGISTER.read_text())
    entries = sources["downloaded"]
    missing = []
    bad = []
    checked = 0
    for entry in entries:
        path = ROOT / entry["unityFile"]
        if not path.is_file():
            missing.append(entry["unityFile"])
            continue
        actual = sha256(path)
        checked += 1
        if actual != entry["sha256"]:
            bad.append({"file": entry["unityFile"], "expected": entry["sha256"],
                        "actual": actual})
    models = []
    for entry in register["assets"]:
        for key in ("fbx", "lod1_fbx", "lod2_fbx", "blend"):
            rel = entry.get(key)
            if not rel:
                continue
            path = ROOT / rel
            models.append({"asset": entry["name"], "kind": key, "file": rel,
                           "exists": path.is_file()})
    report = {
        "generatedUtc": datetime.now(timezone.utc).strftime("%Y-%m-%dT%H:%M:%SZ"),
        "licence": sources.get("licence"),
        "licenceUrl": sources.get("licenceUrl"),
        "textureRecords": len(entries),
        "texturesVerified": checked,
        "missing": missing,
        "mismatched": bad,
        "externalModels": models,
        "modelsPresent": sum(1 for m in models if m["exists"]),
        "modelsMissing": [m for m in models if not m["exists"]],
        "result": "PASS" if not missing and not bad and all(m["exists"] for m in models)
                  else "FAIL",
    }
    OUTPUT.write_text(json.dumps(report, indent=2) + "\n")
    print(json.dumps({k: report[k] for k in
                      ("result", "licence", "textureRecords", "texturesVerified",
                       "modelsPresent", "missing", "mismatched", "modelsMissing")},
                     indent=2))
    return 0 if report["result"] == "PASS" else 1


if __name__ == "__main__":
    raise SystemExit(main())
