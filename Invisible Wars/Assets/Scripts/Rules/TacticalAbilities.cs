using System;
using System.Linq;
using H=InvisibleWars.HeroOccupation;
using A=InvisibleWars.AdvancedSkill;
namespace InvisibleWars
{
    public sealed partial class TriviaBattle
    {
        internal sealed partial class Tactical
        {
            internal TriviaBattle Book;
            internal enum RebukeResult { None, Missed, Resisted, Applied, Interrupted }
            internal RebukeResult Rebuke;
            internal bool Correct;
            internal string RebukeText=>Rebuke switch {
                RebukeResult.Missed=>"Missed",
                RebukeResult.Resisted=>"Resisted",
                RebukeResult.Interrupted=>"Fear interrupted",
                RebukeResult.Applied=>"Landed",
                _=>""};
            internal BoardRun Board;
            internal Unit Scanned,Suppressed,FollowTarget;
            internal int FollowDamage;
            internal bool ThrowFollow;
            internal int Reserved=>Book==null?0:Math.Max(0,HeroOccupations.MaxFaith(Class,Level)+Book.faithBlessing-MaxFaith);
            internal bool Locked(Skill s)=>Book!=null&&Cost(s)>0&&Book.IsFaithAbilityLocked(Label(s));
            internal string Forecast(Skill s,int v)
            {
                if(Psalmist.Find(s) is Psalmist.Song song)return s==Skill.Melody?MelodyChance(Focus,v)+"% to quiet":s==Skill.Restoration?new[]{"","1 · 25%","2 · 35%","2 · 50%","3 · 60%"}[v]:s==Skill.Jericho?$"{v+1} to all":$"{song.Cost} Faith";
                if(s==Skill.Serpent)return SnakePreview(Focus,v).Forecast;
                if(s==Skill.Fire)return Brimstone.Rules.Base(v,Level)+" DMG · All enemies"+(Level>=Brimstone.Rules.igniteLevel?" · "+Brimstone.Rules.Chance(Level,v)+"% ignite":"");
                if(s==Skill.Chains)return string.Join(" / ",ChainTargets().Select(x=>BindingChance(x,v)+"%"));
                if(s==Skill.CastOut)return string.Join(" / ",CastTargets().Select(x=>CastChance(x,v)+"%"+(CastDuration(x,v)==3?"*":"")));
                if(s==Skill.Darkness)
                {
                    var targets=Affected(s).ToArray();
                    int hits=targets.Count(x=>SpearReady(s)||Strike(v,s)>=x.Guard);
                    return $"{hits}/{targets.Length} vs Guard";
                }
                if(s==Skill.FaultLine)return PitChance(v)+"% pit";
                if(s==Skill.Trap)return $"Set log: {LogPower(v)} damage before soak, {v*10}% base stun";
                if(s==Skill.Throw)return Preview(Focus,s,v)==0?"Guarded":"3 damage";
                if(s==Skill.Prayer)return "Heal "+Math.Min(Hero.Max-Hero.HP,HeroOccupations.HealingPrayerRecovery(Level,Hero.Max,v))+" HP";
                int strike=Strike(v,s);
                bool hit=SpearReady(s)||GuardStrike(Focus,s,v,strike)>=Focus.Guard||s is Skill.Expose or Skill.ExposeII;
                string grade=strike>=2*Focus.Guard?"Crit":hit?"Hit":"Miss";
                if(TruthStrike(s)||s==Skill.Attack&&ArmorEdge(Focus,s,v)&&hit)
                    return $"{grade} · {Preview(Focus,s,v)} base";
                string effect=s switch{
                    Skill.Power=>"+"+(v-1+(Class switch{H.Minister=>7,H.FutureWarrior=>4,H.Archaeologist=>3,_=>5}))+" dmg",Skill.Trap=>"Trap",
                    Skill.Disrupt=>"−2 Fear",Skill.Survey=>"Tier "+v,
                    Skill.Cleave=>Affected(s).Count()==2?"2 targets":"1 target",Skill.Flurry=>"Flurry",Skill.Team or Skill.Triple=>"Combo",
                    Skill.Truth=>"+"+HeroOccupations.ActionDamageBonus(Class,1,Level)+" dmg",
                    Skill.Expose=>"+2 dmg",Skill.ExposeII=>"+4 dmg",
                    Skill.Drive when v<3=>"Hard required",_=>"Strike "+strike};
                return grade+" · "+effect;
            }
            internal bool Known(A skill)=>AdvancedSkills.LearnedAt(Class,Learned,skill,Level)>0;
            internal bool HasPower=>performance==null&&Level>=Book.PowerLevel;
            internal bool HasDisrupt=>Boxer&&Level>=(Book.OffensivePath?5:10);
            internal bool HasExpose=>Class==H.Archaeologist&&Level>=6;
            internal bool KnowsDouble=>Class==H.FutureWarrior&&Level>=2;
            internal bool ArmedIntervention=>Book?.InterventionActive==true;
            internal bool Survey=>Book?.interpretation==4;
            internal bool CanSuppress=>Book.blockedMove==FearSpecial.None&&!Book.FaithSkillsDisabled;
            internal bool ReadyScan=>Book.scanReady&&!Book.ScanUsed;
            internal bool ReadyPower=>!Book.prayerUsed;
            internal readonly Unit Decoy=new Unit{Id=3,Name="Decoy",Max=6};
            internal bool HasField=>Decoy.Alive;
            int deployedRound,brokenRound=-10;
            internal int RebuildIn=>Math.Max(0,brokenRound+3-Round);
            internal bool ShowPlate=>HasField&&Level>=4&&Round>deployedRound;
            internal string FieldReason=>!HasField?(RebuildIn>0?$"Rebuild after {RebuildIn} more rounds.":null):
                Book?.FieldcraftImproved==true?"Steel plate equipped.":Level<4?"Decoy already deployed.":
                Round==deployedRound?"Upgrade next round.":null;
            internal bool DeployField()
            {
                if(Class!=H.Archaeologist||FieldReason!=null||Book==null)return false;
                bool upgrading=ShowPlate;
                if(!Book.TryActivateSustained(upgrading?CombatTechnique.ImprovedFieldcraft:CombatTechnique.Fieldcraft))return false;
                if(!upgrading){Decoy.HP=Decoy.Max;deployedRound=Round;}
                return true;
            }
            internal bool Divert(Unit attacker,bool cover,int roll)
            {
                if(!HasField||attacker.Target!=Hero||!attacker.Direct||
                   roll>=attacker.Card.HeroChance("Fieldcraft",HeroOccupations.FieldcraftChance+(cover?20:0)))return false;
                attacker.Target=Decoy;
                int damage=DecoyLoss(attacker.Damage,Book?.FieldcraftImproved==true);
                Hit(attacker,Decoy,damage,attacker.Card.EnemyUsesRangedWeapon?"Shot":"Strike");
                if(!HasField)
                {
                    brokenRound=Round;
                    if(Book!=null){Book.fieldcraftRank=0;MaxFaith=Book.MaxFaith;}
                }
                return true;
            }
            internal void Connect(TriviaBattle book,BoardRun board)
            {
                Board=board;
                Book=book??new TriviaBattle(false,Focus.Max,Hero.HP,Faith,Class,Focus.Level){Tabletop=true,Playtest=true,EarnCombatFaith=true};
                if(book==null)
                {
                    Book.ConfigureHero(Level,0,false,0);
                    Book.RandomIndex=new Random(137+Level).Next;
                    Book.Inventory=Pack;
                    Book.ConsumeImprovisedItem=i=>Pack.TryConsume(i);
                }
                Book.Elior=Guardian;
                Book.ChosenGift=Gift;Book.FirstAdvancedSkill=Learned;
                PrepareBook();
            }
            internal void PrepareBook()
            {
                if(Book==null||Finished)return;
                Book.SyncFormation(this);
                if(Siege){ReadSiegePhase();return;}
                var scanTarget=Scanned??Focus;
                Book.FormationScanCost=scanTarget.Card.IsBoss?11:scanTarget.Level+6;
                Book.PrepareReadiness();
                foreach(var x in Living)
                {
                    x.Card.FirstAdvancedSkill=Learned;
                    if(x.Pending&&x.Power!=FearSpecial.None&&((x==Suppressed&&x.Power==Book.blockedMove)||
                       Book.faithGiftActive&&!x.Card.IsBoss&&!Book.IsGuard(x.Power)))Interrupt(x);
                }
            }
            internal void ReadBook()
            {
                Faith=Book.Faith;MaxFaith=Book.MaxFaith;Hero.HP=Book.WarriorHealth;
                if(!Book.ScanActive)Scanned=null;
            }
            int prayerQuote;
            internal void SetQuestion(Skill s)
            {
                // The answer can award a level before the action resolves.
                prayerQuote=s==Skill.Prayer?Cost(s):0;
                EnforceTaunt();
                Book.SyncFormation(this);
                Book.Turn=BattleTurn.AttackQuestion;
                Book.action=s is Skill.Serpent or Skill.Survey?1:0;
            }
            internal void ArmSpecial(Unit target)
            {
                Book.armed=target.Pending&&target.Power!=FearSpecial.None;
                Book.special=target.Power;Book.sharedCounter=FearSpecial.None;
            }
            void Interrupt(Unit x)
            {
                if(x.Direct){x.Damage=Math.Min(x.Damage,x.Ordinary);x.Power=x.Card.TableMove=FearSpecial.None;x.Cost=0;x.Prepared=false;}
                else Cancel(x);
            }
            internal string ActivateGift(FearSpecial choice)
            {
                ArmSpecial(Focus);
                if(Gift==SpiritGift.DiscerningSpirits)
                {
                    if(!Focus.Card.assignedFear.Contains(choice)||Book.blockedMove!=FearSpecial.None||Faith<12)return null;
                    Book.SpendTreasureFaith(SpiritGifts.Cost(Gift));
                    Book.blockedMove=choice;Suppressed=Focus;
                    if(Focus.Power==choice)Interrupt(Focus);
                    ReadBook();
                    return FearSpecials.Name(choice)+" blocked on "+Focus.Name;
                }
                string msg=Book.UseGift(rng.Next(1,5));
                if(msg==null)return null;
                if(Gift==SpiritGift.DiversKindsOfTongues)Interrupt(Focus);
                ReadBook();PrepareBook();return msg;
            }
            internal bool Armed(A a)=>Book.committedAdvanced==a;
            internal void ResolveFollow(bool accept)
            {
                var target=FollowTarget;FollowTarget=null;
                if(!accept||target?.Alive!=true)return;
                Events.Clear();
                if(!ThrowFollow)Pay(HeroOccupations.DoubleStrikeCost);
                Hit(Hero,target,FollowDamage,ThrowFollow?"Whip":"Double Strike");
                Finished=Won=!Living.Any();
                if(Won){Score=CampaignLoot.VictoryPoints(B.budgets[Tier]);Silver=B.budgets[Tier];Loot=1;}
            }
            int AbilityBonus(Skill s,int v,ref int gain)
            {
                if(Book==null)return 0;
                var tier=(QuestionDifficulty)(v-1);
                ArmSpecial(Focus);
                int extra=Book.AdvancedAttackBonus(tier,rng.Next(100),Board,ref gain);
                if(Book.capturedMove!=FearSpecial.None)
                {
                    extra+=Book.CaptureBaseDamage(tier,rng.Next(100))-QuestionDamage(tier)+Book.CaptureFlatDamage(tier);
                    gain=Book.CaptureFaith(gain);
                }
                if(s==Skill.Power)
                {
                    Book.poweredAttack=true;
                    extra+=Book.StrikePower(tier);
                    Book.poweredAttack=false;
                }
                if(s==Skill.Rebuke&&rng.Next(100)<Focus.Card.RebukeChance)
                {
                    extra+=HeroOccupations.ActionDamageBonus(Class,2,Level);
                    Rebuke=RebukeResult.Applied;
                    if(Focus.Pending&&Focus.Cost>0){Interrupt(Focus);Rebuke=RebukeResult.Interrupted;}
                }
                return extra;
            }
            void FinishBook(Skill s,int v,bool correct)
            {
                var b=Book;
                if(b==null||!NeedQuestion)return;
                var tier=(QuestionDifficulty)(v-1);
                b.WarriorHealth=Hero.HP;b.Faith=Faith;
                if(Hero.Alive&&b.bleedQuestions>0&&Living.FirstOrDefault(x=>!x.InPit) is Unit bleeding)
                {
                    b.bleedQuestions--;
                    if(bleeding.HP==1)Cancel(bleeding);
                    bleeding.HP--;
                    Log(bleeding,bleeding,"Goliath’s Sword −1"+(bleeding.Alive?"":" · Fallen"));
                }
                if(Siege)UpdateSiegeHealth();
                else b.EnemyHealth=Living.Sum(x=>x.HP);
                b.ResolvePoultice();
                if(b.WarriorHealth>Hero.HP)
                {
                    int healed=b.WarriorHealth-Hero.HP;
                    Hero.HP=b.WarriorHealth;
                    Log(Hero,Hero,"Fig Poultice +"+healed+" HP");
                }
                if(!Defense&&correct)
                {
                    int worldBefore=Board?.Fear??0;
                    int loss=Events.Where(e=>e.from==Hero&&e.to.Id>=4).Select(e=>e.to).Distinct().Sum(x=>Math.Max(0,x.before-x.HP));
                    if(loss>0)b.ResolveGiftHit(b.Playtest?null:Board,tier,loss);
                    World=Math.Max(0,World+(Board?.Fear??0)-worldBefore);
                }
                if(!correct)b.crossTiers=0;
                b.armed=false;b.special=FearSpecial.None;
                b.immediateFaithSpent=0;
                b.CompleteGiftQuestion(tier);
                b.CompleteScanTurn();
                b.scanRollMade=b.readinessRolled=b.Readied=false;
                b.action=0;b.CommittedFaith=0;
                b.committedAdvanced=A.None;
                ReadBook();

            }
        }
    }
}
