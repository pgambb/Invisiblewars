"""Check the Minister's closed, opening, reading and walk frames against the source before the turn."""
import bpy as b
from mathutils import Vector as V
from pathlib import Path
base=Path(__file__).resolve().parent
workspace=base.parents[1]
def collect(path):
    b.ops.wm.open_mainfile(filepath=str(path),use_scripts=False)
    d=b.context.scene.objects
    for o in d:
        if o.name.startswith('Gilt cover corner'):o.hide_viewport=False
    b.context.view_layer.update()
    result=[]
    for f in range(1,b.context.scene.frame_end+1):
        b.context.scene.frame_set(f)
        def matrices(names):
            return {o.name:o.matrix_world.copy() for o in d if o.name.startswith(names)}
        result.append((matrices(('Weapon shoulder','Guard shoulder','Gauntlet','Glove','Extended index')),matrices(('Bible spine','Hinged cover','Leather cover','Gilt cover','Page block','Crossbar','Passage','Embossed cross'))))
    return result
old=collect(workspace/'work/BeforeBible.blend')
new=collect(base/'Cast/MinisterEquipment.blend')
assert len(old)==len(new)
def error(a,b):return max(abs(a[i][j]-b[i][j]) for i in range(4) for j in range(4))
for i,((arms,before),(updated,after)) in enumerate(zip(old,new)):
    assert arms.keys()==updated.keys() and before.keys()==after.keys()
    assert max(error(mat,updated[obj]) for obj,mat in arms.items())<.00001,i
    turn=after['Bible spine']@before['Bible spine'].inverted()
    assert all(error(turn@mat,after[obj])<.00001 for obj,mat in before.items()),i
    basis=before['Hinged cover'].to_3x3()
    for axis,direction in [(V((1,0,0)),-1),(V((0,1,0)),-1),(V((0,0,-1)),1)]:
        assert (turn.to_3x3()@(basis@axis)-direction*(basis@axis)).length<.00001,i
    if i==0:
        assert (before['Leather cover'].translation-after['Leather cover'].translation).length<.00001
print('PASS',len(new),'poses',len(before),'Bible pieces',len(arms),'arm transforms')
s=b.context.scene
s.frame_set(1)
s.render.resolution_x=s.render.resolution_y=512
cam=s.camera;cam.animation_data_clear();cam.constraints.clear()
target=V((0,0,1.56))
cam.location=target+V((-3.4,6,1))
cam.rotation_euler=(target-cam.location).to_track_quat('-Z','Y').to_euler()
cam.data.ortho_scale=2;cam.data.shift_x=0
s.render.filepath=str(workspace/'work/Cast/bible/FarShoreHeroMinister.png')
b.ops.render.render(write_still=True)
