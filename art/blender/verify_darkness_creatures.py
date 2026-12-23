"""Validate generated darkness frames and planted idle feet with Blender's bundled NumPy."""
import bpy as b, numpy as np, json
from pathlib import Path
ROOT=Path(__file__).resolve().parents[2]; report=[]
for kind in ['UncleanSpirit','RoaringLion']:
 folder=ROOT/'Invisible Wars/Assets/Resources/DarknessCreatures'/kind
 clips=json.loads((folder/'Clips.json').read_text());total=0
 for clip,info in clips.items():
  frames=sorted((folder/clip).glob('*.png'));assert len(frames)==info['count'],(kind,clip,'frame count')
  for file in frames:
   im=b.data.images.load(str(file));assert tuple(im.size)==(384,384)
   pix=np.empty(384*384*4,dtype=np.float32);im.pixels.foreach_get(pix);alpha=pix.reshape(384,384,4)[:,:,3];ys,xs=np.where(alpha>.02)
   assert len(xs)>0 and xs.min()>1 and xs.max()<382 and ys.min()>1 and ys.max()<382,(file,'framing')
   assert alpha.min()==0 and alpha.max()>.9,(file,'alpha')
   b.data.images.remove(im);total+=1
 b.ops.wm.open_mainfile(filepath=str(ROOT/'art/blender'/('Darkness'+kind+'.blend')))
 rig=b.data.objects[kind+' rig'];rig.animation_data.action=b.data.actions[kind+' Idle'];paw_objects=[o for o in b.data.objects if 'planted palm' in o.name]
 assert len(paw_objects)==4 and len(b.data.actions)==10
 for i in range(24):
  b.context.scene.frame_set(1+i);deps=b.context.evaluated_depsgraph_get()
  for o in paw_objects:
   e=o.evaluated_get(deps);z=min((e.matrix_world@v.co).z for v in e.data.vertices)
   assert -.015<z<.03,(kind,i,o.name,z)
 report.append({'creature':kind,'frames':total,'actions':10,'planted_idle_checks':96,'transparent_and_unclipped':True})
path=ROOT/'work/darkness-creatures/asset-verification.json';path.write_text(json.dumps(report,indent=2)+'\n');print('PASS',report)
