import bpy,math,random
from mathutils import Vector
from pathlib import Path
from math import sin,cos,pi
b=bpy; b.ops.wm.read_factory_settings(use_empty=True)
root=Path(__file__).resolve().parents[2]
out=root/'Invisible Wars/Assets/Resources/Fieldcraft'
out.mkdir(parents=True,exist_ok=True)
scene=b.context.scene
random.seed(23)
mats={}
def mat(name,h,metal=0):
 m=b.data.materials.new(name);m.use_nodes=True
 c=tuple((int(h[i:i+2],16)/255)**2.2 for i in [0,2,4])+(1,)
 m.diffuse_color=c
 p=m.node_tree.nodes['Principled BSDF'];p.inputs['Base Color'].default_value=c;p.inputs['Metallic'].default_value=metal
 mats[name]=m
for k,h in dict(oak='92502a',cut='cc8543',dark='442222',ink='271517',cloth='d09a55',straw='ffc747',twine='efbc77',red='bd3221',teal='17736e',pine='245451',white='f9df9a').items():mat(k,h)
mat('iron','525267',.48);mat('steel','98a2ae',.42);mat('edge','dad5c6',.4)
parts={}
def group(key,p):
 global parent
 parent=b.data.objects.new(key,None);scene.collection.objects.link(parent);parent.location=p;parts[key]=parent
def finish(m,rot=(0,0,0),bev=0):
 o=b.context.object;o.name=parent.name+' '+m;o.rotation_euler=rot
 b.ops.object.transform_apply(location=False,rotation=False,scale=True)
 o.data.materials.append(mats[m]);o.parent=parent;o.location-=parent.location
 if bev:
  mod=o.modifiers.new('Hand cut','BEVEL');mod.width=bev;mod.segments=1
 return o
def box(p,d,m,rot=(0,0,0),bev=.012):
 b.ops.mesh.primitive_cube_add(size=1,location=p);b.context.object.dimensions=d;return finish(m,rot,bev)
def orb(p,d,m,sub=2):
 b.ops.mesh.primitive_ico_sphere_add(subdivisions=sub,radius=1,location=p);b.context.object.scale=d;return finish(m)
def rod(a,z,r,m,r2=None,n=10):
 a=Vector(a);z=Vector(z);d=z-a
 b.ops.mesh.primitive_cone_add(vertices=n,radius1=r,radius2=r if r2==None else r2,depth=d.length,location=(a+z)/2)
 return finish(m,d.to_track_quat('Z','Y').to_euler())
group('Base',(0,0,0))
for i in (-1,1):
 box((0,.14*i,.06),(.8,.19,.12),'oak',(0,0,.09*i))
 for x in (-.32,.32):rod((x,.14*i,.11),(x,.14*i,.15),.031,'steel',n=6)
box((0,0,.136),(.39,.42,.045),'iron')
for i in (-1,1):
 for j in (-1,1):rod((i*.15,j*.15,.15),(i*.15,j*.15,.184),.025,'edge',n=6)
group('Coil',(0,0,.165))
curve=b.data.curves.new('Five turns','CURVE');curve.dimensions='3D';curve.bevel_depth=.022;curve.bevel_resolution=2
s=curve.splines.new('POLY');s.points.add(160)
for i,p in enumerate(s.points):
 u=i/160;p.co=(.098*cos(10*pi*u),.098*sin(10*pi*u),.38*u,1)
coil=b.data.objects.new('Spring',curve);scene.collection.objects.link(coil);coil.parent=parent;curve.materials.append(mats['iron'])
coil.shape_key_add(name='Straight')
for sign in (1,-1):
 key=coil.shape_key_add(name='Bend '+str(sign))
 for i,p in enumerate(key.data):
  u=i/160;v=s.points[i].co;p.co=(v.x+sign*.167*u*u,v.y,v.z-.092*u*u-sign*v.x*u*.78)
group('Body',(0,0,.545))
box((0,0,.57),(.32,.27,.05),'iron')
for i in [-1,1]:rod((i*.115,-.08,.59),(i*.115,-.08,.62),.023,'edge',n=6)
box((0,0,.78),(.14,.15,.41),'cut')
box((0,0,1.293),(1.15,.15,.15),'oak',(0,-.045,0))
orb((0,0,1.18),(.33,.247,.38),'cloth')
rod((0,0,.848),(0,0,1.09),.282,'cloth',.211,13)
for z in [.976,1.025]:
 b.ops.mesh.primitive_torus_add(major_radius=.242,minor_radius=.027,major_segments=22,minor_segments=6,location=(0,0,z));finish('twine',(0,.06,.1))
orb((.092,-.231,1),(.065,.046,.055),'twine')
for i in range(2):rod((.09,-.24,1),(.06+.13*i,-.29,.79+.05*i),.018,'twine')
orb((0,0,1.682),(.292,.257,.285),'cloth',3)
for x in [-.104,.104]:
 orb((x+.042,-.242,1.674),(.033,.022,.052),'ink')
 box((x+.042,-.247,1.755),(.17,.033,.046),'ink',(0,-.43 if x>0 else .43,.24),.004)
