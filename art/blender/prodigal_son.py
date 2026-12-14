"""Rebuild the Prodigal Son and his allied fighter with the campaign sprite camera."""
import math
import sys
from pathlib import Path

import bpy
from mathutils import Vector

ROOT = Path(__file__).resolve().parent
sys.path.insert(0, str(ROOT))
import generate_prototype_art as art
from character_pilot import plate


def model(ally):
    bpy.ops.wm.open_mainfile(filepath=str(ROOT / "Scholar.blend"))
    bpy.context.preferences.filepaths.save_version = 0
    scene = bpy.context.scene
    scene.frame_set(1)
    body = bpy.data.objects["Fighter root"]
    head = bpy.data.objects["Head"]
    shoulder = bpy.data.objects["Guard shoulder"]
    weapon = bpy.data.objects["Weapon shoulder"]
    for obj in list(scene.objects):
        if obj.name.split(".")[0] in ("Tailored hood", "Hood crown", "Mask", "Weathered beard",
                "Long stole", "Chestplate", "Chest inlay", "Chest lames", "Chest gem",
                "Chest insignia", "Overlapping shoulder plate", "Woven mantle", "Knee plate"):
            obj.hide_render = obj.hide_viewport = True
    cloth = art.material("Indigo linen" if ally else "Madder cloak",
                         (.11,.28,.34) if ally else (.60,.19,.085))
    hem = art.material("Undyed linen", (.85,.67,.37))
    leather = art.material("Worn leather", (.23,.115,.055))
    metal = art.material("Hammered bronze", (.62,.37,.12))
    bpy.data.materials["Dyed cloth"].diffuse_color = (.21,.32,.30,1)
    bpy.data.materials["Shoulder and hem"].diffuse_color = (.42,.29,.15,1)
    def panel(name, outline, y, depth, mat, parent=body):
        return plate(name, [(x,y,z) for x,z in outline], depth, mat, parent)
    panel("Travel tunic", [(-.30,1.59),(.31,1.6),(.405,.67),(.12,.62),(-.39,.72)],-.22,.43, hem)
    panel("Shoulder cloak", [(-.46,1.69),(-.29,1.88),(.22,1.78),(.36,1.59),(-.13,1.27),(-.43,.94)],-.31,.48,cloth)
    panel("Mended seam", [(-.32,1.59),(-.29,1.62),(-.09,1.44),(-.12,1.41)],-.33,.022,hem)
    art.box("Belt pouch",(.27,-.23,1.03),(.18,.12,.23),leather,.035,body)
    art.box("Hair", (0,.015,.30),(.46,.41,.19),leather,.07,head)
    if ally:
        for obj in scene.objects:
            if obj.name.startswith("Carved wood"):
                obj.hide_render = obj.hide_viewport = True
        art.disk("Oak fighting staff", (.073,-.15,-.78),(0,0,1),.046,2.04,leather,weapon,10)
        art.disk("Bronze cap",(0,0,.36),(0,0,1),.245,.15,metal,head)
        art.disk("Shield rim",(-.07,-.26,-.44),(0,-1,0),.47,.115,metal,shoulder)
        art.disk("Shield face",(-.07,-.32,-.44),(0,-1,0),.41,.04,cloth,shoulder)
        art.disk("Shield boss",(-.07,-.36,-.44),(0,-1,0),.105,.085,metal,shoulder)
        for z in (-1.76,.20):
            art.disk("Staff ferrule",(.073,-.15,z),(0,0,1),.049,.10,metal,weapon,10)
    scene.camera.location = (6,-7,3.45)
    scene.camera.rotation_euler = (Vector((0,0,1.24))-scene.camera.location).to_track_quat("-Z","Y").to_euler()
    scene.camera.data.ortho_scale = 3.55
    scene.render.resolution_x = scene.render.resolution_y = 224
    scene.display.render_aa = "5"
    if ally:
        # The source faces left in camera space; Unity mirrors it on the hero side.
        attack_axis = Vector((-7,-6,0)).normalized()
        hips = sorted((obj for obj in body.children if obj.name.startswith("Hip")),key=lambda obj:obj.name)
        for i, angle in enumerate((-42,-68,-95,-125,-153,-179,-201,-224,-249,-270,-278,-260,-218,-160)):
            frame = 81+i
            scene.frame_set(frame)
            stride = (0,.72,1,.25,-.8,-1,-.25,.7,.95,.6,.45,.25,0,-.28)[i]
            twist = (0,-8,-14,-19,-22,-19,-12,-4,7,13,16,12,6,0)[i]
            body.rotation_euler = (0,0,math.radians(twist))
            body.location.z = .04*abs(stride)
            direction = attack_axis * math.sin(math.radians(angle))
            direction.z = -math.cos(math.radians(angle))
            local_direction = body.rotation_euler.to_matrix().inverted() @ direction
            weapon.rotation_euler = Vector((0,0,-1)).rotation_difference(local_direction).to_euler()
            shoulder.rotation_euler = (math.radians(-18-12*stride),-.25,.12)
            for hip, side in zip(hips,(-1,1)):
                hip.rotation_euler.x = math.radians(32*stride*side)
                hip.keyframe_insert(data_path="rotation_euler",frame=frame)
            for part in (body,weapon,shoulder):
                part.keyframe_insert(data_path="rotation_euler",frame=frame)
            body.keyframe_insert(data_path="location",frame=frame)
        scene.timeline_markers.new("Dash and staff swing",frame=81)
        scene.timeline_markers.new("Plant and contact",frame=90)
        for i,angle in enumerate((-18,4,30,46,40,18)):
            frame=71+i
            scene.frame_set(frame)
            weapon.rotation_euler=(math.radians(-20),.22,-.14)
            shoulder.rotation_euler=(math.radians(-angle*.3-8),-.22,.15)
            for arm in (weapon,shoulder):
                arm.keyframe_insert(data_path="rotation_euler",frame=frame)
        scene.timeline_markers.new("AidShield",frame=71)
        scene.frame_end=94
        scene.frame_set(1)
        art.save("ManOfValour")
        for name,start,count in (("AidShield",71,6),("AidStrike",81,14)):
            if name == "AidStrike":
                scene.camera.data.ortho_scale = 4.75
                scene.camera.location.z += .38
            for i in range(count):
                art.render(scene,f"{name}_{i:02d}",start+i)
    else:
        scene.frame_set(61)
        shoulder.rotation_euler=(math.radians(-135),-.30,.2)
        shoulder.keyframe_insert(data_path="rotation_euler",frame=61)
        scene.timeline_markers.new("Call for Aid",frame=61)
        scene.frame_end=61
        scene.frame_set(1)
        art.save("ProdigalSon")
        art.render(scene,"BoardProdigalSonIdle",1)
        art.render(scene,"ProdigalSignal",61)
        for clip,start,count in (("Swing",1,4),("Walk",51,6),("Guard",11,3),("Hit",41,3),("Fall",31,4)):
            for i in range(count):
                art.render(scene,f"BoardProdigalSon{clip}_{i:02d}",start+i)
        art.camera(scene,(3.1,-8.8,2.85),(0,0,1.80),2.02)
        scene.render.resolution_x=scene.render.resolution_y=384
        art.render(scene,"ProdigalSonPortrait",1)


if "--ally-only" not in sys.argv:
    model(False)
model(True)
