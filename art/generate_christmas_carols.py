"""Original instrumental board arrangements. Each row pairs a chord with MIDI pitch:beats."""
from generate_board_hymns import arrange


def render(name, bpm, lead, style, score):
    melody, harmony = [], []
    for phrase in score.strip().splitlines():
        chord, *notes = phrase.split()
        harmony.append((chord,))
        bar = []
        for token in notes:
            pitch, _, beats = token.partition(":")
            bar.append((int(pitch), float(beats or 1)))
        melody.append(bar)
    arrange(name, melody, harmony, bpm, lead, style)


if __name__ == "__main__":
    render("ChristmasJoy", 96, "horn", "camp", """
C 72:2 71:1.5 69:.5
C 67:3 65
G 64:2 62:2
C 60:3 67
C 69:3 69 71:3 71
C 72:4
C 72 72 71 69 67 67:.75 65:.25 64
C 72 72 71 69 67 67:.75 65:.25 64
C 64 64 64 64:.5 65:.5 67:2
F 65 64 62 62 62 62:.5 64:.5 65:2
G 64 62 60 72:2 69
C 67 65 64:2 65
G 64 62:2
C 60:4
""")
    render("ChristmasManger", 98, "felt", "canaan", """
G 67
C 72:1.5 72:.5 71 69:2 69
F 67 65 64 62:2
G 67 67:1.5 65:.5 64
C 62 64 62 60:2
G 67
C 72:1.5 72:.5 71 69:2 69
F 67 65 64 62:2
G 67 65:1.5 64:.5 62
C 64 62 60 60:3
""")
    render("ChristmasFaithful", 100, "horn", "ark", """
C 60 60:2 55 60
G 62:2 55:2
C 64 62 64 65 64:2
G 62 60
C 60:2 59 57
G 59 60 62 64 59:2 57 55:3
C 67 65 64 65 64:2 62 60
G 59 57 55 60 62:2 64:2
C 60 60 59 60 62 60:2 55
C 64 64 62 64 65 64:2 60
F 65 64 65 67 65:2 64 62
C 60:2 65
G 64 62:2
C 60:4
""")
    render("ChristmasSilentNight", 86, "flute", "night", """
C 67:1.5 69:.5 67 64:3
C 67:1.5 69:.5 67 64:3
G 74:2 74 71:3
C 72:2 72 67:3
F 69:2 69 72:1.5 71:.5 69
C 67:1.5 69:.5 67 64:3
F 69:2 69 72:1.5 71:.5 69
C 67:1.5 69:.5 67 64:3
G 74:2 74 77:1.5 74:.5 71
C 72:3 76:3
C 72 67 64
G 67:1.5 65:.5 62
C 60:6
""")
    render("ChristmasNoel", 94, "flute", "canaan", """
C 64:.5 62:.5 60:1.5 62:.5 64
F 65 67:2
Am 69 71 72
G 71:2 69
C 67:2 69 71 72
G 71 69 67
F 69 67 65
C 64:3
C 64:.5 62:.5 60:1.5 62:.5 64
F 65 67:2
Am 69 71 72
G 71:2 69
C 67:2 69 71 72
G 71 69 67
F 69 67 65
C 64:3
C 64:.5 62:.5 60:1.5 62:.5 64
F 65 67:2
C 72 71 69 67:3
F 69 71 72
G 71 69 67
F 65 64 62
C 60:3
""")
    render("ChristmasKings", 84, "reed", "night", """
Am 64:2 62 60:2 57
Am 59 60 59 57:3
Am 64:2 62 60:2 57
Am 59 60 59 57:3
C 60:2 60 62:2 62
C 64:2 64 67 65 64
Em 62 64 62
Am 60:2 59 57:3
G 62:2 65
C 64:2 64 64 62 64 67:2 64
F 65:2 65 65 64 65 69:2 65
C 67 65 64 62 64 65
C 64 62 60
G 62:2 67
C 64:2 62 60:3
""")
    render("ChristmasDeck", 108, "felt", "camp", """
C 67:1.5 65:.5 64 62 60 62 64 60
G 62:.5 64:.5 65:.5 62:.5 64:1.5 62:.5
C 60 59 60:2
C 67:1.5 65:.5 64 62 60 62 64 60
G 62:.5 64:.5 65:.5 62:.5 64:1.5 62:.5
C 60 59 60:2
G 62:1.5 64:.5 65 62
C 64:1.5 65:.5 67 62
C 64:.5 66:.5 67 69:.5 71:.5 72
G 71 69 67:2
C 67:1.5 65:.5 64 62 60 62 64 60
F 69:.5 69:.5 69:.5 69:.5 67:1.5 65:.5
C 64 62 60:2
""")

