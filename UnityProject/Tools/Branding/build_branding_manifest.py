#!/usr/bin/env python3
"""Rebuild Logos/branding_manifest.json with SHA-256 hashes.

Run after regenerating any identity asset. Excludes hidden files and Blender
backup files so the manifest only lists deliverables.
"""
import datetime
import hashlib
import json
import os

ROOT = os.path.abspath(os.path.join(os.path.dirname(__file__), "..", "..", ".."))
LOGOS = os.path.join(ROOT, "Logos")


def sha256(path):
    digest = hashlib.sha256()
    with open(path, "rb") as handle:
        for chunk in iter(lambda: handle.read(1 << 20), b""):
            digest.update(chunk)
    return digest.hexdigest()


def rel(path):
    return os.path.relpath(path, ROOT).replace(os.sep, "/")


def files(folder):
    found = []
    for base, _, names in os.walk(folder):
        for name in sorted(names):
            if name.startswith(".") or name.endswith(".blend1"):
                continue
            found.append(os.path.join(base, name))
    return sorted(found)


def main():
    manifest = {
        "project": "LAST SIGNAL",
        "phase": "Phase 4 final quality upgrade - original identity system",
        "generatedUtc": datetime.datetime.now(datetime.timezone.utc)
            .strftime("%Y-%m-%dT%H:%M:%SZ"),
        "note": (
            "Three distinct original identities: RK VANTAGE GAMES (studio), "
            "NEXUS FORGE (competition team), LAST SIGNAL (game). No owner-supplied "
            "official mark is included or imitated. The official GAMORA Fab assets "
            "remain PAID_NOT_ACQUIRED."),
        "identities": {
            "studio": {
                "name": "RK VANTAGE GAMES",
                "folder": "Logos/Studio_RK_Vantage",
                "status": "ORIGINAL_COMPLETE",
                "officialOwnerMark": False,
                "manifest": "Logos/Studio_RK_Vantage/identity_manifest.json",
                "palette": {"dark": ["#C8A24A", "#F2EDE2"],
                            "light": ["#A67C1E", "#0B1A24"]},
            },
            "team": {
                "name": "NEXUS FORGE",
                "folder": "Logos/Team_Nexus_Forge",
                "status": "ORIGINAL_COMPLETE",
                "officialOwnerMark": False,
                "manifest": "Logos/Team_Nexus_Forge/identity_manifest.json",
                "palette": {"dark": ["#FF6B2C", "#59C7D8"],
                            "light": ["#D9501B", "#137D92"]},
            },
            "game": {
                "name": "LAST SIGNAL",
                "folder": "Logos/Game_LastSignal",
                "status": "ORIGINAL_COMPLETE",
                "officialOwnerMark": False,
            },
        },
        "gameBranding": {
            "source": [
                "Logos/Game_LastSignal/Source/LAST_SIGNAL_Branding.blend",
                "Logos/Game_LastSignal/Source/LAST_SIGNAL_Logo_dark.svg",
                "Logos/Game_LastSignal/Source/LAST_SIGNAL_Logo_light.svg",
                "Logos/Game_LastSignal/Source/LAST_SIGNAL_Mark_dark.svg",
                "Logos/Game_LastSignal/Source/LAST_SIGNAL_Mark_light.svg",
            ],
            "logo": [
                "Logos/Game_LastSignal/Exports/LAST_SIGNAL_Logo_Transparent.png",
                "Logos/Game_LastSignal/Exports/LAST_SIGNAL_Logo_Presentation.png",
                "Logos/Game_LastSignal/Exports/LAST_SIGNAL_Logo_dark_Transparent.png",
                "Logos/Game_LastSignal/Exports/LAST_SIGNAL_Logo_light_Transparent.png",
            ],
            "icon": [
                "Logos/Game_LastSignal/Application_Icon/LAST_SIGNAL.ico",
                "Logos/Game_LastSignal/Application_Icon/LAST_SIGNAL.icns",
            ],
            "animation": [
                "Logos/Game_LastSignal/Animations/LAST_SIGNAL_LogoReveal.blend",
                "Logos/Game_LastSignal/Animations/LAST_SIGNAL_LogoReveal.mp4",
                "Logos/Game_LastSignal/Animations/LAST_SIGNAL_LogoReveal_Poster.png",
                "Logos/Game_LastSignal/Animations/LAST_SIGNAL_LogoReveal/",
            ],
            "manifest": "Logos/Game_LastSignal/identity_manifest.json",
        },
        "typography": {
            "family": "LAST SIGNAL Display",
            "style": "Bold",
            "font": "Logos/Fonts/LastSignalDisplay-Bold.ttf",
            "source": "UnityProject/Tools/Branding/custom_type.py",
            "licence": "Logos/Fonts/LAST_SIGNAL_Display_LICENSE.txt",
            "ownership": "PROJECT_OWNED_ORIGINAL",
            "systemFontsUsed": False,
        },
        "unityConfigurator":
            "UnityProject/Assets/Editor/BrandingPlayerSettings.cs",
        "cinematic": {
            "status": "PIPELINE_AND_TEASER",
            "storyboard":
                "Documentation/03_Production/Cinematic/PHASE4_FOLLOWUP_STORYBOARD.md",
            "teaser":
                "Documentation/03_Production/Cinematic/Exports/"
                "LAST_SIGNAL_Prologue_Teaser_1080p.mp4",
            "finalVoicedCinematic": "SCHEDULED",
        },
        "sha256": {},
    }

    for folder in ("Studio_RK_Vantage", "Team_Nexus_Forge", "Game_LastSignal"):
        for path in files(os.path.join(LOGOS, folder)):
            manifest["sha256"][rel(path)] = sha256(path)
    for path in files(os.path.join(LOGOS, "Fonts")):
        manifest["sha256"][rel(path)] = sha256(path)

    out = os.path.join(LOGOS, "branding_manifest.json")
    with open(out, "w", encoding="utf-8") as handle:
        json.dump(manifest, handle, indent=2)
        handle.write("\n")
    print("wrote", out, "with", len(manifest["sha256"]), "hashes")


if __name__ == "__main__":
    main()
