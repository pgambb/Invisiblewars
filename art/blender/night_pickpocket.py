"""Render the Noah pickpocket from the existing Rope Cutter character rig."""
import math
import sys
from pathlib import Path

import bpy
from mathutils import Vector

here = Path(__file__).resolve().parent
sys.path.insert(0, str(here))
import generate_prototype_art as art

bpy.ops.wm.open_mainfile(filepath=str(here / "RopeCutter.blend"))
scene = bpy.context.scene
scene.frame_set(1)
root = bpy.data.objects["Fighter root"]
shoulders = [bpy.data.objects[n] for n in ("Weapon shoulder", "Guard shoulder")]
cloth = bpy.data.objects["Upper arm"].active_material
leather = bpy.data.objects["Gauntlet"].active_material
skin = bpy.data.objects["Glove"].active_material
for obj in [root, *root.children_recursive]:
    obj.animation_data_clear()
for arm in shoulders:
    for obj in list(arm.children_recursive):
        bpy.data.objects.remove(obj, do_unlink=True)
hips = [obj for obj in root.children if "hip" in obj.name.lower()]
arms = []
for arm in shoulders:
    upper = art.box("Thief sleeve",(0,0,0),(.20,.23,1),cloth,.03,root)
    lower = art.box("Forearm wrap",(0,0,0),(.15,.17,1),leather,.025,root)
    palm = art.box("Palm",(0,0,0),(.19,.16,.14),skin,.03,root)
    fingers = [art.box("Reaching finger",(-.11,-.058+j*.039,0),(.14,.035,.043),skin,.01,palm) for j in range(4)]
    art.box("Thumb",(-.04,-.096,.037),(.085,.065,.065),skin,.012,palm)
    arms.append((upper,lower,palm,fingers))
scene.camera.data.ortho_scale=4.2
scene.camera.location.x -= .27
art.set_cast_quality(scene)
# Each pose specifies lead hand reach, hand height, torso lean, stride and grip closure.
clips={
    "Grab":[(.05,1.3,-2,5,1),(.12,1.17,-6,16,1),(-.18,1.14,-12,28,.4),(-.51,1.08,-17,34,0),
            (-.77,1.03,-19,30,0),(-.78,1.04,-17,25,1),(-.48,1.17,-9,12,1),(-.10,1.32,-2,5,1)],
    "Run":[(-.14*math.sin(i*math.pi/3),1.2+.18*math.cos(i*math.pi/3),-9,32*math.sin(i*math.pi/3),1) for i in range(6)],
    "Slip":[(-.16,1.26,-8,28,.7),(-.32,1.50,8,48,0),(-.48,1.66,28,57,0),(-.52,1.74,54,40,0),
            (-.39,1.65,77,16,0),(-.28,1.41,78,5,.2),(-.36,.88,55,-17,.3),(-.25,.95,26,-24,.5),(-.12,1.12,8,-12,.8),(.04,1.3,-2,4,1)]}
for name,poses in clips.items():
    for i,(x,z,lean,stride,grip) in enumerate(poses):
        root.rotation_euler.y=math.radians(lean)
        root.location=(-.70*max(0,lean)/78,0,.12*abs(math.sin(math.radians(stride))) if name=="Run" else max(0,lean)*.004)
        for j,hip in enumerate(hips):
            hip.rotation_euler.y=math.radians(stride*(1 if j else -1))
        for j,(upper,lower,palm,fingers) in enumerate(arms):
            start=shoulders[j].location.copy()
            end=Vector((x,-.53,z)) if j==0 else Vector((.23-x*.36,-.28,1.24+(z-1.25)*.6))
            axis=end-start
            normal=axis.normalized()
            pole=Vector((.5,-.26,-.67))
            bend=(pole-normal*pole.dot(normal)).normalized()
            elbow=(start+end)/2+bend*math.sqrt(max(.016,.48**2-axis.length_squared/4))
            art.position_segment(upper,start,elbow)
            art.position_segment(lower,elbow,end)
            palm.location=end
            for finger in fingers:
                finger.rotation_euler.y=-grip*1.22
                finger.location.z=-.035*grip
        scene.render.filepath=str(art.UNITY / f"NightThief{name}_{i:02}.png")
        bpy.ops.render.render(write_still=True)
