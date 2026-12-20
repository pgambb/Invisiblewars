"""Bake Scholar equipment on one two-handed staff rig with optional level-six pack."""
import json
import math
import sys
from pathlib import Path
import bpy
from mathutils import Vector
from bpy_extras.object_utils import world_to_camera_view

here = Path(__file__).resolve().parent
sys.path.insert(0,str(here))
import generate_prototype_art as art

bpy.ops.wm.open_mainfile(filepath=str(here/"Scholar.blend"))
scene = bpy.context.scene
scene.frame_set(1)
objects = bpy.data.objects
body = objects["Fighter root"]
for obj in [body,*body.children_recursive]:
    obj.animation_data_clear()

def socket(name):
    obj = art.pivot(name,(0,0,0))
    obj.parent = body
    return obj

staff = socket("Staff between hands")
arms = []
for shoulder in (objects["Weapon shoulder"],objects["Guard shoulder"]):
    elbow = socket(shoulder.name+" elbow")
    glove = next(o for o in shoulder.children if o.name.startswith("Glove"))
    sleeve = next(o for o in shoulder.children if o.name.startswith("Gauntlet"))
    sleeve.parent = elbow
    sleeve.location = (0,0,-.15)
    glove.parent = body
    for obj in list(shoulder.children):
        if obj.name.startswith("Carved wood"):
            obj.hide_render = obj.hide_viewport = True
    arms.append((shoulder,elbow,glove))

oak = art.material("Polished oak",(.37,.17,.065))
brass = objects["Chest insignia"].data.materials[0]
leather = art.material("Chestnut leather",(.32,.12,.045))
linen = art.material("Rolled linen",(.78,.67,.43))
jade = art.material("Sage wool",(.10,.35,.31))
def cylinder(name,z,radius,length,material):
    return art.disk(name,(0,0,z),(0,0,1),radius,length,material,staff,10)

ends = (.99,1.18)
staff_sets = []
for banded,end in enumerate(ends):
    base = -.82
    parts = [cylinder("Staff shaft",(base+end)/2,.055 + .009*banded,end-base,oak),
             cylinder("Leather grip",0,.069,.30,leather)]
    if banded:
        for z in (base+.06,.81,1.01,end-.055):
            parts.append(cylinder("Brass ferrule",z,.085,.11,brass))
    staff_sets.append(parts)
plain = [obj for obj in body.children if obj.name.startswith(("Woven mantle","Long stole"))]
mantle = []
for part in plain:
    obj = part.copy()
    obj.data = part.data.copy()
    scene.collection.objects.link(obj)
    obj.name = "Sage "+part.name
    obj.data.materials[0] = jade if "mantle" in part.name else linen
    mantle.append(obj)

pack = [art.box("Scroll pack",(.11,.40,1.44),(.74,.48,.81),leather,.085,body),
        art.box("Foldover flap",(.11,.44,1.81),(.78,.49,.18),oak,.06,body),
        art.disk("Bedroll",(.10,.45,1.93),(1,0,0),.135,.91,linen,body,12)]
for side in (-1,1):
    pack.append(art.box("Pack strap",(side*.24,-.30,1.55),(.074,.12,.56),leather,.026,body))
    pack.append(art.disk("Bedroll tie",(.10+side*.27,.45,1.93),(1,0,0),.141,.056,leather,body,12))

# Rear grip x/z, shaft angle from vertical, front grip distance, lean, foot stride.
ready = (.09,1.15,-23,.44,0,6)
attack = [ready,(.29,1.15,-37,.43,4,-9),(.39,1.25,-60,.40,7,19),
          (.47,1.37,-78,.35,9,-23),(.27,1.42,-83,.43,0,25),
          (-.16,1.47,-86,.61,-12,33),(-.13,1.45,-87,.58,-10,27),
          (.06,1.34,-65,.50,-5,-17),(.19,1.20,-36,.45,0,12),ready]
guard = [ready,(.23,1.24,-23,.44,2,11),(.22,1.34,-35,.53,4,18),
         (.22,1.41,-41,.58,7,22),(.27,1.35,-32,.51,11,14),(.23,1.24,-22,.46,4,-8),ready]
