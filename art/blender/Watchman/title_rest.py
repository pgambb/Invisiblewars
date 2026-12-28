"""Blender 4.2: -b -P art/blender/Watchman/title_rest.py -- proof|all
Bake the existing Watchman into a seated title loop at a fixed ground origin.
"""
from pathlib import Path
import json
import struct
import zlib
import numpy as np

source = Path(__file__).resolve().with_name("drubles.py")
rig_source = source.read_text(encoding="utf-8-sig").split("\nframe=0\n", 1)[0]
exec(compile(rig_source, str(source), "exec"))

from bpy_extras.object_utils import world_to_camera_view

repo = source.parents[3]
output = repo / "Invisible Wars/Assets/Resources/Threshold"
proof = repo / "work/WatchmanTitleArt"
proof.mkdir(parents=True, exist_ok=True)
size = 192
idle_count = 12
glance_count = 20
is_proof = sys.argv[-1] == "proof"

# Keep the saddle, pelvis and both boot contact points the same through all poses.
ankles = [V((-.42, -.87, .209)), V((.43, -.69, .209))]
heel_angles = [-.26, .24]
pelvis_at_rest = V((0, .07, .365))
settled_hook = V((-.48, -1.20, .088))

def seated(breath, glance):
    torso = Euler((-.25 + .019 * breath + .019 * glance, -.085, -.06 - .035 * glance)).to_quaternion()
    pose(hip, pelvis_at_rest, (-.14, 0, 0))
    pose(body, pelvis_at_rest, torso)
    neck = pelvis_at_rest + torso @ V((0, 0, .987))
    pose(head, neck, (.54 - .475 * glance - .014 * breath, .065 - .065 * glance, .12 - .45 * glance))

    wrists = []
    for j, side in enumerate((-1, 1)):
        knee_pole = V((side * .35, -.20, 1.04))
        hip_joint = pelvis_at_rest + V((side * .205, 0, -.02))
        ik(legs[j], hip_joint, ankles[j], knee_pole, .549)
        pose(legs[j][-1], ankles[j], (0, 0, heel_angles[j]))

        shoulder = pelvis_at_rest + torso @ V((side * .438, -.016, .821))
        hand = V((-.438, -.552, .645)) if j == 0 else V((.434, -.489, .778))
        ik(arms[j], shoulder, hand, V((side * .79, .05, -.94)), .482)
        pose(arms[j][2], hand, (1.05, .18 * side, .20 * side))
        wrists.append(hand)

    grip = wrists[0] + V((-.028, -.063, -.02))
    foot_of_chain = V((-.484, -.739, .07))
    def tether(t):
        if t < .61:
            return grip.lerp(foot_of_chain,t/.61) + V((-.094, -.091, -.035)) * sin(pi*t/.61)
        u = (t-.61)/.39
        return foot_of_chain.lerp(settled_hook,u) + V((-.115, 0, -.025)) * sin(pi*u)
    visible = 9
    for i, link in enumerate(links):
        if i >= visible:
            pose(link, V((0,0,-6)))
            continue
        a = tether(i/visible)
        c = tether((i+1)/visible)
        d = c-a
        pose(link, (a+c)*.5, Z.rotation_difference(d.normalized()) @ Q(Z,.60+i*pi/2), d.length/.148)
    for part in wrap:
        pose(part,V((0,0,-6)))
    pose(hook, settled_hook, (-pi/2, .045, .40))

def timing(sample):
    if sample < idle_count:
        return sin(pi*2*sample/idle_count), 0
    phase = (sample-idle_count)/(glance_count-1)
    look = seq(phase, (0,0),(.12,0),(.41,1),(.68,1),(1,0))
    return .29*sin(2*pi*phase), look

def png(path, pixels):
    def chunk(kind, data):
        return struct.pack(">I",len(data))+kind+data+struct.pack(">I",zlib.crc32(kind+data))
    h,w,_ = pixels.shape
    # A horizontal delta filter keeps the transparent tile background cheap.
    delta = pixels.copy()
    delta[:,1:] -= pixels[:,:-1]
    rows = b"".join(b"\1"+row.tobytes() for row in delta)
    path.write_bytes(b"\x89PNG\r\n\x1a\n"
        + chunk(b"IHDR",struct.pack(">2I5B",w,h,8,6,0,0,0))
        + chunk(b"IDAT",zlib.compress(rows,8))+chunk(b"IEND",b""))

camera_center = V((0,-.35,1.02))
view(-.90,camera_center,3.03,size,size,.197)
scene.display.render_aa = "32"
scene.render.image_settings.compression = 45
scene.render.fps = 8
scene.frame_start = 1
scene.frame_end = idle_count + glance_count
scene.timeline_markers.new("Breathing",frame=1)
scene.timeline_markers.new("Looks toward the group",frame=idle_count+1)
for sample in range(idle_count+glance_count):
    frame = sample+1
    scene.frame_set(frame)
    seated(*timing(sample))
scene.frame_set(1)
b.context.view_layer.update()
uv = world_to_camera_view(scene,cam,V((.43,-.93,0)))
back = world_to_camera_view(scene,cam,V((0,.77,.92)))
(proof / "ground-projection.json").write_text(json.dumps({"frontFoot":[uv.x,uv.y],"back":[back.x,back.y]}))
if not is_proof:
    b.context.preferences.filepaths.save_version=0
    scene.render.filepath="//WatchmanTitle.png"
    b.ops.wm.save_as_mainfile(filepath=str(source.with_name("TitleRest.blend")),compress=True)

from bpy_extras.image_utils import load_image
atlas = np.zeros((size*4,size*8,4),dtype=np.uint8)
for sample in (0,22) if is_proof else range(idle_count+glance_count):
    scene.frame_set(sample+1)
    target = proof / f"seated-{sample:02}.png"
    scene.render.filepath = str(target)
    b.ops.render.render(write_still=True)
    if not is_proof:
        im = load_image(str(target))
        im.colorspace_settings.name = "Non-Color"
        im.alpha_mode = "CHANNEL_PACKED"
        pixels = np.empty(size*size*4,"f")
        im.pixels.foreach_get(pixels)
        image = (pixels.reshape(size,size,4)[::-1]*255+.5).astype("uint8")
        assert np.any(image[:,:,3] > 0) and np.all(image[[0,-1],:,3] == 0)
        b.data.images.remove(im)
        y,x = divmod(sample,8)
        atlas[y*size:(y+1)*size,x*size:(x+1)*size] = image
if not is_proof:
    png(output / "Watch6.png",atlas)
