"""Render campaign travel hymns as original stereo WAV arrangements."""

from array import array
from math import exp, sin, sqrt
from random import Random

from generate_prototype_audio import DESTINATION, RATE, TAU, frequency, output, voice


# Notes are (MIDI pitch, quarter-note beats); 0 is a rest. The melody and tune
# references are public domain. Orchestration, timing and accompaniment are new.
# MELITA (Dykes, 1861), checked against Hymns Ancient and Modern (1869), no. 222.
MELITA = [
    [(60, 1)],
    [(64, 1.5), (64, .5), (67, 1), (67, 1)],
    [(69, 1), (69, 1), (67, 1), (67, 1)],
    [(72, 1), (74, 1), (71, 1), (67, 1)],
    [(67, 1), (66, 1), (67, 1), (62, 1)],
    [(65, 1.5), (65, .5), (64, 1), (64, 1)],
    [(67, 1.5), (67, .5), (66, 1), (71, 1)],
    [(67, 1), (66, 1), (64, 1), (69, 1)],
    [(67, 1), (66, 1), (64, 1), (64, 1)],
    [(64, 1.5), (64, .5), (65, 1), (65, 1)],
    [(66, 1.5), (66, .5), (67, 1), (67, 1)],
    [(67, 1), (69, 1), (67, 1), (64, 1)],
    [(62, 1.5), (60, .5), (60, 2)],
]
MELITA_HARMONY = [
    ("C",), ("C", "C"), ("F", "C"), ("Am", "D7", "G", "G"),
    ("D7", "G"), ("G7", "C"), ("A7", "A7", "D", "B7"),
    ("Em", "Am"), ("B7", "Em"), ("C7", "F"), ("D7", "G"),
    ("C", "C"), ("G7", "C"),
]

# PROMISES (Carter, 1886), verse and refrain. Soprano checked against the
# Timeless Truths public-domain score. B-flat is retained from that edition.
PROMISES_OPEN = [(65, .75), (65, .25), (65, .75), (67, .25),
                 (65, .75), (63, .25), (62, .75), (63, .25)]
PROMISES_REPLY = [(65, 1), (70, 1), (70, 2)]
PROMISES = [
    PROMISES_OPEN, PROMISES_REPLY,
    [(67, .75), (67, .25), (67, .75), (69, .25),
     (70, .75), (70, .25), (69, .75), (67, .25)],
    [(67, 1), (65, 1), (65, 2)],
    PROMISES_OPEN, PROMISES_REPLY,
    [(74, .75), (74, .25), (70, .75), (70, .25),
     (72, .75), (72, .25), (69, .75), (69, .25)],
    [(70, 4)],
    [(74, 2), (70, 2)], [(67, 2), (70, 2)],
    [(72, .75), (72, .25), (72, .75), (72, .25),
     (72, .75), (72, .25), (70, .75), (72, .25)],
    [(74, 1), (70, 1), (67, 1), (70, 1)],
    [(74, 2), (70, 2)], [(67, 2), (75, 1.5), (72, .5)],
    [(70, .75), (70, .25), (70, .75), (72, .25),
     (74, .75), (74, .25), (72, .75), (72, .25)],
    [(70, 4)],
]
PROMISES_HARMONY = [
    ("Bb", "Bb"), ("Bb", "Bb"), ("Eb", "Eb"), ("Eb", "Bb"),
    ("Bb", "Bb"), ("Bb", "Bb"), ("Bb", "F7"), ("Bb", "Bb"),
    ("Bb", "Bb"), ("Eb", "Bb"), ("F", "F7"), ("Bb", "Eb", "Eb", "Bb"),
    ("Bb", "Bb"), ("Eb", "Eb"), ("Bb", "F7"), ("Bb", "Bb"),
]

