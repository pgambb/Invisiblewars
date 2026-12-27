"""Selah Bennett. Run Blender in background with -- sample or -- all from the prototype root."""
import bpy as b, math, sys
from math import sin,cos,pi
from mathutils import Vector
from pathlib import Path
root=Path.cwd()
out=root/'Invisible Wars/Assets/Content/Resources'
for f in ['CombatGuard','PrototypeArt']:(out/f).mkdir(parents=True,exist_ok=True)
art=out/'PrototypeArt'
b.ops.wm.read_factory_settings(use_empty=True)
b.context.preferences.filepaths.save_version=0
sc=b.context.scene
sc.render.engine='BLENDER_WORKBENCH'
sh=sc.display.shading
sh.light='STUDIO';sh.studio_light='paint.sl';sh.color_type='MATERIAL'
sh.show_cavity=True;sh.cavity_type='WORLD';sh.curvature_ridge_factor=1.2
sc.render.film_transparent=True;sc.render.image_settings.color_mode='RGBA'
sc.render.resolution_x=sc.render.resolution_y=448;sc.render.resolution_percentage=100
sc.view_settings.view_transform='Standard'
sc.display.render_aa='8'
def mat(name,h):
 m=b.data.materials.new(name)
 m.diffuse_color=[(int(h[i:i+2],16)/255)**2.2 for i in (0,2,4)]+[1]
 return m
skin,hair,curl,ivory,green,forest,gold,rose,boot,wood,eye,gem,shine=[mat(*p) for p in [
('Freckles','ffc294'),('Copper','a4411c'),('Braid','d96530'),('Linen','fff3cc'),('Mantle','176348'),
('Shadow','103a31'),('Gold','ffbc41'),('Bronze','d8814e'),('Leather','643b27'),('Walnut','85451e'),
('Lash','291912'),('Emerald','00e3a0'),('Wire','fff38d')]]
def place(o,n,pos,m,parent):
 o.name=n;o.parent=parent;o.location=pos
 if m:o.data.materials.append(m)
 return o
def null(n,p,par=None):
 o=b.data.objects.new(n,None);sc.collection.objects.link(o);o.empty_display_size=.04
 return place(o,n,p,None,par)
def ball(n,p,s,m,par,sub=2):
 b.ops.mesh.primitive_ico_sphere_add(subdivisions=sub,radius=1)
 o=place(b.context.object,n,p,m,par);o.scale=s;return o
def rod(n,a,c,r,m,par,r2=None,N=8):
 v=Vector(c)-Vector(a)
 b.ops.mesh.primitive_cone_add(vertices=N,radius1=r,radius2=r if r2==None else r2,depth=v.length)
 o=place(b.context.object,n,(Vector(c)+Vector(a))/2,m,par)
 o.rotation_euler=v.to_track_quat('Z','Y').to_euler()
 return o
def skirt(n,z,w,d,Z,W,D,m,par):
 o=rod(n,(0,0,z),(0,0,Z),w,m,par,W,14);o.scale.y=d/w;return o
def link(n,pts,r,m,par):
 for x,y in zip(pts,pts[1:]):rod(n,x,y,r,m,par)
body=null('Pelvis',(0,0,1.04))
torso=null('Breathing',(0,0,0),body)
head=null('Selah',(0,0,.61),torso)
legs=[]
for side in [-1,1]:
 leg=null('Boot pivot',(side*.163,-side*.036,0),body);legs.append(leg)
 rod('Boot',(0,0,-.95),(0,0,-.45),.065,boot,leg,.095)
 ball('Toe',(0,-.057,-.925),(.092,.16,.077),boot,leg)
 rod('Sole',(0,-.055,-1.04),(0,-.055,-.988),.104,eye,leg).scale.y=1.52
 for h in [-.79,-.65]:rod('Straps',(0,0,h),(0,0,h+.043),.087,wood,leg,.089)
skirt('Emerald underskirt',-.54,.37,.24,.02,.16,.1,green,body)
skirt('Ivory overdress',-.48,.39,.255,.05,.163,.12,ivory,body)
skirt('Embroidered hem',-.48,.392,.26,-.455,.383,.24,gold,body)
skirt('Blouse',-.035,.151,.114,.353,.205,.156,ivory,torso)
skirt('Belt',-.05,.19,.145,.055,.18,.13,boot,torso)
ball('Buckle',(0,-.148,0),(.052,.013,.047),gold,torso)
ball('Satchel',(-.2,-.11,-.082),(.091,.074,.107),wood,body)
for s in (-1,1):
 rod('Stitch',(s*.168,-.23,-.46),(s*.057,-.105,-.036),.007,gold,body)
 for k in range(5):
  x=s*(.155-.013*k);y=-.227+.013*k;z=-.425+.045*k
  rod('Olive',(x,y,z),(x+.045*s,y+.008,z+.04),.011,gold,body,.001)
 rod('Cord',(s*.087,-.125,.383),(0,-.183,.234),.007,wood,torso)