box((.045,-.255,1.59),(.112,.02,.017),'dark',(0,.05,0),.002)
for start,count,rad in [(1.12,6,.22),(1.56,6,.205)]:
 for i in range(count):
  z=start+.043*i; x=-rad+.012*sin(i)
  y=-.188 if start<1.5 else -.17
  rod((x,y,z),(x-.01,y,z+.047),.008,'dark')
  rod((x-.029,y+.013,z),(x+.026,y-.019,z+.015),.008,'dark')
group('Straw',(0,0,1.32))
for j in range(58):
 a=random.random()*pi*2;z=.89 if j<36 else 1.403;r=.25 if j<36 else .212
 length=random.uniform(.07,.18)
 rod((r*cos(a),r*sin(a),z),((r+length*.65)*cos(a),(r+length*.65)*sin(a),z+(-length if j<36 else length*.45)),.019,'straw' if j%3 else 'cut',.003,4)
group('Scarf',(.11,-.23,1.456))
orb((0,0,1.46),(.29,.264,.092),'red')
orb((.113,-.235,1.45),(.075,.053,.066),'red')
for x in [.02,.23]:rod((.112,-.245,1.44),(x,-.275,1.225+x*.26),.055,'red',.012,5)
group('Helmet',(0,0,1.815))
rod((0,0,1.778),(0,0,1.832),.402,'iron',.324,16)
rod((0,0,1.808),(0,0,2.048),.316,'steel',.224,13)
rod((0,0,2.04),(0,0,2.062),.229,'edge',.213,13)
for i in range(13):
 a=i*2*pi/13;orb((.298*cos(a),.298*sin(a),1.857),(.022,)*3,'edge',1)
for i in [-1,1]:box((.071*i,0,2.11),(.033,.052,.123),'iron')
box((0,0,2.17),(.171,.052,.035),'steel')
parent.rotation_euler.y=-.15
group('Sword',(.487,0,1.315))
box((.65,0,1.32),(.54,.11,.142),'cut',(0,-.065,0))
rod((.897,0,1.338),(1.045,0,1.357),.097,'cut',0,4)
box((.568,0,1.314),(.065,.16,.309),'oak')
orb((.571,-.086,1.32),(.027,)*3,'edge')
group('Shield',(-.477,-.226,1.25))
def disc(r,y,m):rod((-.477,y,1.25),(-.477,y-.052,1.25),r,m,n=16)
disc(.351,-.145,'iron');disc(.336,-.184,'steel');disc(.293,-.20,'teal')
for i in [-2,-1,0,1,2]:
 x=i*.111
 box((x-.477,-.254,1.25),(.009,.007,2*math.sqrt(.289**2-x*x)),'pine',bev=0)
for i in range(10):
 a=i*pi/5;orb((-.477+.312*cos(a),-.245,1.25+.312*sin(a)),(.019,)*3,'edge',1)
orb((-.477,-.249,1.25),(.124,.082,.124),'steel')
group('Plate',(0,0,1.25))
for z,r1,r2,m in [(1.04,.254,.32,'iron'),(1.098,.279,.366,'steel'),(1.369,.372,.33,'edge')]:
 rod((0,0,z),(0,0,z+(.27 if z==1.098 else .061)),r1,m,r2,10)
for x in [-.21,.21]:orb((x,-.28,1.341),(.024,)*3,'white')
box((0,-.332,1.29),(.093,.027,.093),'white',(0,.785,0))
# Orthographic cutouts share a registration frame for runtime joints.
b.ops.object.camera_add(location=(0,-7,1.15));cam=b.context.object;cam.rotation_euler.x=pi/2;cam.data.type='ORTHO';cam.data.ortho_scale=2.4;scene.camera=cam
for p,e in [((3,-4,5),620),((-4,-2,3),340),((0,2,4),440)]:
 b.ops.object.light_add(type='AREA',location=p);l=b.context.object;l.data.energy=e;l.data.shape='DISK';l.data.size=3;l.rotation_euler=(Vector((0,0,1))-l.location).to_track_quat('-Z','Y').to_euler()
scene.render.engine='CYCLES';scene.cycles.samples=5;scene.cycles.use_denoising=True
scene.render.resolution_x=scene.render.resolution_y=512;scene.render.resolution_percentage=100;scene.render.film_transparent=True
scene.view_settings.view_transform='AgX';scene.view_settings.look='AgX - Medium High Contrast'
scene.render.image_settings.color_mode='RGBA'
b.ops.wm.save_as_mainfile(filepath=str(root/'art/blender/Fieldcraft.blend'))
for k in parts:
 if k=='Coil':continue
 for name,p in parts.items():
  for o in p.children:o.hide_render=name!=k
 scene.render.filepath=str(out/(k+'.png'));b.ops.render.render(write_still=True)
