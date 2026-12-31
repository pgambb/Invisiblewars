using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using Random = System.Random;
using H = InvisibleWars.HeroOccupation;

namespace InvisibleWars
{
    public sealed partial class TriviaBattle
    {
        internal sealed partial class Tactical
        {
            internal enum Role { Brute, Guardian, Archer, Skirmisher, Corruptor, Invoker, Mender, Commander, Saboteur, Summoner }
            internal enum Move { Hold, Strike, Protect, Mend, Prepare, Curse, Rally, Reinforce, Drain, Gather, Cleanse, Empower, DarkShield, Taunt, Croak, RoaringFear, Haste }
            internal enum Aim { Single, Selected, Adjacent, All, Random, Self, Ally, Allies, Objective }
            internal enum Skill { Attack, Cleave, Fire, Darkness, Trap, Flurry, Team, Triple, Truth, Block, Dodge, Parry, Counter, Bearer, Light, Fieldcraft, Rebuke, Miracle, Reinforced, Discern, DiscernII, Survey, Expose, ExposeII, Prayer, Power, Disrupt, Drive, Offer, Throw, FaultLine, Serpent, CastOut, Chains, Refuge, JudgmentSong, Finale, Restoration, Midnight, Jericho, Melody, Chorus, Moses, Breath }
            [Serializable] internal sealed class Balance
            {
                public int[] budgets = {1,2,3,4,5,6,8}, costs = {1,2,4,6}, caps = {4,2,1,1};
                public int[] hp = {100,65,45,35, 100,85,75,65, 100,95,90,85, 100,100,100,100};
                public int[] damage = {5,5,6,7,8,10,12}, attackers = {1,2,3,4};
                public int secondary = 50, swordHP = 50, shieldHP = 75, swordDamage = 50, swordStrike = 1, shieldParry = 1;
                public int[] intercept = {1,2,3,4,5}, rankHealth = {100,135,180,100};
                public int teamBonus = 25, comboStrike = 1, cleave = 4, trap = 6, flurry = 2, aid = 1;
                internal int TechniqueCost(Skill skill)=>skill switch
                {
                    Skill.Trap=>trap, Skill.Cleave=>cleave, Skill.Flurry=>flurry,
                    _=>throw new ArgumentOutOfRangeException(nameof(skill))
                };
                public bool faithfulServants = true;
                public void Validate()
                {
                    if (budgets?.Length!=7 || costs?.Length!=4 || caps?.Length!=4 || hp?.Length!=16 ||
                        damage?.Length!=7 || attackers?.Length!=4 || rankHealth?.Length!=4 || intercept?.Length!=5 ||
                        new[]{budgets,costs,caps,hp,damage,attackers,rankHealth}.Any(a=>a.Any(x=>x<1 || x>1000)) ||
                        attackers.Any(x=>x>4) || intercept.Any(x=>x<0) ||
                        new[]{secondary,swordHP,shieldHP,swordDamage,swordStrike,shieldParry,teamBonus,comboStrike,cleave,trap,flurry,aid}.Any(x=>x<0||x>200))
                        throw new ArgumentException("Invalid Tactical balance table");
                }
            }
            internal sealed class Spec
            {
                public BasicEnemy Type;
                public bool Supernatural;
                internal Host? HostOverride;
                public string Creature;
                internal string EncounterId;
                public Role Job;
                public int Level, Rank;
                public Spec(BasicEnemy type,int level,int rank=0,Role? role=null)
                {
                    Type=type; Level=level; Rank=rank;
                    Job=role ?? type switch {
                        BasicEnemy.Bowman => Role.Archer,
                        BasicEnemy.Warrior or BasicEnemy.ArmedInfiltrator => Role.Guardian,
                        BasicEnemy.FalseProphet or BasicEnemy.FalseMessenger or BasicEnemy.FalseGuide => Role.Corruptor,
                        BasicEnemy.Firebrand or BasicEnemy.PitchBearer => Role.Invoker,
                        BasicEnemy.RopeCutter or BasicEnemy.ScaffoldWrecker => Role.Saboteur,
                        BasicEnemy.Overseer => Role.Commander,
                        BasicEnemy.FutureThug or BasicEnemy.Hewer => Role.Brute,
                        _ => Role.Skirmisher };
                }
            }
            internal static readonly string[] Themes={"Hunting Party","Unholy Covenant","Ambush","Desecrators","Fallen Host","Brotherhood of Lies"};
            internal static Spec[] Formation(int index,int level)
            {
                Spec W(Role role=Role.Brute)=>new(BasicEnemy.Warrior,level,0,role);
                Spec P(Role role=Role.Corruptor)=>new(BasicEnemy.FalseProphet,level,0,role);
                Spec S()=>new(BasicEnemy.FutureThug,level,0,Role.Skirmisher);
                return index switch {
                    0=>new[]{W(),W(),new Spec(BasicEnemy.Bowman,level)},
                    1=>new[]{W(Role.Guardian),P(Role.Mender),P()},
                    2=>new[]{S(),S(),S()},
                    3=>new[]{W(Role.Saboteur),W(Role.Saboteur),W(Role.Guardian)},
                    4=>new[]{new Spec(BasicEnemy.Warrior,level,3,Role.Invoker),W(),P()},
                    _=>new[]{P(),P(),P(Role.Invoker)} };
            }
            internal static int Limit(int level)=>level<3?2:level<5?3:4;
            internal static Spec[] Generate(BoardChapter chapter,int level,int tier,int seed,Balance b,IReadOnlyList<BasicEnemy> roster=null)
            {
                roster??=BoardEncounters.RosterFor(chapter);
                var random=new Random(seed);
                var result=new List<Spec>();
                int budget=b.budgets[tier];
                while(result.Count<Limit(level) && budget>=b.costs[0])
                {
                    int rank=budget>=b.costs[1] && result.Count(x=>x.Rank==1)<Math.Min(2,b.caps[1]) &&
                        (budget>Limit(level)-result.Count || random.Next(4)==0)?1:0;
                    if(result.Count(x=>x.Rank==rank)>=b.caps[rank]) break;
                    result.Add(new Spec(roster[random.Next(roster.Count)],level,rank));
                    budget-=b.costs[rank];
                }
                return result.ToArray();
            }
            internal sealed class Unit
            {
                public int before,Id,HP,Max,Guard,Soak,Bonus,Fear,Cap,Level,Order,Strike,Ordinary,Damage,Cost,Wait,Stun,Curse,Buff;
                public bool Empowered,NeedsCleanse,Critical;
                internal bool StunPose; // Presentation of an action already lost to actual Stun.
                public bool Prepared,Used,Done,Evade;
                public bool Pouncing,Devouring;
                public int PitRound,PitReleaseOffense;
                public int AngelicBinding;
                public bool Chained=>Alive&&AngelicBinding>0;
                public int BanishTurns,BanishTotal,StoredGuard;
                public bool Bound=>Alive&&BanishTurns>0;
                public bool InPit=>PitRound>0;
                public int WardTier,WardRounds;
                public int WardCost=>WardTier switch{3=>8,2=>5,1=>2,_=>0};
                public string WardLabel=>WardTier==0?"":$" Dark Shield {25*WardTier}% · {WardRounds}r";
                public string Name;
                public Spec Data;
                public TriviaBattle Card;
                public Unit Target,ProtectedBy;
                public Move Plan;
                public FearSpecial Power;
                public bool Ghost;
                public bool Alive=>HP>0&&!Ghost;
                public bool Dark=>Data!=null && (Data.Supernatural || Data.Rank>=2 || Data.Job is Role.Invoker or Role.Corruptor || Data.Type==BasicEnemy.FalseProphet);
                public bool Direct=>Plan==Move.Strike;
                public bool Pending=>Scheduled&&!Chained;
                public bool Scheduled=>Alive&&!Bound&&!InPit&&!Done&&Target?.Alive==true&&!Target.InPit;
                public bool Major=>Cost>0&&Direct;
                public readonly Venom Poison=new();
                public int BurningTurns;
                public string State=>
                    (Chained?" Chained "+AngelicBinding:"")+
                    (Poison.Turns>0?" "+Poison.Hint:"")+(BurningTurns>0?" Ignited "+BurningTurns:"")+WardLabel+(NeedsCleanse||Stun>0?" Stunned":"")+(Empowered?" +2 damage":"")+(Curse>0?" Cursed":"")+(Buff>0?" Rally":"")+(ProtectedBy?.Alive==true?" Covered":"")+(Evade?" Evasive":"");
                public string Intent=>Chained?"Chained · "+AngelicBinding:PitRound>0?"Fault Line · isolated until your next offensive turn":Done?"Spent":Target!=null&&!Target.Alive?"Canceled":
                    (Direct?(Major?(Power==FearSpecial.None?"Dread":Power.ToString()):Card.EnemyUsesRangedWeapon?"Shot":"Strike")+" "+Damage:Plan.ToString())+
                    (Target==null?"":" › "+Target.Name);
            }
            internal readonly List<Unit> Foes=new(),Friends=new();
            internal enum Cue { None, Attack, Guard, Block, Shield, Parry, Charge, Rebuke, Rescue, Cast, Swing, Support, Pit, PitMiss, Renew, Manifest, Ignite, Coil, Venom, Wave, Skip, Taunt, LogSetup, LogStrike, Creature, Banish, CastMiss, ReturnSpirit, Judgment }
            internal readonly List<(Unit from, Unit to,string text,Cue cue,int hp,int fear,int faith)> Events=new();
            internal Unit Hero=>Friends[0];
            internal Unit Sword,Shield,Focus,Pin;
            internal bool Hold,Ready,Called,Servants,LostCover,Finished,Won,Defense,First,NeedQuestion,MiracleUsed,Revived;
            internal int Protect,Round,Faith,MaxFaith,World,Questions,Spent,Recovered,Actions,Interrupted,Healing,Covered,Incoming,Worst,Combos,Intercepted,SwordHits,BashHits,Targeted,Calls;
            internal int Score,Silver,Loot;
            internal string Report;
            internal readonly Dictionary<Skill,int> Usage=new();
            internal readonly H Class;
            internal int Level;
            internal readonly int Weapon,Tier;
            internal readonly Balance B;
            internal SpiritGift Gift;
            internal AdvancedSkill Learned;
            internal GearPiece Armor;
            readonly Random armorRandom;
            int ArmorPercent() => armorRandom.Next(100);
            internal int AbsorbArmor(int damage, ChestResistance type)
            {
                int saved = Armor.Absorb(damage, type, ArmorPercent);
                Initiative.Lightweight = Armor.Lightweight;
                return saved;
            }

