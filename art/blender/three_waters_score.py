"""Synthesize the looping Red Sea sub-boss cue, Three Waters (original music)."""
from pathlib import Path
import numpy as np
import wave
rate=32000
beat=60/112
length=round(64*beat*rate)
mix=np.zeros(length)
def voice(start,duration,midi,volume,kind):
    t=np.arange(round(duration*beat*rate))/rate
    freq=440*2**((midi-69)/12)
    phase=2*np.pi*freq*t
    env=np.minimum(1,t/(.015 if kind!="horn" else .08))*np.minimum(1,(t[-1]-t)/.08)
    if kind=="drum":
        signal=np.sin(2*np.pi*(45*t+2.7*(1-np.exp(-15*t))))*np.exp(-8*t)
    elif kind=="bell":
        signal=(np.sin(phase)+.45*np.sin(phase*2.98))*np.exp(-5*t)
    elif kind=="horn":
        signal=sum(np.sin(phase*n)/n for n in range(1,6))*.68
    else:
        signal=(np.sin(phase)+.32*np.sin(phase*2)+.17*np.sin(phase*3))*np.exp(-1.6*t)
    ids=(round(start*beat*rate)+np.arange(len(t)))%length
    mix[ids]+=signal*env*volume
roots=[38,38,34,36,38,41,36,33,38,34,41,36,43,38,33,33]
for bar,root in enumerate(roots):
    start=bar*4
    for step,interval in enumerate((0,7,12,7,3,7,10,7)):
        voice(start+step/2,.48,root+interval,.18,"strings")
    for step in (0,1.5,3): voice(start+step,.75,35,.39,"drum")
    voice(start,2.75,root+12,.22,"horn")
    voice(start+3,.9,root+19,.16,"horn")
    for step,interval in ((.5,19),(2.5,22)):voice(start+step,1.2,root+interval,.12,"bell")
mix+=.10*np.roll(mix,round(.24*rate))
path=Path(__file__).resolve().parents[2]/"Invisible Wars/Assets/Content/Resources/PrototypeAudio/ThreeWaters.wav"
with wave.open(str(path),"wb") as out:
    out.setparams((1,2,rate,0,"NONE",""))
    out.writeframes((mix*(27500/max(abs(mix)))).astype("<i2").tobytes())


t = np.arange(round(rate * .52)) / rate
phase = 2*np.pi*np.cumsum(165*np.exp(-3*t)+36)/rate
croak = np.tanh(2*np.sin(phase)) * (.55+.45*np.sin(2*np.pi*28*t)) * np.sin(np.pi*t/.52)**2
with wave.open(str(path.with_name("SpiritCroak.wav")), "wb") as out:
    out.setparams((1,2,rate,0,"NONE",""))
    out.writeframes((croak*19000).astype("<i2").tobytes())
