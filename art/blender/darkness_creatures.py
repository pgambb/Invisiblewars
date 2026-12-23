"""Original darkness creatures. Blender 4.2: -- UncleanSpirit|RoaringLion proof|render.
Rigid-weight armatures and named editable actions; fixed camera/ground origin.
Campaign activation deliberately remains off until visual approval.
"""
import bpy as b, math as m, sys, json
from pathlib import Path
from mathutils import Vector as V, Quaternion
ROOT=Path(__file__).resolve().parents[2]
args=sys.argv[sys.argv.index('--')+1:] if '--' in sys.argv else []
kind=args[0] if args else 'UncleanSpirit'; mode=args[1] if len(args)>1 else 'proof'
assert kind in ('UncleanSpirit','RoaringLion')
frog=kind=='UncleanSpirit'; OUT=ROOT/'Invisible Wars/Assets/Resources/DarknessCreatures'/kind
REVIEW=ROOT/'work/darkness-creatures'/kind
OUT.mkdir(parents=True,exist_ok=True); REVIEW.mkdir(parents=True,exist_ok=True)
b.ops.wm.read_factory_settings(use_empty=True); b.context.preferences.filepaths.save_version=0
s=b.context.scene;s.render.engine='CYCLES';s.cycles.samples=12;s.cycles.max_bounces=3;s.cycles.use_denoising=True
s.render.resolution_x=s.render.resolution_y=384;s.render.resolution_percentage=100
s.render.image_settings.file_format='PNG';s.render.image_settings.color_mode='RGBA';s.render.film_transparent=True;s.render.fps=20
s.world=b.data.worlds.new('Creature studio');s.world.use_nodes=True;s.world.node_tree.nodes['Background'].inputs[0].default_value=(.18,.20,.30,1);s.world.node_tree.nodes['Background'].inputs[1].default_value=.4
s.view_settings.view_transform='Standard';s.view_settings.look='Medium High Contrast'
joints={};bound=[];legs=[]
def material(name,c,emission=0):
 a=b.data.materials.new(name);a.use_nodes=True;a.diffuse_color=(*c,1);p=a.node_tree.nodes['Principled BSDF'];p.inputs['Base Color'].default_value=(*c,1);p.inputs['Roughness'].default_value=.73
 if emission:p.inputs['Emission Color'].default_value=(*c,1);p.inputs['Emission Strength'].default_value=emission
 return a
skin=material('Obsidian violet skin' if frog else 'Charcoal lion fur',(.028,.019,.045) if frog else (.034,.038,.046))
light=material('Raised anatomical planes',(.085,.057,.12) if frog else (.085,.092,.105))
dark=material('Mouth and socket shadow',(.007,.006,.012));glow=material('Corrupted orange' if frog else 'Crimson eyes',(1,.13,.018) if frog else (1,.018,.025),2)
energy=material('Purple throat energy' if frog else 'Shadow mane seams',(.15,.018,.24) if frog else (.35,.018,.04),.65)
claw=material('Dark ivory claws and teeth',(.49,.43,.40));mane=material('Layered shadow mane',(.035,.027,.053));tongue=material('Violet tongue',(.27,.07,.25))
def joint(name,p,parent='Root',q=None):joints[name]=(V(p),V(q) if q else V(p)+V((0,0,.15)),parent);return name
joint('Root',(0,0,0),None);joint('Body',(0,.15,.65 if frog else .95));joint('Head',(0,-.45,.79 if frog else 1.38),'Body');joint('Jaw',(0,-.74,.64 if frog else 1.20),'Head');joint('Throat',(0,-.55,.48),'Body')
def mesh(name,g,a,vertices,faces):
 d=b.data.meshes.new(name);d.from_pydata(vertices,[],faces);d.update();o=b.data.objects.new(name,d);s.collection.objects.link(o);d.materials.append(a);bound.append((o,g));return o
def ell(name,g,a,p,scale,sub=2):
 b.ops.mesh.primitive_ico_sphere_add(subdivisions=sub,radius=1,location=p);o=b.context.object;o.name=name;o.scale=scale;b.ops.object.transform_apply(location=False,rotation=False,scale=True);o.data.materials.append(a);bound.append((o,g));return o
def rod(name,g,a,p,q,r,r2=None,n=7):
 p,q=V(p),V(q);axis=(q-p).normalized();u=axis.orthogonal().normalized();v=axis.cross(u)
 vs=[pt+radius*(m.cos(i*m.tau/n)*u+m.sin(i*m.tau/n)*v) for pt,radius in [(p,r),(q,r if r2 is None else r2)] for i in range(n)]
 return mesh(name,g,a,vs,[(i,(i+1)%n,n+(i+1)%n,n+i) for i in range(n)]+[tuple(range(n-1,-1,-1)),tuple(range(n,2*n))])
