"""Scholar invocation. Animate each approved Guard rig in place at 30 fps."""
from pathlib import Path
import bpy as b,sys,math
from mathutils import Vector as V,Euler
base=Path(__file__).resolve().parents[1]
home=Path.cwd()
out=home/'Frames'
out.mkdir(exist_ok=True)
def ease(t,a,z):
 x=max(0,min(1,(t-a)/(z-a)));return x*x*(3-2*x)
def pulse(t,a,p,z):return ease(t,a,p)-ease(t,p,z)
def rot(o,a,c):
 o.rotation_euler=V((0,0,-1)).rotation_difference((c-a).normalized()).to_euler('XYZ',o.rotation_euler)
def joint(a,c,pole,u,v):
 h=c-a;l=h.length;n=h.normalized();d=(u*u-v*v+l*l)/(2*l)
 return a+n*d+(pole-n*pole.dot(n)).normalized()*max(.0008,u*u-d*d)**.5
def key(o):
 for prop in ('location','rotation_euler','scale'):o.keyframe_insert(data_path=prop)
def setup(name):
 b.ops.wm.open_mainfile(filepath=str(base/'Guard'/(name+'.blend')),use_scripts=False)
 s=b.context.scene;s.frame_set(1);s.frame_start=1;s.frame_end=73
 r=s.render;r.fps=30;r.resolution_percentage=100;r.resolution_x=r.resolution_y=448;r.image_settings.compression=18
 s.display.render_aa='8';r.film_transparent=True
 b.context.preferences.filepaths.save_version=0
 for o in s.objects:o.animation_data_clear()
 return s,s.objects
def bake(name):
 s,d=setup(name);p=d['Pelvis'];tor=d['Torso'];head=d['Head'];staff=d['Staff between hands']
 rest={o:o.matrix_basis.copy() for o in s.objects}
 fingers=[o for o in d['Glove'].children if o.name.startswith(('Finger','Thumb'))]
 for i in range(73):
  t=i/30;s.frame_set(i+1)
  load=pulse(t,0,.13,.30);down=pulse(t,.13,.31,.66);active=ease(t,0,.32)-ease(t,2.06,2.4)
  read=ease(t,.26,.68)-ease(t,1.04,1.32)
  cast=ease(t,1.02,1.32)-ease(t,1.77,2.29)
  wave=pulse(t,1.31,1.49,1.87)
  lift=pulse(t,2.06,2.22,2.4)
  p.location=rest[p].translation+V((-.065*cast,-.017*cast,.032*load-.102*down-.026*cast))
  tor.rotation_euler=V(rest[tor].to_euler())+V((.117*down+.055*read,-.096*cast+.039*wave,-.235*cast+.071*load))
  head.rotation_euler=V(rest[head].to_euler())+V((.18*read-.065*cast,.016*cast,-.25*cast-.08*active))
  staff.rotation_euler=(0,-.27*(1-active)-.047*active,0)
  staff.location=V((.34+.09*active,-.52-.065*active,.23*load+.117*lift))+staff.rotation_euler.to_matrix()@V((0,0,.82))
  for sign,k in [(-1,''),(1,'.001')]:
   hip=d['Hip'+k];knee=d['Knee'+k];shoe=d['Planted boot'+k]
   a=hip.location+p.location;c=shoe.location+V((0,0,.14));mid=joint(a,c,V((.49*sign,-1,0)),.48,.39)
   rot(hip,a,mid);knee.location=mid;rot(knee,mid,c);key(hip);key(knee)
   arm=d['Guard shoulder' if sign<0 else 'Weapon shoulder'];lower=d[arm.name+' elbow'];hand=d['Glove'+k]
   grip=staff.location+staff.rotation_euler.to_matrix()@V((0,0,(.47 if sign<0 else .048)+.01*active-.005))
   c=tor.matrix_basis.inverted()@(grip-p.location)
   if sign<0:
    c=c.lerp(V((-.22,-.395,.533)),ease(t,.11,.47)-ease(t,2.06,2.4))
    c=c.lerp(V((-1.078+.073*wave,-.615,.677+.048*wave)),cast)
   a=arm.location;mid=joint(a,c,V((sign*.72,.08,-.55)),.47,.47)
   rot(arm,a,mid);lower.location=mid;rot(lower,mid,c);hand.location=c
   arm.scale.z=(mid-a).length/.30;lower.scale.z=(mid-c).length/.28
   hand.rotation_euler=V(rest[hand].to_euler())+V((.24*read,-.17*read+.36*cast,-.77*cast)) if sign<0 else V(rest[hand].to_euler())+V((0,.20*active,0))
   for o in (arm,lower,hand):key(o)
  for j,f in enumerate(fingers):
   ext=(ease(t,1.04+j*.018,1.25+j*.018)-ease(t,1.82,2.18))
   f.location=rest[f].translation+V((-.107,-.006,.016*(j-1.8)))*ext
   f.scale.x=1+.61*ext
   f.rotation_euler=V(rest[f].to_euler())+V((0,(j-1.7)*.106*ext,-.43*ext));key(f)
  for o in (p,tor,staff,head):key(o)
 b.ops.wm.save_as_mainfile(filepath=str(home/(name+'Word.blend')),copy=True)
 for i in range(73):
  s.frame_set(i+1);s.render.filepath=str(out/f'{name}{i:02}.png');b.ops.render.render(write_still=True)
if __name__=='__main__':
 for name in ['OakStaff','BandedStaff']:
  for k in ['','Mantle','Pack','MantlePack']:bake(name+k)
