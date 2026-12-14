"""Render the original Invisible Wars loops and short game sounds as PCM WAVs."""

from array import array
from math import exp, pi, sin
from pathlib import Path
from random import Random
import sys
import wave


RATE = 24000
TAU = 2 * pi
DESTINATION = (
    Path(__file__).resolve().parents[1] / "Invisible Wars" /
    "Assets" / "Content" / "Resources" / "PrototypeAudio"
)


def frequency(note):
    return 440 * 2 ** ((note - 69) / 12)


def output(name, channels, ceiling):
    peak = max(abs(sample) for channel in channels for sample in channel)
    gain = min(1.0, ceiling / max(peak, 0.001))
    frames = array("h", (round(sample * gain * 32767) for frame in zip(*channels) for sample in frame))
    if sys.byteorder != "little":
        frames.byteswap()
    with wave.open(str(DESTINATION / f"{name}.wav"), "wb") as stream:
        stream.setparams((len(channels), 2, RATE, 0, "NONE", "not compressed"))
        stream.writeframes(frames.tobytes())


def voice(kind, time, duration, hz, noise):
    phase = TAU * hz * time
    envelope = min(1.0, time / 0.013, (duration - time) / 0.075)
    if kind == "pluck":
        return envelope * exp(-5.4 * time) * (sin(phase) + 0.31 * sin(2 * phase) + 0.12 * sin(4 * phase))
    if kind == "reed":
        phase += 0.13 * sin(TAU * 4.5 * time)
        return envelope * min(1.0, time / 0.06) * (sin(phase) + 0.17 * sin(3 * phase))
    if kind == "bass":
        return envelope * exp(-2.2 * time) * (sin(phase) + 0.19 * sin(2 * phase))
    if kind == "brass":
        return envelope * exp(-0.9 * time) * (
            0.71 * sin(phase) + 0.28 * sin(2 * phase) + 0.19 * sin(3 * phase) + 0.11 * sin(5 * phase))
    if kind == "kick":
        return min(1.0, time / 0.003) * exp(-28 * time) * sin(TAU * (45 * time + 3.0 * (1 - exp(-30 * time))))
    if kind == "snare":
        return min(1.0, time / 0.003) * exp(-24 * time) * (0.75 * noise + 0.25 * sin(TAU * 163 * time))
    return min(1.0, time / 0.002) * exp(-73 * time) * noise


def render_music(name, bpm, chords, phrases, battle, boss=False):
    beat = 60 / bpm
    loop_samples = round(16 * 4 * beat * RATE)
    left = array("f", [0.0]) * loop_samples
    right = array("f", [0.0]) * loop_samples
    rng = Random(160 if battle else 27)

    def note(kind, when, length, pitch, gain, pan=0.0, echo=False):
        start = round(when * beat * RATE)
        duration = length * beat
        hz = frequency(pitch)
        for i in range(round(duration * RATE)):
            noise = rng.uniform(-1, 1) if kind in ("hat", "snare") else 0.0
            sample = gain * voice(kind, i / RATE, duration, hz, noise)
            index = (start + i) % loop_samples
            left[index] += sample * (0.72 - pan * 0.39)
            right[index] += sample * (0.72 + pan * 0.39)
            if echo:
                reflection = (index + round(0.31 * beat * RATE)) % loop_samples
                right[reflection] += 0.13 * sample
                reflection = (index + round(0.52 * beat * RATE)) % loop_samples
                left[reflection] += 0.09 * sample

    for bar in range(16):
        start = bar * 4
        chord = chords[bar % len(chords)]
        if boss:
            for step in range(16):
                degree = (0, 0, 0, 0, 2, 0, 1, 0)[step % 8]
                note("bass", start + step * 0.25, 0.24, chord[degree] - 12, 0.29 if step % 4 == 0 else 0.17)
                note("hat", start + step * 0.25, 0.20, 36, 0.095 if step % 2 == 0 else 0.047, 0.36)
            for offset in (0, 0.75, 1.5, 2, 2.75, 3.5):
                note("kick", start + offset, 0.34, 36, 0.42)
            for offset in ((1, 3, 3.5, 3.75) if bar % 4 == 3 else (1, 3)):
                note("snare", start + offset, 0.32, 36, 0.24, 0.11)
            for offset in (0, 1.5, 2.75):
                for pitch in chord:
                    note("brass", start + offset, 0.58, pitch, 0.11, -0.24)
        elif battle:
            for step, offset in enumerate((0, 0, 0, 0, 2, 0, 1, 2)):
                note("bass", start + step * 0.5, 0.42, chord[offset] - 12, 0.25 if step % 2 == 0 else 0.17)
            for offset in (0, 1.5, 2.5):
                note("kick", start + offset, 0.45, 36, 0.31)
            for offset in (1, 3):
                note("snare", start + offset, 0.42, 36, 0.18, 0.06)
            for step in range(8):
                note("hat", start + step * 0.5, 0.23, 36, 0.082 if step % 2 else 0.042, 0.37)
            for offset in (0.5, 2.0, 3.5):
                for pitch in chord:
                    note("pluck", start + offset, 0.48, pitch + 12, 0.081, -0.32)
        else:
            note("bass", start, 2.5, chord[0] - 12, 0.135, -0.12)
            note("pluck", start + 2.5, 1.26, chord[-1] - 12, 0.12, -0.17)
            for step, offset in enumerate((0, 2, 1, 3, 0, 2, 1, 2)):
                note("pluck", start + step * 0.5, 0.91, chord[offset], 0.145, -0.29, True)
            if bar % 2:
                note("hat", start + 2, 0.18, 36, 0.047, 0.35)

        for offset, pitch, length in phrases[bar % 8]:
            lead = "brass" if boss else "pluck" if battle else "reed"
            note(lead, start + offset, length, pitch, 0.20 if boss else 0.15 if battle else 0.12, 0.23, True)

    output(name, (left, right), 0.84)


