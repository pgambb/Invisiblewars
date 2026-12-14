"""Render the small props used by the Archaeologist's Improvised Weapon throw."""
from pathlib import Path
import sys
import bpy
sys.path.insert(0,str(Path(__file__).resolve().parent))
import generate_prototype_art as art

for kind in ("Stone","Bottle","Scroll","Loaf","Leaf","Pouch","Cloth","Coin","Cord","Serpent","Net","Jar","Bookmark"):
    scene=art.clear_scene()
    scene.render.resolution_x=scene.render.resolution_y=64
    scene.display.render_aa="8"
    def color(name,rgb): return art.material(name,rgb)
    gold=color("Ochre",(.85,.48,.10))
    linen=color("Linen",(.89,.75,.46))
    green=color("Olive",(.19,.49,.18))
    leather=color("Leather",(.29,.13,.05))
    def box(name,pos,size,mat): return art.box(name,pos,size,mat,.05)
    def oval(name,pos,scale,mat):
        bpy.ops.mesh.primitive_ico_sphere_add(subdivisions=2,location=pos)
        obj=bpy.context.object
        obj.name=name
        obj.scale=scale
        obj.data.materials.append(mat)
        return obj
    if kind in ("Bottle","Jar"):
        oval("Vessel",(0,0,-.09),(.38,.32,.44),color("Glaze",(.09,.47,.59)) if kind=="Bottle" else gold)
        art.disk("Neck",(0,0,.34),(0,0,1),.17,.28,leather)
        art.disk("Lip",(0,0,.48),(0,0,1),.20,.065,linen)
    elif kind=="Scroll":
        box("Parchment",(0,0,0),(.70,.09,.53),linen)
        for z in (-.25,.25): art.disk("Roll",(0,-.02,z),(1,0,0),.11,.80,gold)
    elif kind in ("Cord","Serpent"):
        for i in range(12):
            import math
            t=i/11
            oval("Coil",(.26*math.sin(t*7),0,.8*t-.39),(.11,.10,.12),gold if kind=="Serpent" else color("Scarlet",(.59,.04,.055)))
    elif kind=="Net":
        for i in range(-2,3):
            for sign in (-1,1):
                obj=box("Weave",(i*.12,0,0),(.038,.05,.70),leather)
                obj.rotation_euler.y=sign*.55
    elif kind=="Coin":
        art.disk("Coin",(0,0,0),(0,-1,0),.37,.09,gold)
        art.disk("Stamp",(0,-.06,0),(0,-1,0),.21,.04,linen)
    elif kind in ("Cloth","Bookmark"):
        box("Fold",(0,0,0),(.32 if kind=="Bookmark" else .66,.15,.71),linen if kind=="Cloth" else gold)
        box("Stripe",(0,-.08,-.20),(.30 if kind=="Bookmark" else .62,.04,.085),green)
    elif kind=="Pouch":
        oval("Bundle",(0,0,-.07),(.37,.30,.35),leather)
        box("Tie",(0,0,.24),(.30,.17,.10),gold)
    elif kind=="Leaf":
        oval("Leaf",(0,0,0),(.24,.07,.48),green)
        box("Vein",(0,-.065,0),(.025,.04,.73),linen)
    else:
        oval(kind,(0,0,0),(.42,.31,.23),gold if kind=="Loaf" else color("Slate",(.32,.39,.44)))
    art.camera(scene,(1,-5,1.6),(0,0,0),1.23)
    art.render(scene,"Improvised"+kind,1)
