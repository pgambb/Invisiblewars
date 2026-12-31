using System;
using System.Linq;
using UnityEngine;
using UnityEngine.UI;
using T=InvisibleWars.TriviaBattle.Tactical;

namespace InvisibleWars
{
    public sealed partial class BoardPrototypeController
    {

        private bool CanFightFormation => !constructFighting && battle!=null &&
            (activeEncounter!=null||battle.IsBoss||battle.IsAngelTrial);
        // A roaming shadow is a single contact. Theft still follows the pickpocket sequence.
        private bool IdolBearerFormation => activeEncounter!=null&&activeEncounter==run.Idol?.Bearer;
        private bool ScriptedSoloFormation => IdolBearerFormation || battle?.GroveSpirit==true || battle?.IsPickpocket==true || battle?.IsAngelTrial==true || crossingSpirit>=0 || race!=null ||
            altarDefense || !BoardRun.UsesExploration(chapter) || chapter == BoardChapter.Moses && (nightOpponent || activeEncounter?.Darkness != null);

        private bool OrdinaryEgyptFormation => chapter == BoardChapter.Moses && activeEncounter != null &&
            battle?.IsBoss == false && battle.Frogs == null && !ScriptedSoloFormation;
        private bool EgyptChariotFormation => OrdinaryEgyptFormation && activeEncounter.IsPatrol;
        private int FormationSize => battle?.TwinCaptors==true ? 2 : battle?.IsBoss==true || battle?.Frogs!=null ? 3 : nightOpponent || activeEncounter?.Darkness!=null ||
            ScriptedSoloFormation ? 1 : EgyptChariotFormation ? Math.Min(2, battle.EnemyHealth) : T.Limit(run.HeroLevel);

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
            if(battle.Frogs!=null)
                for(int i=0;i<specs.Length;i++)specs[i]=DarknessSpec("UncleanSpirit",1,0,T.Role.Brute);
            else if(battle.IsAngelTrial)specs[0]=new T.Spec(BasicEnemy.Warrior,1);
            else if(battle.TwinCaptors)
            {
                specs[0]=new T.Spec(BasicEnemy.Warrior,leader.Level,2,T.Role.Brute);
                specs[1]=new T.Spec(BasicEnemy.Warrior,leader.Level,1,T.Role.Guardian);
            }
            else if (EgyptChariotFormation)
            {
                for (int i = 0; i < specs.Length; i++)
                    specs[i] = new T.Spec(leader.Enemy, leader.Level) { EncounterId = "MosesChariot" };
            }
            else if(!boss){
                specs[0]=leader.Darkness!=null?DarknessSpec(leader.Darkness,leader.Level):
                    new T.Spec(leader.Enemy,leader.Level,battle.GroveSpirit?2:ScriptedSoloFormation?battle.FormationRank:0,
                        battle.IsPickpocket?T.Role.Skirmisher:null);
                // Additional fighters belong to this contact only. Never consume another map token.
                for(int i=1;i<specs.Length;i++)
                    specs[i]=new T.Spec(roster[random.Next(roster.Count)],Math.Max(1,leader.Level-1));
                if (OrdinaryEgyptFormation)
                    foreach (var soldier in specs)
                        soldier.EncounterId = BoardEncounters.EgyptEncounterId(soldier.Type, false);
            }
            if(boss)
            {
                ApplyDarknessBoss(specs,seed);
                if(chapter==BoardChapter.Moses)specs[0].HostOverride=T.Host.Possessed;
            }
            else if(battle.GroveSpirit||crossingSpirit>=0)specs[0].HostOverride=T.Host.Spirit;
            else if(battle.IsAngelTrial)specs[0].HostOverride=T.Host.Fallen;
            if(battle.Frogs!=null)foreach(var frog in specs)frog.HostOverride=T.Host.Spirit;
            var balance=new T.Balance();
            var t=new T(occupation,run.HeroLevel,chapter,specs,battle.TwinCaptors?0:specs.Length-1,seed,balance,
                battle.WarriorHealth,battle.Faith,run.Fear,gear.Weapon,gear.Armor,gear.Storage.chestResistance,occupation==HeroOccupation.BibleScholar?run.Companion(run.HeroLevel):null,
                occupation==HeroOccupation.ProdigalSon&&!battle.IsAngelTrial?run.DanielParty():null,campaignBoss:boss||ScriptedSoloFormation?battle:null,armorWear:gear.Storage.armorWear)
                {Pack=treasures,Gift=spiritGift,Learned=firstAdvancedSkill};
            t.Hero.Max=battle.HeroMaxHealth;
            t.Hero.HP=battle.WarriorHealth;
            t.EnterAtHealth();
            t.MaxFaith=battle.MaxFaith;
            t.Faith=battle.Faith;
            if(battle.IsAngelTrial){t.Defense=false;t.NeedQuestion=true;}
            if (EgyptChariotFormation)
            {
                // Preserve the patrol's total HP across its separately targetable riders.
                for (int i = 0; i < specs.Length; i++)
                    t.Foes[i].HP = t.Foes[i].Max = battle.EnemyHealth / specs.Length +
                        (i < battle.EnemyHealth % specs.Length ? 1 : 0);
            }
            // Creature contacts retain their rank-scaled profile; ordinary contacts retain campaign HP.
            else if(!battle.TwinCaptors&&specs[0].Creature==null)
                t.Foes[0].HP=t.Foes[0].Max=Math.Max(1,(battle.EnemyHealth*(boss?80:balance.hp[specs.Length-1])+50)/100);
            tactics=t;
            if(occupation==HeroOccupation.Watchman)t.InitWatch(battle,seed);
            battle.SyncFormation(t);
            if (leader != null)
            {
                leader.Fought = true;
                leader.StartingAttackers = t.Foes.Count(foe => foe.Alive && foe.Data.Job != T.Role.Mender);
            }
            HideBoardRenderers();
            boardPanel.SetActive(false);
            battlePanel.SetActive(false);
            SetBattleStageLayout(true);
            battleStage.Show(run.Position,occupation,boss?(BasicEnemy?)null:leader?.Enemy,chapter,
                angelTrial:battle.IsAngelTrial,chariot:leader?.IsPatrol==true,enemyLevel:leader?.Level??1,weaponRank:gear.Weapon,equipmentClip:EquippedCombatClip,
                groveSpirit:battle.GroveSpirit,crossingSpirit:crossingSpirit);
            if(battle.IsPickpocket)battleStage.UsePilferer();
            battleStage.SetField(chapter,run.AtNight);
            prototypeAudio.SetCombat(true,boss||battle.GroveSpirit,crossingSpirit>=0);
            theater=battleStage.CreateTacticalField();
            if(battle.Frogs!=null)
            {
                formationAltar=Motif(theater,.316f,.515f,.484f,.738f,Color.white,SiegeFrame(3,0));
                formationAltar.raycastTarget=false;
                altarPose=0;
            }
            LogGenesis("formation",string.Join(", ",t.Foes.Select(Title)));
            LogGenesis("armor",$"trait={t.Armor.resistance} maxHP={t.Armor.MaxHP}");
            NewPhase();
        }
        private static bool FormationSupply(Treasure item)=>TreasureInventory.BattleRecoverySupply(item)
            || item is Treasure.RepairKit or Treasure.PiercingSpear
            or Treasure.ElijahGirdle or Treasure.ScribesBookmark or Treasure.LampOil
            or Treasure.HolyOil or Treasure.ElishaOil or Treasure.Remedy or Treasure.PrayerCloth
            or Treasure.BrassSerpent or Treasure.BronzeSerpent or Treasure.PaulHandkerchief or Treasure.TravelersCloak
            or Treasure.SmoothStone or Treasure.HedgeOfProtection or Treasure.SeamlessCoat or Treasure.JosephCoat
            or Treasure.GoliathSword or Treasure.JordanStone;
        private void FormationItems()
        {
            if(PouchCovered||playingMoves||reviewing||trivia!=null)return;
            battle.SyncFormation(tactics);
            ShowPouch();
            if(pouchPanel.activeSelf)ClearTacticalUI();
        }
        // Record legal question actions for this target before payment or ammo consumption.
        // Keep the existing question and answer rows compatible with older log readers.
        private string FormationChoice()
        {
            var t=tactics;
            var choices=t.Options().Where(s=>s!=T.Skill.Fieldcraft&&!t.Locked(s)&&
                (s!=T.Skill.Throw||TreasureInventory.Pool.Any(item=>AdvancedSkills.CanImprovise(item)&&treasures.Count(item)>0)))
                .Select(s=>s+":"+t.Cost(s));
            return $"{GameVersion.Current} | {(t.Defense?"defense":"attack")} | {tactic} | {t.Faith} | {string.Join(",",choices)}"+
                $" | {t.Focus.Id} | {t.Focus.Guard} | {t.Taunter?.Id} | {t.Living.Count()}";
        }

