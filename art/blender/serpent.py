"""Blender 4.2. Editable spline rig plus independent hood, body and staff layers for the UI renderer."""
import bpy as b, sys, math, wave, struct, random
from pathlib import Path
base=Path(__file__).resolve().parent
sys.path.insert(0,str(base))
from planted_guard import assets,out,V
folder=assets/'Serpent'
folder.mkdir(exist_ok=True)
for path in sorted(out.glob('*Staff*.blend')):
 b.ops.wm.open_mainfile(filepath=str(path),use_scripts=False)
 s=b.context.scene;s.frame_set(1)
 s.display.render_aa='8';s.render.resolution_x=s.render.resolution_y=384;s.render.resolution_percentage=100
 staff=s.objects['Staff between hands']
 pieces=set([staff]+list(staff.children_recursive))
 for side in ['Guard shoulder','Weapon shoulder']:
  s.objects[side].rotation_euler.x+=.12
 s.objects['Torso'].rotation_euler.x+=.09
 original={o:o.hide_render for o in s.objects}
 for part in ['Release','Rod']:
  for o in s.objects:
   if o.type=='MESH':o.hide_render=original[o] or (o in pieces)!=(part=='Rod')
  s.render.filepath=str(folder/(path.stem+part+'.png'));b.ops.render.render(write_still=True)
b.ops.wm.read_factory_settings(use_empty=True)
s=b.context.scene
s.render.engine='BLENDER_WORKBENCH';s.display.shading.light='STUDIO';s.display.shading.color_type='MATERIAL'
s.render.resolution_x=s.render.resolution_y=256;s.render.resolution_percentage=100
s.render.film_transparent=True;s.view_settings.view_transform='Standard'
b.ops.object.camera_add(location=(0,-8,0),rotation=(math.pi/2,0,0))
s.camera=b.context.object;s.camera.data.type='ORTHO';s.camera.data.ortho_scale=2.7
def mat(name,r,g,bl):
 m=b.data.materials.new(name);m.diffuse_color=(r,g,bl,1);return m
white=mat('Ivory',1,.98,.88);gold=mat('Gold',1,.54,.06);cream=mat('Belly',1,.81,.49)
dark=mat('Amber',.18,.055,.016);light=mat('Glint',1,1,1);mouth=mat('Gums',.42,.103,.044)
b.ops.object.empty_add();head=b.context.object;head.name='Hood control'
def ball(name,pos,scale,m,rot=0):
 b.ops.mesh.primitive_ico_sphere_add(subdivisions=2,location=pos)
 o=b.context.object;o.name=name;o.scale=scale;o.rotation_euler.y=rot;o.data.materials.append(m);o.parent=head
 return o
def tube(name,points,material,radius):
 c=b.data.curves.new(name,'CURVE');c.dimensions='3D';c.bevel_depth=radius;c.bevel_resolution=1;c.resolution_u=6
 line=c.splines.new('BEZIER');line.bezier_points.add(len(points)-1)
 for p,(x,y,z,w) in zip(line.bezier_points,points):
  p.co=(x,y,z);p.radius=w;p.handle_left_type=p.handle_right_type='AUTO'
 o=b.data.objects.new(name,c);s.collection.objects.link(o);c.materials.append(material)
 return o
for sign in [-1,1]:
 ball('Hood trim',(sign*.49,.19,.04),(.55,.21,1.07),gold,sign*.39)
 ball('Flared hood',(sign*.47,.15,.04),(.53,.25,1.04),white,sign*.39)
 for j in range(4):
  ball('Sunburst',(sign*(.74-.061*j),-.078,.42-.22*j),(.18,.034,.052),gold,sign*(-.47+.09*j))
