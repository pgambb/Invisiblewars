"""Check per-start accounting and assemble deterministic cell statistics and paired probes."""
from pathlib import Path
import sys,csv,itertools,collections
here=Path(__file__).resolve().parent
raw=here.parents[2]/'work/watchman-pass1/reviewed.csv'
N=int(sys.argv[1])
results={}
pairs={}
seen=set()
def hist(a):return ' '.join(f'{x}:{n}' for x,n in sorted(collections.Counter(a).items()))
with raw.open() as file:
    labels=file.readline().strip().split(',')
    key=labels[:7]
    names=labels[8:]
    idx={k:i for i,k in enumerate(names)}
    for k,lines in itertools.groupby(file,lambda line:tuple(line.split(',',7)[:7])):
        level,scene,profile,start,mode,tier,hero=k
        assert k not in results
        a=[list(map(int,x.split(',',7)[7].split(','))) for x in lines]
        assert len(a)==N and all(len(row)==len(names)+1 and row[0]==i for i,row in enumerate(a)),k
        cols=dict(zip(names,list(zip(*a))[1:]))
        if hero=='Watchman':
            assert max(cols['peakLinks'])<=(6 if int(level)>=12 else 5)
            assert max(cols['direct'])>=0 and min(cols['drain'])>=0
            assert max(cols['peak'])<=4 and max(cols['Spirit'])<=1 and max(cols['wind'])<=1
            assert sum(cols['Unshake'])==sum(cols['usedU'])
            assert sum(cols['links'])==sum(sum(cols[c]) for c in ['fromDef','fromCall','fromWind','fromCarry'])
            if start=='Fresh':assert min(cols['startF'])==max(cols['startF'])==int(level)+4
        wins=[i for i,v in enumerate(cols['win']) if v]
        if scene=='Siege':assert all(cols['altar'][i]>0 for i in wins)
        record=[sum(cols[n]) for n in names]
        record.extend(sum(cols[n][i] for i in wins) for n in ['q','hp','faith','clean','firstDown','wear'])
        record+= [sum(x>0 for x in cols[n]) for n in ['usedU','wallSaved','stackPhase','interrupt','standDamage']]
        record.extend([sum(x==12 for x in cols['altar']),sum(x==0 for x in cols['altar']),hist(cols['q'][i] for i in wins)])
        results[k]=record
        if mode.startswith('Probe'):
            tag=(level,scene,profile,mode.replace('Right','').replace('Miss',''))
            pairs.setdefault(tag,{})['Miss' in mode]=cols
outnames=names+['winQ','winHP','winFaith','winClean','winFirst','winWear','anyU','anyWall','anyStack','anyInterrupt','anyStand','altarFull','altarGone','winHistogram']
with (here/'cells.csv').open('w',newline='') as f:
    writer=csv.writer(f);writer.writerow(key+['n']+outnames)
    for k in sorted(results):writer.writerow([*k,N,*results[k]])
with (here/'misses.csv').open('w',newline='') as f:
    writer=csv.writer(f)
    writer.writerow('level scene profile variant reached immediateMiss immediateRight saved lost shared faster slower moreHP moreFaith moreLinks betterExit netHP netFaith netLinks'.split())
    for key,p in sorted(pairs.items()):
        a,b=p[True],p[False]
        assert all(a[x]==b[x] for x in ['probe','probeRound','probeHP'])
        row=collections.Counter()
        for i,hit in enumerate(a['probe']):
            if not hit:continue
            row['reached']+=1
            row['immediateMiss']+=a['immediateWind'][i]
            row['immediateRight']+=b['immediateWind'][i]
            diff=lambda x:a[x][i]-b[x][i]
            row['saved']+=diff('win')>0
            row['lost']+=diff('win')<0
            for field,k in [('HP','afterHP'),('Faith','afterF'),('Links','afterC')]:
                row['more'+field]+=diff(k)>0
                row['net'+field]+=diff(k)
            if a['win'][i] and b['win'][i]:
                row['shared']+=1;row['faster']+=diff('q')<0;row['slower']+=diff('q')>0
                row['betterExit']+=diff('hp')>0 and diff('faith')>=0 and diff('q')<=0
        writer.writerow([*key,*[row[x] for x in 'reached immediateMiss immediateRight saved lost shared faster slower moreHP moreFaith moreLinks betterExit netHP netFaith netLinks'.split()]])
assert len(pairs)==108
print(len(results),'cells',len(results)*N,'starts',sum(x[1] for x in results.values()),'unresolved')
