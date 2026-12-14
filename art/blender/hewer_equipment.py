"""Render Noah melee loadouts. Pass -- ScaffoldWrecker or -- RopeCutter for those rigs."""
import math
import sys
from pathlib import Path

import bpy
from mathutils import Vector

HERE = Path(__file__).resolve().parent
sys.path.insert(0, str(HERE))
import generate_prototype_art as art
from character_pilot import plate

fighter = sys.argv[sys.argv.index("--") + 1] if "--" in sys.argv else "Hewer"
prefixes = {
    "Hewer": ("HewerWood", "HewerBearded"),
    "ScaffoldWrecker": ("WreckerTimber", "WreckerBanded"),
    "RopeCutter": ("CutterKnife", "CutterHook"),
}[fighter]
knife = fighter == "RopeCutter"
mallet = fighter == "ScaffoldWrecker"
bpy.ops.wm.open_mainfile(filepath=str(HERE / (fighter + ".blend")))
scene = bpy.context.scene
scene.frame_set(1)
body = bpy.data.objects["Fighter root"]
shoulders = [bpy.data.objects[name] for name in ("Guard shoulder", "Weapon shoulder")]
wood = bpy.data.objects["Baldric belt" if knife else "Tool handle"].active_material
iron = bpy.data.objects[{"Hewer": "Woodcutting axe", "RopeCutter": "Short cutting blade",
                       "ScaffoldWrecker": "Gauntlet"}[fighter]].active_material
cloth = bpy.data.objects["Upper arm"].active_material
wrap = bpy.data.objects["Gauntlet"].active_material
hide = bpy.data.objects["Glove"].active_material
for arm in shoulders:
    for child in list(arm.children_recursive):
        bpy.data.objects.remove(child, do_unlink=True)
for obj in [body, *body.children_recursive]:
    obj.animation_data_clear()
for arm in shoulders:
    arm.rotation_euler = (0, 0, 0)

def child(name, parent):
    obj = art.pivot(name, (0, 0, 0))
    obj.parent = parent
    return obj

# The primary hand drives the socket. Its fixed off-hand grip serves both heads.
hand = child("Primary grip", body)
socket = child("Weapon socket", hand)
off = child("Free hand" if knife else "Forward grip", body if knife else socket)
off.location.z = .35
for grip in (hand, off):
    art.box("Gripping hand", (0, 0, 0), (.19,.19,.17), hide, .04, grip)
if not knife:
    art.disk("Ash haft", (0,0,.40), (0,0,1), .055, 1.24, wood, socket, 10)
steel = art.material("Honed bevel", (.62,.63,.57))
heads = []
if mallet:
    for banded in (False, True):
        head = child("Banded maul" if banded else "Joiner mallet", socket)
        heads.append(head)
        width = .72 if banded else .58
        art.box("Timber head", (0,0,.88), (width,.32,.37), wood, .045, head)
        for side in (-1,1):
            art.box("End binding", (side*width*.39,0,.88), (.09,.34,.39),
                    steel if banded else hide, .015, head)
        if banded:
            art.box("Striking cap", (-width*.5,0,.88), (.07,.37,.42), iron,.025,head)
elif knife:
    art.disk("Leather knife grip",(0,0,.01),(0,0,1),.065,.28,hide,socket,8)
    for name, outline in (
        ("Work knife", [(-.08,.13),(-.085,.54),(-.02,.70),(.07,.55),(.08,.13)]),
        ("Rope hook", [(-.09,.13),(-.14,.44),(-.23,.51),(-.25,.70),
                       (-.15,.62),(-.04,.65),(.09,.52),(.08,.13)])):
        head = child(name,socket)
        heads.append(head)
        plate("Blade",[(x,-.055,z) for x,z in outline],.10,steel,head)
        art.box("Knife guard",(0,0,.13),(.26,.16,.07),wood,.02,head)
else:
    for name, outline in [
        ("Woodcutting axe", [(-.31,.72),(-.36,1.05),(-.21,1.10),(0,.98),(.13,.98),(.13,.78),(0,.80)]),
        ("Bearded axe", [(-.46,.53),(-.54,.81),(-.49,1.11),(-.32,1.16),(-.13,1.01),(.02,.99),(.23,1.08),(.18,.86),(.03,.79),(-.23,.82)])]:
        head = child(name, socket)
        heads.append(head)
        plate("Forged cheek", [(x,-.068,z) for x,z in outline], .14, iron, head)
        plate("Cutting bevel", [(x,-.077,z) for x,z in outline[:3]] +
              [(x+.055,-.077,z) for x,z in reversed(outline[:3])], .018, steel, head)
        art.box("Eye collar", (0,0,.89), (.16,.17,.21), iron, .02, head)
