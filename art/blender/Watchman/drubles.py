"""Blender 4.2. Rigid articulated guard rig, frame-baked IK and independent chain links."""
import bpy as b, math, os, sys, json
from mathutils import Vector as V, Euler, Quaternion as Q
from math import pi,cos,sin,sqrt
from pathlib import Path
os.chdir(Path(__file__).parent)
b.ops.wm.read_factory_settings(use_empty=True)
scene=b.context.scene
scene.render.engine='BLENDER_WORKBENCH'
scene.render.film_transparent=True
scene.render.fps=30
scene.display.render_aa='16'
sh=scene.display.shading
sh.light='STUDIO';sh.studio_light='paint.sl';sh.color_type='MATERIAL'
sh.show_cavity=True;sh.cavity_type='WORLD';sh.curvature_ridge_factor=1.2
sh.show_specular_highlight=True
scene.render.image_settings.color_mode='RGBA'
scene.view_settings.view_transform='Standard'
def mat(name,c,metal=0):
 m=b.data.materials.new(name)
 m.diffuse_color=tuple((int(c[i:i+2],16)/255)**2.2 for i in (0,2,4))+(1,)
 m.metallic=metal;m.roughness=.45 if metal else .82
 return m
hood=mat('Midnight fleece','313854');rim=mat('Hems','151e34');nav=mat('Denim','384969');seam=mat('Stitching','526282')
leather=mat('Saddle','844328');lt=mat('Oiled','b66732');dark=mat('Sole','352324');glove=mat('Glove','693419')
tan=mat('Canvas','c58241');och=mat('Harness','ffa415');gold=mat('Deliverance','ffb41b',.46);steel=mat('Gunmetal','616776',.65);silver=mat('Clasps','cebb92',.45)
hair=mat('Hair','532719');beard=mat('Beard','7c391c');skin=mat('Skin','ed9655');nose=mat('Nose','d77547')
white=mat('White','fff0cd');ink=mat('Pupils','221821');red=mat('Rust','a83f21');olive=mat('Pack','77603a');paper=mat('Pages','f3c07c')
Z=V((0,0,1));zero=V((0,0,0))
def node(name,parent=None,pos=(0,0,0)):
 o=b.data.objects.new(name,None);scene.collection.objects.link(o)
 o.parent=parent;o.location=pos;o.empty_display_size=.08;o.rotation_mode='QUATERNION'
 return o
root=node('DRUBLES | Ground pivot')
def part(p,c,a,r,m,rot=(0,0,0),name='Panel'):
 o=b.context.object;o.parent=p;o.name=name;o.location=a;o.scale=r;o.rotation_euler=rot;o.data.materials.append(c)
 return o
def box(p,c,a,r,bev=.2,rot=(0,0,0),name='Panel'):
 b.ops.mesh.primitive_cube_add(size=2)
 o=part(p,c,a,r,None,rot,name)
 if bev:
  d=o.modifiers.new('Edge','BEVEL');d.width=bev;d.segments=1
 return o
def egg(p,c,a,r,rot=(0,0,0)):
 b.ops.mesh.primitive_uv_sphere_add(segments=12,ring_count=8,radius=1)
 return part(p,c,a,r,None,rot,'Form')
def rod(p,c,a,r,k=1,rot=(0,0,0),n=10):
 b.ops.mesh.primitive_cone_add(vertices=n,radius1=1,radius2=k,depth=2)
 return part(p,c,a,r,None,rot,'Band')
def line(p,c,a,d,w,k=1):
 a=V(a);d=V(d);u=d-a
 return rod(p,c,(a+d)/2,(w,w,u.length/2),k,Z.rotation_difference(u.normalized()).to_euler(),8)
def cross(p,a,r,c=white):
 x,y,z=a
 box(p,c,a,(r*.2,.012,r),.05);box(p,c,(x,y,z+.28*r),(.72*r,.014,.18*r),.05)
