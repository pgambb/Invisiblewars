"""Regenerate the revised Markdown tables from cell totals."""
from pathlib import Path
import csv,collections,math,statistics
root=Path(__file__).resolve().parent
def load(file):
    with (root/file).open() as f:
        return [{k:int(v) if v.lstrip('-').isdigit() else v for k,v in r.items()} for r in csv.DictReader(f)]
rows=load('cells.csv')
capacity=load('capacity.csv')
probes=load('misses.csv')
stops=[3,4,6,7,8,9,10]
heroes=['FutureWarrior','ProdigalSon','Archaeologist','Minister','BibleScholar','Psalmist','Watchman']
def select(level=stops,scene='Host',profile=1,start='Fresh',policy='Mixed',tier=3,hero='Watchman',cap=36):
    ls={level} if isinstance(level,int) else set(level)
    return [r for r in rows if r['level'] in ls and r['scene']==scene and r['profile']==profile and r['start']==start and r['policy']==policy and r['tier']==tier and r['hero']==hero and r['ceiling']==cap]
src=(root.parent/'Pass1/tables.py').read_text(encoding='utf-8-sig')
exec(src[src.index('def stats('):src.index('def main()')])
labels.update({'fromNeg':'Negation links','perD':'Links / D','charged':'Stored','discharged':'Released','releases':'Releases','faded':'Expired','unused':'Left','carrySaved':'30% saved','chainSkips':'Chain skips','chainCasts':'Chains','stuns':'Stuns','harm':'HP lost','atCap':'Phases full','capF':'Max F','actual':'Hits','erased':'Stopped','anyU':'Used U','faith':'End F','off':'Attack Q'})
base=stats
def stats(g):
    v=base(g)
    den=sum(r['def'] for r in g)
    v['perD']=round(sum(r['fromDef']+r['fromNeg'] for r in g)/den,3) if den else '–'
    return v
