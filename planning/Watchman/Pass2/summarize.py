"""Extend the first-pass integer aggregator with cap pairs and Burden accounting."""
from pathlib import Path
src=Path(__file__).resolve().parent.parent/'Pass1/summarize.py'
s=src.read_text(encoding='utf-8-sig')
for a,b in [
('watchman-pass1/reviewed','watchman-pass2/revised'),('labels[:7]','labels[:8]'),('labels[8:]','labels[9:]'),
("split(',',7)[:7]","split(',',8)[:8]"),("split(',',7)[7]","split(',',8)[8]"),
('mode,tier,hero=k','mode,tier,hero,ceiling=k'),("'fromCarry']","'fromCarry','fromNeg']"),
('assert len(pairs)==108','assert len(pairs)==54'),
('record=[sum(cols[n]) for n in names]', '''record=[sum(cols[n]) for n in names]
        if hero=='Watchman':
            assert not sum(cols['fromCarry']) and not sum(cols['fromWind'])
            assert sum(cols['charged'])==sum(sum(cols[c]) for c in ['discharged','faded','unused'])
            cap=8+((int(ceiling)-8)*(int(level)-1)+7)//14
            assert min(cols['capF'])==max(cols['capF'])==cap
            assert max(cols['faith'])<=cap
            if start=='Full':assert min(cols['startF'])==max(cols['startF'])==cap
            if mode=='Lighter':assert sum(cols['Pillars'])>0
            if ceiling=='30' or k[:-1] in pending or (mode in ('Mixed','Keeper','Reserve') and start!='Equal'):
                pairkey=k[:-1]
                if pairkey not in pending:pending[pairkey]=(ceiling,cols)
                else:
                    other,prev=pending.pop(pairkey)
                    assert other!=ceiling
                    lo,hi=(cols,prev) if ceiling=='30' else (prev,cols)
                    diff=lambda k:[b-a for a,b in zip(lo[k],hi[k])]
                    common=[i for i in range(N) if lo['win'][i] and hi['win'][i]]
                    changes[pairkey]=[N,sum(z<0 for z in diff('win')),sum(z>0 for z in diff('win')),len(common),
                        sum(diff('q')[i] for i in common),sum(diff('faith')),sum(diff('Spirit')),sum(diff('spend')),
                        sum(a!=b for a,b in zip(lo['q'],hi['q']))]'''),
('results={}',"results={};pending={};changes={}"),
('outnames=names+', '''assert not pending
with (here/'capacity.csv').open('w',newline='') as f:
    cw=csv.writer(f);cw.writerow(key[:-1]+['n','only30','only36','shared','deltaQShared','deltaFaith','deltaSpirit','deltaSpend','differentQ'])
    for k in sorted(changes):cw.writerow([*k,*changes[k]])
outnames=names+''')]:
    assert a in s,a
    s=s.replace(a,b)
s=s.replace("sum(diff('q')[i] for i in common)","sum(hi['q'][i]-lo['q'][i] for i in common)")
exec(compile(s,str(src),'exec'))