def genesis_hymn():
    """Arrange Lewis E. Jones's 1899 public-domain melody for the Genesis map.

    Soprano transcribed from https://hymnary.org/tune/power_in_the_blood_jones
    and checked against the Timeless Truths score. All accompaniment is rendered here.
    """
    beat = 60 / 104
    count = round(64 * beat * RATE)
    left = array("f", [0.0]) * count
    right = array("f", [0.0]) * count

    # Pairs are MIDI pitch and beat length. Each bar starts on its own downbeat.
    opening = [(65, 1), (65, .5), (65, .5), (65, 1), (65, .5), (65, .5)]
    response = [(67, 1), (67, .5), (67, .5), (65, 1.5), (70, .5)]
    refrain = [(72, .5), (70, .5), (70, .5), (67, .5), (65, 1), (69, .75), (70, .25)]
    melody = [
        opening, response,
        [(69, 1), (72, .75), (71, .25), (72, 2)],
        [(70, 1), (74, .75), (73, .25), (74, 2)],
        opening, response,
        [(69, 1), (69, .75), (69, .25), (72, 1), (70, .5), (69, .5)],
        [(70, 3), (65, .5), (70, .5)],
        [(74, 2), (74, 2)], refrain,
        [(72, 3), (70, .75), (72, .25)],
        [(74, 3), (65, .5), (70, .5)],
        [(74, 2), (74, 2)], refrain,
        [(72, 1.5), (75, .5), (74, 1), (72, .75), (72, .25)],
        [(70, 3)],
    ]
    tonic = (46, 58, 62, 65)
    subdominant = (51, 58, 63, 67)
    dominant = (41, 57, 60, 65)
    harmony = [
        (tonic, tonic), (subdominant, tonic), (dominant, dominant), (tonic, tonic),
        (tonic, tonic), (subdominant, tonic), (dominant, dominant), (tonic, tonic),
        (tonic, tonic), (tonic, dominant), (dominant, dominant), (tonic, tonic),
        (tonic, tonic), (tonic, dominant), (dominant, dominant), (tonic, tonic),
    ]

    def play(kind, onset, length, pitch, level, pan=0, echo=False):
        start = round(onset * beat * RATE)
        duration = length * beat
        hz = frequency(pitch)
        for i in range(round(duration * RATE)):
            value = 0.62 * level * voice(kind, i / RATE, duration, hz, 0)
            index = (start + i) % count
            left[index] += value * (0.77 - pan * .34)
            right[index] += value * (0.77 + pan * .34)
            if echo:
                left[(index + 2071) % count] += value * .085
                right[(index + 3181) % count] += value * .12

    for bar, notes in enumerate(melody):
        onset = bar * 4
        for pitch, length in notes:
            play("reed", onset, length * .96, pitch, .25 if bar >= 8 else .23, .15, True)
            play("pluck", onset, min(length * .91, .8), pitch - 12, .12, -.27, True)
            onset += length
        for half, chord in enumerate(harmony[bar]):
            onset = bar * 4 + half * 2
            play("bass", onset, 1.84, chord[0], .20, -.05)
            for index, pitch in enumerate(chord[1:]):
                play("pluck", onset + index * .46, 1.04, pitch, .105, .30, True)
            if bar >= 8 and (bar != 15 or half == 0):
                play("pluck", onset + .72, .75, chord[2] + 12, .048, -.40, True)

    DESTINATION.mkdir(parents=True, exist_ok=True)
    output("GenesisPowerInTheBlood", (left, right), .76)


