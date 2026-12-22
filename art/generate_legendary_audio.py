"""Deterministic original wood/rope and celestial impact layers; no downloaded samples."""
from pathlib import Path
import math,random,struct,wave
out=Path(__file__).resolve().parents[1]/'Invisible Wars/Assets/Content/Resources/PrototypeAudio'
for name,duration in [('LogRelease',.9),('LogImpact',.48),('SpearSummon',1.5),('SpearLightning',.65),('SpearHum',1.2),('SpearLaunch',.9),('SpearDissipate',.8)]:
 rng=random.Random(481+len(name));rate=24000;low=0;data=[]
 for i in range(int(rate*duration)):
  t=i/rate;u=t/duration;noise=rng.uniform(-1,1);low+=.04*(noise-low)
  if name=='LogRelease':v=(math.sin(2*math.pi*(70*t+28*t*t))*.14+low*.8)*(1-u)+noise*.23*math.exp(-((t-.08)/.018)**2)
  elif name=='LogImpact':v=(math.sin(2*math.pi*71*t)*.42+low*1.8+noise*.15)*math.exp(-t*9)
  elif name=='SpearHum':v=sum(math.sin(2*math.pi*f*t) for f in [110,165,220])*.055*(.7+.3*math.sin(math.pi*u))+low*.2
  elif name=='SpearSummon':v=(low*.9+sum(math.sin(2*math.pi*f*t) for f in [110,165,220])*.055)*math.sin(math.pi*u)
  elif name=='SpearDissipate':v=(low*.6+math.sin(2*math.pi*(440*t-120*t*t))*.09)*(1-u)**2
  else:v=(low*1.7+noise*.20*math.exp(-t*18)+math.sin(2*math.pi*(53*t+25*t*t))*.25)*math.exp(-t*4)
  fade=min(1,t/.007,(duration-t)/.03);data.append(struct.pack('<h',int(max(-.95,min(.95,v*fade))*32767)))
 with wave.open(str(out/(name+'.wav')),'wb') as w:w.setnchannels(1);w.setsampwidth(2);w.setframerate(rate);w.writeframes(b''.join(data))
