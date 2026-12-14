"""Bake the Archaeologist's coiled whips, field gear and throwing motion."""
import json
import math
import sys
from pathlib import Path

import bpy
from bpy_extras.object_utils import world_to_camera_view
from mathutils import Vector

here = Path(__file__).resolve().parent
sys.path.insert(0, str(here))
import generate_prototype_art as art

bpy.ops.wm.open_mainfile(filepath=str(here / "Archaeologist.blend"))
scene = bpy.context.scene
scene.frame_set(1)
objects = bpy.data.objects
body = objects["Fighter root"]
for obj in [body, *body.children_recursive]:
    obj.animation_data_clear()
arm = objects["Weapon shoulder"]
guard = objects["Guard shoulder"]
grip = objects["Whip grip"]
lash = sorted((obj for obj in arm.children if obj.name.startswith("Braided leather")), key=lambda obj: obj.name)
for segment in lash:
    segment.parent = None
copper = art.material("Copper braid", (.65,.22,.05))
leather = art.material("Leather braid", (.28,.12,.055))
trim = objects["Chest insignia"].data.materials[0]
coat = art.material("Indigo field vest", (.055,.15,.26))
vest = [art.box("Padded vest", (0,-.15,1.51),(.70,.45,.63),coat,.09,body)]
for side in (-1,1):
    vest.append(art.box("Pocket flap", (side*.18,-.39,1.53),(.22,.065,.115),trim,.025,body))
body_parts = [o for o in body.children if o.name.startswith("Chest")]
base_widths = [obj.scale.x for obj in lash]
cam = scene.camera
cam.data.ortho_scale = 4.45
cam.location += cam.rotation_euler.to_matrix() @ Vector((-.71,0,0))
scene.render.resolution_x = scene.render.resolution_y = 224
scene.render.resolution_percentage = 100
scene.display.render_aa = "8"
rad = math.radians
# Shoulder pitch, forward lean, stride, uncoiling, travelling wave height.
rest = (14,0,0,0,0)
attack = [rest,(-20,4,18,.09,.20),(-80,9,-14,.18,.50),(-125,6,26,.36,.90),
          (19,-6,34,.68,.54),(78,-12,30,1,0),(86,-10,18,.85,-.25),
          (54,-5,-14,.55,-.29),(29,0,12,.18,-.12),rest]
throw = [rest,(-28,8,15,0,0),(-100,11,-17,0,0),(-145,8,23,0,0),
         (57,-10,34,0,0),(84,-14,30,0,0),(86,-12,23,0,0),(52,-5,-18,0,0),(29,0,12,0,0),rest]
brace = [rest,(23,4,12,0,0),(35,8,18,0,0),(47,15,22,0,0),(43,9,18,0,0),(24,4,8,0,0),rest]
clips = {"Attack":attack,"Guard":brace,"Hit":[rest,(36,21,-14,0,0),rest],"Fall":[rest]*6,"Throw":throw}
marks = []
def key(obj, frame):
    for prop in ("location","rotation_euler","scale"):
        obj.keyframe_insert(data_path=prop,frame=frame)

for variant in range(4):
    braided, padded = bool(variant & 1), bool(variant & 2)
    prefix = ("CopperWhip" if braided else "FieldWhip") + ("Vest" if padded else "")
    for parts,visible in ((body_parts,not padded),(vest,padded)):
        for obj in parts: obj.hide_render = obj.hide_viewport = not visible
    frame = 0
    for clip,poses in clips.items():
        for i,(pitch,lean,stride,extension,wave) in enumerate(poses):
            frame += 1
            scene.frame_set(frame)
            fall = i*16 if clip=="Fall" else 0
            body.rotation_euler=(0,rad(lean+fall),rad(-lean*.55))
            body.location=(-.005*fall,0,-abs(stride)*.001)
            arm.rotation_euler=(rad(-28),rad(pitch),rad(-9))
            guard.rotation_euler=(rad(-30),rad(-22-(i if clip=="Guard" else 0)*7),rad(10))
            objects["Head"].rotation_euler.y=rad(-lean*.50)
            for n,hip in enumerate((objects["Hip"],objects["Hip.001"])):
                hip.rotation_euler.y=rad(stride*(1 if n else -1))
            for obj in (body,arm,guard,objects["Head"],objects["Hip"],objects["Hip.001"]): key(obj,frame)
            bpy.context.view_layer.update()
            anchor=grip.matrix_world @ Vector((0,0,-.14))
            hand=grip.matrix_world.translation
            def point(t):
                angle=t*math.tau*1.55
                coil=Vector((.27*math.sin(angle),-.08*t,-.29*(1-math.cos(angle))))
                reach=2.20 if braided else 1.94
                snap=Vector((-reach*t,-.30*t,.16*t+wave*math.sin(t*math.tau-math.pi*.4)*t))
                return anchor + coil.lerp(snap,extension)
            for n,obj in enumerate(lash):
                obj.hide_render = clip=="Throw"
                obj.data.materials[0]=copper if braided and n%3!=1 else leather
                obj.scale.x=base_widths[n]*(1.40 if braided else 1.15)
                art.position_segment(obj,point(n/len(lash)),point((n+1)/len(lash)))
                key(obj,frame)
            grip.hide_render=clip=="Throw"
            art.render(scene,f"{prefix}{clip}_{i:02}",frame)
            source = point(1) if clip=="Attack" and i==5 else hand if clip=="Throw" else None
            if source is not None:
                pos=world_to_camera_view(scene,cam,source)
                assert 0 < pos.x < 1 and 0 < pos.y < 1,(prefix,clip,i,pos)
                marks.append(dict(clip=prefix+clip+(str(i) if clip=="Throw" else ""),x=pos.x,y=pos.y))
    if variant==0:
        grip.hide_render=False
        for obj in lash: obj.hide_render=False
        scene.frame_set(1)
        scene.frame_end=frame
        bpy.context.preferences.filepaths.save_version=0
        art.save("ArchaeologistEquipment")
(art.UNITY/"WhipContacts.json").write_text(json.dumps({"attacks":marks},indent=2)+"\n")
