#if UNITY_EDITOR
using System;
namespace InvisibleWars
{
    public sealed partial class TriviaBattle
    {
        internal static void GuardianStrikeQA()
        {
            foreach(int face in new[]{1,4}){
                var b=new TriviaBattle(false,20,10,12,HeroOccupation.BibleScholar,1);
                b.Elior=new EliorState(1);b.RandomIndex=_=>face-1;
                int before=b.EnemyHealth;
                b.GuardianFinish(true,2,false);
                if(b.CompanionRoll==null||b.CompanionRoll.Face!=face||
                    b.GuardianStrikeDamage!=before-b.EnemyHealth||
                    (face==1?b.GuardianStrikeDamage!=0:b.GuardianStrikeDamage<=0))
                    throw new Exception("Guardian strike resolved damage / die "+face);
                b.EnemyHealth=0;b.CompanionRoll=null;b.GuardianStrikeDamage=0;
                b.GuardianFinish(true,2,false);
                if(b.CompanionRoll!=null||b.GuardianStrikeDamage!=0)
                    throw new Exception("Guardian attacked defeated target");
            }
            int egyptCases = 0;
            foreach (var chapter in new[] { BoardChapter.Joseph, BoardChapter.Moses })
            foreach (int enemyRank in new[] { 0, 1, 2, 3 })
            {
                var battle = new TriviaBattle(enemyRank == 3, 30, 20, 8, HeroOccupation.BibleScholar, 8, FearSpecial.None);
                battle.ConfigureHero(7, 0, false, 0);
                battle.ConfigureFearRank((FearRank)enemyRank);
                battle.AssignFearMoves(BasicEnemy.Warrior, chapter, 1);
                battle.Elior = new EliorState(7);
                battle.RandomIndex = sides => sides - 1;
                battle.GuardianFinish(true, (int)QuestionDifficulty.Hard + 1, false);
                if (battle.CompanionRoll is not { Face: 4, Training: 1, Total: 7, Hit: true } ||
                    battle.GuardianStrikeDamage <= 0)
                    throw new Exception($"Level 7 Elior missed a Hard face 4 against {chapter} rank {enemyRank}");
                egyptCases++;
            }
            Tactical.CheckEgyptGuardianFollowUp();
            UnityEngine.Debug.Log($"PASS guardian hit/miss, no attack after victory, and Hard face 4 in {egyptCases} Egyptian rank fixtures");
        }
        internal sealed partial class Tactical
        {
            internal static void CheckEgyptGuardianFollowUp()
            {
                const int hard = (int)QuestionDifficulty.Hard + 1;
                foreach (var skill in new[] { Skill.Attack, Skill.Fire })
                {
                    bool rolledFour = false;
                    for (int seed = 1; seed <= 32; seed++)
                    {
                        var fight = new Tactical(HeroOccupation.BibleScholar, 7, BoardChapter.Moses,
                            new[] { new Spec(BasicEnemy.Warrior, 8, 3, Role.Skirmisher) }, 0, seed, new Balance(),
                            weapon: 2, guardian: new EliorState(7));
                        fight.Defense = false;
                        fight.NeedQuestion = true;
                        var target = fight.Focus = fight.Foes[0];
                        target.HP = target.Max = 30;
                        target.Evade = true;
                        fight.Offense(skill, hard, true);
                        int beforeGuardian = target.HP;
                        fight.FinishGuardian(hard, true, false);
                        if (fight.CompanionRoll?.Face != 4) continue;

                        if (fight.CompanionRoll.Total != 7 || !fight.CompanionRoll.Hit ||
                            beforeGuardian - target.HP != 2 || (skill == Skill.Attack) != (beforeGuardian == 30))
                            throw new Exception($"Egypt Hard face 4 after {skill}: hero loss {30 - beforeGuardian}, " +
                                $"Elior loss {beforeGuardian - target.HP}, Guard {target.Guard}, Soak {target.Soak}");
                        rolledFour = true;
                        break;
                    }
                    if (!rolledFour) throw new Exception($"Missing Egypt Hard face 4 for {skill}");
                }
                UnityEngine.Debug.Log("PASS Egyptian evasion stops normal melee, Call Fire Down connects, and Elior hits after both on Hard face 4");
            }
        }

        public static void GuardianQA()
        {
            void Require(bool ok,string step){if(!ok)throw new Exception("Elior: "+step);}
            for(int level=1;level<=15;level++){
                var g=new EliorState(level);
                Require(g.HP==10+level*2&&g.Faith==level+3,"starting stats");
                g.Hurt(999);
                Require(!g.Order(GuardianOrder.Summon,9,false,false),"insufficient Faith");
                Require(g.Order(GuardianOrder.Summon,10,false,false)&&g.Ghost&&!g.Active&&g.Faith==0,"spirit");
                int hp=g.HP;
                Require(!g.Guard(4,true,0)&&!g.Answer(4,false,false,false)&&hp==g.HP,"inactive protection");
                Require(!g.Answer(3,true,false,true)&&g.Answer(3,true,true,false)&&g.Active&&g.Faith==4,"return");
                g.Hurt(999);
                g.Travel();
                Require(!g.Active&&g.HP==4,"travel");
                for(int i=0;i<12;i++)g.Travel();
                Require(g.HP==g.Max&&g.Active&&g.Faith==g.Cap/2,"passive revival");
                g.StartFight();
                for(int v=1;v<=4;v++){
                    int caught=0;
                    for(int i=0;i<100;i++)if(g.Guard(v,true,i))caught++;
                    Require(caught==25+v*10,"watchful guard");
                }
                if(level<2)continue;
                g.Answer(1,true,true,false); // level 2 revives with 2 Faith, earn the third
                g.Hurt(5);
                Require(g.Order(GuardianOrder.Restore,0,false,false)&&!g.Guard(4,true,0),"restore");
                g.EndRound();
                Require(!g.Order(GuardianOrder.Restore,0,false,false),"cooldown");
                if(level==15)Require(g.Rescue(5,5)&&!g.Active&&!g.Rescue(5,5),"intervention");
            }
            UnityEngine.Debug.Log("PASS Elior levels 1-15, revival, interception, recovery and intervention");
            TabletopCombatQA.Run();
            EliorTrials();
        }
    }
}
#endif
