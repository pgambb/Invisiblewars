"""Render the Man of Valour's sword variant exclusively for The Construct."""
import math
import sys
from pathlib import Path

import bpy
from mathutils import Vector

root = Path(__file__).resolve().parent
sys.path.insert(0, str(root))
import generate_prototype_art as art
from character_pilot import plate

out = root.parent / "tactical"
out.mkdir(exist_ok=True)
bpy.ops.wm.open_mainfile(filepath=str(root / "Cast" / "ManOfValour.blend"))
scene = bpy.context.scene
weapon = bpy.data.objects["Weapon shoulder"]
guard = bpy.data.objects["Guard shoulder"]
body = bpy.data.objects["Fighter root"]
for part in scene.objects:
    if part.name.startswith(("Oak fighting staff", "Staff ferrule", "Shield ")):
        part.hide_render = True
gold = art.material("Golden quillons", (.86,.48,.12))
steel = art.material("Steel", (.55,.72,.87))
edge = art.material("Silver edge", (.96,.97,1))
grip = art.material("Leather grip", (.18,.08,.04))
art.disk("Grip", (.073,-.15,-.52), (0,0,1), .052,.39,grip,weapon,10)
art.box("Pommel",(.073,-.15,-.315),(.13,.13,.13),gold,.025,weapon)
art.box("Guard",(.073,-.15,-.71),(.47,.135,.105),gold,.025,weapon)
for side in (-1,1):
    x = .073 + side*.11
    plate("Edge",[(.073,-.2,-.75),(x,-.2,-.75),(x,-.2,-1.60),(.073,-.2,-1.92)],.075,edge if side>0 else steel,weapon)
art.box("Fuller",(.073,-.211,-1.16),(.025,.012,.8),gold,.004,weapon)
scene.camera.data.ortho_scale = 4.45
scene.camera.location.z += .31
art.set_cast_quality(scene)
for i in range(14):
    art.render(scene,f"Strike_{i:02d}",81+i,out)
for i in range(3):
    art.render(scene,f"Hit_{i:02d}",41+i,out)
for i in range(16):
    scene.frame_set(1)
    phase = math.tau*i/16
    body.rotation_euler.z = math.radians(4+3*math.sin(phase))
    weapon.rotation_euler = (math.radians(-27+4*math.sin(phase+.6)),.35,-.15)
    guard.rotation_euler = (math.radians(-34-4*math.sin(phase)), -.31,.06)
    scene.render.filepath = str(out/f"Guard_{i:02d}.png")
    bpy.ops.render.render(write_still=True)
