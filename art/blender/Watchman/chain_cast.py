"""Blender 4.2. Render cropped actors with the right grip projected for Unity.
Run with -- package to update the runtime frames after checking the scratch renders.
"""
from pathlib import Path
import shutil
base = Path(__file__).resolve().parent
out = base.parents[2]/'work'/'WatchChain'
out.mkdir(parents=True,exist_ok=True)
runtime = base.parents[1]/'Watchman'
rig = (base/'drubles.py').read_text(encoding='utf-8-sig').split('args=sys.argv')[0]
rig = rig.replace(" leanQ=Euler", """ ball=c=='Ball'
 gather=pulse(t,0,.21,.41) if ball else pulse(t,0,.33,.62)
 drive=pulse(t,.21,.43,.83) if ball else pulse(t,.31,.68,1.16)
 haul=pulse(t,.45,1.01,1.59) if ball else pulse(t,.79,1.13,1.49)
 cast2=pulse(t,1.03,1.53,1.96) if ball else pulse(t,1.1,1.45,1.78)
 recover=pulse(t,1.81,2.05,2.26) if ball else pulse(t,1.59,1.86,2.16)
 lean+=-.25*gather+(.55 if ball else .26)*drive-.42*haul+.32*cast2-.19*recover
 yaw+=-.64*gather+.45*drive-.69*haul+.58*cast2-.21*recover
 pelvis+=R*(-.18*gather+.23*drive-.24*haul+.18*cast2-.15*recover)-Z*(.13*gather+.24*drive+.13*haul+.19*cast2)
 leanQ=Euler""")
rig = rig.replace("  mid=ik(arms", """  if not j:
   for weight,dx,dz in [(gather,-.72,.11),(drive,.78,-.49 if ball else .07),(haul,-.43,.58),(cast2,.86,.12),(recover,-.31,-.38)]:
    tip=lerp(tip,start+R*dx+Z*dz+D*.39,weight)
  else:
   tip+=R*(.35*gather-.33*drive+.39*haul-.36*cast2)+Z*.17*haul
  mid=ik(arms""")
exec(compile(rig,'chain_cast_rig','exec'))
for item in links + wrap + [hook]:
 for child in item.children_recursive:child.hide_render=True
def render(path):
 scene.render.filepath=str(out/path)
 b.ops.render.render(write_still=True)
view(.837756,R*4.25+Z*2.011,16,1280,720)
scene.render.use_border=scene.render.use_crop_to_border=True
scene.render.border_max_x=.4375
scene.display.render_aa='8'
records={}
frame=1
for key,count in [('Valor',66),('Ball',69)]:
 scene.timeline_markers.new(key,frame=frame)
 for index in range(count):
  pose_data=run(key,index/30)
  x,y=pose_data['hand']
  fx,fy=pose_data['fist']
  name=f'{key}{index:02}'
  records[name]=dict(id=name,x=x,y=y,fx=fx,fy=fy)
  frame+=1
scene.frame_end=frame-1
scene.frame_set(1)
b.context.preferences.filepaths.save_version=0
b.ops.wm.save_as_mainfile(filepath=str(out/'ChainCast.blend'))
for i,name in enumerate(records,1):
 scene.frame_set(i)
 render(name+'.png')
scene.render.use_border=False
for obj in scene.objects:
 if obj.type=='MESH':obj.hide_render=obj not in hook.children_recursive
hook.animation_data_clear()
frame=0
pose(hook,zero)
view(0,(0,0,-.165),.52,128,128,.02)
render('HookTip.png')
for child in hook.children_recursive:child.hide_render=True
# Irregular fracture planes, mineral bedding and pitting in object space.
from mathutils import noise
b.ops.mesh.primitive_ico_sphere_add(subdivisions=7,radius=1)
obj=b.context.object
mesh=obj.data
colors=mesh.color_attributes.new(name='Strata',type='FLOAT_COLOR',domain='POINT')
scene.display.shading.color_type='VERTEX'
scene.display.shading.cavity_type='BOTH'
for v in mesh.vertices:
 d=v.co.copy()
 broad=noise.noise(d*2.3)
 fine=noise.fractal(d*9,1.1,2,4)
 height=d.z+.28*d.x+.063*broad+.026*fine
 seam=abs(sin(11*height+1.8*broad))
 p=d*(1+.13*broad+.046*fine-.031*max(0,1-10*seam))
 for n,h in [((.6,-.6,.53),.84),((.05,.24,-1),.86),((-.75,-.33,.58),.89),((.8,.5,-.2),.86)]:
  normal=V(n).normalized()
  p-=normal*max(0,p.dot(normal)-h-.026*fine)
 v.co=(p.x,p.y,p.z*.90)
 value=max(.04,.33+.16*broad+.23*fine+.035*sin(height*46)-.14*max(0,1-7*seam))
 colors.data[v.index].color=(value*1.08,value*.85,value*.65,1)
mesh.update()
view(.34,zero,2.56,512,512,.21)
b.ops.wm.save_as_mainfile(filepath=str(out/'Limestone.blend'))
render('Limestone.png')
if 'package' in sys.argv:
 sheet=runtime/'motion.json'
 data=json.loads(sheet.read_text())
 data['frames']=[records.get(m['id'],m) for m in data['frames']]
 assert all(m in data['frames'] for m in records.values())
 for name in [*records,'HookTip','Limestone']:
  shutil.copy2(out/(name+'.png'),runtime/'Drubles'/(name+'.png'))
 sheet.write_text(json.dumps(data))
