"""Capture equipped bind poses without writing any campaign clips or contact data."""
import bpy as b,runpy,sys
from pathlib import Path
base=Path(__file__).resolve().parent
sys.path.insert(0,str(base))
only=sys.argv[-1]
sys.argv=['blender','--','guardSources']
cast=runpy.run_path(str(base/'cast_upgrade.py'))
import generate_prototype_art as art
folder=art.UNITY
def save(rig):
    if not b.context.scene.get('finishedCast'):cast['layer'](rig)
def snapshot(scene,name,frame,folder=None):
    scene.frame_set(frame)
    if name.endswith('Guard_00') or name in ('HewerWood','HewerBearded','WreckerTimber','WreckerBanded','CutterHook','CutterKnife'):
        if not scene.get('finishedCast'):cast['layer'](current)
        if current=='MinisterEquipment':
            for o in scene.objects:
                if o.name.startswith('Fold') and o.parent==scene.objects.get('Fighter root'):o.data.materials[0]=scene.objects['Long stole'].data.materials[0]
        scene['guardFrame']=frame
        b.ops.wm.save_as_mainfile(filepath=str(art.UNITY/(name.split('Guard_')[0]+'.blend')),copy=True)
art.save=save
art.render=snapshot
for rig in ('Scholar','Minister','Archaeologist','Hewer','RopeCutter','ScaffoldWrecker'):
    if only=='bible' and rig!='Minister':continue
    current=rig+'Equipment'
    if rig in ('Hewer','RopeCutter','ScaffoldWrecker'):cast['execute']('hewer_equipment',current,rig)
    else:cast['execute'](rig.lower()+'_equipment',current)