rod('Cross',(0,-.184,.15),(0,-.184,.25),.013,wood,torso)
rod('Cross',(-.037,-.184,.217),(.037,-.184,.217),.012,wood,torso)
rod('Neck',(0,0,.29),(0,0,.5),.081,skin,torso)
cape=null('Wind',(0,.095,.352),torso)
for i in range(8):
 x=i-3.5
 a=(x*.052,0,0);c=(x*.121-.125,.36+cos(i*3)*.045,-.82+.015*abs(x))
 rod('Cloak',a,c,.051,forest if i%3==0 else green,cape,.102,6)
 rod('Thread',Vector(c)+Vector((0,0,.016)),Vector(c)+Vector((0,0,.05)),.108,gold,cape,.105,6)
ball('Collar',(0,.048,.364),(.261,.165,.083),green,torso)
ball('Face',(0,-.028,.005),(.18,.18,.204),skin,head)
ball('Nose',(0,-.201,-.011),(.026,.031,.022),skin,head,1)
ball('Lips',(0,-.19,-.069),(.033,.014,.019),wood,head)
for s in [-1,1]:
 ball('Eye white',(s*.074,-.183,.02),(.04,.013,.024),ivory,head)
 ball('Eye',(s*.074,-.195,.02),(.02,.009,.024),forest,head)
 ball('Glint',(s*.074+.004,-.204,.028),(.006,.005,.007),ivory,head)
 rod('Brow',(s*.041,-.204,.064),(s*.113,-.165,.072),.009,boot,head,.005)
 ball('Ear',(s*.167,-.012,0),(.028,.035,.055),skin,head)
ball('Auburn crown',(0,.029,.052),(.203,.192,.2),hair,head)
locks=null('Hair wind',(0,.102,.04),head)
for i in range(6):
 x=(i-2.5)*.056
 for k in range(5):
  ball('Wave',(x-.025*k+sin(k*3+i)*.027,.068+.059*k,-.123*k),(.094,.083,.168),hair if i%3 else curl,locks,1)
for s in [-1,1]:
 for k in range(9):
  a=.145+k*.245
  ball('Crown braid',(s*.184*sin(a),-.163*cos(a),.198-.015*k),(.052,.054,.052),curl if k%2 else hair,head,2)
 ball('Fringe',(s*.102,-.133,.15),(.126,.064,.062),hair,head).rotation_euler.y=s*.53
 ball('Temple',(s*.161,-.092,.033),(.047,.041,.136),hair,head)
lyre=null('Seven-string lyre',(.185,-.302,.054),torso)
lyre.rotation_euler.y=.10
ball('Sound box',(0,0,.015),(.209,.068,.086),wood,lyre)
for s in [-1,1]:
 pts=[(s*x,0,z) for x,z in [(.127,.004),(.206,.102),(.211,.212),(.166,.379),(.18,.435),(.201,.434)]]
 link('Golden yoke',pts,.026,gold,lyre)
 for p in pts:ball('Joint',p,(.028,)*3,gold,lyre)
 for k in range(3):
  x=s*(.057+k*.026)
  rod('Olive leaf',(x,-.061,.004),(x+.036*s,-.063,.03),.01,gold,lyre,.001)
rod('Crossbar',(-.164,0,.37),(.164,0,.37),.017,gold,lyre)
for k in range(7):
 x=(k-3)*.037
 rod('String '+str(k+1),(x,-.022,.062),(x,-.022,.385),.0038,shine,lyre)
 ball('Peg',(x,0,.401),(.013,)*3,gold,lyre)
ball('Bezel',(0,-.066,.018),(.039,.016,.047),gold,lyre)
jewel=ball('Divine Reprisal',(0,-.078,.018),(.027,.017,.033),gem,lyre)
for s in [-1,1]:
 ball('Pauldron',(s*.205,0,.303),(.113,.13,.106),rose,torso)
 rod('Gold rim',(s*.205,0,.272),(s*.205,0,.296),.123,gold,torso)
rod('Sleeve',(.209,0,.26),(.304,-.059,.048),.087,ivory,torso,.068)
brace=rod('Bracer',(0,0,0),(0,0,1),.069,rose,torso,.043)
ball('Cradle',(.116,-.021,-.035),(.061,.066,.056),skin,lyre)
for i in range(4):rod('Grasp',(.152,-.064,-.042+i*.015),(.071,-.076,-.05+i*.018),.011,skin,lyre)
upper=rod('Playing arm',(0,0,0),(0,0,1),.088,ivory,torso,.075)
sleeve=ball('Elbow',(0,0,0),(.082,)*3,ivory,torso)
arm=rod('Cuff',(0,0,0),(0,0,1),.073,rose,torso,.044)
palm=null('Playing wrist',(0,0,0),torso)
ball('Palm',(.034,0,0),(.059,.035,.04),skin,palm)
fingers=[]
for i in range(4):
 fingers.append(rod('Plucking finger',(0,0,0),(0,0,1),.012,skin,torso,.008))
