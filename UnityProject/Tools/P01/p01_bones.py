#!/usr/bin/env python3
"""P01 Rowan skeleton: a 180-bone humanoid hierarchy.

Core (14) + limbs and hands (60) + face (32) + hair (16) + cloth (20) +
gear (12) + hit volumes (6) + helper/retarget bones (20) = 180.

Bone names used by CharacterRigController are preserved: Root, Hips, HandL,
HandR, MiddleL1, MiddleR1. All other names are stable, Unity-friendly
labels that the P01 importer maps explicitly into a Humanoid avatar.
"""

from __future__ import annotations

from math import tau


def _b(name, head, tail, parent=None):
    return {"name": name, "head": head, "tail": tail, "parent": parent}


def humanoid_bones():
    bones = [
        _b("Root", (0, 0, 0.00), (0, 0, 0.10)),
        _b("Hips", (0, 0, 0.93), (0, 0, 1.02), "Root"),
        _b("Spine", (0, 0, 1.02), (0, 0, 1.12), "Hips"),
        _b("Spine1", (0, 0, 1.12), (0, 0, 1.22), "Spine"),
        _b("Chest", (0, 0, 1.22), (0, 0, 1.31), "Spine1"),
        _b("UpperChest", (0, 0, 1.31), (0, 0, 1.40), "Chest"),
        _b("Neck", (0, 0, 1.40), (0, 0, 1.47), "UpperChest"),
        _b("Neck1", (0, 0, 1.47), (0, 0, 1.50), "Neck"),
        _b("Head", (0, 0, 1.50), (0, 0, 1.70), "Neck1"),
        _b("Jaw", (0, -0.015, 1.555), (0, -0.085, 1.525), "Head"),
        _b("EyeL", (0.032, -0.072, 1.605), (0.032, -0.092, 1.605), "Head"),
        _b("EyeR", (-0.032, -0.072, 1.605), (-0.032, -0.092, 1.605), "Head"),
        _b("Tongue1", (0, -0.085, 1.535), (0, -0.100, 1.537), "Jaw"),
        _b("Tongue2", (0, -0.100, 1.537), (0, -0.112, 1.537), "Tongue1"),
    ]

    for side, sx in (("L", 1), ("R", -1)):
        # --- arm and hand -------------------------------------------------
        bones += [
            _b(f"Scapula{side}", (sx * 0.03, 0.02, 1.38),
               (sx * 0.13, 0.01, 1.40), "UpperChest"),
            _b(f"Clavicle{side}", (sx * 0.025, 0.0, 1.395),
               (sx * 0.155, 0.0, 1.400), "UpperChest"),
            _b(f"UpperArm{side}", (sx * 0.165, 0.0, 1.400),
               (sx * 0.195, 0.005, 1.150), f"Clavicle{side}"),
            _b(f"UpperArmTwist{side}", (sx * 0.172, 0.0, 1.370),
               (sx * 0.188, 0.003, 1.220), f"UpperArm{side}"),
            _b(f"Deltoid{side}", (sx * 0.140, 0.0, 1.405),
               (sx * 0.190, 0.0, 1.330), f"UpperArm{side}"),
            _b(f"LowerArm{side}", (sx * 0.195, 0.005, 1.150),
               (sx * 0.215, 0.0, 0.900), f"UpperArm{side}"),
            _b(f"LowerArmTwist{side}", (sx * 0.198, 0.003, 1.120),
               (sx * 0.210, 0.0, 0.980), f"LowerArm{side}"),
            _b(f"Hand{side}", (sx * 0.215, 0.0, 0.900),
               (sx * 0.215, 0.0, 0.805), f"LowerArm{side}"),
            _b(f"Palm{side}", (sx * 0.215, 0.0, 0.895),
               (sx * 0.215, 0.0, 0.820), f"Hand{side}"),
        ]
        fingers = (
            ("Thumb", -0.032, 0.052,
             [(sx * 0.198, -0.032, 0.865), (sx * 0.192, -0.050, 0.848),
              (sx * 0.187, -0.064, 0.833), (sx * 0.184, -0.074, 0.820)]),
            ("Index", 0.028, 0.072,
             [(sx * 0.213, 0.028, 0.805), (sx * 0.213, 0.030, 0.781),
              (sx * 0.213, 0.032, 0.758), (sx * 0.213, 0.033, 0.733)]),
            ("Middle", 0.009, 0.080,
             [(sx * 0.215, 0.009, 0.805), (sx * 0.215, 0.010, 0.778),
              (sx * 0.215, 0.011, 0.752), (sx * 0.215, 0.012, 0.725)]),
            ("Ring", -0.010, 0.073,
             [(sx * 0.215, -0.010, 0.805), (sx * 0.215, -0.010, 0.781),
              (sx * 0.215, -0.009, 0.757), (sx * 0.215, -0.008, 0.732)]),
            ("Pinky", -0.029, 0.060,
             [(sx * 0.213, -0.029, 0.805), (sx * 0.213, -0.029, 0.785),
              (sx * 0.213, -0.028, 0.765), (sx * 0.213, -0.027, 0.745)]),
        )
        for finger, _, _, pts in fingers:
            parent = f"Hand{side}"
            for i in range(3):
                name = f"{finger}{side}{i + 1}"
                bones.append(_b(name, pts[i], pts[i + 1], parent))
                parent = name
        # --- leg ----------------------------------------------------------
        bones += [
            _b(f"UpperLeg{side}", (sx * 0.090, 0.0, 0.930),
               (sx * 0.090, 0.005, 0.500), "Hips"),
            _b(f"UpperLegTwist{side}", (sx * 0.092, 0.0, 0.900),
               (sx * 0.092, 0.003, 0.700), f"UpperLeg{side}"),
            _b(f"LowerLeg{side}", (sx * 0.090, 0.005, 0.500),
               (sx * 0.090, 0.005, 0.100), f"UpperLeg{side}"),
            _b(f"LowerLegTwist{side}", (sx * 0.090, 0.005, 0.470),
               (sx * 0.090, 0.005, 0.240), f"LowerLeg{side}"),
            _b(f"Foot{side}", (sx * 0.090, 0.005, 0.100),
               (sx * 0.090, -0.110, 0.035), f"LowerLeg{side}"),
            _b(f"Toe{side}", (sx * 0.090, -0.110, 0.035),
               (sx * 0.090, -0.175, 0.030), f"Foot{side}"),
        ]

    # --- face -------------------------------------------------------------
    face = [
        _b("BrowInnerL", (0.018, -0.088, 1.635), (0.018, -0.096, 1.645), "Head"),
        _b("BrowInnerR", (-0.018, -0.088, 1.635), (-0.018, -0.096, 1.645), "Head"),
        _b("BrowOuterL", (0.055, -0.074, 1.635), (0.060, -0.080, 1.640), "Head"),
        _b("BrowOuterR", (-0.055, -0.074, 1.635), (-0.060, -0.080, 1.640), "Head"),
        _b("CheekL", (0.055, -0.075, 1.570), (0.062, -0.090, 1.560), "Head"),
        _b("CheekR", (-0.055, -0.075, 1.570), (-0.062, -0.090, 1.560), "Head"),
        _b("NoseBridge", (0, -0.095, 1.605), (0, -0.105, 1.580), "Head"),
        _b("NoseTip", (0, -0.105, 1.575), (0, -0.117, 1.568), "Head"),
        _b("LipUpperL", (0.015, -0.098, 1.545), (0.020, -0.101, 1.545), "Head"),
        _b("LipUpperR", (-0.015, -0.098, 1.545), (-0.020, -0.101, 1.545), "Head"),
        _b("LipLowerL", (0.015, -0.097, 1.535), (0.020, -0.100, 1.533), "Jaw"),
        _b("LipLowerR", (-0.015, -0.097, 1.535), (-0.020, -0.100, 1.533), "Jaw"),
        _b("LipCornerL", (0.035, -0.090, 1.535), (0.041, -0.096, 1.535), "Head"),
        _b("LipCornerR", (-0.035, -0.090, 1.535), (-0.041, -0.096, 1.535), "Head"),
        _b("EyelidUpperL", (0.032, -0.088, 1.614), (0.032, -0.093, 1.605), "Head"),
        _b("EyelidUpperR", (-0.032, -0.088, 1.614), (-0.032, -0.093, 1.605), "Head"),
        _b("EyelidLowerL", (0.032, -0.088, 1.592), (0.032, -0.093, 1.598), "Head"),
        _b("EyelidLowerR", (-0.032, -0.088, 1.592), (-0.032, -0.093, 1.598), "Head"),
        _b("EarL", (0.080, 0.000, 1.590), (0.092, 0.000, 1.590), "Head"),
        _b("EarR", (-0.080, 0.000, 1.590), (-0.092, 0.000, 1.590), "Head"),
        _b("Chin", (0, -0.095, 1.500), (0, -0.102, 1.490), "Jaw"),
        _b("Forehead", (0, -0.085, 1.660), (0, -0.092, 1.680), "Head"),
        _b("TempleL", (0.070, -0.040, 1.630), (0.076, -0.046, 1.640), "Head"),
        _b("TempleR", (-0.070, -0.040, 1.630), (-0.076, -0.046, 1.640), "Head"),
        _b("MasseterL", (0.060, -0.030, 1.540), (0.066, -0.042, 1.530), "Jaw"),
        _b("MasseterR", (-0.060, -0.030, 1.540), (-0.066, -0.042, 1.530), "Jaw"),
        _b("NasolabialL", (0.030, -0.095, 1.560), (0.036, -0.101, 1.550), "Head"),
        _b("NasolabialR", (-0.030, -0.095, 1.560), (-0.036, -0.101, 1.550), "Head"),
        _b("EyeSocketL", (0.045, -0.070, 1.600), (0.052, -0.082, 1.600), "Head"),
        _b("EyeSocketR", (-0.045, -0.070, 1.600), (-0.052, -0.082, 1.600), "Head"),
        _b("Tongue3", (0, -0.112, 1.537), (0, -0.122, 1.537), "Tongue2"),
        _b("JawEnd", (0, -0.090, 1.520), (0, -0.100, 1.510), "Jaw"),
    ]
    bones += face

    # --- hair -------------------------------------------------------------
    hair = [
        _b("HairRoot", (0, 0.010, 1.680), (0, 0.030, 1.700), "Head"),
        _b("HairBack1", (0, 0.060, 1.680), (0, 0.090, 1.640), "HairRoot"),
        _b("HairBack2", (0, 0.090, 1.640), (0, 0.105, 1.580), "HairBack1"),
        _b("HairBack3", (0, 0.105, 1.580), (0, 0.100, 1.510), "HairBack2"),
        _b("HairTop1", (0, -0.010, 1.720), (0, 0.010, 1.700), "HairRoot"),
        _b("HairTop2", (0, 0.010, 1.700), (0, 0.040, 1.680), "HairTop1"),
        _b("HairSideL1", (0.070, 0.000, 1.660), (0.078, 0.010, 1.620), "HairRoot"),
        _b("HairSideL2", (0.078, 0.010, 1.620), (0.080, 0.020, 1.570), "HairSideL1"),
        _b("HairSideL3", (0.080, 0.020, 1.570), (0.076, 0.030, 1.520), "HairSideL2"),
        _b("HairSideR1", (-0.070, 0.000, 1.660), (-0.078, 0.010, 1.620), "HairRoot"),
        _b("HairSideR2", (-0.078, 0.010, 1.620), (-0.080, 0.020, 1.570), "HairSideR1"),
        _b("HairSideR3", (-0.080, 0.020, 1.570), (-0.076, 0.030, 1.520), "HairSideR2"),
        _b("HairBun", (0, 0.105, 1.600), (0, 0.130, 1.580), "HairBack2"),
        _b("HairFringe", (0, -0.070, 1.670), (0, -0.090, 1.630), "HairRoot"),
        _b("Ponytail1", (0, 0.120, 1.590), (0, 0.150, 1.510), "HairBun"),
        _b("Ponytail2", (0, 0.150, 1.510), (0, 0.160, 1.430), "Ponytail1"),
    ]
    bones += hair

    # --- cloth ------------------------------------------------------------
    cloth = [
        _b("Collar1", (0, 0, 1.440), (0, 0, 1.470), "UpperChest"),
        _b("Collar2", (0, 0, 1.470), (0, 0, 1.490), "Collar1"),
        _b("CoatFront1", (0, -0.100, 1.380), (0, -0.110, 1.300), "UpperChest"),
        _b("CoatFront2", (0, -0.110, 1.300), (0, -0.110, 1.220), "CoatFront1"),
        _b("CoatFront3", (0, -0.110, 1.220), (0, -0.105, 1.140), "CoatFront2"),
        _b("CoatFront4", (0, -0.105, 1.140), (0, -0.100, 1.060), "CoatFront3"),
        _b("CoatBack1", (0, 0.100, 1.380), (0, 0.110, 1.300), "UpperChest"),
        _b("CoatBack2", (0, 0.110, 1.300), (0, 0.110, 1.220), "CoatBack1"),
        _b("CoatBack3", (0, 0.110, 1.220), (0, 0.105, 1.140), "CoatBack2"),
        _b("CoatBack4", (0, 0.105, 1.140), (0, 0.100, 1.060), "CoatBack3"),
    ]
    for side, sx in (("L", 1), ("R", -1)):
        cloth += [
            _b(f"Sleeve{side}1", (sx * 0.170, 0, 1.390),
               (sx * 0.190, 0, 1.250), f"UpperArm{side}"),
            _b(f"Sleeve{side}2", (sx * 0.190, 0, 1.250),
               (sx * 0.215, 0, 0.930), f"Sleeve{side}1"),
            _b(f"Trouser{side}1", (sx * 0.090, 0, 0.920),
               (sx * 0.090, 0, 0.700), f"UpperLeg{side}"),
            _b(f"Trouser{side}2", (sx * 0.090, 0, 0.700),
               (sx * 0.090, 0, 0.450), f"Trouser{side}1"),
        ]
    cloth += [
        _b("Belt1", (0, 0, 1.000), (0, 0, 1.030), "Hips"),
        _b("Belt2", (0, 0, 1.030), (0, 0, 1.060), "Belt1"),
    ]
    bones += cloth

    # --- gear -------------------------------------------------------------
    gear = [
        _b("PackRoot", (0, 0.160, 1.250), (0, 0.200, 1.300), "Chest"),
        _b("PackTop", (0, 0.180, 1.380), (0, 0.200, 1.420), "PackRoot"),
        _b("PackBottom", (0, 0.170, 1.080), (0, 0.190, 1.120), "PackRoot"),
        _b("PackPocketL", (0.110, 0.200, 1.180), (0.110, 0.220, 1.220), "PackRoot"),
        _b("PackPocketR", (-0.110, 0.200, 1.180), (-0.110, 0.220, 1.220), "PackRoot"),
        _b("PackLid", (0, 0.180, 1.420), (0, 0.190, 1.360), "PackTop"),
        _b("StrapL1", (0.100, 0.020, 1.420), (0.090, -0.080, 1.300), "UpperChest"),
        _b("StrapL2", (0.090, -0.080, 1.300), (0.070, -0.100, 1.140), "StrapL1"),
        _b("StrapR1", (-0.100, 0.020, 1.420), (-0.090, -0.080, 1.300), "UpperChest"),
        _b("StrapR2", (-0.090, -0.080, 1.300), (-0.070, -0.100, 1.140), "StrapR1"),
        _b("Watch", (0.215, 0, 0.915), (0.215, 0, 0.895), "LowerArmL"),
        _b("Brace", (0.090, 0, 0.520), (0.090, 0, 0.480), "LowerLegL"),
    ]
    bones += gear

    # --- six hit volumes --------------------------------------------------
    bones += [
        _b("HitHead", (0, 0, 1.600), (0, 0, 1.680), "Head"),
        _b("HitTorso", (0, 0, 1.250), (0, 0, 1.380), "Chest"),
        _b("HitPelvis", (0, 0, 0.940), (0, 0, 1.020), "Hips"),
        _b("HitArmL", (0.195, 0, 1.200), (0.215, 0, 0.980), "UpperArmL"),
        _b("HitArmR", (-0.195, 0, 1.200), (-0.215, 0, 0.980), "UpperArmR"),
        _b("HitLegs", (0, 0, 0.500), (0, 0, 0.700), "Hips"),
    ]

    # --- helper / retarget bones -----------------------------------------
    bones += [
        _b("RootIK", (0, 0, 0.000), (0, 0, 0.050), "Root"),
        _b("HandIKL", (0.250, 0, 0.900), (0.250, -0.050, 0.900), "HandL"),
        _b("HandIKR", (-0.250, 0, 0.900), (-0.250, -0.050, 0.900), "HandR"),
        _b("FootIKL", (0.090, 0, 0.100), (0.090, -0.050, 0.030), "FootL"),
        _b("FootIKR", (-0.090, 0, 0.100), (-0.090, -0.050, 0.030), "FootR"),
        _b("ElbowL", (0.230, 0, 1.150), (0.230, 0.050, 1.150), "LowerArmL"),
        _b("ElbowR", (-0.230, 0, 1.150), (-0.230, 0.050, 1.150), "LowerArmR"),
        _b("KneeL", (0.090, -0.060, 0.500), (0.090, 0.000, 0.500), "LowerLegL"),
        _b("KneeR", (-0.090, -0.060, 0.500), (-0.090, 0.000, 0.500), "LowerLegR"),
        _b("WristL", (0.230, 0, 0.900), (0.230, 0.040, 0.900), "HandL"),
        _b("WristR", (-0.230, 0, 0.900), (-0.230, 0.040, 0.900), "HandR"),
        _b("AnkleL", (0.090, -0.060, 0.100), (0.090, 0.000, 0.100), "FootL"),
        _b("AnkleR", (-0.090, -0.060, 0.100), (-0.090, 0.000, 0.100), "FootR"),
        _b("HandTwistL", (0.215, 0.020, 0.860), (0.215, 0.020, 0.820), "HandL"),
        _b("HandTwistR", (-0.215, 0.020, 0.860), (-0.215, 0.020, 0.820), "HandR"),
        _b("HeadIK", (0, -0.050, 1.650), (0, -0.100, 1.650), "Head"),
        _b("ChestIK", (0, -0.120, 1.300), (0, -0.180, 1.300), "Chest"),
        _b("PelvisIK", (0, -0.120, 1.000), (0, -0.180, 1.000), "Hips"),
        _b("NeckIK", (0, -0.060, 1.450), (0, -0.110, 1.450), "Neck"),
        _b("EyeTarget", (0, -0.300, 1.605), (0, -0.350, 1.605), "Head"),
    ]
    return bones


def verify_bone_count(bones):
    names = [b["name"] for b in bones]
    if len(names) != 180:
        raise ValueError(f"P01 skeleton must have 180 bones, got {len(names)}")
    if len(set(names)) != len(names):
        duplicates = sorted({n for n in names if names.count(n) > 1})
        raise ValueError(f"Duplicate bone names: {duplicates}")
    known = set(names)
    for b in bones:
        parent = b.get("parent")
        if parent is not None and parent not in known:
            raise ValueError(f"Bone {b['name']} has unknown parent {parent}")
    return names
