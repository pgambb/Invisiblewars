"""Encode the Unity wildlife review using Blender's bundled H.264 encoder."""
import bpy as b
from pathlib import Path
root=Path(__file__).resolve().parents[2]
folder=root/'work/eden-wildlife-review'
images=[folder/f'{i:04}.png' for i in range(120)]
assert all(p.is_file() for p in images)
b.ops.wm.read_factory_settings(use_empty=True)
s=b.context.scene;s.frame_start=1;s.frame_end=120
strip=s.sequence_editor_create().sequences.new_image('Eden habitat wildlife',str(images[0]),1,1)
for p in images[1:]:strip.elements.append(p.name)
strip.frame_final_duration=120
s.view_settings.view_transform='Standard';r=s.render;r.resolution_x=1280;r.resolution_y=720;r.resolution_percentage=100;r.fps=10
r.image_settings.file_format='FFMPEG';r.ffmpeg.format='MPEG4';r.ffmpeg.codec='H264';r.ffmpeg.constant_rate_factor='HIGH';r.filepath=str(folder/'EdenWildlife.mp4')
b.ops.render.render(animation=True)
clip=b.data.movieclips.load(r.filepath)
assert clip.frame_duration==120 and tuple(clip.size)==(1280,720)
print('PASS: 12-second silent Unity wildlife review, 1280x720, 10 fps')