clips = {"Attack":attack,"Guard":guard,"Hit":[ready,(.34,1.28,-35,.44,22,-12),ready],"Fall":[ready]*6}
rad = math.radians
def key(obj,frame):
    for prop in ("location","rotation_euler","scale"):
        obj.keyframe_insert(data_path=prop,frame=frame)

def pose(frame,values,fall,casting=False):
    x,z,pitch,slide,lean,stride = values
    body.location = (-.004*fall,0,-abs(stride)*.001)
    body.rotation_euler = (0,rad(lean+fall),rad(-lean*.45))
    rear = Vector((x,-.46,z))
    staff.location = rear
    staff.rotation_euler = (0,rad(pitch),0)
    axis = staff.rotation_euler.to_matrix() @ Vector((0,0,1))
    for i,(upper,lower,hand) in enumerate(arms):
        end = rear+i*slide*axis
        if casting:
            # Release the planted staff and open both hands at shoulder height.
            reach = slide
            outside = -.62 if i else .62
            end = end.lerp(Vector((outside,-.38,2.32)),reach)
        start = upper.location
        delta = end-start
        direction = delta.normalized()
        pole = Vector((-.7 if i else .7,.08,-.55))
        bend = (pole-direction*direction.dot(pole)).normalized()
        joint = (start+end)/2 + bend*math.sqrt(max(.004,.47**2-delta.length_squared/4))
        for bone,a,b,length in ((upper,start,joint,.30),(lower,joint,end,.28)):
            bone.location = a
            bone.rotation_euler = Vector((0,0,-1)).rotation_difference((b-a).normalized()).to_euler()
            bone.scale = (1,1,(b-a).length/length)
            key(bone,frame)
        hand.location = end
        hand.rotation_euler = staff.rotation_euler
        key(hand,frame)
    for i,hip in enumerate((objects["Hip"],objects["Hip.001"])):
        hip.rotation_euler.y = rad(stride*(1 if i else -1))
        key(hip,frame)
    objects["Head"].rotation_euler.y = rad(-lean*.40)
    for obj in (body,staff,objects["Head"]): key(obj,frame)

scene.render.resolution_x = scene.render.resolution_y = 224
scene.render.resolution_percentage = 100
scene.display.render_aa = "8"
scene.camera.data.ortho_scale = 3.92
scene.camera.location += scene.camera.rotation_euler.to_matrix() @ Vector((-.20,0,0))
frame = 0
for clip,poses in clips.items():
    for i,values in enumerate(poses):
        frame += 1
        pose(frame,values,16*i if clip=="Fall" else 0)
cast_only = "--rebuke" in sys.argv
cast_start = frame
for lift in (.25,.65,1):
    frame += 1
    pose(frame,(.36,1.04,0,lift,-3,5),0,True)
scene.frame_end = frame
marks = []
for variant in range(8):
    banded,robed,packed = (bool(variant & bit) for bit in (1,2,4))
    prefix = ("BandedStaff" if banded else "OakStaff")+("Mantle" if robed else "")+("Pack" if packed else "")
    for parts,visible in ((staff_sets[0],not banded),(staff_sets[1],banded),
                          (plain,not robed),(mantle,robed),(pack,packed)):
        for obj in parts: obj.hide_render = obj.hide_viewport = not visible
    scene.frame_set(1)
    if cast_only:
        for i in range(3):
            art.render(scene,f"{prefix}Rebuke_{i:02}",cast_start+i+1)
        continue
    if variant == 0:
        bpy.context.preferences.filepaths.save_version = 0
        art.save("ScholarEquipment")
    frame = 0
    for clip,poses in clips.items():
        for i in range(len(poses)):
            frame += 1
            art.render(scene,f"{prefix}{clip}_{i:02}",frame)
            if (clip,i) in (("Attack",5),("Guard",3)):
                contact = ends[banded] if clip=="Attack" else .68
                point = world_to_camera_view(scene,scene.camera,staff.matrix_world @ Vector((0,0,contact)))
                assert 0<point.x<1 and 0<point.y<1
                marks.append(dict(clip=prefix+clip,x=point.x,y=point.y))
if not cast_only: (art.UNITY/"ScholarContacts.json").write_text(json.dumps({"attacks":marks},indent=2)+"\n")
