"""Render campaign attack clips from the existing dressed Blender sources.
Run blender -b -P art/blender/campaign_attacks.py. Optional rig prefixes follow --.
The six images are ready, anticipation, wind-up/release, contact, follow-through, recovery.
"""
import json
import math
import sys
from pathlib import Path

import bpy
from mathutils import Quaternion, Vector
from bpy_extras.object_utils import world_to_camera_view

HERE = Path(__file__).resolve().parent
sys.path.insert(0, str(HERE))
import generate_prototype_art as art
from wilderness_runners import dress_runner

# Prefix, editable model, kind of strike. Reused board identities load the same clips.
CAST = (
    ("BoardBowmanSky","Bowman","bow"), ("MosesArcherSky","MosesArcher","bow"),
    ("BoardWarrior","Warrior","cut"), ("BoardThug","FutureThug","jab"),
    ("BoardBowman","Bowman","bow"), ("BoardProphet","FalseProphet","staff"),
    ("BoardFirebrand","Firebrand","sweep"), ("BoardPitchBearer","PitchBearer","pot"),
    ("BoardOverseer","Overseer","staff"), ("BoardFalseGuide","FalseGuide","staff"),
    ("BoardCampInfiltrator","CampInfiltrator","jab"), ("BoardRavineAmbusher","RavineAmbusher","chop"),
    ("Angel","FallenAngel","cut"), ("Cinder","CinderHerald","chop"), ("FalseWitness","FalseWitness","cut"),
    ("MosesGuard","MosesGuard","spear"), ("MosesArcher","MosesArcher","bow"),
    ("MosesCommander","MosesCommander","cut"), ("MosesChariot","MosesChariot","charge"),
    *((f"WildRunner{i}",None,kind) for i,kind in enumerate(("chop","staff","chop","jab","jab","cut"),1))
)
# Elevation of the striking implement in the screen plane. The planted lunge
# happens in Unity, so contact works at different aspect ratios and UI scales.
ANGLES = {
    "cut": (0,72,143,4,-42,0), "jab": (0,-35,-64,2,-9,0),
    "chop": (0,82,112,-8,-45,0), "sweep": (0,115,157,10,-23,0),
    "staff": (0,78,104,3,-17,0), "pot": (0,42,60,18,-38,0),
    "spear": (0,38,17,0,-8,0), "charge": (0,49,85,8,-32,0),
}
def point_arm(arm, axis, direction):
    local = arm.parent.matrix_world.to_quaternion().inverted() @ direction
    arm.rotation_mode = "QUATERNION"
    arm.rotation_quaternion = axis.normalized().rotation_difference(local.normalized())

def pose(scene, kind, egypt, i, sky=False):
    objects = bpy.data.objects
    root = objects["Fighter root"]
    arm = objects["Weapon arm" if egypt else "Weapon shoulder"]
    off = objects["Off arm" if egypt else "Guard shoulder"]
    camera = scene.camera.matrix_world.to_quaternion()
    left = camera @ Vector((-1,0,0))
    up = camera @ Vector((0,1,0))
    front = camera @ Vector((0,0,1))
    if kind == "charge":
        # The driver's switch, wheels and horse all move during the rush.
        for part in scene.objects:
            if part.name.startswith("Horse leg"):
                n = list(sorted(o.name for o in scene.objects if o.name.startswith("Horse leg"))).index(part.name)
                part.rotation_euler.x = .54 * math.sin((i+n%2*2)*math.pi/2)
            elif part.name.startswith("Wheel hub"):
                part.rotation_euler.x = -i*.65
    if i in (0,5): return
    root.rotation_euler.y += math.radians((0,5,11,-10,-6,0)[i])
    root.rotation_euler.z += math.radians((0,-8,-17,19,23,0)[i])
    bpy.context.view_layer.update()
    if kind == "bow":
        # Carry the bow upright, draw the free hand toward the cheek, then release.
        if sky:
            left = (left + up).normalized()
        reach = (.16,.55,.88,.88,.55,.16)[i]
        point_arm(off,Vector((0,-.22,-.48)),left*(.96-reach)+front*.32+up*.09)
        point_arm(arm,Vector((0,-.25,-.48)),left*reach+front*.22+up*.13)
        # Counter-rotate the bow at its grip independently of the arm.
        bpy.context.view_layer.update()
        grip = objects.get("Bow grip")
        if grip:
            grip.rotation_mode="QUATERNION"
            grip.rotation_quaternion=arm.matrix_world.to_quaternion().inverted() @ root.matrix_world.to_quaternion()
            if sky:
                tilt = Quaternion(front, math.radians(-45))
                grip.rotation_quaternion = arm.matrix_world.to_quaternion().inverted() @ tilt @ root.matrix_world.to_quaternion()
        arrow=objects.get("Nocked arrow")
        if arrow: arrow.hide_render=i>=2
        return
    elevation=math.radians(ANGLES[kind][i])
    aim = left*math.cos(elevation)+up*math.sin(elevation)+front*.25
    if kind=="pot":
        point_arm(off,Vector((-.025,-.235,-.43)),aim)
    else:
        axis=Vector((.10,-1.11,.9)) if kind=="spear" else Vector((.17,-.66,.35)) if kind=="charge" else Vector((.06,-.16,-1))
        point_arm(arm,axis,aim)
        off.rotation_euler.x-=math.radians((0,12,29,37,18,0)[i])
    for part in root.children:
        if "hip" in part.name.lower():
            part.rotation_euler.x+=math.radians(19 if part.location.x>0 else -19)*(1 if i==3 else .4)

