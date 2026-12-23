"""Deterministic original Cleave sound layers; standard-library PCM synthesis."""
import math, random, struct, wave
from pathlib import Path
root=Path(__file__).resolve().parents[1]/'Invisible Wars/Assets/Content/Resources/PrototypeAudio'
rate=44100
for name,duration in [('Plant',.3),('Whistle',.13),('Crack',.17),('Impact',.28),('Decay',.48)]:
 rng=random.Random(617);samples=[];low=0
 for i in range(int(rate*duration)):
  t=i/rate;u=t/duration;n=rng.uniform(-1,1);low=.85*low+.15*n
  if name=='Plant':
   value=.55*math.sin(math.tau*105*t)*math.exp(-t*30)+.3*n*math.exp(-t*65)+.16*math.sin(math.tau*(700*t+1800*t*t))*math.sin(math.pi*u)**2
  elif name=='Whistle':
   value=(.48*(n-low)+.28*math.sin(math.tau*(1400*t+9000*t*t)))*math.sin(math.pi*u)**1.5
  elif name=='Crack':
   value=(.66*(n-low)*math.exp(-t*64)+.32*math.sin(math.tau*240*t)*math.exp(-t*24))*(1-math.exp(-t*3000))
  elif name=='Impact':
   value=(.7*math.sin(math.tau*(84*t-35*t*t))+.2*low)*math.exp(-t*17)*(1-math.exp(-t*700))
  else:
   value=sum(math.sin(math.tau*f*t)*a for f,a in [(1760,.27),(2351,.19),(3523,.12),(4705,.08)])*math.exp(-t*9)*(1-math.exp(-t*150))
  samples.append(value*min(1,(duration-t)/.01))
 peak=max(abs(x) for x in samples);gain=.75/max(.75,peak)
 with wave.open(str(root/('Cleave'+name+'.wav')),'wb') as f:
  f.setnchannels(1);f.setsampwidth(2);f.setframerate(rate);f.writeframes(b''.join(struct.pack('<h',round(x*gain*32767)) for x in samples))
 print(name,len(samples),round(peak*gain,3))
