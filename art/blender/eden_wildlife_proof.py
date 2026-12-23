"""Inspect the editable original wildlife source from three angles."""
import bpy as b
from pathlib import Path
from mathutils import Vector
root=Path(__file__).resolve().parents[2];out=root/'work/eden-wildlife-models';out.mkdir(exist_ok=True)
b.ops.wm.open_mainfile(filepath=str(root/'art/blender/EdenWildlife.blend'))
s=b.context.scene;s.render.resolution_x=s.render.resolution_y=384
sheep=b.data.objects['Sheep ground root'];bird=b.data.objects['Dove ground root'];bird.location.x=0
for actor in [sheep,bird]:
 for other in [sheep,bird]:
  for o in [other,*other.children_recursive]:o.hide_render=other!=actor
 for name,position in [('side',(0,-7,3)),('front',(7,0,3)),('three-quarter',(5,-7,4))]:
  s.camera.location=position;s.camera.rotation_euler=(Vector((0,0,.5))-s.camera.location).to_track_quat('-Z','Y').to_euler()
  s.render.filepath=str(out/f'{actor.name.split()[0]}-{name}.png');b.ops.render.render(write_still=True)
print('PASS original model front, side and three-quarter views')
