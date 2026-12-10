#!/usr/bin/env python3
"""
D18 original audio generation for LAST SIGNAL.

All output is procedurally synthesised from noise, sine/triangle oscillators
and simple filters. Nothing is sampled, downloaded or copied from a third
party. Files are 44.1 kHz, 16-bit PCM WAV.

Usage: python3 generate_d18_audio.py
Writes to UnityProject/Assets/_Project/Resources/Audio/<bus>/<name>.wav
"""
import math
import os
import wave

import numpy as np

SR = 44100
ROOT = os.path.abspath(os.path.join(os.path.dirname(__file__), "..", "..", ".."))
OUT = os.path.join(ROOT, "UnityProject", "Assets", "_Project", "Resources", "Audio")


def t(dur):
    return np.arange(int(SR * dur), dtype=np.float64) / SR


def normalize(x, peak=0.85):
    m = np.max(np.abs(x)) if len(x) else 0.0
    return x if m < 1e-9 else x * (peak / m)


def fade(x, attack=0.005, release=0.02):
    n = len(x)
    a = min(int(SR * attack), n // 2)
    r = min(int(SR * release), n // 2)
    if a > 0:
        x[:a] *= np.linspace(0.0, 1.0, a)
    if r > 0:
        x[-r:] *= np.linspace(1.0, 0.0, r)
    return x


def noise(dur, seed=0):
    rng = np.random.default_rng(seed)
    return rng.uniform(-1.0, 1.0, int(SR * dur))


def lowpass(x, cutoff):
    # one-pole low pass; cutoff in Hz
    a = math.exp(-2.0 * math.pi * cutoff / SR)
    y = np.empty_like(x)
    acc = 0.0
    for i in range(len(x)):
        acc = (1.0 - a) * x[i] + a * acc
        y[i] = acc
    return y


def highpass(x, cutoff):
    return x - lowpass(x, cutoff)


def sine(freq, dur, phase=0.0):
    return np.sin(2.0 * math.pi * freq * t(dur) + phase)


def triangle(freq, dur):
    ph = (freq * t(dur)) % 1.0
    return 2.0 * np.abs(2.0 * ph - 1.0) - 1.0


def env_exp(dur, decay=4.0):
    return np.exp(-decay * t(dur) / max(dur, 1e-6))


def pad_note(freq, dur, amp=0.16, detune=0.002):
    x = sine(freq, dur) + 0.55 * sine(freq * (1 + detune), dur, 0.7)
    x += 0.35 * triangle(freq * 0.5, dur)
    e = np.minimum(1.0, t(dur) / 1.2) * np.minimum(1.0, (dur - t(dur)) / 1.6)
    return amp * x * e


def place(buf, x, at):
    start = int(at * SR)
    end = min(len(buf), start + len(x))
    if start < len(buf):
        buf[start:end] += x[: end - start]


def write(bus, name, data, stereo=False):
    folder = os.path.join(OUT, bus)
    os.makedirs(folder, exist_ok=True)
    path = os.path.join(folder, name + ".wav")
    data = normalize(np.asarray(data, dtype=np.float64), 0.82)
    if stereo:
        pcm = np.empty((len(data), 2), dtype=np.int16)
        pcm[:, 0] = np.int16(np.clip(data, -1, 1) * 32767)
        pcm[:, 1] = pcm[:, 0]
    else:
        pcm = np.int16(np.clip(data, -1, 1) * 32767)
    with wave.open(path, "wb") as w:
        w.setnchannels(2 if stereo else 1)
        w.setsampwidth(2)
        w.setframerate(SR)
        w.writeframes(pcm.tobytes())
    print("wrote", os.path.relpath(path, ROOT), f"{len(data)/SR:.2f}s")


# ---------------------------------------------------------------------------
# Music (original synthesized production beds)
# ---------------------------------------------------------------------------

def music_menu():
    dur = 32.0
    buf = np.zeros(int(SR * dur))
    chords = [
        [110.0, 130.81, 164.81],   # Am
        [87.31, 110.0, 130.81],    # F
        [130.81, 164.81, 196.0],   # C
        [98.0, 123.47, 146.83],    # G
    ]
    for i, chord in enumerate(chords):
        at = i * 8.0
        for f in chord:
            place(buf, pad_note(f, 9.0, 0.12), at)
        # sparse bell motif
        place(buf, 0.10 * sine(chord[2] * 2, 1.6) * env_exp(1.6, 5.0), at + 2.0)
        place(buf, 0.08 * sine(chord[1] * 2, 1.2) * env_exp(1.2, 6.0), at + 5.0)
    # very low drone
    place(buf, 0.07 * sine(55.0, dur) * np.minimum(1, t(dur) / 4) *
          np.minimum(1, (dur - t(dur)) / 4), 0.0)
    return fade(buf, 1.5, 2.0)


def music_island():
    dur = 48.0
    buf = np.zeros(int(SR * dur))
    drone = (0.10 * sine(73.42, dur) + 0.06 * sine(110.0, dur, 0.3) +
             0.04 * triangle(36.71, dur))
    buf += drone * np.minimum(1, t(dur) / 5) * np.minimum(1, (dur - t(dur)) / 5)
    notes = [220.0, 261.63, 293.66, 329.63, 392.0, 329.63, 293.66, 261.63]
    for i, f in enumerate(notes):
        at = 3.0 + i * 5.0
        x = 0.055 * sine(f, 3.0) * env_exp(3.0, 2.2)
        x += 0.018 * sine(f * 2.01, 3.0) * env_exp(3.0, 3.0)
        place(buf, x, at)
    # airy filtered noise
    air = lowpass(noise(dur, 7), 900.0) * np.minimum(1, t(dur) / 6) * 0.04
    buf += air
    return fade(buf, 2.0, 3.0)


def music_tension():
    dur = 30.0
    buf = np.zeros(int(SR * dur))
    base = 55.0
    for i in range(int(dur)):
        pass
    low = 0.12 * sine(base, dur) + 0.08 * sine(base * 1.06, dur)
    pulse_period = 1.0
    pulse = np.zeros(int(SR * dur))
    for at in np.arange(0, dur, pulse_period):
        p = 0.09 * sine(80.0, 0.18) * env_exp(0.18, 6.0)
        place(pulse, p, at)
    high = 0.035 * sine(880.0, dur) * (0.5 + 0.5 * np.sin(2 * np.pi * 0.08 * t(dur)))
    buf += low + pulse + high
    buf *= np.minimum(1, t(dur) / 3) * np.minimum(1, (dur - t(dur)) / 3)
    return fade(buf, 0.5, 1.5)


def music_ending():
    dur = 14.0
    buf = np.zeros(int(SR * dur))
    for i, f in enumerate([146.83, 174.61, 220.0, 293.66]):
        place(buf, pad_note(f, 6.0, 0.14), i * 0.8)
    place(buf, 0.10 * sine(587.33, 4.0) * env_exp(4.0, 2.5), 3.0)
    return fade(buf, 0.8, 4.0)


# ---------------------------------------------------------------------------
# UI
# ---------------------------------------------------------------------------

def ui_click():
    x = 0.5 * highpass(noise(0.07, 11), 1400) * env_exp(0.07, 18)
    x += 0.35 * sine(1250, 0.07) * env_exp(0.07, 28)
    return fade(x, 0.002, 0.02)


def ui_hover():
    x = 0.22 * sine(820, 0.05) * env_exp(0.05, 22)
    return fade(x, 0.002, 0.02)


def ui_confirm():
    buf = np.zeros(int(SR * 0.32))
    place(buf, 0.30 * sine(523.25, 0.16) * env_exp(0.16, 8), 0.0)
    place(buf, 0.30 * sine(783.99, 0.20) * env_exp(0.20, 7), 0.12)
    return fade(buf, 0.003, 0.05)


def ui_back():
    buf = np.zeros(int(SR * 0.30))
    place(buf, 0.28 * sine(659.25, 0.14) * env_exp(0.14, 9), 0.0)
    place(buf, 0.28 * sine(440.0, 0.18) * env_exp(0.18, 8), 0.11)
    return fade(buf, 0.003, 0.05)


def ui_error():
    x = 0.30 * triangle(180, 0.26) * env_exp(0.26, 5)
    x += 0.15 * sine(90, 0.26)
    return fade(x, 0.01, 0.04)


def ui_toggle():
    buf = np.zeros(int(SR * 0.12))
    place(buf, 0.22 * sine(980, 0.06) * env_exp(0.06, 20), 0.0)
    place(buf, 0.15 * highpass(noise(0.05, 13), 2000) * env_exp(0.05, 25), 0.04)
    return fade(buf, 0.002, 0.02)


def ui_pause():
    x = lowpass(noise(0.35, 17), 700) * np.hanning(int(SR * 0.35)) * 0.35
    return fade(x, 0.02, 0.08)


def ui_save():
    buf = np.zeros(int(SR * 0.7))
    for i, f in enumerate([659.25, 987.77, 1318.51]):
        place(buf, 0.22 * sine(f, 0.45) * env_exp(0.45, 4), i * 0.10)
    return fade(buf, 0.003, 0.10)


def ui_objective():
    buf = np.zeros(int(SR * 0.55))
    for i, f in enumerate([587.33, 739.99, 880.0]):
        place(buf, 0.22 * sine(f, 0.32) * env_exp(0.32, 6), i * 0.11)
    return fade(buf, 0.003, 0.08)


def ui_mission():
    buf = np.zeros(int(SR * 0.95))
    for i, f in enumerate([523.25, 659.25, 783.99, 1046.5]):
        place(buf, 0.24 * sine(f, 0.55) * env_exp(0.55, 3.5), i * 0.13)
    buf += 0.05 * lowpass(noise(0.95, 19), 3000)
    return fade(buf, 0.003, 0.15)


# ---------------------------------------------------------------------------
# Foley / world
# ---------------------------------------------------------------------------

def footstep(kind, seed):
    dur = 0.16
    n = noise(dur, seed)
    if kind == "grass":
        x = 0.45 * lowpass(n, 2400) * env_exp(dur, 10)
    elif kind == "dirt":
        x = 0.50 * lowpass(n, 1100) * env_exp(dur, 11)
    elif kind == "rock":
        x = 0.42 * highpass(n, 900) * env_exp(dur, 16) + 0.20 * sine(220, dur) * env_exp(dur, 20)
    elif kind == "wood":
        x = 0.38 * lowpass(n, 1600) * env_exp(dur, 12) + 0.25 * sine(180, dur) * env_exp(dur, 14)
    elif kind == "water":
        dur = 0.28
        x = 0.45 * lowpass(noise(dur, seed), 3800) * env_exp(dur, 8)
    else:
        x = 0.45 * lowpass(n, 1800) * env_exp(dur, 12)
    x += 0.16 * sine(70, dur) * env_exp(dur, 18)
    return fade(x, 0.002, 0.03)


def cloth(seed):
    x = 0.30 * highpass(noise(0.22, seed), 1800) * np.hanning(int(SR * 0.22))
    return fade(x, 0.01, 0.05)


def gear(seed):
    buf = np.zeros(int(SR * 0.35))
    for i in range(3):
        place(buf, 0.16 * highpass(noise(0.04, seed + i), 2500) * env_exp(0.04, 22), i * 0.06)
    return fade(buf, 0.002, 0.05)


def breath(seed):
    x = lowpass(noise(0.6, seed), 1200) * np.hanning(int(SR * 0.6)) * 0.28
    return fade(x, 0.08, 0.15)


def bandage(seed):
    buf = np.zeros(int(SR * 0.5))
    place(buf, 0.25 * highpass(noise(0.35, seed), 1500) * np.hanning(int(SR * 0.35)), 0.0)
    return fade(buf, 0.01, 0.1)


def drink(seed):
    buf = np.zeros(int(SR * 0.7))
    for i in range(3):
        place(buf, 0.22 * sine(180 - i * 20, 0.12) * env_exp(0.12, 9), i * 0.18)
    return fade(buf, 0.005, 0.08)


def eat(seed):
    buf = np.zeros(int(SR * 0.5))
    for i in range(4):
        place(buf, 0.18 * highpass(noise(0.05, seed + i), 1200) * env_exp(0.05, 20), i * 0.10)
    return fade(buf, 0.002, 0.06)


def pickup():
    buf = np.zeros(int(SR * 0.35))
    place(buf, 0.24 * sine(880, 0.18) * env_exp(0.18, 8), 0.0)
    place(buf, 0.20 * sine(1318.5, 0.20) * env_exp(0.20, 7), 0.09)
    return fade(buf, 0.002, 0.06)


def interact():
    buf = np.zeros(int(SR * 0.18))
    place(buf, 0.20 * highpass(noise(0.05, 23), 1800) * env_exp(0.05, 22), 0.0)
    place(buf, 0.15 * sine(520, 0.10) * env_exp(0.10, 12), 0.03)
    return fade(buf, 0.002, 0.03)


def radio_static():
    dur = 10.0
    n = highpass(noise(dur, 29), 700)
    n = lowpass(n, 5200)
    flutter = 0.6 + 0.4 * np.sin(2 * np.pi * 0.7 * t(dur))
    crackle = np.zeros(len(n))
    rng = np.random.default_rng(31)
    for at in rng.integers(0, len(n), 90):
        crackle[at] = rng.uniform(-1, 1) * 0.8
    return fade(0.20 * n * flutter + 0.20 * crackle, 0.3, 0.3)


def radio_tune():
    dur = 2.2
    tt = t(dur)
    f = 300 + 1400 * (tt / dur)
    ph = 2 * np.pi * np.cumsum(f) / SR
    x = 0.20 * np.sin(ph) * (0.4 + 0.6 * np.abs(np.sin(2 * np.pi * 3 * tt)))
    x += 0.10 * highpass(noise(dur, 37), 1200)
    return fade(x, 0.05, 0.2)


def radio_burst():
    dur = 1.6
    buf = np.zeros(int(SR * dur))
    rng = np.random.default_rng(41)
    at = 0.0
    while at < dur - 0.1:
        f = rng.choice([440, 660, 880, 1320, 1760])
        d = rng.uniform(0.04, 0.12)
        place(buf, 0.20 * sine(f, d) * env_exp(d, 12), at)
        at += d + rng.uniform(0.03, 0.10)
    return fade(buf, 0.005, 0.1)


def radio_beep():
    x = 0.25 * sine(1000, 0.25) * env_exp(0.25, 6)
    return fade(x, 0.003, 0.05)


def thunder():
    dur = 4.5
    n = lowpass(noise(dur, 43), 240)
    rumble = lowpass(noise(dur, 47), 90)
    e = np.minimum(1, t(dur) / 0.15) * np.exp(-1.2 * t(dur))
    x = (0.7 * n + 0.5 * rumble) * e
    # second crack
    place(x, 0.25 * highpass(noise(0.4, 53), 500) * env_exp(0.4, 8), 1.3)
    return fade(x, 0.005, 0.8)


def wave_loop():
    dur = 12.0
    n = lowpass(noise(dur, 59), 1200)
    swell = 0.5 + 0.5 * np.sin(2 * np.pi * t(dur) / 6.0 - 1.2)
    x = 0.28 * n * swell
    x += 0.05 * sine(110, dur) * (0.5 + 0.5 * np.sin(2 * np.pi * t(dur) / 6.0))
    return fade(x, 0.6, 1.2)


# ---------------------------------------------------------------------------
# Combat placeholders (generated; not integrated because no combat system yet)
# ---------------------------------------------------------------------------

def gunshot():
    dur = 0.7
    x = highpass(noise(dur, 61), 200) * env_exp(dur, 7)
    x += 0.7 * lowpass(noise(dur, 67), 180) * env_exp(dur, 12)
    x += 0.4 * sine(70, dur) * env_exp(dur, 9)
    return fade(x, 0.001, 0.15)


def reload():
    buf = np.zeros(int(SR * 1.4))
    for i, at in enumerate([0.0, 0.28, 0.62, 1.02]):
        place(buf, 0.20 * highpass(noise(0.06, 71 + i), 1800) * env_exp(0.06, 20), at)
    place(buf, 0.16 * sine(300, 0.18) * env_exp(0.18, 10), 1.02)
    return fade(buf, 0.002, 0.06)


def empty_click():
    x = 0.25 * highpass(noise(0.05, 79), 2200) * env_exp(0.05, 25)
    return fade(x, 0.001, 0.02)


def impact():
    dur = 0.35
    x = 0.35 * lowpass(noise(dur, 83), 600) * env_exp(dur, 14)
    x += 0.20 * sine(110, dur) * env_exp(dur, 16)
    return fade(x, 0.001, 0.06)


def enemy_hit():
    dur = 0.30
    x = 0.30 * lowpass(noise(dur, 89), 900) * env_exp(dur, 10)
    return fade(x, 0.002, 0.06)


def enemy_death():
    dur = 1.2
    x = lowpass(noise(dur, 97), 400) * np.exp(-2 * t(dur))
    x += 0.15 * sine(90, dur) * np.exp(-1.5 * t(dur))
    return fade(x, 0.01, 0.3)


# ---------------------------------------------------------------------------
# D25 melee combat set
# ---------------------------------------------------------------------------

def swing(seed=111, heavy=False):
    dur = 0.42 if heavy else 0.26
    n = t(dur)
    # air whoosh: band-passed noise swept by an envelope
    x = highpass(noise(dur, seed), 700)
    x *= np.sin(np.pi * n / dur) ** 2
    if heavy:
        x += 0.5 * lowpass(noise(dur, seed + 4), 240) * np.exp(-7 * n)
        x += 0.25 * sine(70, dur) * np.exp(-9 * n)
    return fade(x, 0.008, 0.06)


def block_impact():
    dur = 0.30
    n = t(dur)
    x = 0.7 * highpass(noise(dur, 121), 1200) * np.exp(-18 * n)
    x += 0.4 * sine(180, dur) * np.exp(-14 * n)
    x += 0.25 * lowpass(noise(dur, 127), 500) * np.exp(-8 * n)
    return fade(x, 0.001, 0.05)


def dodge_whoosh():
    dur = 0.38
    n = t(dur)
    x = highpass(noise(dur, 131), 400) * np.sin(np.pi * n / dur) ** 1.6
    x += 0.2 * sine(220, dur) * np.exp(-6 * n)
    return fade(x, 0.01, 0.08)


def player_hurt():
    dur = 0.42
    n = t(dur)
    x = lowpass(noise(dur, 137), 800) * np.exp(-7 * n)
    x += 0.35 * sine(105, dur) * np.exp(-10 * n)
    x += 0.15 * sine(58, dur) * np.exp(-4 * n)
    return fade(x, 0.002, 0.09)


def enemy_alert():
    dur = 0.55
    n = t(dur)
    x = 0.4 * triangle(220, dur) * np.exp(-4 * n)
    x += 0.3 * triangle(330, dur) * np.exp(-5 * n)
    x += 0.2 * highpass(noise(dur, 149), 2000) * np.exp(-12 * n)
    return fade(x, 0.004, 0.12)


def main():
    write("Music", "MUS_Menu", music_menu(), stereo=True)
    write("Music", "MUS_Island", music_island(), stereo=True)
    write("Music", "MUS_Tension", music_tension(), stereo=True)
    write("Music", "MUS_Ending", music_ending(), stereo=True)

    write("UI", "UI_Click", ui_click())
    write("UI", "UI_Hover", ui_hover())
    write("UI", "UI_Confirm", ui_confirm())
    write("UI", "UI_Back", ui_back())
    write("UI", "UI_Error", ui_error())
    write("UI", "UI_Toggle", ui_toggle())
    write("UI", "UI_Pause", ui_pause())
    write("UI", "UI_Save", ui_save())
    write("UI", "UI_Objective", ui_objective())
    write("UI", "UI_Mission", ui_mission())

    for i in range(1, 5):
        write("Foley", "FOLEY_Grass_" + str(i), footstep("grass", 100 + i))
    for i in range(1, 4):
        write("Foley", "FOLEY_Dirt_" + str(i), footstep("dirt", 200 + i))
    for i in range(1, 4):
        write("Foley", "FOLEY_Rock_" + str(i), footstep("rock", 300 + i))
    for i in range(1, 3):
        write("Foley", "FOLEY_Wood_" + str(i), footstep("wood", 400 + i))
    for i in range(1, 3):
        write("Foley", "FOLEY_Water_" + str(i), footstep("water", 500 + i))
    write("Foley", "FOLEY_Cloth", cloth(601))
    write("Foley", "FOLEY_Gear", gear(607))
    write("Foley", "FOLEY_Breath", breath(613))
    write("Foley", "FOLEY_Bandage", bandage(617))
    write("Foley", "FOLEY_Drink", drink(619))
    write("Foley", "FOLEY_Eat", eat(623))
    write("Foley", "FOLEY_Pickup", pickup())
    write("Foley", "FOLEY_Interact", interact())

    write("Radio", "RADIO_Static", radio_static())
    write("Radio", "RADIO_Tune", radio_tune())
    write("Radio", "RADIO_Burst", radio_burst())
    write("Radio", "RADIO_Beep", radio_beep())

    write("Weather", "WX_Thunder", thunder())
    write("Weather", "WX_WaveLoop", wave_loop())

    write("Combat", "SFX_Gunshot", gunshot())
    write("Combat", "SFX_Reload", reload())
    write("Combat", "SFX_Empty", empty_click())
    write("Combat", "SFX_Impact", impact())
    write("Combat", "SFX_EnemyHit", enemy_hit())
    write("Combat", "SFX_EnemyDeath", enemy_death())
    write("Combat", "SFX_Swing_Light", swing(111, False))
    write("Combat", "SFX_Swing_Heavy", swing(117, True))
    write("Combat", "SFX_Block", block_impact())
    write("Combat", "SFX_Dodge", dodge_whoosh())
    write("Combat", "SFX_PlayerHurt", player_hurt())
    write("Combat", "SFX_EnemyAlert", enemy_alert())


if __name__ == "__main__":
    main()
