"""Original deterministic creature cues; no external recordings. PCM16 mono, 44.1 kHz."""
from pathlib import Path
import math, random, wave, array

OUT = Path(__file__).resolve().parents[1] / 'Invisible Wars/Assets/Resources/DarknessAudio'
OUT.mkdir(parents=True, exist_ok=True)
RATE = 44100
for creature in ('UncleanSpirit', 'RoaringLion'):
    for cue, duration in {'Attack': .55, 'Pounce': .7, 'Roar': 1.3, 'Hit': .3, 'Defeat': 1.2}.items():
        rng = random.Random(creature + cue)
        samples, phase, low = [], 0.0, 0.0
        frog = creature == 'UncleanSpirit'
        for i in range(int(RATE * duration)):
            t = i / RATE
            u = t / duration
            envelope = min(1, t / .025) * min(1, (duration - t) / .12)
            envelope *= (1 - u) ** (.7 if cue != 'Roar' else .25)
            frequency = (105 if frog else 55) * (1 + .22 * math.sin(t * 13))
            if cue == 'Defeat': frequency *= 1.3 - .8 * u
            phase += 2 * math.pi * frequency / RATE
            noise = rng.uniform(-1, 1)
            low += .07 * (noise - low)
            growl = sum(math.sin(phase * n) / n for n in range(1, 9)) / 2
            pulse = .5 + .5 * math.sin(2 * math.pi * (8 if frog else 24) * t)
            signal = .65 * growl * (.35 + .65 * pulse) + 1.4 * low
            if cue in ('Attack', 'Pounce'):
                signal = .35 * signal + noise * math.sin(math.pi * u) ** 4 * .25
                signal += .45 * math.sin(2 * math.pi * 65 * t) * math.exp(-max(0, t - .28) * 30) * (t > .28)
            samples.append(signal * envelope)
        peak = max(abs(x) for x in samples)
        pcm = array.array('h', (round(x / peak * .72 * 32767) for x in samples))
        path = OUT / (creature + cue + '.wav')
        with wave.open(str(path), 'wb') as output:
            output.setparams((1, 2, RATE, len(pcm), 'NONE', 'not compressed'))
            output.writeframes(pcm.tobytes())
        assert abs(pcm[0]) < 10 and abs(pcm[-1]) < 10
        print(path.name, len(pcm), 'samples; peak <= 0.72')
