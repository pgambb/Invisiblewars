"""Export the approved Prodigal equipment variants from the shared planted stun source."""
import bpy as b
from pathlib import Path
base=Path(__file__).resolve().parent
assets=base.parents[1]/'Invisible Wars/Assets'
b.ops.wm.open_mainfile(filepath=str(base/'Stunned/LinenWrap.blend'),use_scripts=False)
s=b.context.scene
for prefix in ['LinenWrap','HideBracer','LinenWrapCloak','HideBracerCloak']:
 for o in s.objects:
  if o.name.startswith('Wound linen'):o.hide_render=prefix.startswith('Hide')
  if o.name.startswith(('Leather cuff','Cuff binding')):o.hide_render=prefix.startswith('Linen')
  if o.name.startswith('Reinforced shoulder'):o.hide_render='Cloak' not in prefix
 b.ops.wm.save_as_mainfile(filepath=str(base/'Stunned'/(prefix+'.blend')))
 for mask in [False,True]:
  s.display.shading.color_type='OBJECT' if mask else 'MATERIAL';s.display.shading.light='FLAT' if mask else 'STUDIO';s.display.shading.show_cavity=not mask;s.display.shading.show_shadows=not mask
  if mask:
   for o in s.objects:
    if o.type=='MESH':o.color=(1,0,0,1) if o.name.startswith(('Knuckle','Closed fist','Folded thumb','Wound linen','Leather cuff','Cuff binding')) else (0,1,0,1) if o.name.startswith(('Cut stone','Draped cloak')) else (0,0,0,1)
  s.render.resolution_x=s.render.resolution_y=192 if mask else 384
  for i in range(8):
   s.frame_set(i+1);s.render.filepath=str((assets/'Resources/FaithZones' if mask else assets/'Content/Resources/PrototypeArt/Stunned')/f'{prefix}Stunned_{i:02}.png');b.ops.render.render(write_still=True)
 print('STUN VARIANT',prefix,flush=True)
