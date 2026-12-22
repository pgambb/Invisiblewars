"""Author articulated Flurry clips from the unchanged production brawler. Blender 4.2."""
import bpy, math, json, sys
from pathlib import Path
from mathutils import Vector
from bpy_extras.object_utils import world_to_camera_view
ROOT=Path(__file__).resolve().parents[2]
bpy.ops.wm.open_mainfile(filepath=str(ROOT/'art/blender/Cast/ProdigalBrawler.blend'))
s=bpy.context.scene;o=bpy.data.objects;s.frame_set(1)
body=o['Fighter root'];head=o['Head'];rad=math.radians
for obj in [body,*body.children_recursive]:obj.animation_data_clear()
hips=[o['Hip'],o['Hip.001']];knees=[o['Knee hinge'],o['Knee hinge.001']]
arms=[(o[n],o[n+' forearm'],o[n+' fist'],side) for n,side in [('Guard shoulder',-1),('Weapon shoulder',1)]]
shoulders=[a[0].location.copy() for a in arms]
cloaks=[obj for obj in body.children if 'cloak' in obj.name.lower()]
basecloak=o['Shoulder cloak'].data.materials[0]
teal=bpy.data.materials.get('Deep teal cloak') or basecloak
out=ROOT/'Invisible Wars/Assets/Resources/Flurry';out.mkdir(parents=True,exist_ok=True)
s.render.resolution_x=s.render.resolution_y=384;s.render.resolution_percentage=100
s.render.film_transparent=True;s.render.image_settings.file_format='PNG';s.render.image_settings.color_mode='RGBA'
s.render.fps=24;s.display.render_aa='8'
bpy.context.preferences.filepaths.save_version=0
# Authored contact events are also exported in camera coordinates for the Unity player.
clips=[('Single',3.20,[.67,.87,1.09,1.31,1.54,1.82,2.42],['jab','cross','hook','body','upper','knee','finish']),
       ('Split',3.50,[.65,.87,1.10,1.68,1.91,2.15,2.73],['jab','cross','upper','backfist','hook','knee','finish'])]
metadata={'fps':24,'clips':[]}
def key(obj,f):
 for p in ('location','rotation_euler','scale'):obj.keyframe_insert(data_path=p,frame=f)
