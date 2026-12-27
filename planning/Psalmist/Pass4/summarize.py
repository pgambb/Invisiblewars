"""Paired outcomes and campaign schedules. Read only offline measurements."""
from pathlib import Path
from statistics import median
from itertools import groupby
from collections import namedtuple,defaultdict
import csv,sys
here=Path(__file__).resolve().parent
raw=here.parents[2]/'work/psalmist-pass4/trials.csv'
N=int(sys.argv[1]) if len(sys.argv)>1 else 512
levels=list(range(4,16))
path=[4,6,7,8,9,10]
profiles=['Learning','Regular','Expert','Perfect']
modes=['Baseline','Praise','Reprisal','Both']
tactics=['','Offense','Defense','ThreePlus','NoDirect']
def save(name,rows):
    with (here/(name+'.csv')).open('w',encoding='utf-8-sig',newline='') as f:
        w=csv.DictWriter(f,fieldnames=list(rows[0]))
        w.writeheader()
        w.writerows(rows)
def pct(v,n,scale=100):return round(scale*v/n,4) if n else ''
def avg(g,k):
    return pct(sum(getattr(r,k) for r in g),len(g),1)
def summary(g):
    wins=[r for r in g if r.win]
    q=sorted(r.q for r in wins)
    n=len(q)
    return dict(n=len(g),wins=n,win_pct=pct(n,len(g)),stall=sum(r.stall for r in g),
        median=median(q) if n else '',p90=q[(9*n+9)//10-1] if n else '',
        hp_win=avg(wins,'hp'),faith_win=avg(wins,'faith'),bands=avg(g,'band'),
        emergency=avg(g,'emergency'),praise=avg(g,'praise'),praise_attempts=avg(g,'attempt'),
        losses_from_five=avg(g,'loss'),absorbed=avg(g,'absorb'),reprisals=avg(g,'reprisals'),
        reprisal_damage=avg(g,'extra'),praise_damage=avg(g,'pdamage'))
def comp(a,b):
    assert len(a)==len(b)
    common=[y.q-x.q for x,y in zip(a,b) if x.win and y.win]
    return dict(gain=sum(y.win>x.win for x,y in zip(a,b)),lost=sum(x.win>y.win for x,y in zip(a,b)),
        common=len(common),delta_q_both_won=pct(sum(common),len(common),1),
        faster=sum(d<0 for d in common),slower=sum(d>0 for d in common))
def trials(f):
    reader=csv.reader(f)
    R=namedtuple('R',next(reader)[8:])
    for (level,scene,p),batch in groupby(reader,lambda a:tuple(a[:3])):
        groups=defaultdict(list)
        for row in batch:
            key=(row[3],int(row[4]),row[5],int(row[6]))
            g=groups[key]
            assert len(g)==int(row[7])
            g.append(R(*map(int,row[8:])))
        assert all(len(g)==N for g in groups.values())
        yield int(level),scene,profiles[int(p)],groups
def case(l,scene,p,k,m,start):
    return dict(level=l,scene=scene,profile=p,policy=k,variant=modes[m] if k in ('Judgment','Refuge') else 'Peer',start=start)
def misplay(l,scene,p,k,m,t,a,b,c):
    # forced correct vs deliberate miss at same first eligible decision
    assert all(x.forced==y.forced and (x.forced or x==y) for x,y in zip(a,b))
    yes=[x for x in a if x.forced]
    no=[x for x in b if x.forced]
    return dict(**case(l,scene,p,k,m,'Full'),tactic=tactics[t],n=len(a),reached=len(no),
        normal_win=pct(sum(x.win for x in c),len(c)),policy_win=pct(sum(x.win for x in b),len(b)),
        right_win=pct(sum(x.win for x in yes),len(yes)),wrong_win=pct(sum(x.win for x in no),len(no)),
        right_bands=avg(yes,'band'),wrong_bands=avg(no,'band'),**comp(yes,no))
count=stalls=0
regular=defaultdict(list)
paired=defaultdict(lambda:[[],[],[]])
mis=[];out=[]
with raw.open(encoding='utf-8-sig') as f:
    for l,scene,p,groups in trials(f):
        for (k,m,start,t),g in groups.items():
            count+=len(g)
            stalls+=sum(x.stall for x in g)
            if t<0:continue
            if t:
                a=groups[k,m,start,-t]
                c=groups[k,m,start,0]
                mis.append(misplay(l,scene,p,k,m,t,a,g,c))
                refs=paired[scene,p,k,m,t]
                for buf,v in zip(refs,(a,g,c)):buf.extend(v)
                continue
            if (l<6 or k=='Judgment') and m>=2:assert groups[k,m-2,start,0]==g
            base=groups[k,0,'Full' if start=='Reverse' else start,0]
            out.append(dict(**case(l,scene,p,k,m,start),**summary(g),**comp(base,g)))
            regular[scene,p,k,m,start,l]=g
for (scene,p,k,m,t),(a,b,c) in paired.items():
    mis.append(misplay('All',scene,p,k,m,t,a,b,c))
for scene,p,k,m,start in sorted({key[:-1] for key in regular}):
    for scope,ls in [('All',levels),('Path',path)]:
        sel=[l for l in ls if (scene,p,k,m,start,l) in regular]
        g=[x for l in sel for x in regular[scene,p,k,m,start,l]]
        base=[x for l in sel for x in regular[scene,p,k,0,'Full' if start=='Reverse' else start,l]]
        out.append(dict(**case(scope,scene,p,k,m,start),**summary(g),**comp(base,g)))
campaign=[]
for p in profiles:
    for k in ('Judgment','Refuge'):
        for m in range(4):
            for start in (['Full','Worn','Low'] if p=='Regular' else ['Full']):
                def get(scene,l):return regular[scene,p,k,m,start,l]
                def mean(g):return sum(x.band for x in g)/N
                bosses=sum(mean(get('Host',l)) for l in path)
                route=sum(mean(get('Route',l)) for l in path)
                # Renewal expectation, with reset and independent retries after defeats.
                retry=0
                for scene in ('Host','Route'):
                    for l in path:
                        g=get(scene,l)
                        wins=sum(x.win for x in g)
                        if not wins:retry=None;break
                        retry+=sum(x.band for x in g)*(1 if scene=='Host' else 5)/wins
                    if retry==None:break
                campaign.append(dict(profile=p,policy=k,variant=modes[m],start=start,
                    per_boss=round(bosses/6,4),per_route=round(route/6,4),
                    one_route_per_board=round(bosses+route,4),five_routes_per_board=round(bosses+5*route,4),
                    ten_routes_per_board=round(bosses+10*route,4),five_with_retries=round(retry,4) if retry!=None else ''))
print(count,'starts',stalls,'unresolved')
assert len(regular)==sum(len([x for x in out if x['level']==i]) for i in levels)
save('outcomes',out)
save('misplays',mis)
save('campaign',campaign)