            internal int BlessedRounds { get; private set; }
            bool askedThisRound, missedThisRound;
            internal void ArmorPhase(bool asked, bool correct, bool closesRound)
            {
                if (Armor.resistance != ChestResistance.Blessed || Armor.HP <= 0)
                {
                    askedThisRound = missedThisRound = false;
                    BlessedRounds = 0;
                    return;
                }
                askedThisRound |= asked;
                missedThisRound |= asked && !correct;
                if (!closesRound) return;
                if (missedThisRound) BlessedRounds = 0;
                else if (askedThisRound && ++BlessedRounds == 4)
                {
                    BlessedRounds = 0;
                    if (Armor.wear > 0) Armor.wear--;
                }
                askedThisRound = missedThisRound = false;
            }
            readonly BoardChapter chapter;
            readonly Random rng;
            readonly Random wardRoll;
            internal int WardsCast,WardsBroken,WardsExpired;
            internal static bool SupportCaster(Unit u)=>u.Data.Job is Role.Corruptor or Role.Mender;
            internal bool CastWard(Unit caster,Unit target)
            {
                if(!caster.Alive||caster.Chained||caster.Done||caster.Wait>0||caster.NeedsCleanse||!SupportCaster(caster)||
                    target==null||target==caster||!target.Alive||target.WardTier>0||!Foes.Contains(target)||!Foes.Contains(caster))return false;
                int tier=caster.Fear>=8&&caster.Level>=11?3:caster.Fear>=5&&caster.Level>=6?2:caster.Fear>=2?1:0;
                if(tier==0)return false;
                target.WardTier=target.WardRounds=tier;
                caster.Plan=Move.DarkShield;caster.Target=target;caster.Done=true;
                caster.Cost=target.WardCost;caster.Fear-=caster.Cost;caster.Wait=3;
                WardsCast++;Actions++;
                return true;
            }
            readonly int initial;
            bool aidHit;
            readonly InitiativeOrder formationOrder=new();
            internal InitiativeOrder Initiative=>Siege?Book.Order:formationOrder;
            int rotation,budget,roundDamage,bonusCover,bonusSword;
            bool reinforced;
            internal int Delay;
            internal bool Boxer=>Class==H.ProdigalSon;
            internal int BaseDamage=>2+TrainingAt(Level);
            internal IEnumerable<Unit> Living=>Foes.Where(x=>x.Alive);
            internal IEnumerable<Unit> Pending=>Foes.Where(x=>x.Pending).OrderByDescending(x=>x.Order);
            [Serializable] sealed class Stats { public int health=12; }
            static readonly Dictionary<string,int> health=new();
            static int ReadHP(string name)
            {
                if(!health.TryGetValue(name,out int n))
                {
                    var json=Resources.Load<TextAsset>("Encounters/"+name);
                    health[name]=n=json?JsonUtility.FromJson<Stats>(json.text).health:12;
                }
                return n;
            }
            static int Scale(int n,int pct)=>Math.Max(1,(n*pct+50)/100);
            static Unit Actor(int id,string name,int hp,int level)=>new(){Id=id,Name=name,HP=hp,Max=hp,Level=level};
            internal Tactical(H hero,int level,BoardChapter board,Spec[] group,int tier,int seed,Balance settings,
                int hp=-1,int faith=-1,int world=0,int weapon=0,int armor=0,ChestResistance resistance=0,EliorState guardian=null,Escort escort=null,TriviaBattle campaignBoss=null,int armorWear=0)
            {
                B=settings; Class=hero; Level=level; chapter=board; Tier=tier; rng=new Random(seed);escortRandom=new Random(seed^0x57B);wardRoll=new Random(seed^0x6F33);roarRoll=new Random(seed^0x3A91);
                initial=group.Length;
                if(initial<1 || initial>4 || group.Any(x=>x.Rank==2)&&group.Any(x=>x.Rank==3) || group.GroupBy(x=>x.Rank).Any(g=>g.Count()>Math.Min(B.caps[g.Key],new[]{4,2,1,1}[g.Key])))
                    throw new ArgumentException("Invalid formation");
                Weapon=weapon; Armor=new GearPiece{rank=armor,resistance=resistance,wear=armorWear};
                armorRandom=new Random(seed^0x513C); World=world;
                Friends.Add(Actor(0,"Hero",HeroOccupations.MaxHealth(hero,level),level));
                if(hp>0) Hero.HP=Math.Min(hp,Hero.Max);
                if(hero==H.Psalmist)performance=new Performance(level,seed,Hero);
                MaxFaith=HeroOccupations.MaxFaith(hero,level);
                Faith=faith<0?(hero==H.Psalmist?6:MaxFaith):Math.Min(MaxFaith,faith);
                AddGuardian(guardian);WalkWith(escort);
                foreach(var data in group) Spawn(data,Foes.Count==0?campaignBoss:null);
                TwinCaptors=campaignBoss?.TwinCaptors==true;
                if(TwinCaptors)
                {
                    // One rescue and reward. Divide the authored HP before either turn is planned.
                    ProvokingRoarEnabled=false;
                    Foes[0].Card.assignedFear=new[]{FearSpecial.PincerStrike};
                    Foes[1].Card.assignedFear=new[]{FearSpecial.CoveringGuard};
                    int half=campaignBoss.EnemyHealth/2;
                    Foes[0].HP=Foes[0].Max=campaignBoss.EnemyHealth-half;
                    Foes[1].HP=Foes[1].Max=half;
                    Foes[0].Name="1 Spear Captor";
                    Foes[1].Name="2 Shield Captor";
                }
                Focus=Foes[0];
                Begin();
            }
            Unit Spawn(Spec data,TriviaBattle campaignBoss=null)
            {
                bool boss=data.Rank==3;
                string encounter = data.EncounterId ?? (boss ? "FallenAngel" : data.Type.ToString());
                string name = data.EncounterId switch
                {
                    "MosesGuard" => "EgyptianGuard",
                    "MosesArcher" => "EgyptianArcher",
                    "MosesChariot" => "EgyptianChariot",
                    _ => encounter
                };
                int raw=(!boss && chapter==BoardChapter.Genesis && data.Type==BasicEnemy.Warrior && data.Level==1?16:ReadHP(encounter))+2*(data.Level-1);
                int hp=boss?BossStartingHealth:Scale(Scale(raw,B.rankHealth[data.Rank]),B.hp[4*data.Rank+initial-1]);
                if(data.Creature!=null&&data.Rank==0)hp=Scale(hp,115);
                var unit=Actor(4+Foes.Count,name,hp,data.Level);
                unit.Name=(Foes.Count+1)+" "+(data.Creature??name);
                unit.Data=data;
                var card=unit.Card=new TriviaBattle(boss,hp,Hero.Max,Faith,Class,data.Level){Tabletop=true,Playtest=true};
                card.ImmuneToPoison=PoisonProof(encounter);
                card.ConfigureHero(Level,0,false,0);
                card.ConfigureFearRank((FearRank)data.Rank);
                card.AssignFearMoves(data.Type,chapter,rng.Next(),data.Type==BasicEnemy.Bowman && data.Job==Role.Archer);
                card.EnemyUsesRangedWeapon=data.Job==Role.Archer;
                card.WeaponUpgrade=Weapon;
                if(campaignBoss!=null){card=unit.Card=campaignBoss.FormationLeaderCard();unit.HP=unit.Max=campaignBoss.EnemyHealth;}
                unit.Guard=card.TableGuard; unit.Soak=card.EnemySoak;
                unit.Bonus=card.EnemyAccuracyBonus+card.VeteranAim;
                unit.Fear=card.localFear; unit.Cap=card.fearCapacity;
                // Only veteran support casters in a group need the larger personal pool.
                if(initial>1&&SupportCaster(unit)&&data.Rank==0&&unit.Level>=6)
                    unit.Fear=unit.Cap=unit.Level>=11?8:5;
                Foes.Add(unit);
                return unit;
            }
            bool bossDebris(Unit a,FearSpecial move)=>a.Data.Rank==3&&chapter==BoardChapter.Genesis&&move==FearSpecial.FallingDebris;
            internal const int HasteCost=4,HasteCooldown=8;
            int hasteReady;
            internal Unit HasteCaster=>Pending.FirstOrDefault(x=>x.Plan==Move.Haste);