def smooth(x):x=max(0,min(1,x));return x*x*(3-2*x)
for name,duration,hits,moves in clips:
 count=round(duration*24)+1;events=[]
 for frame in range(count):
  t=frame/24
  targets=[Vector((-.27,-.45,1.49)),Vector((.27,-.45,1.65))]
  twist=-8.;lean=0.;crouch=.055*math.sin(math.pi*min(1,t/.30));knee=0.;active=None;weight=0
  stride=0.
  if .30<t<.59:stride=math.sin((t-.30)/.29*math.tau*1.5)*27
  end=hits[-1]+.12
  if t>end:stride=math.sin((t-end)/(duration-end)*math.tau*1.5)*-20
  if name=='Split' and 1.20<t<1.56:stride=math.sin((t-1.2)/.36*math.tau)*30;twist+=45*math.sin((t-1.2)/.36*math.pi)
  wind=hits[-1]-.37
  if wind<t<hits[-1]:
   w=math.sin((t-wind)/.37*math.pi);twist-=28*w;targets[1]+=Vector((.23,.13,-.13))*w;crouch+=.045*w
  for n,(hit,move) in enumerate(zip(hits,moves)):
   lead=.14 if move in ('finish','backfist') else .09
   tail=.16 if move=='finish' else .12
   q=(t-(hit-lead))/lead if t<=hit else 1-(t-hit)/tail
   w=smooth(q)
   if w<=0:continue
   active=move;weight=w
   side=0 if move in ('jab','hook','upper') else 1
   dest={'jab':(-.63,-.78,1.77),'cross':(-.65,-.79,1.76),'hook':(-.69,-.55,1.30),'body':(-.67,-.72,1.30),'upper':(-.62,-.70,1.86),'backfist':(-.70,-.58,1.75),'finish':(-.72,-.74,1.59)}.get(move)
   if dest:targets[side]=targets[side].lerp(Vector(dest),w)
   twist+=({'jab':-12,'cross':28,'hook':-27,'body':25,'upper':-21,'knee':12,'backfist':52,'finish':36}[move])*w
   lean+=(-10 if move in ('finish','cross') else 7 if move in ('body','hook') else -4)*w
   crouch+=(.07 if move in ('body','hook') else .02)*w
   if move=='knee':knee=w
  spin=360*smooth((t-1.38)/.30) if name=='Split' else 0
  body.rotation_euler=(0,rad(lean),rad(twist+spin));body.location=(0,0,-crouch)
  look=30*smooth((t-.89)/.16)*(1-smooth((t-1.20)/.12)) if name=='Split' else 0
  head.rotation_euler=(0,rad(-lean*.45),rad(-twist*.58-16+look))
  for i,(upper,lower,hand,side) in enumerate(arms):
   start=shoulders[i];target=targets[i];delta=target-start;axis=delta.normalized()
   pole=Vector((side*.7,.06,-.88));bend=(pole-axis*axis.dot(pole)).normalized()
   joint=(start+target)/2+bend*math.sqrt(max(.004,.46**2-delta.length_squared/4))
   for bone,a,b,length in ((upper,start,joint,.38),(lower,joint,target,.32)):
    bone.location=a;bone.rotation_euler=Vector((0,0,-1)).rotation_difference((b-a).normalized()).to_euler();bone.scale=(1,1,(b-a).length/length);key(bone,frame+1)
   hand.location=target;hand.rotation_euler=(0,rad(-35*weight),rad(twist));key(hand,frame+1)
  for i,(hip,hinge) in enumerate(zip(hips,knees)):
   sign=1 if i else -1
   hip.rotation_euler=(rad(sign*(7+stride)),rad(-sign*10-crouch*100),rad(sign*twist*.10));hinge.rotation_euler=(0,rad(crouch*180),0)
   if i==1 and knee:hip.rotation_euler=(rad(-25*knee),rad(95*knee),0);hinge.rotation_euler=(0,rad(-105*knee),0)
   key(hip,frame+1);key(hinge,frame+1)
  for cloak in cloaks:cloak.rotation_euler=(rad(lean*.13),rad(-stride*.06),rad(-twist*.10));key(cloak,frame+1)
  key(body,frame+1);key(head,frame+1)
 s.frame_start=1;s.frame_end=count
 for index,(hit,move) in enumerate(zip(hits,moves)):
  f=round(hit*24)+1;s.frame_set(f)
  hand=arms[0 if move in ('jab','hook','upper') else 1][2]
  point=(hips[1].matrix_world @ Vector((0,0,-.48))) if move=='knee' else hand.matrix_world.translation
  p=world_to_camera_view(s,s.camera,point)
  events.append({'time':(f-1)/24,'x':p.x,'y':p.y,'move':move,'target':1 if name=='Split' and index>=3 else 0})
  s.timeline_markers.new('Impact '+str(index+1)+' '+move,frame=f)
 metadata['clips'].append({'name':name,'duration':duration,'frames':count,'hits':events})
 bpy.ops.wm.save_as_mainfile(filepath=str(ROOT/('art/blender/Flurry'+name+'.blend')),copy=True)
 for variant in range(4):
  cuff=bool(variant&1);reinforced=bool(variant&2)
  prefix=('HideBracer' if cuff else 'LinenWrap')+('Cloak' if reinforced else '')
  for obj in s.objects:
   if obj.name.startswith('Wound linen'):obj.hide_render=cuff
   if obj.name.startswith(('Leather cuff','Cuff binding')):obj.hide_render=not cuff
   if obj.name.startswith('Reinforced shoulder'):obj.hide_render=not reinforced
   if 'cloak' in obj.name.lower() and obj.type=='MESH':obj.data.materials[0]=teal if reinforced else basecloak
  folder=out/prefix/name;folder.mkdir(parents=True,exist_ok=True)
  for frame in range(count):
   s.frame_set(frame+1);s.render.filepath=str(folder/f'{frame:03}.png');bpy.ops.render.render(write_still=True)
(out/'Events.json').write_text(json.dumps(metadata,indent=2)+'\n',encoding='utf8')
print('PASS Flurry authored from production model; four equipment variants; seven exported contacts per clip')