def limb(name,hip,knee,ankle,r1,r2):
 upper=joint(name+' upper',hip,q=knee);lower=joint(name+' lower',knee,q=ankle);foot=joint(name+' paw',ankle)
 rod(name+' upper muscle',upper,skin,hip,knee,r1,r2);ell(name+' joint',lower,light,knee,(r2,r2,r2))
 rod(name+' lower muscle',lower,skin,knee,ankle,r2,r2*.64)
 p=V(ankle);ell(name+' planted palm',foot,light,p+V((0,-.10,-.025)),(.13 if frog else .16,.21,.060))
 for i in range(3):
  x=p.x+(i-1)*(.09 if frog else .085);tip=(x,p.y-.34,p.z-.045)
  if frog:
   rod(name+' long hooked digit',foot,skin,(x,p.y-.14,p.z),(x,p.y-.28,p.z-.02),.026,.02)
  rod(name+' claw',foot,claw,(x,p.y-.22,p.z-.005),tip,.025,.002)
 legs.append((name,V(hip),V(knee),p))
if frog:
 ell('Broad amphibian body','Body',skin,(0,.15,.64),(.65,.72,.36));ell('Angular cranium','Head',skin,(0,-.45,.80),(.64,.43,.26))
 ell('Wide black mouth','Head',dark,(0,-.795,.665),(.49,.09,.13));ell('Heavy lower jaw','Jaw',light,(0,-.72,.57),(.53,.27,.105))
 ell('Translucent-looking charged throat sac','Throat',energy,(0,-.55,.43),(.34,.27,.23))
 for sign,label in [(-1,'L'),(1,'R')]:
  ell('Raised eye mound '+label,'Head',skin,(sign*.43,-.44,1.00),(.23,.24,.20))
  ell('Inset eye socket '+label,'Head',dark,(sign*.43,-.625,1.01),(.153,.055,.112))
  ell('Orange slit eye '+label,'Head',glow,(sign*.43,-.67,1.02),(.107,.026,.067))
  ell('Vertical pupil '+label,'Head',dark,(sign*.43,-.695,1.025),(.014,.008,.055))
  rod('Heavy angled brow '+label,'Head',light,(sign*.29,-.67,1.065),(sign*.57,-.58,1.14),.065,.045)
  limb('Fore '+label,(sign*.48,-.30,.68),(sign*.78,-.42,.34),(sign*.74,-.91,.09),.135,.085)
  limb('Hind '+label,(sign*.40,.48,.60),(sign*.88,.73,.34),(sign*.56,.15,.09),.29,.12)
  ell('Powerful folded haunch '+label,'Hind '+label+' upper',skin,(sign*.66,.61,.47),(.33,.38,.26))
  for i in range(5):
   y=-.05+i*.17;rod('Jagged dorsal ridge','Body',light,(sign*.30,y,.89),(sign*(.33+.04*(i%2)),y+.12,1.09-.045*i),.09,.006)
 for i in range(6):
  x=-.37+i*.148;rod('Small mouth tooth','Head',claw,(x,-.837,.715),(x,-.85,.655),.025,.002)
 joint('Tongue',(0,-.84,.66),'Head',(0,-1.0,.66));rod('Extensible supernatural tongue','Tongue',tongue,(0,-.84,.66),(0,-1.0,.66),.052,.035)
else:
 ell('Long feline ribcage','Body',skin,(0,.20,1.02),(.44,.93,.43));ell('Tapered abdomen','Body',skin,(0,.70,.89),(.32,.47,.30))
 ell('Massive shoulder girdle','Body',light,(0,-.39,1.14),(.53,.47,.52));ell('Feline skull','Head',skin,(0,-.84,1.48),(.35,.37,.32))
 ell('Jaw hinge','Jaw',skin,(0,-1.05,1.24),(.27,.27,.15));ell('Mouth opening','Head',dark,(0,-1.12,1.31),(.27,.12,.105))
 for sign,label in [(-1,'L'),(1,'R')]:
  ell('Muzzle pad '+label,'Head',light,(sign*.13,-1.15,1.44),(.18,.22,.13));ell('Rounded feline ear '+label,'Head',skin,(sign*.30,-.70,1.78),(.115,.085,.14))
  ell('Ear interior '+label,'Head',mane,(sign*.30,-.77,1.79),(.07,.018,.085))
  ell('Crimson feline eye '+label,'Head',glow,(sign*.255,-1.06,1.60),(.08,.035,.045));rod('Predatory brow '+label,'Head',light,(sign*.16,-1.08,1.67),(sign*.33,-.98,1.65),.05,.045)
  rod('Upper canine '+label,'Head',claw,(sign*.19,-1.25,1.38),(sign*.17,-1.25,1.23),.04,.005)
  limb('Fore '+label,(sign*.34,-.40,1.11),(sign*.37,-.48,.57),(sign*.39,-.68,.09),.25,.16)
  limb('Hind '+label,(sign*.31,.76,.99),(sign*.40,.48,.57),(sign*.39,.92,.09),.24,.12)
 ell('Broad feline nose','Head',dark,(0,-1.35,1.48),(.13,.075,.08))
 for row in range(3):
  for i in range(11):
   t=i*m.tau/11; x=m.sin(t)*(.43+row*.035);z=1.24+m.cos(t)*(.51+row*.025);y=-.69+row*.15
   rod('Layered mane lock','Head' if row==0 else 'Body',mane,(x,y,z),(x*1.23,y+.25,z-.20),.14,.012)
   if i%3==0:rod('Crimson mane seam','Body',energy,(x*.98,y+.025,z),(x*1.13,y+.22,z-.14),.016,.005)
 tailpoints=[(0,1.03,1.02),(0,1.48,1.05),(.12,1.78,1.22),(.30,1.92,1.34)]
 for i in range(3):
  name=joint('Tail '+str(i),tailpoints[i],'Root',tailpoints[i+1]);rod('Articulated tail segment',name,skin,tailpoints[i],tailpoints[i+1],.06-i*.01,.045-i*.009)
 ell('Shadow tail tuft','Tail 2',mane,tailpoints[-1],(.13,.17,.12))
