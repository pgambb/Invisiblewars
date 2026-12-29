#if UNITY_EDITOR
using System;
using System.Collections;
using System.Linq;
using System.Reflection;
using UnityEngine;
using T = InvisibleWars.TriviaBattle.Tactical;

namespace InvisibleWars
{
    public sealed partial class BoardPrototypeController
    {
        IEnumerator WatchmanWarningCheck()
        {
            StopAllCoroutines();
            storyRunning = moving = false;
            storyPanel.SetActive(false);
            if (occupationBackdrop) occupationBackdrop.SetActive(false);
            saveId = null;
            constructFighting = false;
            occupation = HeroOccupation.Watchman;
            chapter = BoardChapter.Genesis;

            void StartFixture(bool siege)
            {
                if (tactics != null) ClearFormation();
                CloseBattleView();
                battle = null;
                activeEncounter = null;
                run = new BoardRun(105, chapter) { SimulationLevel = 3 };
                warriorHealth = HeroMaxHealth;
                warriorFaith = BoardMaxFaith;
                var foe = new BoardEncounter(run.Position, BasicEnemy.Warrior, 2, FearSpecial.None, false);
                if (siege)
                {
                    run.RaiseAltar();
                    swarmOpponent = foe;
                }
                StartBattle(foe);
                if (enemyIntroPanel.activeSelf) BeginBattle();
                if (tactics == null || tactics.Siege != siege || siege && !formationAltar) throw new Exception("Warning fixture scenario");
            }

            void Answer(string id, bool correct, int tier)
            {
                var t = tactics;
                watchSkill = id;
                chosenValue = tier;
                tactic = t.Defense ? T.Skill.Block : T.Skill.Attack;
                t.SetQuestion(tactic);
                int questions = t.Questions;
                ResolveFormation(true, correct);
                if (t.Questions != questions + 1) throw new Exception("Warning must resolve one question");
                StartCoroutine(PlayTactics());
            }

            var advance = typeof(TriviaBattle).GetMethod("AdvanceTableAction", BindingFlags.Instance | BindingFlags.NonPublic);
            var stored = typeof(T).GetField("stored", BindingFlags.Instance | BindingFlags.NonPublic);
            foreach (int amount in new[] { 0, 150, 300 })
            {
                bool siege = amount == 300;
                StartFixture(siege);
                var t = tactics;
                while (playingMoves) yield return null;
                if (siege)
                    for (int i = 0; i < 6 && t.Book.EnemyAction; i++) advance.Invoke(t.Book, new object[] { run });
                t.Defense = false;
                t.First = t.NeedQuestion = true;
                t.Focus = t.Foes[0];
                t.Faith = BoardMaxFaith;
                stored.SetValue(t, amount);
                DisplayTactics();
                var aura = cast[t.Hero].BurdenAura;
                for (int i = 0; i < 16; i++) yield return null;
                Answer("Warning", true, 2);
                var ward = GetWatchWarning();
                bool wave = false, shield = false;
                while (playingMoves)
                {
                    if (aura.Visible != (amount > 0)) throw new Exception("Casting Warning changed aura visibility");
                    if (!wave && ward.Motion)
                    {
                        wave = true;
                        for (int i = 0; i < 12; i++) yield return null;
                        yield return $"Warning-{amount / 100f:0.0}-wave";
                    }
                    else if (!shield && ward.VisibleWard)
                    {
                        shield = true;
                        yield return $"Warning-{amount / 100f:0.0}-barrier";
                    }
                    else yield return null;
                }
                if (!wave || !shield || !t.WarningActive || t.Bank != amount)
                    throw new Exception($"Warning failed to preserve Burden and surface its barrier at {amount}");

                yield return $"Warning-{amount / 100f:0.0}-active";
                for (int phase = 0; phase < 3; phase++)
                {
                    reviewing = false;
                    t.Hero.HP = HeroMaxHealth;
                    t.Defense = t.First = t.NeedQuestion = true;
                    if (siege)
                    {
                        for (int i = 0; i < 6 && !t.Book.EnemyAction; i++) advance.Invoke(t.Book, new object[] { run });
                        for (int i = 0; i < t.Book.Frogs.Length; i++)
                        {
                            t.Book.Frogs[i].Altar = true;
                            t.Book.Frogs[i].Charged = false;
                        }
                        t.Book.SetProtection(false);
                        t.PrepareBook();
                    }
                    else
                    {
                        var attacker = t.Focus = t.Foes[0];
                        foreach (var foe in t.Foes)
                        {
                            foe.Done = foe != attacker;
                            foe.Target = t.Hero;
                            foe.Plan = T.Move.Strike;
                            foe.Power = foe.Card.TableMove = phase == 1 ? FearSpecial.AccusingVoice : FearSpecial.None;
                            foe.Damage = foe.Ordinary = 5;
                            foe.Strike = 3;
                        }
                    }

                    // Stop the hero-facing swarm with the normal correct Block so the
                    // shared Warning pool is available at the altar.
                    if (!siege && phase == 1){
                        var model = typeof(T).GetField("w", BindingFlags.Instance | BindingFlags.NonPublic).GetValue(t);
                        model.GetType().GetField("links", BindingFlags.Instance | BindingFlags.NonPublic).SetValue(model, 3);
                    }
                    Answer("Block", siege || phase == 2, siege ? 4 : 1);
                    var shot = watchShot;
                    bool ripple = false;
                    if (shot.warningPhases != 2-phase || !siege && phase == 1 &&
                        (shot.warningHero!=2 || shot.hits.All(h=>h.kind!=TableAttackKind.Area)) ||
                        !siege && phase==2 && !shot.hits.Any(h=>h.warningCheck))
                        throw new Exception($"Warning phase {phase} saved {shot.warningHero}, count {shot.warningPhases}");
                    if (!siege && phase!=2 && shot.warningHero == 0)
                        throw new Exception("An eligible hero attack used no Warning protection");
                    while (playingMoves)
                    {
                        bool atContact = siege ? ward.AltarRipple : ward.HeroRipple;
                        if (!ripple && atContact)
                        {
                            ripple = true;
                            if (phase <= 1)
                            {
                                yield return null;
                                yield return null;
                                yield return $"Warning-{amount / 100f:0.0}-"+(phase==0?"impact":"area");
                            }
                        }
                        yield return null;
                    }
                    if (phase == 0 && (!ripple || siege && shot.warningAltar <= 0))
                        throw new Exception($"Warning contact missing: siege={siege} hero={shot.warningHero} altar={shot.warningAltar}");
                    for (int i = 0; i < 8; i++) yield return null;
                }
                // The ward fades in seconds, independently of the editor frame rate.
                float fadeDeadline = Time.realtimeSinceStartup + 1.0f;
                while (ward.VisibleWard && Time.realtimeSinceStartup < fadeDeadline) yield return null;
                if (t.WarningActive || ward.VisibleWard) throw new Exception("Warning continued after expiry");
                yield return $"Warning-{amount / 100f:0.0}-expired";
                Debug.Log($"PASS Watchman's Warning at {amount / 100f:0.0} Burden, siege={siege}, capture, contact and three-phase expiry");
            }
        }
    }
}
#endif
