"""Targeted defense test with and without Praise on exactly the same initial seeds."""
from pathlib import Path
from itertools import groupby
from collections import defaultdict,namedtuple
import csv
here=Path(__file__).resolve().parent
raw=here.parents[2]/'work/psalmist-pass4/probe.csv'
def mean(xs):return round(sum(xs)/len(xs),5) if xs else ''
bins=defaultdict(list)
total=0
with raw.open(encoding='utf8') as f:
    rows=csv.reader(f)
    R=namedtuple('R',next(rows)[8:])
    for (level,scene,p),group in groupby(rows,lambda r:tuple(r[:3])):
        cells=defaultdict(list)
        for r in group:
            k=(int(r[4]),int(r[6]))
            assert len(cells[k])==int(r[7])
            y=R(*map(int,r[8:]))
            assert y.stall==0
            cells[k].append(y)
            total+=1
        assert all(len(c)==1024 for c in cells.values()) and len(cells)==12
        for t in (5,6):
            for m in (0,1,3):
                right=cells[m,-t]
                wrong=cells[m,t]
                assert all(a.forced==b.forced and (a.forced or a==b) for a,b in zip(right,wrong))
                if m==0:
                    # Compare only the same decision seeds observed with Praise enabled.
                    mask=cells[1,-t]
                    assert all(not y.forced or x.forced for x,y in zip(right,mask))
                    right=[x for x,y in zip(right,mask) if y.forced]
                    wrong=[x for x,y in zip(wrong,mask) if y.forced]
                for tag in [level,'All']:
                    bins[tag,scene,p,t,m].extend((a,b) for a,b in zip(right,wrong) if a.forced)
out=[]
for (l,scene,p,t,m),pairs in sorted(bins.items()):
    q=[b.q-a.q for a,b in pairs if a.win and b.win]
    out.append(dict(level=l,scene=scene,profile='Regular' if p=='1' else 'Perfect',
        gate='Finish' if t==5 else 'Shield',variant={0:'Baseline',1:'Praise',3:'Both'}[m],
        starts=12288 if l=='All' else 1024,reached=len(pairs),right_wins=sum(a.win for a,b in pairs),
        wrong_wins=sum(b.win for a,b in pairs),gained=sum(a.win<b.win for a,b in pairs),
        lost=sum(a.win>b.win for a,b in pairs),extra_q=mean(q),faster=sum(x<0 for x in q),
        slower=sum(x>0 for x in q),hp_change=mean([b.hp-a.hp for a,b in pairs if a.win and b.win]),
        faith_change=mean([b.faith-a.faith for a,b in pairs if a.win and b.win]),
        praise_after_miss=sum(b.praise for a,b in pairs)))
print(total,'starts, no stalls')
with (here/'defense.csv').open('w',encoding='utf-8-sig',newline='') as f:
    w=csv.DictWriter(f,fieldnames=list(out[0]))
    w.writeheader()
    w.writerows(out)
