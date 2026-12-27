"""Rebuild the readable comparison tables from integer counts. No extra packages."""
import csv,collections,statistics,math
from pathlib import Path
root=Path(__file__).resolve().parent
def load(name):
    with (root/name).open() as f:
        return [{k:int(v) if v.lstrip('-').isdigit() else v for k,v in x.items()} for x in csv.DictReader(f)]
rows=load('cells.csv')
probes=load('misses.csv')
route=[3,4,6,7,8,9,10]
heroes=['FutureWarrior','ProdigalSon','Archaeologist','Minister','BibleScholar','Psalmist','Watchman']
def select(level=route,scene='Host',profile=1,start='Fresh',policy='Mixed',tier=3,hero='Watchman'):
    levels={level} if isinstance(level,int) else set(level)
    return [r for r in rows if r['level'] in levels and r['scene']==scene and r['profile']==profile and r['start']==start and r['policy']==policy and r['tier']==tier and r['hero']==hero]
def stats(group):
    d=collections.Counter();q=[]
    for r in group:
        d.update({k:v for k,v in r.items() if isinstance(v,int)})
        for pair in r['winHistogram'].split():
            a,b=map(int,pair.split(':'));q+=[a]*b
    q.sort()
    assert d['n'] and len(q)==d['win'] and sum(q)==d['winQ']
    w=d['win'];n=d['n']
    v={k:f'{z/n:.2f}' for k,z in d.items()}
    v.update(n=n,wins=w,cap=d['limit'],win=f'{100*w/n:.1f}%',mean=f'{sum(q)/w:.1f}' if w else '–',
        med=f'{statistics.median(q):g}' if w else '–',p90=q[math.ceil(.9*w)-1] if w else '–')
    for key in ['winHP','winFaith','winFirst','winWear','winClean']:
        v[key]=f'{d[key]/w:.2f}' if w else '–'
    for key in ['clean','anyU','anyStack','canSpirit','hasFive','hasFaith','fullSpirit','firstPillarClear','altarFull','altarGone','anyInterrupt','wind']:
        v[key]=f'{100*d[key]/n:.1f}%'
    for name,a,b in [('rate','fromDef','def'),('freq','extra','Live'),('round','spiritRound','Spirit'),('kills','pillarKills','pillarHit'),('perU','savedU','successU')]:
        v[name]=f'{d[a]/d[b]:.2f}' if d[b] else '–'
    return v
labels={'cap':'Unfinished','win':'Won','wins':'Wins','n':'Starts','mean':'Mean Q','med':'Median','p90':'P90','winHP':'HP','winFaith':'Faith','winFirst':'First KO','winWear':'Wear','clean':'No HP loss','anyU':'Used U','perU':'Saved / correct U','rate':'Links / D','freq':'+F / cast','round':'Cast round','kills':'KO / hit','firstPillarClear':'Opening wipe','fullSpirit':'All 3','returnU':'Reflected','usedU':'U casts','successU':'U landed','anyStack':'Stacked','canSpirit':'Ready','hasFive':'Had 5','hasFaith':'Had 12','altarGone':'Destroyed','altarFull':'Intact 12','wind':'Triggered','extra':'Live F','standDamage':'Stand dmg','defF':'Defense F','spend':'Spent','earn':'Recovered','fromDef':'Defense links','fromCall':'Call links','anyInterrupt':'Interrupted','def':'Defense Q','direct':'Strikes queued','wallSaved':'Gate saved','passiveSaved':'Passive saved','goodDef':'Correct D','startF':'Initial F','links':'Links','liveDmg':'Live damage','refund':'Refund','drain':'Drained','stuns':'Stuns','lost':'Lost','savedU':'U saved','pillarHit':'Correct casts','altar':'Altar HP','redirect':'Redirects','fromCarry':'Carry links','bless':'Blessing F','frightened':'Frightened','shoutSaved':'Shout saved','braceSaved':'Brace saved','carrySaved':'30% saved','warningSaved':'Warning saved'}
out=[]
def table(title,col,metrics,groups):
    keys=metrics.split()
    out.extend(['','## '+title,'','| '+col+' | '+' | '.join(labels.get(k,k) for k in keys)+' |','|---|'+'---:|'*len(keys)])
    for tag,g in groups:
        v=stats(g);out.append('| '+str(tag)+' | '+' | '.join(str(v[k]) for k in keys)+' |')
