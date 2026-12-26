"""Input work/cast-out-command.wav from Microsoft David Desktop at rate 2.
Come out of the man, thou unclean spirit. Procedural snorts and release air."""
from pathlib import Path
import numpy as np, wave
root=Path(__file__).resolve().parents[2]
rate=44100
def write(name,x):
 with wave.open(str(root/'Invisible Wars/Assets/Content/Resources/PrototypeAudio'/('CastOut'+name+'.wav')),'wb') as f:
  f.setparams((1,2,rate,0,'NONE','NONE'))
  f.writeframes((x*26700/max(abs(x))).astype('<i2').tobytes())
rng=np.random.default_rng(528)
with wave.open(str(root/'work/cast-out-command.wav')) as f:
 x=np.frombuffer(f.readframes(f.getnframes()),'<i2').astype(float)
 x=np.interp(np.arange(0,len(x),.91*f.getframerate()/rate),np.arange(len(x)),x)
 x/=max(abs(x))
 y=np.pad(x,(0,rate//2))
 for k in rng.integers(1400,21000,80):
  y[k:k+len(x)]+=x*.086*np.exp(-k/8500)*rng.choice([-1,1])
 write('Command',y)
for name in ['Snort','Squeal','Rush']:
 t=np.arange(rate)/rate
 puff=lambda c,w:np.exp(-((t-c)/w)**2)
 air=lambda w:np.convolve(rng.normal(size=len(t)),np.ones(w)/np.sqrt(w),'same')
 z=air(29)
 if name=='Rush':
  y=(z+.3*air(6))*puff(.47,.21)+2*np.sin(2*np.pi*(106*t-41*t*t))*puff(.63,.11)
 else:
  high=name=='Squeal'
  freq=(160+550*puff(.32,.22) if high else 78+47*puff(.17,.09))+8*air(170)+13*np.sin(59*t)
  a=np.cumsum(freq)*2*np.pi/rate
  y=(np.sin(a)+.63*np.sin(2*a)+.41*np.sin(3*a)+z*(.24 if high else .93))*(puff(.32,.16) if high else puff(.17,.08)+.71*puff(.45,.09))
 write(name,y*np.minimum(1,np.minimum(t,1-t)*70))