# BETHANY (Mason, 1856). Soprano in 6/4, from Mason's 1859 setting in
# The Sabbath Hymn and Tune Book, public-domain Open Hymnal transcription.
BETHANY_OPEN = [(71, 3), (69, 2), (67, 1)]
BETHANY_REPLY = [(67, 2), (64, 1), (64, 3)]
BETHANY_CLOSE = [(62, 2), (67, 1), (66, 2), (69, 1)]
BETHANY = [
    BETHANY_OPEN, BETHANY_REPLY, [(62, 3), (67, 2), (71, 1)], [(69, 5), (0, 1)],
    BETHANY_OPEN, BETHANY_REPLY, BETHANY_CLOSE, [(67, 5), (0, 1)],
    [(74, 3), (76, 2), (74, 1)], [(74, 2), (71, 1), (74, 3)],
    [(74, 3), (76, 2), (74, 1)], [(74, 2), (71, 1), (69, 3)],
    BETHANY_OPEN, BETHANY_REPLY, BETHANY_CLOSE, [(67, 5), (0, 1)],
]
BETHANY_HARMONY = [
    ("G", "D7"), ("C", "C"), ("G", "G"), ("D", "D"),
    ("G", "D7"), ("C", "C"), ("G", "D7"), ("G", "G"),
    ("G", "C"), ("G", "G"), ("G", "C"), ("D", "D7"),
    ("G", "D7"), ("C", "C"), ("G", "D7"), ("G", "G"),
]

# FAITHFULNESS (Runyan, 1923), verse and refrain, in E-flat.
# Melody from the Open Hymnal transcription of Victorious Revival Songs (1925), no. 70.
FAITHFULNESS = [
    [(67, 1), (67, 1), (67, 1)],
    [(67, 1.5), (65, 0.5), (65, 1)],
    [(68, 1), (68, 1), (68, 1)],
    [(68, 1), (67, 2)],
    [(72, 1), (74, 1), (72, 1)],
    [(70, 1.5), (68, 0.5), (67, 1)],
    [(65, 1), (67, 1), (69, 1)],
    [(70, 3)],
    [(70, 1), (72, 1), (74, 1)],
    [(75, 1.5), (74, 0.5), (72, 1)],
    [(70, 1), (68, 1), (67, 1)],
    [(67, 1), (65, 2)],
    [(72, 1), (74, 1), (75, 1)],
    [(75, 1.5), (70, 0.5), (70, 1)],
    [(67, 1), (67, 1), (65, 1)],
    [(63, 3)],
    [(70, 1), (70, 1), (65, 1)],
    [(68, 0.75), (67, 0.25), (67, 2)],
    [(72, 1), (72, 1), (67, 1)],
    [(70, 0.75), (68, 0.25), (68, 2)],
    [(70, 1), (72, 1), (74, 1)],
    [(75, 1), (70, 1), (72, 1)],
    [(74, 1), (75, 1), (72, 1)],
    [(70, 3)],
    [(70, 1), (72, 1), (74, 1)],
    [(75, 1.5), (74, 0.5), (72, 1)],
    [(70, 1), (68, 1), (67, 1)],
    [(67, 1), (65, 1), (0, 1)],
    [(72, 1), (74, 1), (75, 1)],
    [(75, 1.5), (70, 0.5), (70, 1)],
    [(67, 1), (68, 1), (62, 1)],
    [(63, 3)],
]
FAITHFULNESS_HARMONY = [
    ("Eb",), ("Ab",), ("Bb7",), ("Eb",), ("Ab",), ("Eb",), ("F7",), ("Bb",),
    ("Bb7",), ("Eb",), ("Eb",), ("Ab",), ("F7",), ("Eb",), ("Bb7",), ("Eb",),
    ("Bb",), ("Eb",), ("C7",), ("Fm",), ("Bb7",), ("Eb",), ("F7",), ("Bb",),
    ("Bb7",), ("Eb",), ("Eb",), ("Ab",), ("F7",), ("Eb",), ("Bb7",), ("Eb",),
]

