"""Only the combat roll: sampled shoulder tumble, planted crouch, pivot and articulated sprint.
Blender 4.2 -b -P art/blender/archaeologist_travel_roll.py
The immutable RollSource contains the approved original skeleton/equipment. Unity owns ground translation.
"""
import bpy as b, math as m, sys
from pathlib import Path
from mathutils import Vector as V
base=Path(__file__).resolve().parent
sys.path.insert(0,str(base))
from planted_guard import hinge,key
assets=base.parents[1]/'Invisible Wars/Assets'
b.context.preferences.filepaths.save_version=0
def smooth(x):
 x=max(0,min(1,x));return x*x*(3-2*x)
def solve(a,c,pole,u=.48,v=.39):
 delta=c-a;length=max(.1001,min(u+v-.0001,delta.length));n=delta.normalized();k=(u*u-v*v+length*length)/(2*length)
 return a+n*k+(pole-n*pole.dot(n)).normalized()*m.sqrt(max(0,u*u-k*k))
for source in sorted((base/'ArchaeologistRollSource').glob('*.blend')):
 b.ops.wm.open_mainfile(filepath=str(source),use_scripts=False)
 s=b.context.scene;d=s.objects;root=d['Fighter root'];pelvis=d['Pelvis'];chest=d['Torso'];head=d['Head']
 animated=[o for o in d if o.animation_data]
 # Capture source poses before clearing curves. Roll finishes at .85, then boots plant by 1.05.
 poses=[]
 for i in range(40):
  t=i/20
  if t<.3:q=.16*smooth(t/.3)
  elif t<.85:q=.16+.66*smooth((t-.3)/.55)
  else:q=.82+.18*smooth((t-.85)/.2)
  frame=1+26*q;s.frame_set(int(frame),subframe=frame%1)
  poses.append({o:o.matrix_basis.copy() for o in animated})
 s.frame_set(1);rest={o:o.matrix_basis.copy() for o in d}
 for o in d:o.animation_data_clear()
 for i in range(40):
  t=i/20;s.frame_set(i+1)
  for o,mat in poses[i].items():o.matrix_basis=mat
  root.rotation_euler.z=rest[root].to_euler().z+m.pi*smooth((t-1.05)/.15)+m.pi*smooth((t-1.75)/.2)
  if t>=1.05:
   weight=smooth((t-1.05)/.15)*(1-smooth((t-1.75)/.2));cycle=(t-1.2)*m.tau*4
   pelvis.location=rest[pelvis].translation+V((0,0,-.12*weight+.035*weight*m.cos(cycle*2)))
   pelvis.rotation_euler=(0,0,0);chest.rotation_euler=(0,-.22*weight,0);head.rotation_euler=(0,.12*weight,0)
   for n,suffix in enumerate(('', '.001')):
    hip=d['Hip'+suffix];knee=d['Knee'+suffix];boot=d['Planted boot'+suffix]
    phase=cycle+n*m.pi
    boot.location=rest[boot].translation+V((-.34*m.cos(phase)*weight,0,.22*max(0,m.sin(phase))*weight))
    boot.rotation_euler=rest[boot].to_euler();boot.rotation_euler.y=.35*m.sin(phase)*weight
    a=pelvis.location+hip.location;ankle=boot.location+V((0,0,.14));mid=solve(a,ankle,V((-.1,-1,0)))
    hip.rotation_euler=V((0,0,-1)).rotation_difference((mid-a).normalized()).to_euler()
    knee.location=mid;knee.rotation_euler=hinge(mid,ankle,knee)
    arm=d[('Guard shoulder','Weapon shoulder')[n]];arm.rotation_euler=rest[arm].to_euler();arm.rotation_euler.y+=.6*m.cos(phase)*weight
    elbow=d[arm.name+' dodge elbow'];elbow.rotation_euler.y=-.85*weight
   satchel=d['Leather field satchel'];satchel.rotation_euler.y=.16*m.sin(cycle)*weight
  for o in set(animated+[root]):key(o)
 s.frame_start=1;s.frame_end=40;s.render.fps=20
 s.render.resolution_x=s.render.resolution_y=384;s.render.resolution_percentage=100
 b.ops.wm.save_as_mainfile(filepath=str(base/'ArchaeologistDodge'/source.name))
 for i in range(40):
  s.frame_set(i+1);s.render.filepath=str(assets/'Content/Resources/PrototypeArt/ArchaeologistDodge'/f'{source.stem}_{i:02}.png');b.ops.render.render(write_still=True)
 s.display.shading.color_type='OBJECT';s.display.shading.light='FLAT';s.display.shading.show_cavity=False;s.display.shading.show_shadows=False
 for o in d:
  if o.type=='MESH':o.color=(1,0,0,1) if o.name.startswith(('Braided leather','Whip grip','Belt clasp')) else (0,0,0,1)
 s.render.resolution_x=s.render.resolution_y=192
 for i in range(40):
  s.frame_set(i+1);s.render.filepath=str(assets/'Resources/FaithZones'/f'{source.stem}_{i:02}.png');b.ops.render.render(write_still=True)
 print('TRAVEL_ROLL',source.stem,40,flush=True)
