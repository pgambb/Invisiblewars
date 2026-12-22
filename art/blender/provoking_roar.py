"""Dedicated 2.2-second challenge/beckon/roar takes from production combat rigs.
Blender -b -P art/blender/provoking_roar.py -- Warrior proof (or all full).
Original rigs are never overwritten. Frames share the combat cameras and alpha framing.
"""
import bpy as b, math as m, sys
from pathlib import Path
from mathutils import Vector as V, Euler, Matrix as M
base=Path(__file__).resolve().parent
sys.path.insert(0,str(base))
from planted_guard import joint
root=base.parents[1]
args=sys.argv[sys.argv.index('--')+1:]
models={'Warrior':'Guard/Warrior','FutureThug':'Guard/BoardThug','Hewer':'Guard/BoardHewer','Overseer':'Guard/BoardOverseer','FallenAngel':'Celestial/Genesis'}
for name,prefix in [('Bowman','BoardBowman'),('FalseProphet','BoardProphet'),('Firebrand','BoardFirebrand'),('PitchBearer','BoardPitchBearer'),('RopeCutter','BoardRopeCutter'),('ScaffoldWrecker','BoardScaffoldWrecker'),('FalseGuide','BoardFalseGuide'),('CampInfiltrator','BoardCampInfiltrator'),('RavineAmbusher','BoardRavineAmbusher')]:models[name]='Guard/'+prefix
def smooth(a,c,t):
 u=max(0,min(1,(t-a)/(c-a)));return u*u*(3-2*u)
def bake(name,proof):
 b.ops.wm.open_mainfile(filepath=str(base/(models[name]+'.blend')),use_scripts=False)
 s=b.context.scene;s.frame_set(1)
 objects=s.objects
 for o in objects:o.animation_data_clear()
 actor=next((o for o in objects if o.type=='ARMATURE'),None)
 rest={o:o.matrix_basis.copy() for o in objects if o.type=='EMPTY'}
 bones={p:p.matrix_basis.copy() for p in actor.pose.bones} if actor else {}
 s.frame_start=1;s.frame_end=45;s.render.fps=20
 s.render.film_transparent=True;s.render.image_settings.file_format='PNG';s.render.image_settings.color_mode='RGBA'
 s.render.resolution_x=s.render.resolution_y=448 if actor else 384;s.render.resolution_percentage=100
 if actor:
  s.render.engine='CYCLES';s.cycles.samples=20;s.cycles.use_denoising=True
 else:s.display.render_aa='16'
 for marker in list(s.timeline_markers):s.timeline_markers.remove(marker)
 for label,frame in [('Challenge',1),('Point and beckon',13),('Roar and shockwave',23),('Target lock and settle',35)]:s.timeline_markers.new(label,frame=frame)
 for i in range(45):
  s.frame_set(i+1);t=i/20
  rise=smooth(0,.12,t)*(1-smooth(.55,.65,t))
  beat=sum(m.exp(-((t-hit)/.047)**2) for hit in (.14,.32,.50))
  point=smooth(.58,.72,t)*(1-smooth(.96,1.12,t))
  beckon=m.sin(m.pi*max(0,min(1,(t-.78)/.30)))**2
  roar=smooth(1.05,1.18,t)*(1-smooth(1.60,2.20,t))
  settle=1-smooth(1.7,2.2,t)
  if actor:
   for p,mat in bones.items():p.matrix_basis=mat
   def bone(label,angles):
    p=actor.pose.bones.get(label)
    if p:p.matrix_basis=bones[p]@Euler(angles).to_matrix().to_4x4()
   bone('Spine',(-.12*rise+.13*roar,0,-.10*point))
   bone('Head',(-.24*roar-.10*rise,0,-.18*point))
   for side in (-1,1):
    bone('Scapula'+str(side),(0,-side*.13*roar,side*(.70*rise+.35*roar)))
    bone('Elbow'+str(side),(0,0,side*.2*roar))
    bone('Upper'+str(side),(-1.05*rise-.18*beat-.85*point if side==-1 else -.38*rise-1.05*point,0,side*.15*roar))
    bone('Bracer'+str(side),(.28*beckon,0,0))
   for p in bones:
    for prop in ('location','rotation_quaternion','scale'):p.keyframe_insert(data_path=prop,frame=i+1)
  else:
   for o,mat in rest.items():o.matrix_basis=mat
   chest=objects.get('Chest') or objects.get('Torso')
   def turn(o,x=0,y=0,z=0):o.rotation_euler=(rest[o].to_quaternion().to_matrix()@Euler((x,y,z)).to_matrix()).to_euler()
   turn(chest,-.08*rise+.13*roar,0,-.08*point)
   turn(objects['Head'],-.19*roar-.06*rise,0,-.19*point)
   arm=objects['Weapon shoulder'];guard=objects['Guard shoulder']
   turn(guard,-.17*rise+(.28 if name=='Warrior' else -.95)*point+.24*beckon,0,-.10*roar)
   if name=='Warrior':
    elbow=objects['Sword elbow'];hand=objects['Sword hand']
    a=arm.location.copy();target=V((.13-.13*beat,-.48,.38+.10*rise+.03*beat))
    target=target.lerp(V((.31,-.61,.49)),point)
    weight=max(rise,point,roar*.45)
    direction=target-a
    if direction.length>.67:target=a+direction.normalized()*.67
    bend=joint(a,target,V((.8,.2,-.8)),.305,.385)
    upper=V((0,0,-1)).rotation_difference((bend-a).normalized()).to_matrix()
    lower=V((0,0,-1)).rotation_difference((target-bend).normalized()).to_matrix()
    arm.rotation_euler=rest[arm].to_quaternion().slerp(upper.to_quaternion(),weight).to_euler()
    elbow.rotation_euler=rest[elbow].to_quaternion().slerp((upper.transposed()@lower).to_quaternion(),weight).to_euler()
    blade=V((0,0,-1)).rotation_difference(V((-.80+.65*point,-.12-.60*point,.30)).normalized()).to_matrix()
    hand.rotation_euler=rest[hand].to_quaternion().slerp((lower.transposed()@blade).to_quaternion(),weight).to_euler()
   elif name=='Hewer':turn(arm,-.84*rise+.70*beat-.22*roar,0,.12*rise)
   else:turn(arm,-.58*rise+.47*beat-.25*roar,0,-.38*rise)
   # The production articulated feet remain planted. Chest and arms own the challenge.
   for o in rest:
    for prop in ('location','rotation_euler','scale'):o.keyframe_insert(data_path=prop,frame=i+1)
  b.context.view_layer.update()
 folder=base/'ProvokingRoar';folder.mkdir(exist_ok=True)
 b.context.preferences.filepaths.save_version=0
 s.frame_set(1);b.ops.wm.save_as_mainfile(filepath=str(folder/(name+'.blend')),compress=True)
 output=(root/'work/roar-proof'/name if proof else root/'Invisible Wars/Assets/Resources/ProvokingRoar'/name)
 output.mkdir(parents=True,exist_ok=True)
 for i in ([3,10,16,23,31,40] if proof else range(45)):
  s.frame_set(i+1);s.render.filepath=str(output/f'{i:03}.png');b.ops.render.render(write_still=True)
 print('ROAR_RENDERED',name,flush=True)
for name in models if args[0]=='all' else args[0].split(','):bake(name,args[1]=='proof')
