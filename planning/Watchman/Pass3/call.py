from tables import *
from collections import defaultdict
data=defaultdict(Counter)
seen=set()
with (root.parents[2]/'work/watchman-pass3/call.csv').open() as f:
    for row in csv.DictReader(f):
        k=tuple(row[i] for i in ('level','scene','profile','policy','seed'))
        assert k not in seen
        seen.add(k)
        for pr in (row['profile'],'all'):
            for s in (row['scene'],'all'):
                x=data[pr,s,row['policy']]
                x['n']+=1
                for i in ('win','limit','Call','Hook','refund','fullHit','discharged','interrupt'):x[i]+=int(row[i])
                x['variant']+=int(int(row['fullHit'])>0)
                if int(row['win']):
                    x[int(row['q'])]+=1
                    for i in ('q','hp','faith'):x['w'+i]+=int(row[i])
assert len(seen)==23040
out.clear()
out.extend(['# Greater Altar Call · levels 14–15','','[Review](../Watchman.md) · [Protocol](Methods.md)','',
'Fresh starts, Hard questions. Basic and Dodge use Hook. Call and CallDodge prioritize Greater Altar Call before falling back to Hook. No Second Wind or link spending. The two Dodge strategies choose legal Dodge, otherwise Block. Other strategies use Block. variant counts battles with a six-point discharge on Call itself. fullHit counts every such event. Both are raw counts. Other ability values are averages per start. Mean and median questions, end HP and Faith are for wins.',''])
for pr,label in [('all','All profiles'),*enumerate(profiles)]:
    table(label,'n win wq med whp wfaith Call Hook refund discharged variant fullHit',[(s+' '+p,data[str(pr),s,p]) for s in ['all',*core] for p in ['Basic','Call','Dodge','CallDodge']])
(root/'Call.md').write_text('\n'.join(out),encoding='utf8')
print(len(seen),sum(data['all','all',p]['limit'] for p in ['Basic','Call','Dodge','CallDodge']))
