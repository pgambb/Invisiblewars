"""Verify Spear frame coverage, alpha borders, masks and import metadata. Blender -b -P this.py."""
import bpy as b,numpy as np,json
from pathlib import Path
root=Path(__file__).resolve().parents[2];assets=root/'Invisible Wars/Assets'
tex=assets/'Content/Resources/PrototypeArt/SpearGestures'
prefixes=sorted(p.stem[:-len('Summon_00')] for p in tex.glob('*Summon_00.png'))
assert len(prefixes)==28,len(prefixes)
report={'loadouts':prefixes,'frames':0,'masks':0,'clear_borders':True,'sources':28}
for prefix in prefixes:
 assert (root/'art/blender/SpearGestures'/f'{prefix}.blend').exists()
 for clip,n in [('Summon',18),('Release',10)]:
  for i in range(n):
   p=tex/f'{prefix}{clip}_{i:02}.png';assert p.exists(),p
   assert Path(str(p)+'.meta').exists(),p
   image=b.data.images.load(str(p),check_existing=False);w,h=image.size
   assert (w,h)==(384,384),(p,w,h)
   pixels=np.empty(w*h*4,dtype=np.float32);image.pixels.foreach_get(pixels);alpha=pixels.reshape(h,w,4)[:,:,3]
   assert alpha.max()>.5,p
   assert max(alpha[0].max(),alpha[-1].max(),alpha[:,0].max(),alpha[:,-1].max())<.01,('cropped',p)
   b.data.images.remove(image);report['frames']+=1
   mask=assets/'Resources'/('Elias' if prefix.startswith('Knight') else 'FaithZones')/p.name
   assert mask.exists() and Path(str(mask)+'.meta').exists(),mask
   report['masks']+=1
(root/'work/spear-gesture-art-verification.json').write_text(json.dumps(report,indent=2)+'\n')
print('PASS Spear gesture art:',report['frames'],'frames,',report['masks'],'masks, 28 sources; transparent uncropped borders',flush=True)
