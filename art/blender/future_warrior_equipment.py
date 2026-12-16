"""Bake the Future Warrior combat rig, both sword loadouts and their contact marks."""
import json
import math
import sys
from pathlib import Path
import bpy
from mathutils import Vector
from bpy_extras.object_utils import world_to_camera_view

HERE = Path(__file__).resolve().parent
sys.path.insert(0, str(HERE))
import generate_prototype_art as art

bpy.ops.wm.open_mainfile(filepath=str(HERE/"FutureWarrior.blend"))
scene = bpy.context.scene
scene.frame_set(1)
objects = bpy.data.objects
body = objects["Fighter root"]
for obj in [body, *body.children_recursive]:
    obj.animation_data_clear()
rad = math.radians

def pivot(name, parent, location):
    p = art.pivot(name, location)
    p.parent = parent
    return p

def move_to(obj, parent, offset):
    obj.parent = parent
    obj.location -= Vector(offset)

arms = []
swords = []
for right, name in enumerate(("Guard shoulder","Weapon shoulder")):
    arm = objects[name]
    elbow = pivot(name+" elbow",body,(0,0,0))
    hand = pivot("Sword socket" if right else "Shield socket",body,(0,0,0))
    grip = next(c for c in arm.children if c.name.startswith("Glove"))
    wrist = grip.location.copy()
    for part in list(arm.children):
        if part.name.startswith("Gauntlet"):
            move_to(part,elbow,(0,-.055,-.27))
        elif not part.name.startswith(("Upper arm","Overlapping shoulder")):
            move_to(part, hand, wrist)
            if right and part != grip: swords.append(part)
    arms.append((arm,elbow,hand))
# The second blade attaches to the same hand, preserving grip and shield geometry.
upgrade = []
for part in swords:
    obj=part.copy()
    obj.data=part.data.copy()
    scene.collection.objects.link(obj)
    obj.name="Tempered "+part.name
    for vertex in obj.data.vertices:
        vertex.co.x = .075 + (vertex.co.x - .075) * 1.32
        if part.name != "Quillons": vertex.co.z = -.58 + (vertex.co.z + .58) * 1.24
    upgrade.append(obj)
# Seat both blades on a shared hilt running through the closed glove.
sword_hand = arms[1][2]
for part in swords + upgrade:
    part.location.z -= .13
brass = objects["Chest insignia"].data.materials[0]
leather = objects["Baldric belt"].data.materials[0]
art.disk("Wrapped sword grip", (.01,0,-.015), (0,0,1), .052,.39,leather,sword_hand,10)
art.disk("Sword pommel", (.01,0,.19), (0,0,1), .077,.09,brass,sword_hand,8)
for z in (-.065,.005,.075):
    art.box("Curled glove fingers", (.035,-.084,z), (.125,.073,.052),leather,.018,sword_hand)
# The chest and each hand are independent equipment slots on one animated rig.
armor_socket = pivot("Chest socket", body, (0,0,0))
plate = [obj for obj in body.children if obj.name.startswith("Chest") and obj != armor_socket]
for obj in plate:
    obj.parent = armor_socket
bronze = art.material("Hammered bronze", (.67,.28,.07))
gold = objects["Chest insignia"].data.materials[0]
cuirass = [
    art.box("Bronze breastplate", (0,-.18,1.53), (.70,.30,.51), bronze,.10,armor_socket),
    art.box("Raised center rib", (0,-.34,1.52), (.075,.055,.43), gold,.025,armor_socket)
]
for side in (-1,1):
    strap = art.box("Bronze shoulder strap", (side*.23,-.18,1.72), (.115,.32,.25),gold,.04,armor_socket)
    strap.rotation_euler.y = rad(side*15)
    cuirass.append(strap)
shield_hand = arms[0][2]
kite = [obj for obj in shield_hand.children if not obj.name.startswith("Glove")]
round_face = art.disk("Round shield face",(-.12,-.31,.10),(0,-1,0),.39,.09,bronze,shield_hand)
round_shield = [
    art.disk("Round shield rim",(-.12,-.28,.10),(0,-1,0),.43,.10,gold,shield_hand),
    round_face,
    art.disk("Raised shield boss",(-.12,-.38,.10),(0,-1,0),.13,.12,gold,shield_hand)
]

def equip(improved, armored=False, round_guard=False):
    for group, visible in ((swords,not improved),(upgrade,improved),(plate,not armored),
                           (cuirass,armored),(kite,not round_guard),(round_shield,round_guard)):
        for obj in group:
            obj.hide_render=obj.hide_viewport=not visible

# Grip X/Z, blade pitch, shield X/Z, shield tilt, torso lean, stepping stride.
ready=(.48,1.35,195,-.42,1.20,-8,0,5)
strike=[ready,(.43,1.43,207,-.42,1.27,-6,-7,31),(.36,1.52,207,-.50,1.36,-6,-14,-24),
        (.31,1.69,198,-.47,1.39,0,-10,33),(.04,1.74,148,-.31,1.37,4,-12,-21),
        (-.36,1.56,102,-.20,1.27,11,-17,34),(-.40,1.27,66,-.26,1.25,8,-16,28),
        (-.20,1.24,83,-.43,1.28,0,-6,-20),(.34,1.32,156,-.45,1.20,-5,-3,16),ready]
guard=[ready,(.44,1.34,194,-.49,1.35,-6,1,12),(.44,1.40,197,-.56,1.52,-16,4,20),
       (.46,1.41,201,-.66,1.58,-24,7,26),(.44,1.40,200,-.56,1.55,-14,11,28),
       (.46,1.35,195,-.52,1.41,-8,4,17),ready]