arms = []
for arm in shoulders:
    arms.append([art.box("Sleeve", (0,0,0), (.22,.24,1), cloth, .035, body),
                 art.box("Wrapped forearm", (0,0,0), (.16,.18,1), wrap, .025, body)])
hips = [o for o in body.children if o.name.startswith("Hip")]
def key(obj):
    for attr in ("location","rotation_euler","scale"):
        obj.keyframe_insert(data_path=attr,frame=scene.frame_current)

# Grip x/z, haft angle from vertical, body lean, planted stride.
ready = (.05,1.29,-30,-2,4)
poses = [ready,(.16,1.49,6,3,10),(.27,1.75,51,8,18),
         (.20,1.84,19,5,17),(-.13,1.58,-44,-5,10),
         (-.46,1.38,-82,-13,-13),(-.49,1.19,-115,-15,-16),
         (-.36,1.12,-126,-11,-12),(-.15,1.19,-68,-6,-5),ready]
brace = (-.12,1.55,-65,3,8)
if mallet:
    ready = (.03,1.16,-20,-2,6)
    poses = [ready,(.15,1.40,0,3,9),(.22,1.76,29,8,14),
             (.15,2.04,16,9,19),(-.04,1.90,-16,2,12),
             (-.39,1.40,-75,-13,-16),(-.42,.99,-112,-17,-20),
             (-.34,1.03,-98,-12,-14),(-.12,1.13,-56,-6,-7),ready]
    brace = (-.22,1.58,-58,4,5)
elif knife:
    ready = (.14,1.28,-30,-3,6)
    poses = [ready,(.29,1.25,-4,0,11),(.39,1.48,41,6,15),
             (.26,1.62,9,2,10),(-.08,1.63,-36,-6,-3),
             (-.55,1.49,-88,-12,-18),(-.49,1.21,-127,-13,-20),
             (-.19,1.15,-109,-6,-11),(.04,1.23,-65,-2,-4),ready]
    brace = (-.24,1.63,-22,5,9)
reaction = [brace,(.05,1.56,-54,10,12),ready]
for frame, (x,z,angle,lean,stride) in enumerate(poses+reaction+[ready]*5,1):
    scene.frame_set(frame)
    fall = max(0,frame-14)*18
    body.rotation_euler.y = math.radians(lean+fall)
    body.location = (lean*.008,0,fall*.004)
    key(body)
    for i,hip in enumerate(hips):
        hip.rotation_euler.y=math.radians(stride*(1 if i else -1))
        key(hip)
    hand.location=(x,-.45,z)
    hand.rotation_euler.y=math.radians(angle)
    key(hand)
    if knife:
        off.location = (-.34 - lean*.014,-.39,1.49 + lean*.008)
        key(off)
    for i, (arm, (upper,lower)) in enumerate(zip(shoulders, arms)):
        start=arm.location.copy()
        end=hand.location.copy()
        if i==0:
            end = off.location.copy() if knife else end + hand.rotation_euler.to_matrix() @ off.location
        axis=end-start
        pole=Vector((-.48 if i==0 else .48,.16,-.72))
        normal=axis.normalized()
        bend=(pole-normal*pole.dot(normal)).normalized()
        elbow=(start+end)/2+bend*math.sqrt(max(.012,.46**2-axis.length_squared/4))
        for part,a,b in ((upper,start,elbow),(lower,elbow,end)):
            art.position_segment(part,a,b)
            key(part)
for marker in list(scene.timeline_markers):
    scene.timeline_markers.remove(marker)
for name,frame in (("Ready",1),("Wind-up",3),("Impact",6),("Brace",11),("Defeat",14)):
    scene.timeline_markers.new(name,frame=frame)
scene.frame_end=18
scene.camera.location.x -= .27
scene.camera.data.ortho_scale=4.20
scene.render.resolution_x=scene.render.resolution_y=192
scene.display.render_aa="8"
def equip(selected):
    for i,root in enumerate(heads):
        for obj in [root,*root.children_recursive]:
            obj.hide_render=obj.hide_viewport=i!=selected
equip(0)
scene.frame_set(1)
bpy.context.preferences.filepaths.save_version=0
art.save(fighter + "Equipment")
for i,prefix in enumerate(prefixes):
    equip(i)
    art.render(scene,prefix,1)
    for action,frames in (("Attack",range(1,11)),("Hit",range(11,14)),("Defeat",range(14,19))):
        for index,frame in enumerate(frames):
            art.render(scene,f"{prefix}{action}_{index:02}",frame)