def effect(name, seconds, synth):
    rng = Random(name)
    samples = [synth(i / RATE, rng.uniform(-1, 1)) for i in range(round(seconds * RATE))]
    output(name, (samples,), 0.76)


def outcome_theme(name, seconds, melody, harmony):
    samples = array("f", [0.0]) * round(seconds * RATE)
    for kind, notes, gain in (("pluck", melody, 0.34), ("reed", harmony, 0.15)):
        for start, duration, pitch in notes:
            index = round(start * RATE)
            hz = frequency(pitch)
            for i in range(min(round(duration * RATE), len(samples) - index)):
                samples[index + i] += gain * voice(kind, i / RATE, duration, hz, 0.0)
    output(name, (samples,), 0.75)


def outcomes_and_dice():
    DESTINATION.mkdir(parents=True, exist_ok=True)
    outcome_theme("BattleVictory", 1.86,
                  [(0, 0.27, 62), (0.16, 0.27, 66), (0.32, 0.34, 69),
                   (0.54, 0.44, 74), (0.88, 0.86, 78)],
                  [(0.30, 0.65, 50), (0.54, 0.65, 57), (0.88, 0.96, 62), (0.88, 0.96, 69)])
    outcome_theme("BattleDefeat", 2.28,
                  [(0.03, 0.55, 65), (0.41, 0.52, 64), (0.79, 0.50, 60), (1.15, 1.05, 57)],
                  [(0.05, 0.85, 50), (0.79, 0.81, 48), (1.15, 1.10, 45), (1.15, 1.10, 52)])

    def dice_rattle(time, noise):
        accents = (0.015, 0.071, 0.133, 0.211, 0.30, 0.401, 0.505, 0.617)
        tick = 0.0
        for index, start in enumerate(accents):
            age = time - start
            if 0.0 <= age <= 0.07:
                color = 550 + index * 37
                tick += (1 - index * 0.078) * exp(-78 * age) * (
                    0.26 * noise + 0.18 * sin(TAU * color * age))
        return tick

    effect("DiceRattle", 0.72, dice_rattle)
    effect("DiceBounce", 0.09, lambda t, n: exp(-60 * t) *
           (0.27 * n + 0.19 * sin(TAU * 365 * t) + 0.12 * sin(TAU * 647 * t)))
    effect("DiceSettle", 0.15, lambda t, n: exp(-36 * t) *
           (0.28 * n + 0.28 * sin(TAU * 215 * t) + 0.11 * sin(TAU * 510 * t)))


def boss_theme():
    DESTINATION.mkdir(parents=True, exist_ok=True)
    render_music(
        "BossAssault", 162,
        [(45, 48, 52), (41, 45, 48), (43, 46, 50), (40, 44, 47)],
        [
            [(0, 69, 0.65), (0.75, 72, 0.5), (1.5, 76, 0.85), (2.75, 77, 0.65)],
            [(0, 76, 0.5), (0.75, 72, 0.65), (1.75, 69, 0.4), (2.5, 65, 0.8)],
            [(0, 67, 0.65), (0.75, 70, 0.55), (1.5, 74, 0.9), (2.75, 77, 0.7)],
            [(0, 76, 0.75), (1, 71, 0.5), (1.75, 68, 0.8), (3, 64, 0.45)],
            [(0, 69, 0.5), (0.75, 76, 0.65), (1.5, 81, 1.05), (3, 79, 0.6)],
            [(0, 77, 0.7), (1, 72, 0.6), (2.25, 69, 0.55), (3, 72, 0.6)],
            [(0, 74, 0.5), (0.75, 77, 0.55), (1.5, 82, 0.85), (3, 77, 0.65)],
            [(0, 76, 0.5), (0.75, 71, 0.6), (1.5, 68, 0.85), (2.75, 71, 0.65)],
        ], True, boss=True)


