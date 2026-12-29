"""Binding, inversion, ground shock and kick. Uses local evaluated guard rigs."""
import bpy as b,math,sys
from mathutils import Vector as V,Matrix as M
from pathlib import Path
base=Path(__file__).resolve().parent
target=base/'Cast'
target.mkdir(exist_ok=True)
def smooth(x):
 x=min(1,max(0,x));return x*x*(3-2*x)
def change(i,a,b):return smooth((i-a)/(b-a))
roster=['AngelSwing_00','Warrior','BoardBowman','BoardThug','BoardFirebrand','BoardProphet','BoardRopeCutter','BoardHewer','BoardOverseer','BoardPitchBearer','BoardScaffoldWrecker','BoardFalseGuide','BoardRavineAmbusher','BoardCampInfiltrator']
requested=sys.argv[sys.argv.index('--')+1:] if '--' in sys.argv else []
unknown=set(requested)-set(roster)
if unknown:
 raise ValueError(f"Unknown toss reaction rigs: {', '.join(sorted(unknown))}")
for key in requested or roster:
 path=base.parent/'Guard'/(key+'.blend')
 if not path.exists():continue
 b.ops.wm.open_mainfile(filepath=str(path),use_scripts=False)
 scene=b.context.scene;scene.frame_set(1);camera=scene.camera
 root=b.data.objects['Fighter root']
 center=V((0,0,1.15 if key!='AngelSwing_00' else 1.36))
 camera.location=V((4.3,-8.3,2.37))+center
 camera.rotation_euler=(center-camera.location).to_track_quat('-Z','Y').to_euler()
 camera.data.ortho_scale=5.8;scene.render.resolution_x=scene.render.resolution_y=480
 scene.render.resolution_percentage=100;scene.display.render_aa='8'
 scene.render.film_transparent=True;scene.render.image_settings.color_mode='RGBA'
 scene.render.image_settings.compression=15
 art='Angel' if key=='AngelSwing_00' else 'BoardWarrior' if key=='Warrior' else key
 joints=[o for o in scene.objects if o.type=='EMPTY']
 init={o:o.matrix_basis.copy() for o in joints}
 for o in scene.objects:
  if o.animation_data:o.animation_data_clear()
 for i in range(18,78):
  # weight lags the pull, then reverses into the ground
  a=change(i,18,25);yank=change(i,26,38);roll=change(i,36,48);kick=change(i,63,70);settle=change(i,69,77)
  force=a-settle
  turn=-.17*a+1.60*yank-2.91*roll+.18*change(i,48,54)+1.85*kick-.55*settle
  stagger=.23*math.sin(i*.5)*force
  for o,rest in init.items():
   v=o.name
   if o==root:
    o.matrix_basis=M.Translation(center)@M.Rotation(turn,4,V((.49,-.88,0)))@M.Rotation(stagger,4,'Z')@M.Translation(-center)@rest
   else:
    r=0;s=0
    if v=='Head':r=.39*force-stagger-.61*(roll-settle)
    if 'shoulder' in v:
     r=(.82 if v.startswith('Weapon') else .58)*force+stagger
     s=(.92 if v.startswith('Weapon') else -.84)*force
    if v=='Sword elbow':r=-.66*force
    if v in ('Torso','Chest'):r=.22*force-.38*(roll-kick)
    if 'Wing' in v or 'Scarf' in v:s=(1 if v.endswith('1') else -1)*(.71*force+stagger)
    if key=='AngelSwing_00' and 'Hip' in v:r=(.61 if v.endswith('1') else -.36)*force+stagger
    o.matrix_basis=rest@M.Rotation(r,4,'X')@M.Rotation(s,4,'Y')
   o.rotation_mode='QUATERNION'
   for prop in ('location','rotation_quaternion'):o.keyframe_insert(data_path=prop,frame=i)
 scene.frame_start=18;scene.frame_end=77;scene.frame_set(18)
 scene.render.filepath=str(target/(art+'Toss_'))+'##.png'
 b.context.preferences.filepaths.save_version=0
 (base/'Reactions').mkdir(exist_ok=True)
 b.ops.wm.save_as_mainfile(filepath=str(base/'Reactions'/(art+'.blend')))
 b.ops.render.render(animation=True)
