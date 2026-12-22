"""Original Night Pilferer model, rigid-weight skeletal rig and sprite takes. Blender 4.2."""
import bpy as b, math as m, sys, json
from pathlib import Path
from mathutils import Vector as V
ROOT=Path(__file__).resolve().parents[2]
OUT=ROOT/'Invisible Wars/Assets/Resources/NightPilferer'
REVIEW=ROOT/'work/night-pilferer'
OUT.mkdir(parents=True,exist_ok=True);REVIEW.mkdir(parents=True,exist_ok=True)
b.ops.wm.read_factory_settings(use_empty=True)
s=b.context.scene;s.render.engine='CYCLES';s.cycles.samples=20;s.cycles.use_denoising=True
s.render.resolution_x=s.render.resolution_y=384;s.render.resolution_percentage=100
s.render.image_settings.file_format='PNG';s.render.image_settings.color_mode='RGBA';s.render.film_transparent=True
s.render.fps=20;s.world=b.data.worlds.new('Moonlit studio');s.world.use_nodes=True
s.world.node_tree.nodes['Background'].inputs[0].default_value=(.16,.20,.28,1)
s.world.node_tree.nodes['Background'].inputs[1].default_value=.45
s.view_settings.view_transform='Standard';s.view_settings.look='Medium High Contrast'
b.context.preferences.filepaths.save_version=0
joints={};bound=[]
def mat(name,c,emit=0):
 a=b.data.materials.new(name);a.diffuse_color=(*c,1);a.use_nodes=True;n=a.node_tree.nodes['Principled BSDF']
 n.inputs['Base Color'].default_value=(*c,1);n.inputs['Roughness'].default_value=.8
 if emit:n.inputs['Emission Color'].default_value=(*c,1);n.inputs['Emission Strength'].default_value=emit
 return a
cloth=mat('Weathered charcoal purple',(.095,.07,.145));edge=mat('Faded hood seams',(.22,.16,.30))
skin=mat('Blue charcoal skin',(.12,.16,.20));ink=mat('Lightless face',(.004,.006,.013))
leather=mat('Worn stolen leather',(.24,.12,.07));patch=mat('Sack patches',(.38,.23,.12));rope=mat('Coarse rope',(.48,.36,.20))
gold=mat('Stolen brass',(.62,.36,.075));amber=mat('Amber eyes and grin',(1,.36,.025),3)
def bone(name,point,parent=None):joints[name]=(V(point),parent);return name
def mesh(name,g,a,verts,faces):
 d=b.data.meshes.new(name);d.from_pydata(verts,[],faces);d.update();o=b.data.objects.new(name,d);s.collection.objects.link(o);d.materials.append(a);bound.append((o,g));return o
def ell(name,g,a,p,scale):
 b.ops.mesh.primitive_ico_sphere_add(subdivisions=2,radius=1,location=p);o=b.context.object;o.name=name;o.scale=scale
 b.ops.object.transform_apply(location=False,rotation=False,scale=True);o.data.materials.append(a);bound.append((o,g));return o
def rod(name,g,a,p,q,r,r2=None,n=8):
 p,q=V(p),V(q);axis=(q-p).normalized();u=axis.orthogonal().normalized();v=axis.cross(u)
 vs=[pt+rad*(m.cos(i*m.tau/n)*u+m.sin(i*m.tau/n)*v) for pt,rad in [(p,r),(q,r if r2 is None else r2)] for i in range(n)]
 return mesh(name,g,a,vs,[(i,(i+1)%n,n+(i+1)%n,n+i) for i in range(n)]+[tuple(range(n-1,-1,-1)),tuple(range(n,2*n))])
def ring(name,g,a,center,rx,ry,zth=.018):
 cx,cy,cz=center
 for i in range(16):
  t=i*m.tau/16;u=(i+1)*m.tau/16
  rod(name,g,a,(cx+rx*m.cos(t),cy+ry*m.sin(t),cz),(cx+rx*m.cos(u),cy+ry*m.sin(u),cz),zth,n=6)
root=bone('Root',(0,0,.08));body=bone('Hunched spine',(0,.06,.65),root);head=bone('Hood and gaze',(0,-.14,1.08),body)
ell('Hunched torso',body,cloth,(0,.10,.81),(.28,.25,.37))
ell('Raised shoulder hump',body,cloth,(0,.13,1.02),(.31,.26,.22))
# Uneven ragged hem, made as a mesh rather than a human outfit reskin.
vs=[]
for row in range(2):
 for i in range(12):
  t=i*m.tau/12;vs.append((.31*m.sin(t),.08+.23*m.cos(t),(.64 if row==0 else .42+(.07 if i%2 else -.04))))