# Every visible piece is rigid-weighted to an editable armature bone.
data=b.data.armatures.new(kind+' anatomy');rig=b.data.objects.new(kind+' rig',data);s.collection.objects.link(rig);b.context.view_layer.objects.active=rig;rig.select_set(True);b.ops.object.mode_set(mode='EDIT')
for name,(p,q,parent) in joints.items():
 bone=data.edit_bones.new(name);bone.head=p;bone.tail=q
 if parent:bone.parent=data.edit_bones[parent]
b.ops.object.mode_set(mode='OBJECT')
for o,g in bound:
 group=o.vertex_groups.new(name=g);group.add(list(range(len(o.data.vertices))),1,'REPLACE');modifier=o.modifiers.new('Creature skeleton','ARMATURE');modifier.object=rig;o.parent=rig
for pb in rig.pose.bones:pb.rotation_mode='QUATERNION'
def rotate(name,axis,angle):
 pb=rig.pose.bones[name];rest=data.bones[name].matrix_local.to_quaternion();world=Quaternion(V(axis),angle);pb.rotation_quaternion=rest.inverted()@world@rest

def translate(name,offset):rig.pose.bones[name].location=data.bones[name].matrix_local.to_quaternion().inverted()@V(offset)
def segment(name,start,end):
 p,q,_=joints[name];rest=data.bones[name].matrix_local.to_quaternion();rotation=(q-p).rotation_difference(V(end)-V(start));rig.pose.bones[name].rotation_quaternion=rest.inverted()@rotation@rest;translate(name,V(start)-p)
def solve_leg(name,hip,foot):
 old=next(l for l in legs if l[0]==name);_,h,k,f=old;a=(k-h).length;c=(f-k).length
 direction=foot-hip;length=min(direction.length,a+c-.0001);axis=direction.normalized();along=(a*a-c*c+length*length)/(2*length)
 bend=k-h-axis*(k-h).dot(axis)
 if bend.length<.0001:bend=V((1,0,0))
 knee=hip+axis*along+bend.normalized()*m.sqrt(max(0,a*a-along*along))
 segment(name+' upper',hip,knee);segment(name+' lower',knee,foot);translate(name+' paw',foot-f)
