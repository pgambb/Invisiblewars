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
        // Replay recorded contacts with today's rules. No saves, inventory or player settings are loaded.
        public static void GenesisRouteTrials()=>ReplayRoutes(false);
        public static void KnightBlockTrials()=>ReplayRoutes(true);

        public static void KnightCostTrials()=>ReplayRoutes(false,true);

        public static void EliorTrials()=>ReplayRoutes(false,false,true);
        public static void ScholarReleaseTrials(){
            SerpentQA();
            FireQA();
            TabletopCombatQA.Run();
            ReplayRoutes(false,false,true,true);
        }
        private static void ReplayRoutes(bool blockTrials,bool knightOnly=false,bool scholar=false,bool release=false)
        {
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
            var routes=File.ReadLines(Path.Combine(root,"GenesisRoutes.tsv")).Skip(1)
                .Select(line=>line.Split('\t')).GroupBy(row=>int.Parse(row[0])).ToArray();
            using var file=new StreamWriter(Path.Combine(root,release?"WhiteSerpentGenesis.tsv":scholar?"EliorTrials.tsv":knightOnly?"KnightCostTrials.tsv":blockTrials?"KnightBlockTrials.tsv":"GenesisRouteTrials.tsv"));
            file.WriteLine("hero\tpolicy\tpenalty\troute\tseed\twon\tfights\tlevel\thp\tfaith\tarmor\tcakes\tsilver\tloss\twear\tquestions\tinn\trepairs\tbossTurns\tendHP\trests"+(release?"\tserpent\tfire\tbossSerpent\tbossPoisonHP\tbossStun":""));
            foreach(H hero in Enum.GetValues(typeof(H)))
            foreach(string policy in release?new[]{"together","bossOnly","mixed"}:scholar?new[]{"baseline","discern","guardian","together"}:knightOnly?new[]{"twoRests","capFour"}:blockTrials?new[]{"twoRests","capThree","noBonus","capTwo"}:new[]{"field","serviced","twoRests","fourRests","noTruth","minusTwo","noCleave"})
            foreach(int adjustment in new[]{20,0,15,25})
            foreach(var route in routes)
            {
                if(knightOnly&&hero!=H.FutureWarrior)continue;
                if(blockTrials&&(hero!=H.FutureWarrior||adjustment!=20))continue;
                if(scholar&&hero!=H.BibleScholar)continue;
                if(!scholar&&!knightOnly&&policy is not ("field" or "serviced" or "twoRests" or "fourRests")&&(hero!=H.FutureWarrior||adjustment!=20))continue;
                for(int index=1;index<=40;index++)
                {
                    int seed=route.Key*1000+index;
                    int restLimit=policy switch{"field" or "serviced"=>0,"fourRests"=>BoardRun.RestLimit,_=>2};
                    int rests=0;
                    int snake=0,fire=0,bossCasts=0,venom=0,stun=0;
                    bool hints=release||policy is "discern" or "together";
                    var helper=release||policy is "guardian" or "together"?new EliorState(1):null;
                    var guessing=new Random(seed+971);
                    // Relative rescue among incorrect four-choice guesses when one or two options disappear.
                    bool Improve(bool good,bool half)=>good||guessing.NextDouble()<(half?1.0/3:1.0/9);
                    var rolls=new[]{new Random(seed+50123),new Random(seed+60123)};
                    (int,bool) Answer(bool defense)
                    {
                        int lane=defense?1:0;
                        var dice=rolls[lane];
                        int tier=tiers[lane][dice.Next(tiers[lane].Count)];
                        double chance=adjustment<0?rates[lane,tier]/1.2:rates[lane,tier]-adjustment*.01;
                        return (tier,dice.NextDouble()<Math.Max(0,chance));
                    }
                    void ConfigureBlock(TriviaBattle card)
                    {
                        if(policy=="noBonus")card.trialBlockBonus=0;
                        if(policy=="capFour")card.trialBlockCapacity=4;
                        if(policy=="capThree")card.trialBlockCapacity=3;
                        if(policy=="capTwo")card.trialBlockCapacity=2;
                    }
                    var run=new BoardRun(seed,BoardChapter.Genesis);
                    var gear=new GearPiece();
                    var loot=new CampaignLoot(hero);
                    var bag=new TreasureInventory();
                    bag.Configure(1,hero);bag.GrantGenesisSupplies();
                    var provisions=new Random(9001+seed);
                    var drops=new Random(8001+seed);
                    int level=1,hp=HeroOccupations.MaxHealth(hero,1)-(policy=="minusTwo"?2:0);
                    int faith=HeroOccupations.MaxFaith(hero,1),bonus=0,weapon=0;
                    int loss=0,wear=0,questions=0,fights=0,repairs=0,inn=0,contact=0;
                    int MaxHP()=>HeroOccupations.MaxHealth(hero,level);
                    int MaxFP()=>HeroOccupations.MaxFaith(hero,level)+bonus;
                    void Promote()
                    {
                        int before=MaxHP();
                        level=run.HeroLevel;
                        hp+=MaxHP()-before;
                        bag.Configure(level,hero);
                    }
                    foreach(var row in route)
                    {
                        int enemyLevel=int.Parse(row[2]),key=seed*31+contact++;
                        run.AdjustConstructWorldFear(int.Parse(row[4])-run.Fear);
                        var rand=new Random(key);
                        var roster=BoardEncounters.RosterFor(BoardChapter.Genesis);
                        var group=new T.Spec[T.Limit(level)];
                        group[0]=new T.Spec(Enum.Parse<BasicEnemy>(row[1]),enemyLevel);
                        for(int j=1;j<group.Length;j++)
                            group[j]=new T.Spec(roster[rand.Next(roster.Count)],Math.Max(1,enemyLevel-1));
                        if(contact>1)helper?.Travel();
                        var t=new T(hero,level,0,group,group.Length-1,key,b,hp,faith,run.Fear,weapon,gear.rank,guardian:helper){Armor=gear,Pack=bag};
                        t.MaxFaith=MaxFP();t.Faith=faith;
                        t.Foes[0].HP=t.Foes[0].Max=(int.Parse(row[3])*b.hp[group.Length-1]+50)/100;
                        if(knightOnly&&(t.Cost(S.Truth)!=3||t.Cost(S.Cleave)!=4||t.Foes[0].Card.BasicBlockCapacity!=3||t.Foes[0].Card.BlockBonus!=1))
                            throw new Exception("Knight cost or Block mismatch");
                        foreach(var enemy in t.Foes)ConfigureBlock(enemy.Card);
                        t.Connect(null,run);
                        for(int i=0;!t.Finished&&i<160;i++)
                        {
                            if(!t.Defense)t.Focus=t.Living.OrderBy(a=>a.HP).First();
                            var s=t.Defense?S.Block:S.Attack;
                            if(t.CanCall(false))t.Call(false,false);
                            var choice=t.Defense?(t.Boxer?S.Bearer:hero==H.Minister?S.Light:
                                hero==H.BibleScholar?(t.Pending.All(x=>!x.Direct||x.Card.CanTableDodge)?S.Dodge:S.Reinforced):S.Block):
                                hero switch{H.FutureWarrior when policy!="noCleave"=>S.Cleave,H.Archaeologist=>S.Trap,H.ProdigalSon=>S.Flurry,_=>S.Attack};
                            if(policy=="mixed"&&!t.Defense){
                                if(t.Living.Count()>1&&t.Options().Contains(S.Fire)&&t.Faith>=t.Cost(S.Fire))choice=S.Fire;
                                else if(t.Focus.HP>=5)choice=S.Serpent;
                            }
                            if(t.NeedQuestion&&t.Options().Contains(choice)&&t.Cost(choice)<=t.Faith)s=choice;
                            if(helper?.HP==0&&t.Faith>=10)t.Issue(GuardianOrder.Summon);
                            var pick=t.NeedQuestion?Answer(t.Defense):(1,true);
                            if(release&&t.NeedQuestion){
                                t.SetQuestion(s);
                                if(s==S.Serpent)snake++;
                                if(s==S.Fire)fire++;
                                int aid=t.Book.RollInsight(new object(),(QuestionDifficulty)(pick.Item1-1),4,true);
                                if(aid>0)pick.Item2=Improve(pick.Item2,aid==2);
                            }
                            else if(hints&&pick.Item1>=3&&guessing.Next(100)<TriviaBattle.InsightChance(level))
                                pick.Item2=Improve(pick.Item2,level>=7);
                            if(t.NeedQuestion)
                            {
                                questions++;
                                run.AddResolvedAnswerScore(pick.Item2,(QuestionDifficulty)(pick.Item1-1),12);
                                hp=t.Hero.HP;
                                Promote();
                                t.Hero.HP=hp;t.Hero.Max=MaxHP();t.Level=t.Hero.Level=level;t.MaxFaith=MaxFP();
                            }
                            int old=t.Hero.HP;
                            t.Resolve(s,pick.Item1,pick.Item2);
                            loss+=Math.Max(0,old-t.Hero.HP);
                            t.Next();
                        }
                        if(!t.Finished)throw new Exception("Formation stalled "+key);
                        hp=t.Hero.HP;faith=t.Faith;wear+=t.Armor.wear-gear.wear;gear=t.Armor;
                        if(!t.Won){hp=0;break;}
                        fights++;
                        if(hero==H.ProdigalSon&&bonus<3)bonus++;
                        run.AddVictoryScore(enemyLevel);Promote();
                        loot.RollVictory(enemyLevel,false,drops.Next(100));
                        // Fixed equipment scenario, one new chest at L2 and a weapon at L3.
                        if(level>=2&&gear.rank==0)gear=new GearPiece{rank=1};
                        if(level>=3)weapon=1;
                        // One safe empty landing per gap is an assumption. Hold recorded world Fear fixed.
                        if(contact<route.Count())
                        {
                            for(int j=0;j<restLimit&&hp<MaxHP();j++)
                            {
                                hp=Math.Min(MaxHP(),hp+TreasureInventory.CampRecovery(null,MaxHP()));
                                faith=Math.Min(MaxFP(),faith+TreasureInventory.CampRecovery(null,MaxFP()));
                                rests++;
                            }
                        }
                        while(hp*3<=MaxHP()*2&&bag.TryConsume(Treasure.HearthCake))
                            hp=Math.Min(MaxHP(),hp+TreasureInventory.ProvisionRecovery(MaxHP(),provisions.Next(1,5)));
                        if(faith*2<MaxFP()&&bag.TryConsume(Treasure.ElijahWater))
                            faith=Math.Min(MaxFP(),faith+TreasureInventory.ProvisionRecovery(MaxFP(),provisions.Next(1,5)));
                    }
                    if(hp>0&&policy!="field")
                    {
                        if((hp<MaxHP()||faith<MaxFP())&&loot.Silver>=4)
                        {
                            var stay=new InnStay(hp,MaxHP(),faith,MaxFP());
                            while(!stay.IsComplete)stay.TryRecordAnswer(Answer(false).Item2);
                            if(stay.CanStay&&loot.TrySpendSilver(4))
                            {inn=1;hp+=stay.Healing;faith+=stay.FaithRecovered;}
                        }
                        while(gear.wear>0&&loot.TrySpendSilver(1)){gear.wear=Math.Max(0,gear.wear-2);repairs++;}
                    }
                    int won=0,endHP=0,turns=0,cakes=bag.Count(Treasure.HearthCake),armor=gear.HP;
                    if(hp>0)
                    {
                        run.AdjustConstructWorldFear(int.Parse(route.First()[5])-run.Fear);
                        int bossHP=BossStartingHealth;
                        var boss=new TriviaBattle(true,bossHP,hp,faith,hero,5,FearSpecial.EarthRampart,FearSpecial.DreadBlade,FearSpecial.DarkGuard,FearSpecial.Renewal,FearSpecial.DreadCry);
                        ConfigureBlock(boss);
                        helper?.Travel();helper?.SetLevel(level);helper?.StartFight();boss.Elior=helper;
                        boss.Inventory=bag;
                        var die=new Random(seed+7000);
                        boss.ConfigureHero(level,bonus,false,0);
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
                                if(hero==H.BibleScholar)
                                {
                                    if(boss.CanTableDodge)boss.TrySelectTableReaction(TableReaction.Dodge);
                                    else if(!boss.TryPowerDefense()&&!boss.TryTableClassReaction())boss.TrySelectTableReaction(TableReaction.Block);
                                }
                                else if(!boss.TryTableClassReaction())boss.TrySelectTableReaction(TableReaction.Block);
                            }
                            else
                            {
                                if(boss.WarriorHealth*2<=boss.HeroMaxHealth&&bag.Count(Treasure.HearthCake)>0&&bag.TryUse(Treasure.HearthCake,boss,run,die.Next(1,5)))continue;
                                int slot=hero==H.FutureWarrior&&policy!="noTruth"?1:hero==H.Archaeologist||hero==H.Minister||hero==H.BibleScholar?2:0;
                                if((policy=="mixed"||policy=="bossOnly")&&boss.EnemyHealth>=4&&boss.TryCommitFaith(1))bossCasts++;
                                else if(!(slot!=0&&boss.TryCommitFaith(slot))&&!boss.TryCommitFaith(0))throw new Exception("Attack unavailable");
                            }
                            if(helper?.HP==0&&boss.Faith>=10)boss.Issue(GuardianOrder.Summon,run);
                            var pick=Answer(incoming);
                            for(int j=0;j<100&&(!boss.CanChooseAdvancedTier((QuestionDifficulty)(pick.Item1-1))||boss.LocksTier((QuestionDifficulty)(pick.Item1-1),QuestionDifficulty.VeryHard));j++)pick=Answer(incoming);
                            if(hints&&boss.RollInsight(new object(),(QuestionDifficulty)(pick.Item1-1),4,true)>0)
                                pick.Item2=Improve(pick.Item2,boss.Insight==2);
                            run.AddResolvedAnswerScore(pick.Item2,(QuestionDifficulty)(pick.Item1-1),12);
                            boss.PromoteHero(run.HeroLevel);
                            boss.ResolveTabletop(pick.Item2,(QuestionDifficulty)(pick.Item1-1),run);
                            venom+=boss.PoisonLoss[0];
                            if(boss.Serpent?.Stunned==true)stun++;
                            if(boss.AttackAidPending)boss.ResolveAttackAid(true);
                            turns++;
                        }
                        if(!boss.IsFinished)throw new Exception("Boss stalled "+seed);
                        won=boss.EnemyHealth==0?1:0;endHP=boss.WarriorHealth;
                    }
                    file.WriteLine(string.Join("\t",hero,policy,adjustment,route.Key,index,won,fights,level,hp,faith,armor,cakes,loot.Silver,loss,wear,questions,inn,repairs,turns,endHP,rests)+(release?$"\t{snake}\t{fire}\t{bossCasts}\t{venom}\t{stun}":""));
                }
            }
            UnityEngine.Debug.Log("PASS Genesis route trials");
        }
    }
}
#endif
