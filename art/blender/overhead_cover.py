"""Overhead guard props in the campaign sprite camera and material style."""
import sys
from pathlib import Path
import bpy
sys.path.insert(0, str(Path(__file__).resolve().parent))
import generate_prototype_art as art

for name in ("OverheadHill",):
    scene = art.clear_scene()
    scene.render.resolution_x = 320
    scene.render.resolution_y = 180
    if name == "OverheadHill":
        for i, (x,y,z,w,d,h) in enumerate([
            (0,0,0,.87,.52,.38), (-.55,0,-.05,.45,.34,.22),
            (.5,-.04,-.04,.45,.40,.27), (-.23,-.19,.12,.43,.22,.25),
            (.22,-.12,.16,.39,.28,.24)]):
            bpy.ops.mesh.primitive_ico_sphere_add(subdivisions=2,location=(x,y,z))
            rock=bpy.context.object
            rock.scale=(w,d,h)
            rock.data.materials.append(art.material("Earth"+str(i),(.34+i*.016,.26+i*.015,.16+i*.014)))
        art.camera(scene,(0,-5,1.1),(0,0,.05),2.1)
    art.render(scene,name,1)

# Pose the bearer independently so the Prodigal remains in front of the shield.
from math import radians
from mathutils import Vector
bpy.ops.wm.open_mainfile(filepath=str(Path(__file__).resolve().parent/"ManOfValour.blend"))
scene=bpy.context.scene
scene.frame_set(71)
shoulder=bpy.data.objects["Guard shoulder"]
parts=[bpy.data.objects["Shield "+name] for name in ("rim","face","boss")]
for obj in (shoulder,*parts):
    obj.animation_data_clear()
for i in range(3):
    frame=180+i
    scene.frame_set(frame)
    strength=(i+1)/3
    shoulder.rotation_euler=(radians(-170*strength),0,radians(-8))
    shoulder.keyframe_insert(data_path="rotation_euler",frame=frame)
    bpy.context.view_layer.update()
    for j,obj in enumerate(parts):
        # Place the shield at the raised hand, with its outer face toward the sky.
        from mathutils import Matrix
        center=Vector((-.36+.23*strength,-.34,1.42+1.10*strength+j*.044))
        direction=Vector((0,-1+strength,strength)).normalized()
        obj.matrix_world=Matrix.Translation(center) @ Vector((0,0,1)).rotation_difference(direction).to_matrix().to_4x4()
    art.render(scene,f"AidOverhead_{i:02}",frame)
