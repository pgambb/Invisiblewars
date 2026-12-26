"""Run with Blender 4.2 -b --factory-startup --python tools/bake_exodus_pillars.py.
Periodic volume advection and orthographic ray integration. No scene or cache dependencies.
"""
import bpy
import numpy as np
from pathlib import Path

OUT = Path(__file__).resolve().parents[1] / "Invisible Wars/Assets/Resources"
W,H,N = 192,384,48
rng = np.random.default_rng(1419)
# Periodic fractal density field. A vertical cycle always traverses a whole volume.
size = 128
freq = np.fft.fftfreq(size)*size
power = sum(a*a for a in np.ix_(freq,freq,freq))
field = np.fft.ifftn(np.fft.fftn(rng.normal(size=power.shape)) *
                     (power+16)**-1.17).real
field = (field/field.std()).astype('f')
def sample(x,y,z):
    return field[(x*size).astype('i')%size,(y*size).astype('i')%size,(z*size).astype('i')%size]

def sat(x):
    return np.clip(x,0,1)

def render(t,fire):
    x=(np.arange(W,dtype='f')[None,:]+.5-W/2)/H
    y=(np.arange(H,dtype='f')[:,None]+.5)/H
    fog=np.zeros((H,W),'f')
    light=fog.copy()
    top=sat((y-.66)/.24)
    theta=2*np.pi*(t-y*(1.65 if fire else .6))
    radius=.079+.034*y+top**2*(.062 if fire else .087)
    for z in np.linspace(.22,-.22,40,dtype='f'):
        v=y-.11*z
        phase=theta+.44*np.sin(24*v-12.566*t)
        u=x-.017*np.sin(theta*2)-.021*np.cos(theta)*top
        a=u*np.cos(phase)+z*np.sin(phase)
        b=z*np.cos(phase)-u*np.sin(phase)
        rise=v*(.84 if fire else 1.43)-t
        n=sample(a*1.7+.52,rise,b*1.7+.54)
        detail=sample(3.8*u+.013*n,rise*2+.02*n,3.8*z+.015*n)
        r=np.sqrt(u*u+z*z)
        if fire:
            # Advect thin hot sheets through a pair of curling updrafts.
            strand=np.exp(-((a+.06)**2+(b+.025*np.cos(31*v))**2)*1340)
            d=1-r/radius+.31*n+.142*detail+.58*strand
            hot=sat(d-.12)**2
            fog+=hot*.22
            light+=strand*.085
        else:
            # Two staggered trains of buoyant lobes roll around the updraft.
            d=1-r/radius+.155*n+.07*detail
            for side in (-1,1):
                h=(v-.26*t+.033*side)*7.6923077
                row=np.floor(h+.5)
                spin=3.14159265*row+6.2831853*t+side*2.4
                puff=np.sqrt((u-side*radius*(.72+.22*np.cos(spin)))**2+
                             (z-.056-.039*np.sin(spin))**2+((h-row)*.13)**2)
                lobe=1-puff/(.064+.026*top+.01*np.cos(spin))+.09*n+.038*detail
                d=np.maximum(d,lobe)
            alpha=sat(d*2.6)*.58
            lit=sat(.34+2.87*z+u*1.35+.063*n+.038*detail)
            light=light*(1-alpha)+alpha*lit
            fog+=alpha*(1-fog)
    if fire:
        c=fog+light
        rgb=[sat(c*5+.52),sat(c*1.55+.16),sat(c*.84-.21)]
        opacity=sat(c*3.6)
    else:
        dy,dx=np.gradient(light)
        rim=(1-fog)*.66+sat(-dy*4+dx*2)*.37
        l=sat(light**1.25+rim)
        rgb=[.085+.91*l,.149+.85*l,.247+.75*l]
        opacity=fog
    opacity*=sat((y-.033)*26)*sat((.987-y)*11)*sat((.244-abs(x))*35)
    return np.stack([*rgb,opacity],axis=-1)

for name in ['ExodusFire','ExodusCloud']:
    atlas=np.zeros((6*H,8*W,4),'f')
    for f in range(N):
        row,col=divmod(f,8)
        atlas[row*H:(row+1)*H,col*W:(col+1)*W]=render(f/N,name=='ExodusFire')
        if f%8==0:print(name,f,flush=True)
    image=bpy.data.images.new(name,8*W,6*H,alpha=True)
    image.alpha_mode='CHANNEL_PACKED'
    image.colorspace_settings.name='Non-Color'
    image.pixels.foreach_set(atlas.ravel())
    image.filepath_raw=str(OUT/(name+'.png'))
    image.file_format='PNG'
    image.save()
    bpy.data.images.remove(image)
