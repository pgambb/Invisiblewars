"""Shared articulated stunned idles; fixed cameras/equipment, planted source feet."""
import bpy as b,math as m,sys,json
from pathlib import Path
from mathutils import Vector as V
base=Path(__file__).resolve().parent;sys.path.insert(0,str(base))
from planted_guard import key,hinge
assets=base.parents[1]/'Invisible Wars/Assets';out=base/'Stunned';out.mkdir(exist_ok=True)
tex=assets/'Content/Resources/PrototypeArt/Stunned';tex.mkdir(exist_ok=True)
b.context.preferences.filepaths.save_version=0
def solve(a,c,pole,u=.48,v=.39):
 d=c-a;n=d.normalized();length=max(.1001,min(u+v-.0001,d.length));k=(u*u-v*v+length*length)/(2*length)
 return a+n*k+(pole-n*pole.dot(n)).normalized()*m.sqrt(max(0,u*u-k*k))
report=[]
for source in sorted((base/'Guard').glob('*.blend')):
 if '--missing' in sys.argv and source.stem not in ['Warrior','ProdigalBrawler','Elias']:continue
 b.ops.wm.open_mainfile(filepath=str(source),use_scripts=False);s=b.context.scene;s.frame_set(1);d=s.objects
 head=d.get('Head');chest=d.get('Torso') or d.get('Chest');pelvis=d.get('Pelvis')
 if not head or not chest:continue
 rest={o:o.matrix_basis.copy() for o in d}
 for o in d:o.animation_data_clear()
 for i in range(9):
  s.frame_set(i+1);phase=i/8*m.tau
  for o,mat in rest.items():o.matrix_basis=mat
  chest.rotation_euler.y+=.18;chest.rotation_euler.z+=.055*m.sin(phase)+.012*m.sin(phase*2)
  head.rotation_euler.y+=.18;head.rotation_euler.z+=.15*m.sin(phase+.3)
  for name in ['Guard shoulder','Weapon shoulder']:
   if d.get(name):d[name].rotation_euler=(0,.12+.025*m.sin(phase),.03)
  if pelvis and d.get('Planted boot') and d.get('Knee') and d.get('Hip'):
   pelvis.location.z-=.085
   for n,suffix in enumerate(['','.001']):
    hip=d.get('Hip'+suffix);knee=d.get('Knee'+suffix);boot=d.get('Planted boot'+suffix)
    if not hip or not knee or not boot:continue
    a=pelvis.location+hip.location;ankle=boot.location+V((0,0,.14));mid=solve(a,ankle,V((0,-1,0)))
    hip.rotation_euler=V((0,0,-1)).rotation_difference((mid-a).normalized()).to_euler();knee.location=mid;knee.rotation_euler=hinge(mid,ankle,knee)
  for o in d:
   if o.type=='EMPTY':key(o)
 s.frame_start=1;s.frame_end=9;s.render.fps=8;s.render.resolution_percentage=100
 prefix={'Warrior':'BoardWarrior','ProdigalBrawler':'LinenWrap'}.get(source.stem,source.stem)
 b.ops.wm.save_as_mainfile(filepath=str(out/(prefix+'.blend')))
 for mask in [False,True]:
  s.display.shading.color_type='OBJECT' if mask else 'MATERIAL';s.display.shading.light='FLAT' if mask else 'STUDIO';s.display.shading.show_cavity=not mask;s.display.shading.show_shadows=not mask
  if mask:
   for o in d:
    if o.type=='MESH':o.color=(1,0,0,1) if o.name.startswith(('Braided leather','Whip grip','Belt clasp','Knuckle','Closed fist','Cut stone','Gem','Rune')) else (0,0,0,1)
  s.render.resolution_x=s.render.resolution_y=192 if mask else 384
  for i in range(8):
   s.frame_set(i+1);s.render.filepath=str((assets/'Resources/FaithZones' if mask else tex)/f'{prefix}Stunned_{i:02}.png');b.ops.render.render(write_still=True)
 report.append(prefix);print('STUN',prefix,flush=True)
(out/'manifest.json').write_text(json.dumps(report,indent=2))
