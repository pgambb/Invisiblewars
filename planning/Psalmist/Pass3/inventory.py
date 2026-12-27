"""Coverage check against the release enums plus a manual audit of status consumers."""
import csv, subprocess,re
from pathlib import Path
here=Path(__file__).resolve().parent
repo=here.parents[2]
def source(f):
    return subprocess.check_output(['git','-c','safe.directory='+repo.as_posix(),'show',
        'c0674b7b:Invisible Wars/Assets/Scripts/Rules/'+f+'.cs'],cwd=repo).decode('utf-8-sig')
def names(s,enum):
    return set(re.search(r'enum '+enum+r'\s*\{([^}]+)\}',s)[1].replace(',',' ').split())
fear=source('FearSpecial')
ids=names(fear,'FearSpecial')-{'None'}
moves=names(source('TacticalEncounter'),'Move')
labels=dict(re.findall(r'FearSpecial\.(\w+) => "([^"]+)"',fear))
rows=[]
def add(actor,rank,boards,items,effect,duration,why,*,music='No',defense='No',attack='No',path='Definition',group='Fear'):
    for k in items.split():
        label=labels.get(k,re.sub(r'(?<!^)[A-Z]',r' \g<0>',k).replace('Of','of'))
        rows.append(dict(group=group,id=k,ability=label,enemy=actor,classification=rank,boards=boards,
            path=path,status=effect,duration=duration,blocks_basic=attack,blocks_music=music,interrupts_song='No',
            blocks_defense=defense,qualifies='No',reason=why))
night='Genesis / Noah / Abraham / Jacob / Joseph / Moses'
allb=night+' / Wilderness'
legacy='Authored or alternate resolver only for this status'
paid='Paid choices only'
one='One eligible paid choice at most'
for actor,rank,b,d,path in [('Night Pilferer','Night minion',night,'Next offensive question','Tactical if landed, alive, not resisted, no stolen item or pending pressure'),
 ('False Messenger','Minion','Jacob / Joseph','1 turn',legacy),('Sower of Strife','Chapter boss','Jacob','1d4 turns',legacy)]:
    add(actor,rank,b,'PlayerStunFaith','Stun Faith Skills locks paid skills',d,'Free Resonance remains. No song cancel or lost action.',music=paid,defense='Free reactions remain',path=path)
for actor,rank,b,d in [('Shepherd Ambusher','Minion','Jacob / Joseph','1 turn'),('Sower of Strife','Chapter boss','Jacob','1d4 turns')]:
    add(actor,rank,b,'PlayerStunItems','Items disabled',d,'Inventory only',path=legacy)
add('False Witness','Chapter boss','Abraham','FalseTestimony','One named Faith ability locked','Next lock window (one question)','Other performance available',music=one,path=legacy)
add('False Guide','Minion','Abraham','FalseTestimony','Expanded choice set','Next question','Boss lock branch does not apply',path=legacy)
for actor,rank,b in [('Idol Bearer / Tablet Keeper at enemy level 5','Non-spirit lieutenant',night+' / Wilderness'),
 ('Twin Captors / Torrent Maw / The Riptide Croaker / Brine of the Deep','Sub-boss pool','Wilderness / Moses'),('Accuser of Nebo','Boss pool','Wilderness')]:
    add(actor,rank,b,'ChainSnare','Hit. Alternate resolver can lock one named Faith skill','Hit / next lock window','No global bind. Twin cards overridden by Pincer and Covering Guard.',music=one,defense='Free reactions remain',path='Tactical strike if selected. Named lock in alternate resolution')