        private void AskFormation(QuestionDifficulty tier)
        {
            if(trivia!=null||playingMoves||reviewing)return;
            string choice=GenesisLogging?FormationChoice():null;
            tactics.SetQuestion(tactic);
            var q=ConstructOutcomePicker?SimulatedQuestion(tier):DrawCombatQuestion(tier);
            if(!q){DisplayTactics();return;}
            if(choice!=null)LogGenesis("skill-choice",choice);
            if(tactic==T.Skill.Throw)treasures.TryConsume(projectile.Value);
            nextQuestionSeconds=Math.Max(1,(q.IsOrdered?30d:TriviaAttempt.TimeLimitSeconds)
                -tactics.Delay-battle.TimerPenalty-BoardQuestionPenalty()+battle.BonusTreasureSeconds+battle.ConsumeGiftTime());
            OpenQuestion(q);
            if(q.Format==QuestionFormat.BookOrder)return;
            questionHeading.text=(tactics.Defense?"Shared defense":"Attack")+"   ·   "+(tactics.IsW?WatchAssets.Name(watchSkill):tactics.Label(tactic))+"   ·   "+DifficultyName(tier);
        }
        private void ResolveFormationAnswer(TriviaAttempt attempt,string result)
        {
            chosenValue=(int)(wisdomOriginalTier??activeQuestion.Difficulty)+1;
            feedback=ConstructOutcomePicker?result:result+"   ·   "+activeQuestion.ScriptureReference;
            if(!ConstructOutcomePicker && !attempt.IsCorrect && !activeQuestion.IsOrdered)
                feedback+="   ·   "+activeQuestion.Choices.First(c=>c.Id==activeQuestion.CorrectAnswerId).Text;
            tactics.Hero.HP=battle.WarriorHealth;
            tactics.Hero.Max=battle.HeroMaxHealth;
            tactics.MaxFaith=battle.MaxFaith;
            tactics.Faith=battle.Faith;
            tactics.Level=tactics.Hero.Level=run.HeroLevel;
            int previousHP=tactics.Foes.Sum(x=>x.HP);
            int spent=tactics.Spent;
            // Before resolution, since a siege answer can roll the next block immediately.
            if(!battle.IsAngelTrial && !ConstructOutcomePicker)
            {
                var order=tactics.Initiative;
                order.RecordAnswer(attempt);
                if(GenesisLogging)LogGenesis("initiative",FormattableString.Invariant(
                    $"round={tactics.Round} next={order.NextRoll} answers={order.Answers} accuracy={order.Accuracy:F3} meanElapsed={order.MeanElapsed:F3} score={order.Score} net={order.Net}"));
            }
            ResolveFormation(true,attempt.IsCorrect);
            if(tactics.DefenseFaithEarned>0&&currentLearning!=null)currentLearning.Outcome+="  ·  +1 Faith";
            LogGenesis("answer",$"{tactics.Round} | {tactic} | {activeQuestion.Difficulty} | {activeQuestion.Id} | {result} | {tactics.Report}");
            if(GenesisLogging)
            {
                if (tactics.Companion != null && tactics.Rolls.TryGetValue(tactics.Companion, out var roll))
                {
                    var strike = tactics.Events.LastOrDefault(e => e.from == tactics.Companion && e.cue is T.Cue.Attack or T.Cue.Swing);
                    LogGenesis("companion-roll", $"Elior | {tactic} | {roll.LogDetails} | {strike.to?.Name} | {strike.text}");
                }
                // Net formation HP includes companions and healing during resolution.
                int loss=previousHP-tactics.Foes.Sum(x=>x.HP);
                LogGenesis("skill-impact",$"{tactic} | {tactics.Spent-spent} | {loss} | {tactics.Living.Count()} | {tactics.Questions}");
            }
            questionPanel.SetActive(false);
            trivia=null;activeQuestion=null;
            combatView=CombatView.Commands;
            StartCoroutine(PlayTactics());
        }
        private void ResolveFormation(bool question,bool correct)
        {
            var t=tactics;
            int hp=t.Hero.HP,paid=t.Spent,armorBefore=gear.Worn(false).HP;
            if(t.IsW&&!battle.IsAngelTrial)
            {
                watchShot=t.Play(question?watchSkill:"Next",question?chosenValue:1,correct,battle.Protecting,true);
                if (watchShot?.asked == true && cast.TryGetValue(t.Hero, out var actor))
                    actor.BurdenAura?.BeginShot(watchShot);
            }
            else t.Resolve(tactic,question?chosenValue:1,correct);
            if(battle.IsPickpocket&&question)
            {
                var thief=t.Foes[0];
                battle.PrepareTacticalTheft(thief,t.Hero.HP);
                feedback+=ResolvePickpocket(correct);
                thief.Fear=battle.TacticalThiefFear;
                t.World=run.Fear;
            }
            if(t.Spent>paid)RecordFaithPaid(t.Spent-paid);
            run.RecordWarriorDamage(Math.Max(0,hp-t.Hero.HP));
            gear=gear.WithWear(t.Armor.wear);
            LogArmorWear(armorBefore, tactic.ToString());
            battle.SyncFormation(t,question);
            if(t.Finished)feedback=(t.Won?"Victory":"Defeat")+"   ·   "+feedback;
        }
        private void SpendSupplyPhase(bool removedTaunt)
        {
            tactics.AfterSupply(removedTaunt);
            gear=gear.WithWear(tactics.Armor.wear);
        }
        private void FinishFormation()
        {
            bool won=tactics.Won;
            if(!won)
            {
                var last=tactics.Events.LastOrDefault(e=>e.to==tactics.Hero&&e.hp==0&&tactics.Foes.Contains(e.from));
                if(last.from!=null)finalBlow=$"Final blow   ·   {Title(last.from)}   ·   {last.text}";
            }
            ClearFormation();
            if(won&&!battle.IsBoss)ContinueAfterVictory();
            else ShowBattleTurn();
        }
        private void ClearFormation()
        {
            if(tactics?.Guardian?.Maintaining>0)tactics.ReleaseChains();
            ClearJudgment();
            ClearTacticalUI();
            foreach(var f in cast.Values.Where(f=>f.IdleCycle!=null))
                foreach(var frame in f.IdleCycle.Concat(f.Attack).Concat(f.Hit))if(frame)Destroy(frame);
            if(dummy)Destroy(dummy.gameObject);
            cast.Clear();
            tactics=null;reviewing=false;
        }
    }
}
