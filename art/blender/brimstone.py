"""Blender 4.2 headless, build all eight equipment poses and an irregular sulfur mesh."""
import sys,math,random,bpy as b
from pathlib import Path
base=Path(__file__).resolve().parent
sys.path.insert(0,str(base))
from planted_guard import V,joint,hinge,key,out,assets
folder=assets/'Brimstone'
folder.mkdir(exist_ok=True)
for path in sorted(out.glob('*Staff*.blend')):
 b.ops.wm.open_mainfile(filepath=str(path),use_scripts=False)
 s=b.context.scene;d=s.objects;s.frame_set(1)
 for o in d:o.animation_data_clear()
 chest=d['Torso'];hip=d['Pelvis'];staff=d['Staff between hands'];head=d['Head']
 origin=staff.location.copy()
 s.display.render_aa='8';s.render.resolution_x=s.render.resolution_y=384;s.render.resolution_percentage=100
 for i in range(14):
  s.frame_set(i+1);t=i/13
  staff.location=origin+V((.36*t,-.04*t,1.01*t))
  staff.rotation_euler.y=-.27+.46*t
  head.rotation_euler.x=.38*t
  for o in chest.children:
   if o.name.startswith('Highland cloak'):o.rotation_euler.x=.18*t+.064*math.sin(i)*t
  for side,label in [(1,'Weapon shoulder'),(-1,'Guard shoulder')]:
   arm=d[label];lower=d[label+' elbow'];hand=d['Glove.001' if side==1 else 'Glove']
   a=arm.location.copy()
   grip=staff.location+staff.rotation_euler.to_matrix()@V((0,0,.048 if side==1 else .47))
   end=chest.matrix_basis.inverted()@(grip-hip.location)
   if side<0:end=end.lerp(a+V((-.39,-.77,.14)),t)
   span=(end-a).length
   length=max(.47,span*.508)
   mid=joint(a,end,V((side*.72,.08,-.55)),length,length)
   lower.location=mid;hand.location=end
   arm.rotation_euler=hinge(a,mid,arm);lower.rotation_euler=hinge(mid,end,lower)
   arm.scale.z=length/.30;lower.scale.z=length/.28
   for part in [arm,lower,hand]:key(part)
  key(head);key(staff)
  s.render.filepath=str(folder/f'{path.stem}_{i:02}.png')
  b.ops.render.render(write_still=True)
b.ops.wm.read_factory_settings(use_empty=True)
s=b.context.scene
s.render.engine='BLENDER_WORKBENCH';s.display.shading.light='FLAT';s.display.shading.color_type='MATERIAL'
s.render.resolution_x=s.render.resolution_y=192;s.render.resolution_percentage=100
s.render.film_transparent=True;s.view_settings.view_transform='Standard'
b.ops.object.camera_add(location=(0,0,5))
s.camera=b.context.object;s.camera.data.type='ORTHO';s.camera.data.ortho_scale=2.65
b.ops.mesh.primitive_ico_sphere_add(subdivisions=3)
rock=b.context.object;rock.name='Molten sulfur';rng=random.Random(1924)
for col in [(1,.99,.68,1),(1,.68,.02,1),(1,.29,.006,1),(.64,.05,.005,1),(.16,.009,.003,1)]:
 mat=b.data.materials.new('Sulfur');mat.diffuse_color=col;rock.data.materials.append(mat)
for v in rock.data.vertices:v.co*=rng.uniform(.83,1.15)
for p in rock.data.polygons:p.material_index=max(0,min(4,int((1-p.center.z)*6+rng.uniform(-1.3,1.2))))
mod=rock.modifiers.new('Thermal fractures','EDGE_SPLIT');mod.split_angle=.015
b.ops.wm.save_as_mainfile(filepath=str(base/'Brimstone.blend'))
s.render.filepath=str(folder/'Sulfur.png');b.ops.render.render(write_still=True)
