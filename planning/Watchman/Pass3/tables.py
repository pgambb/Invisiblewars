from pathlib import Path
import csv,itertools,statistics,math
from collections import Counter
root=Path(__file__).resolve().parent
stops=[3,4,6,7,8,9,10]
levels=range(1,16)
late=range(13,16)
core=['One','Four','Boss','Host','Route']
profiles=['Low','Regular','Experienced']
def read(name,k):
    with (root/name).open() as f:
        data={}
        for row in csv.DictReader(f):
            key=tuple(list(row.values())[:k])
            data[key]=Counter({x:int(y) for x,y in list(row.items())[k:] if x!='hist'})
            for a in row.get('hist','').split():
                q,n=map(int,a.split(':'));data[key][q]=n
        return data
db=read('cells.csv',13)
pairs=read('paired.csv',4)
def get(l=late,s='Host',pr=1,e='Wounded',p='Mixed',cost=8,bb=50,sf=100,cap=25,rate=50,up=5,t=3,h='Watchman',pair=False):
    result=Counter()
    args=(l,s,pr,p) if pair else (l,s,pr,e,p,t,h,bb,sf,cost,cap,rate,up)
    for key in itertools.product(*[v if isinstance(v,(tuple,list,range)) else [v] for v in args]):
        result.update((pairs if pair else db)[tuple(map(str,key))])
    return result
def show(x,k):
    n=x['n'];w=x['win']
    if k in 'n variant fullHit upgrade fiveAwards sixAwards instantHP instantCharge rescued lost moreHP better both'.split():return str(x[k])
    if k in ('med','p90'):
        q=sorted(i for i in x if type(i)==int for _ in range(x[i]))
        assert len(q)==w
        if not q:return '—'
        return f'{statistics.median(q):g}' if k=='med' else str(q[math.ceil(.9*w)-1])
    if k in 'win clean ready filled wind fullChain Spirit fullSpirit firstPillarClear'.split():return f'{100*x[k]/n:.1f}%'
    if k in ('wq','whp','wfaith','wwear','wharm'):return f'{x[k]/w:.2f}' if w else '—'
    if k in ('discharged','charged','best','rest','unused','overflow'):return f'{x[k]/100/n:.2f}'
    if k=='perUse':return f'{x["heal"]/x["wind"]:.2f}' if x['wind'] else '—'
    if k.startswith('delta'):return f'{x[k]/x["both"]:+.2f}' if x['both'] else '—'
    if k=='perDef':return f'{x["prevented"]/x["goodDef"]:.2f}' if x['goodDef'] else '—'
    return f'{x[k]/n:.2f}'
out=['# Watchman · Third study comparison tables','','[Decision document](../Watchman.md) · [Protocol](Methods.md) · [All totals](cells.csv) · [Pairs](paired.csv)','',
'Hard unless specified. The default is regular accuracy. All three profiles receive equal weight where pooled. Percentages and per-start means include defeats and unresolved starts. wq, med, p90, whp, wfaith, wwear and wharm describe victories only. They give mean, median and 90th percentile questions, ending HP and Faith, armor wear and direct harm. Raw counts appear for n, upgrade opportunities, five or six simultaneous awards and paired outcomes. Other unmarked columns are per start. perDef gives active prevention per correct defense. discharged includes overkill. ready means reaching three HP, filled means reaching the healing cap, wind means releasing, heal is actual recovery per start, perUse is recovery per release. A dash means no observations.','']
def table(title,cols,rows):
    keys=cols.split()
    out.extend(['## '+title,'','| Case | '+' | '.join(keys)+' |','|---|'+'---:|'*len(keys)])
    for name,x in rows:out.append('| '+str(name)+' | '+' | '.join(show(x,k) for k in keys)+' |')
    out.append('')
