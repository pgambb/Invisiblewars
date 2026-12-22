"""Flurry finisher and rising anticipation cue, derived locally without changing existing audio."""
import wave,math,random,array
from pathlib import Path
root=Path(__file__).resolve().parents[1]/'Invisible Wars/Assets/Content/Resources/PrototypeAudio'
rate=44100
rng=random.Random(197)
def save(name,seconds,fn):
 data=array.array('h',(int(max(-.94,min(.94,fn(i/rate)))*32767) for i in range(round(seconds*rate))))
 with wave.open(str(root/(name+'.wav')),'wb') as w:w.setnchannels(1);w.setsampwidth(2);w.setframerate(rate);w.writeframes(data.tobytes())
save('FlurryFinish',.48,lambda t:(.57*math.sin(math.tau*(72*t-24*t*t))+.33*rng.uniform(-1,1)*math.exp(-35*t))*math.exp(-11*t)*min(1,t/.002))
save('FlurryRise',.35,lambda t:.24*math.sin(math.tau*(90*t+260*t*t))*math.sin(math.pi*t/.35)**2)
