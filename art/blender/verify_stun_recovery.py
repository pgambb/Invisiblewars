"""Check stun/recovery exports with Blender's image reader and numpy."""
import bpy as b, numpy as np, json
from pathlib import Path
root=Path(__file__).resolve().parents[2];assets=root/'Invisible Wars/Assets'
actors=json.loads((root/'art/blender/StunRecovery/manifest.json').read_text())
report={'identities':len(actors),'frames':0,'masks':0,'sources':0,'clear_borders':True,'border_failures':[]}
for actor in actors:
 identity=actor['identity']; source=root/'art/blender/StunRecovery'/f'{identity}.blend'
 assert source.exists(),source
 report['sources']+=1
 for clip in ['Stunned','Recover']:
  for i in range(8):
   name=f'{identity}{clip}_{i:02}.png'
   imagepath=assets/'Content/Resources/PrototypeArt/Stunned'/name
   mask=assets/'Resources'/('Elias' if identity.startswith('Knight') else 'FaithZones')/name
   for path in [imagepath,mask]:
    assert path.exists() and Path(str(path)+'.meta').exists(),path
   image=b.data.images.load(str(imagepath),check_existing=False);w,h=image.size
   assert (w,h)==(384,384),(imagepath,w,h)
   data=np.empty(w*h*4,dtype=np.float32);image.pixels.foreach_get(data)
   alpha=data.reshape(h,w,4)[:,:,3]
   assert alpha.max()>.5,('empty',imagepath)
   
   if max(alpha[0].max(),alpha[-1].max(),alpha[:,0].max(),alpha[:,-1].max())>=.01:report['border_failures'].append(name);report['clear_borders']=False
   b.data.images.remove(image);report['frames']+=1;report['masks']+=1
(root/'work/stun-recovery-art-verification.json').write_text(json.dumps(report,indent=2)+'\n')
assert report['clear_borders'],report['border_failures']
print('PASS stun/recovery art:',json.dumps(report),flush=True)
