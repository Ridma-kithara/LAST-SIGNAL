#!/usr/bin/env python3
"""Nine canonical Phase 5 actions re-authored on the 180-bone P01 rig.

Bone names and clip names are preserved so CharacterRigController and the
existing animator contract keep working. Root travel stays in the Root bone.
"""

from __future__ import annotations

import math

import bpy
from mathutils import Euler, Vector

FINGERS = (
    ("Index", 0.030, 0.076),
    ("Middle", 0.010, 0.082),
    ("Ring", -0.010, 0.075),
    ("Pinky", -0.029, 0.062),
)


def deg(x):
    return math.radians(x)


def clear_pose(arm):
    for pb in arm.pose.bones:
        pb.rotation_mode = "XYZ"
        pb.rotation_euler = (0, 0, 0)
        pb.location = (0, 0, 0)
        pb.scale = (1, 1, 1)


def key_all(arm, frame):
    for pb in arm.pose.bones:
        pb.keyframe_insert("rotation_euler", frame=frame)
        pb.keyframe_insert("location", frame=frame)


def make_action(arm, name, keys):
    arm.animation_data_create()
    action = bpy.data.actions.new(name)
    action.use_fake_user = True
    arm.animation_data.action = action
    for frame, rotations, locations in keys:
        clear_pose(arm)
        for bone, rot in rotations.items():
            if bone in arm.pose.bones:
                arm.pose.bones[bone].rotation_euler = Euler(
                    (deg(rot[0]), deg(rot[1]), deg(rot[2])), "XYZ")
        for bone, loc in locations.items():
            if bone in arm.pose.bones:
                arm.pose.bones[bone].location = Vector(loc)
        key_all(arm, frame)
    arm.animation_data.action = None
    clear_pose(arm)
    return action


def hand_curl(side, amount, thumb=0.0):
    sign = 1.0 if side == "L" else -1.0
    rot = {}
    for finger, _, _ in FINGERS:
        for i, factor in ((1, 1.0), (2, 0.9), (3, 0.7)):
            rot[f"{finger}{side}{i}"] = (0, 0, sign * amount * factor)
    for i, factor in ((1, 0.8), (2, 0.9), (3, 0.7)):
        rot[f"Thumb{side}{i}"] = (0, 0, sign * thumb * factor)
    return rot


def idle_keys():
    keys = []
    for frame, breath, sway in ((1, 0.0, -5.0), (21, 1.2, 4.0),
                                (41, 0.4, 7.0), (61, 0.0, -5.0)):
        rot = {
            "Spine": (1.5 + breath * 0.3, 0, sway * 0.10),
            "Chest": (1.0 + breath * 0.5, 0, sway * 0.08),
            "Neck": (-1.0, 0, -sway * 0.10),
            "Head": (-1.0 + breath * 0.2, sway * 0.45, -sway * 0.18),
            "UpperArmL": (2.0, 0, -4.0),
            "UpperArmR": (2.0, 0, 4.0),
            "LowerArmL": (-5.0, 0, 0),
            "LowerArmR": (-5.0, 0, 0),
            "ThighL": (-1.0, 0, 0),
            "ThighR": (-1.0, 0, 0),
            "CalfL": (2.0, 0, 0),
            "CalfR": (2.0, 0, 0),
        }
        rot.update(hand_curl("L", 6.0, 3.0))
        rot.update(hand_curl("R", 6.0, 3.0))
        keys.append((frame, rot, {"Root": (0, -0.004 + breath * 0.002, 0)}))
    return keys


def walk_keys():
    keys = []
    frames = 31
    for i in range(5):
        t = i / 4.0
        phase = math.tau * t
        s = math.sin(phase)
        c = math.cos(phase)
        thigh_l = -28.0 * s
        thigh_r = 28.0 * s
        knee_l = 34.0 * max(0.0, math.sin(phase + 1.0))
        knee_r = 34.0 * max(0.0, math.sin(phase + math.pi + 1.0))
        rot = {
            "Hips": (0, -4.0 * s, 2.2 * c),
            "Spine": (2.0, 4.0 * s, -1.0 * c),
            "Chest": (1.0, -3.0 * s, 0),
            "Neck": (-1.0, 2.0 * s, 0),
            "Head": (0, -3.0 * s, 0),
            "ThighL": (thigh_l, 0, 1.0),
            "ThighR": (thigh_r, 0, -1.0),
            "CalfL": (knee_l, 0, 0),
            "CalfR": (knee_r, 0, 0),
            "FootL": (-thigh_l * 0.45 - knee_l * 0.35, 0, 0),
            "FootR": (-thigh_r * 0.45 - knee_r * 0.35, 0, 0),
            "UpperArmL": (-28.0 * s, 0, -5.0),
            "UpperArmR": (28.0 * s, 0, 5.0),
            "LowerArmL": (-18.0 - 8.0 * abs(s), 0, 0),
            "LowerArmR": (-18.0 - 8.0 * abs(s), 0, 0),
        }
        rot.update(hand_curl("L", 10.0, 4.0))
        rot.update(hand_curl("R", 10.0, 4.0))
        keys.append((int(1 + (frames - 1) * t), rot,
                     {"Root": (0, -0.018 + 0.018 * abs(math.sin(phase)), 0)}))
    return keys


