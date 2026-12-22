import bpy as b,sys
from pathlib import Path
base=Path(__file__).resolve().parent
out=base.parents[1]/'Invisible Wars/Assets/Resources/FaithZones'
for source in sorted((base/'ArchaeologistDodge').glob('*NearMiss.blend' if sys.argv[-1]=='near' else '*Hat.blend' if sys.argv[-1]=='hat' else '*.blend')):
 b.ops.wm.open_mainfile(filepath=str(source),use_scripts=False)
 s=b.context.scene;s.display.shading.color_type='OBJECT';s.display.shading.light='FLAT';s.display.shading.show_cavity=False;s.display.shading.show_shadows=False
 for o in s.objects:
  if o.type=='MESH':o.color=(1,0,0,1) if o.name.startswith(('Braided leather','Whip grip','Belt clasp')) else (0,0,0,1)
 s.render.resolution_x=s.render.resolution_y=192
 for i in range(s.frame_end):
  s.frame_set(i+1);s.render.filepath=str(out/f'{source.stem}_{i:02}.png');b.ops.render.render(write_still=True)
 print('MASK',source.stem,flush=True)