mesh('Tattered tunic hem',body,cloth,vs,[(i,(i+1)%12,12+(i+1)%12,12+i) for i in range(12)])
ring('Rope belt',body,rope,(0,.08,.65),.285,.245,.024)
for i in range(3):rod('Hanging rope ends',body,rope,(.06+i*.026,-.18,.65),(.08+i*.035,-.20,.40-i*.04),.013)
# Deep hood opening, hooked asymmetric point and stitched border.
outline=[(-.25,.98),(-.32,1.19),(-.25,1.40),(-.08,1.57),(.12,1.63),(.28,1.50),(.31,1.18),(.22,.98)]
inside=[(-.17,1.04),(-.22,1.19),(-.18,1.32),(-.07,1.38),(.07,1.38),(.20,1.31),(.22,1.18),(.15,1.03)]
verts=[(x,-.29,z) for x,z in outline]+[(x,-.40,z) for x,z in inside]+[(x*.8,.12,z-.04) for x,z in outline]
faces=[(i,(i+1)%8,8+(i+1)%8,8+i) for i in range(8)]+[(i,16+i,16+(i+1)%8,(i+1)%8) for i in range(8)]+[tuple(range(16,24))]
mesh('Pointed torn hood',head,cloth,verts,faces)
mesh('Shadow inside hood',head,ink,[(x,-.385,z) for x,z in inside],[tuple(range(8))])
for i in range(8):
 a=inside[i];c=inside[(i+1)%8];rod('Hood rolled seam',head,edge,(a[0],-.406,a[1]),(c[0],-.406,c[1]),.016,n=5)
for sign in [-1,1]:
 x=sign*.10
 mesh('Expressive amber eye',head,amber,[(x-sign*.064,-.412,1.249),(x+sign*.06,-.412,1.269),(x+sign*.042,-.416,1.203),(x-sign*.036,-.416,1.203)],[(0,1,2,3)])
 rod('Upper eye shadow',head,ink,(x-sign*.07,-.423,1.265),(x+sign*.065,-.423,1.284),.018,n=5)
for i in range(7):
 x=-.12+i*.038;z=1.12+.30*x*x+(.015 if i>3 else 0)
 mesh('Crooked grin tooth',head,amber,[(x,-.417,z+.019),(x+.027,-.417,z+.023),(x+.022,-.417,z-.006),(x+.005,-.417,z-.004)],[(0,1,2,3)])
# Long reaching arms with oversized articulated hands and crooked digits.
for sign,label in [(-1,'L'),(1,'R')]:
 upper=bone('Arm '+label,(sign*.27,.02,1.02),body);lower=bone('Forearm '+label,(sign*.38,-.03,.70),upper);hand=bone('Hand '+label,(sign*.42,-.18,.39),lower)
 rod('Sleeve '+label,upper,cloth,(sign*.26,.03,1.04),(sign*.38,-.03,.72),.115,.078)
 rod('Long forearm '+label,lower,skin,(sign*.38,-.03,.72),(sign*.42,-.18,.40),.066,.047)
 ell('Oversized palm '+label,hand,skin,(sign*.43,-.21,.34),(.105,.075,.13))
 for i in range(4):
  x=sign*(.36+i*.047);z=.28+(.018 if i in [0,3] else 0)
  finger=bone('Finger '+label+str(i),(x,-.23,z),hand)
  rod('Crooked finger proximal',finger,skin,(x,-.23,z),(x+sign*.016,-.28,z-.09),.021,.017,6)
  rod('Crooked finger tip',finger,skin,(x+sign*.016,-.28,z-.09),(x+sign*.006,-.34,z-.085),.018,.008,6)
 rod('Hooked thumb '+label,hand,skin,(sign*.36,-.22,.38),(sign*.30,-.29,.33),.032,.02)
 leg=bone('Bent leg '+label,(sign*.16,.08,.57),root);foot=bone('Foot '+label,(sign*.21,.0,.15),leg)
 rod('Short thigh '+label,leg,cloth,(sign*.16,.08,.58),(sign*.22,-.09,.31),.105,.08)
 rod('Bent shin '+label,leg,skin,(sign*.22,-.09,.31),(sign*.21,.0,.14),.065,.057)
 ell('Long bare foot '+label,foot,skin,(sign*.22,-.14,.095),(.12,.25,.085))
 for i in range(3):ell('Bare toe',foot,skin,(sign*(.16+i*.058),-.34,.075),(.035,.07,.037))