rod('Thumb',(.019,0,.009),(.07,0,.052),.014,skin,palm,.009)
def between(o,a,c):
 v=c-a;o.location=(c+a)/2;o.scale.z=v.length;o.rotation_euler=v.to_track_quat('Z','Y').to_euler()
cam=b.data.cameras.new('Orthographic');cam.type='ORTHO';cam.ortho_scale=2.23
sc.camera=b.data.objects.new('Camera',cam);sc.collection.objects.link(sc.camera)
sc.camera.location=(-4.8,-9,2.9);sc.camera.rotation_euler=(Vector((0,0,1.024))-sc.camera.location).to_track_quat('-Z','Y').to_euler()
def pose(kind,i,n):
 t=i/max(1,n-1);p=i*2*pi/n
 cast=kind=='Attack';a=sin(t*pi) if cast else 0
 guard=sin(t*pi) if kind=='Guard' else 0
 hit=sin(t*pi) if kind=='Hit' else 0
 fall=t if kind=='Fall' else 0
 walk=kind=='Walk'
 body.location.z=1.04-.11*abs(sin(p))*(1 if walk else 0)-fall*.64
 body.rotation_euler.x=fall*1.12
 for j,leg in enumerate(legs):leg.rotation_euler.x=(-1)**j*.47*sin(p) if walk else 0
 torso.rotation_euler=(.018*sin(p)-.105*a+.15*guard-.19*hit,.034*sin(p)-.13*hit,.09*a)
 head.rotation_euler=(-.065-.15*a+.044*sin(p+.21)+.11*guard,0,-.056*sin(p))
 cape.rotation_euler.x=.075*sin(p+.7)+.17*a
 locks.rotation_euler=(.113*sin(p+1.6),.128*cos(p+.3),.03)
 lyre.location.z=.055+.064*a+.091*guard
 lyre.rotation_euler.y=.10-.2*guard-.105*a
 lyre.rotation_euler.x=-.05-.29*guard
 between(brace,Vector((.304,-.059,.048)),lyre.location+lyre.rotation_euler.to_matrix()@Vector((.12,.03,-.035)))
 # In instrument space the index fingertip moves between adjacent strings, touching on alternating frames.
 k=[0,0,1,1,2,2,3,3,4,4,5,5,6,6,5,3,1,0][i] if cast else 0
 tip=lyre.location+lyre.rotation_euler.to_matrix()@Vector(((k-3)*.037,-.022-(.048 if cast and i%2 else 0),.19+.024*sin(3*p)))
 wrist=tip+Vector((-.131,-.066,-.037+.023*sin(p)))
 elbow=Vector((-.263+.085*a,-.236-.084*a,.128+.076*a+.033*guard))
 between(upper,Vector((-.21,0,.289)),elbow);sleeve.location=elbow
 between(arm,elbow,wrist);palm.location=wrist;palm.rotation_euler.y=-.21*sin(p)
 for j,f in enumerate(fingers):
  between(f,wrist+Vector((.062,0,.028-.017*j)),tip+Vector((-.009*j,-.016*j,-.019*j)))
 b.context.view_layer.update()
def render(path):
 sc.render.filepath=str(path);b.ops.render.render(write_still=True)
pose('Guard',0,7)
if sys.argv[-1]=='sample':
 render(root/'work/selah.png')
else:
 for plate in [0,1]:
  rose.diffuse_color=(.68,.32,.137,1) if not plate else (.77,.49,.23,1)
  for ornate in [0,1]:
   wood.diffuse_color=(.27,.08,.02,1) if not ornate else (.47,.204,.043,1)
   prefix='Selah'+('Gold' if ornate else '')+('Plate' if plate else '')
   for kind,n in [('Guard',7),('Attack',18),('Hit',3),('Fall',6),('Walk',6),('Stance',44)]:
    for i in range(n):
     pose(kind,i,n)
     render((out/'CombatGuard' if kind=='Stance' else art)/f'{prefix}{kind}_{i:02}.png')
 # Author the editable timeline after rendering so animation evaluation can never reset a sampled pose.
 rose.diffuse_color=(.68,.32,.137,1);wood.diffuse_color=(.27,.08,.02,1)
 start=1
 for kind,n in [('Stance',44),('Attack',18),('Guard',7),('Walk',6),('Hit',3),('Fall',6)]:
  sc.timeline_markers.new(kind,frame=start)
  for i in range(n):
   pose(kind,i,n)
   for obj in [body,head,torso,locks,cape,lyre,palm,sleeve,upper,arm,brace]+legs+fingers:
    for prop in ['location','scale','rotation_euler']:obj.keyframe_insert(data_path=prop,frame=i+start)
  start+=n
 sc.frame_end=start-1;sc.frame_set(1)
 b.ops.wm.save_as_mainfile(filepath=str(root/'art/blender/Selah.blend'))
