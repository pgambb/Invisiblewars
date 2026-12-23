"""Authored Spear gestures for every hero loadout. Blender -b -P this.py -- proof|all|knight.
Retains the approved camera, root, feet and equipment. No combat data is generated.
"""
import bpy as b,math as m,sys,json,runpy
from pathlib import Path
from mathutils import Vector as V,Matrix as M,Quaternion
base=Path(__file__).resolve().parent;sys.path.insert(0,str(base))
from planted_guard import node,hinge,key,joint
from generate_prototype_art import box
assets=base.parents[1]/'Invisible Wars/Assets';out=base/'SpearGestures';out.mkdir(exist_ok=True)
proof=sys.argv[-1] in ('proof','knight-proof');mode=sys.argv[-1]
tex=assets/'Content/Resources/PrototypeArt/SpearGestures';tex.mkdir(exist_ok=True)
review=base.parents[1]/'work/spear-gestures';review.mkdir(exist_ok=True)
b.context.preferences.filepaths.save_version=0
counts={'Summon':18,'Release':10}

def smooth(x):x=max(0,min(1,x));return x*x*(3-2*x)
def amount(clip,t):
 return smooth(t/.27)*(1-smooth((t-.78)/.22)) if clip=='Summon' else smooth(t/.30)*(1-smooth((t-.43)/.57))
def keep_parent(o,p):
 mat=o.matrix_world.copy();o.parent=p;o.matrix_world=mat

def open_hand(parent,mat,scale=1):
 parts=[box('Summoning palm',(0,0,0),(.17,.085,.17),mat,.022,parent)]
 for i in range(4):
  length=[.14,.18,.17,.13][i]
  part=box('Extended summoning finger',((i-1.5)*.043,0,.065+length/2),(.037,.065,length),mat,.012,parent)
  part.rotation_euler.y=(i-1.5)*.07;parts.append(part)
 thumb=box('Open summoning thumb',(-.112,-.005,.005),(.055,.07,.13),mat,.014,parent);thumb.rotation_euler.y=-.7;parts.append(thumb)
 for o in parts:o.scale*=scale;o.location*=scale
 return parts

def export(s,prefix,mask_kind,mask_fn=None):
 s.frame_start=1;s.frame_end=sum(counts.values());s.render.fps=12;s.render.resolution_percentage=100
 s.frame_set(1);b.ops.wm.save_as_mainfile(filepath=str(out/(prefix+'.blend')))
 engine=s.render.engine;exposure=s.view_settings.exposure
 for mask in [False,True] if not proof else [False]:
  if mask:
   s.render.engine='BLENDER_WORKBENCH';s.display.shading.color_type='OBJECT';s.display.shading.light='FLAT';s.display.shading.show_cavity=False;s.display.shading.show_shadows=False;s.display.shading.show_object_outline=False;s.view_settings.exposure=0
   if mask_fn:mask_fn()
   else:
    for o in s.objects:
     if o.type=='MESH':o.color=(1,0,0,1) if o.name.startswith(mask_kind) else (0,1,0,1) if o.name.startswith(('Cut stone','Draped cloak','Highland cloak')) else (0,0,0,1)
  else:s.render.engine=engine
  s.display.render_aa='8';s.render.resolution_x=s.render.resolution_y=(256 if mask_kind=='Elias' else 192) if mask else 384
  first=1
  for clip,n in counts.items():
   for i in ([0,round((n-1)*.38),n-1] if proof else range(n)):
    s.frame_set(first+i);s.render.filepath=str((review if proof else assets/'Resources'/('Elias' if mask_kind=='Elias' else 'FaithZones') if mask else tex)/f'{prefix}{clip}_{i:02}.png');b.ops.render.render(write_still=True)
   first+=n
 s.view_settings.exposure=exposure
 print('SPEAR GESTURE',prefix,flush=True)

