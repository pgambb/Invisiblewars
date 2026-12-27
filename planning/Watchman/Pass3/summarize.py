"""Condense grouped trials. Sort groups so thread scheduling never affects the report."""
from pathlib import Path
from collections import Counter,defaultdict
from itertools import groupby
import csv,sys
root=Path(__file__).resolve().parent
n=int(sys.argv[1])
cells={}
probes={}
pairs=defaultdict(Counter)
with (root.parents[2]/'work/watchman-pass3/trials.csv').open() as f:
    r=csv.reader(f)
    names=next(r)
    d=names.index('seed')
    assert len(names)==len(set(names))
    labels=names[:d]
    wanted='win limit q hp faith wear harm clean def goodDef startF spend earn defF extra drain refund links fromDef fromCall lost usedU successU savedU returnU standHits standDamage interrupt stuns wind off canSpirit fullSpirit altar carrySaved passiveSaved firstPillarClear pillarHit pillarKills starts fees frozen cancel rest best ready filled heal wasted releaseQ events prevented standForce unshakeForce fullHit fullChain overflow upgrade fiveAwards sixAwards eligibleNeg fromNeg charged discharged releases unused Hook Stand Call Warning Live Valor Unshake Pillars Spirit Block Dodge'.split()
    ids=[names.index(i) for i in wanted]
    indexes={k:names.index(k) for k in names}
    for key,batch in groupby(r,lambda a: tuple(a[:d])):
        assert key not in cells
        rows=list(batch)
        assert len(rows)==n and all(int(row[d])==i and len(row)==len(names) for i,row in enumerate(rows))
        columns=list(zip(*rows))
        stats={k:sum(map(int,columns[i])) for k,i in zip(wanted,ids)}
        victories=[row for row in rows if row[indexes['win']]=='1']
        stats.update(n=n)
        for k in ['q','hp','faith','wear','harm']:
            stats['w'+k]=sum(int(a[indexes[k]]) for a in victories)
        stats['hist']=' '.join(f'{a}:{b}' for a,b in sorted(Counter(int(row[indexes['q']]) for row in victories).items()))
        cells[key]=stats
        l,sc,pr,start,mode,tier,hero,bb,sf,cost,cap,rate,up=key
        if mode in ('DefRight','DefMiss','AtkRight','AtkMiss','Farm','FarmDodge','Stall','StallDodge','Basic','WaitDodge') and start=='Wounded' and cost=='8' and cap=='25' and rate=='50':
            probes[l,sc,pr,mode]=[tuple(int(row[indexes[k]]) for k in 'probe probeRound probeHP afterHP probeHeart win hp faith q wear heal'.split()) for row in rows]
        if mode in ('Stand','LiveStand') and up in ('4','5') and int(l)>=6 and sf=='100' and start=='Fresh' and cost=='0':
            probes[l,sc,pr,mode+up]=[tuple(row[indexes[k]] for k in 'hp faith win q standDamage'.split()) for row in rows]
for (l,sc,pr,mode),rows in probes.items():
    if mode in ('Stand4','LiveStand4'):
        assert rows==probes[l,sc,pr,mode[:-1]+'5'],(l,sc,pr,mode)
    if mode not in ('DefMiss','AtkMiss','Farm','FarmDodge','Stall','StallDodge'):continue
    right=mode[:-4]+'Right' if 'Miss' in mode else 'WaitDodge' if 'Dodge' in mode else 'Basic'
    c=pairs[l,sc,pr,mode]
    for x,y in zip(rows,probes[l,sc,pr,right]):
        if 'Miss' in mode:
            assert x[:3]==y[:3]
            if not x[0]:continue
        c['n']+=1
        c['instantHP']+=int(x[3]>y[3]);c['instantCharge']+=int(x[4]>y[4])
        c['rescued']+=int(x[5]>y[5]);c['lost']+=int(x[5]<y[5])
        if x[5] and y[5]:
            c['both']+=1
            c['moreHP']+=int(x[6]>y[6])
            c['better']+=int(x[6]>y[6] and x[7]>=y[7] and x[8]<=y[8] and x[9]<=y[9])
            for i,k in enumerate(('deltaHP','deltaF','deltaQ','deltaWear','deltaHeal'),6):c[k]+=x[i]-y[i]
def write(name,head,data,fields):
    with (root/name).open('w',newline='') as f:
        w=csv.writer(f,lineterminator='\n')
        w.writerow(head+list(fields))
        for key in sorted(data):w.writerow(list(key)+[data[key][k] for k in fields])
write('cells.csv',labels,cells,stats)
write('paired.csv',['level','scene','profile','policy'],pairs,'n instantHP instantCharge rescued lost both moreHP better deltaHP deltaF deltaQ deltaWear deltaHeal'.split())
print(len(cells),len(cells)*n,sum(x['limit'] for x in cells.values()),len(pairs))