core='n wins win cap mean med p90 winFirst winHP winFaith winWear'
def main():
    out.extend(['# Drubles · Pass 1 comparisons','','[Design review](Review.md) · [Protocol and definitions](Methods.md) · [All cells](cells.csv) · [Paired misses](misses.csv)','',
    'Default rows use regular accuracy, Hard, fresh resources and the mixed strategy. Q counts answered questions. Pace, first takedown, HP, Faith and wear use wins. Other means and percentages use **all starts**, including defeats and capped trials. U means Unshakeable. A dash marks a denominator of zero. The solo alternatives test replacements for the two ally-oriented skills. Warning and Carry rows are historical controls. Percentages round to one decimal. The seven chapter stops use levels 3, 4, 6, 7, 8, 9 and 10. Levels 11–15 reuse Wilderness encounters as stress tests.'])
    for scene in ['Route','Host']:
        table(scene+' by level','Level',core,[(l,select(l,scene)) for l in range(1,16)])
        table(scene+' with equal starting Faith at seven stops','Hero',core,[(h,select(route,scene,1,'Equal','Mixed' if h=='Watchman' else 'Peer',hero=h)) for h in heroes])
    for i,profile in enumerate(['Low','Regular','Experienced']):
        table(profile+' accuracy at seven stops','Encounter',core,[(s,select(route,s,i)) for s in ['One','Two','Three','Four','Lt','Sub','Boss','Host','Siege']])
        table(profile+' accuracy against supported bosses','Entry',core,[(s,select(route,'Host',i,s)) for s in ['Fresh','Damaged','Wounded','Zero','Worn','Bare']])
    for s in ['Route','Four','Host']:
        table('Solo alternatives · '+s,'Level and policy','win mean med p90 winHP winFaith Shout frightened shoutSaved braceSaved standDamage',[(str(a)+'–'+str(b)+' '+p,select(range(a,b+1),s,policy=p)) for a,b in [(3,5),(6,9),(10,15)] for p in ['Mixed','Shout','Brace','Both'] if a>=6 or p in ['Mixed','Shout']])
    for s in ['One','Four','Host']:
        table('Altar Call across progression · '+s,'Levels and policy','win mean med p90 winFaith Call anyInterrupt fromCall refund',[(str(a)+'–'+str(b)+' '+p,select(range(a,b+1),s,policy=p)) for a,b in [(2,4),(5,8),(9,13),(14,15)] for p in ['Basic','CallOnly','ValorOnly','Mixed'] if a>=5 or p!='ValorOnly'])
    table('Unshakeable against supported bosses','Level and policy','win med p90 winHP winFaith usedU perU',[(str(l)+' '+p,select(l,policy=p)) for l in [8,9,10,12,15] for p in ['Mixed','Hold']])
    table('Pillars with reduced secondary damage · four enemies at levels 10–15','Tier and policy','win mean med p90 kills firstPillarClear stuns spend',[(str(v)+' '+p,select(range(10,16),'Four',policy=p,tier=v)) for v in range(1,5) for p in ['PillarOnly','Lighter']])
    for scene in ['Four','Host']:
        table(scene+' resource flow','Level','def goodDef startF earn defF spend refund drain winFaith links fromCall usedU savedU returnU',[(l,select(l,scene)) for l in range(1,16)])
        table(scene+' alternatives at levels 10–15','Policy','win cap mean med p90 winHP winFaith spend clean standDamage stuns anyInterrupt',[(p,select(range(10,16),scene,policy=p)) for p in ['Basic','Mixed','DodgeOnly','StandOnly','CallOnly','LiveOnly','ValorOnly','BallOnly','HurlOnly','PillarOnly','Lighter','Soft','Narrow','WarnOnly','CarryOnly','WallOnly','Stack','Spend']])
    table('Pressure and link gain at levels 8–15','Scenario','def direct fromDef rate links lost anyU usedU successU perU returnU',[(s+' '+p,select(range(8,16),s,policy=p)) for p in ['Basic','Spend','Mixed'] for s in ['One','Two','Three','Four','Host']])
    table('Going Live at seven supported bosses','Accuracy and policy','win mean med p90 Live liveDmg extra freq earn spend winFaith',[(a+' '+p,select(route,'Host',i,policy=p)) for i,a in enumerate(['Low','Regular','Experienced']) for p in ['Basic','LiveOnly']])
    table('Protection at levels 9–15 against supported bosses','Policy','win cap clean anyStack mean med p90 winWear warningSaved wallSaved carrySaved passiveSaved savedU',[(p,select(range(9,16),'Host',policy=p)) for p in ['Basic','Mixed','WarnOnly','CarryOnly','WallOnly','Stack']])
    table('Four enemies at levels 10–15','Tier and strategy','win mean med p90 Pillars pillarHit kills firstPillarClear winFaith',[(str(v)+' '+p,select(range(10,16),'Four',policy=p,tier=v)) for v in range(1,5) for p in ['Basic','CallOnly','PillarOnly','Mixed']])
    table('Pillars alternatives against four enemies at levels 10–15','Strategy','win mean med p90 kills firstPillarClear stuns spend',[(p,select(range(10,16),'Four',policy=p)) for p in ['PillarOnly','Lighter','Soft','Narrow']])
    for s in ['Fresh','Fragile']:
        table('Altar at levels 9–15 · '+s,'Policy','win cap mean med p90 altar altarFull altarGone wallSaved warningSaved redirect fromCarry bless',[(p,select(range(9,16),'Siege',start=s,policy=p)) for p in ['Basic','Protect','WallOnce','WallOnly','SmallWall','WarnOnly','CarryOnly','PillarOnly','Stack']])
    for i,a in enumerate(['Low','Regular','Experienced']):
        table('The Spirit of the Lord · level 15 · '+a,'Entry and policy','win mean med p90 hasFive hasFaith canSpirit Spirit round fullSpirit usedU winFaith',[(s+' '+start+' '+p,select(15,s,i,start,p)) for s in ['Route','Four','Host'] for start,p in [('Fresh','Mixed'),('Fresh','Save'),('Fresh','Reserve'),('Fresh','Revised'),('Fresh','Bank'),('Fresh','FourLinks'),('Zero','Save'),('Worn','Save'),('Zero','Reserve'),('Worn','Reserve')]])
    out.extend(['','## Second Wind · one forced defense near the threshold','','Only pairs reaching the decision count. Saved and lost compare a forced miss with a correct answer. Faster and slower use shared wins. Better exit means more HP, at least equal Faith and no extra questions. See the protocol for controls.','','| Variant | Reached | Trigger on miss | Trigger on correct | Saved | Lost | Both won | Faster | Slower | More HP immediately | Better exit |','|---|---:|---:|---:|---:|---:|---:|---:|---:|---:|---:|'])
    for variant in ['Probe','ProbeHealOnly','ProbeRally','ProbeNoWind']:
        a=[r for r in probes if r['variant']==variant]
        out.append('| '+variant+' | '+' | '.join(str(sum(r[k] for r in a)) for k in 'reached immediateMiss immediateRight saved lost shared faster slower moreHP betterExit'.split())+' |')
    (root/'Comparisons.md').write_text('\n'.join(out)+'\n',encoding='utf8')
if __name__=='__main__':main()