hip=node('Pelvis',root);body=node('Thorax',root);head=node('Head',root)
box(hip,nav,(0,0,-.06),(.355,.25,.21),.34)
box(hip,dark,(0,0,.07),(.39,.282,.072))
box(hip,silver,(0,-.287,.07),(.105,.035,.07));box(hip,glove,(0,-.32,.07),(.072,.01,.045))
for s in [-1,1]:
 box(hip,leather,(s*.25,-.282,.07),(.032,.017,.08))
box(hip,leather,(.402,-.15,-.046),(.147,.096,.19),.1,(0,-.15,.16),'Bible')
box(hip,paper,(.41,-.15,-.04),(.134,.088,.19),.1)
cross(hip,(.414,-.257,-.035),.087)
rod(body,hood,(0,0,.48),(.41,.313,.374),1.13)
box(body,ink,(0,-.292,.478),(.186,.046,.36))
for i in range(4):box(body,red,(0,-.34,.23+.157*i),(.157,.013,.037),0)
egg(body,hood,(0,.21,.88),(.518,.296,.24))
box(body,olive,(0,.4,.46),(.369,.207,.398),.31,name='Canvas rucksack')
box(body,glove,(0,.606,.472),(.3,.06,.28))
box(body,olive,(0,.669,.602),(.328,.05,.144))
for s in [-1,1]:
 box(body,hood,(s*.279,-.25,.479),(.152,.095,.367),.15,(0,s*.079,0))
 box(body,silver,(s*.133,-.348,.48),(.013,.009,.353),0,(0,s*.08,0))
 box(body,och,(s*.358,-.322,.54),(.057,.043,.432),.13,(0,s*.12,0))
 box(body,och,(s*.401,-.004,.93),(.058,.348,.046))
 box(body,och,(s*.268,.344,.856),(.231,.037,.053),.1,(0,s*-.48,0))
 box(body,leather,(s*.183,.708,.422),(.036,.025,.163))
 box(body,silver,(s*.183,.736,.427),(.049,.02,.044))
box(body,och,(0,-.375,.48),(.402,.036,.052))
box(body,silver,(0,-.413,.48),(.086,.021,.071));box(body,dark,(0,-.438,.48),(.05,.01,.044))
cross(body,(.228,-.358,.656),.084)
rod(body,skin,(0,0,1.01),(.206,.206,.17))
for s in [-1,1]:
 for j,c in enumerate([rim,hood,rim]):
  rod(body,c,(s*(.319+.06*j),-.306-.045*j,.979),(.162,.162,.047),1,(0,pi/2,-s*.76))
 cross(body,(s*.446,-.465,.983),.061)
# Head origin at neck
egg(head,hair,(0,.024,.423),(.444,.425,.46))
box(head,skin,(0,-.09,.39),(.395,.364,.336),.42)
box(head,beard,(0,-.173,.158),(.39,.344,.215),.48)
box(head,hair,(0,-.244,.16),(.356,.293,.155),.45)
for s in [-1,1]:
 egg(head,skin,(s*.40,-.014,.357),(.092,.083,.124))
 box(head,hair,(s*.363,-.182,.34),(.044,.14,.158),.25)
 box(head,beard,(s*.284,-.395,.20),(.08,.108,.139),.35,(0,s*.32,0))
 box(head,white,(s*.16,-.446,.443),(.114,.036,.072),.39,(0,-s*.11,0))
 egg(head,ink,(s*.16+.012,-.48,.442),(.043,.018,.061))
 egg(head,white,(s*.16+.024,-.497,.458),(.011,.008,.012))
 box(head,hair,(s*.167,-.476,.536),(.153,.038,.037),.3,(0,-s*.24,0))
 box(head,beard,(s*.096,-.533,.245),(.126,.055,.052),.35,(0,s*.196,0))