def main():
    out.extend(['# The Watchman · Solo revision','','[Design review](Review.md) · [Trial rules](Methods.md) · [All results](cells.csv) · [Capacity pairs](capacity.csv) · [Second Wind pairs](misses.csv)','',
    'Default is Hard, regular accuracy, fresh start, 36 ceiling, Mixed. Host is a boss with two supports. Route is one representative field contact. Seven stops use levels 3, 4, 6, 7, 8, 9 and 10. Levels above 10 repeat Wilderness fixtures. Question counts, first takedown, HP, Faith and armor wear are among wins. “End F” and all other averages or percentages use all starts. U means Unshakeable. See the protocol for the exact policy and cap assumptions.'])
    for s in ['Route','Host']:
        table(s+' · all levels','Level',core,[(l,select(l,s)) for l in range(1,16)])
    for i,a in enumerate(['Low','Regular','Experienced']):
        table(a+' accuracy · seven stops','Encounter',core,[(s,select(stops,s,i)) for s in ['One','Two','Three','Four','Lt','Sub','Boss','Host','Route','Siege']])
        table(a+' accuracy · supported bosses','Entry',core,[(s,select(stops,'Host',i,s)) for s in ['Fresh','Damaged','Wounded','Zero','Worn','Full']])
    for s in ['One','Four','Host','Route']:
        g=[(h,select(stops,s,1,'Equal','Mixed' if h=='Watchman' else 'Peer',hero=h)) for h in heroes]
        table('Equal Faith · '+s,'Hero',core,g)
    for s in ['One','Four','Host']:
        ls=[6,7,8,9,10]
        g=[(h,select(ls,s,1,'Equal','Peer',hero=h)) for h in heroes[:-1]]
        g+=[('Scholar with Chains',select(ls,s,1,'Equal','Chains',hero='BibleScholar'))]
        g+=[('Watchman • '+p,select(ls,s,1,'Equal',p)) for p in ['Mixed','Keeper','Tank','ValorOnly']]
        table('Role comparison · '+s+' at levels 6–10','Policy','win cap mean med p90 winHP harm winWear winFirst stuns chainCasts chainSkips',g)
    for p in ['Mixed','Keeper']:
        table('Faith progression · '+p+' against supported bosses','Level / ceiling','capF startF win med p90 earn defF spend refund drain faith atCap',[(str(l)+' / '+str(c),select(l,policy=p,cap=c)) for l in range(1,16) for c in [30,36]])
    for s in ['One','Four','Host']:
        table('Negation · '+s+' at levels 8–15','Policy','win med p90 def actual erased fromDef fromNeg perD anyU usedU perU returnU',[(p,select(range(8,16),s,policy=p)) for p in ['Basic','Spend','Mixed','Keeper','Active','All','NoBonus']])
        table('Attack and defense · '+s+' at levels 10–15','Policy','win cap mean med p90 winHP winFaith winWear clean spend stuns anyInterrupt',[(p,select(range(10,16),s,policy=p)) for p in ['Basic','Mixed','Keeper','Test','Tank','StandOnly','CallOnly','LiveOnly','BallOnly','HurlOnly','PillarOnly','Lighter','WarnOnly','WallOnly','Burden','Cycle','DodgeOnly']])
    for s in ['Host','One','Four']:
        table('Burden Bearer · '+s+' at levels 6–15','Policy','win med Burden carrySaved charged discharged releases faded unused warningSaved wallSaved',[(p,select(range(6 if p!='Tank' else 9,16),s,policy=p)) for p in ['Burden','Cycle','Keeper','Tank']])
    table('Going Live · supported bosses at levels 4–15','Profile','win mean med p90 Live liveDmg extra freq spend earn faith',[(a,select(range(4,16),'Host',i,policy='LiveOnly')) for i,a in enumerate(['Low','Regular','Experienced'])])
    table('Pillars · four foes at levels 10–15','Tier and policy','win mean med p90 kills firstPillarClear stuns spend',[(str(v)+' '+p,select(range(10,16),'Four',policy=p,tier=v)) for v in range(1,5) for p in ['PillarOnly','Lighter']])
    for s in ['Fresh','Fragile']:
        table('Altar at levels 9–15 · '+s,'Policy','win cap mean med p90 altar altarFull altarGone wallSaved warningSaved fromNeg bless',[(p,select(range(9,16),'Siege',start=s,policy=p)) for p in ['Basic','Protect','WallOnce','WallOnly','WarnOnly','Burden','Tank']])
    for i,a in enumerate(['Low','Regular','Experienced']):
        table('The Spirit of the Lord · level 15 · '+a,'Scene / start / policy / ceiling','win mean med p90 hasFive hasFaith canSpirit round fullSpirit usedU faith',[(s+' '+e+' '+p+' '+str(c),select(15,s,i,e,p,cap=c)) for s in ['Route','Four','Host'] for e,p in [('Fresh','Mixed'),('Fresh','Reserve'),('Full','Reserve'),('Zero','Reserve'),('Worn','Reserve')] for c in [30,36]])
    out.extend(['','## Matched capacities · all profiles and levels','','Positive deltas favor larger numerical values at 36. ΔQ uses shared wins. ΔF and Δspent use all starts. The same seeds recur in several scenarios.','','| Start | Policy | Pairs | Only 30 won | Only 36 won | ΔQ | ΔF | Δspent | Δ ultimate casts, total |','|---|---|---:|---:|---:|---:|---:|---:|---:|'])
    for p in ['Mixed','Keeper','Reserve']:
        for s in ['Fresh','Full','Zero','Worn','Wounded','Damaged']:
            g=[r for r in capacity if r['policy']==p and r['start']==s]
            if not g:continue
            z=lambda k:sum(r[k] for r in g)
            n=z('n')
            out.append(f"| {s} | {p} | {n} | {z('only30')} | {z('only36')} | {z('deltaQShared')/z('shared'):.3f} | {z('deltaFaith')/n:.2f} | {z('deltaSpend')/n:.2f} | {z('deltaSpirit')} |")
    out.extend(['','## Second Wind · matched near-threshold defenses','','| Variant | Decisions | Trigger on miss | Trigger on correct | Saved | Lost | Both won | Faster | Slower | More HP after miss | Better exit |','|---|---:|---:|---:|---:|---:|---:|---:|---:|---:|---:|'])
    for p in ['Probe','ProbeRally']:
        g=[r for r in probes if r['variant']==p]
        out.append('| '+p+' | '+' | '.join(str(sum(r[k] for r in g)) for k in 'reached immediateMiss immediateRight saved lost shared faster slower moreHP betterExit'.split())+' |')
    (root/'Comparisons.md').write_text('\n'.join(out)+'\n',encoding='utf8')
if __name__=='__main__':main()
