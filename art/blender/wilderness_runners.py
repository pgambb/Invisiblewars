"""Build six wilderness runners on the campaign fighter rigs."""
import sys
from pathlib import Path

import bpy

folder = Path(__file__).resolve().parent
sys.path.insert(0,str(folder))
import generate_prototype_art as art

cast = [
    ("Hewer", (.62,.34,.08), "Tablet pouch"),
    ("FalseGuide", (.06,.42,.60), "Water flask"),
    ("RavineAmbusher", (.14,.46,.27), "Lookout sash"),
    ("CampInfiltrator", (.47,.15,.42), "Grape basket"),
    ("RopeCutter", (.67,.23,.09), "Spare sandals"),
    ("Warrior", (.25,.34,.58), "Striped shield"),
]
def dress_runner(index):
    rig,colour,prop = cast[index-1]
    bpy.ops.wm.open_mainfile(filepath=str(folder/(rig+".blend")))
    scene=bpy.context.scene
    root=bpy.data.objects["Fighter root"]
    cloth=art.material("Tribal running colours",colour)
    flax=art.material("Woven flax",(.82,.71,.48))
    sash=art.box("Racing baldric",(0,-.37,1.48),(.21,.07,.94),cloth,.018,root)
    sash.rotation_euler.y=.59
    for k in (-1,1):
        band=art.box("Baldric braid",(k*.071,-.413,1.48),(.022,.018,.91),flax,.004,root)
        band.rotation_euler.y=.59
    art.box("Trail belt",(0,-.02,1.07),(.74,.64,.13),cloth,.025,root)
    bag=art.box(prop,(-.36,-.17,1.00),(.27,.33,.36),flax,.05,root)
    if index==4:
        for j in range(6):
            bpy.ops.mesh.primitive_ico_sphere_add(subdivisions=1,radius=.083)
            grape=bpy.context.object;grape.parent=root
            grape.location=(-.40+.09*(j%2),-.34,1.19-.08*(j//2))
            grape.data.materials.append(cloth)
    scene.render.resolution_x=scene.render.resolution_y=160
    scene.display.render_aa="FXAA"
    return scene


if __name__ == "__main__":
    for index in range(1,len(cast)+1):
        scene = dress_runner(index)
        name="WildRunner"+str(index)
        art.render(scene,name,1)
        for clip,start,count in [("Walk",51,6),("Attack",1,6),("Hit",41,3),("Defeat",31,5)]:
            for i in range(count):
                art.render(scene,name+clip+"_"+str(i).zfill(2),start+i)
        art.render(scene,name+"Freed",1)
