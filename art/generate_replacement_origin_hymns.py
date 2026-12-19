"""Original quiet piano arrangements of NORRIS and WOODWORTH.
Public-domain melody pitches referenced from HymnSite umh338/umh357 soprano.
No downloaded audio or accompaniment is used. Rendered instrument and backing are original.
"""
from pathlib import Path
import json, wave
import numpy as np
ROOT=Path(__file__).resolve().parents[1]
RATE=24000

def render(source,name,bpm,tonic):
 notes=json.loads((ROOT/'art'/source).read_text())[1]
 first=notes[0][0];end=max(t+d for t,p,d in notes)-first
 beat=60/bpm; length=int(((end+5)*beat)*RATE);out=np.zeros((length,2),np.float64)
 def piano(start,dur,pitch,volume,pan=0):
  start=int(start*RATE);t=np.arange(int((dur+1.4)*RATE))/RATE
  hz=440*2**((pitch-69)/12)
  env=(1-np.exp(-t*180))*np.exp(-t/(.65+dur*.22))*np.minimum(1,np.maximum(0,(dur+1.4-t)/.35))
  a=np.zeros_like(t)
  for k,g in [(1,1),(2,.32),(3,.13),(4,.045)]:a+=g*np.sin(2*np.pi*hz*k*t)*np.exp(-t*k*.16)
  a*=env*volume
  for delay,level in [(0,1),(.17,.16),(.31,.09)]:
   s=start+int(delay*RATE);n=min(len(a),length-s)
   if n>0:out[s:s+n,0]+=a[:n]*level*(.7-pan*.2);out[s:s+n,1]+=a[:n]*level*(.7+pan*.2)
 for t,p,d in notes:piano((t-first+.6)*beat,d*beat*.94,p,.21,.15)
 # Gentle broken triads, selected from tonic/subdominant/dominant by melodic fit.
 chords=[(tonic,[0,4,7]),(tonic+5,[0,4,7]),(tonic+7,[0,4,7])]
 for bar in np.arange(0,end,3):
  sounding=[p%12 for t,p,d in notes if bar<=t-first<bar+3]
  root,ints=max(chords,key=lambda c:sum(p in [(c[0]+x)%12 for x in c[1]] for p in sounding))
  if bar+3>=end:root,ints=chords[0]
  base=36+root%12
  for offset,p,g in [(0,base,.105),(.75,base+12,.06),(1.5,base+16,.05),(2.25,base+19,.045)]:piano((bar+offset+.6)*beat,2*beat,p,g,-.35)
 out*=.77/max(.77,float(np.max(np.abs(out))))
 out[-RATE:]*=np.linspace(1,0,RATE)[:,None]
 dest=ROOT/'Invisible Wars/Assets/Content/Resources/PrototypeAudio'/f'{name}.wav'
 with wave.open(str(dest),'wb') as w:w.setnchannels(2);w.setsampwidth(2);w.setframerate(RATE);w.writeframes((np.clip(out,-1,1)*32767).astype('<i2').tobytes())
 print(name,round(length/RATE,2),'seconds')
if __name__=='__main__':
 render('leads_hymn_notes.json','WhereHeLeadsMe',76,5)
 render('just_hymn_notes.json','JustAsIAm',68,2)
