"""Synthesize a layered throat call with shifting vowel formants and a small cavern tail."""
import numpy as np
from pathlib import Path
import wave
rng=np.random.default_rng(711)
sr=44100
t=np.arange(2*sr)/sr
mix=t*0
for i,pitch in enumerate([47,62,71,88,104]):
    u=np.maximum(0,t-i*.033)
    hz=pitch*(.83+.39*np.sin(np.minimum(u*3.25,4.3))+.036*np.sin(u*36+i)+.02*np.sin(91*u))
    phase=np.cumsum(hz)*2*np.pi/sr
    voice=0
    for n in range(1,53):
        f=n*hz
        gain=.45/n+np.exp(-((f-(315+149*np.sin(6*u+i*.19)))/84)**2)*.48
        gain+=.28*np.exp(-((f-(855+205*np.sin(8*u+i)))/135)**2)+.082*np.exp(-((f-1710)/230)**2)
        voice+=np.sin(n*phase+.22*n)*gain
    env=np.minimum(u*9,1)*np.clip((1.25-u)*3,0,1)*(.72+.28*np.sin(u*(110+i*3)+i))
    mix+=voice*env
mix=np.tanh(mix*.57)
for delay in [69,92,133,186,250]:
    k=int(sr*delay/1000)
    mix[k:]+=mix[:-k]*.146
samples=(mix/np.max(np.abs(mix))*28100).astype('<i2')
out=Path(__file__).resolve().parents[2]/'Invisible Wars/Assets/Resources/Siege/Chorus.wav'
with wave.open(str(out),'wb') as w:
    w.setparams((1,2,sr,0,'NONE','NONE'))
    w.writeframes(samples.tobytes())
