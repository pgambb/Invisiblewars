"""Blender 4.2 -b -P art/blender/inspect_threshold.py -- <capture directory>"""
import bpy,sys
from pathlib import Path
folder=Path(sys.argv[-1]).absolute()
file=folder/'Invisible-Wars-Threshold.mp4'
sc=bpy.context.scene
seq=sc.sequence_editor_create().sequences
clip=seq.new_movie('Threshold',str(file),1,1)
audio=seq.new_sound('Mix',str(file),2,1)
print('VALIDATE',clip.frame_duration,audio.frame_duration,clip.fps,flush=True)
assert clip.frame_duration>=76*24 and abs(clip.frame_duration-audio.frame_duration)<5
sc.render.fps=24
sc.frame_start=1
sc.frame_end=clip.frame_duration
sc.view_settings.view_transform='Standard'
r=sc.render
r.resolution_x=1280
r.resolution_y=720
r.image_settings.file_format='PNG'
r.image_settings.color_mode='RGB'
r.resolution_percentage=100
times=[.6,2.8,4.6,6.6,8.3,9,10.2,12.7,14.6,16.8,20,20.24,20.49,20.76,21.1,30,39.8,40.6,41.5,58.6,76.5,92.6,104,105.5,106.2,107.5,108.3,109.4,110.1,111.6]
for t in times:
 sc.frame_set(round(t*24)+1)
 r.filepath=str(folder/f'decode-{t}.png')
 bpy.ops.render.render(write_still=True)

import numpy as np
def montage(group,label,selection,cols):
    tile=[]
    for t in group:
        im=bpy.data.images.load(str(folder/f'decode-{t}.png'))
        data=np.empty(1280*720*4,dtype=np.float32)
        im.pixels.foreach_get(data)
        tile.append(selection(data.reshape(720,1280,4)[::-1]))
        bpy.data.images.remove(im)
    strip=np.vstack([np.hstack(tile[j:j+cols]) for j in range(0,len(tile),cols)])
    im=bpy.data.images.new(label,strip.shape[1],strip.shape[0],float_buffer=True)
    im.pixels.foreach_set(strip[::-1].copy().reshape(-1))
    im.save_render(filepath=str(folder/(label+'.png')))
montage(times[:12],'opening',lambda a:a[::3,::3],3)
montage([20,20.24,20.49,20.76,21.1,104,105.5,106.2,107.5,108.3,109.4,110.1],'movement',lambda a:a[480:670,315:965],2)
montage(times[12:],'portals',lambda a:a[185:435,495:785],6)
