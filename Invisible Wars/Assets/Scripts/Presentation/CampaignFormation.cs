using System;
using System.Linq;
using UnityEngine;
using UnityEngine.UI;
using T=InvisibleWars.TriviaBattle.Tactical;

namespace InvisibleWars
{
    public sealed partial class BoardPrototypeController
    {

        private bool CanFightFormation => !constructFighting && battle!=null && (activeEncounter!=null||battle.IsBoss) &&
            (battle.IsBoss||activeEncounter?.Darkness!=null||BoardRun.UsesExploration(chapter)&&chapter!=BoardChapter.Moses) && !altarDefense &&
            !battle.IsPickpocket && !battle.GroveSpirit && !battle.IsAngelTrial &&
            (activeEncounter==null||activeEncounter!=run.Idol?.Bearer) && battle.Frogs==null && (race==null||battle.IsBoss) && crossingSpirit<0;
        // A roaming shadow is a single contact. Theft still follows the pickpocket sequence.
        private int FormationSize => battle?.IsBoss==true ? 3 : nightOpponent || activeEncounter?.Darkness!=null ? 1 : T.Limit(run.HeroLevel);

        private static T.Spec DarknessSpec(string creature,int level,int? rank=null,T.Role? role=null)=>
            new T.Spec(creature=="RoaringLion"?BasicEnemy.FutureThug:BasicEnemy.FalseProphet,level,rank??(creature=="RoaringLion"?1:0),role??(creature=="RoaringLion"?T.Role.Brute:T.Role.Corruptor)){Supernatural=true,Creature=creature};
        private static void ApplyDarknessBoss(T.Spec[] specs,int seed)
        {
            if((seed&1)==0)specs[1]=DarknessSpec("RoaringLion",specs[1].Level,1);
            if((seed&2)==0)specs[2]=DarknessSpec("UncleanSpirit",specs[2].Level,specs[2].Rank,T.Role.Mender);
        }
        private void BeginFormation()
        {
            var leader=activeEncounter;
            bool boss=battle.IsBoss;
            int seed=EnemyLoadoutSeed(leader,boss?battle.BossLevel:0);
            var random=new System.Random(seed);
            var roster=BoardEncounters.RosterFor(chapter);
            var specs=boss?T.BossFormation(run.HeroLevel,battle.BossLevel,seed):new T.Spec[FormationSize];
            if(!boss){
                specs[0]=leader.Darkness!=null?DarknessSpec(leader.Darkness,leader.Level):new T.Spec(leader.Enemy,leader.Level);
                // Additional fighters belong to this contact only. Never consume another map token.
                for(int i=1;i<specs.Length;i++)
                    specs[i]=new T.Spec(roster[random.Next(roster.Count)],Math.Max(1,leader.Level-1));
            }
            if(boss)ApplyDarknessBoss(specs,seed);
            var balance=new T.Balance();
            var t=new T(occupation,run.HeroLevel,chapter,specs,specs.Length-1,seed,balance,
                battle.WarriorHealth,battle.Faith,run.Fear,gear.Weapon,gear.Armor,gear.Storage.chestResistance,occupation==HeroOccupation.BibleScholar?run.Companion(run.HeroLevel):null,
                occupation==HeroOccupation.ProdigalSon?run.DanielParty():null,campaignBoss:boss?battle:null)
                {Pack=treasures,Gift=spiritGift,Learned=firstAdvancedSkill,Armor=gear.Worn(false)};
            t.Hero.Max=battle.HeroMaxHealth;
            t.Hero.HP=battle.WarriorHealth;
            t.MaxFaith=battle.MaxFaith;
            t.Faith=battle.Faith;
            // Creature contacts retain their rank-scaled profile; ordinary contacts retain campaign HP.
            if(specs[0].Creature==null)
                t.Foes[0].HP=t.Foes[0].Max=Math.Max(1,(battle.EnemyHealth*(boss?80:balance.hp[specs.Length-1])+50)/100);
            tactics=t;
            battle.SyncFormation(t);
            if(leader!=null)leader.Fought=true;
            HideBoardRenderers();
            boardPanel.SetActive(false);
            battlePanel.SetActive(false);
            SetBattleStageLayout(true);
            battleStage.Show(run.Position,occupation,boss?(BasicEnemy?)null:leader.Enemy,chapter,equipmentClip:EquippedCombatClip);
            battleStage.SetField(chapter,run.AtNight);
            prototypeAudio.SetCombat(true,boss,false);
            theater=battleStage.CreateTacticalField();
            LogGenesis("formation",string.Join(", ",t.Foes.Select(Title)));
            NewPhase();
        }
        private static bool FormationSupply(Treasure item)=>item is Treasure.HearthCake or Treasure.ElijahWater
            or Treasure.PiercingSpear or Treasure.OilAndWine or Treasure.ElijahGirdle or Treasure.ScribesBookmark or Treasure.LampOil;
        private void FormationItems()
        {
            if(PouchCovered||playingMoves||reviewing||trivia!=null)return;
            battle.SyncFormation(tactics);
            ShowPouch();
            if(pouchPanel.activeSelf)ClearTacticalUI();
        }
        private void AskFormation(QuestionDifficulty tier)
        {
            if(trivia!=null||playingMoves||reviewing)return;
            tactics.SetQuestion(tactic);
            var q=DrawCombatQuestion(tier);
            if(!q){DisplayTactics();return;}
            if(tactic==T.Skill.Throw)treasures.TryConsume(projectile.Value);
            OnlyPlates();
            nextQuestionSeconds=Math.Max(1,(q.IsOrdered?30d:TriviaAttempt.TimeLimitSeconds)
                -tactics.Delay-battle.TimerPenalty-BoardQuestionPenalty()+battle.BonusTreasureSeconds+battle.ConsumeGiftTime());
            OpenQuestion(q);
            if(q.Format==QuestionFormat.BookOrder)return;
            questionHeading.text=(tactics.Defense?"Shared defense":"Attack")+"   ·   "+tactics.Label(tactic)+"   ·   "+DifficultyName(tier);
        }
        private void ResolveFormationAnswer(TriviaAttempt attempt,string result)
        {
            chosenValue=(int)(wisdomOriginalTier??activeQuestion.Difficulty)+1;
            feedback=result+"   ·   "+activeQuestion.ScriptureReference;
            if(!attempt.IsCorrect && !activeQuestion.IsOrdered)
                feedback+="   ·   "+activeQuestion.Choices.First(c=>c.Id==activeQuestion.CorrectAnswerId).Text;
            tactics.Hero.HP=battle.WarriorHealth;
            tactics.Hero.Max=battle.HeroMaxHealth;
            tactics.MaxFaith=battle.MaxFaith;
            tactics.Faith=battle.Faith;
            tactics.Level=tactics.Hero.Level=run.HeroLevel;
            ResolveFormation(true,attempt.IsCorrect);
            LogGenesis("answer",$"{tactics.Round} | {tactic} | {activeQuestion.Difficulty} | {activeQuestion.Id} | {result} | {tactics.Report}");
            questionPanel.SetActive(false);
            trivia=null;activeQuestion=null;
            combatView=CombatView.Commands;
            StartCoroutine(PlayTactics());
        }
        private void ResolveFormation(bool question,bool correct)
        {
            var t=tactics;
            int hp=t.Hero.HP,paid=t.Spent;
            t.Resolve(tactic,question?chosenValue:1,correct);
            if(t.Spent>paid)RecordFaithPaid(t.Spent-paid);
            run.RecordWarriorDamage(Math.Max(0,hp-t.Hero.HP));
            gear=gear.WithWear(t.Armor.wear);
            battle.SyncFormation(t,question);
            if(t.Finished)feedback=(t.Won?"Victory":"Defeat")+"   ·   "+feedback;
        }
        private void FinishFormation()
        {
            bool won=tactics.Won;
            ClearFormation();
            if(won&&!battle.IsBoss)ContinueAfterVictory();
            else ShowBattleTurn();
        }
        private void ClearFormation()
        {
            ClearTacticalUI();
            foreach(var f in cast.Values.Where(f=>f.IdleCycle!=null))
                foreach(var frame in f.IdleCycle.Concat(f.Attack).Concat(f.Hit))if(frame)Destroy(frame);
            if(dummy)Destroy(dummy.gameObject);
            cast.Clear();
            tactics=null;reviewing=false;
        }
    }
}
