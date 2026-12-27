"""Summarize paired trials, with the win as the denominator for pacing and resources."""
from pathlib import Path
from collections import namedtuple,defaultdict
from statistics import median
import csv,sys
here=Path(__file__).resolve().parent
source=here.parents[2]/'work/psalmist-pass3/trials.csv'
N=int(sys.argv[1]) if len(sys.argv)>1 else 512
classes='FutureWarrior BibleScholar Archaeologist Minister ProdigalSon'.split()
profiles=['Learning','Regular','Expert']
def board(l):
    return ('- Genesis Genesis Genesis Noah Abraham Abraham Jacob Joseph Moses '+'Wilderness '*6).split()[l]
def export(name,data):
    with (here/(name+'.csv')).open('w',encoding='utf-8-sig',newline='') as f:
        w=csv.DictWriter(f,fieldnames=list(data[0]))
        w.writeheader()
        w.writerows(data)
keep='win stalled questions hp faith heal band rest initial maxhp startArmor endArmor cross lethal damage barrier bonus active attacks'.split()
Row=namedtuple('Row',keep)
groups=defaultdict(list)
with source.open(encoding='utf-8-sig') as f:
    reader=csv.reader(f)
    header=next(reader)
    positions=[header.index(k) for k in keep]
    for fields in reader:
        l,scene,p,k,first,i=fields[:6]
        g=groups[int(l),scene,int(p),k]
        assert int(i)==len(g)
        g.append(Row(*(int(fields[j]) for j in positions)))
assert all(len(g)==N for g in groups.values())
print('battles',sum(map(len,groups.values())),'stalls',sum(r.stalled for g in groups.values() for r in g))
def ratio(num,den,m=1):
    return round(m*num/den,3) if den else ''
def summary(g):
    win=[r for r in g if r.win]
    n=len(win)
    q=sorted(r.questions for r in win)
    d=dict(battles=len(g),wins=n,win_pct=ratio(n,len(g),100),stalls=sum(r.stalled for r in g),
           q50=median(q) if q else '',q90=q[(9*n+9)//10-1] if q else '')
    for name in ['hp','faith','endArmor','heal','attacks']:
        d['win_'+name]=ratio(sum(getattr(r,name) for r in win),n)
    d['win_hp_pct']=ratio(sum(r.hp/r.maxhp for r in win),n,100)
    return d
def meta(l,s,p):
    return dict(board=board(l) if l else 'Pooled',level=l or 'all',scene=s,profile=profiles[p])
def stone(g,on):
    assert len(g)==len(on)
    n=len(g)
    for a,b in zip(g,on):
        assert a.cross==b.cross and a.lethal==b.lethal and a.active==b.active
        assert b.band<=b.cross and a.cross+a.lethal<=1
        if not b.band:assert a==b
    return dict(battles=n,cross=sum(r.cross for r in g),cross_pct=ratio(sum(r.cross for r in g),n,100),
        lethal_skip=sum(r.lethal for r in g),song_up=sum(r.active for r in g),
        procs=sum(r.band for r in on),proc_pct=ratio(sum(r.band for r in on),n,100),
        dmg_per_fight=ratio(sum(r.damage for r in on),n),absorbed_per_fight=ratio(sum(r.barrier for r in on),n),
        bonus_per_fight=ratio(sum(r.bonus for r in on),n),base_win=summary(g)['win_pct'],alt_win=summary(on)['win_pct'],
        saved_wins=sum(b.win>a.win for a,b in zip(g,on)),lost_wins=sum(b.win<a.win for a,b in zip(g,on)))
pace=[];stones=[];healing=[]
for scene in ['Route','Host']:
    for p in range(3):
        for level in list(range(1,16))+[0]:
            if scene=='Host' and level in [1,2]:continue
            def gather(k):
                return [x for l in ([level] if level else range(4,16)) for x in groups[l,scene,p,k]]
            keys=classes+['Judgment','Refuge','Switch']
            for k in keys+(['OpeningRefuge','OpeningJudgment'] if level==1 else []):
                g=gather(k)
                if level and k in keys:
                    assert (g[0].initial,g[0].startArmor)==(gather('Refuge')[0].initial,gather('Refuge')[0].startArmor)
                assert not any(a.band for a in g)
                pace.append(dict(**meta(level,scene,p),policy=k,faith0=g[0].initial if level else 'varies',
                        hp0=g[0].maxhp if level else 'varies',armor0=g[0].startArmor if level else 'varies',**summary(g)))
            if level==0 or level>=4:
                for worn in ['','Worn']:
                    for k in ['Judgment','Refuge','Switch']:
                        stones.append(dict(**meta(level,scene,p),start=worn or 'Full',policy=k,
                                     **stone(gather(worn+k),gather(worn+'Stone'+k))))
            if level==1:continue
            for v in range(1,5):
                a,b=[gather(f'P{alt}T{v}') for alt in [2,3]]
                if v<3:assert a==b
                for variant,g in zip(['Baseline','Plus'],[a,b]):
                    healing.append(dict(**meta(level,scene,p),tier=v,variant=variant,**summary(g),
                        casts_per_start=ratio(sum(r.rest for r in g),len(g)),heal_per_start=ratio(sum(r.heal for r in g),len(g)),
                        flips_won=sum(y.win>x.win for x,y in zip(a,b)),flips_lost=sum(y.win<x.win for x,y in zip(a,b))))
export('pacing',pace);export('threshold',stones);export('restoration',healing)
