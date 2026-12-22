"""Reproducible quiet boot/cloth foley for physical evasions (no tonal wind effect)."""
from pathlib import Path
import math,random,wave,struct
out=Path(__file__).resolve().parents[1]/'Invisible Wars/Assets/Content/Resources/PrototypeAudio'
assert out.exists()
for name,seconds,cut in [('DodgeScuff',.22,.22),('DodgeCloth',.30,.08)]:
 rng=random.Random(431);rate=24000;filtered=0;data=[]
 for i in range(int(rate*seconds)):
  t=i/rate;u=t/seconds;filtered+=cut*(rng.uniform(-1,1)-filtered)
  envelope=math.sin(math.pi*u)**1.5
  value=(filtered*.65+math.sin(2*math.pi*92*t)*.045*math.exp(-u*9))*envelope
  data.append(struct.pack('<h',int(max(-1,min(1,value))*32767)))
 with wave.open(str(out/(name+'.wav')),'wb') as w:w.setnchannels(1);w.setsampwidth(2);w.setframerate(rate);w.writeframes(b''.join(data))