def bow_tackle(egypt, sky):
    """Drive the two string segments and the arrow from the same nock."""
    grip=bpy.data.objects["Bow grip"]
    old_strings=[o for o in grip.children if "string" in o.name.lower()]
    cord=old_strings[0].active_material
    for o in old_strings: o.hide_render=True
    old_arrow=bpy.data.objects.get("Nocked arrow")
    if old_arrow: old_arrow.hide_render=True
    wood=next(o.active_material for o in grip.children if o.name.startswith(("Carved wood","Composite bow limb")))
    strings=[art.box("Draw cord",(0,0,0),(.018,.018,1),cord,0) for _ in range(2)]
    shaft=art.box("Arrow on string",(0,0,0),(.027,.027,1),wood,0)
    tips=((-0.05,-.03,-.73),(-.05,-.03,.76)) if egypt else (
        (-.055,-.04,-.81),(-.055,-.04,.58))
    def draw(scene,i):
        ends=[grip.matrix_world @ Vector(tip) for tip in tips]
        center=(ends[0]+ends[1])*.5
        right=scene.camera.matrix_world.to_quaternion() @ Vector((1,0,0))
        if sky and i in (1,2,3,4):
            right=(right-scene.camera.matrix_world.to_quaternion() @ Vector((0,1,0))).normalized()
        tension=(.05,.36,.03,.02,.03,.05)[i]
        nock=center+right*tension
        for segment,tip in zip(strings,ends):
            art.position_segment(segment,tip,nock)
        art.position_segment(shaft,nock-right*.89,nock)
        shaft.hide_render=i in (2,3,4)
        if old_arrow: old_arrow.hide_render=True
    return draw


def aim_warning(scene, egypt, sky, phase):
    objects=bpy.data.objects
    near=objects["Weapon arm" if egypt else "Weapon shoulder"]
    far=objects["Off arm" if egypt else "Guard shoulder"]
    grip=objects["Bow grip"]
    camera=scene.camera.matrix_world.to_quaternion()
    front=camera @ Vector((0,0,1))
    t=phase/2
    tilt=Quaternion(front,math.radians((35*(1-t))-(42*t if sky else 0)))
    left=tilt @ (camera @ Vector((-1,0,0)))
    up=tilt @ (camera @ Vector((0,1,0)))
    hand=Vector((.10,-.33,-.35) if egypt else (.065,-.12,-.51))
    other=Vector((-hand.x,hand.y,hand.z))
    point_arm(far,other,left + front*.3 + up*.12)
    point_arm(near,hand,front*.65 + left*(.95-.72*t)+up*.23)
    bpy.context.view_layer.update()
    # Plant the grip in the extended hand and draw the string to the near glove.
    grip.parent=far
    grip.rotation_mode="QUATERNION"
    orientation=tilt @ camera @ Quaternion((1,0,0),math.pi*.5)
    if not egypt: orientation=orientation @ Quaternion((0,0,1),math.pi)
    grip.rotation_quaternion=far.matrix_world.to_quaternion().inverted() @ orientation
    grip.location=other if egypt else other-grip.rotation_quaternion @ Vector((.225,-.04,-.06))
    bpy.context.view_layer.update()
    nock=near.matrix_world @ hand
    center=far.matrix_world @ other
    ends=((-0.05,-.03,-.73),(-.05,-.03,.76)) if egypt else ((-.055,-.04,-.81),(-.055,-.04,.58))
    for name,end in zip(("Draw cord","Draw cord.001"),ends):
        art.position_segment(objects[name],grip.matrix_world @ Vector(end),nock)
    shaft=objects["Arrow on string"]
    shaft.hide_render=False
    tip=center+left*.64
    art.position_segment(shaft,tip,nock)
    head=objects.get("Bodkin")
    if not head:
        bpy.ops.mesh.primitive_cone_add(vertices=5,radius1=.055,radius2=0,depth=.17)
        head=bpy.context.object
        head.name="Bodkin"
        head.data.materials.append(objects["Draw cord"].active_material)
    head.location=tip
    head.rotation_euler=Vector((0,0,1)).rotation_difference((tip-nock).normalized()).to_euler()
    bpy.context.view_layer.update()


