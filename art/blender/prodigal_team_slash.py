"""Render the Prodigal Son's team rush from his campaign model."""
import math
import sys
from pathlib import Path

import bpy
from mathutils import Vector

root = Path(__file__).resolve().parent
sys.path.insert(0, str(root))
import generate_prototype_art as art
from character_pilot import plate

bpy.ops.wm.open_mainfile(filepath=str(root / "ProdigalSon.blend"))
scene = bpy.context.scene
body = bpy.data.objects["Fighter root"]
weapon = bpy.data.objects["Weapon shoulder"]
guard = bpy.data.objects["Guard shoulder"]
hips = sorted((part for part in body.children if part.name.startswith("Hip")), key=lambda part: part.name)
for part in weapon.children_recursive:
    if part.name.startswith("Carved wood"):
        part.hide_render = True
bronze = art.material("Slash bronze", (.91, .66, .29))
edge = art.material("Burnished cutting edge", (.99, .86, .58))
art.disk("Sword grip", (.075,-.15,-.54), (0,0,1), .055, .32, bronze, weapon, 10)
art.box("Sword guard", (.075,-.15,-.68), (.33,.11,.09), bronze, .02, weapon)
plate("Short sword", [(-.025,-.18,-.70),(.17,-.18,-.70),(.17,-.18,-1.35),(.075,-.18,-1.65),(-.025,-.18,-1.35)], .07, edge, weapon)
scene.camera.data.ortho_scale = 4.1
forward = Vector((-7,-6,0)).normalized()
for i, angle in enumerate((-42,-91,-146,-198,-236,-270,-287,-302)):
    frame = 81+i
    scene.frame_set(frame)
    stride = (.4,1,.25,-.9,-.5,.65,.35,0)[i]
    body.rotation_euler.z = math.radians((-6,-12,-18,-8,3,12,18,10)[i])
    body.location.z = .065*abs(stride)
    direction = forward * math.sin(math.radians(angle))
    direction.z = -math.cos(math.radians(angle))
    weapon.rotation_euler = Vector((0,0,-1)).rotation_difference(body.rotation_euler.to_matrix().inverted() @ direction).to_euler()
    guard.rotation_euler = (math.radians(-19-16*stride),-.25,.12)
    for hip, side in zip(hips,(-1,1)):
        hip.rotation_euler.x = math.radians(32*stride*side)
        hip.keyframe_insert(data_path="rotation_euler",frame=frame)
    for part in (body,weapon,guard):
        part.keyframe_insert(data_path="rotation_euler",frame=frame)
    body.keyframe_insert(data_path="location",frame=frame)
    art.render(scene, f"TeamHeroSlash_{i:02d}", frame)