def fresh(l=stops,s='Host',p='Mixed',**kw):return get(l,s,e='Fresh',p=p,cost=0,**kw)
qs='n win wq med p90 whp wfaith wwear'
wind='n win wq med whp wfaith ready wind heal perUse filled discharged'
if __name__=='__main__':
    for s in ['Host','Four','Route']:
        table(s+' · equal Faith · seven chapter stops',qs+' clean',[(h,get(stops,s,1,'Equal','Mixed' if h=='Watchman' else 'Peer',0,h=h)) for h in ['FutureWarrior','ProdigalSon','Archaeologist','Minister','BibleScholar','Psalmist','Watchman']])
    for s in ['Route','Host']:
        table(s+' · level progression · fresh · chain only',qs+' charged discharged links usedU',[(l,fresh(l,s)) for l in levels])
    table('Shared defense · fresh · seven stops',qs+' perDef charged discharged fullChain fromDef fromNeg usedU',[(s,fresh(s=s)) for s in ['One','Two','Three','Four','Lt','Sub','Boss','Host','Route','Siege']])
    for p in [0,1,2]:
        table('Burden Bearer · '+profiles[p]+' · fresh · seven stops',qs+' discharged fullChain',[(f'{s} {b}%',fresh(s=s,bb=b,pr=p)) for s in ['One','Four','Boss','Host'] for b in [0,33,40,50]])
    table('Stand Firm · levels 6–15 · fresh · all profiles · five fixtures','n win wq med whp Stand standDamage charged discharged upgrade fiveAwards sixAwards extra',[(f'{p} {sf}% cap {up}' if up!=6 else p+' perfect +1',fresh(range(6,16),core,p,pr=range(3),sf=sf,up=up)) for p in ['Stand','LiveStand'] for sf,up in [(100,4),(100,5),(50,5),(0,5),(100,6)]])
    table('Pillars · four enemies · levels 10–15 · fresh',qs+' firstPillarClear pillarHit pillarKills stuns',[(t,fresh(range(10,16),'Four','Pillar',t=t)) for t in range(1,5)])
    for p in ['Mixed','WaitDodge']:
        table(p+' · wounded · levels 13–15 · all profiles · five fixtures',wind,[(f'{c} F / {cap}% / {r}%',get(s=core,pr=range(3),p=p,cost=c,cap=cap,rate=r)) for c in [6,8,10] for cap in [20,25,30] for r in [33,50]])
    for i,a in enumerate(profiles):
        table(a+' · levels 13–15 · wounded · Mixed',wind,[(f'{s} {c} F',get(s=s,pr=i,cost=c)) for s in core for c in [0,6,8,10]])
    for s in ('Boss','Host'):
        table(s+' · levels 13–15 · Mixed',wind,[(f'{e} {c} F',get(s=s,e=e,cost=c)) for e in ['Fresh','Wounded','Damaged','Zero','Worn','Full'] for c in [0,6,8,10]])
        table(s+' · levels 13–15 · wounded · tactics',wind+' usedU returnU standDamage',[(f'{p} {c} F',get(s=s,p=p,cost=c)) for p in ['Mixed','Basic','Stand','Spend','Dodge','Wait','WaitDodge','Late','Cycle'] for c in ([8] if p in ['Wait','WaitDodge','Late','Cycle'] else [0,8])])
    table('The Spirit of the Lord · level 15 · supported boss · fresh',qs+' Spirit fullSpirit usedU heal',[(f'{p} {c} F',get(15,e='Fresh',p=p,cost=c)) for p in ['Mixed','Save','After'] for c in ([8] if p=='After' else [0,6,8,10])])
    table('Altar · levels 13–15 · default targets',qs+' altar wind heal',[(e,get(s='Siege',e=e)) for e in ['Fresh','Wounded','Fragile']])
    for sc in [core,['One']]:
        table('Paired probes · all profiles · wounded · '+('one enemy' if len(sc)==1 else 'all applicable fixtures'),'n instantHP instantCharge rescued lost both moreHP better deltaHP deltaF deltaQ deltaWear deltaHeal',[(p,get(s=sc if 'Miss' in p or len(sc)==1 else ['One','Four','Host'],pr=range(3),p=p,pair=True)) for p in ['DefMiss','AtkMiss','Farm','FarmDodge','Stall','StallDodge']])
    table('Faith and active defense · supported boss · levels 13–15 · regular','n starts fees spend earn defF usedU heal discharged wind',[(f'{e} {c} F',get(e=e,cost=c)) for e in ['Fresh','Wounded','Damaged','Zero'] for c in [0,6,8,10]])
    table('Stacking · fresh · levels 6–15 · five fixtures · all profiles','n def goodDef Stand standHits standDamage charged discharged Live extra defF usedU',[(p,fresh(range(6,16),core,p,pr=range(3))) for p in ['Basic','Stand','LiveStand']])
    (root/'Comparisons.md').write_text('\n'.join(out),encoding='utf8')
