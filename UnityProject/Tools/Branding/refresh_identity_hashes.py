#!/usr/bin/env python3
"""Recompute SHA-256 hashes in each identity manifest.

Render steps (compose_branding.py, reveal export) rewrite files after the
identity generators run. This script refreshes the per-identity hash tables so
the manifests always describe the bytes actually shipped.
"""
import hashlib
import json
import os

ROOT = os.path.abspath(os.path.join(os.path.dirname(__file__), "..", "..", ".."))
LOGOS = os.path.join(ROOT, "Logos")
IDENTITIES = ("Studio_RK_Vantage", "Team_Nexus_Forge", "Game_LastSignal")


def sha256(path):
    digest = hashlib.sha256()
    with open(path, "rb") as handle:
        for chunk in iter(lambda: handle.read(1 << 20), b""):
            digest.update(chunk)
    return digest.hexdigest()


def files(folder):
    found = []
    for base, _, names in os.walk(folder):
        for name in sorted(names):
            if name.startswith(".") or name.endswith(".blend1"):
                continue
            found.append(os.path.join(base, name))
    return sorted(found)


def rel(path):
    return os.path.relpath(path, ROOT).replace(os.sep, "/")


def main():
    for identity in IDENTITIES:
        folder = os.path.join(LOGOS, identity)
        manifest_path = os.path.join(folder, "identity_manifest.json")
        with open(manifest_path, "r", encoding="utf-8") as handle:
            manifest = json.load(handle)
        hashes = {}
        for path in files(folder):
            if os.path.abspath(path) == os.path.abspath(manifest_path):
                continue
            hashes[rel(path)] = sha256(path)
        manifest["sha256"] = hashes
        with open(manifest_path, "w", encoding="utf-8") as handle:
            json.dump(manifest, handle, indent=2)
            handle.write("\n")
        print("[IDENTITY-HASH] {0}: {1} files".format(identity, len(hashes)))


if __name__ == "__main__":
    main()