ball('Neck',(0,0,-.39),(.4,.32,.85),white)
for j in range(5):ball('Scute',(0,-.29,-.37-.17*j),(.345-.024*j,.1,.125),cream)
ball('Jaw',(0,-.54,-.24),(.44,.49,.14),white)
ball('Mouth',(0,-.43,.015),(.46,.44,.32),mouth)
ball('Crown',(0,-.45,.59),(.678,.64,.49),white)
ball('Muzzle',(0,-.92,.36),(.48,.32,.217),white)
ball('Diadem',(0,-1.025,.79),(.105,.08,.215),gold)
for i in [-1,1]:
 for m,y,size in [(dark,-.91,.158),(gold,-.952,.128),(dark,-1.01,.048)]:
  ball('Eye',(i*.43,y,.61),(size,.095,.113),m,-i*.36)
 ball('Sparkle',(i*.395,-1.11,.65),(.032,.024,.032),light)
 ball('Brow',(i*.415,-.93,.79),(.265,.097,.091),white,-i*.42)
 ball('Nostril',(i*.22,-1.211,.37),(.046,.034,.06),dark)
 tube('Fang',[(i*.30,-1,.24,1),(i*.297,-1.06,.045,.64),(i*.225,-1,-.13,.03)],light,.084).parent=head
s.render.filepath=str(folder/'Cobra.png');b.ops.render.render(write_still=True)
head.hide_render=True
for o in head.children:o.hide_render=True
ball('Scale trim',(0,0,0),(1.26,1,1.21),gold)
ball('Scales',(0,-.16,.03),(1.18,1,1.12),white)
ball('Ventral',(0,-.43,-.63),(.95,.64,.46),cream)
ball('Diamond',(0,-1,.53),(.25,.15,.29),gold)
s.render.filepath=str(folder/'Scale.png');b.ops.render.render(write_still=True)
for o in list(head.children):
 if not o.hide_render:b.data.objects.remove(o,do_unlink=True)
 else:o.hide_render=False
head.hide_render=False
points=[(2*math.cos(i*math.pi/6),2*math.sin(i*math.pi/6),i*.16,min(1,.05+i/7)) for i in range(37)]
points.append((1.6,-1,7,1))
body=tube('Spine • animate curve points',points,white,.29)
head.location=points[-1][:3]
for frame,amount in [(1,0),(24,.55),(48,1),(60,.88),(68,1),(76,.88),(84,1),(92,.88),(100,1)]:
 for i,p in enumerate(body.data.splines[0].bezier_points):
  x,y,z,w=points[i];p.co=V((i*.30-9,math.sin(i*.67),0)).lerp(V((x,y,z)),amount)
  p.keyframe_insert('co',frame=frame)
 head.location=p.co;head.keyframe_insert('location',frame=frame)
s.frame_end=100;s.frame_set(48);s.camera.location=(0,-18,4);s.camera.data.ortho_scale=13
b.ops.wm.save_as_mainfile(filepath=str(base/'WhiteSerpent.blend'))
for name,duration in [('Call',3.94),('Miss',.86),('Insight',.6)]:
 rng=random.Random(2);buf=bytearray()
 for n in range(int(44100*duration)):
  t=n/44100;noise=rng.uniform(-1,1)
  def beat(start,hz,decay):
   u=t-start
   return 0 if u<0 else math.exp(-decay*u)*math.sin(math.tau*hz*u)
  if name=='Insight':v=.31*beat(0,880,6)+.29*beat(.085,1320,8)
  else:
   v=.6*beat(.19,241,31)+.31*beat(.19,113,18)+.18*beat(.23,994,7)
   if name=='Call':
    v+=noise*.13*math.exp(-((t-.65)/.19)**2)+.15*beat(1.18,74,3)
    for i,at in enumerate([1.86,2.18,2.55,2.99]):
     u=t-at
     if u>=0:v+=.62*beat(at,57 if i==3 else 168-18*i,9 if i==3 else 24)+.32*noise*math.exp(-u*29)
    v+=.16*beat(3.32,660,6)+.14*beat(3.49,990,8)
  buf+=struct.pack('<h',int(max(-1,min(1,v))*30000))
 with wave.open(str(folder/(name+'.wav')),'wb') as f:f.setparams((1,2,44100,0,'NONE','NONE'));f.writeframes(buf)