for i in range(-2,3):egg(head,beard,(i*.079,-.448,.079+.01*abs(i)),(.064,.072,.087))
box(head,skin,(0,-.477,.34),(.078,.081,.061),.39)
box(head,ink,(0,-.55,.177),(.106,.013,.014),.22)
egg(head,tan,(0,.012,.666),(.488,.46,.323))
rod(head,tan,(0,0,.679),(.48,.447,.076),.99)
egg(head,rim,(0,-.38,.636),(.491,.409,.060),(-.074,0,0))
egg(head,lt,(0,0,.99),(.051,.05,.024))
for a in [-2.3,-.72,.72,2.3]:
 for i in range(5):
  def hat(t):return (.489*sin(a)*cos(t),-.466*cos(a)*cos(t),.68+.316*sin(t))
  line(head,lt,hat(.307*i),hat(.307*(i+1)),.009)
box(head,glove,(0,.452,.687),(.19,.016,.037))
arms=[];legs=[]
for s,side in [(-1,'Right'),(1,'Left')]:
 u,f,g=[node(side+' '+name,root) for name in ('Sleeve','Forearm','Glove')]
 arms.append((u,f,g))
 rod(u,hood,(0,0,.45),(.193,.195,.56),.87);egg(u,hood,(0,0,.092),(.198,.196,.316))
 rod(f,rim,(0,0,.087),(.181,.177,.158),.94)
 rod(f,skin,(0,0,.482),(.145,.143,.347),.72)
 rod(f,leather,(0,0,.78),(.151,.151,.141),.93)
 rod(f,dark,(0,0,.69),(.156,.157,.026))
 box(g,glove,(0,0,0),(.142,.146,.147),.37)
 for i in range(4):box(g,leather,((i-1.5)*.066,-.12,.008),(.036,.063,.097),.36)
 box(g,lt,(-s*.113,-.093,-.024),(.062,.073,.102),.39,(-.4,s*.4,0))
 t,l,o=[node(side+' '+name,root) for name in ('Thigh','Calf','Boot')]
 legs.append((t,l,o))
 rod(t,nav,(0,0,.5),(.192,.195,.57),.89)
 rod(l,nav,(0,0,.427),(.166,.167,.539),.9)
 egg(l,nav,(0,0,.042),(.172,.181,.264))
 rod(l,seam,(0,0,.735),(.174,.174,.074))
 rod(o,leather,(0,0,.056),(.16,.16,.133),1.04)
 box(o,dark,(0,-.089,-.151),(.196,.31,.058),.19)
 box(o,leather,(0,-.089,-.04),(.185,.303,.113),.35)
 box(o,lt,(0,-.296,-.054),(.181,.11,.087),.31)
 for i in range(3):box(o,dark,(0,-.203+.024*i,.05+i*.041),(.121,.048,.015))
# Steel links in alternating planes
links=[]
for i in range(47):
 p=node('Chain %02d'%i,root);links.append(p)
 b.ops.mesh.primitive_torus_add(major_radius=.05,minor_radius=.016,major_segments=12,minor_segments=5)
 part(p,steel if i%2 else rim,zero,(1,1.88,1),None,(pi/2,0,0),'Weld')
wrap=[]
for i in range(19):
 p=node('Binding %02d'%i,root);wrap.append(p)
 b.ops.mesh.primitive_torus_add(major_radius=.051,minor_radius=.017,major_segments=12,minor_segments=5)
 part(p,steel if i%2 else rim,zero,(1,1.88,1),None,(pi/2,0,0),'Cinch')
hook=node('Hook of Deliverance',root)
rod(hook,gold,(0,0,-.054),(.087,.077,.066),.64)
a=[(0,0,-.075),(-.096,0,-.19),(-.106,0,-.281),(-.054,0,-.338),(.035,0,-.35),(.113,0,-.287),(.116,0,-.195)]
for i,(v,d) in enumerate(zip(a,a[1:])):
 line(hook,gold,v,d,.063-i*.006,.19 if i==5 else .99)
 egg(hook,gold,v,(.063-i*.006,)*3)
