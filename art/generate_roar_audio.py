"""Original local synthesis for the three escalating challenge hits and the Fear roar."""
import math,random,wave,array
from pathlib import Path
root=Path(__file__).resolve().parents[1]/'Invisible Wars/Assets/Content/Resources/PrototypeAudio'
rate=44100
rng=random.Random(822)
def save(name,seconds,fn):
 data=[fn(i/rate) for i in range(round(seconds*rate))]
 peak=max(abs(x) for x in data)
 pcm=array.array('h',(round(x/max(1,peak/.88)*32767) for x in data))
 with wave.open(str(root/(name+'.wav')),'wb') as w:
  w.setnchannels(1);w.setsampwidth(2);w.setframerate(rate);w.writeframes(pcm.tobytes())
 print(name,seconds,'seconds; peak',min(peak,.88))
save('RoarChallenge',.24,lambda t:min(1,t/.002)*(sum(math.sin(math.tau*f*t)*math.exp(-d*t)*a for f,d,a in [(410,22,.26),(883,29,.19),(1463,38,.11)])+.26*rng.uniform(-1,1)*math.exp(-65*t)))
save('RoarGround',.28,lambda t:min(1,t/.003)*(.5*math.sin(math.tau*(83*t-28*t*t))*math.exp(-19*t)+.3*rng.uniform(-1,1)*math.exp(-35*t)))
filtered=0
def roar(t):
 global filtered
 filtered=.91*filtered+.09*rng.uniform(-1,1)
 gate=min(1,t/.055)*min(1,max(0,(1.15-t)/.23))
 phase=math.tau*(102*t-24*t*t)+.36*math.sin(math.tau*21*t)
 throat=sum(math.sin(phase*h)*a for h,a in [(1,.34),(2,.16),(3,.10),(5,.05)])
 growl=math.tanh(2.1*(throat+filtered*.8))
 breath=filtered*(.5+.3*math.sin(math.tau*8*t))
 return gate*(.60*growl+.35*breath)
save('ProvokingRoar',1.15,roar)