def object_hero(prefix,style):
 src='ProdigalBrawler' if style=='boxer' else prefix
 b.ops.wm.open_mainfile(filepath=str(base/'Guard'/(src+'.blend')),use_scripts=False);s=b.context.scene;s.frame_set(1);d=s.objects
 for o in d:o.animation_data_clear()
 root=d['Fighter root'];chest=d.get('Torso') or d['Chest'];head=d['Head'];arm=d['Guard shoulder']
 if style=='boxer':
  for o in d:
   if o.name.startswith('Wound linen'):o.hide_render=prefix.startswith('Hide')
   if o.name.startswith(('Leather cuff','Cuff binding')):o.hide_render=prefix.startswith('Linen')
   if o.name.startswith('Reinforced shoulder'):o.hide_render='Cloak' not in prefix
  if 'Cloak' in prefix:
   teal=b.data.materials.new('Deep teal cloak');teal.diffuse_color=(.09,.30,.29,1)
   for o in d:
    if o.name.startswith('Draped cloak'):o.data.materials[0]=teal
  lower=d['Guard shoulder forearm'];hand=d['Guard shoulder fist'];u,v=.422,.414;old=list(hand.children)
  mat=d['Closed fist.001'].data.materials[0]
 else:
  glove=d['Glove'];mat=glove.data.materials[0]
  if style=='whip':
   lower=node('Summoning elbow',chest);lower.matrix_world=arm.matrix_world@M.Translation((0,0,-.30))
   for o in list(arm.children):
    if o.name.startswith(('Gauntlet','Glove')) or o.type=='MESH' and o.name.startswith('Plate') and max(v.co.z for v in o.data.vertices)<-.28:keep_parent(o,lower)
   hand=node('Summoning wrist',chest);b.context.view_layer.update();hand.matrix_world=M.Translation(glove.matrix_world@((V(glove.bound_box[0])+V(glove.bound_box[6]))*.5));keep_parent(glove,hand)
   u,v=.30,.28
  else:
   lower=d['Guard shoulder elbow'];hand=node('Summoning wrist',chest);b.context.view_layer.update();hand.matrix_world=M.Translation(glove.matrix_world@((V(glove.bound_box[0])+V(glove.bound_box[6]))*.5));keep_parent(glove,hand);u=v=.47
  old=[glove,*glove.children_recursive]
 # Open fingers only during the gesture; the approved grip is restored at both endpoints.
 palm=node('Open palm pose',hand);parts=open_hand(palm,mat)
 rest={o:o.matrix_basis.copy() for o in d};fixed=root.matrix_world.copy()
 feet=[o for o in d if o.name.startswith(('Planted boot','Toe plant'))];foot_rest={o:o.matrix_world.copy() for o in feet}
 original_hand=hand.location.copy();first=1
 for clip,n in counts.items():
  s.timeline_markers.new(clip,frame=first)
  for i in range(n):
   s.frame_set(first+i);t=i/(n-1);a=amount(clip,t)
   for o,matx in rest.items():o.matrix_basis=matx
   origin=arm.location.copy();goal=origin+V((-.22,-.15,.78)) if clip=='Summon' else origin+V((-.23,-.68,.18))
   delta=goal-origin;goal=origin+delta.normalized()*min(delta.length,u+v-.03)
   target=original_hand.lerp(goal,a)
   # The endpoint is continuous; solve two links without moving the pelvis or planted boots.
   delta=target-origin
   if delta.length>u+v-.001:target=origin+delta.normalized()*(u+v-.001)
   mid=joint(origin,target,V((-.8,.1,-.2)),u,v)
   arm.rotation_euler=hinge(origin,mid,arm);lower.location=mid;lower.rotation_euler=hinge(mid,target,lower);hand.location=target
   hand.rotation_euler=rest[hand].to_quaternion().slerp(M.Rotation(0 if clip=='Summon' else m.pi/2,3,'X').to_quaternion(),a).to_euler()
   head.rotation_euler.x-=.19*a if clip=='Summon' else .035*a
   palm.scale=(a,a,a)
   for o in old:
    o.hide_render=a>.35;o.keyframe_insert(data_path='hide_render')
   for o in [arm,lower,hand,palm,head]:key(o)
   b.context.view_layer.update();assert (root.matrix_world.translation-fixed.translation).length<1e-6
   for o,matx in foot_rest.items():assert (o.matrix_world.translation-matx.translation).length<1e-6
  first+=n
 mask={'whip':('Braided leather','Whip grip','Belt clasp'),'scholar':('Staff shaft','Brass ferrule','Leather grip','Scroll pack'),'minister':('Hinged cover','Leather cover','Page block','Passage','Gilt cover','Embossed cross','Crossbar','Bible spine'),'boxer':('Knuckle','Closed fist','Folded thumb','Wound linen','Leather cuff','Cuff binding')}[style]
 export(s,prefix,mask)

