"""Release 98 design experiment. Run with python -B planning/Psalmist/pressure.py.
Read-only. Damage race against stationary targets, not a campaign win predictor.
"""
import json
import random
from pathlib import Path
from functools import lru_cache

ROOT = Path(__file__).resolve().parents[2]
RES = ROOT / 'Invisible Wars/Assets/Content/Resources/Encounters'
N = 10000
ROSTER = ('PossessedScout','FalseMessenger','ShepherdAmbusher','ArmedInfiltrator')
HP = [json.loads((RES / (k+'.json')).read_text(encoding='utf-8-sig'))['health'] for k in ROSTER]
# TacticalEncounter.Balance, BoardEncounters.LevelForRoll, CampaignFormation.BeginFormation.
assert HP == [10,10,12,12], 'Recheck the fixtures against release 98'
SCALE = [100,65,45,35]
PRICES = dict(J=5,C=10,R=0,F=0,P=4,U=12)
# J Judgment, C Chorus, R Resonance, F Finale, P Restoration, U ultimate.
# Changes to test are alternatives to the original design, never game settings.

def joseph(roll, types):
    level = 5 + (roll >= 50) + (roll >= 85)
    return tuple(((HP[k]+2*(level-1-int(i>0)))*SCALE[len(types)-1]+50)//100
                 for i,k in enumerate(types))

@lru_cache(None)
def fixtures(count):
    rng = random.Random(9817)
    return [(joseph(rng.randrange(100),[rng.randrange(4) for _ in range(count)]),
             [[rng.random() for _ in range(6)] for _ in range(4)]) for i in range(N)]

