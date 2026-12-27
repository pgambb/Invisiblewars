"""Two bad offensive decisions vs two correct ones, with no waiting for charge."""
import csv
from pathlib import Path
from collections import defaultdict
from statistics import mean
root=Path(__file__).resolve().parent
pairs=defaultdict(dict)
with (root.parents[2]/'work/watchman-pass4/opening.csv').open() as f:
    for x in csv.DictReader(f):
        k=(x['profile'],x['scene'] if x['scene']=='Route' else x['foe'],x['cost'],x['level'],x['seed'])
        assert x['policy'] not in pairs[k]
        pairs[k][x['policy']]=x
assert len(pairs)==6912
rows=defaultdict(list)
for (pr,s,c,l,i),v in pairs.items():
    rows[pr,s,c].append((v['OpenMiss'],v['OpenHit']))
output=['# Two missed opening attacks','','[Discovery review](Review.md) · [Specification](../Watchman.md)','',
'Wounded, levels 13–15, Hard. Force the first two attempted Hooks wrong versus correct. Take the first available release, prefer legal Dodge and otherwise Block. Zero disables Second Wind. Early counts releases in the miss branch before a third attack decision is resolved. Both up counts common victories with strictly higher HP and Faith. Deltas use common victories. Route uses Twin Captors.','']
for pr,profile in enumerate(['Low','Regular','Experienced']):
    output.extend(['## '+profile,'','| Enemy | Reserve | Pairs | Early | Both won | Both up | ΔHP | ΔFaith | ΔQuestions | ΔWear | ΔHeal |','|---|---:|---:|---:|---:|---:|---:|---:|---:|---:|---:|'])
    for (p,s,c),v in sorted(rows.items()):
        if int(p)!=pr:continue
        common=[(a,b) for a,b in v if a['win']==b['win']=='1']
        vals=[s,c,len(v),sum(int(a['immediateWind']) for a,b in v),len(common),sum(int(a['hp'])>int(b['hp']) and int(a['faith'])>int(b['faith']) for a,b in common)]
        vals.extend(f'{mean(int(a[k])-int(b[k]) for a,b in common):+.2f}' if common else '—' for k in ['hp','faith','q','wear','heal'])
        output.append('| '+' | '.join(map(str,vals))+' |')
    output.append('')
(root/'Opening.md').write_text('\n'.join(output),encoding='utf8')
