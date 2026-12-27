"""Watchman walk cycle. Bake planted contact, toe-off and swing for both boots."""
from pathlib import Path
import os
os.chdir(Path(__file__).parent)
s=Path("drubles.py").read_text(encoding="utf-8-sig").split("run('Portrait',0)")[0]
def sub(a,v):
 global s
 assert a in s
 s=s.replace(a,v,1)
sub(" leanQ=Euler", """ gait=2*pi*t
 lean=.12+.026*sin(2*gait)
 yaw=.19*cos(gait)-.025
 pelvis=V((.075*sin(gait),0,1.175-.054*cos(2*gait)-.018*sin(2*gait)))
 leanQ=Euler""")
sub("pose(hip,pelvis,(0,.03*breathe,yaw*.64))","pose(hip,pelvis,(0,-.045*sin(gait),-yaw*.59))")
sub("  pose(legs[j][-1],foot,(-.57*kick if j else 0,0,.21*s))", """  u=(t+.5*j)%1
  # Uniform stance speed balances root transport. Swing passes the other planted foot.
  f=max(0,(u-.5)*2)
  stride=.65-2.60*u if u<.5 else -.65+1.30*(f-sin(2*pi*f)/(2*pi))
  angle=seq(u,(0,-.15),(.083,0),(.36,0),(.5,.30),(.62,.54),(.79,.12),(.91,-.19),(1,-.15))
  foot=V((s*.187,-stride,.209+.275*sin(pi*f)**2+.13*abs(angle)))
  pose(legs[j][-1],foot,(angle,0,.072*s))""")
sub("  mid=ik(arms", """  tip=pelvis+V((s*.529,-.275-.46*s*cos(gait),.105+.086*cos(gait)**2+.08*s*cos(gait)))
  mid=ik(arms""")
sub(" end=resting;cast=0"," resting=grip+V((-.064,.264*cos(gait-.62),-.605+.057*sin(2*gait)))\\n end=resting;cast=0".replace("\\n","\n"))
sub("R*.056","R*.036+D*.041*sin(gait)")
exec(s)
view(.837756,Z*1.36,4.5,360,360)
scene.render.image_settings.compression=12
scene.render.fps=24;scene.frame_start=1;scene.frame_end=16
b.context.preferences.filepaths.save_version=0
Path('Gait').mkdir(exist_ok=True)
scene.render.filepath=str(Path('Gait').absolute())+os.sep
for frame in range(1,18):
 run('Walk',(frame-1)/16)
 if frame in (1,5,9,13):scene.timeline_markers.new(['Heel L','Passing L','Heel R','Passing R'][frame//4],frame=frame)
scene.frame_set(1)
b.ops.wm.save_as_mainfile(filepath=str(Path('Stride.blend').absolute()))
b.ops.render.render(animation=True)
for i in range(16):Path('Gait/%04d.png'%(i+1)).replace('Gait/Walk%02d.png'%i)
