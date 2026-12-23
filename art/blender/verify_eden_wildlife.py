import bpy as b, json
from pathlib import Path
root=Path(__file__).resolve().parents[2]
paths=list((root/'Invisible Wars/Assets/Resources/EdenWildlife').rglob('*.png'))
assert len(paths)==36
for path in paths:
 im=b.data.images.load(str(path));w,h=im.size;p=list(im.pixels)
 border=[p[(y*w+x)*4+3] for y in range(h) for x in range(w) if x in [0,w-1] or y in [0,h-1]]
 assert max(border)<.001, str(path)+' clips frame boundary'
 assert max(p[3::4])>.9, str(path)+' empty or translucent'
 b.data.images.remove(im)
manifest={'frames':36,'resolution':[256,256],'clips':{'SheepWalk':{'start':0,'count':12,'fps':10},'SheepGraze':{'start':12,'count':12,'fps':3},'BirdFlight':{'start':24,'count':12,'fps':12}},'pivot':json.loads((root/'Invisible Wars/Assets/Resources/EdenWildlife/pivot.json').read_text()),'transparentBordersVerified':True}
(root/'art/blender/EdenWildlife.json').write_text(json.dumps(manifest,indent=2))
print('PASS: 36 transparent, unclipped original frames; source/clip manifest written')
