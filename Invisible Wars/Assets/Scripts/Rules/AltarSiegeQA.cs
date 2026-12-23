#if UNITY_EDITOR || INVISIBLE_WARS_CONSTRUCT
using System;
using System.Linq;
namespace InvisibleWars
{
    internal static class AltarSiegeQA
    {
        internal static void CheckStationaryFieldActions()
        {
            void Check(bool ok,string label){if(!ok)throw new Exception("Stationary field action: "+label);}
            BoardRun Landing(BoardChapter chapter){
                var run=new BoardRun(33,chapter);
                foreach(var enemy in run.Encounters.All)enemy.Defeat();
                var visited=new System.Collections.Generic.HashSet<BoardSpace>();
                for(int i=0;i<80;i++){
                    Check(run.TryRoll(1,true),"fixture roll");
                    visited.Add(run.Position);
                    if(run.NeedsRoute)Check(run.TryChooseRoute(run.TravelOptions.Where(p=>!visited.Contains(p)).DefaultIfEmpty(run.TravelOptions[0]).First()),"fixture route");
                    Check(run.TryStep(out _),"fixture step");
                    run.FinishMovement();
                    if(run.CanBuildAltar&&run.CanSearch&&run.CanRest)return run;
                }
                throw new Exception("No empty ground fixture: "+chapter);
            }
            foreach(var chapter in new[]{BoardChapter.Genesis,BoardChapter.Noah,BoardChapter.Abraham}){
                var run=Landing(chapter);var home=run.Position;
                for(int stone=0;stone<3;stone++){run.SpendFieldDay();run.FinishAltarQuestion(true);}
                int rests=run.RestsLeft;
                Check(run.CanBuildAltar&&run.AltarStages==3,"last stone initially available");
                Check(run.TryRoll(4,true)&&run.Position==home,"roll stays on altar");
                Check(run.CanBuildAltar,"rolling without moving preserves altar action");
                run.FinishMovement();
                Check(run.CanBuildAltar&&run.AltarStages==3&&run.RestsLeft==rests,"ending movement preserves progress and budget");
                run.SpendFieldDay();run.FinishAltarQuestion(true);
                Check(run.AltarStanding&&run.AltarSpace==home,"fourth stone completes original altar");

                var leaving=Landing(chapter);leaving.FinishAltarQuestion(true);
                Check(leaving.TryRoll(1,true),"leaving roll");
                if(leaving.NeedsRoute)Check(leaving.TryChooseRoute(leaving.TravelOptions[0]),"leaving route");
                Check(leaving.TryStep(out _)&&leaving.AltarStages==0,"actual movement still collapses unfinished altar");

                var spent=Landing(chapter);Check(spent.TrySearch(),"initial search");
                while(spent.RestsLeft>0)spent.SpendFieldDay();
                for(int i=0;i<2;i++){Check(spent.TryRoll(2,true),"repeat roll");spent.FinishMovement();}
                Check(!spent.CanSearch&&!spent.CanRest&&spent.RestsLeft==0,"rolling cannot refill spent field actions");
                var start=new BoardRun(33,chapter);
                Check(start.TryRoll(2,true),"start roll");start.FinishMovement();
                Check(!start.CanBuildAltar&&!start.CanSearch&&!start.CanRest,"rolling cannot invent an eligible landing");
            }
            UnityEngine.Debug.Log("PASS stationary field actions: three chapters; roll/end without movement, fourth altar stone, leaving collapse, spent actions and invalid ground");
        }

