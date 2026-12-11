"""Render The First Gate and its three original scene cues for Unity."""

from array import array
from math import sin
from random import Random

from generate_prototype_audio import RATE, TAU, frequency, output, voice


def stereo(seconds):
    return tuple(array("f", [0.0]) * round(seconds * RATE) for _ in range(2))


def layer(mix, start, duration, sound, gain, pan=0):
    start_sample = round(start * RATE)
    for index in range(round(duration * RATE)):
        value = sound(index / RATE, duration) * gain
        position = (start_sample + index) % len(mix[0])
        mix[0][position] += value * (1 - pan)
        mix[1][position] += value * (1 + pan)


def pad(note):
    hz = frequency(note)

    def sound(time, duration):
        envelope = sin(TAU * 0.5 * time / duration) ** 2
        phase = TAU * hz * time
        flutter = sin(TAU * 0.19 * time)
        return envelope * (sin(phase) + 0.22 * sin(2 * phase + flutter)
                           + 0.12 * sin(3.004 * phase) + 0.07 * sin(4.013 * phase))

    return sound


def bell(note):
    hz = frequency(note)
    return lambda time, duration: voice("pluck", time, duration, hz, 0)


def wind():
    random = Random(47)
    level = 0

    def sound(time, duration):
        nonlocal level
        level += 0.046 * (random.uniform(-1, 1) - level)
        return 4 * level * sin(TAU * 0.5 * time / duration) ** 2

    return sound


def render_score():
    measure = 4.0
    chords = (
        (45, 57, 60, 64, 71), (41, 53, 60, 64, 67), (36, 55, 60, 64, 67), (43, 55, 59, 62, 69),
        (45, 57, 60, 64, 72), (41, 53, 60, 64, 69), (38, 57, 62, 65, 69), (40, 56, 59, 64, 71),
    )
    mix = stereo(measure * len(chords))
    for index, chord in enumerate(chords):
        start = index * measure
        for note, pan in zip(chord, (0, -0.35, 0.25, -0.18, 0.39)):
            layer(mix, start - 1, 6, pad(note), 0.065 if note == chord[0] else 0.042, pan)
        for beat in (0, 2):
            layer(mix, start + beat, 0.9, bell(chord[0] - 12), 0.09)
        for beat, note in ((0.5, chord[3]), (1.75, chord[4]), (3, chord[2] + 12)):
            layer(mix, start + beat, 1.3, bell(note), 0.045, -0.32)
            layer(mix, start + beat + 0.31, 1.3, bell(note), 0.016, 0.46)
    output("TheFirstGate", mix, 0.58)


def render_cues():
    gate = stereo(3.4)
    for index, note in enumerate((57, 64, 69, 71, 76)):
        layer(gate, 0.18 + 0.2 * index, 2.3, pad(note), 0.11, (index - 2) * 0.24)
        layer(gate, 0.2 + 0.2 * index, 1.2, bell(note + 12), 0.08)
    output("IntroGate", gate, 0.54)

    interference = stereo(3.5)
    for index, note in enumerate((83, 76, 70)):
        chime = bell(note)

        def reverse(time, duration, sample=chime):
            return sample(duration - time, duration)

        layer(interference, index * 0.18, 1.45, reverse, 0.10, (index - 1) * 0.42)
    layer(interference, 1.07, 2.35, pad(39), 0.24)
    layer(interference, 1.17, 2.22, pad(46), 0.065, -0.37)
    output("IntroInterference", interference, 0.54)

    arrival = stereo(6.0)
    layer(arrival, 0, 6, wind(), 0.19, -0.22)
    for index, note in enumerate((57, 64, 69, 72, 69)):
        start = 0.85 + 0.44 * index
        layer(arrival, start, 1.5, bell(note), 0.19, 0.18)
        layer(arrival, start + 0.21, 1.5, bell(note), 0.045, -0.38)
    output("IntroArrival", arrival, 0.54)


if __name__ == "__main__":
    render_score()
    render_cues()
