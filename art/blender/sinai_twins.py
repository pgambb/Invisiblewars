"""Blender 4.2 background export. Split only the battle poses of the original Sinai pair."""
from pathlib import Path
import bpy as b
import uuid
from mathutils import Vector

base = Path(__file__).resolve().parent
assets = base.parents[1] / 'Invisible Wars/Assets'
art = assets / 'Content/Resources/PrototypeArt'
guard = assets / 'Resources/CombatGuard'


def render(folder, suffix, frame):
    scene.frame_set(frame)
    path = folder / (prefix + suffix + '.png')
    scene.render.filepath = str(path)
    b.ops.render.render(write_still=True)
    meta = Path(str(path) + '.meta')
    if not meta.exists():
        template = (folder / ('WildCaptors' + suffix + '.png.meta')).read_text()
        guid = template.split('guid: ')[1].splitlines()[0]
        meta.write_text(template.replace(guid, uuid.uuid5(uuid.NAMESPACE_URL, path.relative_to(assets).as_posix()).hex))


def isolate(source):
    b.ops.wm.open_mainfile(filepath=str(base / source / 'WildCaptors.blend'), use_scripts=False)
    s = b.context.scene
    s.frame_set(1)
    other = s.objects['Fixed captor' + ('' if spear else '.001')]
    for part in other.children_recursive:
        part.hide_render = True
    pivot = s.objects['Fixed captor' + ('.001' if spear else '')]
    pivot.animation_data_clear()
    pivot.location = (0, 0, 0)
    pivot.scale = (.94 if spear else 1,) * 3
    s.camera.data.ortho_scale = 4.1
    s.camera.location.z = 4.26
    s.render.resolution_x = s.render.resolution_y = 384
    s.render.resolution_percentage = 100
    s.render.engine = 'BLENDER_WORKBENCH'
    s.display.render_aa = '8'
    s.display.shading.light = 'STUDIO'
    s.display.shading.color_type = 'MATERIAL'
    s.render.image_settings.file_format = 'PNG'
    s.render.image_settings.color_mode = 'RGBA'
    s.render.film_transparent = True
    return s, pivot


for spear, prefix in [(True, 'SinaiSpear'), (False, 'SinaiShield')]:
    scene, root = isolate('Guard')
    render(art, '', 1)
    for i in range(44):
        render(guard, f'Stance_{i:02}', i+1)
    scene.frame_set(1)
    joints = {o.name.split('.')[0]: o for o in root.children_recursive if o.type == 'EMPTY'}
    rest = {o: o.matrix_basis.copy() for o in [root, *joints.values()]}
    for o in rest:
        o.animation_data_clear()
    for clip, poses in [('Attack', [-.28, -.48, .55, 1, .54, 0]), ('Hit', [1, .55, 0]),
                        ('Defeat', [.13, .34, .57, .82, 1])]:
        for i, t in enumerate(poses):
            for o, matrix in rest.items():
                o.matrix_basis = matrix
            chest, head = joints['Chest'], joints['Head']
            shoulder, elbow = joints['Weapon shoulder'], joints['Sword elbow']
            if clip == 'Attack':
                chest.rotation_euler.x -= .21*t
                chest.rotation_euler.z -= .42*t
                shoulder.rotation_euler.x -= .95*t
                elbow.rotation_euler.x += .37*t
                joints['Guard shoulder'].rotation_euler.z -= .28*t
                hand = joints['Sword hand']
                b.context.view_layer.update()
                aim = Vector((-.80, -.59, .03 if spear else .34)).to_track_quat('-Z', 'Y')
                local = (hand.parent.matrix_world @ hand.matrix_parent_inverse).to_quaternion().inverted() @ aim
                hand.rotation_euler = hand.rotation_euler.to_quaternion().slerp(local, max(0, t)).to_euler()
            else:
                chest.rotation_euler.x += .28*t
                head.rotation_euler.x += .31*t
                shoulder.rotation_euler.z += .47*t
                if clip == 'Defeat':
                    root.rotation_euler.y = 1.47*t
                    root.location.x -= .55*t
                    root.location.z += .36*t
            render(art, f'{clip}_{i:02}', 1)
    scene, root = isolate('StunRecovery')
    for clip, start in [('Stunned', 1), ('Recover', 10)]:
        for i in range(8):
            render(art / 'Stunned', f'{clip}_{i:02}', i+start)
