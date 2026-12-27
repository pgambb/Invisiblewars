from pathlib import Path
import os
os.chdir(Path(__file__).parent)
s=Path('drubles.py').read_text(encoding='utf-8-sig').split("run('Portrait',0)")[0]
s=s.replace("for i in range(47):","for i in range(119):").replace("stage(798,405)","stage(reach,405)").replace("stage(789,403)","stage(reach-9,403)").replace("stage(549,302)","stage(549+(reach-798)*.52,302)")
exec(s)
view(.837756,R*7.25+Z*2.011,22,1760,720)
b.context.preferences.filepaths.save_version=0
scene.display.render_aa='8'
scene.render.image_settings.compression=12
Path('Long').mkdir(exist_ok=True)
scene.render.filepath=str(Path('Long').absolute())+os.sep
frame=1;frames={}
for reach in [990,1190,1390,1590]:
 for name,last in [('Strike',36),('Call',78)]:
  key=name+str(reach)+'_'
  scene.timeline_markers.new(key,frame=frame)
  for i in range(last):
   frames[key+f'{i:02}']=run(name,i/30);frame+=1
scene.frame_start=1;scene.frame_end=frame-1;scene.frame_set(1)
b.ops.wm.save_as_mainfile(filepath=str(Path('Reach.blend').absolute()))
Path('reach-poses.json').write_text(json.dumps(frames))
b.ops.render.render(animation=True)
for i,k in enumerate(frames):Path('Long/%04d.png'%(i+1)).replace('Long/'+k+'.png')