def key(obj,frame):
    for prop in ("location","rotation_euler","scale"): obj.keyframe_insert(data_path=prop,frame=frame)
def pose(frame, values, fall=0):
    x,z,tilt,sx,sz,shield,lean,stride=values
    body.location=(lean*.004,0,-abs(stride)*.0012+.003*fall)
    body.rotation_euler=(rad(2),rad(lean+fall),rad(-lean*.65))
    key(body,frame)
    for idx,(arm,elbow,hand) in enumerate(arms):
        end=Vector((x,-.53,z) if idx else (sx,-.44,sz))
        start=arm.location.copy()
        delta=end-start
        axis=delta.normalized()
        pole=Vector((.65 if idx else -.68,.10,-.6))
        bend=(pole-axis*axis.dot(pole)).normalized()
        joint=(start+end)/2+bend*math.sqrt(max(.006,.51**2-delta.length_squared*.25))
        for bone,a,b,nominal in ((arm,start,joint,.29),(elbow,joint,end,.26)):
            bone.location=a
            bone.rotation_euler=Vector((0,0,-1)).rotation_difference((b-a).normalized()).to_euler()
            bone.scale=(1,1,(b-a).length/nominal)
            key(bone,frame)
        hand.location=end
        hand.rotation_euler=(rad(-8),rad(tilt if idx else shield),rad(-6 if idx else 14))
        key(hand,frame)
    for i,hip in enumerate((objects["Hip"],objects["Hip.001"])):
        hip.rotation_euler.y=rad(stride*(1 if i else -1))
        key(hip,frame)
    for item,angle in ((objects["Head"],-lean*.6),(objects["Scarf tail"],-abs(stride)*.45)):
        item.rotation_euler.y=rad(angle)
        key(item,frame)

groups=[("Attack",strike),("Guard",guard),("Hit",[guard[1],(.33,1.26,153,-.31,1.13,8,20,21),ready]),
        ("Fall",[ready]*6)]
first=1
clips={}
for name,poses in groups:
    clips[name]=range(first,first+len(poses))
    for i,values in enumerate(poses): pose(first+i,values,fall=i*16 if name=="Fall" else 0)
    first+=len(poses)
scene.frame_end=first-1
scene.render.resolution_x=scene.render.resolution_y=192
scene.render.resolution_percentage=100
scene.display.render_aa="8"
scene.camera.data.ortho_scale=4.15
scene.camera.location += scene.camera.rotation_euler.to_matrix() @ Vector((-.25,0,0))
# Raise the equipped shield from the guard frame and fold the rear leg under the body.
sky_frames = [first + i for i in range(3)]
for i, frame in enumerate(sky_frames):
    t = (i + 1) / len(sky_frames)
    pose(frame,(.46,1.36,195,-.42+.33*t,1.20+1.35*t,-8,4,5+31*t))
    shield_hand.rotation_euler.x = rad(-8-77*t)
    key(shield_hand,frame)
    body.location.z -= .26*t
    key(body,frame)
    for leg,angle in ((objects["Hip"],-63),(objects["Hip.001"],32)):
        leg.rotation_euler.x = rad(angle*t)
        key(leg,frame)
for mask in range(8):
    improved, armored, round_guard = (bool(mask & bit) for bit in (1,2,4))
    prefix = ("KnightTempered" if improved else "KnightBlade") + ("Bronze" if armored else "") + ("Round" if round_guard else "")
    equip(improved,armored,round_guard)
    for i,frame in enumerate(sky_frames):
        art.render(scene,f"{prefix}Overhead_{i:02}",frame)
if "--overhead-only" in sys.argv:
    sys.exit(0)
for marker in list(scene.timeline_markers): scene.timeline_markers.remove(marker)
for name,frame in (("Step in",2),("Wind-up",4),("Blade contact",6),("Brace",14),("Shield recoil",15),("Fall",21)):
    scene.timeline_markers.new(name,frame=frame)
scene.frame_set(1)
equip(False)
bpy.context.preferences.filepaths.save_version=0
art.save("FutureWarriorEquipment")
marks=[]
for mask in range(8):
    improved, armored, round_guard = (bool(mask & bit) for bit in (1,2,4))
    prefix = ("KnightTempered" if improved else "KnightBlade") + ("Bronze" if armored else "") + ("Round" if round_guard else "")
    equip(improved, armored, round_guard)
    for clip,frames in clips.items():
        for i,frame in enumerate(frames):
            art.render(scene,f"{prefix}{clip}_{i:02}",frame)
            if (clip,i) in (("Attack",5),("Guard",3)):
                mesh=(upgrade if improved else swords)[0] if clip=="Attack" else (round_face if round_guard else objects["Shield enamel"])
                if clip=="Attack":
                    mesh=next(obj for obj in (upgrade if improved else swords) if "Forged blade" in obj.name)
                points=[world_to_camera_view(scene,scene.camera,mesh.matrix_world@v.co) for v in mesh.data.vertices]
                point=min(points,key=lambda p:p.x) if clip=="Attack" else sum(points,Vector())/len(points)
                assert 0<point.x<1 and 0<point.y<1
                marks.append(dict(clip=prefix+clip,x=round(point.x,5),y=round(point.y,5)))
(art.UNITY/"KnightContacts.json").write_text(json.dumps({"attacks":marks},indent=2)+"\n")
