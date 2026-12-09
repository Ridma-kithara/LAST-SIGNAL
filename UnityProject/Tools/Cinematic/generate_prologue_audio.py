#!/usr/bin/env python3
"""Generate the original 28-second prologue teaser ambience.

The sound is synthesised from first principles: filtered noise for surf, two
low sine partials for a hull/room drone, and slow amplitude modulation for
swell. No library recording, sample pack or third-party music is used.
"""
import math
import os
import random
import struct
import wave

RATE = 44100
DURATION = 28.0
CHANNELS = 2
OUT = os.path.join(
    os.path.dirname(__file__),
    "..", "..", "..", "Documentation", "03_Production", "Cinematic", "Audio",
    "PROLOGUE_AMBIENCE.wav")


def lowpass(previous, sample, coefficient):
    return previous + coefficient * (sample - previous)


def main():
    random.seed(20261201)
    frames = int(RATE * DURATION)
    left = [0.0] * frames
    right = [0.0] * frames

    lp_l = lp_r = 0.0
    surf_l = surf_r = 0.0
    for i in range(frames):
        t = i / RATE
        white_l = random.uniform(-1.0, 1.0)
        white_r = random.uniform(-1.0, 1.0)
        lp_l = lowpass(lp_l, white_l, 0.035)
        lp_r = lowpass(lp_r, white_r, 0.033)
        surf_l = lowpass(surf_l, lp_l, 0.22)
        surf_r = lowpass(surf_r, lp_r, 0.20)

        swell = 0.55 + 0.30 * math.sin(2 * math.pi * 0.071 * t + 0.4) \
            + 0.15 * math.sin(2 * math.pi * 0.019 * t + 1.7)
        crash = 0.5 + 0.5 * math.sin(2 * math.pi * 0.113 * t + 2.1)
        ocean_l = surf_l * swell * (0.55 + 0.25 * crash)
        ocean_r = surf_r * swell * (0.55 + 0.25 * crash)

        drone = (math.sin(2 * math.pi * 55.0 * t) * 0.050 +
                 math.sin(2 * math.pi * 82.5 * t + 0.8) * 0.026 +
                 math.sin(2 * math.pi * 110.0 * t + 2.2) * 0.012)
        tremolo = 0.72 + 0.28 * math.sin(2 * math.pi * 0.043 * t)

        fade = min(1.0, t / 2.5, (DURATION - t) / 2.5)
        left[i] = (ocean_l * 0.42 + drone * tremolo) * fade
        right[i] = (ocean_r * 0.42 + drone * tremolo * 0.96) * fade

    peak = max(max(abs(v) for v in left), max(abs(v) for v in right)) or 1.0
    gain = 0.708 / peak  # -3 dBFS

    os.makedirs(os.path.dirname(os.path.abspath(OUT)), exist_ok=True)
    with wave.open(OUT, "wb") as handle:
        handle.setnchannels(CHANNELS)
        handle.setsampwidth(2)
        handle.setframerate(RATE)
        payload = bytearray()
        for i in range(frames):
            payload += struct.pack("<hh",
                                   int(max(-1.0, min(1.0, left[i] * gain)) * 32767),
                                   int(max(-1.0, min(1.0, right[i] * gain)) * 32767))
        handle.writeframes(bytes(payload))

    print("wrote", os.path.abspath(OUT), "frames", frames)


if __name__ == "__main__":
    main()
