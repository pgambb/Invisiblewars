"""Blender 4.2 baked advanced action rig. Uses the same authored character geometry and two-bone IK."""
from pathlib import Path
import os,sys
os.chdir(Path(__file__).resolve().parent)
s=Path('drubles.py').read_text(encoding='utf-8-sig')
def insert(before,block):
 global s
 assert before in s,before
 s=s.replace(before,block+'\n'+before,1)
# The ear pieces and upper band follow his hands to the head.
s=s.replace("for s in [-1,1]:\n for j,c in enumerate([rim,hood,rim]):","phones=node('Headset',body)\nfor s in [-1,1]:\n for j,c in enumerate([rim,hood,rim]):").replace("rod(body,c,(s*(.319","rod(phones,c,(s*(.319").replace("cross(body,(s*.446","cross(phones,(s*.446")
insert('def run(c,t):',"""
stone=mat('Split limestone','a58362');shade=mat('Vein','74574b');sand=mat('Cut stone','cbb18a')
def thing(title):return node(title,root)
gate=thing('Gaza | doors and gateposts')
for i in range(-4,5):
 box(gate,leather if i%2==0 else lt,(i*.188,0,.08),(.097,.115,1.23),.067)
for sign in (-1,1):
 box(gate,dark,(sign*.894,0,0),(.133,.176,1.49),.089)
 box(gate,steel,(sign*.894,0,1.16),(.149,.183,.156))
 for y in (-1,1):
  box(gate,dark,(0,-.159,sign*.84),(.968,.072,.105))
  for j in range(-3,4):egg(gate,silver,(.254*j,-.237,sign*.84),(.043,.025,.043))
  box(gate,glove,(y*.432,-.156,0),(.094,.045,.92),.08,(0,-.47*y,0))
 box(gate,gold,(sign*.133,-.211,.06),(.039,.06,.18))
box(gate,leather,(0,0,1.367),(1.168,.163,.135))
rock=thing('Boulder | chained')
b.ops.mesh.primitive_ico_sphere_add(subdivisions=2,radius=1)
mesh=b.context.object.data
part(rock,stone,zero,(2.24,1.84,2.24),None,(0,0,0),'Quarried stone')
for v in mesh.vertices:v.co*=1+.087*sin(v.index*24.1)
mesh.materials.append(shade);mesh.materials.append(sand)
for f in mesh.polygons:f.material_index=1 if f.index%11==0 else 2 if f.index%7==0 else 0
for i in range(45):
 a=i*2*pi/45
 b.ops.mesh.primitive_torus_add(major_radius=.095,minor_radius=.029,major_segments=10,minor_segments=5)
 part(rock,steel if i%2 else rim,(2.26*sin(a),-1.95*cos(a),0),(1,1.85,1),None,(i*pi/2,0,a-pi/2),'Binding')
columns=[]
for side in (-1,1):
 col=thing('Pillar | '+str(side));columns.append(col)
 for j in range(6):
  rod(col,sand if j%2 else stone,(0,0,.29+j*.57),(.355,.355,.28),.98)
 for j in range(10):
  a=j*.6283;rod(col,sand,(.35*sin(a),.35*cos(a),1.65),(.049,.049,1.6))
 for h in (.17,3.32):
  box(col,stone,(0,0,h),(.51,.51,.15))
  rod(col,gold,(0,0,h),(.557,.557,.046))
 for j in range(18):
  a=j*pi/9
  b.ops.mesh.primitive_torus_add(major_radius=.057,minor_radius=.019,major_segments=10,minor_segments=5)
  part(col,steel,(.452*sin(a),-.452*cos(a),1.43), (1,1.7,1),None,(j*pi/2,0,a-pi/2),'Iron')
secondary=[]
for j in range(40):
 p=thing('Left tether');secondary.append(p)
 b.ops.mesh.primitive_torus_add(major_radius=.047,minor_radius=.017,major_segments=10,minor_segments=5)
 part(p,steel,zero,(1,1.95,1),None,(pi/2,0,0),'Tether')
photo=thing('Four reasons')
box(photo,white,zero,(.196,.023,.148))
box(photo,olive,(0,-.026,0),(.179,.005,.122))
for x,z,cloth in [(-.086,.02,red),(0,-.015,nav),(.09,-.036,och)]:
 egg(photo,cloth,(x,-.031,z-.057),(.046,.012,.049))
 egg(photo,skin,(x,-.033,z),(.036,.012,.04))
def flat(x,y,z=0):return stage(x,y)+D*z
off=V((0,0,-19))
def event(t,a,b,c,d):return seq(t,(a,0),(b,1),(c,1),(d,0))
""")
insert(' leanQ=Euler',""" pullGate=c in ('Wall','Hurl')
 strain=c in ('Pillars','Ball','Valor')
 hold=c=='Unshake'
 kneel=event(t,.04,.61,1.48,2.17) if c=='Wind' else event(t,.14,.94,1.83,2.49) if c=='Spirit' else 0
 reach=event(t,.03,.45,.81,1.2) if c=='Live' else 0
 heft=event(t,.15,.49,1.44,1.93) if pullGate else 0
 height=event(t,.51,1.04,1.29,1.63) if pullGate else 0
 brace=event(t,0,.26,.65,1.07) if hold else 0
 warn=event(t,.04,.37,.85,1.22) if c=='Warning' else 0
 tug=pulse(t,.6,1.15,1.75) if strain else 0
 fling=pulse(t,1.14,1.63,2.12) if strain or pullGate else 0
 if c=='Valor':throw=pulse(t,.16,.44,.84)
 if c=='Ball':yaw-=.68*tug;yaw+=.72*fling
 if c=='Spirit':salute=pulse(t,1.68,2.62,3.42)
 crouch=.54*kneel+.39*heft*(1-height)+.21*brace+.23*tug+.15*fling
 pelvis-=Z*crouch
 pelvis+=R*(.21*heft-.14*brace-.21*tug+.23*fling)
 lean+=.22*kneel+.24*heft-.31*height-.33*tug+.29*fling+.06*warn
 yaw+=.26*warn-.23*tug+.21*fling
 headset=event(t,.37,.72,1.02,1.45) if c=='Live' else -event(t,.22,.6,2.35,3.35) if c=='Spirit' else 0
 pose(phones,V((0,.23,.383))*headset)
 if c=='Wind':pose(photo,lerp(off,pelvis+V((.148,-.69,.71)),1 if .44<t<1.62 else 0),(.28,0,.11))
 else:pose(photo,off)
 gatePos=off
 gateRot=.29
 if pullGate:
  gatePos=seq(t,(0,flat(468,422,-.64)),(.46,flat(414,414,-.64)),(1.02,flat(331,193,-.64)),(1.28,flat(344,185,-.64)),(1.66,flat(831,402) if c=='Hurl' else flat(466,405)),(2.04,flat(1116,579) if c=='Hurl' else flat(466,405)))
  gateRot+=seq(t,(0,.08),(.47,.18),(1.04,.96),(1.24,1.12),(1.67,3.8 if c=='Hurl' else 0),(2.1,5.35 if c=='Hurl' else 0))
 pose(gate,gatePos,(0,gateRot-.29,-.17))
 ball=off
 if c=='Ball':
  ball=seq(t,(0,flat(75,400,-1)),(.62,flat(95,367,-1)),(1.13,flat(189,197,-1.5)),(1.46,flat(476,189,-1)),(1.72,flat(808,356,-.9)),(2.19,flat(1491,498,-1)))
 pose(rock,ball,(0,.58*t*t, .38*t))
 fallCol=seq(t,(1.01,0),(1.4,.25),(1.69,1),(2.12,1.18))
 anchors=[]
 for idx,col in enumerate(columns):
  sgn=1 if idx==0 else -1
  basepoint=flat(612+idx*431,524+max(0,fallCol-1)*1030,-.93) if c=='Pillars' else off
  q=Q(D,-sgn*fallCol*pi*.5)
  pose(col,basepoint,q)
  anchors.append(basepoint+q@V((0,0,1.43))+D*.429)
""")
insert('  mid=ik(arms',"""  if c=='Live':tip=lerp(tip,skull+V((s*.514,-.257,.35*headset)),reach)
  if c=='Spirit':
   tip=lerp(tip,pelvis+V((s*.22,-.611,.97)),event(t,.18,.76,1.87,2.4))
   tip=lerp(tip,skull+V((s*.57,-.37,.678)),salute)
  if c=='Wind':tip=lerp(tip,pelvis+V((s*.201+.126,-.668,.669)),kneel)
  if hold:tip=lerp(tip,pelvis+V((s*.518,-.884,1.02+.166*s)),brace)
  if j and warn:tip=lerp(tip,skull+V((.442,-.314,.298)),warn)
  if pullGate:tip=lerp(tip,lerp(pelvis+V((s*.472,-.858,.29)),skull+V((s*.42,-.365,.569)),height),heft)
  if strain:
   tip=lerp(tip,pelvis+V((s*.464,-.492,.68)),tug)
   tip=lerp(tip,pelvis+V((s*.458,-1.087,.882)),fling)
""")
insert(' length=(end-grip)',""" if pullGate or c in ('Spirit','Wind','Live'):grip=lerp(grip,belt,event(t,.02,.3,1.65,2.08) if pullGate or c=='Wind' else kneel if c=='Spirit' else reach)
 if c=='Unshake':end=lerp(resting,wrists[1],brace)
 if c=='Valor':
  cast=event(t,.31,.62,1.69,1.99)
  end=lerp(resting,seq(t,(.55,flat(791,387)),(.85,flat(770,370)),(1.23,flat(553,216)),(1.64,flat(913,426))),cast)
 if c=='Ball':
  cast=event(t,.04,.41,1.63,1.88);end=lerp(resting,ball+D*1.93,cast)
 if c=='Pillars':
  cast=event(t,.08,.64,1.59,1.9);end=lerp(resting,anchors[0],cast)
 for j,p in enumerate(secondary):
  if c=='Pillars' and cast>.08:
   v=(anchors[1]-wrists[1])*cast/len(secondary)
   pose(p,wrists[1]+(j+.5)*v,Z.rotation_difference(v.normalized())@Q(Z,j*pi/2),v.length/.145)
  else:pose(p,off)
""")
s=s[:s.index("for name,duration in [")]+"""for name,duration in [('Warning',39),('Live',45),('Unshake',36),('Valor',66),('Ball',69),('Wall',63),('Hurl',66),('Pillars',69),('Wind',69),('Spirit',114)]:
"""+s[s.index(" scene.timeline_markers.new"):]
s=s.replace("Drubles.blend","Advanced.blend").replace("poses.json","advanced-poses.json").replace('//Render/','//AdvancedFrames/').replace('Render/%04d','AdvancedFrames/%04d').replace("'Render/'+k","'AdvancedFrames/'+k")
exec(compile(s,'advanced_bake','exec'))
