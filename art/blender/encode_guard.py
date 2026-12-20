"""Create a 10-second H.264 MP4 from the Construct capture. Run in Blender 4.2."""
import bpy as b
from pathlib import Path
base=Path(__file__).resolve().parent
folder=base.parents[1]/'work/balance-v2/visual-review/guard'
images=[folder/f'frame{i:03}-1280.png' for i in range(300)]
assert all(f.is_file() for f in images)
scene=b.context.scene
scene.frame_start=1
scene.frame_end=len(images)
sequence=scene.sequence_editor_create().sequences.new_image('Construct guard',str(images[0]),1,1)
for image in images[1:]:sequence.elements.append(image.name)
sequence.frame_final_duration=len(images)
scene.view_settings.view_transform='Standard'
r=scene.render
r.resolution_x=1280
r.resolution_y=720
r.resolution_percentage=100
r.fps=30
r.image_settings.file_format='FFMPEG'
r.ffmpeg.format='MPEG4'
r.ffmpeg.codec='H264'
r.ffmpeg.constant_rate_factor='HIGH'
r.filepath=str(base/'Guard'/'Construct-Guard.mp4')
b.ops.render.render(animation=True)
clip=b.data.movieclips.load(r.filepath)
assert clip.frame_duration==300 and tuple(clip.size)==(1280,720) and clip.fps==30
print("PASS 300 frames at 30fps 1280x720")