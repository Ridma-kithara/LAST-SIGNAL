#!/usr/bin/env python3
"""Assemble the canon-safe LAST SIGNAL prologue teaser in Blender's VSE.

Usage:
  Blender --background --python render_prologue_teaser.py -- \
    --stills <dir> --audio <wav> --out <mp4 without extension> --poster <png>

Only shipped island screenshots, text cards and the generated ambience are
used. No character, crash, dialogue or story event is depicted.
"""
import argparse
import os
import sys

import bpy

FPS = 24
SHOTS = [
    # (image, start_seconds, end_seconds, zoom_from, zoom_to)
    ("08_shore_water.png", 3.0, 8.6, 1.00, 1.08),
    ("01_beach_spawn.png", 8.0, 13.6, 1.06, 1.00),
    ("02_camp_hut.png", 13.0, 18.6, 1.00, 1.09),
    ("04_relay_plateau.png", 18.0, 22.6, 1.08, 1.00),
    ("07_radio_closeup.png", 22.0, 25.6, 1.00, 1.05),
]


def parse_args():
    argv = sys.argv
    argv = argv[argv.index("--") + 1:] if "--" in argv else []
    parser = argparse.ArgumentParser()
    parser.add_argument("--stills", required=True)
    parser.add_argument("--audio", required=True)
    parser.add_argument("--out", required=True)
    parser.add_argument("--poster", required=True)
    parser.add_argument("--poster-frame", type=int, default=336)
    parser.add_argument("--still-only", action="store_true")
    return parser.parse_args(argv)


def add_text(editor, name, channel, start, end, text, size, y, color):
    strip = editor.sequences.new_effect(
        name=name, type="TEXT", channel=channel,
        frame_start=start, frame_end=end)
    strip.text = text
    strip.font_size = size
    strip.location = (0.5, y)
    strip.anchor_x = "CENTER"
    strip.anchor_y = "CENTER"
    strip.color = (color[0], color[1], color[2], 1.0)
    return strip


def main():
    args = parse_args()
    scene = bpy.context.scene
    scene.render.resolution_x = 1920
    scene.render.resolution_y = 1080
    scene.render.resolution_percentage = 100
    scene.render.fps = FPS
    scene.frame_start = 1
    scene.frame_end = 28 * FPS
    scene.render.use_sequencer = True
    scene.render.engine = "BLENDER_WORKBENCH"

    editor = scene.sequence_editor_create()

    black = editor.sequences.new_effect(
        name="BG_Black", type="COLOR", channel=1,
        frame_start=1, frame_end=scene.frame_end)
    black.color = (0.008, 0.012, 0.016)

    for index, (image, start, end, zoom_from, zoom_to) in enumerate(SHOTS):
        path = os.path.join(args.stills, image)
        strip = editor.sequences.new_image(
            name="SHOT_" + image, filepath=path, channel=2 + index,
            frame_start=int(start * FPS) + 1, fit_method="FIT")
        strip.frame_final_duration = int((end - start) * FPS)
        strip.blend_type = "ALPHA_OVER"
        strip.blend_alpha = 0.0
        base_scale = 1920.0 / 1600.0  # source stills are 1600x900
        strip.transform.scale_x = zoom_from * base_scale
        strip.transform.scale_y = zoom_from * base_scale
        strip.transform.keyframe_insert("offset_x", frame=strip.frame_start)
        strip.transform.keyframe_insert("offset_y", frame=strip.frame_start)
        strip.transform.keyframe_insert("scale_x", frame=strip.frame_start)
        strip.transform.keyframe_insert("scale_y", frame=strip.frame_start)
        strip.transform.scale_x = zoom_to * base_scale
        strip.transform.scale_y = zoom_to * base_scale
        strip.transform.keyframe_insert("scale_x", frame=strip.frame_final_end)
        strip.transform.keyframe_insert("scale_y", frame=strip.frame_final_end)
        strip.blend_alpha = 0.0
        strip.keyframe_insert("blend_alpha", frame=strip.frame_start)
        strip.blend_alpha = 1.0
        strip.keyframe_insert("blend_alpha", frame=strip.frame_start + int(0.6 * FPS))

    # Title and captions. These are graphics, not dialogue or canon events.
    add_text(editor, "TITLE", 12, 1, int(3.0 * FPS),
             "LAST SIGNAL", 132, 0.54, (0.94, 0.90, 0.83))
    add_text(editor, "SUBTITLE", 12, int(0.9 * FPS), int(3.0 * FPS),
             "PHASE 4 FOLLOW-UP", 34, 0.425, (0.62, 0.63, 0.60))
    add_text(editor, "CAP_A", 12, int(3.9 * FPS), int(8.4 * FPS),
             "One island. No signal.", 44, 0.16, (0.90, 0.88, 0.82))
    add_text(editor, "CAP_B", 12, int(22.6 * FPS), int(25.4 * FPS),
             "Some frequencies should stay silent.", 40, 0.16, (0.90, 0.88, 0.82))
    add_text(editor, "END_TITLE", 12, int(25.2 * FPS), int(28.0 * FPS),
             "LAST SIGNAL", 96, 0.55, (0.94, 0.90, 0.83))
    add_text(editor, "END_SUB", 12, int(25.5 * FPS), int(28.0 * FPS),
             "ISLAND FOUNDATION  ·  DEVELOPMENT TEASER", 30, 0.44,
             (0.62, 0.63, 0.60))

    audio = editor.sequences.new_sound(
        name="AMBIENCE", filepath=args.audio, channel=16, frame_start=1)
    audio.volume = 0.85

    os.makedirs(os.path.dirname(os.path.abspath(args.poster)), exist_ok=True)
    scene.frame_set(args.poster_frame)
    scene.render.image_settings.file_format = "PNG"
    scene.render.image_settings.color_mode = "RGB"
    scene.render.filepath = args.poster
    bpy.ops.render.render(write_still=True)

    if args.still_only:
        print("STILL_ONLY_DONE", args.poster)
        return

    os.makedirs(os.path.dirname(os.path.abspath(args.out)), exist_ok=True)
    scene.render.image_settings.file_format = "FFMPEG"
    scene.render.ffmpeg.format = "MPEG4"
    scene.render.ffmpeg.codec = "H264"
    scene.render.ffmpeg.constant_rate_factor = "HIGH"
    scene.render.ffmpeg.ffmpeg_preset = "GOOD"
    scene.render.ffmpeg.audio_codec = "AAC"
    scene.render.ffmpeg.audio_bitrate = 192
    scene.render.ffmpeg.audio_channels = "STEREO"
    scene.render.ffmpeg.audio_mixrate = 44100
    scene.render.filepath = args.out
    scene.render.use_file_extension = True
    bpy.ops.render.render(animation=True)
    print("TEASER_DONE", args.out + ".mp4")


if __name__ == "__main__":
    main()
