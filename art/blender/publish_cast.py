from pathlib import Path
import shutil,json
from collections import Counter
staging=Path('work/Cast')
root=Path('Invisible Wars/Assets')
art=root/'Content/Resources/PrototypeArt'
story=art.parent/'Story'
targets={}
for group in 'foes workers egypt runners travel heroes legacy civilians portraits strikes'.split():
 for p in (staging/group).iterdir():
  if p.name in ('OverheadHill.png','WildGateStones.png','MinisterRay.png','MinisterRadiance.png'):continue
  dest=art/p.name if (art/p.name).is_file() else story/p.name
  if not dest.is_file():
   print('excluded unreferenced',p.name);continue
  if p.suffix=='.json':
   d=json.loads(p.read_text())
   if 'attacks' in d:
    old=json.loads(dest.read_text(encoding='utf-8-sig'))
    assert set(x['clip'] for x in old['attacks'])<=set(x['clip'] for x in d['attacks']),dest
  targets[dest]=p
zones=root/'Resources/FaithZones'
zones.mkdir(exist_ok=True)
for p in (staging/'zones').glob('*.png'):
 if p.name.startswith(('LinenWrap','HideBracer','OakStaff','BandedStaff','FieldWhip','CopperWhip','LeatherBible','GiltBible')) and 'Walk' not in p.name:targets[zones/p.name]=p
for dest,p in targets.items():
 if not dest.exists() or p.read_bytes()!=dest.read_bytes():shutil.copyfile(p,dest)
print(Counter(str(f.parent) for f in targets))