add('Scaffold Wrecker','Minion','Noah','CargoNet','Netted','Next attack check','Close hit only. Register lyre as ranged.',path=legacy)
add('Bowman','Minion','Genesis / Moses archer','ShieldPin','Pins Future Warrior defense','Next defense check','Class-specific',path=legacy)
add('Scan-aware opponent','Shared counter','Conditional across boards','BreakConcentration','Scan prepaid time reduced by one','Instant','Scan only',path=legacy)
add('Scan-aware opponent','Shared counter','Conditional across boards','CoverWeakSpot','Counters scan damage bonus','One attack','Scan only',path=legacy)
add('Accuser of Nebo','Chapter boss','Wilderness','LightningStorm LightningStormII StormField','Shock or wave stun on vulnerable allies','One ally action. Hero shock restricts next question in tabletop.','Stun target is never the singer. II at boss level 11.',path='Ally wave if delivered. Boss Invoker normally prepares.')
add('Scaffold Wrecker / Fallen Angel','Minion / boss pool','Noah / Genesis','FallingDebris','Concussion on allied units','One ally action','Hero takes damage only',path='Ally wave if delivered')
add('Fallen Angel','Chapter boss','Genesis','HailOfStones','Concussion on allied units','One ally action','Hero takes damage only',path='Ally wave if delivered')
add('Grief Bearer / Accuser of Nebo','Chapter boss','Joseph / Wilderness','DeepFreeze','Cold, timer pressure','While field persists','No frozen hero action',path=legacy)
add('Grief Bearer','Chapter boss','Joseph','ChillingRain ChillingRainII','Chill, faster timer','While chilled','II at level 9. No action denial.',path=legacy)
add('Fallen Angel / Cinder Herald / False Witness / Sower of Strife / Grief Bearer / Last Camp Commander / Accuser of Nebo','Chapter trial boss',allb,'VeilOfConfusion','Changes defense response','Affected defense','No offensive effect',defense='Restricted response only',path=legacy)
add('Night Pilferer','Night minion',night,'CutTheSeconds','Timer pressure','Next offense','Question still offered',path='Tactical disruption')
add('Night Pilferer','Night minion',night,'WordsOfDoubt','Easy and Medium unavailable','Next offense','Higher tiers remain',path='Tactical disruption')
# Remaining IDs are grouped by the relevant consequence. Source examples are not exclusive.
def other(ids,actor,rank,b,effect,d='Single resolution',why='No performance or action denial'):
    add(actor,rank,b,ids,effect,d,why,path='Representative source or pool. No qualifying tactical status.')
other('DirtyTricks','Warrior / infiltrator pool','Minion','Genesis / Noah / Abraham / Jacob / Joseph / Moses','Easy restricted','Next question')
other('FerociousTaunt','Warrior / False Messenger','Minion','Genesis / Jacob / Joseph / Moses','Difficulty raised','Next question')
other('WordsOfDoubt LoadedChoice','False Prophet / False Guide / False Messenger','Minion', 'Genesis / Abraham / Jacob / Joseph','Tier restrictions','Next question')
other('Pressure','Overseer / Camp Infiltrator / boss pools','Minion or boss','Noah / Abraham / Jacob / Joseph / Moses / Wilderness','Tier restrictions','Next question')
other('TwistedWords','False Prophet / Guide / Messenger and boss pools','Minion or boss',allb,'Question format','Next question')
other('CheapShot','Future Thug / skirmisher pool','Minion','Genesis / Noah / Abraham / Jacob','Question swap','Next eligible question')
other('Confusion FalseCounsel','False Prophet / Guide / Messenger and boss pools','Minion or boss','Genesis / Abraham / Jacob / Joseph / Moses','Scrambled choices','Next question')
other('VeilOfDoubt FallenBlade','No standard source required by current formation planner','Alternate definition','No regular tactical assignment established','Answer scramble or blade resolution')
other('CounterfeitReward','False Prophet / Sower of Strife','Minion or boss','Genesis / Jacob','Reward modifier','Affected question')
other('DreadCry','Fallen Angel / Grief Bearer / Last Camp Commander / Accuser and boss pools','Boss',allb,'Timer pressure','Next question')
other('PinningShot','Bowman','Minion','Genesis / Moses','Timer pressure','Next question')
other('Urgency','Camp Infiltrator / Possessed Scout / Accuser pool','Minion or boss','Abraham / Jacob / Joseph / Wilderness','Timer pressure','Next question')
other('CutTheSeconds','Rope Cutter / Grief Bearer and rogue pools','Minion or boss','Noah / Genesis / Abraham / Jacob / Joseph','Timer pressure','Next question')
other('Intimidation','Future Thug / fire and physical pools','Minion or higher',allb,'Timer pressure','Next question')
other('CinderHaste','Cinder Herald / fire pool','Boss or minion','Noah','Timer pressure','Next question')
other('BrineMist Undertow','Sea spirits','Sub-boss','Moses','Waterlogged timer','Two questions for mist, one for undertow')
other('PitchToss','Pitch Bearer / Firebrand','Minion','Noah','Sticky pitch timer','Two questions')
other('AshShower','Cinder Herald','Chapter boss','Noah','Ash denies Faith gain','Next attack')
other('Shaken','False Prophet / Guide / Messenger or boss pool','Minion or boss','Genesis / Abraham / Jacob / Joseph / Moses','Faith drain','Four questions')
other('Shakedown','Future Thug / Overseer and pools','Minion','Genesis / Noah / Abraham / Jacob / Joseph','Faith theft')
other('EmberBrand FieryFurnace','Cinder Herald','Chapter boss','Noah','Burn damage','While burning or field active')
other('PitchWall PitchWallII','Pitch Bearer / Firebrand / Cinder Herald','Minion or boss','Noah','Contact burn risk','Two / three turns')
other('FireCurse Flamethrower PitchMark','Pitch Bearer / Firebrand or wall user','Minion or boss','Noah','Burn risk, fire damage or mark','While active or consumed on hit')
other('VenomArrow','Bowman','Minion','Moses (Genesis draw excluded by loadout)','Poison if delivered by relevant resolver','Until cleared or battle end')
other('VenomThorns','Sower of Strife','Chapter boss','Jacob','Poison','Until cleared or battle end')
other('FalseTruce BorrowedFace','False Prophet / False Witness or deception pool','Minion or boss','Genesis / Abraham / Jacob / Joseph / Moses','Enemy guard')
other('DarkGuard EarthRampart Renewal','Fallen Angel / other boss or sea spirit pool','Boss or sub-boss',allb,'Guard, wall or enemy healing','Guard window, wall lifetime or instant')
other('AshMantle','Cinder Herald','Chapter boss','Noah','Guard')
other('ShieldParry CounterStrike','Warrior / Armed Infiltrator and pools','Minion or higher',allb,'Guard or counter damage')
other('PincerStrike CoveringGuard','Spear Captor / Shield Captor and sub-boss pool','Paired sub-boss and lieutenant / sub-boss pool','Wilderness / Moses','Coordinated strike or guard')
other('RallySaboteurs','Overseer','Minion','Noah','Board reinforcement')
other('GatherDread','Ranked chargers','Lieutenant or higher',allb,'Enemy Fear generation')
other('RangingShot CriticalShot RainingArrows','Bowman / scout for Ranging Shot','Minion','Genesis / Moses / Jacob / Joseph','Weapon damage')
other('TwinCut','Warrior / Hewer','Minion','Genesis / Noah / Moses','Weapon damage')
other('Ambush ReadTheRhythm SplinteringBlow','Hewer / Armed Infiltrator and physical pools','Various ranks',allb,'Strike or timing pressure')
other('FirebrandCharge CinderWave','Firebrand / Cinder Herald','Minion or boss','Noah','Fire damage')
other('AccusingVoice','Ravine Ambusher / False Witness','Minion or boss','Abraham','Strike')
other('DreadBlade','Chapter bosses','Boss','Genesis / Jacob / Joseph / Moses / Wilderness','Counter damage')
other('FrostGale','Grief Bearer','Chapter boss','Joseph','Strike')
other('WaterWave','Sea spirits / Accuser of Nebo','Sub-boss or boss','Moses / Wilderness','Wave damage')
def move(ids,a,r,b,e,d,why):
    add(a,r,b,ids,e,d,why,group='Move',path='Tactical role or special encounter')