# Bass followed by the three upper voices used in the new backing.
VOICINGS = {
    "C": (36, 48, 55, 64), "C7": (36, 46, 52, 55),
    "D": (38, 50, 57, 66), "D7": (38, 48, 54, 57),
    "Eb": (39, 51, 58, 67), "Em": (40, 47, 52, 55),
    "F": (41, 48, 53, 57), "F7": (41, 51, 57, 60),
    "G": (43, 50, 55, 59), "G7": (43, 53, 59, 62),
    "Am": (45, 48, 52, 57), "A7": (45, 49, 55, 57),
    "Bb": (46, 53, 58, 62), "B7": (47, 51, 54, 57),
    "Ab": (44, 48, 51, 56), "Bb7": (46, 50, 53, 56),
    "Fm": (41, 48, 53, 56),
}


def travel_voice(kind, time, duration, hz, noise):
    phase = TAU * hz * time
    if kind == "cello":
        bow = min(1, time / .11, (duration - time) / .16)
        vibrato = .14 * sin(TAU * 4.7 * time) * min(1, time / .42)
        angle = phase + vibrato
        return bow * (.57 * sin(angle) + .28 * sin(2 * angle) +
                      .19 * sin(3 * angle) + .09 * sin(4 * angle) + .04 * sin(6 * angle))
    if kind == "horn":
        bend = .11 * sin(TAU * 4.2 * time) * min(1, time / .35)
        envelope = min(1, time / .075, (duration - time) / .095)
        return envelope * (.78 * sin(phase + bend) + .23 * sin(2 * phase) + .09 * sin(3 * phase))
    if kind == "flute":
        bend = .19 * sin(TAU * 4.5 * time) * min(1, time / .55)
        envelope = min(1, time / .065, (duration - time) / .10)
        return envelope * (.92 * sin(phase + bend) + .11 * sin(2 * phase + bend) + .015 * noise)
    if kind == "strings":
        envelope = min(1, time / .21, (duration - time) / .24)
        return envelope * (.56 * sin(phase) + .24 * sin(phase * 1.002) +
                           .12 * sin(phase * 1.997) + .055 * sin(3 * phase))
    if kind == "felt":
        envelope = min(1, time / .008, (duration - time) / .12)
        return envelope * exp(-2.35 * time) * (
            sin(phase) + .21 * exp(-3 * time) * sin(2 * phase) + .075 * sin(3 * phase))
    if kind == "drum":
        return min(1, time / .024) * exp(-11 * time) * (.68 * sin(TAU * 59 * time) + .06 * noise)
    return voice(kind, time, duration, hz, noise)


