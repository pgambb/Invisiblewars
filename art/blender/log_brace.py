import bpy as b,math as m,sys
from pathlib import Path
from mathutils import Vector as V
base=Path(__file__).resolve().parent;sys.path.insert(0,str(base))
from planted_guard import key,hinge
assets=base.parents[1]/'Invisible Wars/Assets';out=base/'LegendaryProps'
def smooth(x):x=max(0,min(1,x));return x*x*(3-2*x)
def solve(a,c,pole,u=.48,v=.39):
 d=c-a;n=d.normalized();length=max(.1001,min(u+v-.0001,d.length));k=(u*u-v*v+length*length)/(2*length)
 return a+n*k+(pole-n*pole.dot(n)).normalized()*m.sqrt(max(0,u*u-k*k))
b.context.preferences.filepaths.save_version=0
for prefix in ['FieldWhip','CopperWhip','FieldWhipVest','CopperWhipVest']:
 b.ops.wm.open_mainfile(filepath=str(base/'ArchaeologistDodge'/f'{prefix}Sidestep.blend'),use_scripts=False)
 s=b.context.scene;s.frame_set(1);d=s.objects;rest={o:o.matrix_basis.copy() for o in d}
 for o in d:o.animation_data_clear()
 for i in range(30):
  s.frame_set(i+1);t=i/10;crouch=smooth((t-.4)/.3)*(1-smooth((t-2.3)/.6))
  for o,mat in rest.items():o.matrix_basis=mat
  pelvis=d['Pelvis'];chest=d['Torso'];head=d['Head'];pelvis.location.z-=.32*crouch;chest.rotation_euler.y+=.25*crouch;head.rotation_euler.y-=.15*crouch
  for suffix in ['','.001']:
   hip=d['Hip'+suffix];knee=d['Knee'+suffix];boot=d['Planted boot'+suffix];a=pelvis.location+hip.location;ankle=boot.location+V((0,0,.14));mid=solve(a,ankle,V((0,-1,0)))
   hip.rotation_euler=V((0,0,-1)).rotation_difference((mid-a).normalized()).to_euler();knee.location=mid;knee.rotation_euler=hinge(mid,ankle,knee)
  b.context.view_layer.update();arm=d['Guard shoulder'];elbow=d['Guard shoulder dodge elbow']
  goal=chest.matrix_world.inverted()@(head.matrix_world@V((0,-.08,.29)));origin=arm.location.copy();delta=goal-origin
  if delta.length>.56:goal=origin+delta.normalized()*.56
  middle=solve(origin,goal,V((-.6,-1,0)),.30,.27);upper=V((0,0,-1)).rotation_difference((middle-origin).normalized());lower=upper.inverted()@V((0,0,-1)).rotation_difference((goal-middle).normalized())
  arm.rotation_euler=arm.rotation_euler.to_quaternion().slerp(upper,crouch).to_euler();elbow.rotation_euler=elbow.rotation_euler.to_quaternion().slerp(lower,crouch).to_euler()
  d['Leather field satchel'].rotation_euler.y+=.1*m.sin(t*8)*crouch
  for o in d:
   if o.type=='EMPTY':key(o)
 s.frame_end=30;s.render.fps=10;b.ops.wm.save_as_mainfile(filepath=str(out/f'{prefix}LogBrace.blend'))
 for mask in [False,True]:
  s.display.shading.color_type='OBJECT' if mask else 'MATERIAL';s.display.shading.light='FLAT' if mask else 'STUDIO';s.display.shading.show_cavity=not mask;s.display.shading.show_shadows=not mask
  if mask:
   for o in d:
    if o.type=='MESH':o.color=(1,0,0,1) if o.name.startswith(('Braided leather','Whip grip','Belt clasp')) else (0,0,0,1)
  s.render.resolution_x=s.render.resolution_y=192 if mask else 384
  for i in range(30):
   s.frame_set(i+1);s.render.filepath=str((assets/'Resources/FaithZones' if mask else assets/'Content/Resources/PrototypeArt/LegendaryProps')/f'{prefix}LogBrace_{i:02}.png');b.ops.render.render(write_still=True)
 print('LOG BRACE',prefix,flush=True)