def render_cast(prefix, rig, kind):
    if rig:
        bpy.ops.wm.open_mainfile(filepath=str(HERE/(rig+".blend")))
        scene=bpy.context.scene
    else: scene=dress_runner(int(prefix[-1]))
    egypt=prefix.startswith("Moses")
    arm=bpy.data.objects["Weapon arm" if egypt else "Weapon shoulder"]
    # For the older bow rig the stave and string were direct children of the arm.
    if kind=="bow" and not egypt:
        grip=art.pivot("Bow grip",(.065,-.12,-.51))
        grip.parent=arm
        for part in list(arm.children):
            if part.name.startswith(("Carved wood","Bowstring")):
                part.parent=grip
                part.location-=grip.location
    sky = prefix.endswith("Sky")
    draw_bow = bow_tackle(egypt, sky) if kind=="bow" else None
    art.set_cast_quality(scene)
    scene.frame_set(1)
    # Preserve existing keyed hips, wings and guard movement. Reset each pose
    # explicitly so unkeyed objects also return to their original transforms.
    saved={o:(o.rotation_mode,o.matrix_basis.copy(),o.hide_render) for o in scene.objects}
    def set_pose(i):
        for part,(mode,matrix,hidden) in saved.items():
            part.rotation_mode=mode
            part.matrix_basis=matrix
            part.hide_render=hidden
        # Evaluate the original keyed pose, then override the striking arm.
        scene.frame_set(i+1)
        bpy.context.view_layer.update()
        pose(scene,kind,egypt,i,sky)
        bpy.context.view_layer.update()
        if draw_bow:
            draw_bow(scene,i)
            bpy.context.view_layer.update()
    # Fit the contact pose and the backswing inside the existing camera.
    extent=1
    for i in (1,2,3,4):
        set_pose(i)
        for o in scene.objects:
            if o.type!="MESH" or o.hide_render: continue
            for v in o.bound_box:
                q=world_to_camera_view(scene,scene.camera,o.matrix_world@Vector(v))
                extent=max(extent,abs(q.x-.5)*2.08,abs(q.y-.5)*2.08)
    scale=scene.camera.data.ortho_scale*extent
    stem=prefix+("Swing" if prefix in ("Angel","Cinder","FalseWitness") else "Attack")
    if "--warnings" in sys.argv:
        # Blend the actual joint transforms in local space; never interpolate pixels.
        # A bow stays nocked throughout the draw. Normal attacks release on frame 2.
        for index, phase in enumerate((.35, .7, 1., 1.35, 1.7, 2.)):
            begin=int(phase)
            set_pose(begin)
            first={obj:obj.matrix_basis.copy() for obj in saved}
            set_pose(min(2,begin+1))
            for obj in saved:
                obj.matrix_basis=first[obj].lerp(obj.matrix_basis,phase-begin)
            bpy.context.view_layer.update()
            if draw_bow:
                aim_warning(scene,egypt,sky,phase)
                bpy.context.view_layer.update()
            scene.camera.data.ortho_scale=scale
            scene.render.filepath=str(art.UNITY/f"{stem}Ready_{index:02}.png")
            bpy.ops.render.render(write_still=True)
        print("WARNING CLIP",stem,flush=True)
        return
    for i in range(6):
        set_pose(i)
        scene.camera.data.ortho_scale=scale
        if i == (2 if kind=="bow" else 3):
            if kind=="bow":
                contact=bpy.data.objects["Bow grip"].matrix_world.translation
            else:
                # Measure the actual visible striking edge in the orthographic render.
                names=("Muzzle",) if kind=="charge" else ("Clay pitch vessel",) if kind=="pot" else (
                    "Forged blade","Bronze khopesh","Tip","Tool handle","Jagged demolition head","Burning axe edge",
                    "Woodcutting axe","Short cutting blade","Shock baton","Baton conductor","Carved wood",
                    "Bound kindling","Flame core","Scepter stone")
                points=[obj.matrix_world @ v.co for obj in scene.objects if obj.name.startswith(names)
                        and obj.type=="MESH" and not obj.hide_render for v in obj.data.vertices]
                contact=min(points,key=lambda v:world_to_camera_view(scene,scene.camera,v).x)
            q=world_to_camera_view(scene,scene.camera,contact)
            record={"clip":stem,"style":kind,"x":round(q.x,5),"y":round(q.y,5)}
        scene.render.filepath=str(art.UNITY/f"{stem}_{i:02}.png")
        bpy.ops.render.render(write_still=True)
    print("CAMPAIGN CLIP",stem,flush=True)

    return record

selected=sys.argv[sys.argv.index("--")+1:] if "--" in sys.argv else []
target=art.UNITY/"CampaignAttackContacts.json"
entries={r["clip"]:r for r in json.loads(target.read_text())["attacks"]} if selected and target.exists() else {}
for prefix,rig,kind in CAST:
    if not selected or prefix in selected or selected==["--warnings"]:
        record=render_cast(prefix,rig,kind)
        if record: entries[record["clip"]]=record
if "--warnings" not in selected: target.write_text(json.dumps({"attacks":list(entries.values())},indent=2)+"\n")