def arrange(name, melody, harmony, bpm, lead, style):
    beat = 60 / bpm
    assert len(melody) == len(harmony)
    # Fractional-beat pickup and a quiet tail before Unity wraps the clip.
    duration = (sum(length for bar in melody for _, length in bar) + 1.8) * beat
    samples = round(duration * RATE)
    left = array("f", [0.0]) * samples
    right = array("f", [0.0]) * samples
    rng = Random(name)

    def note(kind, start, length, pitch, gain, pan=0, room=0):
        offset = round(start * beat * RATE)
        seconds = length * beat
        hz = frequency(pitch)
        level_l = gain * sqrt((1 - pan) / 2)
        level_r = gain * sqrt((1 + pan) / 2)
        for i in range(round(seconds * RATE)):
            index = offset + i
            if index >= samples:
                break
            noise = rng.uniform(-1, 1) if kind in ("flute", "drum") else 0
            value = travel_voice(kind, i / RATE, seconds, hz, noise)
            left[index] += value * level_l
            right[index] += value * level_r
            if room:
                if index + 2473 < samples:
                    right[index + 2473] += value * level_l * room
                if index + 3599 < samples:
                    left[index + 3599] += value * level_r * room * .67

    bar_start = .32
    for bar, (phrase, changes) in enumerate(zip(melody, harmony)):
        beats = sum(length for _, length in phrase)
        cursor = bar_start
        refrain = bar >= 8  # PROMISES has an explicit verse/refrain split.
        swell = .90 + .10 * min(1, bar / (len(melody) - 2))
        for pitch, length in phrase:
            if pitch:
                note(lead, cursor, length * .98, pitch, .29 * swell, .07, .16)
                if style == "camp" and refrain:
                    note("felt", cursor + .012, min(length, .8), pitch + 12, .085, -.25, .12)
            cursor += length

        span = beats / len(changes)
        for step, chord in enumerate(changes):
            root, *upper = VOICINGS[chord]
            onset = bar_start + step * span
            if style == "farewell":
                note("felt", onset, span * 1.12, root, .19, -.26, .21)
                for i, pitch in enumerate(upper):
                    offset = span * (.23, .51, .74)[i]
                    note("felt", onset + offset, span - offset + .55, pitch,
                         (.095, .08, .065)[i], -.16 + i * .09, .20)
            elif style == "ark":
                note("strings", onset, span * 1.09, root, .18, -.16, .10)
                for i, pitch in enumerate(upper):
                    note("strings", onset + .04 * i, span, pitch, .059 + swell * .015, -.32 + i * .29, .17)
                if bar in (4, 6, 7, 8, 9, 10, 11) and step == 0:
                    note("drum", onset, .72, root, .14 if bar >= 8 else .075, -.08)
            elif style == "camp":
                note("bass", onset, span * .91, root, .15, -.08)
                if span >= 1.5:
                    note("bass", onset + span * .62, span * .36, root + 7, .08, -.08)
                for i in range(max(1, round(span * 2))):
                    pitch = upper[(0, 2, 1, 2)[i % 4]]
                    note("pluck", onset + i * .5, .9, pitch, .18 if i == 0 else .12, -.35 + i % 3 * .26, .13)
                if refrain:
                    for i, pitch in enumerate(upper):
                        note("strings", onset, span, pitch, .055, -.23 + i * .23, .14)
            elif style == "canaan":
                note("strings", onset, span * 1.06, root, .135, -.12, .13)
                for i, pitch in enumerate(upper):
                    note("felt", onset + i * span / 3, span * .91, pitch, .11, -.27 + i * .26, .16)
                    if bar >= 16:
                        note("strings", onset + .03 * i, span * 1.06, pitch, .042, -.26 + i * .26, .16)
            else:
                note("strings", onset, span * 1.10, root + 12, .11, -.19, .16)
                for i, pitch in enumerate(upper):
                    note("felt", onset + i * span / 3, span * .80, pitch + (12 if i == 2 else 0),
                         .122 if i == 0 else .074, -.33 + i * .32, .20)
                if bar >= 8 and step == 0:
                    note("strings", onset, beats * .93, upper[0], .06, .20, .18)
        bar_start += beats

    level = {"farewell": .90, "ark": .81, "camp": 1.0, "night": .76, "canaan": .83}[style]
    fade_samples = round(.28 * RATE)
    for index in range(samples):
        gain = level * min(1.0, (samples - 1 - index) / fade_samples)
        left[index] *= gain
        right[index] *= gain
    output(name, (left, right), .74)


# DAYTON (Lorenz, 1876). Soprano transcribed from the G-major score at
# https://www.smallchurchmusic.com/Score_PDF/TellItToJesus-Dayton.pdf
def arrange_exodus():
    opening = [(67, 1), (71, 1), (71, 1), (69, 1)]
    reply = [(67, .75), (69, .25), (67, .5), (64, .5), (62, 1), (67, 1)]
    call = [(69, 1), (69, .75), (71, .25), (69, 1), (62, 1)]
    answer = [(71, 1), (71, .75), (72, .25), (71, 1), (67, 1)]
    cadence = [(69, 1), (69, .75), (71, .25), (69, 1), (62, .5), (69, .5)]
    melody = [opening, reply, call, answer, opening, reply, cadence, [(67, 4)],
              call, answer, [(72, 1), (72, .5), (72, .5), (71, 1), (69, .5), (67, .5)],
              [(69, 4)], opening, reply, cadence, [(67, 4)]]
    harmony = [("G",), ("C", "G"), ("D7",), ("G",), ("G",), ("C", "G"),
               ("D7",), ("G",), ("D7",), ("G",), ("C", "A7"), ("D",),
               ("G",), ("C", "G"), ("D7",), ("G",)]
    arrange("MosesTellItToJesus", melody, harmony, 96, "flute", "canaan")


