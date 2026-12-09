#!/usr/bin/env python3
"""Encode the LAST SIGNAL logo reveal frames to an H.264 MP4 with Blender.

The frames already exist from render_logo_reveal.py. This script only assembles
them in Blender's sequencer and writes the delivery video plus a poster frame.
It uses no external ffmpeg binary.

Run:
    Blender --background --python render_logo_video.py -- \
      --frames Logos/Game_LastSignal/Animations/LAST_SIGNAL_LogoReveal/frames \
      --out Logos/Game_LastSignal/Animations/LAST_SIGNAL_LogoReveal \
      --poster Logos/Game_LastSignal/Animations/LAST_SIGNAL_LogoReveal_Poster.png
"""
import argparse
import os
import sys

import bpy


def parse_args():
    argv = sys.argv
    argv = argv[argv.index("--") + 1:] if "--" in argv else []
    parser = argparse.ArgumentParser()
    parser.add_argument("--frames", required=True)
    parser.add_argument("--out", required=True)
    parser.add_argument("--poster", required=True)
    parser.add_argument("--fps", type=int, default=30)
    return parser.parse_args(argv)


def main():
    args = parse_args()
    names = sorted(name for name in os.listdir(args.frames)
                   if name.lower().endswith(".png"))
    if not names:
        raise SystemExit("no frames in " + args.frames)

    scene = bpy.context.scene
    scene.render.resolution_x = 1920
    scene.render.resolution_y = 1080
    scene.render.resolution_percentage = 100
    scene.render.fps = args.fps
    scene.frame_start = 1
    scene.frame_end = len(names)
    scene.render.use_sequencer = True
    scene.render.engine = "BLENDER_WORKBENCH"
    scene.render.image_settings.file_format = "PNG"
    scene.render.image_settings.color_mode = "RGB"

    editor = scene.sequence_editor_create()
    for index, name in enumerate(names):
        strip = editor.sequences.new_image(
            name="FRAME_%03d" % index,
            filepath=os.path.join(args.frames, name),
            channel=1, frame_start=index + 1, fit_method="FIT")
        strip.frame_final_duration = 1
        strip.blend_type = "REPLACE"

    os.makedirs(os.path.dirname(os.path.abspath(args.poster)), exist_ok=True)
    scene.frame_set(min(len(names), max(1, len(names) // 2)))
    scene.render.filepath = args.poster
    bpy.ops.render.render(write_still=True)

    base = os.path.abspath(args.out)
    os.makedirs(os.path.dirname(base), exist_ok=True)
    scene.render.image_settings.file_format = "FFMPEG"
    scene.render.ffmpeg.format = "MPEG4"
    scene.render.ffmpeg.codec = "H264"
    scene.render.ffmpeg.constant_rate_factor = "HIGH"
    scene.render.ffmpeg.ffmpeg_preset = "GOOD"
    scene.render.ffmpeg.audio_codec = "NONE"
    scene.render.filepath = base
    scene.render.use_file_extension = True
    bpy.ops.render.render(animation=True)

    produced = sorted(
        os.path.join(os.path.dirname(base), name)
        for name in os.listdir(os.path.dirname(base))
        if name.startswith(os.path.basename(base)) and name.endswith(".mp4"))
    if not produced:
        raise SystemExit("Blender did not write an MP4")
    final = base + ".mp4"
    if produced[-1] != final:
        if os.path.exists(final):
            os.remove(final)
        os.replace(produced[-1], final)
    print("LOGO_VIDEO_DONE", final)


if __name__ == "__main__":
    main()
