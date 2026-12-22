"""Blender 4.2 -b -P art/blender/elior_masks.py. R = surface group, G = abs(N dot V), B = feather group."""
import bpy as b
from mathutils import Vector
from pathlib import Path
base=Path(__file__).resolve().parent
b.ops.wm.open_mainfile(filepath=str(base/'Guard/Elior.blend'),use_scripts=False)
s=b.context.scene
s.display.shading.light='FLAT'
s.display.shading.color_type='VERTEX'
s.display.shading.show_cavity=False
s.display.shading.show_shadows=False
s.display.shading.show_specular_highlight=False
s.display.render_aa='FXAA'
s.view_settings.view_transform='Standard'
s.view_settings.look='None'
s.view_settings.exposure=0;s.view_settings.gamma=1
view=s.camera.matrix_world.to_quaternion() @ Vector((0,0,1))
objects=[]
for o in s.objects:
 if o.type!='MESH' or o.hide_render:continue
 name=o.parent.name if o.parent else ''
 index=.38 if name=='Head' else .65 if name=='Staff between hands' else .94 if name.startswith('Spirit wing') else .1
 mesh=o.data
 attr=mesh.color_attributes.new(name='Surface',type='FLOAT_COLOR',domain='CORNER')
 mesh.color_attributes.active_color=attr
 objects.append((o,index,attr))
s.render.resolution_x=s.render.resolution_y=256
for clip,offset,count in [('Ghost',51,44),('Rise',161,18)]:
 for i in range(count):
  s.frame_set(offset+i)
  for o,index,attr in objects:
   norm=o.matrix_world.to_3x3().inverted_safe().transposed()
   for poly in o.data.polygons:
    v=abs(view.dot((norm@poly.normal).normalized()))
    for j in poly.loop_indices:attr.data[j].color_srgb=(index,v,float(index>.8),1)
  s.render.filepath=str(base.parents[1]/'Invisible Wars/Assets/Resources/Elior'/f'Mask{clip}_{i:02}.png')
  b.ops.render.render(write_still=True)