            // Assign once after all strike slots have been filled. Never convert an
            // attack, rescue, heal, guard, scripted action or committed ward.
            void PlanHaste(List<Unit> queue)
            {
                if(Round<hasteReady||Initiative.NextRoll-Round>2||Initiative.Haste||Initiative.LogBanked||
                    Siege||Living.Count()<2)return;
                var caster=queue.FirstOrDefault(x=>!x.Done&&!x.Chained&&!x.NeedsCleanse&&x.Wait==0&&!Quiet(x)&&x.Fear>=HasteCost&&
                    x.Data.Creature==null&&x.Data.Job is Role.Corruptor or Role.Mender or Role.Commander or Role.Saboteur&&
                    x.Plan is Move.Empower or Move.Curse or Move.Drain or Move.Rally or Move.Hold);
                if(caster==null)return;
                caster.Plan=Move.Haste;caster.Target=Hero;caster.Cost=HasteCost;
                // Interrupting the attempt buys the full group cooldown.
                hasteReady=Round+HasteCooldown;
            }

            internal readonly bool TwinCaptors;
            bool captorInterrupted;
            bool CanCoordinate => TwinCaptors && !captorInterrupted && Foes.All(x=>x.Alive&&!x.InPit&&!x.Bound&&!x.Chained&&
                !x.StunPose&&x.Stun==0&&!x.NeedsCleanse);

