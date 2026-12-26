"""Stage Blender frames and original sound design. Input declaration.wav is local
Windows Speech Microsoft David Desktop, rate 2, 'The Lord rebuke thee!'."""
from pathlib import Path
import numpy as np
import shutil, wave
import struct

root=Path(__file__).resolve().parents[2]
stage=root/'work/minister-ward'
resources=root/'Invisible Wars/Assets/Content/Resources'
for book in ['LeatherBible','GiltBible']:
    for robe in ['', 'Vestment']:
        for clip,count in [('Shelter',5),('Declare',12)]:
            for i in range(count):
                file=stage/f'{book}{robe}{clip}_{i:02}.png'
                assert struct.unpack('>IIBB',file.read_bytes()[16:26])==(384,384,8,6)
                shutil.copyfile(file,resources/'PrototypeArt'/file.name)

rate=44100
def save(name,a):
    with wave.open(str(resources/'PrototypeAudio'/('Minister'+name+'.wav')),'wb') as f:
        f.setparams((1,2,rate,0,'NONE','NONE'))
        f.writeframes((a/np.max(abs(a))*26500).astype('<i2').tobytes())
with wave.open(str(stage/'declaration.wav')) as f:
    assert f.getnchannels()==1 and f.getsampwidth()==2
    a=np.frombuffer(f.readframes(f.getnframes()),'<i2').astype(float)
    a=a[np.where(abs(a)>90)[0][0]:np.where(abs(a)>90)[0][-1]+1]
    voice=np.interp(np.arange(0,len(a),.91*f.getframerate()/rate),np.arange(len(a)),a)
rng=np.random.default_rng(91)
def hall(a):
    result=np.pad(a,(0,rate//2))
    for k in rng.integers(1100,20000,80):
        result[k:k+len(a)]+=a*.086*np.exp(-k/8500)*rng.choice([-1,1])
    return result
save('Declaration',hall(voice))
t=np.arange(int(2.25*rate))/rate
def air(n):
    return np.convolve(rng.normal(size=t.size),np.ones(n)/np.sqrt(n),'same')
def puff(center,width):
    return np.exp(-((t-center)/width)**2)
wind=.12*air(170)*puff(.77,.48)
for i in range(5):
    wind+=.26*(air(6)-air(30))*puff(.12+i*.058,.014)
wind+=.23*np.sin(2*np.pi*78*t)*puff(.91,.38)+.42*air(46)*puff(1.31,.105)
u=np.maximum(t-1.4,0)
wind+=(u>0)*np.exp(-u*6)*(.73*air(88)+1.65*np.sin(2*np.pi*(49*u+2.1*(1-np.exp(-42*u)))))
save('Authority',hall(wind))