line(hook,silver,(0,0,-.118),(.114,0,-.237),.017)
cross(hook,(0,-.08,-.055),.042)
R=V((.66913,-.743145,0));D=V((-.743145,-.66913,0))
camera=b.data.cameras.new("Portrait");cam=b.data.objects.new('Fixed camera',camera)
scene.collection.objects.link(cam);scene.camera=cam;camera.type='ORTHO'
def view(angle,center,scale,w,h,tilt=.105):
 scene.render.resolution_x=w;scene.render.resolution_y=h
 camera.ortho_scale=scale
 cam.location=V(center)+V((-sin(angle)*cos(tilt),-cos(angle)*cos(tilt),sin(tilt)))*20
 cam.rotation_euler=(V(center)-cam.location).to_track_quat('-Z','Y').to_euler()


def seq(t,*keys):
 if t<=keys[0][0]:return keys[0][1]
 for (a,x),(d,y) in zip(keys,keys[1:]):
  if t<=d:
   f=(t-a)/(d-a);return x+(y-x)*f*f*(3-2*f)
 return keys[-1][1]
def pulse(t,a,m,d):return seq(t,(a,0.),(m,1.),(d,0.))
def lerp(v,d,f):return v+(d-v)*f
def pose(o,v,r=(0,0,0),z=1):
 o.location=v;o.rotation_quaternion=r if isinstance(r,Q) else Euler(r).to_quaternion()
 o.scale=(1,1,z)
 if frame:
  for k in ['location','rotation_quaternion','scale']:o.keyframe_insert(data_path=k,frame=frame)
def ik(j,a,d,pole,length):
 u=(d-a).normalized();norm=pole-u*pole.dot(u)
 mid=(a+d)*.5+norm.normalized()*sqrt(max(.002,length**2-((d-a).length*.5)**2))
 for o,x,y in [(j[0],a,mid),(j[1],mid,d)]:
  pose(o,x,Z.rotation_difference((y-x).normalized()),(y-x).length)
 return mid
