from pathlib import Path
import sys,math
sys.path.insert(0,str(Path(__file__).parent))
from cast import *
from mathutils import Matrix as M
def bakehit(name):
 s,d=setup(name);tor=d.get('Torso') or d['Chest'];p=d['Pelvis']
 rest={o:o.matrix_basis.copy() for o in s.objects}
 for i in range(20):
  s.frame_set(i+1);t=i/19
  k=pulse(t,0,.29,.92);wind=pulse(t,.06,.39,1);leg=pulse(t,.06,.42,1)
  p.location=rest[p].translation+V((.088*leg,.09*leg,-.082*leg))
  tor.rotation_euler=V(rest[tor].to_euler())+V((-.36*k,.20*k,.24*k))
  h=d['Head'];h.rotation_euler=V(rest[h].to_euler())+V((-.25*wind,.04*wind,-.23*wind))
  for sign,u in [(-1,''),(1,'.001')]:
   hip=d['Hip'+u];knee=d['Knee'+u]
   a=hip.location+p.location
   shin=rest[knee];ankle=shin.translation+shin.to_3x3()@V((0,0,-.39))
   mid=joint(a,ankle,V((sign*.45,-1,0)),.48,.39)
   kk=leg**.4
   new=rest[knee].translation.lerp(mid,kk)
   knee.location=new;rot(knee,new,ankle)
   rot(hip,a,new);key(knee);key(hip)
   arm=d['Weapon shoulder' if u else 'Guard shoulder']
   arm.rotation_euler=V(rest[arm].to_euler())+V((-.53*wind,sign*.39*wind,sign*.21*k));key(arm)
  for o in (tor,p,h):key(o)
 finish(s,'BoardWarrior' if name=='Warrior' else name)
def finish(s,label):
 s.frame_start=1;s.frame_end=20;s.frame_set(1);s.render.fps=30
 s.render.resolution_percentage=100;s.render.resolution_x=s.render.resolution_y=384
 s.display.render_aa='8';s.render.film_transparent=True
 b.ops.wm.save_as_mainfile(filepath=str(home/(label+'Response.blend')),copy=True)
 for i in range(20):
  s.frame_set(i+1);s.render.filepath=str(out/f'Hit{label}{i:02}.png');b.ops.render.render(write_still=True)
def wings(name):
 b.ops.wm.open_mainfile(filepath=str(base/'Celestial'/(name+'.blend')),use_scripts=False)
 s=b.context.scene;rig=next(o for o in s.objects if o.type=='ARMATURE')
 s.frame_set(1);rig.animation_data_clear()
 m=math;cam=s.camera;cam.location=(13*m.sin(.36),-13*m.cos(.36),3.17);cam.rotation_euler=(V((0,0,2.36))-cam.location).to_track_quat('-Z','Y').to_euler()
 cam.data.ortho_scale=8.52
 bones=rig.pose.bones;rest={o.name:o.matrix_basis.copy() for o in bones}
 for i in range(20):
  s.frame_set(i+1);t=i/19
  k=pulse(t,0,.32,.92);w=pulse(t,.08,.44,1)
  def bend(id,x,y,z):
   p=bones[id];p.matrix_basis=rest[id]@Euler((x,y,z)).to_matrix().to_4x4()
   for prop in ('rotation_quaternion','location','scale'):p.keyframe_insert(data_path=prop)
  bend('Spine',-.33*k,.11*k,.15*k);bend('Head',-.17*w,.1*w,-.16*w)
  for sign in [-1,1]:
   j=str(sign);bend('Leg'+j,.16*sign*w,0,0);bend('Scapula'+j,.06*w,-sign*.16*w,-sign*.64*k)
   bend('Elbow'+j,.12*w,0,sign*.4*w);bend('Upper'+j,-.42*w,sign*.18*k,.21*w);bend('Bracer'+j,.26*w,0,0)
 finish(s,name)
for name in ['Warrior','BoardBowman','BoardProphet','BoardThug','BoardFirebrand','BoardPitchBearer','BoardHewer','BoardFalseGuide','BoardRopeCutter','BoardOverseer','BoardCampInfiltrator','BoardRavineAmbusher','BoardScaffoldWrecker','MosesArcher','MosesGuard','MosesCommander']:
 try:bakehit(name)
 except Exception as ex:print('SKIP',name,ex,flush=True)
for name in ['Genesis','Noah','Abraham','Jacob','Joseph','Lucifer','Nebo']:wings(name)
