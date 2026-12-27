"""Compare shout variants and verify the overlapping seeds of two study runs."""
from tables import root,rows
import collections,csv,statistics,itertools,math
source=root.parents[2]/'work/watchman-pass1/solo.csv'
ref={(r['level'],r['scene'],r['profile'],r['policy']):r for r in rows if r['tier']==3 and r['hero']=='Watchman' and r['start']=='Fresh'}
pooled=collections.defaultdict(dict)
matched=0
with source.open() as f:
    labels=f.readline().strip().split(',')
    for key,lines in itertools.groupby(f,lambda s:s.split(',',5)[:5]):
        l,s,i,_,p=key
        level=int(l)
        a=[list(map(int,x.split(',',7)[7].split(','))) for x in lines]
        assert len(a)==512 and all(row[0]==j for j,row in enumerate(a))
        c=dict(zip(labels[7:],zip(*a)))
        if p in ('Mixed','Shout'):
            r=ref[level,s,int(i),p]
            for k,v in c.items():
                if k!='seed':assert sum(v[:r['n']])==r[k],(key,k)
            matched+=r['n']
        for j in range(512):
            key=(s,int(i),'3-5' if level<6 else '6-9' if level<10 else '10-15')
            pooled[key].setdefault(p,{})[(level,j)]=tuple(c[x][j] for x in 'win q hp faith Shout frightened shoutSaved limit'.split())
out=[]
for (s,i,b),policies in sorted(pooled.items()):
    base=policies['Mixed']
    for p in ['Mixed','Shout','Voice','VoicePlus']:
        d=policies[p]
        assert d.keys()==base.keys()
        g=[k for k in d if d[k][0]]
        q=sorted(d[k][1] for k in g)
        def avg(n,keys):return round(sum(d[k][n] for k in keys)/len(keys),3) if keys else ''
        out.append([s,i,b,p,len(d),len(g),sum(v[7] for v in d.values()),round(100*len(g)/len(d),2),
            avg(1,g),statistics.median(q) if q else '',q[math.ceil(.9*len(q))-1] if q else '',avg(2,g),avg(3,g),
            avg(4,d),avg(5,d),avg(6,d),sum(d[k][0]>base[k][0] for k in d),sum(d[k][0]<base[k][0] for k in d)])
assert len(out)==108
with (root/'solo.csv').open('w',newline='') as f:
    w=csv.writer(f)
    w.writerow('scene profile levels policy starts wins unfinished winPercent meanQ medianQ p90Q hp faith casts frightened saved changedToWin changedToLoss'.split())
    w.writerows(out)
print('Reproduced',matched,'overlapping starts in aggregate. Solo starts',sum(r[4] for r in out))
for r in out:
    if r[0]=='Host' and (r[1]==1 or r[2]=='6-9'):print(*r)