def stage(x,y):return R*((x-300)/80)+Z*((520-y)/79.56)
def screen(v):return [round(300+v.dot(R)*80,2),round(520-(v.z*.99449-v.dot(D)*.1048)*80,2)]
def run(c,t):
 idle=c=='Guard';strike=c=='Strike';call=c=='Call';win=c=='Victory';fall=c=='Defeat'
 stand=c=='Stand';right=c=='Straight';fail=c=='Failed';partial=c=='Partial'
 attack=c in ['Straight','Hook','Upper','Ground','Partial','Failed','Stand']
 breathe=sin(t*pi*2/1.8) if idle else 0
 load=pulse(t,0,.30,.50) if attack else pulse(t,0,.22,.39) if strike or call else 0
 impact=.63 if fail else .5
 drive=pulse(t,impact-.17,impact,impact+.28) if attack else 0
 recoil=pulse(t,.5,.72,1.06) if partial or fail or c=='Hit' else 0
 dodge=pulse(t,.08,.49,1.04) if c=='Dodge' else 0
 collapse=seq(t,(0,0),(.32,.32),(.85,1)) if fall else 0
 throw=pulse(t,.22,.445,.88) if strike or call else 0
 pull=pulse(t,.73,1.08,1.42) if call else pulse(t,.62,.83,1.06) if strike else 0
 lift=pulse(t,.96,1.355,1.6) if call else 0
 slam=pulse(t,1.37,1.62,1.97) if call else 0
 kick=pulse(t,1.92,2.15,2.45) if call else 0
 adjust=pulse(t,.38,.82,1.35) if win else pulse(t,.68,.94,1.25) if c=='Upper' else 0
 salute=pulse(t,1.,1.44,1.99) if win else 0
 ground=drive if c=='Ground' else 0
 lean=.065+.19*load+.18*drive-.32*pull+.31*slam-.29*kick-.49*recoil+.36*dodge+.42*collapse+.32*ground
 yaw=.04*breathe-.19*load+.32*throw+(-.45 if not right else .48)*drive-.3*pull+.36*slam-.28*kick
 shift=.11*breathe-.13*load+.21*drive+.17*throw-.21*pull-.16*kick+.15*slam-.42*dodge-.25*recoil
 base=R*(-.145*recoil)
 pelvis=base+V((0,0,1.233+.042*breathe-.163*load-.062*drive-.12*recoil-.13*throw-.143*slam-.34*dodge-.73*collapse-.34*ground))+R*shift
 leanQ=Euler((lean,-.085*pull+.08*drive,yaw)).to_quaternion()
 pose(hip,pelvis,(0,.03*breathe,yaw*.64))
 pose(body,pelvis,leanQ)
 skull=pelvis+leanQ@V((0,0,.987))
 pose(head,skull,(lean*.46+.25*collapse-.23*salute,.07*load-.13*recoil,yaw*.4+.176))
 for j,s in enumerate([-1,1]):
  p=pelvis+V((s*.202,0,-.047))
  foot=base+V((s*.373,-s*.302,.209))
  foot+=Z*(.68*kick if j else 0)+R*(1.04*kick if j else 0)
  if j:foot+=R*(.16*throw+.07*drive)
  pose(legs[j][-1],foot,(-.57*kick if j else 0,0,.21*s))
  ik(legs[j],p,foot,V((s*.32,-1,.46)),.549)
 wrists=[]
 belt=pelvis+V((-.431,-.253,.056))
 for j,s in enumerate([-1,1]):
  start=pelvis+leanQ@V((.438*s,-.016,.821))
  tip=pelvis+V((s*.519,-.574 if j else -.515,.88 if j else .23))
  if c=='Portrait':tip=V((s*.757,-.486,1.29))
  tip+=Z*(s*.049*breathe)+R*(.07*breathe)
  if attack and j==int(not right):
   tip+=R*(-.34*load)+Z*(.11 if c!='Upper' else -.31)*load
   aim=V((s*.29,-1.368,2.56 if c=='Upper' else 2.47))
   if c=='Ground':aim=V((.335,-1.033,.57))
   if fail:aim=V((.45,-.636,1.59))
   tip=lerp(tip,aim,drive)-R*(.28*recoil)
  if right:
   if not j:tip=lerp(tip,belt,pulse(t,0,.135,.314)+pulse(t,.73,.89,1.06))
  if not j:
   tip+=R*(-.45*load+.42*throw-.13*pull)-Z*(.16*load)
   tip=lerp(tip,V((-.34,-1.023,1.946)),throw)
   tip=lerp(tip,V((-.61,-.147,2.147)),pull)
   tip=lerp(tip,V((-.44,-.42,2.961)),lift)
   tip=lerp(tip,V((-.362,-1.19,1.16)),slam)
   if stand:tip=lerp(tip,V((-.226,-1.23,1.987)),pulse(t,.5,.73,1.07))
  else:
   if call:tip=lerp(tip,V((.296,-.948,2.26)),pulse(t,0,.155,.33))
   tip=lerp(tip,skull+V((.297,-.635,.636)),adjust)
   tip=lerp(tip,skull+V((.54,-.348,.82)),salute)
  tip=lerp(tip,V((s*.56,-.60,.169)),collapse)
  tip=lerp(tip,pelvis+V((s*.49,-.39,.49)),dodge)
  mid=ik(arms[j],start,tip,V((s*.61,.23,-1)),.482)
  pose(arms[j][2],tip,(-.22+.68*drive,.08*s,yaw*.59))
  wrists.append(tip)
  if attack and j==int(not right):fist=tip;elbow=mid
 grip=wrists[0]
 if right:grip=lerp(grip,belt,seq(t,(0,0),(.135,1),(.89,1),(1.06,0)))
 resting=grip+Z*(-min(.704,grip.z-.415))+R*(.086*breathe-.22*load+.31*pull)+D*.117
 end=resting;cast=0
 if call or strike:
  cast=seq(t,(.35,0),(.70 if call else .5667,1), (1.72 if call else .6,1),(2.04 if call else .936,0))
  end=lerp(resting,stage(798,405),cast)
  if call and t>=.7:
   end=seq(t,(.7,stage(798,405)),(.9,stage(789,403)),(1.1,stage(549,302)),(1.347,stage(304,210)),(1.411,stage(293,215)),(1.6,stage(422,455)),(1.72,stage(422,455)),(2.04,resting))
 if stand:end=lerp(end,wrists[1]+D*.152,pulse(t,.1,.46,.67))
 length=(end-grip).length
 n=min(len(links),max(1,round(length/.147)))
 bow=(Z*(-.05-.49*sin(pi*cast)) if cast>0 else R*.056)
 def pt(f):return lerp(grip,end,f)+bow*sin(pi*f)
 for i,p in enumerate(links):
  f=(i+.5)/n;diff=pt(f+.5/n)-pt(f-.5/n)
  if i<n:pose(p,pt(f),Z.rotation_difference(diff.normalized())@Q(Z,.6+i*pi/2),diff.length/.148)
  else:pose(p,grip,Q(),.08)
 bind=seq(t,(.66,0),(.78,1),(1.69,1),(1.86,0)) if call else 0
 def ring(f):
  ang=pi*1.76*f*bind
  return end+R*(.528*sin(ang))+D*(.55*(cos(ang)-1))+Z*(.215*f*bind)
 for j,p in enumerate(wrap):
  a=ring(j/19);v=ring((j+1)/19)
  if bind>.03:pose(p,(a+v)/2,Z.rotation_difference((v-a).normalized())@Q(Z,.8+j*pi/2),(v-a).length/.148)
  else:pose(p,grip,Q(),.06)
 pose(hook,end,(0,-cast*1.38+.27*load,.24+cast*.35))
 return dict(hook=screen(end),hand=screen(grip),fore=screen(elbow if attack else grip),fist=screen(fist if attack else wrists[1]),eye=screen(skull+V((0,-.47,.44))),links=[screen(pt((i+.5)/n)) for i in range(n)])