def fear_charge():
    def rise(time, noise):
        phase = TAU * (105 * time + 510 * time * time)
        envelope = min(1.0, time / 0.045, (0.48 - time) / 0.17)
        return envelope * (0.48 * sin(phase) + 0.16 * sin(phase * 1.49) +
                           0.12 * sin(phase * 2.03) + 0.024 * noise)
    effect("FearCharge", 0.48, rise)


def encounter_cues():
    def cue(time, noise, boss):
        duration = .65 if boss else .43
        onset = .19 if boss else .13
        rush = max(0.0, 1 - abs(time * 2 / onset - 1))
        sweep = .26 * rush * (sin(TAU * (175 * time + 2450 * time * time)) + .23 * noise)
        hit_time = max(0.0, time - onset)
        bass = 82 if boss else 117
        attack = min(1.0, hit_time / .012)
        impact = .55 * exp(-10 * hit_time) * sin(TAU * bass * hit_time)
        chime = exp(-8.0 * hit_time) * (.23 * sin(TAU * bass * 3 * hit_time) +
                                       .16 * sin(TAU * bass * 4.24 * hit_time))
        return (sweep + attack * (impact + chime)) * min(1.0, (duration - time) / .06)

    effect("EncounterCue", .43, lambda t, n: cue(t, n, False))
    effect("BossEncounterCue", .65, lambda t, n: cue(t, n, True))


def class_techniques():
    def accent(time, start, decay, hz, sweep=0):
        age = time - start
        if age < 0:
            return 0
        return min(1.0, age / 0.009) * exp(-decay * age) * sin(TAU * (hz * age + sweep * age * age))

    def strike(time, noise, start):
        age = time - start
        if age < 0:
            return 0
        return 0.35 * accent(time, start, 17, 510, -380) + 0.28 * noise * exp(-26 * age)

    def fire(time, noise):
        fall = accent(time, 0.06, 1.1, 670, -405)
        age = time - 0.55
        burst = 0 if age < 0 else exp(-9.0 * age) * (0.43 * noise + 0.51 * sin(TAU * 72 * age))
        return 0.30 * fall + burst

    effect("SwordOfTruth", 0.45, lambda t, n: strike(t, n, 0.03) + 0.25 * accent(t, 0.13, 7, 1060, 40))
    effect("ShieldOfFaith", 0.41, lambda t, n: 0.42 * accent(t, 0.02, 12, 315, -100) +
           0.31 * accent(t, 0.08, 9, 820) + 0.14 * n * exp(-31 * t))
    effect("SteadyMind", 0.57, lambda t, _: 0.41 * accent(t, 0.01, 8, 575) +
           0.27 * accent(t, 0.12, 7, 865) + 0.18 * accent(t, 0.23, 7, 1165))
    effect("ScripturalRebuke", 0.50, lambda t, n: 0.46 * accent(t, 0.03, 10, 220, 270) +
           0.32 * accent(t, 0.11, 13, 490, 190) + 0.13 * n * exp(-20 * t))
    effect("CallFireDown", 1.08, fire)
    effect("DoubleStrike", 0.61, lambda t, n: strike(t, n, 0.04) + strike(t, n, 0.27))
    effect("Fieldcraft", 0.38, lambda t, n: 0.49 * accent(t, 0.04, 21, 158) +
           0.26 * accent(t, 0.14, 24, 241) + 0.09 * n * exp(-15 * t))
    effect("ImprovedFieldcraft", 0.55, lambda t, n: 0.49 * accent(t, 0.03, 18, 144) +
           0.30 * accent(t, 0.15, 15, 237) + 0.29 * accent(t, 0.24, 10, 467) + 0.09 * n * exp(-12 * t))
    effect("DivineIntervention", 0.86, lambda t, _: 0.29 * accent(t, 0.04, 4, 392) +
           0.22 * accent(t, 0.14, 3.6, 494) + 0.20 * accent(t, 0.24, 3.1, 659) +
           0.23 * accent(t, 0.37, 4.5, 784))


