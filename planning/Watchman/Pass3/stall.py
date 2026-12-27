"""Compare waiting for a heal with and without limits between successful offense actions."""
from tables import *
out.clear()
out.extend(['# Delaying the last hit','','[Protocol](Methods.md) · [Decision document](../Watchman.md)','',
'Wounded levels 13–15. All profiles pooled except where labelled. Each mode waits for the same release opportunity within a pair. Limit 0 means unrestricted. Limits 1 and 2 count defensive phases that actually deposit into the heart since the most recent successful physical attack. The allowance begins full. A landed attack resets it. Canceling does not. These are alternatives for discussion.',''])
agg={}
for limit in range(3):
    records={}
    with (root.parents[2]/f'work/watchman-pass3/check{limit}.csv').open() as f:
        r=csv.reader(f)
        names=next(r)
        indexes=[names.index(i) for i in 'win hp faith q wear heal wind limit'.split()]
        for row in r:
            key=tuple(row[i] for i in [0,1,2,4,9,13])
            assert key not in records
            records[key]=tuple(int(row[i]) for i in indexes)
    assert len(records)==138240
    for (l,s,pr,p,c,i),values in records.items():
        a=agg.setdefault((limit,s,int(pr),p,int(c)),Counter())
        win,hp,faith,q,wear,heal,wind,unfinished=values
        a.update(n=1,win=win,whp=win*hp,wfaith=win*faith,wq=win*q,heal=heal,wind=wind,limit=unfinished)
        if p in ('Farm','FarmDodge','Stall','StallDodge'):
            ref=records[l,s,pr,'WaitDodge' if 'Dodge' in p else 'WaitBlock',c,i]
            if win and ref[0]:
                a.update(both=1,moreHP=int(hp>ref[1]),deltaHP=hp-ref[1],deltaF=faith-ref[2],
                         deltaQ=q-ref[3],deltaWear=wear-ref[4],deltaHeal=heal-ref[5])
def pool(lim,s,p,c,profile=range(3)):
    a=Counter()
    for i in profile:a.update(agg[lim,s,i,p,c])
    return a
for c in [8,6]:
    table(f'One enemy · prolonged versus ordinary fight · {c} Faith','n win wind heal both moreHP deltaHP deltaF deltaQ deltaWear deltaHeal',[(f'{p} / {i}',pool(i,'One',p,c)) for p in ['StallDodge','Stall','FarmDodge','Farm'] for i in range(3)])
    table(f'Ordinary tactics · regular accuracy · {c} Faith','n win wq whp wfaith wind heal',[(f'{s} {p} / {i}',pool(i,s,p,c,[1])) for s in ['One','Four','Boss','Host','Route'] for p in ['Mixed','Dodge'] for i in range(3)])
    table(f'One enemy · experienced · {c} Faith','n win wind heal both moreHP deltaHP deltaF deltaQ deltaWear deltaHeal',[(f'{p} / {i}',pool(i,'One',p,c,[2])) for p in ['StallDodge','FarmDodge'] for i in range(3)])
with (root/'guard.csv').open('w',newline='') as f:
    w=csv.writer(f,lineterminator='\n')
    fields=sorted(set().union(*agg.values()))
    w.writerow(['limitDeposits','scene','profile','policy','cost']+fields)
    for key in sorted(agg):w.writerow(list(key)+[agg[key][k] for k in fields])
print(sum(a['n'] for a in agg.values()),sum(a['limit'] for a in agg.values()))
(root/'Delays.md').write_text('\n'.join(out),encoding='utf8')
