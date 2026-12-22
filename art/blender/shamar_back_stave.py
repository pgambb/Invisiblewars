"""Shamar: preserve shield combat poses and carry the stave diagonally on his back."""
import sys
from pathlib import Path
from math import radians
import bpy
from mathutils import Matrix, Vector
root = Path(__file__).resolve().parent
sys.path.insert(0, str(root))
import generate_prototype_art as art
bpy.ops.wm.open_mainfile(filepath=str(root / 'Cast' / 'ManOfValour.blend'))
scene = bpy.context.scene
scene.frame_set(71)
body = bpy.data.objects['Fighter root']
staff = bpy.data.objects['Oak fighting staff']
# A body-mounted socket keeps the weapon independent of both attacking arms.
socket = bpy.data.objects.new('Back stave socket', None)
scene.collection.objects.link(socket)
socket.parent = body
socket.location = (0, .30, 1.35)
socket.rotation_euler = (0, radians(-38), 0)
parts = [staff] + sorted([o for o in scene.objects if o.name.startswith('Staff ferrule')], key=lambda o:o.name)
assert len(parts) == 3
for obj, z in zip(parts, (0, -.98, .98)):
    obj.animation_data_clear()
    obj.parent = socket
    obj.matrix_parent_inverse = Matrix.Identity(4)
    obj.location = (0, 0, z)
    obj.rotation_euler = (0, 0, 0)
    obj.hide_render = False
# Leather loops attach the carried weapon to the back of his tunic.
leather = art.material('Stave carrying loops', (.17,.085,.035))
for z in (-.34,.34):
    art.disk('Back stave loop', (0,0,z), (0,0,1), .060, .09, leather, socket, 10)
scene.camera.location = (6,-7,3.45)
scene.camera.rotation_euler = (Vector((0,0,1.24))-scene.camera.location).to_track_quat('-Z','Y').to_euler()
scene.camera.data.ortho_scale = 3.55
art.set_cast_quality(scene)
bpy.context.preferences.filepaths.save_version = 0
for i in range(6):
    art.render(scene, f'AidShield_{i:02}', 71+i)
scene.frame_set(71)
bpy.ops.wm.save_as_mainfile(filepath=str(root/'Cast'/'Shamar.blend'))
shoulder = bpy.data.objects['Guard shoulder']
shield = [bpy.data.objects['Shield '+name] for name in ('rim','face','boss')]
for obj in (shoulder,*shield):
    obj.animation_data_clear()
for i in range(3):
    frame = 180+i
    scene.frame_set(frame)
    strength = (i+1)/3
    shoulder.rotation_euler = (radians(-170*strength),0,radians(-8))
    shoulder.keyframe_insert(data_path='rotation_euler',frame=frame)
    bpy.context.view_layer.update()
    for j,obj in enumerate(shield):
        center = Vector((-.36+.23*strength,-.34,1.42+1.10*strength+j*.044))
        direction = Vector((0,-1+strength,strength)).normalized()
        obj.matrix_world = Matrix.Translation(center) @ Vector((0,0,1)).rotation_difference(direction).to_matrix().to_4x4()
        obj.keyframe_insert(data_path='location',frame=frame)
        obj.keyframe_insert(data_path='rotation_euler',frame=frame)
    art.render(scene,f'AidOverhead_{i:02}',frame)
scene.frame_set(180)
bpy.ops.wm.save_as_mainfile(filepath=str(root/'Cast'/'ShamarOverhead.blend'))
print('PASS Shamar back stave: six bash and three overhead frames')
