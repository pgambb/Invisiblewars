import numpy as np, wave
rng=np.random.default_rng(412)
sr=48000
mix=np.zeros(round(2.4*sr))
def layer(start,d,level,center,width,attack,tail,modes=()):
 k=round(sr*start)
 t=np.arange(len(mix[k:k+round(d*sr)]))/sr
 f=np.fft.rfftfreq(len(t),1/sr)
 def band(c,w):
  y=np.fft.irfft(np.fft.rfft(rng.normal(size=len(t)))*np.exp(-.5*((f-c)/w)**2),len(t))
  return y/(y.std()+1e-6)
 y=band(center,width)
 for c,w,g in modes:y+=g*band(c,w)
 mix[k:k+len(t)]+=level*y*np.minimum(1,t/attack)*np.exp(-t/tail)*np.minimum(1,(t[-1]-t)/.015)
layer(.306,.35,.31,146,27,.002,.072,[(430,56,.56),(830,84,.23)])
layer(.308,.09,.24,2300,1100,.0006,.011)
for j in range(12):
 layer(.473+j*.041,.123,.048+rng.random()*.048,1850+rng.random()*1440,1100,.031,.036,[(920,340,.44)])
for j in range(10):
 c=228+j*23
 layer(.42+j*.081,.94-j*.081,.019+j*.003,c,14,.084,.27,[(2*c,11,.76),(3*c,27,.36),(5*c,37,.19)])
for j in range(7):layer(1.45+j*.024,.14,.05+j*.021,1750-204*j,780-j*100,.025,.05)
layer(1.632,.67,.51,84,28,.002,.145,[(168,26,.51),(334,88,.18)])
layer(1.632,.3,.28,1120,750,.001,.032)
for j in range(5):layer(1.71+j*.041,.51,.034,670+j*329,9,.055,.22,[(2600+j*135,21,.3)])
with wave.open('Word.wav','wb') as w:
 w.setparams((1,2,sr,0,'NONE','NONE'));w.writeframes((np.tanh(mix*1.5)*30200).astype('<i2').tobytes())
