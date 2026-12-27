"""Bake just the equipment material IDs using the same camera, rig and depth tests."""
import bpy as b
from pathlib import Path
base=Path(__file__).resolve().parent
b.ops.wm.open_mainfile(filepath=str(base/'Drubles.blend'),use_scripts=False)
s=b.context.scene
s.display.shading.light='FLAT';s.display.shading.color_type='OBJECT'
s.display.shading.show_cavity=False;s.display.shading.show_specular_highlight=False
s.display.shading.show_shadows=False;s.display.render_aa='FXAA'
for o in s.objects:
 if o.type!='MESH':continue
 group=o.parent.name
 o.color=(1,0,0,1) if group.startswith('Hook of') and o.active_material.name=='Deliverance' else (0,1,0,1) if group.startswith(('Chain','Binding')) else (0,0,1,1) if group.startswith('Hook of') and o.active_material.name=='White' else (0,0,0,1)
s.render.filepath=str(base/'Private'/'Gear')+'/####.png'
b.ops.render.render(animation=True)
import json
for i,key in enumerate(json.loads((base/'poses.json').read_text())):
 (base/'Private'/'Gear'/('%04d.png'%(i+1))).replace(base/'Private'/'Gear'/(key+'.png'))