move('Curse','False Prophet / False Guide / False Messenger / Unclean Spirit','Corruptor or spirit','Genesis / Abraham / Jacob / Joseph / darkness contacts','Curse or Unclean Influence','Counter 2, ticks at round end','Reduces Faith recovery')
move('Drain','Rope Cutter / Scaffold Wrecker','Saboteur','Noah','Sabotage','Instant','Faith loss only')
move('RoaringFear','Roaring Lion','Darkness brute','Darkness contacts / boss support','Party Faith loss','Instant','Resource only')
move('Croak','Unclean Spirit','Darkness spirit','Darkness contacts / boss support','Refill','Instant','Enemy resource only')
move('Taunt','Warrior / Armed Infiltrator / Future Thug / Hewer / Overseer where eligible','Guardian, brute or commander with allies and enough Fear',allb,'Provoking Roar','Two offenses','Changes target')
move('Haste','Overseer / False Prophet / support casters','Commander, corruptor, mender or saboteur',allb,'Banked initiative bonus','Next roll','Does not delete an action')
move('Hold Strike Prepare Gather','All ordinary foes / Invokers including bosses','All',allb,'Wait, damage, charge or Fear','Action or next hit','No skip imposed on hero')
move('Protect Mend Rally Reinforce Cleanse Empower DarkShield','Warrior guards / False Prophet support / Overseer / Summoner if present','Guardian, mender, commander, summoner or corruptor',allb,'Enemy guard, heal, buff, summon or cleanse','No status applied to Selah','Acts on enemy side')
add('Unclean Spirits','Altar siege','Where altar siege is active','ChargedChorus','Altar damage, possible denial of next blessing or answer scramble','Current defense or next round blessing','Defense rules and resources only',defense='Counter unavailable in siege',path='AltarSiege.ResolveSwarm / TriviaBattle.ScramblesAnswers',group='Script')
add('Jacob’s angel','Trial','Jacob','WrestlingTrial','Special encounter choices','Trial rules','No newly inflicted performance loss',path='TacticalActions.ResolveAction trial branch',group='Script')
for family,expected in [('Fear',ids),('Move',moves)]:
    found={x['id'] for x in rows if x['group']==family}
    assert found==expected,(family,expected-found,found-expected)
    print(family,len(found))
with (here/'eligibility.csv').open('w',encoding='utf-8-sig',newline='') as out:
    w=csv.DictWriter(out,fieldnames=list(rows[0]))
    w.writeheader()
    w.writerows(rows)