        internal static void Verify()
        {
            void Assert(bool ok, string label) { if (!ok) throw new Exception("Siege " + label); }
            foreach (var hero in (HeroOccupation[])Enum.GetValues(typeof(HeroOccupation)))
            {
                var save=new CampaignCheckpoint{health=hero==HeroOccupation.Minister?11:hero==HeroOccupation.BibleScholar?10:12,
                    faith=hero==HeroOccupation.ProdigalSon?1:0,inventory=Array.Empty<CampaignCheckpoint.ItemStack>()};
                var pack=new TreasureInventory();
                pack.Configure(1,hero);
                Assert(save.SupplyLegacyStart(BoardChapter.Genesis,hero,pack) &&
                    pack.Count(Treasure.ElijahWater)==3 && pack.Count(Treasure.HearthCake)==3 &&
                    !save.SupplyLegacyStart(BoardChapter.Genesis,hero,pack),"legacy provisions");
            }
            for(int tier=0;tier<4;tier++)
            {
                var world=new BoardRun(99);
                world.AdjustConstructWorldFear(20-world.Fear);
                var boss=new TriviaBattle(true,50,18,0,HeroOccupation.FutureWarrior,1);
                boss.ConfigureFearRank(TriviaBattle.FearRank.ChapterBoss);
                boss.DeductSummons(3);
                int init=0;
                boss.RandomIndex=n=>n==6 && ++init%2==0?5:0;
                boss.StartTabletop(true,world,true);
                Assert(boss.Gathering && !boss.EnemyAction && boss.Turn==BattleTurn.ChooseAction &&
                    boss.TryCommitFaith(0),"gather offers attack");
                int hp=boss.WarriorHealth, personal=boss.PersonalFear;
                boss.ResolveTabletop(true,(QuestionDifficulty)tier,world);
                Assert(!boss.LastTableDefense && !boss.EnemyAction && !boss.Gathering &&
                    boss.Turn==BattleTurn.ChooseAction && boss.RoundNumber==1,"normal hero action preserved");
                if (tier==3) Assert(boss.EnemyHealth<50 && boss.Faith>0,"attack hits and earns Faith");
                int drawn=new[]{4,2,1,0}[tier];
                Assert(world.Fear==20-drawn && boss.PersonalFear==personal+drawn && boss.WarriorHealth==hp,"draw conservation");
            }
            var siege=new BoardRun(22);
            siege.RaiseAltar();
            var spirits=new TriviaBattle(false,12,18,0,HeroOccupation.FutureWarrior,1);
            int roll=0;
            spirits.RandomIndex=n=>n==6 && ++roll%2==0?5:0;
            spirits.StartSiege();
            spirits.StartTabletop(true,siege,true);
            for(int j=0;j<3;j++)
            {
                var spirit=spirits.Frogs[j];
                spirit.Fear=3;
                spirit.Charged=true;
                Assert(spirit.Damage==3-j,"distinct attack");
                spirit.Altar=j==1;
            }
            spirits.Frogs[0].Charged=false;
            spirits.SetProtection(false);
            Assert(spirits.ScramblesAnswers && !spirits.CanTableParry,"Prophet confusion");
            spirits.ResolveTabletop(true,QuestionDifficulty.Hard,siege);
            Assert(siege.AltarHp==10 && spirits.Frogs[1].Fear==0,"devour");
            spirits.TryCommitFaith(0);
            spirits.ResolveTabletop(false,QuestionDifficulty.Easy,siege);
            Assert(spirits.BlessingDimmed,"stolen blessing");
            var board=new BoardRun(123);
            board.RaiseAltar();
            board.SiegeTurn(); board.SiegeTurn();
            Assert(board.Swarm==null,"grace");
            var remaining=board.Encounters.All.Where(e=>!e.Defeated).ToArray();
            Assert(remaining.Length>0,"populated board");
            foreach (var foe in remaining)
            {
                board.SiegeTurn();
                Assert(!board.Swarm.HasValue && board.Waves==0,"no summon while a regular enemy survives");
                foe.Defeat();
            }
            board.SiegeTurn();
            Assert(board.Swarm==BoardSpace.Boss && board.Waves==1,"summon after final enemy");
            board.Swarm=null;
            board.SiegeTurn(); board.SiegeTurn();
            Assert(board.Swarm==null,"wave cooldown");
            board.SiegeTurn();
            Assert(board.Swarm==BoardSpace.Boss && board.Waves==2,"second wave");
            board.HurtAltar(4);
            Assert(board.AltarDrain==3,"integrity");
            board.FinishAltarQuestion(true);
            Assert(board.AltarHp==11,"repair");
            board.HurtAltar(12);
            Assert(!board.AltarStanding && board.Swarm==null,"disperse");
            foreach (var hero in (HeroOccupation[])Enum.GetValues(typeof(HeroOccupation)))
            foreach (int accuracy in new[]{45,72})
            {
            int victories=0, lost=0, fallen=0;
            for (int i=0;i<500;i++)
            {
                var random=new Random(i);
                var run=new BoardRun(123);
                run.RaiseAltar();
                var b=new TriviaBattle(false,12,HeroOccupations.MaxHealth(hero),0,hero,1);
                b.RandomIndex=random.Next;
                b.StartSiege();
                b.StartTabletop(true,run,true);
                Assert(b.Faith==1,"opening blessing");
                for (int turn=0;turn<70 && !b.IsFinished;turn++)
                {
                    bool defend=b.EnemyAction;
                    var f=b.Frogs;
                    if (b.CanRedirect) b.SetProtection(i%2==0);
                    var before=f.Select(x=>x.Hp).ToArray();
                    int altar=run.AltarHp;
                    int harm=defend && !b.Protecting ? f.Where(x=>x.Altar).Sum(x=>x.Damage):0;
                    if(defend)
                    {
                        int hits=f.Count(x=>x.Hp>0 && (b.Protecting || !x.Altar));
                        Assert(b.EnemyStrike>=hits && b.EnemyStrike<=hits+3,"combined d4");
                        Assert(b.IncomingWeapon==f.Sum(x=>x.Damage)-harm,"damage");
                        b.CommitTableDefense();
                    }
                    else Assert(b.TryCommitFaith(0),"commit attack");
                    b.ResolveTabletop(random.Next(100)<accuracy,QuestionDifficulty.Hard,run);
                    if (b.AttackAidPending) b.ResolveAttackAid(false);
                    Assert(run.AltarHp==Math.Max(0,altar-harm),"single defense");
                    Assert(b.EnemyHealth==f.Sum(x=>x.Hp),"total health");
                    Assert(f.All(x=>x.Fear>=0 && x.Fear<=3),"fear");
                    if (!defend) Assert(f.Where((x,k)=>x.Hp!=before[k]).Count()<=1,"no spill");
                }
                Assert(b.IsFinished,"termination");
                if (!run.AltarStanding) lost++;
                else if (b.WarriorHealth<=0) fallen++;
                else victories++;
            }
            System.Console.WriteLine($"Siege {hero} {accuracy}% 500 runs, held {victories}, altar lost {lost}, hero lost {fallen}");
            }
        }
    }
}
#endif
