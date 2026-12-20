#if UNITY_EDITOR
using System;
using UnityEngine;

namespace InvisibleWars
{
    public sealed partial class TriviaBattle
    {
        internal static void VerifyClassBalance()
        {
            void Check(bool value, string message)
            {
                if (!value) throw new Exception("Class balance: " + message);
            }
            foreach (var (hero,hp,faith) in new[] {
                (HeroOccupation.FutureWarrior,18,10), (HeroOccupation.ProdigalSon,16,1),
                (HeroOccupation.Archaeologist,14,8), (HeroOccupation.Minister,12,14),
                (HeroOccupation.BibleScholar,10,12) })
                Check(HeroOccupations.MaxHealth(hero)==hp && HeroOccupations.MaxFaith(hero)==faith,"starting values "+hero);
            int[] expectedWater = { 11,14,18,21 };
            int[] expectedCake = { 11,15,19,22 };
            var run = new BoardRun(123);
            TriviaBattle Setup(HeroOccupation hero, bool attack, int lvl=10, int? faith=null)
            {
                var b = new TriviaBattle(false,100,HeroOccupations.MaxHealth(hero,lvl),
                    faith ?? HeroOccupations.MaxFaith(hero,lvl),hero,10);
                b.ConfigureHero(lvl,0,false,0);
                b.ConfigureFearRank(FearRank.SubBoss);
                b.FirstAdvancedSkill = AdvancedSkill.HoldTheLine;
                int init=0;
                b.RandomIndex = sides => sides==6 ? ((init++%2==0)==attack ? 5 : 0) : sides-1;
                b.StartTabletop(true,run,true);
                b.IncomingWeapon=6;
                b.EnemyStrike=4;
                return b;
            }
            for (int roll=1;roll<=4;roll++)
            {
                var knight=Setup(HeroOccupation.FutureWarrior,true,15);
                knight.WarriorHealth=1;
                Check(knight.TryUseTreasure(Treasure.HearthCake,run,healingRoll:roll) &&
                    knight.WarriorHealth==1+expectedCake[roll-1] && knight.EnemyAction,"cake roll "+roll);
                var minister=Setup(HeroOccupation.Minister,true,15,0);
                Check(minister.TryUseTreasure(Treasure.ElijahWater,run,healingRoll:roll) &&
                    minister.Faith==expectedWater[roll-1] && minister.EnemyAction,"water roll "+roll);
                Check(TreasureInventory.ProvisionRecovery(1,roll)==1,"minimum provision");
            }
            foreach(HeroOccupation hero in Enum.GetValues(typeof(HeroOccupation)))
            {
                var items=new TreasureInventory();
                items.Configure(1,hero);
                items.GrantGenesisSupplies();
                Check(items.Count(Treasure.HearthCake)==3 && items.Count(Treasure.ElijahWater)==3,"starting supplies "+hero);
                var consumer=Setup(hero,true);
                consumer.WarriorHealth-=5;
                Check(items.TryUse(Treasure.HearthCake,consumer,run,4) && consumer.WarriorHealth==consumer.HeroMaxHealth &&
                    items.Count(Treasure.HearthCake)==2 && consumer.EnemyAction,"item action "+hero);
                for(int i=0;i<4;i++)
                foreach(bool right in new[]{true,false})
                {
                    var b=Setup(hero,true);
                    var tier=(QuestionDifficulty)i;
                    int initial=b.Faith;
                    Check(b.TableGuard==4 && b.TryPowerStrike(false) && !b.TryPowerStrike(false),"commit power "+hero);
                    Check(b.Faith==initial-b.PowerStrike.Cost && b.HitBonus>=3,"cost and accuracy");
                    int expected=b.TableBaseDamage(tier);
                    b.ResolveTabletop(right,tier,run);
                    Check(100-b.EnemyHealth==(right?expected:0),"landed/preview "+hero+" "+tier);
                    Check(b.Faith==initial-b.PowerStrike.Cost+(right?i:0),"net spend "+hero+" "+tier);
                }
                var guard=Setup(hero,false);
                guard.TableMove=FearSpecial.TwinCut;
                Check(guard.TryPowerDefense() && !guard.TryPowerDefense(),"defensive power "+hero);
                guard.RandomIndex=_=>0;
                int hp=guard.WarriorHealth;
                guard.ResolveTabletop(true,QuestionDifficulty.Easy,run);
                if(hero==HeroOccupation.Minister) Check(hp-guard.WarriorHealth==1,"Easy greater shield");
                if(hero==HeroOccupation.Archaeologist) Check(guard.LastDisarmed && guard.EnemyHealth==100 && hp-guard.WarriorHealth==2,"powered disarm");
                if(hero==HeroOccupation.FutureWarrior) Check(guard.TimerPenalty==5,"Brace");
                if(hero==HeroOccupation.ProdigalSon) Check(guard.LastParryCounterDamage==1,"Redirect");
            }
            var legacy = Setup(HeroOccupation.ProdigalSon,true,15,43);
            Check(legacy.Faith==43 && legacy.TryPowerStrike(false) && legacy.MaxFaith==35, "old excess remains spendable");
            legacy.ResolveTabletop(true,QuestionDifficulty.VeryHard,run);
            Check(legacy.Faith==35, "cannot refill legacy surplus");
            var prodigal=Setup(HeroOccupation.ProdigalSon,true);
            int before=prodigal.PersonalFear;
            Check(prodigal.TryPowerStrike(true),"disruption unlocked");
            prodigal.ResolveTabletop(true,QuestionDifficulty.VeryHard,run);
            Check(prodigal.PersonalFear<=before-2,"drain enemy Fear");
            foreach (int answer in new[]{1,2,3,4})
            {
                var parry=Setup(HeroOccupation.ProdigalSon,false);
                Check(parry.TrySelectTableReaction(TableReaction.Parry),"direct attack");
                parry.RandomIndex=_=>0;
                parry.ResolveTabletop(true,(QuestionDifficulty)(answer-1),run);
                Check(parry.initiativeReward==Math.Max(0,answer-2),"counter initiative");
            }
            for(int n=0;n<=4;n++)
            {
                var inn=new InnStay(12,12,0,7);
                for(int i=0;i<4;i++) inn.TryRecordAnswer(i<n);
                Check(inn.Healing==0 && inn.FaithRecovered==(7*n+2)/4,"Faith-only inn "+n);
            }
            foreach(BasicEnemy enemy in Enum.GetValues(typeof(BasicEnemy)))
            {
                var b=Setup(HeroOccupation.ProdigalSon,false);
                b.AssignFearMoves(enemy,BoardChapter.Genesis,1);
                foreach(var move in new[]{FearSpecial.CinderWave,FearSpecial.FirebrandCharge,FearSpecial.RainingArrows})
                {
                    b.TableMove=move;
                    Check(!b.CanTableParry && !b.TryPowerDefense(),"illegal parry "+enemy);
                }
            }
            Debug.Log("PASS class balance powers, recovery, supplies, restrictions and prices");
        }
    }
}
#endif
