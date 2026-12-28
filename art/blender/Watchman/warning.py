"""Export the 2.4 s Warning sequence on the established Drubles rig.

Run Blender in background mode with --python warning.py -- render package.
Omit package to review the renders before updating the runtime files.
"""
from pathlib import Path
import json
import shutil
import sys

rig = Path(__file__).with_name("drubles.py").read_text(encoding="utf-8-sig")
rig = rig.replace("arms=[];legs=[]", "arms=[];legs=[]; open_digits=[]")
rig = rig.replace(
    " t,l,o=[node(side",
    """ if s == 1:
  # Keep the wrist topology and add articulated phalanges to the opening glove.
  for part_obj in list(g.children)[1:]:
   part_obj.hide_render = True
  for i in range(4):
   x=(i-1.5)*.065
   digit=node('Proximal digit '+str(i),g,(x,-.05,.12))
   segment=.087-.011*abs(i-1.4)
   box(digit,leather,(0,0,segment*.49),(.028,.035,segment*.57),.31)
   distal=node('Distal digit '+str(i),digit,(0,0,segment))
   box(distal,glove,(0,0,segment*.38),(.024,.03,segment*.48),.35)
   open_digits.append((digit,distal))
  thumb=node('Thumb',g,(-.13,-.01,.021))
  box(thumb,lt,(0,0,.063),(.044,.039,.077),.42)
 t,l,o=[node(side""",
)
rig = rig.replace(" leanQ=Euler", """ warning=c=='Warning'
 ready=seq(t,(0,0),(.33,1),(1.85,1),(2.39,0)) if warning else 0
 raise_hand=seq(t,(0,0),(.30,.0),(.46,.42),(.65,1),(1.54,.93),(1.94,.83),(2.38,0)) if warning else 0
 step=seq(t,(.25,0),(.48,1),(2.04,1),(2.37,0)) if warning else 0
 pelvis+=R*(.24*step)+Z*(.10*ready-.06*pulse(t,.29,.45,.58)) if warning else zero
 lean+=-.08*ready+.17*raise_hand
 yaw+=.38*raise_hand-.1*ready
 leanQ=Euler""")
rig = rig.replace("  pose(legs[j][-1],foot", """  if warning and j:
   foot+=R*(.55*step)+Z*(.13*pulse(t,.25,.36,.48)+.12*pulse(t,2.04,2.19,2.37))
  pose(legs[j][-1],foot""")
rig = rig.replace("  mid=ik(arms", """  if warning and j:
   aim=start+R*(.78+.056*raise_hand)+Z*.31-D*.07
   tip=lerp(tip,aim,raise_hand)
  mid=ik(arms""")
rig = rig.replace("  wrists.append(tip)", """  if warning and j:
   wrist=Q(Z,-.78*raise_hand) @ Euler((-.22+.36*raise_hand,.08-.15*raise_hand,yaw*.59)).to_quaternion()
   pose(arms[j][2],tip,wrist)
   opening=seq(t,(.31,0),(.59,1),(1.84,.93),(2.34,0))
   for i,(digit,distal) in enumerate(open_digits):
    pose(digit, V(((i-1.5)*.065,-.05,.12)),(-1.38*(1-opening),(.095*(i-1.5))*opening,0))
    pose(distal,distal.location,(-1.28*(1-opening),0,0))
   pose(thumb,thumb.location,(-.55*(1-opening),-.62-.20*opening,0))
  wrists.append(tip)""")
rig = rig.replace("return dict(hook=screen(end)", "return dict(body=screen(stage(300,520)+R*(.27*step)),hook=screen(end)")
begin = rig.index("for name,duration in [")
end = rig.index(" scene.timeline_markers.new", begin)
rig = rig[:begin] + "for name,duration in [('Warning',72)]:\n" + rig[end:]
rig = rig.replace("Drubles.blend","Warning.blend").replace("poses.json","warning-poses.json")
rig = rig.replace("Render/", "WarningFrames/")
rig = rig.replace("if 'render' in args:", "if 'render' in args:\n Path('WarningFrames').mkdir(exist_ok=True)")
exec(compile(rig, "watchman_warning_rig", "exec"))

options = sys.argv[sys.argv.index('--') + 1:]
if 'package' in options:
    frames_dir = Path('WarningFrames')
    destination = Path(__file__).resolve().parents[2] / 'Watchman'
    frames = [frames_dir / f'Warning{i:02}.png' for i in range(72)]
    if not all(path.is_file() for path in frames):
        raise SystemExit('Complete all 72 Warning renders before packaging')
    poses = json.loads(Path('warning-poses.json').read_text(encoding='utf-8'))
    marks = []
    for path in frames:
        pose = poses[path.stem]
        x, y = pose['hook']
        fx, fy = pose['fist']
        bx, by = pose['body']
        marks.append(dict(id=path.stem, x=x, y=y, fx=fx, fy=fy, bx=bx, by=by))
        shutil.copyfile(path, destination / 'Drubles' / path.name)
    (destination / 'warning-motion.json').write_text(
        json.dumps(dict(frames=marks), separators=(',', ':')) + '\n', encoding='utf-8')
