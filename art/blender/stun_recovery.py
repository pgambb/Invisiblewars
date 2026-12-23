"""Stun/recovery extensions. Blender -b -P stun_recovery.py -- proof|all.
Existing generic stun loops are retained; recovery ends at the approved guard pose.
Special rigs retain their own model, camera, equipment and fixed ground root.
"""
import bpy as b,math as m,sys,json
from pathlib import Path
from mathutils import Vector as V,Matrix as M
base=Path(__file__).resolve().parent;sys.path.insert(0,str(base))
from planted_guard import node,key,joint,hinge
assets=base.parents[1]/'Invisible Wars/Assets';tex=assets/'Content/Resources/PrototypeArt/Stunned'
out=base/'StunRecovery';out.mkdir(exist_ok=True);review=base.parents[1]/'work/stun-recovery';review.mkdir(exist_ok=True)
proof=sys.argv[-1]=='proof';only=sys.argv[-1];records=[]
b.context.preferences.filepaths.save_version=0

def smooth(t):return t*t*(3-2*t)
def keep(o,parent):
 mat=o.matrix_world.copy();o.parent=parent;o.matrix_world=mat

def mask(s,prefix):
 for o in s.objects:
  if o.type!='MESH':continue
  if prefix.startswith('Knight'):
   a=o.data.materials[0].name.split('.')[0] if o.data.materials else '';g=o.parent_bone
   o.color=(1,0,0,1) if a in ('B9F5FF','ffffff') and g!='Spirit' else (0,1,0,1) if g=='Spirit' and a in ('B9F5FF','A2ADBD') else (0,0,1,1) if a=='F5F1DE' else (1,0,1,1) if a=='C99A50' and g not in ('Spirit','Faith') else (0,0,0,1)
  else:
   glowing=('Staff shaft','Brass ferrule','Leather grip','Scroll pack') if 'Staff' in prefix else ('Hinged cover','Leather cover','Page block','Passage','Gilt cover','Embossed cross','Crossbar','Bible spine') if 'Bible' in prefix else ('Braided leather','Whip grip','Belt clasp','Knuckle','Closed fist','Folded thumb','Wound linen','Leather cuff','Cuff binding','Cut stone','Gem','Rune')
   o.color=(1,0,0,1) if o.name.startswith(glowing) else (0,1,0,1) if o.name.startswith(('Draped cloak','Highland cloak')) else (0,0,0,1)