def arrange_canaan():
    arrange("JosephGreatIsThyFaithfulness", FAITHFULNESS, FAITHFULNESS_HARMONY, 86, "felt", "canaan")


def arrange_wilderness():
    # PROMISED LAND, the McIntosh setting. Melody checked against the public-domain
    # score at https://www.mobilehymns.org/PDF/On_Jordans_Stormy_Banks_I_Stand.pdf
    opening = [(65,.5),(67,.5)]
    rise = [(69,1),(69,1),(69,.5),(70,.5),(72,1)]
    reply = [(70,1),(70,1),(70,.5),(69,.5),(67,1)]
    closing = [[(69,.5),(67,.5)],[(65,1),(65,.5),(67,.5),(69,1),(70,1)],
               [(72,1),(77,1),(72,1),(72,.5),(70,.5)],
               [(69,1),(69,.5),(65,.5),(67,1),(67,1)],[(65,3)]]
    verse = [opening,rise,reply,rise,[(67,3)]] + closing
    bound = [(69,1),(69,.75),(69,.25),(69,.5),(70,.5),(72,1)]
    refrain = [opening,bound,[(70,1),(72,.5),(70,.5),(69,1),(67,.5),(67,.5)],bound,[(67,3)]] + closing
    chords = [("F",),("F",),("Bb","C7"),("F",),("C",),("F",),("F","Bb"),
              ("F",),("F","C7"),("F",)]
    arrange("WildernessStormyBanks",verse+refrain,chords*2,118,"flute","camp")
    arrange_nebo()


def arrange_nebo():
    # RESTORATION, Southern Harmony (1835), in E minor. A BETHANY
    # interlude recalls the journey before "I will arise" returns.
    # https://hymnary.org/tune/restoration_southernharmony
    opening = [
        [(64,1),(67,1),(64,1),(62,.5),(64,.5)],
        [(67,1),(67,1),(64,.5),(62,.5),(59,1)],
        [(62,1),(62,1),(64,1),(62,.5),(64,.5)],
        [(67,1),(69,1),(71,2)],
    ]
    response = [
        [(71,1),(74,1),(71,.5),(69,.5),(67,1)],
        [(69,1),(71,1),(67,.5),(64,.5),(62,1)],
        [(64,1.5),(67,.5),(64,.5),(62,.5),(59,.5),(57,.5)],
        [(59,1),(62,1),(64,2)],
    ]
    refrain = [
        [(64,1),(67,.5),(67,.5),(64,1),(62,.5),(64,.5)],
        opening[1],
        [(62,1),(62,.5),(62,.5),(64,1),(62,.5),(64,.5)],
        opening[3],
    ] + response
    verse_chords = [("Em",),("C","Em"),("D",),("C","B7"),
                   ("Em","G"),("D","C"),("Em","Am"),("B7","Em")]
    refrain_chords = [("Em","C"),("G","Em"),("D",),("C","B7")] + verse_chords[4:]
    interlude = BETHANY[:8]
    melody = opening + response + refrain + interlude + refrain
    chords = verse_chords + refrain_chords + BETHANY_HARMONY[:8] + refrain_chords
    arrange("WildernessNeboRefrain", melody, chords, 86, "felt", "farewell")


def main():
    arrange_wilderness()
    DESTINATION.mkdir(parents=True, exist_ok=True)
    arrange("NoahEternalFatherStrongToSave", MELITA, MELITA_HARMONY, 70, "horn", "ark")
    arrange("AbrahamStandingOnThePromises", PROMISES, PROMISES_HARMONY, 92, "pluck", "camp")
    arrange("JacobNearerMyGodToThee", BETHANY, BETHANY_HARMONY, 132, "flute", "night")
    arrange_canaan()
    arrange_exodus()


if __name__ == "__main__":
    main()
