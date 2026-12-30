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
            internal bool CanCall(bool sword)=>Pair==null&&Boxer&&Ready&&!Called&&Faith>=B.aid&&(sword?Sword:Shield)==null;
            internal bool Enhanced(bool sword)=>Faith>=B.aid+1 && Known(sword?AdvancedSkill.PressTheAttack:AdvancedSkill.HoldTheLine);
            internal bool Call(bool sword,bool enhanced=false)
            {
                if(!CanCall(sword)||enhanced&&!Enhanced(sword))return false;
                var unit=Actor(sword?1:2,sword?"Sword":"Shield",Scale(Hero.Max,sword?B.swordHP:B.shieldHP),Level);
                unit.Bonus=sword?B.swordStrike:B.shieldParry;
                unit.Guard=1+unit.Bonus;
                if(sword){Sword=unit;bonusSword=enhanced?1:0;}
                else {Shield=unit;if(enhanced){if(Defense||First)budget++;else bonusCover++;}}
                Friends.Add(unit);Pay(B.aid+(enhanced?1:0));Calls++;Called=true;Ready=false;
                return true;
            }
            void Pay(int n){Faith-=n;Spent+=n;}
            internal const int CastOutCost=6;
            internal int Cost(Skill s)=>Psalmist.Find(s)?.Cost ?? s switch {
                Skill.Counter when Class==H.Psalmist=>3,
                Skill.Team or Skill.Truth=>HeroOccupations.Action(Class,1,Level).Cost,
                Skill.Triple or Skill.Darkness or Skill.Rebuke=>HeroOccupations.Action(Class,2,Level).Cost,
                Skill.Reinforced=>Focus.Card.PowerDefense.Cost,
                Skill.Survey or Skill.Prayer=>HeroOccupations.Action(Class,1,Level).Cost,
                Skill.Expose=>HeroOccupations.Action(Class,2,Level).Cost,Skill.ExposeII=>5,
                Skill.Power=>Book.PowerStrike.Cost,Skill.Disrupt=>Book.Disruption.Cost,
                Skill.Chains=>Judgment.faith,Skill.CastOut=>CastOutCost,Skill.Serpent=>Coil.Cost,Skill.FaultLine=>3,Skill.Fire=>Brimstone.Rules.faith, Skill.Trap or Skill.Flurry or Skill.Cleave=>B.TechniqueCost(s),
                Skill.Light or Skill.Bearer=>1, Skill.Miracle=>12,Skill.Fieldcraft=>HeroOccupations.FieldcraftCost,
                _=>0};
            internal string Label(Skill s)=>Psalmist.Find(s)?.Name ?? s switch {
                Skill.Parry when Class==H.Psalmist=>"Discord",Skill.Dodge when Class==H.Psalmist=>"Graceful Dodge",
                Skill.Counter when Class==H.Psalmist=>"Refrain",
                Skill.Attack when Class==H.Psalmist=>"Resonance",
                Skill.Reinforced=>Focus.Card.PowerDefense.Name,Skill.Block when Class==H.Minister=>"Take hit",
                Skill.Team=>"Team Up",Skill.Triple=>"Triple Team Up",Skill.Truth=>"Sword of Truth",Skill.Light=>"Shield of Faith",
                Skill.Chains=>"Chains of Judgment",Skill.CastOut=>"Cast Out",Skill.Serpent=>"White Serpent",Skill.Fire=>"Call Fire Down",Skill.Rebuke=>"Scriptural Rebuke",Skill.Darkness=>"Rebuke Darkness",
                Skill.Bearer=>"Shield Bearer",Skill.Parry when Class==H.Archaeologist=>"Disarm",
                Skill.Survey or Skill.Prayer=>HeroOccupations.Action(Class,1,Level).Name,
                Skill.Expose=>"Expose Weakness",Skill.ExposeII=>"Expose Weakness II",
                Skill.Power=>Book.PowerStrike.Name,Skill.Disrupt=>Book.Disruption.Name,
                Skill.FaultLine=>"Fault Line",Skill.Drive=>"Driving Strike",Skill.Offer=>"Offering",Skill.Throw=>"Improvised Weapon",
                Skill.Miracle=>"Working of Miracles",_=>s.ToString()};
            internal IEnumerable<Skill> Options()
            {
                if(Book?.IsAngelTrial==true){yield return Skill.Attack;yield break;}
                if(performance!=null&&!Defense)
                {
                    yield return Skill.Attack;
                    foreach(var song in Psalmist.Songs)
                        if(SongReason(song.Id)==null)yield return song.Id;
                    yield break;
                }
                if(Siege&&Defense)
                {
                    yield return Skill.Block;
                    if(Book.CanTableClassReaction)
                    {
                        if(Class==H.Minister)yield return Skill.Light;
                        if(Class==H.BibleScholar)yield return Skill.Rebuke;
                        if(Class==H.ProdigalSon)yield return Skill.Bearer;
                    }
                    yield break;
                }
                if(Book!=null)
                {
                    if(Class==H.BibleScholar)
                    {
                        if(!Defense&&SerpentWait==0)yield return Skill.Serpent;
                        if(!Defense)yield return Skill.Rebuke;
                    }
                    if(!Defense)
                    {
                        if(Class==H.Minister)yield return Skill.Prayer;
                        if(Class==H.Archaeologist)
                        {
                            yield return Skill.Survey;yield return Skill.Expose;
                            if(HasExpose&&Book.Readied)yield return Skill.ExposeII;
                        }
                        if(HasPower&&ReadyPower)yield return Skill.Power;
                        if(HasDisrupt&&Focus.Fear>0)yield return Skill.Disrupt;
                        if(Book.CanArmAdvanced(AdvancedSkill.DrivingStrike))yield return Skill.Drive;
                        if(Book.CanArmAdvanced(AdvancedSkill.Offering))yield return Skill.Offer;
                        if(Book.CanArmAdvanced(AdvancedSkill.ImprovisedWeapon))yield return Skill.Throw;
                    }
                }
                if(!Defense)
                {
                    yield return Skill.Attack;
                    if(Known(AdvancedSkill.FaultLine)&&Focus.Data.Rank<3&&!Usage.ContainsKey(Skill.FaultLine))
                        yield return Skill.FaultLine;
                    if(Class==H.FutureWarrior){yield return Skill.Truth;yield return Skill.Cleave;}
                    if(Class==H.BibleScholar&&ChainReason()==null)yield return Skill.Chains;
                    if(Class==H.BibleScholar&&Level>=4&&FireWait==0)yield return Skill.Fire;
                    if(Class==H.Minister&&CastWait==0&&CanBind(OffensiveTarget(Focus)))yield return Skill.CastOut;
                    if(Class==H.Minister&&(Book!=null||Level>=2&&Living.Any(a=>a.Dark)||Level>=5&&Living.Count(a=>!a.InPit)>=3))yield return Skill.Darkness;
                    if(Class==H.Archaeologist&&!LogArmed&&LogWait==0&&Living.Any(x=>!x.InPit))yield return Skill.Trap;
                    if(Boxer)
                    {
                        if(!Foes.Any(x=>x.Data.Rank==3))yield return Skill.Flurry;
                        if(Level>=2&&Sword?.Alive==true&&Sword.Stun==0)
                        {
                            yield return Skill.Team;
                            if(Level>=4&&Shield?.Alive==true&&Shield.Stun==0&&!spentBash)yield return Skill.Triple;
                        }
                    }
                    yield break;
                }
                yield return Skill.Block;
                if(Pending.Any(x=>x.Direct&&x.Card.CanTableDodge))yield return Skill.Dodge;
                bool direct=Focus.Pending&&Focus.Direct&&Focus.Target==Hero;
                if(direct&&Focus.Card.CanTableParry&&!Focus.Prepared)yield return Skill.Parry;
                if(Level>=Focus.Card.PowerDefenseLevel&&(Class is not (H.ProdigalSon or H.Archaeologist)||direct&&Focus.Card.CanTableParry&&!Focus.Prepared))
                    yield return Skill.Reinforced;
                if(direct&&!(Watch==Command.Line&&Protect==Hero.Id))yield return Skill.Counter;
                if(direct&&Boxer&&Shield==null)yield return Skill.Bearer;
                if(Class==H.Minister)yield return Skill.Light;
                if(Class==H.Archaeologist&&!HasField&&RebuildIn==0)yield return Skill.Fieldcraft;
                if(Class==H.BibleScholar&&Focus.Pending&&Focus.Cost>0&&(Focus.Power==FearSpecial.None||FearSpecials.CanInterrupt(Focus.Power)))yield return Skill.Rebuke;
                if(Book==null&&Gift==SpiritGift.WorkingOfMiracles&&!MiracleUsed&&direct)yield return Skill.Miracle;
            }
            internal Unit Second,Objective;
            internal IEnumerable<Unit> Targets(Aim mode,Unit target,Unit other=null)
            {
                var live=Living.Where(x=>!x.InPit).ToArray();
                return mode switch {
                    Aim.All=>live, Aim.Self=>new[]{Hero},Aim.Allies=>Friends.Where(x=>x.Alive&&(x!=Companion||Guardian.Active)),
                    Aim.Ally=>Friends.Where(x=>x.Alive&&x==target&&(x!=Companion||Guardian.Active)),
                    Aim.Objective=>new[]{Objective}.Where(x=>x?.Alive==true),
                    Aim.Random=>live.Length==0?live:new[]{live[rng.Next(live.Length)]},
                    Aim.Selected=>live.Where(x=>x==target||x==other),
                    Aim.Adjacent=>new[]{target,live.FirstOrDefault(x=>x.Id==target.Id+1)??live.FirstOrDefault(x=>x.Id==target.Id-1)}.Where(x=>x?.Alive==true&&!x.InPit),
                    _=>live.Where(x=>x==target)};
            }
            IEnumerable<Unit> RebukeTargets()
            {
                var active=Living.Where(x=>!x.InPit).ToArray();
                var dark=active.Where(x=>x.Dark).ToArray();
                if(dark.Length>0)return dark;
                var primary=OffensiveTarget(Focus);
                if(primary==null)return Array.Empty<Unit>();
                if(Level<5||active.Length<3)return new[]{primary};
                // Stable formation order breaks ties. Preview and resolution consume no RNG.
                var other=active.Where(x=>x!=primary).OrderBy(x=>x.HP).First();
                return new[]{primary,other};
            }
            internal int FaithShieldPool(int tier)=>2+(tier+1)/2+TrainingAt(Level);
            internal IEnumerable<Unit> Affected(Skill s)=>s switch {
                Skill.Chains=>ChainTargets(),Skill.CastOut=>CastTargets(),
                Skill.Refuge or Skill.Midnight or Skill.Chorus=>Targets(Aim.Self,Hero),
                Skill.Finale or Skill.JudgmentSong or Skill.Restoration or Skill.Jericho or Skill.Moses or Skill.Breath=>Targets(Aim.All,Focus),
                Skill.Cleave=>Targets(Aim.Adjacent,Focus),
                Skill.Fire=>Targets(Aim.All,Focus),Skill.Darkness=>RebukeTargets(),
                Skill.Trap=>Living.Where(x=>!x.InPit),
                Skill.Flurry=>Targets(Aim.Selected,Focus,Second),
                _=>Targets(Aim.Single,Focus)};
            internal int Strike(int v,Skill s)=>v+TrainingAt(Level)+(Book?.BlessedAttacks==true?1:0)+(SpearReady(s)?2:0)+(s==Skill.Power?3:0)+(s is Skill.Team or Skill.Triple?B.comboStrike:0);
            internal int SwordDamage=>Pair!=null?AllyPower(Level):Math.Max(1,(2*(AllyPower(Level)-1)*B.swordDamage+99)/100);
            int Damage(Unit x,int strike,int weapon,int bonus=0,int lowered=0,bool pierce=false)
            {
                int guard=Math.Max(1,x.Guard-lowered);
                return strike<guard&&!pierce?0:Math.Max(0,weapon*(strike>=2*guard?2:1)+bonus-(pierce?0:x.Soak));
            }
            bool TruthStrike(Skill skill)=>Class==H.FutureWarrior && skill is (Skill.Truth or Skill.Power);
            // A +2 weapon can bridge one point of armored Guard. Never promote a hit to a critical.
            bool ArmorEdge(Unit x,Skill skill,int tier)=>Weapon>=2&&tier>=2&&x.Soak>0&&skill is (Skill.Attack or Skill.Cleave);
            int GuardStrike(Unit x,Skill skill,int tier,int strike)
            {
                if(TruthStrike(skill))return Math.Max(strike,x.Guard);
                return strike+1==x.Guard&&ArmorEdge(x,skill,tier)?strike+1:strike;
            }
            int WeaponHit(Unit x,Skill skill,int tier,int strike,int weapon,int bonus,bool spear)
            {
                // The reliable bonus scales with the question. Keep the normal weapon roll separate.
                if(ArmorEdge(x,skill,tier)&&strike<2*x.Guard)bonus+=tier==2?1:2;
                return Damage(x,GuardStrike(x,skill,tier,strike),weapon,bonus,
                    pierce:spear||skill==Skill.Power&&Class==H.FutureWarrior);
            }
            internal int Preview(Unit x,Skill s,int v)=>s==Skill.Throw?(SpearReady(s)||Strike(v,s)>=x.Guard+x.Card.ProjectileGuard?3:0):s==Skill.Serpent?SnakePreview(x,v).Direct:s==Skill.Fire?FirePreview(x,v):WeaponHit(x,s,v,Strike(v,s),BaseDamage,
                s==Skill.Truth?HeroOccupations.ActionDamageBonus(Class,1,Level):s==Skill.Power&&Class==H.FutureWarrior?v+3:s==Skill.Darkness?2:0,SpearReady(s));
            void Log(Unit a,Unit b,string text,Cue cue=Cue.None)=>Events.Add((a,b,text,cue,b.HP,a.Fear,Faith));
            void Cancel(Unit x)
            {
                if(TwinCaptors)captorInterrupted=true;
                if(x.Pending&&x.Plan!=Move.Hold)Interrupted++;
                x.Done=true;x.Prepared=false;
            }
            int Hit(Unit a,Unit x,int amount,string caption,bool cover=true,Cue cue=Cue.Attack,bool bypassProtection=false)
            {
                if(!x.Alive||x.InPit)return 0;
                bool checkProtection=!bypassProtection&&!(SpearAction&&a==Hero);
                if(checkProtection&&cover&&(!TwinCaptors||CanCoordinate)&&x.ProtectedBy?.Alive==true&&!x.ProtectedBy.InPit&&!x.ProtectedBy.Chained&&amount>0)
                {
                    var g=x.ProtectedBy;x.ProtectedBy=null;
                    int n=Math.Min(2,Math.Min(g.HP,amount));Covered+=n;amount-=n;
                    Hit(g,g,n,"Cover",false,Cue.Guard);
                }
                if(checkProtection&&amount>0&&x.WardTier>0)
                {
                    int remaining=Math.Max(1,(amount*(4-x.WardTier)+2)/4);
                    caption+=$" · Dark Shield −{amount-remaining} · hit";
                    amount=remaining;x.WardRounds=x.WardTier=0;WardsBroken++;
                }
                if(x.Card?.GroveSpirit==true&&Book?.BlessedAttacks!=true&&Class!=H.Minister&&
                    !(a==Hero&&(groveBlessedAction||SpearAction)))amount=(amount+1)/2;
                if(x==Hero&&a.Data!=null&&amount>=x.HP&&Faith>=6&&Book?.ItemsDisabled==false&&Book.LethalTreasure?.Invoke()==true)
                {
                    Pay(6);
                    amount=x.HP-1;
                    caption+=" · Scarlet Cord";
                }
                int dealt=Math.Min(amount,x.HP);
                if(dealt==x.HP)Cancel(x);
                x.HP-=dealt;
                if(!x.Alive&&x.AngelicBinding>0)SyncChains();
                Log(a,x,caption+(dealt>0?" −"+dealt:" · 0")+(x.Alive?"":" · Fallen"),cue);
                if(x==Hero&&a.Data!=null&&dealt>0&&x.Alive)Emergency(a,dealt);
                if(a==Hero&&dealt>0&&x.Alive)aidHit=true;
                if(a==Sword)SwordHits+=dealt;
                if(a==Shield&&a!=x)BashHits+=dealt;
                return dealt;
            }
            internal int PitChance(int tier)
            {
                if(Focus.Data.Rank>=3)return 0;
                int resistance=Focus.Data.Job switch {
                    Role.Guardian or Role.Brute=>10, Role.Skirmisher or Role.Commander=>5,
                    Role.Mender or Role.Corruptor or Role.Invoker=>-5, _=>0 };
                return Math.Clamp(25+15*tier+3*(Level-Focus.Level)-resistance-5*Focus.Data.Rank,10,95);
            }
            void Offense(Skill s,int v,bool correct)
            {
                if(s==Skill.Chains){CastJudgment(v,correct);return;}
                if(s==Skill.CastOut){Banish(v,correct);return;}
                if(s==Skill.Trap){SetLog(v,correct);return;}
                if(s==Skill.Serpent){Constrict(v,correct);return;}
                if(s==Skill.Fire){InvokeFire(v,correct);return;}
                if(s==Skill.FaultLine)
                {
                    if(correct)
                    {
                        int recovered=Math.Min(MaxFaith-Faith,Math.Max(0,v-1-(Hero.Curse>0?1:0)));
                        Faith+=recovered;Recovered+=recovered;
                    }
                    int chance=PitChance(v);
                    if(!correct||rng.Next(100)>=chance)
                    {
                        Log(Hero,Focus,correct?$"Evaded Fault Line ({chance}%)":"Fault Line missed",Cue.PitMiss);
                        return;
                    }
                    Cancel(Focus);
                    Focus.PitRound=Round;
                    Focus.PitReleaseOffense=offensiveSerial+1;
                    Focus.ProtectedBy=null;
                    foreach(var ally in Foes.Where(x=>x.ProtectedBy==Focus))ally.ProtectedBy=null;
                    Log(Hero,Focus,$"Fell into pit ({chance}%) · isolated through your next offensive turn",Cue.Pit);
                    return;
                }
                if(!correct&&s==Skill.Drive)Hit(Focus,Hero,1,"Driving risk");
                if(s==Skill.Prayer)
                {
                    if(!correct){Log(Hero,Hero,"Prayer failed");return;}
                    int heal=Math.Min(Hero.Max-Hero.HP,HeroOccupations.HealingPrayerRecovery(Level,Hero.Max,v));
                    Hero.HP+=heal;
                    int restored=Math.Min(MaxFaith-Faith,Math.Max(0,v-1-(Hero.Curse>0?1:0)));
                    Faith+=restored;Recovered+=restored;
                    Log(Hero,Hero,$"Healing Prayer +{heal} HP",Cue.Rescue);
                    return;
                }
                bool team=s is Skill.Team or Skill.Triple;
                if(Pair!=null&&(team||!correct))spentBash=false;
                if(team)Combos++;
                if(s==Skill.Triple)LostCover=true;
                if(!correct){Log(Hero,Focus,"Miss",Cue.Swing);if((Pair==null||team)&&Sword?.Alive==true&&(!Hold||team))Log(Sword,team?Focus:Pin??Focus,"Miss",Cue.Swing);return;}
                int weapon=BaseDamage+(rng.Next(100)<UpgradeChance(Level,Faith)?Weapon:0);
                if(Book?.stoneReady==true){weapon+=2;Book.stoneReady=false;}
                int strike=Strike(v,s),lower=0;
                if(s==Skill.Triple)
                {
                    int bash=GroupHit(Focus,v+B.comboStrike,1,strike>=2*Focus.Guard);
                    if(Hit(Shield,Focus,bash,"Bash",cue:Cue.Shield)>0)lower=1;
                }
                int angel=0;
                if(team&&Focus.Alive)
                {
                    angel=GroupHit(Focus,v+Sword.Bonus+B.comboStrike,SwordDamage,strike>=2*Focus.Guard,bonusSword,lower);
                    Hit(Sword,Focus,angel,"Descending blade");bonusSword=0;
                }
                int reward=Math.Max(0,v-1-(Hero.Curse>0?1:0));
                int ability=AbilityBonus(s,v,ref reward);
                var affected=w==null?Affected(s).ToArray():LabTargets();
                if(chainShot!=null&&w.act==Act.Ball)chainShot.formation=affected;
                foreach(var x in affected)
                {
                    int extra=s==Skill.Darkness?2:s==Skill.Truth?HeroOccupations.ActionDamageBonus(Class,1,Level):0;
                    int n=team&&!SpearAction?GroupHit(x,strike,weapon,strike>=2*Focus.Guard,extra,lower):WeaponHit(x,s,v,strike,weapon,extra,SpearAction);
                    if(s is Skill.Expose or Skill.ExposeII)n=Math.Max(0,weapon*(strike>=2*x.Guard?2:1)+(s==Skill.Expose?2:4)-(SpearAction?0:x.Soak));
                    if(s==Skill.Power&&Class!=H.FutureWarrior&&strike>=x.Guard)n=Math.Max(0,weapon*(strike>=2*x.Guard?2:1)+ability-(SpearAction||Class is H.Archaeologist or H.ProdigalSon?0:x.Soak));
                    else if(n>0&&x==Focus)n+=ability;
                    if(s==Skill.Throw)n=Preview(x,s,v);
                    if(s==Skill.Flurry&&affected.Length==1)n+=Damage(x,strike,1,pierce:SpearAction);
                    if(performance!=null&&s==Skill.Attack&&n>0)n+=ResonanceBonus;
                    if(s==Skill.Team&&angel>0&&n>0)n+=Scale(n+angel,B.teamBonus);
                    if(w!=null&&w.act==Act.Call&&pullFailed){Log(Hero,x,"Hook missed",Cue.Swing);continue;}
                    ChainContact contact=null;
                    if(chainShot!=null && x.Alive){
                        contact=new ChainContact{target=x,primary=x==Focus,remaining=x.HP,cover=x.ProtectedBy,
                            coverRemaining=x.ProtectedBy?.HP??0,guardLowered=w.act==Act.Ball&&w.links>=3&&x.Guard>1,
                            guarded=strike<ChainGuard(x)};
                        chainShot.contacts.Add(contact);
                    }
                    if(w!=null)n=LabDamage(x,v,strike,weapon);
                    if(w!=null&&w.act==Act.Call&&n<=0){Log(Hero,x,"Guarded",Cue.Swing);continue;}
                    if(!SpearAction&&!TruthStrike(s)&&x.Evade&&strike<2*x.Guard){if(contact!=null)contact.evaded=true;Log(Hero,x,"Evaded",Cue.Swing);continue;}
                    if(n>0&&Book!=null)
                    {
                        if(Book.ScholarScan&&Scanned==x&&Book.ScanActive)n=(3*n+1)/2;
                        if(Book.TableDoubleStrikePrimed&&rng.Next(100)<Book.HeroChance("DoubleStrike",HeroOccupations.DoubleStrikeChance))n*=2;
                        if(Book.interpretation==3)Book.interpretation=0;
                    }
                    if(s==Skill.Cleave&&strike>=2*x.Guard)CleaveCritical.Add(x);
                    if(w!=null)n=Bonus(x,n);
                    bool landed=Hit(Hero,x,n,team?"Finisher":Label(s),cue:s==Skill.Truth?Cue.Cast:Cue.Attack,
                        bypassProtection:s==Skill.Power&&Class==H.FutureWarrior)>0;
                    if(contact!=null){
                        contact.damage=contact.remaining-x.HP;
                        contact.remaining=x.HP;
                        if(contact.cover!=null){
                            contact.covered=contact.coverRemaining-contact.cover.HP;
                            contact.coverRemaining=contact.cover.HP;
                        }
                    }
                    if(x.Alive&&x.Pending&&x.Plan is Move.Taunt or Move.Haste&&v>=(int)x.Card.FearCounterTier+1){
                        Cancel(x);Log(Hero,x,x.Plan==Move.Haste?"Haste interrupted":"Provoking Roar interrupted",Cue.Rebuke);
                    }
                    if(w!=null&&landed){ApplyCharge(x);LabLanded(x,v);}
                    if(landed&&x.Alive)
                    {
                        if(w==null&&performance==null&&!team&&s is Skill.Attack or Skill.Flurry or Skill.Disrupt or Skill.Drive or Skill.Rebuke)
                            Contact(Hero,x);
                        if(s==Skill.Disrupt)x.Fear=Math.Max(0,x.Fear-2);
                        if(!Siege&&x==Focus&&(s==Skill.Throw||KnowsDouble&&Level>=6&&Book?.Readied==true))
                        {FollowTarget=x;ThrowFollow=s==Skill.Throw;FollowDamage=ThrowFollow?Damage(x,strike,weapon):n;}
                        if(s==Skill.Trap)
                        {
                            if(!x.Done)Cancel(x);else x.Stun=1;
                        }
                        else if(x.Prepared||x.Plan==Move.Prepare){Cancel(x);x.Wait=2;Log(Hero,x,"Interrupted");}
                    }
                }
                if(Pair!=null){if(!team)CompanionsAttack(v,correct);}
                else if(!team&&Sword?.Alive==true&&!Hold)
                {
                    var t=OffensiveTarget(Pin??Focus);
                    // The hero may have defeated the last eligible foe.
                    if(t?.Alive==true){Independent(Sword,t,v,SwordDamage,bonusSword,"Sword");bonusSword=0;}
                }
                int gain=Book?.JosephWard==true?0:Math.Min(MaxFaith-Faith,reward);
                Faith+=gain;Recovered+=gain;
            }
            internal readonly System.Collections.Generic.HashSet<Unit> CleaveCritical=new();
            bool resurrectionAttempted;
            internal TreasureInventory Pack=new();
            void IncomingHit(Unit x,Skill s,int v,bool correct,ref int pool)
            {
                if(HasField && x.Target==Hero && Divert(x,correct&&s==Skill.Block,rng.Next(100)))
                {
                    Targeted++;
                    if(!correct)x.Fear=Math.Min(x.Cap,x.Fear+1);
                    return;
                }
                var t=x.Target;
                if(t!=Hero)Targeted++;
                var c=x.Card;
                bool melee=c.IncomingAttackKind==TableAttackKind.Melee;
                int pressure=melee?Pressure(t,x):0;
                if(pressure>0){PressuredAttacks++;PressurePoints+=pressure;}
                c.EnemyStrike=x.Strike+pressure-(WarningOn&&correct?1:0);c.IncomingWeapon=x.Damage;
                bool chosen=x==Focus,parry=chosen&&(s==Skill.Parry||s==Skill.Reinforced&&Class is H.ProdigalSon or H.Archaeologist),counter=chosen&&s==Skill.Counter;
                bool dodge=s==Skill.Dodge&&c.CanTableDodge;
                int n=t==Hero?c.BasicBlockLoss(v,correct,dodge):DefenseLoss(c.EnemyStrike,x.Damage,v+(t==Shield?Shield.Bonus:0),correct,false,0);
                int caughtHere=Math.Max(0,x.Damage-n);
                bool covered=Pair==null&&!LostCover&&Shield?.Alive==true&&t!=Shield&&t.Id==Protect&&budget>0;
                if(correct&&c.IncomingAttackKind==TableAttackKind.Projectile&&
                    (t==Shield||t==Companion||covered||chosen&&s==Skill.Bearer))
                    n=RangedLoss(Class,c.EnemyStrike,x.Damage,v,true);
                if(t!=Hero&&t!=Companion&&Level>=10)n=Math.Max(0,n-1);
                bool wave=(Pair!=null||Guardian!=null)&&SweepsParty(x.Power)&&x.Damage>0;
                if(wave){
                    var area=Waves[x]=ResolveWave(x,x.Power,v,correct,counter);
                    if(area.Shared){
                        if(!correct)x.Fear=Math.Min(x.Cap,x.Fear+1);
                        return;
                    }
                }
                else if(EscortDefense(x,t,v,correct,melee,counter))return;
                if(bulwark)n=Math.Max(0,n-2);
                if(counter)n=x.Damage;
                if(parry)
                {
                    c.poweredDefense=s==Skill.Reinforced;
                    n=correct&&!c.Disarming?Math.Max(1,x.Damage-c.ParryProtection):x.Damage;
                    if(correct&&rng.Next(100)<c.ReactionChance)
                    {
                        if(c.Disarming)n=Math.Min(n,2+x.Level/4);
                        else Hit(Hero,x,c.ParryWeaponDamage-(c.poweredDefense?1:0),"Riposte");
                        Initiative.BankParry(v);
                    }
                }
                if(t==Hero)
                {
                    if(s is Skill.Light or Skill.Reinforced||chosen&&s==Skill.Bearer)
                    {
                        int saved=Math.Min(n,pool);pool-=saved;n-=saved;
                    }
                    if(chosen&&s==Skill.Miracle&&correct&&n>0){Hit(Hero,x,n,"Miracle");n=0;}
                }
                var cue=Cue.Attack;
                if(n<x.Damage && !counter)
                {
                    if(t==Shield || chosen&&s==Skill.Bearer)cue=Cue.Shield;
                    else if(parry)cue=Cue.Parry;
                    else if(t==Hero && !dodge && (Class!=H.Minister || s==Skill.Light))cue=Cue.Block;
                }
                if(t==Hero&&Guardian?.Active==true&&Guardian.Shelter)n=Math.Max(0,n-2);
                if(!wave&&GuardianHit(x,t,n,v,correct))return;
                if(Pair==null&&n>0&&!LostCover&&Shield?.Alive==true&&t!=Shield&&t.Id==Protect&&budget>0)
                {
                    int saved=Math.Min(Shield.HP,Math.Min(budget,n));
                    n-=saved;budget-=saved;Intercepted+=saved;
                    Hit(Shield,Shield,saved,"Intercept",false,Cue.Shield);
                }
                // Each distinct melee attacker occupies the defense even when fully blocked.
                // Decoy/escort/guardian diversions returned above; armor does not affect pressure.
                if(melee)Contact(x,t);
                if(t==Hero)
                {
                    if(Book!=null)
                    {
                        if(Class==H.FutureWarrior&&correct&&!dodge&&!counter&&n<x.Damage&&Known(AdvancedSkill.Riposte))
                            Book.NoteShieldBlock(x.Damage-n,rng.Next(100));
                        n=Book.ApplyTacticalTreasureProtection(n);
                    }
                    n=Shelter(n); if(w!=null)n=Mitigate(x,n,caughtHere,correct);
                    n-=AbsorbArmor(n,ChestResistance.None);
                    if(n>0&&Book?.miracleActive==true)
                    {
                        Book.miracleActive=false;MiracleUsed=true;
                        Hit(Hero,x,n,"Miracle");n=0;
                    }
                    if(Guardian?.Rescue(n,Hero.HP)==true){n=Hero.HP-1;SyncGuardian();Log(Companion,Hero,"Heaven’s Intervention",Cue.Rescue);}
                    else if(n>=Hero.HP&&ArmedIntervention)
                    {
                        Book.InterventionActive=false;Book.interventionUsed=Revived=true;n=Hero.HP-1;
                        Log(Hero,Hero,"Divine Intervention",Cue.Rescue);
                    }
                    else if(n>=Hero.HP&&Boxer&&Level==15&&B.faithfulServants&&!Servants&&Sword?.Alive==true&&Shield?.Alive==true&&Sword.Stun==0&&Shield.Stun==0)
                    {
                        Servants=true;n=Hero.HP-1;Log(Shield,Hero,"Faithful Servants · Psalm 91:11");
                        Hit(Sword,x,SwordDamage,"Retaliate");Sword.HP=Shield.HP=0;
                    }
                    else if(n>=Hero.HP&&Class==H.Minister&&!Revived&&Faith>=HeroOccupations.InterventionCost)
                    {Pay(HeroOccupations.InterventionCost);Revived=true;n=Hero.HP-1;Log(Hero,Hero,"Divine Intervention",Cue.Rescue);}
                    roundDamage+=n;
                }
                if(t==Hero&&n>=t.HP&&Class==H.Minister&&Level>=6&&!resurrectionAttempted)
                {
                    resurrectionAttempted=true;
                    if(rng.Next(100)<c.HeroChance("Resurrection",Pack.ResurrectionChance(Gift),learned:6,cap:100))
                    {
                        Pack.LoseInventory();Faith=0;t.HP=t.Max;n=0;Log(Hero,Hero,"Resurrection",Cue.Rescue);
                    }
                }
                int landed=Hit(x,t,n,(pressure>0?$"Outnumbered +{pressure} · ":"")+(x.Data.Creature!=null?CreatureStrike(x):x.Major && x.Power!=FearSpecial.None ? FearSpecials.Name(x.Power) : x.Card.EnemyUsesRangedWeapon?"Shot":"Strike"),cue:cue);
                if(w!=null&&t==Hero)AfterHit(x,landed,correct);

                if(t==Hero&&landed>0&&x.Card.IsPickpocket&&Book?.CanPilfererDisrupt(x.Power)==true&&!Book.RejectStatus&&Hero.Alive)
                    Book.PilfererEffect=x.Power;
                if(counter&&correct&&Hero.Alive)Hit(Hero,x,Damage(x,v+TrainingAt(Level),BaseDamage),"Counter");
                if(!correct)x.Fear=Math.Min(x.Cap,x.Fear+1);
            }
            void Enemies(Skill s,int v,bool correct)
            {
                int pool=!correct?0:s==Skill.Light?FaithShieldPool(v):s==Skill.Bearer?2:0;
                if(s==Skill.Reinforced)
                {
                    if(correct)pool=Focus.Card.PowerProtection(v);
                    if(Class==H.FutureWarrior)Delay=5;
                }
                if(s==Skill.Fieldcraft&&!HasField&&RebuildIn==0){Decoy.HP=Decoy.Max;deployedRound=Round;}
                if(s==Skill.Miracle)MiracleUsed=true;
                GuardVolley();
                PoisonFormation();
                BurnFormation();
                foreach(var x in Foes.Where(a=>a.Scheduled).OrderByDescending(a=>a.Order).ToArray())
                {
                    if(!Hero.Alive)break;
                    CheckCaptors();
                    if(!x.Scheduled)continue;
                    if(x.NeedsCleanse || (TwinCaptors||x.Data.Creature!=null)&&x.Fear<x.Cost || x.Fear<x.Cost && x.Plan is Move.Mend or Move.Cleanse or Move.Empower or Move.Taunt or Move.Haste)
                    {Cancel(x);continue;}
                    if(x.Chained){SkipChainedAction(x);continue;}
                    if(s==Skill.Rebuke&&correct&&x==Focus&&rng.Next(100)<x.Card.RebukeChance)
                    {
                        Rebuke=RebukeResult.Interrupted;
                        if(!x.Direct){Cancel(x);Log(Hero,x,"Rebuked",Cue.Rebuke);continue;}
                        x.Damage=Math.Min(x.Damage,x.Ordinary);x.Power=x.Card.TableMove=FearSpecial.None;
                        x.Cost=0;x.Prepared=x.Pouncing=false;Interrupted++;Log(Hero,x,"Rebuked",Cue.Rebuke);
                    }
                    x.Done=true;x.Fear-=x.Cost;
                    if(x.Cost>0)x.Wait=3;
                    Actions++;
                    var t=x.Target;
                    switch(x.Plan)
                    {
                        case Move.Croak:case Move.RoaringFear:ResolveCreatureCall(x,correct);break;
                        case Move.Strike:
                            x.Empowered=false;IncomingHit(x,s,v,correct,ref pool);x.Prepared=false;
                            if(Waves.TryGetValue(x,out var wave)&&wave.Saves.Count>0)
                                Log(x,Hero,wave.Summary,Cue.Wave);
                            break;
                        case Move.Cleanse:
                            if(t.Chained){t.AngelicBinding=0;SyncChains();Log(x,t,"Chains removed",Cue.Support);break;}
                            if(!t.NeedsCleanse&&t.Poison.Turns>0){
                                t.Poison.Turns=0;Log(x,t,"Poison removed",Cue.Support);break;
                            }
                            t.NeedsCleanse=false;t.Stun=0;t.StunPose=false;
                            Log(x,t,"Stun removed",Cue.Support);break;
                        case Move.Empower:
                            t.Empowered=true;Log(x,t,"Dark Empowerment +2",Cue.Support);break;
                        case Move.Mend:
                            int heal=Math.Min(3,t.Max-t.HP);t.HP+=heal;Healing+=heal;Log(x,t,"Heal Other +"+heal,Cue.Support);break;
                        case Move.Haste:
                            if(FearImmune||Book?.RejectStatus==true||correct&&v>=(int)x.Card.FearCounterTier+1)
                                Log(x,x,"Haste resisted",Cue.Support);
                            else
                            {
                                Initiative.BankHaste();
                                Log(x,x,$"Haste +1 for round {Initiative.NextRoll}",Cue.Support);
                            }
                            break;
                        case Move.Taunt:
                            roarReady[x]=Round+RoarCooldown;
                            if(FearImmune||Book?.RejectStatus==true||correct&&v>=(int)x.Card.FearCounterTier+1)
                                Log(x,Hero,"Provoking Roar resisted",Cue.Taunt);
                            else if(ApplyRoar(x))Log(x,Hero,"Provoking Roar - Taunted for 2 offensive turns",Cue.Taunt);
                            else Log(x,Hero,"Provoking Roar - Immune",Cue.Taunt);
                            break;
                        case Move.Protect:if(CanGuard(x,t)){t.ProtectedBy=x;Log(x,t,TwinCaptors?"Covering Guard":"Covered",Cue.Support);}break;
                        case Move.Prepare:x.Prepared=true;Log(x,x,"Gathering",Cue.Charge);break;
                        case Move.Rally:t.Buff=2;Log(x,t,"Rally +1",Cue.Support);break;
                        case Move.Reinforce:
                            if(!reinforced&&Foes.Count<4){reinforced=x.Used=true;Log(x,Spawn(new Spec(x.Data.Type,x.Level,0,Role.Brute)),"Reinforcement",Cue.Support);}
                            break;
                        case Move.Curse:
                            bool resisted=correct||Book?.RejectStatus==true;
                            resisted|=FearImmune;
                            if(!resisted)t.Curse=2;
                            Log(x,t,x.Data.Creature!=null?(resisted?"Unclean Influence resisted":"Unclean Influence · −1 Faith recovery"):
                                resisted?"Resisted":"Curse −1 Faith gain",x.Data.Creature!=null?Cue.Creature:Cue.None);
                            break;
                        case Move.Drain:if(!correct&&!FearImmune&&Faith>0)Faith--;Log(x,t,correct||FearImmune?"Resisted":"Sabotage");break;
                    }
                }
                LostCover=false;
                Incoming+=roundDamage;Worst=Math.Max(Worst,roundDamage);
            }
            internal int DefenseFaithEarned { get; private set; }
            internal bool DefenseRewardEnabled=>DefensiveIncome&&!chainOnly&&Defense&&NeedQuestion&&Hero.Curse==0&&
                Book?.JosephWard!=true&&Book?.EarnCombatFaith!=false;

            internal void Resolve(Skill s,int v,bool correct)
            {
                // Automatic phases also pass correct=true. Count actual questions, including Siege.
                // Check suppression before a hit can consume the coat, and capacity after payment.
                DefenseFaithEarned=0;
                bool eligible=correct&&DefenseRewardEnabled;
                int before=Questions;
                bool closesRound=!First||Book?.IsAngelTrial==true;
                ResolveAction(s,v,correct);
                ArmorPhase(Questions!=before,correct,closesRound);
                if(!eligible||Questions==before||!Hero.Alive||Faith>=MaxFaith)return;
                DefenseFaithEarned=1;
                Faith++;
                Recovered++;
                if(Book!=null)Book.Faith=Faith;
                Report="Defense +1 Faith  ·  "+Report;
            }

            void ResolveAction(Skill s,int v,bool correct)
            {
                if(Siege&&Defense){ResolveSiegeDefense(s,v,correct);return;}
                if(Book?.IsAngelTrial==true)
                {
                    Events.Clear();
                    if(!Book.TryResolveQuestion(correct,(QuestionDifficulty)(v-1),Board))return;
                    Questions++;
                    Hero.HP=Book.WarriorHealth;Faith=Book.Faith;
                    Focus.HP=Book.EnemyHealth;
                    Finished=Won=Book.Turn==BattleTurn.Victory;
                    return;
                }
                EnforceTaunt();
                int price=s==Skill.Prayer&&prayerQuote>0?prayerQuote:Cost(s);
                if(Finished||!Options().Contains(s)||price>Faith||v<1||v>4)throw new InvalidOperationException("Invalid tactical action "+s);
                CleaveCritical.Clear();Waves.Clear();Events.Clear();aidHit=false;CompanionRoll=null;Rolls.Clear();contacts.Clear();
                Correct=correct;SpearAction=SpearReady(s);Book?.BeginSpearAttack(QualifiesForSpear(s),correct);
                groveBlessedAction=TruthStrike(s)||s==Skill.Throw||Book?.ScholarScan==true&&Book.ScanActive||HasField;
                bool offensiveTurn=!Defense&&s!=Skill.Prayer;
                if(offensiveTurn)offensiveSerial++;
                if(!Defense&&NeedQuestion&&Book?.IsPickpocket==true)Book.PilfererEffect=FearSpecial.None;
                Rebuke=s!=Skill.Rebuke?RebukeResult.None:correct?RebukeResult.Resisted:RebukeResult.Missed;
                if(Book!=null){Book.ActivatedAdvancedSkill=AdvancedSkill.None;Book.LastGiftHealing=0;}
                foreach(var x in Foes)x.before=x.HP;
                if(Book!=null&&NeedQuestion)
                {
                    if(s==Skill.Power&&Class==H.Minister)Book.prayerUsed=true;
                    if(s is Skill.Drive or Skill.Offer or Skill.Throw)
                    {
                        Book.committedAdvanced=s==Skill.Drive?AdvancedSkill.DrivingStrike:s==Skill.Offer?AdvancedSkill.Offering:AdvancedSkill.ImprovisedWeapon;
                        Book.advancedUsed.Add(Book.committedAdvanced);
                    }
                }
                if(NeedQuestion)Delay=0;
                if(NeedQuestion)
                {
                    Questions++;Pay(price);prayerQuote=0;Usage.TryGetValue(s,out int count);Usage[s]=count+1;
                }
                if(performance!=null&&Defense)PrepareRefuge();
                if(Defense){Enemies(s,v,correct);TickBanishment();}
                else
                {
                    if(w!=null)LabOffense(v,correct);else if(!PlaySong(s,v,correct))Offense(s,v,correct);
                    CompleteAllyAction();
                    foreach(var x in Foes)x.ProtectedBy=null;
                }
                if(!Defense)
                {
                    foreach(var x in Living.Where(x=>!x.InPit&&!x.Chained&&x.Plan==Move.Gather))
                    {
                        int gain=Math.Min(World,Math.Min(x.Cap-x.Fear,DrawLimit(correct,(QuestionDifficulty)(v-1))));
                        World-=gain;x.Fear+=gain;x.Wait=2;Log(x,x,"Gather Dread +"+gain);
                    }
                }
                if(performance!=null)FinishPerformance(s,v,correct,NeedQuestion);
                FinishGuardian(v,correct,Book?.Insight>0||Book?.BookmarkReady==true||Book?.GiftRemovesChoice==true||Book?.GiftHalvesChoices==true);
                FinishBook(s,v,correct);
                Book?.EndSpearAttack();SpearAction=false;
                if(offensiveTurn)CompleteTauntTurn();
                RecoverPair(correct,v);
                if(Book!=null)Book.Insight=0;
                if(Boxer&&correct&&Level>=6&&NeedQuestion)foreach(var x in Foes)x.Card.steadfast=Math.Min(15,x.Card.steadfast+2*(v-1));
                bool eligible=Defense?roundDamage>0&&(s==Skill.Block&&correct||s==Skill.Dodge&&!correct):correct&&aidHit&&s is not (Skill.Team or Skill.Triple);
                if(Boxer&&NeedQuestion&&eligible&&Faith>=B.aid&&!Ready&&(Sword==null||Shield==null))
                {
                    int chance=Defense&&correct&&s==Skill.Block?Focus.Card.BlockAidChance((QuestionDifficulty)(v-1)):Focus.Card.CallChance;
                    Ready=rng.Next(100)<chance;
                }
                Report=string.Join("    ·    ",Events.Select(e=>e.to.Name+" "+e.text));
                if(Rebuke!=RebukeResult.None)Report="Scriptural Rebuke · "+RebukeText+"   "+Report;
                if(Siege)CompleteSiegeOffense();
                CheckCaptors();
                CompleteEncounter();
            }
            bool groveBlessedAction;
            void CompleteEncounter()
            {
                Finished=!Hero.Alive||!Living.Any();
                SyncChains();
                if(Finished)
                {
                    Won=Hero.Alive;
                    if(Won){Score=CampaignLoot.VictoryPoints(B.budgets[Tier]);Silver=B.budgets[Tier];Loot=1;}
                    Ready=false;
                }
            }
        }
    }
}