def export(s,prefix,clips):
 s.render.film_transparent=True;s.render.image_settings.color_mode='RGBA'
 s.frame_start=1;s.frame_end=max(first+n-1 for _,first,n in clips);s.render.fps=12;s.render.resolution_percentage=100
 s.frame_set(1);b.ops.wm.save_as_mainfile(filepath=str(out/(prefix+'.blend')))
 engine=s.render.engine;exposure=s.view_settings.exposure
 for matte in [False] if proof else [False,True]:
  if matte:
   s.render.engine='BLENDER_WORKBENCH';s.display.shading.color_type='OBJECT';s.display.shading.light='FLAT';s.display.shading.show_cavity=False;s.display.shading.show_shadows=False;s.display.shading.show_object_outline=False;s.view_settings.exposure=0;mask(s,prefix)
  else:s.render.engine=engine
  s.display.render_aa='8';s.render.resolution_x=s.render.resolution_y=256 if matte and prefix.startswith('Knight') else 192 if matte else 384
  for action,first,n in clips:
   for i in [0,n//2,n-1] if proof else range(n):
    s.frame_set(first+i);s.render.filepath=str((review if proof else assets/'Resources'/('Elias' if prefix.startswith('Knight') else 'FaithZones') if matte else tex)/f'{prefix}{action}_{i:02}.png');b.ops.render.render(write_still=True)
 s.view_settings.exposure=exposure;records.append({'identity':prefix,'clips':{a:n for a,_,n in clips}});print('STUN RECOVERY',prefix,flush=True)

def generic(source):
 prefix=source.stem;neutral=base/'Guard'/({'BoardWarrior':'Warrior','LinenWrap':'ProdigalBrawler','HideBracer':'ProdigalBrawler','LinenWrapCloak':'ProdigalBrawler','HideBracerCloak':'ProdigalBrawler'}.get(prefix,prefix)+'.blend')
 if not neutral.exists():raise RuntimeError(str(neutral))
 b.ops.wm.open_mainfile(filepath=str(neutral),use_scripts=False);s=b.context.scene;s.frame_set(1);rest={o.name:o.matrix_basis.copy() for o in s.objects if o.type=='EMPTY'}
 b.ops.wm.open_mainfile(filepath=str(source),use_scripts=False);s=b.context.scene;s.frame_set(1)
 start={o:o.matrix_basis.copy() for o in s.objects if o.type=='EMPTY'}
 for o in s.objects:o.animation_data_clear()
 for i in range(8):
  t=i/7;s.frame_set(i+1)
  for o,mat in start.items():
   o.matrix_basis=mat.lerp(rest.get(o.name,mat),smooth(t))
   if o.name=='Head':o.rotation_euler.z+=.16*m.sin(t*3*m.pi)*m.sin(t*m.pi)
   key(o)
 export(s,prefix,[('Recover',1,8)])

def source_scene(prefix,path,frame=1,style='human'):
 b.ops.wm.open_mainfile(filepath=str(base/(path+'.blend')),use_scripts=False);s=b.context.scene;s.frame_set(frame)
 for o in s.objects:o.animation_data_clear()
 if prefix=='Shamar':
  root=s.objects['Fighter root'];spine=node('Stun torso',root);spine.location=(0,0,1.0);b.context.view_layer.update()
  for o in list(root.children):
   if o!=spine and not o.name.startswith('Hip'):keep(o,spine)
 if prefix=='Azriel':raise RuntimeError('Use sword construction')
 return s

def sword_scene():
 # Reuse the approved constructor up to rendering; never regenerate the existing action files.
 text=(base/'tactical_sword.py').read_text().split('for i in range(14):')[0]
 scope={'__file__':str(base/'tactical_sword.py')};exec(compile(text,str(base/'tactical_sword.py'),'exec'),scope)
 s=b.context.scene;s.frame_set(1);d=s.objects
 d['Fighter root'].rotation_euler.z=m.radians(4);d['Weapon shoulder'].rotation_euler=(m.radians(-27+4*m.sin(.6)),.35,-.15);d['Guard shoulder'].rotation_euler=(m.radians(-34),-.31,.06)
 for o in s.objects:o.animation_data_clear()
 root=d['Fighter root'];spine=node('Stun torso',root);spine.location=(0,0,1.0);b.context.view_layer.update()
 for o in list(root.children):
  if o!=spine and not o.name.startswith('Hip'):keep(o,spine)
 return s

def special(prefix,path=None,frame=1,style='human'):
 s=sword_scene() if prefix=='Azriel' else source_scene(prefix,path,frame,style);d=s.objects
 if style=='toad':
  pivot=node('Heavy brow droop',d['Body']);pivot.location=(0,-.25,.8);b.context.view_layer.update()
  for o in list(d):
   if o.name.startswith(('Heavy brow','Eye hood','Amber eye','Slit')) and o!=pivot:keep(o,pivot)
 if style=='spirit':
  # Legacy fallback rigs have wings cropped in the original source camera.
  # Retain their ground center but allow the full wingspan in these new clips.
  s.camera.data.ortho_scale*=1.25
  face=d.get('Sculpted face') or d.get('Face')
  if face:
   pivot=node('Spirit dazed head',d['Body']);b.context.view_layer.update()
   center=face.matrix_world@((V(face.bound_box[0])+V(face.bound_box[6]))*.5)
   pivot.location=d['Body'].matrix_world.inverted()@(center-V((0,0,.12)));b.context.view_layer.update()
   for o in list(d):
    if o.type=='MESH' and o.name.startswith(('Sculpted face','Face','Crown','Neck','Eye','Brow','Iris','Mask','Mouth','Bridge','Ear','Cheek','Swept','Waved forelock')):keep(o,pivot)
 if style=='celestial':
  # Match the live Watch camera, not the differently angled attack camera.
  s.camera.location=(13*m.sin(.36),-13*m.cos(.36),3.17);s.camera.rotation_euler=(V((0,0,2.36))-s.camera.location).to_track_quat('-Z','Y').to_euler()
 actor=next((o for o in d if o.type=='ARMATURE'),None)
 if actor:actor.animation_data_clear()
 rest={o:o.matrix_basis.copy() for o in d};bones={p.name:p.matrix_basis.copy() for p in actor.pose.bones} if actor else {}
 # Source roots and feet are never animated by this extension.
 fixed={o:o.matrix_basis.copy() for o in d if o.name.startswith(('Fighter root','Fixed captor','Planted boot','Toe plant')) or o.name in ('Body','Spirit drift')}
 for action,first,count in [('Stunned',1,9),('Recover',10,8)]:
  for i in range(count):
   s.frame_set(first+i);t=i/(count-1);a=1 if action=='Stunned' else 1-smooth(t);phase=t*m.tau
   shake=.05*m.sin(phase) if action=='Stunned' else .16*m.sin(t*3*m.pi)*m.sin(t*m.pi)
   for o,mat in rest.items():o.matrix_basis=mat
   if actor:
    for p in actor.pose.bones:p.matrix_basis=bones[p.name]
    head='Helmet' if style=='knight' else 'Hood and gaze' if style=='pilferer' else 'Head'
    spine='Breastplate' if style=='knight' else 'Hunched spine' if style=='pilferer' else 'Spine'
    actor.pose.bones[spine].matrix_basis=bones[spine]@M.Rotation(.13*a,4,'X')@M.Rotation(.025*m.sin(phase)*a,4,'Z')
    actor.pose.bones[head].matrix_basis=bones[head]@M.Rotation(.23*a,4,'X')@M.Rotation(shake,4,'Z')
    for p in actor.pose.bones:
     if p.name.startswith(('Scapula','Primaries','Secondaries','Coverts')):p.matrix_basis=bones[p.name]@M.Rotation((.10+.035*m.sin(phase))*a,4,'X')
     for prop in ('location','rotation_quaternion','scale'):p.keyframe_insert(data_path=prop)
    assert actor.pose.bones['Root'].matrix_basis==bones['Root']
   else:
    for o in d:
     if o.type!='EMPTY':continue
     if o.name in ('Head','Mask swivel','Heavy brow droop','Spirit dazed head') or o.name.startswith('Head.'):
      o.rotation_euler.x+=.23*a;o.rotation_euler.z+=shake
     if o.name in ('Stun torso','Mantle') or style=='pair' and o.name.startswith('Chest'):
      o.rotation_euler.x+=.13*a;o.rotation_euler.z+=.025*m.sin(phase)*a
     if o.name.startswith(('Wing','Spirit wing','Claw shoulder','Casting shoulder','Striking limb')):
      o.rotation_euler.x+=(.10+.035*m.sin(phase))*a
     if style=='elior' and o.name=='Head':o.rotation_euler.x+=.07*a
     key(o)
    if style=='toad':
     throat=d.get('Throat')
     if throat:throat.scale.z*=1-.05*a;key(throat)
   for o,mat in fixed.items():assert o.matrix_basis==mat,(prefix,o.name)
 export(s,prefix,[('Stunned',1,8),('Recover',10,8)])

if not proof and only not in ('special','legacy'):
 for source in sorted((base/'Stunned').glob('*.blend')):
  if source.stem!='Elior':generic(source)
if only not in ('generic','legacy'):
 for prefix,path,frame,style in [('Azriel',None,1,'human'),('Shamar','Cast/Shamar',71,'human'),('Elior','Guard/Elior',1,'elior'),('EliorGhost','Guard/Elior',51,'elior'),('GroveSpirit','Guard/GroveSpiritSwing_00',1,'grove'),('Angel','Guard/AngelSwing_00',1,'human'),('NightPilferer','NightPilferer',1,'pilferer'),('WildCaptors','Guard/WildCaptors',1,'pair')]:
  special(prefix,path,frame,style)
 for name in ['TorrentToad'] if proof else ['TorrentToad','RiptideToad','AbyssToad']:special(name,'Guard/'+name,1,'toad')
 for path in list((base/'SpearGestures').glob('Knight*.blend'))[:1] if proof else sorted((base/'SpearGestures').glob('Knight*.blend')):special(path.stem,'SpearGestures/'+path.stem,1,'knight')
 for name in ['Genesis'] if proof else ['Genesis','Noah','Abraham','Jacob','Joseph','Lucifer','Nebo']:special('Celestial'+name,'Celestial/'+name,1,'celestial')
if only!='generic':
 for name in ['EarthSentinel'] if proof else ['EarthSentinel','FurnaceHerald','DustWitness','BriarSower','RimeBearer','StormAccuser']:special(name,'crossing/'+name,1,'spirit')
if only=='legacy':
 previous=json.loads((out/'manifest.json').read_text());replaced={r['identity'] for r in records};records=[r for r in previous if r['identity'] not in replaced]+records
(out/('proof-manifest.json' if proof else 'manifest.json')).write_text(json.dumps(records,indent=2)+'\n')
