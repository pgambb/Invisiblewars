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
        public static void CompanionTrials()=>ReplayRoutes(false,companions:true);
        public static void EscortTrials()=>ReplayRoutes(false,companions:true,escorts:true);
        public static void CurrentGenesisComparison()=>ReplayRoutes(false,companions:true,comparison:true);
        public static void GroveComparison()
        {
            var root=Path.GetFullPath(Path.Combine(UnityEngine.Application.dataPath,"../../planning"));
            var profile=File.ReadLines(Path.Combine(root,"GenesisCombatProfile.tsv")).Skip(1).Select(x=>x.Split('\t')).ToArray();
            using var output=new StreamWriter(Path.Combine(root,"GroveComparison72.tsv"));
            output.WriteLine("hero\tpenalty\tblessed\tseed\twon\tquestions\toffense\tdefense\tendHP");
            foreach(var hero in new[]{H.ProdigalSon,H.BibleScholar})
            foreach(int penalty in new[]{0,15,20,25})
            foreach(bool blessed in new[]{false,true})
            for(int seed=1;seed<=320;seed++){
                var run=new BoardRun(seed,BoardChapter.Genesis){SimulationLevel=3};
                run.AdjustConstructWorldFear(30-run.Fear);
                var boss=new TriviaBattle(false,15,HeroOccupations.MaxHealth(hero,3),HeroOccupations.MaxFaith(hero,3),hero,3,FearSpecial.DarkGuard,
                    FearSpecials.Followups(BasicEnemy.FalseGuide,FearSpecial.DarkGuard,3));
                boss.GroveSpirit=true;boss.BlessedAttacks=blessed;
                boss.ImmuneToPoison=PoisonProof("FallenAngel");
                boss.ConfigureHero(3,0,false,0);boss.WeaponUpgrade=1;
                boss.ConfigureFearRank(FearRank.Lieutenant,charges:false);
                boss.AssignFearMoves(BasicEnemy.FalseGuide,BoardChapter.Genesis,seed);
                var gear=new GearPiece{rank=1};
                boss.PreviewArmor=d=>gear.Protection(d,0);
                boss.AbsorbArmor=(d,k)=>{int saved=gear.Protection(d,k);gear.wear+=saved;return saved;};
                boss.RandomIndex=new Random(seed+8123).Next;
                if(hero==H.BibleScholar)boss.Elior=new EliorState(3);
                boss.StartTabletop(true,run,true);
                if(hero==H.ProdigalSon)boss.JoinDaniel(run,BoardChapter.Genesis,BasicEnemy.FalseGuide,seed+7000);
                var answers=new[]{new Random(seed+50123),new Random(seed+60123)};
                int questions=0,offense=0,defense=0;
                while(!boss.IsFinished&&questions<160){
                    bool defending=boss.EnemyAction;
                    if(defending){if(!boss.TryTableClassReaction())boss.TrySelectTableReaction(TableReaction.Block);}
                    else if(!boss.TryCommitFaith(0))throw new Exception("Grove basic attack unavailable");
                    var rows=profile.Where(x=>x[0]==(defending?"1":"0")).ToArray();
                    int total=rows.Sum(x=>int.Parse(x[2])+int.Parse(x[3]));
                    var rng=answers[defending?1:0];int draw=rng.Next(total);var row=rows[0];
                    foreach(var candidate in rows){row=candidate;draw-=int.Parse(row[2])+int.Parse(row[3]);if(draw<0)break;}
                    var tier=Enum.Parse<QuestionDifficulty>(row[1]);
                    double rate=(double)int.Parse(row[3])/(int.Parse(row[2])+int.Parse(row[3]))-penalty*.01;
                    bool correct=rng.NextDouble()<Math.Max(0,rate);
                    boss.ResolveTabletop(correct,tier,run);questions++;
                    if(defending)defense++;else offense++;
                }
                if(!boss.IsFinished)throw new Exception("Grove stalled");
                output.WriteLine(string.Join("\t",hero,penalty,blessed,seed,boss.EnemyHealth==0?1:0,questions,offense,defense,boss.WarriorHealth));
            }
            UnityEngine.Debug.Log("PASS Grove isolated blessed/unblessed comparison; fixed level 3, fresh party and armor, no consumables or promotions");
        }
        private static void ReplayRoutes(bool blockTrials,bool knightOnly=false,bool scholar=false,bool release=false,bool companions=false,bool escorts=false,bool comparison=false)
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
            using var file=new StreamWriter(Path.Combine(root,comparison?"GenesisComparison72.tsv":escorts?"EscortGenesis.tsv":companions?"CompanionGenesis.tsv":release?"WhiteSerpentGenesis.tsv":scholar?"EliorTrials.tsv":knightOnly?"KnightCostTrials.tsv":blockTrials?"KnightBlockTrials.tsv":"GenesisRouteTrials.tsv"));
            using var telemetry=comparison?new StreamWriter(Path.Combine(root,"GenesisComparison72Fear.tsv")):null;
            telemetry?.WriteLine("hero\tpolicy\tpenalty\troute\tseed\tdefenseQuestions\tpaidThreats\troars\twaves\tsaves\tstuns");
            file.WriteLine("hero\tpolicy\tpenalty\troute\tseed\twon\tfights\tlevel\thp\tfaith\tarmor\tcakes\tsilver\tloss\twear\tquestions\tinn\trepairs\tbossTurns\tendHP\trests"+(escorts?"\tfalls\treturns\tintercepts\tbashes\tstrikes\torders":"")+(companions?"\trolls\thits\tcrits\tassisted\tpressured\tprayers":"")+(release?"\tserpent\tfire\tbossSerpent\tbossPoisonHP\tbossStun":""));
            foreach(H hero in Enum.GetValues(typeof(H)))
            foreach(string policy in comparison?(hero==H.ProdigalSon?new[]{"angels","line"}:new[]{"mixed","together"}):escorts?new[]{"shield","sword","angels","orders","line"}:companions?(hero==H.BibleScholar?new[]{"mixed","together"}:hero==H.ProdigalSon?new[]{"shield","sword"}:hero==H.Minister?new[]{"twoRests","heal"}:new[]{"twoRests"}):release?new[]{"together","bossOnly","mixed"}:scholar?new[]{"baseline","discern","guardian","together"}:knightOnly?new[]{"twoRests","capFour"}:blockTrials?new[]{"twoRests","capThree","noBonus","capTwo"}:new[]{"field","serviced","twoRests","fourRests","noTruth","minusTwo","noCleave"})
            foreach(int adjustment in new[]{20,0,15,25})
            foreach(var route in routes)
            {
                if(comparison&&hero is not (H.ProdigalSon or H.BibleScholar))continue;
                if(escorts&&hero!=H.ProdigalSon)continue;
                if(knightOnly&&hero!=H.FutureWarrior)continue;
                if(blockTrials&&(hero!=H.FutureWarrior||adjustment!=20))continue;
                if(scholar&&hero!=H.BibleScholar)continue;
                if(!companions&&!scholar&&!knightOnly&&policy is not ("field" or "serviced" or "twoRests" or "fourRests")&&(hero!=H.FutureWarrior||adjustment!=20))continue;
                for(int index=1;index<=40;index++)
                {
                    var pair=(escorts||comparison&&hero==H.ProdigalSon)&&policy is not ("shield" or "sword")?new T.Escort():null;
                    void Issue(T fight){
                        if(fight.Pair==null)return;
                        fight.Learned=AdvancedSkill.HoldTheLine;
                        if(policy=="line"){if(fight.Defense)fight.Order(T.Command.Line);return;}
                        if(policy!="orders")return;
                        if(fight.Defense){
                            if(!fight.Order(T.Command.Bulwark))fight.Order(T.Command.Line);
                        }else if(!fight.Order(T.Command.Judgment))fight.Order(T.Command.Press);
                    }
                    int seed=route.Key*1000+index;
                    int restLimit=policy switch{"field" or "serviced"=>0,"fourRests"=>BoardRun.RestLimit,_=>2};
                    int rests=0;
                    int snake=0,fire=0,bossCasts=0,venom=0,stun=0;
                    int defenses=0,threats=0,roars=0,waves=0,saves=0,stuns=0;
                    int attempts=0,hits=0,crits=0,assisted=0,pressure=0,prayers=0;
                    void Record(AllyRoll roll){
                        if(roll==null)return;
                        attempts++;
                        if(roll.Hit)hits++;
                        if(roll.Critical)crits++;
                        if(roll.Pressure>0)assisted++;
                    }
                    bool hints=companions&&hero==H.BibleScholar||release||policy is "discern" or "together";
                    var helper=companions&&hero==H.BibleScholar||release||policy is "guardian" or "together"?new EliorState(1):null;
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
                    if(comparison)run.Angels=pair;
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
                        int before=MaxHP(), oldCapacity=MaxFP();
                        level=run.HeroLevel;
                        hp+=MaxHP()-before;
                        faith+=MaxFP()-oldCapacity;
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
                        if(contact>1){helper?.Travel();pair?.Travel();}
                        var t=new T(hero,level,0,group,group.Length-1,key,b,hp,faith,run.Fear,weapon,gear.rank,guardian:helper,escort:pair){Armor=gear,Pack=bag};
                        t.MaxFaith=MaxFP();t.Faith=faith;
                        t.Foes[0].HP=t.Foes[0].Max=(int.Parse(row[3])*b.hp[group.Length-1]+50)/100;
                        if(knightOnly&&(t.Cost(S.Truth)!=3||t.Cost(S.Cleave)!=4||t.Foes[0].Card.BasicBlockCapacity!=3||t.Foes[0].Card.BlockBonus!=1))
                            throw new Exception("Knight cost or Block mismatch");
                        foreach(var enemy in t.Foes)ConfigureBlock(enemy.Card);
                        t.Connect(null,run);
                        for(int i=0;!t.Finished&&i<160;i++)
                        {
                            if(!t.Defense)t.Focus=t.OffensiveTarget(t.Living.OrderBy(a=>a.HP).First());
                            Issue(t);
                            var s=t.Defense?S.Block:S.Attack;
                            if(companions&&t.CanCall(policy=="sword"))t.Call(policy=="sword");
                            else if(t.CanCall(false))t.Call(false,false);
                            else if(companions&&t.CanCall(true))t.Call(true);
                            var choice=t.Defense?(t.Boxer?S.Bearer:hero==H.Minister?S.Light:
                                hero==H.BibleScholar?(t.Pending.All(x=>!x.Direct||x.Card.CanTableDodge)?S.Dodge:S.Reinforced):S.Block):
                                hero switch{H.FutureWarrior when policy!="noCleave"=>S.Cleave,H.Archaeologist=>S.Trap,H.ProdigalSon=>S.Flurry,_=>S.Attack};
                            if(policy=="heal"&&!t.Defense&&t.Hero.HP*2<=t.Hero.Max)choice=S.Prayer;
                            if(policy=="mixed"&&!t.Defense){
                                if(t.Living.Count()>1&&t.Options().Contains(S.Fire)&&t.Faith>=t.Cost(S.Fire))choice=S.Fire;
                                else if(t.Focus.HP>=5)choice=S.Serpent;
                            }
                            if(t.NeedQuestion&&t.Options().Contains(choice)&&t.Cost(choice)<=t.Faith)s=choice;
                            if(helper?.HP==0&&t.Faith>=10)t.Issue(GuardianOrder.Summon);
                            var pick=t.NeedQuestion?Answer(t.Defense):(1,true);
                            if((release||companions)&&t.NeedQuestion){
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
                                hp=t.Hero.HP;faith=t.Faith;
                                Promote();
                                t.Hero.HP=hp;t.Hero.Max=MaxHP();t.Level=t.Hero.Level=level;t.MaxFaith=MaxFP();t.Faith=faith;
                            }
                            if(comparison&&t.Defense&&t.NeedQuestion){
                                defenses++;threats+=t.Pending.Count(a=>a.Cost>0);
                            }
                            int old=t.Hero.HP;
                            t.Resolve(s,pick.Item1,pick.Item2);
                            if(escorts||comparison&&pair!=null){foreach(var roll in t.Rolls.Values)Record(roll);}else Record(t.CompanionRoll);
                            if(comparison){
                                roars+=t.Events.Count(e=>e.cue==T.Cue.Taunt);
                                waves+=t.Waves.Count;
                                foreach(var wave in t.Waves.Values){saves+=wave.Saves.Count;stuns+=wave.Saves.Count(a=>a.Stunned);}
                            }
                            if(s==S.Prayer)prayers++;
                            loss+=Math.Max(0,old-t.Hero.HP);
                            t.Next();
                        }
                        if(!t.Finished)throw new Exception("Formation stalled "+key);
                        pressure+=t.PressuredAttacks;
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
                    if(hp>0&&escorts)
                    {
                        pair?.Travel();
                        var finale=new T(hero,level,0,new[]{new T.Spec(BasicEnemy.Warrior,5,3,T.Role.Invoker)},5,seed+7000,b,hp,faith,int.Parse(route.First()[5]),weapon,gear.rank,escort:pair){Armor=gear,Pack=bag};
                        finale.Connect(null,run);finale.MaxFaith=MaxFP();finale.Faith=faith;
                        while(!finale.Finished&&turns++<160){
                            if(finale.CanCall(policy=="sword"))finale.Call(policy=="sword");
                            else if(finale.CanCall(policy!="sword"))finale.Call(policy!="sword");
                            Issue(finale);
                            var action=finale.Defense?S.Block:S.Attack;
                            if(finale.Defense&&finale.NeedQuestion&&finale.Options().Contains(S.Bearer)&&finale.Faith>=finale.Cost(S.Bearer))action=S.Bearer;
                            var reply=finale.NeedQuestion?Answer(finale.Defense):(1,true);
                            if(finale.NeedQuestion)finale.SetQuestion(action);
                            finale.Resolve(action,reply.Item1,reply.Item2);
                            foreach(var roll in finale.Rolls.Values)Record(roll);
                            finale.Next();
                        }
                        if(!finale.Finished)throw new Exception("Escort boss stalled");
                        won=finale.Won?1:0;endHP=finale.Hero.HP;
                    }
                    else if(hp>0)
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
                        if(comparison&&policy=="line")boss.FirstAdvancedSkill=AdvancedSkill.HoldTheLine;
                        if(comparison&&pair!=null){pair.Travel();boss.JoinDaniel(run,BoardChapter.Genesis,BasicEnemy.Warrior,seed+7000);}
                        for(int i=0;!boss.IsFinished&&i<160;i++)
                        {
                            bool incoming=boss.EnemyAction;
                            if(incoming)
                            {
                                if(comparison&&policy=="line")boss.GiveChapterOrder(T.Command.Line);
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
                                if(policy=="heal"&&boss.WarriorHealth*2<=boss.HeroMaxHealth&&boss.TryCommitFaith(1))prayers++;
                                else if((policy=="mixed"||policy=="bossOnly")&&boss.EnemyHealth>=4&&boss.TryCommitFaith(1))bossCasts++;
                                else if(!(slot!=0&&boss.TryCommitFaith(slot))&&!boss.TryCommitFaith(0))throw new Exception("Attack unavailable");
                            }
                            if(helper?.HP==0&&boss.Faith>=10)boss.Issue(GuardianOrder.Summon,run);
                            var pick=Answer(incoming);
                            for(int j=0;j<100&&(!boss.CanChooseAdvancedTier((QuestionDifficulty)(pick.Item1-1))||boss.LocksTier((QuestionDifficulty)(pick.Item1-1),QuestionDifficulty.VeryHard));j++)pick=Answer(incoming);
                            if(hints&&boss.RollInsight(new object(),(QuestionDifficulty)(pick.Item1-1),4,true)>0)
                                pick.Item2=Improve(pick.Item2,boss.Insight==2);
                            run.AddResolvedAnswerScore(pick.Item2,(QuestionDifficulty)(pick.Item1-1),12);
                            boss.PromoteHero(run.HeroLevel);
                            if(comparison&&incoming){defenses++;if(boss.TableMove!=FearSpecial.None)threats++;}
                            boss.ResolveTabletop(pick.Item2,(QuestionDifficulty)(pick.Item1-1),run);
                            if(comparison&&boss.ChapterWave!=null){waves++;saves+=boss.ChapterWave.Saves.Count;stuns+=boss.ChapterWave.Saves.Count(a=>a.Stunned);}
                            venom+=boss.PoisonLoss[0];
                            if(boss.Serpent?.Stunned==true)stun++;
                            if(boss.AttackAidPending)boss.ResolveAttackAid(true);
                            if(comparison&&boss.EscortFight!=null){foreach(var roll in boss.EscortFight.Rolls.Values)Record(roll);}
                            else Record(boss.CompanionRoll);
                            turns++;
                        }
                        if(!boss.IsFinished)throw new Exception("Boss stalled "+seed);
                        won=boss.EnemyHealth==0?1:0;endHP=boss.WarriorHealth;
                    }
                    telemetry?.WriteLine(string.Join("\t",hero,policy,adjustment,route.Key,index,defenses,threats,roars,waves,saves,stuns));
                    file.WriteLine(string.Join("\t",hero,policy,adjustment,route.Key,index,won,fights,level,hp,faith,armor,cakes,loot.Silver,loss,wear,questions,inn,repairs,turns,endHP,rests)+(escorts?$"\t{pair?.Falls??0}\t{pair?.Returns??0}\t{pair?.Intercepts??0}\t{pair?.Blocks??0}\t{pair?.Strikes??0}\t{pair?.Orders??0}":"")+(companions?$"\t{attempts}\t{hits}\t{crits}\t{assisted}\t{pressure}\t{prayers}":"")+(release?$"\t{snake}\t{fire}\t{bossCasts}\t{venom}\t{stun}":""));
                }
            }
            UnityEngine.Debug.Log("PASS Genesis route trials");
        }
    }
}
#endif