if mode not in ('knight','knight-proof'):
 for style,prefixes in [('whip',['FieldWhip','CopperWhip','FieldWhipVest','CopperWhipVest']),('scholar',[x+y+z for x in ['OakStaff','BandedStaff'] for y in ['','Mantle'] for z in ['','Pack']]),('minister',['LeatherBible','GiltBible','LeatherBibleVestment','GiltBibleVestment']),('boxer',['LinenWrap','HideBracer','LinenWrapCloak','HideBracerCloak'])]:
  for prefix in prefixes[:1] if proof else prefixes:object_hero(prefix,style)

# Reuse the original Elias constructor so all equipment switches and bone attachments
# remain identical to the approved current model, rather than guessing hidden meshes.
import elias_guard
original_prepare=elias_guard.prepare
b.ops.wm.open_mainfile(filepath=str(base/'Guard/Elias.blend'),use_scripts=False);s=b.context.scene;s.frame_set(1)
original_actor=next(o for o in s.objects if o.type=='ARMATURE');bone_rest={p.name:p.matrix_basis.copy() for p in original_actor.pose.bones}
def knight_bake(c,actor,equip,prefix,materials):
 s=c.s;actor.animation_data_clear();s.timeline_markers.clear();d=s.objects
 # The shield stays strapped to the forearm while the gauntlet opens above its rim.
 wrist=c.joints['Grip1'][0];new=[]
 for i in range(4):
  length=[.25,.32,.30,.23][i]
  o=box('Extended gauntlet finger',wrist+V(((i-1.5)*.078,-.05,.12+length/2)),(.065,.10,length),b.data.materials['273747'],.016)
  o.parent=actor;o.parent_type='BONE';o.parent_bone='Grip1';o.matrix_parent_inverse=M.Translation(-actor.data.bones['Grip1'].tail_local);o['fingerLength']=length;new.append(o)
 # Preserve the original gauntlet palm and equipment; fingers visibly uncurl as the arm rises.
 first=1
 for clip,n in counts.items():
  s.timeline_markers.new(clip,frame=first)
  for i in range(n):
   s.frame_set(first+i);a=amount(clip,i/(n-1))
   for p in actor.pose.bones:p.matrix_basis=bone_rest[p.name]
   actor.pose.bones['Arm1'].matrix_basis=bone_rest['Arm1']@c.rot(-2.75*a if clip=='Summon' else -1.15*a,.10*a,-.28*a)
   actor.pose.bones['Elbow1'].matrix_basis=bone_rest['Elbow1']@c.rot(1.0*a if clip=='Summon' else -.30*a)
   actor.pose.bones['Grip1'].matrix_basis=bone_rest['Grip1']@c.rot((1.75 if clip=='Summon' else 1.15)*a)
   actor.pose.bones['Faith'].matrix_basis=M.Translation((.20*a,0,-1.22*a))
   actor.pose.bones['Helmet'].matrix_basis=bone_rest['Helmet']@c.rot(-.15*a if clip=='Summon' else 0)
   for j in range(2):actor.pose.bones['Silk'+str(j)].matrix_basis=bone_rest['Silk'+str(j)]@c.rot(.06*m.sin(i*.7+j)*a)
   for o in new:
    o.scale=(1,1,max(.001,a));o.location.z=wrist.z+.12+o['fingerLength']*.5*a;o.hide_render=a<.04;o.keyframe_insert(data_path='hide_render');key(o)
   for p in actor.pose.bones:
    for prop in ['location','rotation_quaternion','scale']:p.keyframe_insert(data_path=prop)
   assert actor.pose.bones['Root'].location.length<1e-6
  first+=n
 ice,white,silver,ivory,gold=materials
 def masks():
  for o,g in c.bound:
   mat=o.data.materials[0];o.color=(1,0,0,1) if mat in (ice,white) and g!='Spirit' else (0,1,0,1) if g=='Spirit' and mat in (ice,silver) else (0,0,1,1) if mat==ivory else (1,0,1,1) if mat==gold and g not in ('Spirit','Faith') else (0,0,0,1)
  for o in new:o.color=(0,0,0,1)
 for mask in [0] if proof else range(8):
  equip(mask);s.render.engine='CYCLES';s.view_settings.exposure=-.48;export(s,prefix(mask),'Elias',masks)
elias_guard.bake=knight_bake
sys.argv=['blender','--','guard']
runpy.run_path(str(base/'elias.py'),run_name='__main__')