            // Recheck between planning and execution, including a mid-phase kill or stun.
            void CheckCaptors()
            {
                if(!TwinCaptors||CanCoordinate)return;
                var spear=Foes[0];
                var shield=Foes[1];
                spear.ProtectedBy=null;
                if(!spear.Done&&spear.Power==FearSpecial.PincerStrike)Interrupt(spear);
                if(!shield.Done&&!shield.Chained&&shield.Plan==Move.Protect)Cancel(shield);
            }

            void Begin()
            {
                captorInterrupted=false;
                Round++; First=true; Called=false; roundDamage=0;
                budget=B.intercept[(Level-1)/3]+bonusCover; bonusCover=0;
                Initiative.Lightweight=Armor.Lightweight;
                Initiative.BeginRound(Round,()=>rng.Next(1,7),Boxer);
                Defense=!Initiative.HeroFirst;
                var live=Living.Where(x=>!x.InPit).ToList();
                var stunned=live.Where(a=>!a.Bound&&a.Stun>0&&a.PitRound!=Round).OrderByDescending(a=>a.Stun).ToList();
                foreach(var x in live)
                {
                    if(x.WardRounds>0&&--x.WardRounds==0){x.WardTier=0;WardsExpired++;}
                    x.NeedsCleanse=false;x.StunPose=false;
                    x.Order=rng.Next(1,7); x.Done=false; x.Plan=Move.Hold; x.Target=null;
                    x.Damage=x.Cost=0;x.Pouncing=x.Devouring=false; x.Card.TableMove=x.Power=FearSpecial.None;
                    if(x.Bound){x.Done=true;continue;}
                    x.Evade=!x.Chained&&x.Data.Job==Role.Skirmisher&&rng.Next(5)==0;
                    if(x.Wait>0)x.Wait--;
                    if(x.Stun>0){x.Stun--;x.Done=true;x.StunPose=true;}
                }
                var queue=live.Skip(rotation%live.Count).Concat(live.Take(rotation%live.Count)).Where(x=>!x.Done).ToList();
                rotation++;
                // Reserve one ordinary strike inside the usual budget. It depends on a successful cleanse.
                bool support=false;
                var healer=queue.FirstOrDefault(a=>!a.Chained&&SupportCaster(a)&&a.Wait==0&&a.Fear>0);
                if(healer!=null && stunned.Count>0)
                {
                    var patient=stunned[0];
                    healer.Plan=Move.Cleanse;healer.Target=patient;healer.Cost=1;healer.Order=7;
                    queue.Remove(healer);
                    patient.Done=false;patient.NeedsCleanse=true;
                    queue.Insert(0,patient);
                    support=true;
                }
                if(!support&&healer!=null&&ChainRescue() is Unit captive)
                {
                    healer.Plan=Move.Cleanse;healer.Target=captive;healer.Cost=1;healer.Order=7;
                    queue.Remove(healer);support=true;
                }
                var roarAlly=Taunter??PlanRoar(queue);
                bool status=false,major=false,rally=false,protect=false;
                int slots=B.attackers[live.Count-1], remaining=B.damage[Tier];
                foreach(var x in queue)
                {
                    var role=x.Data.Job;
                    var hurt=live.Where(a=>!a.Bound&&a!=x&&a.HP<a.Max).OrderByDescending(a=>a==roarAlly).ThenByDescending(a=>a.Data.Rank==3).ThenBy(a=>a.HP).FirstOrDefault();
                    var ally=live.Where(a=>!a.Bound&&a!=x).OrderByDescending(a=>a==roarAlly).ThenByDescending(a=>a.Data.Rank==3).ThenBy(a=>a.HP).FirstOrDefault();
                    if(!x.Chained&&!x.NeedsCleanse&&x.Data.Rank==3&&x.Wait==0&&!Quiet(x)&&World>0&&x.Fear<x.Cap&&rng.Next(100)<75*(x.Cap-x.Fear)/x.Cap)
                    {x.Plan=Move.Gather;x.Target=x;continue;}
                    if(!x.Chained&&!x.NeedsCleanse && x.Wait==0&&!Quiet(x) && ally!=null)
                    {
                        if(SupportCaster(x)&&!support&&x.Fear>0)
                        {
                            var poisoned=live.FirstOrDefault(a=>!a.Bound&&a!=x&&a.Poison.Turns>0);
                            if(poisoned!=null){
                                x.Plan=Move.Cleanse;x.Target=poisoned;x.Cost=1;x.Order=7;
                                support=true;continue;
                            }
                            // A ward is paid and visible at planning time. Healing and cleansing take priority.
                            if(hurt==null&&x.Fear>=2&&wardRoll.Next(100)<(roarAlly!=null&&roarAlly!=x?70:35)&&
                                CastWard(x,live.Where(a=>a!=x&&a.WardTier==0&&!a.Done).OrderByDescending(a=>a==roarAlly).ThenByDescending(a=>a.Data.Rank==3).ThenByDescending(a=>a.Bonus).FirstOrDefault()))
                            {support=true;continue;}
                            var striker=live.FirstOrDefault(a=>!a.Bound&&a!=x&&!a.Empowered&&
                                a.Data.Job is Role.Brute or Role.Archer or Role.Skirmisher or Role.Guardian);
                            if(hurt!=null || striker!=null && Round%2==1)
                            {
                                support=true;
                                x.Plan=hurt!=null?Move.Mend:Move.Empower;
                                x.Target=hurt??striker;x.Cost=1;
                                // Apply empowerment after announced attacks so previews stay accurate.
                                if(x.Plan==Move.Empower)x.Order=0;
                                continue;
                            }
                        }
                        if(role==Role.Guardian&&x!=roarAlly&&!protect&&(Round%2==1||ally==roarAlly)&&CanGuard(x,ally)&&
                            (!TwinCaptors||CanCoordinate&&x.Fear>=x.Card.GiftFearCost(FearSpecial.CoveringGuard)))
                        {
                            if(TwinCaptors)
                            {
                                x.Power=FearSpecial.CoveringGuard;
                                x.Cost=x.Card.GiftFearCost(x.Power);
                            }
                            protect=true;x.Plan=Move.Protect;x.Target=ally;continue;
                        }
                        if(role==Role.Commander&&!rally&&ally.Buff==0)
                        {rally=true;x.Plan=Move.Rally;x.Target=ally;continue;}
                        if(!status&&x.Data.Creature==null&&role is Role.Corruptor or Role.Saboteur && x.Fear>0)
                        {status=true;x.Plan=role==Role.Corruptor?Move.Curse:Move.Drain;x.Target=Hero;x.Cost=1;continue;}
                    }
                    if(!x.Chained&&!x.NeedsCleanse&&role==Role.Summoner&&!reinforced&&Foes.Count<4&&!x.Used)
                    {x.Plan=Move.Reinforce;x.Target=x;continue;}
                    if(!x.Chained&&!x.NeedsCleanse&&role==Role.Invoker&&!x.Prepared&&x.Fear>=2&&x.Wait==0&&!Quiet(x))
                    {x.Plan=Move.Prepare;x.Target=x;continue;}
                    if(!x.Chained&&PlanCreatureCall(x,ref status))continue;
                    if(slots==0 || remaining<=0) continue;
                    var targets=Friends.Where(a=>a.Alive&&(a!=Companion||Guardian.Active)).ToList();
                    x.Target=x.Data.Creature=="RoaringLion"?targets.OrderBy(a=>(double)a.HP/a.Max).First():Pair!=null&&escortRandom.Next(100)<Escort.HeroFocusPercent?Hero:role==Role.Archer?targets.OrderBy(a=>a.HP).First():targets[rng.Next(targets.Count)];
                    ConsiderInterruption(x,targets);
                    x.Plan=Move.Strike;
                    x.Strike=rng.Next(1,5)+x.Bonus+(x.Buff>0?1:0);
                    x.Critical=rng.Next(100)<x.Card.GuardCriticalChance;
                    if(x.Data.Creature=="RoaringLion"&&Round==1)x.Strike++;
                    x.Devouring=x.Data.Creature=="RoaringLion"&&x.Target.HP*2<=x.Target.Max;
                    int dmg=2+x.Level/4+(x.Critical?1:0)+(x.Devouring?1:0);
                    x.Ordinary=slots==B.attackers[live.Count-1]?dmg:Scale(dmg,B.secondary);
                    if(!x.Chained&&!x.NeedsCleanse && !major && x.Wait==0&&!Quiet(x))
                    {
                        if(TwinCaptors)
                        {
                            // Pincer replaces a normal strike within the existing round cap.
                            int cost=x.Card.GiftFearCost(FearSpecial.PincerStrike);
                            if(x==Foes[0]&&CanCoordinate&&x.Fear>=cost)
                            {
                                x.Card.TableMove=x.Power=FearSpecial.PincerStrike;
                                x.Cost=cost;
                                dmg+=FearSpecials.StrikeAmount(x.Power);
                            }
                        }
                        else if(x.Data.Creature=="RoaringLion"&&x.Fear>=3&&(Round==1||rng.Next(100)<35)){x.Pouncing=true;x.Cost=3;dmg+=2;}
                        else if(x.Prepared){x.Cost=2;dmg+=3;}
                        else if(x.Card.IsPickpocket&&Book?.HasStolenItem!=true&&
                            (Book?.PilfererEffect??FearSpecial.None)==FearSpecial.None&&rng.Next(100)<35)
                        {
                            var move=x.Card.assignedFear.Where(m=>x.Card.GiftFearCost(m)<=x.Fear).OrderBy(_=>rng.Next()).FirstOrDefault();
                            if(move!=FearSpecial.None){x.Power=move;x.Cost=x.Card.GiftFearCost(move);}
                        }
                        else if(!x.Card.IsPickpocket&&x.Data.Creature==null&&role!=Role.Invoker && rng.Next(100)<(x.Data.Rank==0?MinionSpecialChance(x.Level)+x.Card.VeteranSpecial:50))
                        {
                            // Scripted opponents such as Jacob's Angel Trial have no weapon loadout.
                            var move=x.Card.assignedFear?.FirstOrDefault(m=>IsTableWeapon(m)&&x.Card.GiftFearCost(m)<=x.Fear)??FearSpecial.None;
                            if(move!=FearSpecial.None)
                            {
                                x.Card.TableMove=x.Power=move;x.Cost=x.Card.GiftFearCost(move);
                                dmg=bossDebris(x,move)?4:dmg+FearSpecials.StrikeAmount(move);
                            }
                        }
                        if((Pair!=null||Guardian!=null)&&SweepsParty(x.Power))x.Target=Hero;
                        major=x.Major;
                    }
                    int extra=x.Empowered?2:0;
                    x.Ordinary=Math.Min(remaining,x.Ordinary+extra);
                    x.Damage=Math.Min(remaining,extra+(slots==B.attackers[live.Count-1]?dmg:Scale(dmg,B.secondary)));
                    slots--;remaining-=x.Damage;
                }
#if UNITY_EDITOR
                int attackers=queue.Count(x=>x.Direct);
#endif
                PlanHaste(queue);
#if UNITY_EDITOR
                if(attackers!=queue.Count(x=>x.Direct))throw new InvalidOperationException("Haste changed the strike count");
#endif
                Phase();
            }
            void Phase()
            {
                CheckCaptors();
                if(!Focus.Alive||Focus.InPit)Focus=Living.First(x=>!x.InPit);
                EnforceTaunt();
                foreach(var a in Foes)a.Card.FirstAdvancedSkill=Learned;
                if(Pin?.Alive!=true||Pin.InPit)Pin=null;
                if(Protect==1&&Sword?.Alive!=true)Protect=0;
                NeedQuestion=!Defense||Living.Any(Rescuable)||Pending.Any(x=>x.Direct||x.Plan is Move.Curse or Move.Drain or Move.Taunt or Move.RoaringFear or Move.Haste);
                ReleaseLog();
            }
            internal void Next()
            {
                if(Finished)return;
                if(Siege){ReadSiegePhase();ReleaseLog();return;}
                if(Book?.IsAngelTrial==true){Round++;return;}
                // Retain isolation through the next offensive action, regardless of initiative.
                // A lone remaining captive returns so the encounter cannot stall.
                bool alone=!Living.Any(x=>!x.InPit);
                foreach(var x in Foes.Where(x=>x.InPit&&(alone||offensiveSerial>=x.PitReleaseOffense)))
                    x.PitRound=x.PitReleaseOffense=0;
                if(!First)
                {
                    foreach(var a in Friends.Concat(Foes)){a.Curse=Math.Max(0,a.Curse-1);a.Buff=Math.Max(0,a.Buff-1);}
                    Begin();
                }
                else {First=false;Defense=!Defense;Phase();}
            }
        }
    }
}
