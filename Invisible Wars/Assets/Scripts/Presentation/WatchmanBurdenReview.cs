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
        IEnumerator WatchmanBurdenCheck()
        {
            StopAllCoroutines();
            storyRunning = moving = false;
            storyPanel.SetActive(false);
            if (occupationBackdrop) occupationBackdrop.SetActive(false);
            saveId = null;
            constructFighting = false;
            occupation = HeroOccupation.Watchman;
            chapter = BoardChapter.Genesis;
            run = new BoardRun(105, chapter) { SimulationLevel = 2 };
            warriorHealth = HeroMaxHealth;
            warriorFaith = BoardMaxFaith;
            StartBattle(new BoardEncounter(run.Position, BasicEnemy.Warrior, 1, FearSpecial.None, false));
            beginBattleButton.onClick.Invoke();
            while (playingMoves) yield return null;

            var t = tactics;
            var aura = cast[t.Hero].BurdenAura;
            var stored = typeof(T).GetField("stored", BindingFlags.Instance | BindingFlags.NonPublic);
            var victim = t.Foes[0];
            const int settle = 14;

            void Stage(int value)
            {
                reviewing = false;
                stored.SetValue(t, value);
                DisplayTactics();
            }

            void Prepare(bool defense)
            {
                reviewing = false;
                t.Defense = defense;
                t.First = t.NeedQuestion = true;
                t.Faith = BoardMaxFaith;
                t.Hero.HP = HeroMaxHealth;
                t.Focus = victim;
                foreach (var foe in t.Foes)
                {
                    foe.HP = 26;
                    foe.Max = 100;
                    foe.Guard = 0;
                    foe.Evade = false;
                    foe.ProtectedBy = null;
                    foe.Done = foe != victim;
                    foe.Target = t.Hero;
                    foe.Plan = T.Move.Strike;
                    foe.Strike = 2;
                    foe.Damage = foe.Ordinary = 4;
                    foe.Power = FearSpecial.None;
                    foe.Card.TableMove = FearSpecial.None;
                }
                DisplayTactics();
            }

            for (int amount = 0; amount <= 300; amount += 50)
            {
                Stage(amount);
                for (int frame = 0; frame < settle; frame++) yield return null;
                float expected = amount / 300f;
                if (Mathf.Abs(aura.Power - expected) > .025f || aura.Visible != (amount > 0))
                    throw new InvalidOperationException($"Unexpected Burden aura at {amount / 100f:0.0}/3");
                yield return $"Burden-{amount / 100f:0.0}-day";
                for (int frame = 0; frame < 10; frame++) yield return null;
            }

            IEnumerator Action(string name, string id, bool defense, bool correct, int amount, int spend = 0)
            {
                Prepare(defense);
                bool expectPersistence = defense && amount > 0;
                if (name == "Altar-Call-rebound") { victim.HP = 20; victim.Max = 200; }
                Stage(amount);
                for (int frame = 0; frame < settle; frame++) yield return null;
                watchSkill = id;
                tactic = defense ? id == "Dodge" ? T.Skill.Dodge : T.Skill.Block : T.Skill.Attack;
                t.SetQuestion(tactic);
                chosenValue = 4;
                ResolveFormation(true, correct);
                var shot = watchShot;
                if (shot == null || shot.spent != spend || shot.def != defense || shot.ok != correct)
                    throw new Exception("Incorrect staged Watchman outcome for " + name);
                if (name == "Altar-Call-rebound" && (!shot.landed || shot.dead || shot.after < 100))
                    throw new Exception("Altar Call did not rebound");
                if (name == "Damage-reaction" && shot.loss == 0)
                    throw new Exception("Damage reaction did not take damage");
                StartCoroutine(PlayTactics());
                bool captured = false;
                int frames = 0;
                while (playingMoves)
                {
                    if (expectPersistence && !aura.Visible)
                        throw new Exception("Burden aura disappeared during " + name);
                    if (!captured && (spend > 0 ? aura.Releasing : frames >= 11))
                    {
                        captured = true;
                        yield return name;
                    }
                    else yield return null;
                    frames++;
                }
                if (frames < 9 || !captured)
                    throw new Exception("Watchman presentation did not play: " + name);
                for (int frame = 0; frame < settle; frame++) yield return null;
                if (Mathf.Abs(aura.Power - t.VisualBurden / 300f) > .025f)
                    throw new Exception("Aura did not settle to the remaining Burden in " + name);
                Debug.Log($"PASS Watchman aura {name} {amount / 100f:0.0} -> {t.VisualBurden / 100f:0.0}");
            }

            for (int turn = 0; turn < 2; turn++)
            {
                Prepare(false);
                Stage(100 + 50 * turn);
                int questions = t.Questions;
                var hold = t.Menu().Single(choice => choice.id == "Hold");
                if (!hold.legal) throw new Exception("Consecutive Hold Ground was blocked before full Burden");
                WatchSelect(hold);
                if (t.Questions != questions) throw new Exception("Hold Ground asked an offensive question");
                for (int frame = 0; frame < settle; frame++)
                {
                    if (!aura.Visible) throw new Exception("Hold Ground removed the aura");
                    yield return null;
                }
                yield return $"Hold-Ground-{turn + 1}";
                var block = Action(turn == 0 ? "Stand-Firm" : "Power-Punch-Block",
                    turn == 0 ? "Stand" : "Block", true, true, t.Bank);
                while (block.MoveNext()) yield return block.Current;
            }

            foreach (var clip in new[] {
                Action("Dodge-movement", "Dodge", true, true, 250),
                Action("Damage-reaction", "Block", true, false, 200),
                Action("Partial-Hook-Strike", "Hook", false, true, 150, 1),
                Action("Full-Hook-Strike", "Hook", false, true, 300, 3),
                Action("Altar-Call-rebound", "Call", false, true, 200, 2),
                Action("Altar-Call-miss", "Call", false, false, 300, 3)
            })
                while (clip.MoveNext()) yield return clip.Current;

            battleStage.SetField(chapter, true);
            Stage(300);
            for (int frame = 0; frame < 30; frame++) yield return null;
            yield return "Burden-3.0-night";
            for (int frame = 0; frame < 12; frame++) yield return null;
            reduceStoryMotion = true;
            Stage(250);
            yield return null;
            Stage(300);
            yield return null;
            if (!aura.Visible || aura.Burst > 0)
                throw new Exception("Reduced motion must retain charge without the full-charge burst");
            yield return "Burden-3.0-reduced-motion";
            Debug.Log("PASS Watchman Burden half-point milestones, consecutive Hold Ground, daylight, night and reduced motion");
        }
    }
}
#endif
