"""Render original winged chapter foes and three Red Sea spirits with Blender."""
import math
from pathlib import Path
import bpy
from mathutils import Vector
from math import sin, pi, radians
ROOT = Path(__file__).resolve().parents[2]
OUT = ROOT / "Invisible Wars/Assets/Content/Resources/PrototypeArt"
ART = OUT
helpers = Path(__file__).with_name("grove_spirit.py").read_text()
exec(helpers[helpers.index("def scene_setup"):helpers.index("def high_place")])

def make(name, tint, frog, kind):
    scene = scene_setup((0,0,1.48 if not frog else .85), (-2.8,-7,2.8), 3.65 if not frog else 2.8)
    scene.render.engine = "BLENDER_WORKBENCH"
    shade = scene.display.shading
    shade.light = "STUDIO"
    shade.color_type = "MATERIAL"
    shade.show_shadows = shade.show_cavity = True
    shade.cavity_type = "WORLD"
    scene.render.resolution_percentage = 62
    body=mat("River skin" if frog else "Weathered bronze", tint)
    dark=mat("Midnight",(.052,.060,.095))
    gold=mat("Hammered gold",(.84,.49,.12))
    pale=mat("Ivory",(.83,.77,.59))
    root=joint("Body",(0,0,0))
    arm=joint("Striking limb",(-.36,0,1.98 if not frog else .64),root)
    wings=[]
    if frog:
        oval("Broad back",(0,.05,.70),(.72,.85,.54),body,root)
        oval("Throat",(0,-.48,.65),(.64,.46,.37),pale,root)
        oval("Heavy brow",(0,-.50,.91),(.73,.52,.30),body,root)
        for j in range(3+kind):
            oval("Dorsal ridge",(0,.05+j*.13,1.20-j*.045),(.12,.1,.12),gold,root)
        for side in [-1,1]:
            oval("Hind leg",(side*.62,.44,.45),(.38,.54,.31),body,root)
            rod("Folded shin",(side*.77,.62,.36),(side*.79,-.04,.12),.14,.095,body,root)
            rod("Forearm",(side*.43,-.41,.63),(side*.69,-.71,.18),.13,.08,body,root)
            for toe in [-1,0,1]:
                rod("Webbed toe",(side*.69,-.71,.18),(side*.69+toe*.13,-1,.10),.075,.035,body,root)
            oval("Eye hood",(side*.44,-.57,1.16),(.20,.22,.19),body,root)
            oval("Amber eye",(side*.44,-.74,1.17),(.13,.075,.11),gold,root)
            oval("Slit",(side*.44,-.80,1.17),(.035,.026,.085),dark,root)
    else:
        oval("Breastplate",(0,0,1.83),(.49,.29,.49),dark,root)
        for side in [-1,1]:
            oval("Pectoral",(side*.22,-.19,1.96),(.28,.17,.21),body,root)
            for z in [1.50,1.66]: oval("Abdominal plate",(side*.12,-.21,z),(.13,.10,.11),body,root)
            oval("Pauldron",(side*.47,0,2.04),(.24,.26,.22),gold,root)
            rod("Greave",(side*.20,.03,.97),(side*.26,-.06,.19),.18,.12,dark,root)
            oval("Boot",(side*.26,-.14,.13),(.17,.25,.12),dark,root)
            wing=joint("Wing",(side*.29,.17,1.99),root); wings.append(wing)
            rod("Wing spar",(0,0,0),(side*.80,.22,.97),.18,.07,body,wing)
            for j in range(8):
                f=j/7
                rod("Layered flight feather",(side*(.15+.65*f),.16*f,.18+.75*f),(side*(.57+.95*f),.26+.18*f,-.85+1.09*f),.115,.012,body if j%3 else dark,wing)
        rod("War skirt",(0,0,1.48),(0,0,.82),.27,.40,dark,root)
        oval("Face",(0,-.035,2.40),(.22,.20,.28),body,root)
        oval("Crown",(0,.015,2.57),(.25,.21,.15),gold,root)
        for side in [-1,1]:
            oval("Eye",(side*.094,-.215,2.43),(.053,.025,.028),pale,root)
            rod("Crown tine",(side*.15,0,2.62),(side*.24,0,2.82+.04*kind),.06,.012,gold,root)
        rod("Left biceps",(.44,0,1.96),(.58,-.05,1.61),.18,.12,body,root)
        rod("Left bracer",(.58,-.05,1.61),(.43,-.19,1.32),.13,.10,dark,root)
        rod("Sword arm",(0,0,0),(-.20,-.04,-.31),.17,.13,body,arm)
        rod("Sword bracer",(-.20,-.04,-.31),(-.24,-.28,-.48),.13,.09,dark,arm)
        rod("Crossguard",(-.42,-.28,-.46),(-.07,-.28,-.51),.045,.045,gold,arm)
        rod("Blade",(-.25,-.29,-.50),(-.50,-.43,.33),.09,.014,pale,arm,4)
    bpy.context.preferences.filepaths.save_version = 0
    models = ROOT / "art/blender/crossing"
    models.mkdir(exist_ok=True)
    bpy.ops.wm.save_as_mainfile(filepath=str(models / (name + ".blend")), compress=True)
    for clip,count in ([("Attack",6),("Hit",3),("Defeat",5)] if frog else [("Swing",6),("Hit",3),("Fall",6)]):
        for i in range(count):
            t=i/(count-1)
            root.rotation_euler=(0,0,0);root.location.z=0
            arm.rotation_euler.y=0
            if clip in ("Swing","Attack"):
                arm.rotation_euler.y=radians([0,44,86,-46,-24,0][i])
                root.rotation_euler.z=.24*sin(t*2*pi)
                if frog: root.location.z=.36*sin(pi*t)
            elif clip=="Hit": root.rotation_euler.y=.25*sin(pi*t)
            else: root.rotation_euler.y=1.35*t;root.location.z=-.40*t
            for k,w in enumerate(wings):w.rotation_euler.z=(1 if k else -1)*.2*sin(pi*t)
            render(scene,f"{name}{clip}_{i:02}")
            if clip in ("Swing","Attack") and i==0:
                import shutil
                shutil.copyfile(OUT/(name+clip+"_00.png"),OUT/(name+".png"))
for i,(name,color) in enumerate([("TorrentToad",(.12,.34,.33)),("RiptideToad",(.16,.25,.48)),("AbyssToad",(.26,.13,.36)),("EarthSentinel",(.35,.28,.19)),("FurnaceHerald",(.56,.19,.10)),("DustWitness",(.54,.41,.21)),("BriarSower",(.19,.35,.23)),("RimeBearer",(.28,.42,.52)),("StormAccuser",(.35,.27,.50)),("SeaAdversary",(.31,.17,.29))]):
    if name == "EarthSentinel":
        import runpy
        runpy.run_path(str(Path(__file__).with_name("eden_sentinel.py")))
    else:
        make(name,color,i<3,i%3)