clips={'Idle':24,'Walk':16,'Attack':16,'Roar':20,'Pounce':16,'Hit':10,'Stun':16,'Defeat':20,'Appear':12,'Vanish':12}
manifest={};start=1
for clip,count in clips.items():
 action=b.data.actions.new(kind+' '+clip);action.use_fake_user=True;rig.animation_data_create();rig.animation_data.action=action
 for i in range(count):
  loop=clip in ('Idle','Walk','Stun');t=i/count if loop else i/(count-1);w=m.sin(t*m.tau);pulse=m.sin(t*m.pi)
  for pb in rig.pose.bones:pb.location=(0,0,0);pb.rotation_quaternion=Quaternion();pb.scale=(1,1,1)
  bodyoff=V((0,0,0));rootheight=0
  if clip=='Idle':
   rotate('Head',(0,0,1),.035*w);translate('Body',(0,0,.012*w));bodyoff.z=.012*w
   if frog:rig.pose.bones['Throat'].scale=(1+.13*(1+w)/2,)*3
  if clip=='Walk':
   bodyoff.z=.025*m.sin(t*m.tau*2);translate('Body',bodyoff)
  if clip in ('Attack','Pounce'):
   bodyoff.y=-.18*pulse;bodyoff.z=-.08*m.sin(min(1,t*3)*m.pi) if t<.34 else .04*pulse;translate('Body',bodyoff);rotate('Head',(1,0,0),-.15*pulse)
   if frog and clip=='Attack':rig.pose.bones['Tongue'].scale=(1,1+9*pulse,1);rotate('Jaw',(1,0,0),.30*pulse)
   if clip=='Pounce':rootheight=.36*pulse
  if clip=='Roar':
   rotate('Head',(1,0,0),-.24*pulse);rotate('Jaw',(1,0,0),.55*pulse)
   if frog:rig.pose.bones['Throat'].scale=(1+.65*pulse,)*3
  if clip=='Hit':rotate('Head',(0,1,0),-.18*pulse);bodyoff.y=.10*pulse;translate('Body',bodyoff)
  if clip=='Stun':rotate('Head',(0,0,1),.12*w);bodyoff.z=-.08;translate('Body',bodyoff)
  if clip=='Defeat':
   collapse=min(1,t*2);bodyoff.z=-.28*collapse;translate('Body',bodyoff);rotate('Head',(0,1,0),.38*collapse);rotate('Jaw',(1,0,0),.18*collapse)
  for li,(name,hip,knee,foot) in enumerate(legs):
   h=hip+bodyoff;f=foot.copy()
   if clip=='Walk':
    phase=(t+([0,.5,.5,0][li]))%1;f.y+=.22*m.cos(phase*m.tau);f.z+=.10*max(0,m.sin(phase*m.tau))
   if clip=='Pounce':f.y-=.22*pulse;f.z+=.12*pulse
   if clip=='Attack' and not frog and name=='Fore R':f.y-=.55*pulse;f.z+=.45*pulse
   solve_leg(name,h,f)
  if not frog:
   newtail=[V(p)+V((.065*k*m.sin(t*m.tau-k*.4),0,0)) for k,p in enumerate(tailpoints)]
   for k in range(3):segment('Tail '+str(k),newtail[k],newtail[k+1])
  translate('Root',(0,0,rootheight))
  if clip in ('Appear','Vanish'):translate('Body',(0,0,-.20*(1-t if clip=='Appear' else t)))
  for pb in rig.pose.bones:
   pb.keyframe_insert('rotation_quaternion',frame=start+i);pb.keyframe_insert('location',frame=start+i);pb.keyframe_insert('scale',frame=start+i)
 manifest[clip]={'start':start,'count':count,'fps':20,'loop':loop};s.timeline_markers.new(clip,frame=start);start+=count+5
# Fixed orthographic projection, matching existing three-quarter actors.
def aim(o,p):o.rotation_euler=(V(p)-o.location).to_track_quat('-Z','Y').to_euler()
for name,pos,power,color,size in [('Key',(-3,-5,5),500,(.88,.92,1),4),('Rim',(3,2,4),650,(.55,.50,1),3),('Front',(3,-4,2),150,(1,.72,.5),3)]:
 d=b.data.lights.new(name,'AREA');d.energy=power;d.color=color;d.size=size;o=b.data.objects.new(name,d);s.collection.objects.link(o);o.location=pos;aim(o,(0,0,.8))
d=b.data.cameras.new('Fixed battle camera');cam=b.data.objects.new('Fixed battle camera',d);s.collection.objects.link(cam);s.camera=cam;d.type='ORTHO'
def camera(pos,scale):cam.location=pos;aim(cam,(0,0,.95));d.ortho_scale=scale
camera((4,-7,2.8),4.6);rig.animation_data.action=b.data.actions[kind+' Idle'];s.frame_set(1)
s['Creature']=kind;s['ReviewOnly']=True;s['GroundOrigin']=[0.,0.,0.];s['ArtisticInterpretation']=True;s['Inspiration']='Revelation 16:13-14' if frog else '1 Peter 5:8'
b.ops.wm.save_as_mainfile(filepath=str(ROOT/'art/blender'/('Darkness'+kind+'.blend')))
if mode=='proof':
 s.render.resolution_x=s.render.resolution_y=640
 for name,pos in [('front',(0,-7,2.3)),('side',(7,0,2.3)),('three-quarter',(4,-7,2.8))]:
  camera(pos,3.3 if frog else 4.3);s.render.filepath=str(REVIEW/(name+'.png'));b.ops.render.render(write_still=True)
else:
 for clip,info in manifest.items():
  rig.animation_data.action=b.data.actions[kind+' '+clip];folder=OUT/clip;folder.mkdir(exist_ok=True)
  for i in range(info['count']):
   s.frame_set(info['start']+i);s.render.filepath=str(folder/f'{i:03}.png');b.ops.render.render(write_still=True)
 (OUT/'Clips.json').write_text(json.dumps(manifest,indent=2)+'\n')
print('PASS original creature',kind,'bones',len(joints),'pieces',len(bound),'clips',len(clips))