def run_keys():
    keys = []
    frames = 21
    for i in range(5):
        t = i / 4.0
        phase = math.tau * t
        s = math.sin(phase)
        rot = {
            "Spine": (9.0, 6.0 * s, 0),
            "Chest": (4.0, -5.0 * s, 0),
            "Neck": (-6.0, 3.0 * s, 0),
            "Head": (-3.0, -4.0 * s, 0),
            "ThighL": (-52.0 * s, 0, 2.0),
            "ThighR": (52.0 * s, 0, -2.0),
            "CalfL": (60.0 * max(0.0, math.sin(phase + 1.0)), 0, 0),
            "CalfR": (60.0 * max(0.0, math.sin(phase + math.pi + 1.0)), 0, 0),
            "FootL": (18.0 * s, 0, 0),
            "FootR": (-18.0 * s, 0, 0),
            "UpperArmL": (-48.0 * s + 6.0, 0, -8.0),
            "UpperArmR": (48.0 * s + 6.0, 0, 8.0),
            "LowerArmL": (-72.0, 0, 0),
            "LowerArmR": (-72.0, 0, 0),
            "Hips": (2.0, -7.0 * s, 3.0 * math.cos(phase)),
        }
        rot.update(hand_curl("L", 24.0, 10.0))
        rot.update(hand_curl("R", 24.0, 10.0))
        keys.append((int(1 + (frames - 1) * t), rot,
                     {"Root": (0, 0.012 * abs(math.sin(phase * 2)), 0)}))
    return keys


def crouch_pose(depth=0.26):
    rot = {
        "Spine": (16, 0, 0), "Chest": (8, 0, 0), "Neck": (-10, 0, 0),
        "Head": (-6, 0, 0),
        "ThighL": (-58, 0, 3), "ThighR": (-58, 0, -3),
        "CalfL": (84, 0, 0), "CalfR": (84, 0, 0),
        "FootL": (-30, 0, 0), "FootR": (-30, 0, 0),
        "UpperArmL": (-14, 0, -8), "UpperArmR": (-14, 0, 8),
        "LowerArmL": (-32, 0, 0), "LowerArmR": (-32, 0, 0),
    }
    rot.update(hand_curl("L", 14.0, 6.0))
    rot.update(hand_curl("R", 14.0, 6.0))
    return rot, {"Root": (0, -depth, 0)}


def crouch_idle_keys():
    keys = []
    for frame, breath in ((1, 0.0), (31, 1.0), (61, 0.0)):
        rot, loc = crouch_pose()
        rot["Chest"] = (8 + breath * 0.6, 0, 0)
        rot["Head"] = (-6 + breath * 0.5, 0, 0)
        keys.append((frame, rot, loc))
    return keys


def crouch_walk_keys():
    keys = []
    for i in range(5):
        t = i / 4.0
        phase = math.tau * t
        s = math.sin(phase)
        rot, loc = crouch_pose()
        rot["ThighL"] = (-58 - 20.0 * s, 0, 3)
        rot["ThighR"] = (-58 + 20.0 * s, 0, -3)
        rot["CalfL"] = (84 + 18.0 * max(0.0, s), 0, 0)
        rot["CalfR"] = (84 - 18.0 * min(0.0, s), 0, 0)
        rot["UpperArmL"] = (-14 - 14.0 * s, 0, -8)
        rot["UpperArmR"] = (-14 + 14.0 * s, 0, 8)
        keys.append((int(1 + 36 * t), rot,
                     {"Root": (0, loc["Root"][1] + 0.008 * abs(s), 0)}))
    return keys