frame=0
args=sys.argv[sys.argv.index('--')+1:]
def still(path):
 scene.render.filepath=str(Path(path).absolute());b.ops.render.render(write_still=True)
run('Portrait',0)
if 'preview' in args:
 for name,deg in [('Front',0),('ThreeQuarter',42),('Side',90),('Rear',180)]:
  view(deg*pi/180,(0,0,1.61),4.15,780,860,.079)
  still('Views/'+name+'.png')
view(.837756,R*4.25+Z*2.011,16,1280,720)
frames={};frame=1
for name,duration in [('Guard',54),('Strike',36),('Straight',34),('Hook',34),('Upper',39),('Ground',34),('Partial',34),('Failed',34),('Stand',34),('Dodge',34),('Call',78),('Victory',60),('Defeat',33),('Hit',34)]:
 scene.timeline_markers.new(name,frame=frame)
 for i in range(duration):
  frames[f'{name}{i:02}']=run(name,i/30);frame+=1
scene.frame_start=1;scene.frame_end=frame-1;scene.frame_set(1)
scene.render.filepath='//Render/'
scene.render.image_settings.compression=12
scene.display.render_aa='8'
scene.camera.data.passepartout_alpha=1
b.context.preferences.filepaths.save_version=0
b.ops.wm.save_as_mainfile(filepath=str(Path('Drubles.blend').absolute()))
Path('poses.json').write_text(json.dumps(frames))
if 'render' in args:
 b.ops.render.render(animation=True)
 for i,k in enumerate(frames):Path('Render/%04d.png'%(i+1)).replace('Render/'+k+'.png')
