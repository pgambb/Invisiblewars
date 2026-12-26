#if UNITY_EDITOR
using System;
using System.Linq;
using System.IO;
using System.Collections.Generic;
using H=InvisibleWars.HeroOccupation;
using T=InvisibleWars.TriviaBattle.Tactical;
using S=InvisibleWars.TriviaBattle.Tactical.Skill;

namespace InvisibleWars
{
    public sealed partial class TriviaBattle
    {
        internal sealed partial class Tactical
        {
            internal static void CheckWards()
            {
                void Check(bool ok,string label){if(!ok)throw new Exception("Dark Shield "+label);}
                foreach(int tier in new[]{1,2,3})
                {
                    int level=1+5*(tier-1);
                    T Fight(int seed)=>new T(H.FutureWarrior,level,0,new[]{new Spec(BasicEnemy.FalseProphet,level),new Spec(BasicEnemy.FutureThug,level)},1,seed,new Balance());
                    var sim=Enumerable.Range(1,100).Select(Fight).First(t=>t.WardsCast>0);
                    var caster=sim.Foes[0];var ally=sim.Foes[1];
                    Check(caster.Done&&!caster.Pending&&caster.Cost==tier*3-1&&caster.Fear==0&&ally.WardTier==tier,"cost and planning");
                    Check(!sim.CastWard(caster,caster)&&!sim.CastWard(caster,ally),"invalid cast");
                    sim.Hit(sim.Hero,ally,0,"Miss");
                    Check(ally.WardTier==tier,"miss");
                    ally.HP=ally.Max=20;
                    Check(sim.Hit(sim.Hero,ally,8,"First")==8-2*tier&&sim.Hit(sim.Hero,ally,8,"Second")==8,"one hit");
                    Check(sim.WardsBroken==1&&ally.WardRounds==0,"shatter");
                    ally.WardTier=ally.WardRounds=tier;
                    Check(sim.Hit(sim.Hero,ally,1,"Chip")==1,"minimum");
                    ally.WardTier=ally.WardRounds=tier;
                    ally.ProtectedBy=caster;
                    Check(sim.Hit(sim.Hero,ally,6,"Covered")==4-tier,"cover before ward");
                    ally.WardTier=ally.WardRounds=tier;
                    for(int i=1;i<=tier;i++)
                    {
                        sim.First=false;sim.Next();
                        Check(ally.WardRounds==tier-i,"duration");
                    }
                    Check(sim.WardsExpired==1&&ally.WardTier==0,"expiration");
                }
                UnityEngine.Debug.Log("PASS Dark Shield I–III cast, cost, cover, miss, chip, shatter and expiry");
            }
        }
        public static void GenesisTrials()
        {
            T.CheckWards();
            var root=Path.GetFullPath(Path.Combine(UnityEngine.Application.dataPath,"../../planning"));
            var tiers=new[]{new List<int>(),new List<int>()};
            var rates=new double[2,5];
            foreach(var line in File.ReadLines(Path.Combine(root,"GenesisCombatProfile.tsv")).Skip(1))
            {
                var bits=line.Split('\t');
                int lane=int.Parse(bits[0]),v=1+(int)Enum.Parse<QuestionDifficulty>(bits[1]);
                int good=int.Parse(bits[3]),total=good+int.Parse(bits[2]);
                tiers[lane].AddRange(Enumerable.Repeat(v,total));
                rates[lane,v]=(double)good/Math.Max(1,total);
            }
            var b=new T.Balance();
            using var file=new StreamWriter(Path.Combine(root,"GenesisTrials.tsv"));
            file.WriteLine("hero\tlevel\tfight\tadjustment\tworn\ttrials\twins\tuntouched\tlostHP\tquestions\tstalls\tarmorLost\tcast\tbroken\texpired");
            const int n=240;
            foreach(H hero in Enum.GetValues(typeof(H)))
            foreach(int level in new[]{1,2,3})
            foreach(string fight in new[]{"regular","skills","archer","caster","boss","prepared","defensive","baseWeapon","plusOne"})
            foreach(int adjustment in new[]{0,15,20,25,-20})
            foreach(bool worn in new[]{false,true})
            {
                bool tactical=fight is "defensive" or "baseWeapon" or "plusOne";
                bool solo=tactical||fight is "boss" or "prepared";
                if(solo&&level==1||worn&&adjustment!=20)continue;
                int cast=0,broken=0,expired=0;
                int wins=0,untouched=0,lost=0,questions=0,stalls=0,armorLost=0;
                for(int seed=1;seed<=n;seed++)
                {
                    int hp=HeroOccupations.MaxHealth(hero,level),faith=HeroOccupations.MaxFaith(hero,level);
                    int weapon=fight=="baseWeapon"?0:fight=="plusOne"?1:level-1;
                    var gear=new GearPiece{wear=worn?GearPiece.Durability(0):0};
                    var rolls=new[]{new Random(seed+50123),new Random(seed+60123)};
                    (int,bool) Answer(bool defense)
                    {
                        int lane=defense?1:0;
                        var dice=rolls[lane];
                        int tier=tiers[lane][dice.Next(tiers[lane].Count)];
                        double chance=adjustment<0?rates[lane,tier]/1.2:rates[lane,tier]-adjustment*.01;
                        return (tier,dice.NextDouble()<Math.Max(0,chance));
                    }
                    int left;
                    if(solo)
                    {
                        var run=new BoardRun(seed,BoardChapter.Genesis){SimulationLevel=level};
                        run.AdjustConstructWorldFear(12-run.Fear);
                        int bossHP=BossStartingHealth;
                        var boss=new TriviaBattle(true,bossHP,hp,faith,hero,5,FearSpecial.EarthRampart,FearSpecial.DreadBlade,FearSpecial.DarkGuard,FearSpecial.Renewal,FearSpecial.DreadCry);
                        var bag=new TreasureInventory();bag.Configure(level,hero);bag.GrantGenesisSupplies();
                        boss.Inventory=bag;
                        var die=new Random(seed+7000);
                        boss.ConfigureHero(level,0,false,0);
                        boss.ConfigureFearRank(FearRank.ChapterBoss,charges:true);
                        boss.AssignFearMoves(BasicEnemy.Warrior,BoardChapter.Genesis,seed);
                        boss.WeaponUpgrade=weapon;boss.RandomIndex=new Random(seed+8123).Next;
                        boss.PreviewArmor=d=>gear.Protection(d,0);
                        boss.AbsorbArmor=(d,k)=>{int save=gear.Protection(d,k);gear.wear+=save;return save;};
                        boss.StartTabletop(true,run,true);
                        for(int i=0;!boss.IsFinished&&i<160;i++)
                        {
                            bool incoming=boss.EnemyAction;
                            if(incoming)
                            {
                                if(tactical&&hero==H.BibleScholar)
                                {
                                    if(boss.CanTableDodge)boss.TrySelectTableReaction(TableReaction.Dodge);
                                    else if(!boss.TryPowerDefense()&&!boss.TryTableClassReaction())boss.TrySelectTableReaction(TableReaction.Block);
                                }
                                else if(!boss.TryTableClassReaction())boss.TrySelectTableReaction(TableReaction.Block);
                            }
                            else
                            {
                                bool prepared=fight!="boss";
                                if(prepared&&boss.WarriorHealth*2<=hp&&bag.Count(Treasure.HearthCake)>0&&bag.TryUse(Treasure.HearthCake,boss,run,die.Next(1,5)))continue;
                                int slot=hero==H.FutureWarrior?1:hero==H.Archaeologist||hero==H.Minister||tactical&&hero==H.BibleScholar?2:0;
                                if(!(prepared&&slot!=0&&boss.TryCommitFaith(slot))&&!boss.TryCommitFaith(0))throw new Exception("Attack unavailable");
                            }
                            var pick=Answer(incoming);
                            for(int j=0;j<100&&(!boss.CanChooseAdvancedTier((QuestionDifficulty)(pick.Item1-1))||boss.LocksTier((QuestionDifficulty)(pick.Item1-1),QuestionDifficulty.VeryHard));j++)pick=Answer(incoming);
                            boss.ResolveTabletop(pick.Item2,(QuestionDifficulty)(pick.Item1-1),run);
                            if(boss.AttackAidPending)boss.ResolveAttackAid(true);
                            questions++;
                        }
                        if(!boss.IsFinished)stalls++;
                        if(boss.EnemyHealth==0)wins++;
                        left=boss.WarriorHealth;
                    }
                    else
                    {
                        var roster=BoardEncounters.RosterFor(BoardChapter.Genesis);
                        var rand=new Random(seed);
                        var group=Enumerable.Range(0,T.Limit(level)).Select(i=>new T.Spec(roster[rand.Next(roster.Count)],Math.Max(1,level-(i==0?0:1)))).ToArray();
                        if(fight=="archer")group[0]=new T.Spec(BasicEnemy.Bowman,level);
                        if(fight=="caster")group[0]=new T.Spec(BasicEnemy.FalseProphet,level);
                        var t=new T(hero,level,0,group,group.Length-1,seed,b,weapon:weapon){Armor=gear,Pack=new TreasureInventory()};
                        t.Connect(null,new BoardRun(seed,0){SimulationLevel=level});
                        for(int i=0;!t.Finished&&i<160;i++)
                        {
                            t.PrepareBook();
                            if(!t.Defense)t.Focus=t.Living.OrderBy(a=>a.HP).First();
                            var s=t.Defense?S.Block:S.Attack;
                            if(fight!="regular")
                            {
                                if(t.CanCall(false))t.Call(false,false);
                                var choice=t.Defense?(t.Boxer?S.Bearer:hero==H.Minister?S.Light:
                                    hero==H.BibleScholar?(t.Pending.All(x=>!x.Direct||x.Card.CanTableDodge)?S.Dodge:S.Reinforced):S.Block):
                                    hero switch{H.FutureWarrior=>S.Cleave,H.Archaeologist=>S.Trap,H.ProdigalSon=>S.Flurry,_=>S.Attack};
                                if(t.NeedQuestion&&t.Options().Contains(choice)&&t.Cost(choice)<=t.Faith)s=choice;
                            }
                            var pick=t.NeedQuestion?Answer(t.Defense):(1,true);
                            t.Resolve(s,pick.Item1,pick.Item2);
                            t.Next();
                        }
                        if(!t.Finished)stalls++;
                        if(t.Won)wins++;
                        cast+=t.WardsCast;broken+=t.WardsBroken;expired+=t.WardsExpired;
                        questions+=t.Questions;left=t.Hero.HP;gear=t.Armor;
                    }
                    if(left==hp)untouched++;
                    lost+=hp-left;armorLost+=gear.wear-(worn?GearPiece.Durability(0):0);
                }
                file.WriteLine(string.Join("\t",hero,level,fight,adjustment,worn,n,wins,untouched,lost,questions,stalls,armorLost,cast,broken,expired));
            }
            UnityEngine.Debug.Log("PASS Genesis trials");
        }
    }
}
#endif