# Large sack mounted independently, with a tied mouth and patchwork.
sack=bone('Treasure sack',(.26,.28,.88),root)
ell('Bulging leather sack',sack,leather,(.29,.35,.73),(.29,.24,.34))
ell('Gathered sack neck',sack,patch,(.27,.33,1.00),(.13,.105,.13))
ring('Sack tie',sack,rope,(.27,.33,1.035),.12,.10,.017)
mesh('Sack patch',sack,patch,[(.48,.20,.55),(.56,.25,.72),(.53,.26,.88),(.45,.18,.79)],[(0,1,2,3)])
for i in range(5):rod('Sack stitches',sack,rope,(.49,.185,.58+i*.045),(.53,.22,.60+i*.045),.007,n=5)
rod('Sack carrying strap',body,leather,(.24,.34,1.02),(-.16,-.14,.94),.032,n=6)
for i in range(3):
 x=-.13+i*.11
 rod('Trinket chain',body,rope,(x,-.18,.64),(x,-.21,.49-i*.025),.009,n=5)
 ell('Stolen coin charm',body,gold,(x,-.22,.46-i*.025),(.043,.014,.047))
loot=bone('Spilled treasure',(0,0,.05),root)
coins=[]
for i in range(7):
 o=ell('Recoverable silver '+str(i),loot,gold,(.25+(i%3)*.085,-.08-(i//3)*.07,.06),(.035,.03,.009));coins.append(o)
# True armature with rigid weights per low-poly piece; all clips are editable actions.
data=b.data.armatures.new('Night Pilferer anatomy');rig=b.data.objects.new('Night Pilferer rig',data);s.collection.objects.link(rig)
b.context.view_layer.objects.active=rig;rig.select_set(True);b.ops.object.mode_set(mode='EDIT')
for name,(point,parent) in joints.items():
 bone_=data.edit_bones.new(name);bone_.head=point;bone_.tail=point+V((0,0,.12))
 if parent:bone_.parent=data.edit_bones[parent]
b.ops.object.mode_set(mode='OBJECT')
for o,g in bound:
 group=o.vertex_groups.new(name=g);group.add(list(range(len(o.data.vertices))),1,'REPLACE');mod=o.modifiers.new('Pilferer skeletal deformation','ARMATURE');mod.object=rig;o.parent=rig
rig.scale=(.88,)*3
for pb in rig.pose.bones:pb.rotation_mode='XYZ'
def rotation(name,x=0,y=0,z=0):rig.pose.bones[name].rotation_euler=tuple(m.radians(v) for v in (x,z,-y))
def shift(name,x=0,y=0,z=0):rig.pose.bones[name].location=(x,z,-y)
def area(name,pos,power,color,size):
 d=b.data.lights.new(name,'AREA');d.energy=power;d.color=color;d.shape='DISK';d.size=size;o=b.data.objects.new(name,d);s.collection.objects.link(o);o.location=pos;o.rotation_euler=(V((0,0,.8))-o.location).to_track_quat('-Z','Y').to_euler()
area('Soft key',(-3,-4,5),420,(.85,.90,1),4);area('Lavender rim',(3,3,3),500,(.5,.55,1),3);area('Warm eye side',(2,-4,2),110,(1,.72,.42),2)
d=b.data.cameras.new('Campaign sprite camera');cam=b.data.objects.new('Campaign sprite camera',d);s.collection.objects.link(cam);s.camera=cam
def camera(pos,target,scale):cam.location=pos;cam.rotation_euler=(V(target)-cam.location).to_track_quat('-Z','Y').to_euler();d.type='ORTHO';d.ortho_scale=scale
camera((4,-7,2.6),(0,0,.9),3.55)
clips={'Idle':24,'Run':12,'Scramble':12,'Inspect':20,'Grab':12,'Silver':12,'Hit':8,'Escape':16,'Defeat':20,'Appear':12,'Vanish':12,'Retreat':12}
start=1;manifest={}
for clip,count in clips.items():
 action=b.data.actions.new('Pilferer '+clip);action.use_fake_user=True;rig.animation_data_create();rig.animation_data.action=action
 for i in range(count):
  t=i/(count-1);wave=m.sin(t*m.tau);pulse=m.sin(t*m.pi)
  for pb in rig.pose.bones:pb.location=(0,0,0);pb.rotation_euler=(0,0,0);pb.scale=(1,1,1)
  if clip=='Idle':
   shift(body,z=.012*wave);rotation(body,z=3*wave);rotation(head,z=9*wave);rotation('Arm L',-30,-32);rotation('Arm R',-30,32);rotation('Forearm L',-35,-12-5*wave);rotation('Forearm R',-35,12+5*wave)
  if clip in ['Run','Scramble','Escape','Retreat']:
   cycle=t*m.tau*(2 if clip=='Escape' else 1);a=m.sin(cycle)
   crawl=clip in ['Scramble','Escape','Retreat']
   rotation(body,x=24 if crawl else 10);shift(root,z=(-.24 if crawl else 0)+.025*abs(a))
   if crawl:
    for label in ['L','R']:shift('Bent leg '+label,z=.20)
   for sign,label in [(-1,'L'),(1,'R')]:rotation('Bent leg '+label,x=sign*28*a);rotation('Arm '+label,x=-15-sign*38*a);rotation('Forearm '+label,x=-20+sign*15*a)
   rotation(sack,x=-12*a,z=10*a);rotation(head,x=-8,z=12*wave)
  if clip=='Inspect':
   rotation(head,x=18*pulse,z=-15*pulse);rotation(sack,x=12*pulse,z=-28*pulse);shift(sack,y=-.30*pulse)
   rotation('Arm R',-70*pulse,0,18*pulse);rotation('Forearm R',-30*pulse);rotation('Arm L',-40*pulse,0,-30*pulse)
  if clip in ['Grab','Silver']:
   rotation(body,x=12*pulse,z=-8*pulse);rotation('Arm R',-85*pulse,0,-12*pulse);rotation('Forearm R',-12*pulse);rotation('Hand R',y=-25*pulse)
   rotation('Arm L',-32*pulse,0,-12*pulse);rotation(head,z=-12*pulse)
   for k in range(4):rotation('Finger R'+str(k),x=50*max(0,m.sin((t-.35)*m.pi)))
  if clip=='Hit':rotation(body,x=-18*pulse,z=-12*pulse);rotation(head,x=-15*pulse);shift(root,y=.10*pulse)
  if clip=='Defeat':
   rotation(body,x=-35*min(1,t*2));shift(root,z=-.32*min(1,t*2));rotation(head,z=20*t)
   shift(sack,x=.10*t,y=-.38*t,z=-.28*t);rotation(sack,z=75*t)
   if t>.55:
    factor=max(.025,1-(t-.55)/.45)
    for pb in rig.pose.bones:
     if pb.name not in [root,loot,sack]:pb.scale=(factor,)*3
  if clip in ['Appear','Vanish']:
   f=t if clip=='Appear' else 1-t
   shift(root,z=-.15*(1-f))
   rig.pose.bones[body].scale=(max(.02,f),)*3
   for label in ['L','R']:rig.pose.bones['Bent leg '+label].scale=(max(.02,f),)*3
  rig.rotation_euler=(0,0,m.pi if clip in ['Escape','Retreat'] else 0)
  rig.keyframe_insert('rotation_euler',frame=start+i)
  for pb in rig.pose.bones:
   pb.keyframe_insert('rotation_euler',frame=start+i);pb.keyframe_insert('location',frame=start+i);pb.keyframe_insert('scale',frame=start+i)
 manifest[clip]={'start':start,'count':count,'fps':20};s.timeline_markers.new(clip,frame=start);start+=count+10
# Persist named actions. Rendering selects each explicitly.
s['Creature']='Night Pilferer';s['ReviewOnly']=False;s['HumanHeightRatio']=.64;s['BiblicalInspiration']='John 10:10; physical appearance is fictional game art.'
rig.animation_data.action=b.data.actions['Pilferer Idle'];s.frame_set(1)
for o in coins:o.hide_render=True
b.ops.wm.save_as_mainfile(filepath=str(ROOT/'art/blender/NightPilferer.blend'))
mode=sys.argv[sys.argv.index('--')+1:] if '--' in sys.argv else []
if 'proof' in mode:
 for name,pos in [('front',(0,-6,1.7)),('side',(6,0,1.7)),('three-quarter',(4,-7,2.6))]:
  camera(pos,(0,0,.85),2.35);s.render.resolution_x=s.render.resolution_y=640;s.render.filepath=str(REVIEW/(name+'.png'));b.ops.render.render(write_still=True)
else:
 for clip,info in manifest.items():
  if 'rear' in mode and clip not in ['Escape','Retreat']:continue
  rig.animation_data.action=b.data.actions['Pilferer '+clip];folder=OUT/clip;folder.mkdir(exist_ok=True)
  for i in range(info['count']):
   s.frame_set(info['start']+i)
   for o in coins:o.hide_render=not(clip=='Defeat' and i>=6 or clip=='Silver' and 4<=i<=9)
   s.render.filepath=str(folder/f'{i:03}.png');b.ops.render.render(write_still=True)
 (OUT/'Clips.json').write_text(json.dumps(manifest,indent=2)+'\n',encoding='utf-8')
 print('PASS Night Pilferer original rig and',sum(x['count'] for x in manifest.values()),'frames')
