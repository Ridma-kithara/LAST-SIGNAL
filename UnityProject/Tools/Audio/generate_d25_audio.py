#!/usr/bin/env python3
"""
D25 original audio completion for LAST SIGNAL.

Adds the layers that were missing after D18: island ambience beds, weather,
wildlife calls, jump/land/water movement, interaction Foley, combat feedback
and cinematic transitions. Everything here is synthesised from noise and
oscillators in this script. No third-party samples, no extracted game audio.

Usage: python3 generate_d25_audio.py
Writes 44.1 kHz 16-bit PCM WAV to
UnityProject/Assets/_Project/Resources/Audio/<bus>/<name>.wav
"""
import math
import os
import wave

import numpy as np

SR = 44100
ROOT = os.path.abspath(os.path.join(os.path.dirname(__file__), "..", "..", ".."))
OUT = os.path.join(ROOT, "UnityProject", "Assets", "_Project", "Resources", "Audio")

rng = np.random.default_rng(2501)


def t(dur):
    return np.arange(int(SR * dur), dtype=np.float64) / SR


def normalize(x, peak=0.82):
    m = float(np.max(np.abs(x))) if len(x) else 0.0
    return x if m < 1e-9 else x * (peak / m)


def fade(x, attack=0.01, release=0.05):
    n = len(x)
    a = min(int(SR * attack), n // 2)
    r = min(int(SR * release), n // 2)
    if a > 0:
        x[:a] *= np.linspace(0.0, 1.0, a)
    if r > 0:
        x[-r:] *= np.linspace(1.0, 0.0, r)
    return x


def noise(dur, seed=None):
    g = np.random.default_rng(seed) if seed is not None else rng
    return g.uniform(-1.0, 1.0, int(SR * dur))


def brown(dur, seed=None):
    x = np.cumsum(noise(dur, seed))
    x -= np.linspace(x[0], x[-1], len(x))
    return x / (np.max(np.abs(x)) + 1e-9)


def band(x, lo, hi):
    """Smooth FFT band filter; fast and stable for long ambience beds."""
    n = len(x)
    spec = np.fft.rfft(x)
    freqs = np.fft.rfftfreq(n, 1.0 / SR)
    mask = np.ones_like(freqs)
    if lo > 0:
        mask *= 1.0 / (1.0 + np.exp(-(freqs - lo) / (lo * 0.25 + 1.0)))
    if hi < SR * 0.5:
        mask *= 1.0 / (1.0 + np.exp((freqs - hi) / (hi * 0.25 + 1.0)))
    return np.fft.irfft(spec * mask, n=n)


def sine(freq, dur, phase=0.0):
    return np.sin(2.0 * math.pi * freq * t(dur) + phase)


def env_exp(dur, decay=5.0):
    return np.exp(-decay * t(dur) / max(dur, 1e-6))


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
    print("wrote", os.path.relpath(path, ROOT), f"{len(data) / SR:.2f}s")


def stereo_pair(left, right):
    out = np.empty((len(left), 2))
    out[:, 0] = left
    out[:, 1] = right[: len(left)]
    return out


# ---------------------------------------------------------------------------
# Ambience beds (seamless-ish loops with a long crossfade)
# ---------------------------------------------------------------------------

def loopify(x, seconds=2.0):
    n = min(int(SR * seconds), len(x) // 3)
    if n <= 1:
        return x
    head = x[:n].copy()
    tail = x[-n:].copy()
    ramp = np.linspace(0.0, 1.0, n)
    x[:n] = head * ramp + tail * (1.0 - ramp)
    return x[:-n]


def amb_day():
    dur = 22.0
    low = band(brown(dur, 11), 40, 700) * 0.30
    leaves = band(noise(dur, 12), 1800, 7000) * 0.05
    buf = low + leaves
    # birds: short rising whistles scattered through the bed
    for at in (1.4, 3.9, 7.2, 11.5, 15.8, 19.1):
        f = 1800 + rng.uniform(0, 900)
        chirp = 0.10 * sine(f, 0.16) * env_exp(0.16, 12)
        place(buf, chirp, at)
        place(buf, 0.08 * sine(f * 1.18, 0.12) * env_exp(0.12, 14), at + 0.18)
    # insect shimmer
    buzz = band(noise(dur, 13), 4200, 7800) * 0.035
    buf += buzz * (0.6 + 0.4 * np.sin(2 * math.pi * 0.21 * t(dur)))
    return loopify(fade(buf, 0.4, 0.4))


def amb_night():
    dur = 22.0
    buf = band(brown(dur, 21), 30, 500) * 0.34
    buf += band(noise(dur, 22), 2400, 6200) * 0.03
    # crickets: rhythmic high pulses
    pulse = np.zeros(int(SR * dur))
    for at in np.arange(0.5, dur - 0.5, 0.62):
        p = 0.075 * sine(4600, 0.045) * env_exp(0.045, 14)
        place(pulse, p, at)
    buf += pulse
    return loopify(fade(buf, 0.4, 0.4))


def amb_coast():
    dur = 26.0
    swell = 0.5 + 0.5 * np.sin(2 * math.pi * t(dur) / 7.5 - 1.2)
    wash = band(noise(dur, 31), 120, 2400) * (0.22 + 0.5 * swell)
    deep = band(brown(dur, 32), 25, 240) * 0.5
    spray = band(noise(dur, 33), 2600, 8000) * 0.05 * swell ** 2
    return loopify(fade(deep + wash + spray, 0.8, 1.2), 3.0)


def amb_stream():
    dur = 18.0
    buf = band(noise(dur, 41), 500, 4200) * 0.16
    buf += band(noise(dur, 42), 1800, 9000) * 0.06
    # bubbling: short filtered bursts
    for at in np.arange(0.3, dur - 0.4, rng.uniform(0.10, 0.28)):
        place(buf, 0.05 * band(noise(0.09, 43), 700, 3400) *
              env_exp(0.09, 16) * rng.uniform(0.5, 1.0), at)
    return loopify(fade(buf, 0.5, 0.7))


def amb_frogs():
    dur = 14.0
    buf = np.zeros(int(SR * dur))
    for at in np.arange(0.2, dur - 0.5, 0.37):
        f0 = rng.uniform(120, 210)
        croak = 0.12 * sine(f0, 0.10) * env_exp(0.10, 9)
        croak += 0.08 * sine(f0 * 2.02, 0.10) * env_exp(0.10, 11)
        place(buf, croak, at + rng.uniform(-0.05, 0.05))
    buf += band(noise(dur, 51), 200, 900) * 0.03
    return loopify(fade(buf, 0.3, 0.3))


def amb_insects():
    dur = 14.0
    buf = band(noise(dur, 61), 3800, 8200) * 0.10
    mod = 0.55 + 0.45 * np.sin(2 * math.pi * 0.17 * t(dur))
    return loopify(fade(buf * mod, 0.3, 0.3))


def amb_dread():
    dur = 22.0
    buf = 0.22 * sine(43.65, dur) + 0.14 * sine(65.41, dur, 0.7)
    buf += 0.07 * band(brown(dur, 71), 20, 180)
    buf *= 0.7 + 0.3 * np.sin(2 * math.pi * 0.05 * t(dur))
    return loopify(fade(buf, 1.5, 1.5))


def wx_rain():
    dur = 20.0
    buf = band(noise(dur, 81), 400, 9000) * 0.16
    buf += band(brown(dur, 82), 60, 500) * 0.22
    # droplets
    for at in np.arange(0.1, dur - 0.1, 0.045):
        place(buf, 0.012 * band(noise(0.02, 83), 2000, 8000) *
              env_exp(0.02, 12), at + rng.uniform(0, 0.03))
    return loopify(fade(buf, 0.5, 0.5))


def wx_storm():
    dur = 22.0
    buf = band(noise(dur, 91), 300, 8000) * 0.18
    wind = band(brown(dur, 92), 40, 420) * (0.25 + 0.2 * np.sin(2 * math.pi * t(dur) / 6.0))
    buf += wind
    # rolling thunder two times
    for at in (3.0, 12.5):
        rumble = band(brown(3.6, 93), 25, 200) * env_exp(3.6, 2.2) * 0.55
        place(buf, rumble, at)
    return loopify(fade(buf, 0.8, 0.8))


def wx_wind():
    dur = 20.0
    mod = 0.45 + 0.55 * np.sin(2 * math.pi * t(dur) / 9.0) ** 2
    buf = band(brown(dur, 101), 45, 900) * 0.55 * mod
    buf += band(noise(dur, 102), 900, 3200) * 0.04 * mod
    return loopify(fade(buf, 0.8, 1.0))


# ---------------------------------------------------------------------------
# Wildlife one-shots
# ---------------------------------------------------------------------------

def bird(seed, base):
    dur = 0.42
    buf = np.zeros(int(SR * dur))
    for i in range(3):
        f = base * (1.0 + 0.10 * i) * (1.0 + rng.uniform(-0.02, 0.02))
        place(buf, 0.30 * sine(f, 0.09) * env_exp(0.09, 10), i * 0.11)
    return fade(buf, 0.005, 0.06)


def goat(seed):
    dur = 0.7
    g = np.random.default_rng(seed)
    base = 300.0 + g.uniform(0.0, 90.0)
    wobble = 6.5 + g.uniform(0.0, 3.0)
    buf = sine(base, dur) * (0.5 + 0.5 * np.sin(2 * math.pi * wobble * t(dur)))
    buf += 0.5 * sine(base * 1.5, dur)
    buf *= np.minimum(1, t(dur) / 0.06) * env_exp(dur, 2.4)
    return fade(buf * 0.5, 0.01, 0.1)


def rat(seed):
    dur = 0.18
    buf = 0.4 * sine(2600, dur) * env_exp(dur, 9)
    buf += 0.2 * sine(3400, dur) * env_exp(dur, 12)
    return fade(buf, 0.005, 0.03)


def eel(seed):
    dur = 0.55
    buf = band(noise(dur, seed), 400, 3000) * env_exp(dur, 6) * 0.5
    return fade(buf, 0.01, 0.08)


# ---------------------------------------------------------------------------
# Movement Foley
# ---------------------------------------------------------------------------

def jump_effort():
    dur = 0.34
    buf = band(noise(dur, 111), 300, 2600) * env_exp(dur, 7) * 0.28
    buf += 0.20 * sine(180, dur) * env_exp(dur, 8)
    return fade(buf, 0.01, 0.06)


def land(heavy=False):
    dur = 0.5 if heavy else 0.34
    buf = band(brown(dur, 121 if heavy else 122), 40, 600) * env_exp(dur, 9)
    buf += band(noise(dur, 123), 400, 3000) * env_exp(dur, 14) * 0.35
    if heavy:
        buf += 0.25 * sine(70, dur) * env_exp(dur, 8)
    return fade(buf, 0.004, 0.09)


def heavy_breath():
    dur = 1.1
    env = np.minimum(1, t(dur) / 0.10) * np.minimum(1, (dur - t(dur)) / 0.3)
    buf = band(noise(dur, 131), 300, 1800) * env * 0.30
    buf *= 0.6 + 0.4 * np.sin(2 * math.pi * 2.3 * t(dur))
    return fade(buf, 0.02, 0.12)


def pain(seed):
    dur = 0.55
    buf = 0.32 * sine(210, dur) * env_exp(dur, 5)
    buf += 0.18 * sine(310, dur) * env_exp(dur, 7)
    buf += band(noise(dur, seed), 300, 1500) * env_exp(dur, 6) * 0.10
    return fade(buf, 0.01, 0.1)


def swim(seed):
    dur = 0.6
    buf = band(noise(dur, seed), 350, 3200) * (0.4 + 0.6 * np.sin(2 * math.pi * 3.2 * t(dur))) * 0.28
    return fade(buf, 0.02, 0.12)


def crouch():
    dur = 0.4
    buf = band(noise(dur, 141), 300, 2400) * env_exp(dur, 8) * 0.16
    return fade(buf, 0.01, 0.05)


# ---------------------------------------------------------------------------
# Interaction Foley
# ---------------------------------------------------------------------------

def door():
    dur = 1.0
    buf = band(noise(dur, 151), 180, 1600) * np.minimum(1, t(dur) / 0.05) * 0.18
    creak = sine(220, dur) * (0.5 + 0.5 * np.sin(2 * math.pi * (4 + 12 * t(dur)) * t(dur))) * 0.05
    buf += creak * np.minimum(1, (dur - t(dur)) / 0.2)
    thud = band(brown(0.2, 152), 40, 300) * env_exp(0.2, 9)
    place(buf, thud * 0.5, 0.78)
    return fade(buf, 0.01, 0.12)


def station():
    dur = 0.7
    buf = np.zeros(int(SR * dur))
    for i, f in enumerate((880, 1320, 1760)):
        place(buf, 0.22 * sine(f, 0.12) * env_exp(0.12, 10), i * 0.14)
    place(buf, 0.10 * sine(440, 0.2) * env_exp(0.2, 6), 0.42)
    return fade(buf, 0.004, 0.08)


def craft():
    dur = 0.8
    buf = np.zeros(int(SR * dur))
    for i in range(3):
        hit = band(noise(0.08, 160 + i), 800, 5000) * env_exp(0.08, 16) * 0.30
        place(buf, hit, i * 0.16)
    place(buf, band(brown(0.3, 163), 60, 500) * env_exp(0.3, 7) * 0.4, 0.48)
    return fade(buf, 0.005, 0.08)


def equip():
    dur = 0.45
    buf = band(noise(dur, 171), 900, 6000) * env_exp(dur, 9) * 0.18
    buf += 0.12 * sine(320, dur) * env_exp(dur, 10)
    return fade(buf, 0.005, 0.06)


def crate():
    dur = 0.45
    buf = band(noise(dur, 181), 200, 1800) * env_exp(dur, 10) * 0.30
    buf += band(brown(dur, 182), 40, 300) * env_exp(dur, 8) * 0.3
    return fade(buf, 0.004, 0.08)


def save_feedback():
    dur = 0.5
    buf = np.zeros(int(SR * dur))
    for i, f in enumerate((660, 990)):
        place(buf, 0.20 * sine(f, 0.14) * env_exp(0.14, 9), i * 0.12)
    return fade(buf, 0.004, 0.08)


# ---------------------------------------------------------------------------
# Combat
# ---------------------------------------------------------------------------

def enemy_step(seed):
    dur = 0.22
    buf = band(brown(dur, seed), 50, 700) * env_exp(dur, 12) * 0.4
    buf += band(noise(dur, seed + 1), 500, 3200) * env_exp(dur, 16) * 0.18
    return fade(buf, 0.003, 0.05)


def warden_melee():
    dur = 0.55
    buf = band(noise(0.28, 191), 500, 5000) * env_exp(0.28, 9) * 0.35
    place(buf, band(brown(0.3, 192), 50, 400) * env_exp(0.3, 10) * 0.5, 0.20)
    return fade(buf, 0.005, 0.08)


def blocked():
    dur = 0.35
    buf = 0.30 * sine(1400, dur) * env_exp(dur, 12)
    buf += band(noise(dur, 201), 1200, 7000) * env_exp(dur, 14) * 0.25
    return fade(buf, 0.003, 0.06)


def victory():
    dur = 1.6
    buf = np.zeros(int(SR * dur))
    for i, f in enumerate((392.0, 523.25, 659.25)):
        place(buf, 0.16 * sine(f, 0.9) * env_exp(0.9, 2.4), i * 0.18)
    return fade(buf, 0.02, 0.5)


def disengage():
    dur = 0.8
    buf = np.zeros(int(SR * dur))
    for i, f in enumerate((523.25, 392.0)):
        place(buf, 0.12 * sine(f, 0.5) * env_exp(0.5, 3.0), i * 0.22)
    return fade(buf, 0.01, 0.3)


def player_death():
    dur = 2.2
    buf = 0.20 * sine(110, dur) * np.minimum(1, t(dur) / 0.2) * np.minimum(1, (dur - t(dur)) / 0.8)
    buf += 0.10 * sine(73.42, dur) * np.minimum(1, t(dur) / 0.4)
    buf += band(noise(dur, 211), 100, 900) * 0.06
    return fade(buf, 0.05, 0.9)


# ---------------------------------------------------------------------------
# Cinematic
# ---------------------------------------------------------------------------

def cine_transition():
    dur = 2.0
    buf = 0.16 * sine(55, dur) * np.minimum(1, t(dur) / 0.6) * np.minimum(1, (dur - t(dur)) / 0.8)
    buf += band(noise(dur, 221), 100, 2600) * 0.05 * np.minimum(1, t(dur) / 1.2)
    return fade(buf, 0.2, 0.6)


def cine_calm():
    dur = 10.0
    buf = np.zeros(int(SR * dur))
    for i, f in enumerate((146.83, 220.0, 293.66)):
        place(buf, 0.12 * sine(f, 8.0) * env_exp(8.0, 1.6), i * 0.5)
    return fade(buf, 1.2, 3.0)


def cine_tense():
    dur = 9.0
    buf = 0.14 * sine(49.0, dur) + 0.07 * sine(73.42, dur, 0.4)
    buf *= 0.7 + 0.3 * np.sin(2 * math.pi * 0.35 * t(dur))
    return fade(buf, 1.0, 2.0)


def credits_bed():
    dur = 14.0
    buf = np.zeros(int(SR * dur))
    for i, f in enumerate((110.0, 164.81, 220.0, 329.63)):
        place(buf, 0.10 * sine(f, 12.0) * env_exp(12.0, 1.2), i * 0.35)
    return fade(buf, 1.5, 4.0)


def main():
    # Ambience
    write("Ambience", "AMB_DayJungle", amb_day(), stereo=True)
    write("Ambience", "AMB_NightJungle", amb_night(), stereo=True)
    write("Ambience", "AMB_CoastWaves", amb_coast(), stereo=True)
    write("Ambience", "AMB_Stream", amb_stream(), stereo=True)
    write("Ambience", "AMB_Frogs", amb_frogs(), stereo=True)
    write("Ambience", "AMB_Insects", amb_insects(), stereo=True)
    write("Ambience", "AMB_Dread", amb_dread(), stereo=True)

    # Weather
    write("Weather", "WX_RainLoop", wx_rain(), stereo=True)
    write("Weather", "WX_StormLoop", wx_storm(), stereo=True)
    write("Weather", "WX_WindLoop", wx_wind(), stereo=True)

    # Wildlife
    for i, base in enumerate((2100, 2600, 3100), start=1):
        write("Wildlife", "WILD_Bird_" + str(i), bird(300 + i, base))
    for i in range(1, 3):
        write("Wildlife", "WILD_Goat_" + str(i), goat(320 + i))
    write("Wildlife", "WILD_Rat_1", rat(331))
    write("Wildlife", "WILD_Eel_1", eel(341))

    # Movement
    write("Foley", "FOLEY_Jump", jump_effort())
    write("Foley", "FOLEY_Land", land(False))
    write("Foley", "FOLEY_LandHeavy", land(True))
    write("Foley", "FOLEY_BreathHeavy", heavy_breath())
    write("Foley", "FOLEY_Pain_1", pain(351))
    write("Foley", "FOLEY_Pain_2", pain(352))
    write("Foley", "FOLEY_Swim_1", swim(361))
    write("Foley", "FOLEY_Swim_2", swim(362))
    write("Foley", "FOLEY_Crouch", crouch())

    # Interaction
    write("Foley", "FOLEY_Door", door())
    write("Foley", "FOLEY_Station", station())
    write("Foley", "FOLEY_Craft", craft())
    write("Foley", "FOLEY_Equip", equip())
    write("Foley", "FOLEY_Crate", crate())
    write("Foley", "FOLEY_Save", save_feedback())

    # Combat
    for i in range(1, 4):
        write("Combat", "SFX_EnemyFootstep_" + str(i), enemy_step(400 + i))
    write("Combat", "SFX_WardenMelee", warden_melee())
    write("Combat", "SFX_Blocked", blocked())
    write("Combat", "SFX_Victory", victory())
    write("Combat", "SFX_Disengage", disengage())
    write("Combat", "SFX_PlayerDeath", player_death())

    # Cinematic
    write("Cinematic", "CINE_Transition", cine_transition(), stereo=True)
    write("Cinematic", "CINE_Ending_Calm", cine_calm(), stereo=True)
    write("Cinematic", "CINE_Ending_Tense", cine_tense(), stereo=True)
    write("Cinematic", "CINE_Credits", credits_bed(), stereo=True)


if __name__ == "__main__":
    main()
