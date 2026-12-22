"""Add an independently animated arrow to the rare pinned-hat recovery clip."""
import bpy as b,math as m
from pathlib import Path
from mathutils import Vector as V
base=Path(__file__).resolve().parent
out=base.parents[1]/'Invisible Wars/Assets/Content/Resources/PrototypeArt/ArchaeologistDodge'
for path in sorted((base/'ArchaeologistDodge').glob('*PinnedHat.blend')):
 b.ops.wm.open_mainfile(filepath=str(path),use_scripts=False);s=b.context.scene
 # Re-running updates only this authored prop.
 arrow=b.data.objects.get('Hat arrow')
 if arrow is None:
  b.ops.mesh.primitive_cylinder_add(vertices=8,radius=.012,depth=.72,location=(0,0,0));arrow=b.context.object;arrow.name='Hat arrow'
  mat=b.data.materials.new('Hat arrow wood');mat.diffuse_color=(.38,.23,.09,1);arrow.data.materials.append(mat)
  b.ops.mesh.primitive_cone_add(vertices=4,radius1=.035,radius2=0,depth=.09);tip=b.context.object;tip.name='Hat arrow tip';tip.parent=arrow;tip.location=(0,0,-.40);tip.rotation_euler.x=m.pi
  mat=b.data.materials.new('Hat arrow iron');mat.diffuse_color=(.21,.24,.25,1);tip.data.materials.append(mat)
  for i in range(2):
   b.ops.mesh.primitive_cube_add(size=1);feather=b.context.object;feather.name='Hat arrow feather';feather.parent=arrow;feather.location=(0,0,.29);feather.scale=(.09,.008,.13);feather.rotation_euler.z=i*m.pi/2
   mat=b.data.materials.new('Hat arrow feather');mat.diffuse_color=(.65,.61,.49,1);feather.data.materials.append(mat)
 for i in range(s.frame_end):
  s.frame_set(i+1);t=i/(s.frame_end-1)
  flight=max(0,min(1,(t-.42)/.22));pull=max(0,min(1,(t-.68)/.12))
  basepoint=s.objects['Independent adventure hat'].matrix_world@V((0,0,.25)) if t<.68 else V((.30,.05,.10))+V((-.08,0,.65))*pull
  arrow.rotation_euler=(0,(m.pi/2)*(1-flight)+.25*flight-.7*pull,0)
  arrow.location=basepoint+arrow.rotation_euler.to_matrix()@V((0,0,.35))
  for obj in [arrow,*arrow.children]:
   obj.hide_render=not(.42<=t<.81);obj.keyframe_insert(data_path='hide_render')
  arrow.keyframe_insert(data_path='location');arrow.keyframe_insert(data_path='rotation_euler')
 b.context.preferences.filepaths.save_version=0;b.ops.wm.save_as_mainfile(filepath=str(path),copy=True)
 for i in range(s.frame_end):
  s.frame_set(i+1);s.render.filepath=str(out/f'{path.stem}_{i:02}.png');b.ops.render.render(write_still=True)
 print('PINNED HAT',path.stem,flush=True)