def fight(hp, rolls, level=10, start=15, plan='JC', choir='any', echo=True, finale=True,
          off=.8, defense=.7, ask=True, weapon=3, enemy_first=False, trace=None,
          ultimate_gate=0, restoration=3, stats=None):
    """One attempt per planned cast. Cast the next affordable one, otherwise F or R.
    Choir effects count on cast in 'any', after cast in 'later', R only in 'basic'.
    All inputs are Hard. No question when ask=False on enemy phases.
    """
    hp=list(hp)
    notes=judgment=chorus=0
    cap=12+3*(level-1)
    faith=start
    first=True
    grace=level>=13
    actions=''
    def answer(ok,roll):
        nonlocal first,grace,faith,notes
        if ok:
            notes=min(5,notes+1+int(level>=9 and roll<.25))
            if first:
                faith=min(cap,faith+1)
                first=False
        elif grace:
            grace=False
        else:
            notes=max(0,notes-1)
    def wave(n):
        for j in range(len(hp)):
            hp[j]=max(0,hp[j]-n)
    for turn,(o,d,oh,dh,upgrade,reverb) in enumerate(rolls,1):
        for defending in (enemy_first,not enemy_first):
            if not any(hp): break
            if defending:
                if ask:
                    answer(d<defense,dh)
                    faith=min(cap,faith+int(d<defense))
                continue
            if plan and PRICES[plan[0]]<=faith and (plan[0]!='U' or notes>=ultimate_gate):
                a,plan=plan[0],plan[1:]
            else:
                a='F' if notes==5 and finale else 'R'
            faith-=PRICES[a]
            actions+=a if o<off else a.lower()
            before=notes
            answer(o<off,oh)
            if o>=off: continue
            if judgment: judgment=min(3,judgment+1)
            # Highest current HP first. Guard 1, Soak 0, no cover or wards.
            target=hp.index(max(hp))
            if a=='J': judgment=3
            elif a=='C': chorus=3
            elif a=='R':
                training=int(level>=9)+int(level>=13)
                bonus=weapon if upgrade*100 < min(50,25+level+faith) else 0
                damage=2*(2+training+bonus)+int(before>=2)+int(level>=11)
                dealt=min(hp[target],damage)
                hp[target]-=dealt
                other=[i for i,h in enumerate(hp) if i!=target and h>0]
                if other and echo and level>=3 and reverb<.3:
                    if stats is not None and dealt>=2: stats.add('E')
                    i=max(other,key=hp.__getitem__)
                    hp[i]=max(0,hp[i]-dealt//2)
                faith=min(cap,faith+2)
            elif a=='F':
                wave(3)
                hp[target]=max(0,hp[target]-3)
                faith=min(cap,faith+2)
                notes=0
            elif a=='P':
                n=sum(h>0 for h in hp)
                wave(restoration*2 if n==1 else restoration*3//2 if n==2 else restoration)
            elif a=='U':
                wave(7)
                notes=5
                if judgment: judgment=3
            if chorus and (choir=='any' or choir=='later' and a!='C' or choir=='basic' and a=='R'):
                wave(2)
        if judgment and any(hp): wave(1+int(notes>=3))
        judgment=max(0,judgment-1)
        chorus=max(0,chorus-1)
        if trace is not None: trace.append((turn,actions[-1],notes,faith,tuple(hp)))
        if not any(hp): return turn,actions
    return 5,actions

def trial(name,count=4,dummy=0,**changes):
    early=[0]*4
    used=both=combo=0
    for profile,rolls in fixtures(count):
        stats=set()
        turn,sequence=fight((dummy,)*count if dummy else profile,rolls,stats=stats,**changes)
        for i in range(turn-1,4): early[i]+=1
        combo+=int('E' in stats and all(k in sequence for k in 'JCF'))
        used+=int('F' in sequence)
        both+=int('F' in sequence and 'R' in sequence)
    print(f'{name:26}',*(f'{x/N:6.1%}' for x in early+[used,both,combo]),f'({combo})')

def checks():
    perfect=[[0,0,1,1,1,1]]*4
    assert joseph(0,[0]*4)==(6,6,6,6) and joseph(99,[3]*4)==(8,8,8,8)
    log=[]
    assert fight([12]*4,perfect,off=1,defense=1,trace=log)==(4,'JCRF')
    assert log[0][2:]==(2,12,(11,11,11,11))
    assert log[1][2:]==(4,3,(7,7,7,7))
    assert log[2][2:]==(5,6,(0,3,3,3))
    assert log[3][2:]==(0,8,(0,0,0,0))
    assert fight([20]*4,perfect,off=0,defense=0)[0]==5
    assert fight([7]*4,perfect,level=15,plan='U')==(1,'U')
    assert fight([8]*4,perfect,level=15,plan='U')==(2,'UF')
    assert fight([20]*4,perfect,level=1,start=0,plan='')[1]=='RRRF'
    assert fight([14]*4,perfect)[0]==4 and fight([14]*4,perfect,choir='later')[0]==5
    assert fight([7]*4,perfect,level=15,plan='U',ultimate_gate=3)==(3,'RRU')
    assert fight([20]*4,perfect,level=5,start=0,plan='',ask=False)[1]=='RRRR'

if __name__=='__main__':
    checks()
    print('Restoration VH* changes only the damage, holding answer accuracy fixed.')
    print('Cumulative clears by round, successful Finale and both successful R/F')
    print('case                           R1     R2     R3     R4      F    R+F   JCEF')
    for n in range(1,5): trial(f'Joseph x{n}',count=n)
    trial('perfect',off=1,defense=1)
    trial('enemy first',enemy_first=True)
    trial('no defense question',ask=False)
    trial('60% / 50%',off=.6,defense=.5)
    trial('zero Faith',start=0)
    trial('full Faith',start=39)
    trial('force JCR then F',plan='JCR')
    trial('force JCR, no Echo',plan='JCR',echo=False)
    trial('force JCR 12 HP',plan='JCR',dummy=12)
    trial('force JCR 12 HP no Echo',plan='JCR',dummy=12,echo=False)
    trial('no Echo',echo=False)
    trial('no Finale',finale=False)
    trial('no Chorus',plan='J')
    trial('no Judgment',plan='C')
    trial('basic + Finale',plan='')
    trial('basic only',plan='',finale=False,echo=False)
    trial('Judgment + Restoration',plan='JP')
    trial('Restoration 2',plan='JP',restoration=2)
    trial('Restoration VH*',plan='JP',restoration=4)
    trial('Chorus after cast',choir='later')
    trial('Chorus on basic only',choir='basic')
    trial('12 HP x4',dummy=12)
    trial('12 HP x4 no Echo',dummy=12,echo=False)
    trial('12 HP x4 no Finale',dummy=12,finale=False)
    trial('12 HP x4 later',dummy=12,choir='later')
    trial('12 HP x4 basic choir',dummy=12,choir='basic')
    trial('L15 ultimate',level=15,start=20,plan='U')
    trial('L15 ultimate perfect',level=15,start=20,plan='U',off=1,defense=1)
    trial('L15 ultimate 3 notes',level=15,start=20,plan='U',ultimate_gate=3)
    trial('L15 ultimate 5 notes',level=15,start=20,plan='U',ultimate_gate=5)
    for damage in [3,4,5,6,7,8]:
        print(f'One wave of {damage} clears {sum(max(h)<=damage for h,_ in fixtures(4))/N:.1%} on success')
    print('Perfect Hard sequence, no random procs, 12 HP x4')
    log=[]
    fight([12]*4,[[0,0,1,1,1,1]]*4,trace=log)
    for row in log: print(row)