def jump_keys():
    stand = {
        "Spine": (1, 0, 0), "Chest": (1, 0, 0),
        "UpperArmL": (2, 0, -4), "UpperArmR": (2, 0, 4),
        "LowerArmL": (-5, 0, 0), "LowerArmR": (-5, 0, 0),
    }
    stand.update(hand_curl("L", 6, 3))
    stand.update(hand_curl("R", 6, 3))
    crouch, _ = crouch_pose(0.18)
    launch = {
        "Spine": (-4, 0, 0), "Chest": (-2, 0, 0), "Neck": (2, 0, 0),
        "ThighL": (6, 0, 0), "ThighR": (6, 0, 0),
        "CalfL": (4, 0, 0), "CalfR": (4, 0, 0),
        "FootL": (-18, 0, 0), "FootR": (-18, 0, 0),
        "UpperArmL": (-120, 0, -6), "UpperArmR": (-120, 0, 6),
        "LowerArmL": (-12, 0, 0), "LowerArmR": (-12, 0, 0),
    }
    launch.update(hand_curl("L", 8, 4))
    launch.update(hand_curl("R", 8, 4))
    air = {
        "Spine": (8, 0, 0), "Chest": (4, 0, 0),
        "ThighL": (-46, 0, 3), "ThighR": (-28, 0, -3),
        "CalfL": (64, 0, 0), "CalfR": (40, 0, 0),
        "FootL": (-18, 0, 0), "FootR": (-10, 0, 0),
        "UpperArmL": (-80, 0, -10), "UpperArmR": (-80, 0, 10),
        "LowerArmL": (-40, 0, 0), "LowerArmR": (-40, 0, 0),
    }
    air.update(hand_curl("L", 18, 8))
    air.update(hand_curl("R", 18, 8))
    return [
        (1, stand, {"Root": (0, 0, 0)}),
        (7, crouch, {"Root": (0, -0.18, 0)}),
        (12, launch, {"Root": (0, 0.18, 0)}),
        (19, air, {"Root": (0, 0.52, 0)}),
        (25, air, {"Root": (0, 0.42, 0)}),
        (29, crouch, {"Root": (0, -0.18, 0)}),
        (34, stand, {"Root": (0, 0, 0)}),
    ]


def interact_keys():
    rot = {
        "Spine": (5, 0, 0), "Chest": (4, -4, 0), "Neck": (-4, 4, 0),
        "Head": (-2, 6, 0),
        "UpperArmR": (-82, 0, 12), "LowerArmR": (-24, 0, 0),
        "UpperArmL": (-8, 0, -5), "LowerArmL": (-10, 0, 0),
    }
    rot.update(hand_curl("R", 46, 24))
    rot.update(hand_curl("L", 6, 3))
    rest = {
        "Spine": (2, 0, 0), "UpperArmR": (2, 0, 4),
        "LowerArmR": (-6, 0, 0), "UpperArmL": (2, 0, -4),
        "LowerArmL": (-6, 0, 0),
    }
    rest.update(hand_curl("R", 8, 4))
    rest.update(hand_curl("L", 8, 4))
    return [
        (1, rest, {}),
        (11, rot, {"Root": (0, -0.02, 0)}),
        (19, rot, {"Root": (0, -0.02, 0)}),
        (27, rot, {"Root": (0, -0.02, 0)}),
        (41, rest, {}),
    ]


def reach_keys():
    rot = {
        "Spine": (3, 0, 0), "Chest": (3, 0, 0), "Neck": (-3, 0, 0),
        "UpperArmL": (-96, 0, -16), "UpperArmR": (-96, 0, 16),
        "LowerArmL": (-8, 0, 0), "LowerArmR": (-8, 0, 0),
    }
    rot.update(hand_curl("L", 10, 5))
    rot.update(hand_curl("R", 10, 5))
    rest = {
        "UpperArmL": (2, 0, -4), "UpperArmR": (2, 0, 4),
        "LowerArmL": (-5, 0, 0), "LowerArmR": (-5, 0, 0),
    }
    rest.update(hand_curl("L", 6, 3))
    rest.update(hand_curl("R", 6, 3))
    return [(1, rest, {}), (13, rot, {}), (23, rot, {}), (31, rest, {})]


def look_keys():
    keys = []
    for frame, yaw, pitch in ((1, 0, 0), (16, 26, -2), (31, 0, 2),
                              (46, -28, -3), (61, 0, 0)):
        rot = {
            "Neck": (-2, yaw * 0.35, 0),
            "Head": (pitch, yaw * 0.65, 0),
            "Chest": (1, yaw * 0.12, 0),
            "Spine": (1, yaw * 0.05, 0),
        }
        rot.update(hand_curl("L", 6, 3))
        rot.update(hand_curl("R", 6, 3))
        keys.append((frame, rot, {}))
    return keys


CLIPS = (
    ("Idle", idle_keys),
    ("Walk", walk_keys),
    ("Run", run_keys),
    ("CrouchIdle", crouch_idle_keys),
    ("CrouchWalk", crouch_walk_keys),
    ("Jump", jump_keys),
    ("Interact", interact_keys),
    ("Reach", reach_keys),
    ("LookAround", look_keys),
)


def build_actions(arm):
    names = []
    for name, factory in CLIPS:
        make_action(arm, name, factory())
        names.append(name)
    return names
