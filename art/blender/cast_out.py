"""Blender 4.2 -b --factory-startup -P cast_out.py. Local articulated pig puppet."""
import bpy as b,math
from mathutils import Vector
from pathlib import Path
from math import sin,cos,pi
root=Path(__file__).resolve().parents[2]
out=root/'Invisible Wars/Assets/Content/Resources/PrototypeArt'
b.ops.wm.read_factory_settings(use_empty=True)
b.context.preferences.filepaths.save_version=0
s=b.context.scene
s.render.engine='CYCLES'
s.cycles.samples=64
s.cycles.use_denoising=False
s.render.film_transparent=True
s.render.resolution_x=s.render.resolution_y=256
s.render.resolution_percentage=100
s.view_settings.view_transform='Standard'
s.world=b.data.worlds.new('Skylight')
s.world.color=(.49,.45,.5)
def mat(name,rgb,glow=False):
 m=b.data.materials.new(name)
 m.diffuse_color=(*rgb,1)
 if glow:
  m.use_nodes=True
  p=m.node_tree.nodes.get('Principled BSDF')
  p.inputs['Emission Color'].default_value=(*rgb,1)
  p.inputs['Emission Strength'].default_value=3
 return m
rose=mat('Clay rose',(.74,.31,.20))
cream=mat('Wheat',(.95,.53,.32))
lip=mat('Coral',(.64,.15,.12))
dark=mat('Umber',(.062,.018,.026))
iris=mat('Possession',(.49,.033,1),True)
def joint(name,pos,parent=None):
 o=b.data.objects.new(name,None)
 s.collection.objects.link(o)
 o.parent=parent;o.location=pos
 return o
def part(name,p,pos,size,m,ang=0):
 b.ops.mesh.primitive_ico_sphere_add(subdivisions=2)
 o=b.context.object
 o.name=name;o.parent=p;o.location=pos;o.scale=size;o.rotation_euler.y=ang
 o.data.materials.append(m)
 return o
body=joint('Spine',(0,0,.65))
part('Barrel',body,(.08,0,0),(.89,.45,.48),rose)
part('Belly',body,(.04,0,-.14),(.74,.422,.38),cream)
head=joint('Neck',(-.57,0,.12),body)
part('Cheeks',head,(-.18,0,0),(.48,.435,.43),rose)
part('Muzzle',head,(-.48,0,-.07),(.28,.32,.235),cream)
part('Snout',head,(-.694,0,-.045),(.105,.253,.167),lip)
ears=[];eyes=[];legs=[]
for y in [-1,1]:
 part('Nostril',head,(-.79,y*.103,-.043),(.02,.047,.066),dark)
 part('Eye rim',head,(-.494,y*.31,.10),(.075,.065,.082),dark)
 eyes.append(part('Eye',head,(-.539,y*.348,.11),(.043,.039,.047),cream))
 ear=joint('Floppy ear',(-.14,y*.235,.29),head);ears.append(ear)
 part('Ear',ear,(-.06,y*.096,.13),(.121,.14,.225),rose,-.48)
 part('Inner ear',ear,(-.127,y*.107,.133),(.071,.125,.164),lip,-.48)
 for x in [-1,1]:
  hip=joint('Hip',(.08+.51*x,.256*y,-.13),body)
  part('Haunch',hip,(0,0,-.045),(.21,.18,.26),rose)
  shin=joint('Knee',(0,0,-.25),hip)
  part('Trotter',shin,(0,0,-.09),(.109,.119,.18),cream)
  part('Hoof',shin,(-.025,0,-.205),(.135,.117,.092),dark)
  legs.append((hip,shin,x,y))
for i in range(13):
 a=i*.47
 part('Curl',body,(.97+.114*sin(a),0,.235-.112*cos(a)),(.047,)*3,rose)
def look(o):
 o.rotation_euler=(Vector((-.10,0,.85))-o.location).to_track_quat('-Z','Y').to_euler()
b.ops.object.camera_add(location=(-4.8,-9,3.2))
cam=s.camera=b.context.object;look(cam)
cam.data.type='ORTHO';cam.data.ortho_scale=3.2
for loc,power in [((-4,-5,7),780),((2,3,4),570)]:
 b.ops.object.light_add(type='AREA',location=loc)
 o=b.context.object;o.data.energy=power;o.data.shape='DISK';o.data.size=4;look(o)
for clip,n in [('Run',10),('Bound',16),('Hit',5),('Free',6)]:
 for i in range(n):
  a=2*pi*i/n;run=clip=='Run';hit=clip=='Hit';bound=clip=='Bound'
  jolt=sin(pi*i/(n-1)) if hit or clip=='Free' else 0
  body.location.z=.65+(.085*abs(sin(a)) if run else -.029*(1+cos(a))-.065*jolt)
  head.rotation_euler=(.07*sin(a),.13*sin(a)-.53*jolt,.36*sin(a*4)*max(0,-cos(a)) if bound else 0)
  for eye in eyes:eye.data.materials[0]=iris if bound or hit else cream
  for k,e in enumerate(ears):e.rotation_euler.x=(-1)**k*(.48+.31*sin(a*2+.5)+.5*jolt)
  for hip,shin,x,y in legs:
   q=a+(pi if x*y>0 else 0)
   bend=.52*max(0,sin(q)) if run else .46*abs(cos(a*.5))+.28*jolt
   hip.rotation_euler.y=.65*cos(q) if run else x*bend
   shin.rotation_euler.y=-x*bend if run else -2*x*bend
  s.render.filepath=str(out/f'CastSwine{clip}_{i:02}.png')
  b.ops.render.render(write_still=True)
b.ops.wm.save_as_mainfile(filepath=str(Path(__file__).with_suffix('.blend')))
