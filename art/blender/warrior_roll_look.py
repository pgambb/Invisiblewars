import bpy as b,math as m
from pathlib import Path
base=Path('E:/InvisibleWars/art/blender')
b.ops.wm.open_mainfile(filepath=str(base/'Guard/Warrior.blend'),use_scripts=False)
s=b.context.scene;s.frame_set(1);head=s.objects.get('Head')
assert head is not None
for o in s.objects:o.animation_data_clear()
rest=head.rotation_euler.copy()
s.frame_end=16;s.render.fps=20
for i in range(16):
 s.frame_set(i+1);u=i/15;head.rotation_euler=rest.copy();head.rotation_euler.z+=1.2*m.sin(m.pi*u)**2;head.rotation_euler.y-=.08*m.sin(m.pi*u)
 head.keyframe_insert(data_path='rotation_euler')
b.context.preferences.filepaths.save_version=0
b.ops.wm.save_as_mainfile(filepath=str(base/'ArchaeologistDodge/WarriorRollLook.blend'))
s.render.resolution_x=s.render.resolution_y=384;s.render.resolution_percentage=100
for i in range(16):
 s.frame_set(i+1);s.render.filepath=f'E:/InvisibleWars/Invisible Wars/Assets/Content/Resources/PrototypeArt/ArchaeologistDodge/WarriorRollLook_{i:02}.png';b.ops.render.render(write_still=True)