def main():
    DESTINATION.mkdir(parents=True, exist_ok=True)
    render_music(
        "BoardTravel", 96,
        [(50, 57, 62, 65), (55, 59, 62, 67), (48, 55, 60, 64), (50, 57, 62, 65)],
        [
            [(1, 69, 1.5), (2.75, 72, 0.9)], [(0, 71, 1.7), (2.0, 67, 1.4)],
            [(0.5, 67, 0.95), (1.75, 69, 0.65), (2.75, 64, 1.2)], [(0.5, 65, 1.35), (2.0, 62, 1.65)],
            [(1, 65, 1.2), (2.5, 69, 1.3)], [(0, 71, 1.55), (2, 74, 1.75)],
            [(0.5, 72, 1.3), (2.25, 67, 1.25)], [(0.5, 65, 1.0), (2.0, 62, 1.65)],
        ], False)
    render_music(
        "BattleAction", 134,
        [(50, 53, 57), (46, 50, 53), (43, 46, 50), (45, 49, 52)],
        [
            [(0, 74, 0.55), (0.75, 77, 0.6), (1.75, 76, 0.55), (2.5, 74, 1.0)],
            [(0, 70, 1.0), (1.5, 74, 0.55), (2.5, 77, 0.6), (3.25, 76, 0.5)],
            [(0, 74, 0.6), (1, 70, 0.7), (2.25, 67, 0.7)],
            [(0.5, 69, 0.6), (1.5, 73, 0.50), (2.25, 76, 1.0)],
            [(0, 77, 0.7), (1, 81, 0.7), (2.25, 79, 0.65), (3, 77, 0.75)],
            [(0, 74, 1.0), (1.5, 70, 0.55), (2.25, 77, 0.95)],
            [(0.5, 79, 0.65), (1.5, 77, 0.65), (2.5, 74, 1.0)],
            [(0, 73, 0.7), (1.0, 76, 0.65), (2.0, 69, 1.0)],
        ], True)
    effect("TimerTick", 0.065, lambda t, _: 0.48 * min(1, t / 0.007) * exp(-77 * t) *
           (sin(TAU * 480 * t) + 0.10 * sin(TAU * 960 * t)))
    effect("SwordSwing", 0.20, lambda t, n: min(1, t / 0.027) * exp(-16 * t) *
           (0.43 * n + 0.21 * sin(TAU * (470 * t - 650 * t * t))))
    effect("StaffSwing", 0.21, lambda t, n: min(1, t / 0.014) * exp(-20 * t) *
           (0.40 * sin(TAU * 142 * t) + 0.14 * sin(TAU * 284 * t) + 0.09 * n))
    effect("WhipCrack", 0.18, lambda t, n: min(1, t / 0.004) * exp(-30 * t) *
           (0.58 * n + 0.17 * sin(TAU * 290 * t)))
    effect("BibleLightning", 0.29, lambda t, n: min(1, t / 0.011) * exp(-13 * t) *
           (0.29 * sin(TAU * (240 * t + 1490 * t * t)) + 0.16 * n + 0.13 * sin(TAU * 83 * t)))
    effect("BowShot", 0.24, lambda t, n: min(1, t / 0.006) * exp(-19 * t) *
           (0.45 * sin(TAU * 265 * t) + 0.12 * sin(TAU * 530 * t) + 0.11 * n))
    effect("HeavySwing", 0.26, lambda t, n: min(1, t / 0.022) * exp(-13 * t) *
           (0.31 * sin(TAU * (115 * t - 110 * t * t)) + 0.21 * n))
    effect("GuardImpact", 0.23, lambda t, n: min(1, t / 0.005) * exp(-18 * t) *
           (0.30 * sin(TAU * 711 * t) + 0.17 * sin(TAU * 1063 * t) + 0.13 * n))
    genesis_hymn()
    outcomes_and_dice()
    boss_theme()
    fear_charge()
    class_techniques()
    encounter_cues()


if __name__ == "__main__":
    if sys.argv[1:] == ["--outcomes"]:
        outcomes_and_dice()
    elif sys.argv[1:] == ["--genesis-hymn"]:
        genesis_hymn()
    elif sys.argv[1:] == ["--boss"]:
        boss_theme()
    elif sys.argv[1:] == ["--fear-charge"]:
        fear_charge()
    elif sys.argv[1:] == ["--class-techniques"]:
        class_techniques()
    elif sys.argv[1:] == ["--encounters"]:
        encounter_cues()
    else:
        main()
