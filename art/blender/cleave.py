"""Existing Knight rig: ascending Cleave, all eight loadouts. Blender -b -P this.py -- proof|all."""
import bpy as b,sys,math as m,runpy,json
from pathlib import Path
from mathutils import Matrix as M,Vector as V
from bpy_extras.object_utils import world_to_camera_view as project
base=Path(__file__).resolve().parent;sys.path.insert(0,str(base))
from planted_guard import joint
import elias_guard
original_prepare=elias_guard.prepare
def prepare(c):
 original_prepare(c)
 for d in (-1,1):c.bone('CleaveFoot'+str(d),(.75*d,0,.38),'Root')
 for i,(o,g) in enumerate(c.bound):
  if g=='Root' and max(v.co.z for v in o.data.vertices)<.52:
   d=-1 if sum(v.co.x for v in o.data.vertices)<0 else 1
   c.bound[i]=o,'CleaveFoot'+str(d)
elias_guard.prepare=prepare
root=base.parents[1];proof=sys.argv[-1]=='proof';out=base/'Cleave';out.mkdir(exist_ok=True)
tex=root/'Invisible Wars/Assets/Content/Resources/PrototypeArt/Cleave';tex.mkdir(exist_ok=True)
masks=root/'Invisible Wars/Assets/Resources/Elias'
review=root/'work/cleave';review.mkdir(exist_ok=True)
b.context.preferences.filepaths.save_version=0
b.ops.wm.open_mainfile(filepath=str(base/'Guard/Elias.blend'),use_scripts=False)
a=next(o for o in b.context.scene.objects if o.type=='ARMATURE');b.context.scene.frame_set(1)
rest={p.name:p.matrix_basis.copy() for p in a.pose.bones}
times=[0,.05,.10,.15,.20,.25,.30,.35,.40,.45,.475,.50,.525,.55,.65,.70,.75,.80,.85,.90,.95,1.0,1.08,1.16,1.24,1.32,1.40,1.48,1.56,1.65]
def smooth(x):x=max(0,min(1,x));return x*x*(3-2*x)
def bake(c,actor,equip,prefix,materials):
 s=c.s;actor.animation_data_clear();s.timeline_markers.clear();s.frame_start=1;s.frame_end=len(times);s.render.fps=30
 for i,t in enumerate(times):
  s.frame_set(i+1)
  if .55<=t<.65:t=.55
  for p in actor.pose.bones:p.matrix_basis=rest.get(p.name,M.Identity(4))
  charge=smooth((t-.20)/.25);slash=smooth((t-.45)/.10);recover=smooth((t-1.16)/.49);energy=(.35+.65*charge)*smooth(t/.10)*(1-recover)
  def setbone(name,mat):actor.pose.bones[name].matrix_basis=mat
  # Sword remains on the original sword-hand bones; pelvis leads the shoulders.
  pelvis=rest['Pelvis'].translation.copy()
  pelvis+=V(((-.08*charge+.18*slash)*(1-recover),0,-.22*energy+.18*slash*(1-recover)))
  setbone('Pelvis',M.Translation(pelvis)@c.rot(0,0,(-.40*charge+.80*slash)*(1-recover)))
  setbone('Breastplate',rest['Breastplate']@c.rot(.10*energy,0,(-.42*charge+.86*slash)*(1-recover)))
  setbone('Arm-1',rest['Arm-1']@c.rot((.25*charge-1.48*slash)*(1-recover),-.18*energy,(-.34*charge+.40*slash)*(1-recover)))
  setbone('Elbow-1',rest['Elbow-1']@c.rot((.48*charge-.60*slash)*(1-recover)))
  setbone('Grip-1',c.rot(2.18+(-.65*charge-.50*slash)*(1-recover),.71*(1-slash*(1-recover)),-.51+(-.45*charge+1.15*slash)*(1-recover)))
  setbone('Arm1',rest['Arm1']@c.rot(-.30*energy,0,-.18*charge+.40*slash*(1-recover)))
  setbone('Helmet',rest['Helmet']@c.rot(-.05*energy,0,.07*energy))
  stride=0
  if 0<t<.20:stride=m.sin(t/.20*m.tau)
  if 1.16<t<1.65:stride=-m.sin((t-1.16)/.49*m.tau*2)
  for j in range(2):
   d=j*2-1;u=V((.37*d,0,1.93));k=V((.61*d,0,1.2));foot=V((.75*d,.20*stride*d,.38+.06*max(0,stride*d)))
   setbone('CleaveFoot'+str(d),M.Translation(foot-V((.75*d,0,.38))))
   knee=joint(u+pelvis,foot,V((.41*d,-1,0)),(k-u).length,(V((.75*d,0,.38))-k).length)
   thigh=(k-u).rotation_difference(knee-u-pelvis);shin=(V((.75*d,0,.38))-k).rotation_difference(foot-knee)
   setbone('Thigh'+str(d),thigh.to_matrix().to_4x4());setbone('Boot'+str(d),(thigh.inverted()@shin).to_matrix().to_4x4())
   setbone('Silk'+str(j),rest['Silk'+str(j)]@c.rot(.25*m.sin(t*20+j)*energy,0,-.28*energy))
  # Keep the drawn-back sword visible behind the hip, with the wrist and weapon rotating together.
  b.context.view_layer.update()
  if charge*(1-slash)*(1-recover)>0:
   grip=actor.pose.bones['Grip-1'];world=actor.matrix_world@grip.matrix
   direction=world.to_quaternion()@V((0,0,1))
   behind=s.camera.matrix_world.to_quaternion()@V((1,0,0));behind.z=0
   wanted=(behind.normalized()*.9+V((0,0,-.5))).normalized()
   correction=direction.rotation_difference(wanted)
   from mathutils import Quaternion
   correction=Quaternion().slerp(correction,charge*(1-slash)*(1-recover))
   world=M.Translation(world.translation)@correction.to_matrix().to_4x4()@world.to_3x3().to_4x4()
   grip.matrix=actor.matrix_world.inverted()@world
  if i in (0,len(times)-1):
   for p in actor.pose.bones:p.matrix_basis=rest.get(p.name,M.Identity(4))
  for p in actor.pose.bones:
   for prop in ('location','rotation_quaternion','scale'):p.keyframe_insert(data_path=prop)
  assert actor.pose.bones['Root'].location.length<1e-6
 ice,white,silver,ivory,gold=materials
 manifest=[]
 for variant in ([0] if proof else range(8)):
  equip(variant);pre=prefix(variant);s.frame_set(1)
  b.ops.wm.save_as_mainfile(filepath=str(out/(pre+'.blend')))
  blade=next(o for o,g in c.bound if o.name.startswith('Double edge') and not o.hide_render)
  tip=max(blade.data.vertices,key=lambda v:v.co.z).co.copy();heel=min(blade.data.vertices,key=lambda v:v.co.z).co.copy();trail=[];roots=[]
  for i,t in enumerate(times):
   s.frame_set(i+1);b.context.view_layer.update();v=project(s,s.camera,blade.matrix_world@tip);trail.append(dict(x=v.x,y=v.y));v=project(s,s.camera,blade.matrix_world@heel);roots.append(dict(x=v.x,y=v.y))
  manifest.append(dict(prefix=pre,times=times,tip=trail,bladeBase=roots))
  for zone in range(1 if proof else 2):
   s.render.engine='BLENDER_WORKBENCH' if zone else 'CYCLES';s.view_settings.exposure=0 if zone else -.48
   if zone:
    s.display.shading.color_type='OBJECT';s.display.shading.light='FLAT';s.display.shading.show_cavity=False;s.display.shading.show_shadows=False;s.display.shading.show_object_outline=False;s.display.render_aa='8'
    for o,g in c.bound:
     mat=o.data.materials[0];o.color=(1,0,0,1) if mat in (ice,white) and g!='Spirit' else (0,1,0,1) if g=='Spirit' and mat in (ice,silver) else (0,0,1,1) if mat==ivory else (1,0,1,1) if mat==gold and g not in ('Spirit','Faith') else (0,0,0,1)
   for i in ([0,4,9,11,13,29] if proof else range(len(times))):
    s.frame_set(i+1);c.render((review if proof else masks if zone else tex)/f'{pre}Cleave_{i:02}.png',256 if zone else 384)
 (out/('proof.json' if proof else 'manifest.json')).write_text(json.dumps(dict(clips=manifest),indent=2),encoding='utf-8')
 if not proof:(tex/'CleaveContacts.json').write_text(json.dumps(dict(clips=manifest)),encoding='utf-8')
elias_guard.bake=bake
sys.argv=['blender','--','guard'];runpy.run_path(str(base/'elias.py'),run_name='__main__')
