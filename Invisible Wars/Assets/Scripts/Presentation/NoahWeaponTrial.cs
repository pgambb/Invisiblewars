#if NOAH_WEAPON_TRIAL
using System.Collections;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace InvisibleWars
{
    public sealed partial class BoardPrototypeController
    {
        private static HeroOccupation trialHero = InitialTrialHero();

        private static HeroOccupation InitialTrialHero()
        {
            var args = System.Environment.GetCommandLineArgs();
            if (System.Array.IndexOf(args, "-prodigal-trial") >= 0) return HeroOccupation.ProdigalSon;
            if (System.Array.IndexOf(args, "-minister-trial") >= 0) return HeroOccupation.Minister;
            if (System.Array.IndexOf(args, "-scholar-trial") >= 0) return HeroOccupation.BibleScholar;
            if (System.Array.IndexOf(args, "-archaeologist-trial") >= 0) return HeroOccupation.Archaeologist;
            return HeroOccupation.FutureWarrior;
        }

        private void PrepareEquipmentTrial()
        {
            if (trialHero == HeroOccupation.FutureWarrior) return;
            int level = trialHero == HeroOccupation.Archaeologist ? 4 : 6;
            run.AddScore(Mathf.Max(0, HeroOccupations.ScoreForLevel(level) - run.Score));
            treasures.Configure(run.HeroLevel, occupation);
            firstAdvancedSkill = trialHero switch
            {
                HeroOccupation.BibleScholar => AdvancedSkill.ScanWeakness,
                HeroOccupation.Minister => AdvancedSkill.Deliverance,
                HeroOccupation.ProdigalSon => AdvancedSkill.PressTheAttack,
                _ => AdvancedSkill.ImprovisedWeapon
            };
            warriorHealth = HeroMaxHealth;
            warriorFaith = BoardMaxFaith;
            RefillTrialItems();
        }

        private void RefillTrialItems()
        {
            foreach (var item in new[] { Treasure.SmoothStone, Treasure.LampOil, Treasure.HealingScroll })
                if (treasures.Count(item) == 0) treasures.TryAdd(item);
        }

        private IEnumerator OpenWeaponTrial()
        {
            yield return null;
            FinishStory();
            var panel = AddPanel("Trial opponents", boardPanel.transform,
                new Vector2(.12f, 1.11f), new Vector2(.88f, 2.75f));
            RpgUi.Frame(panel, new Color32(177, 137, 79, 190));
            if (trialHero != HeroOccupation.Minister) AddText("Choose opponent", panel, new Vector2(.02f,.71f),new Vector2(.45f,1)).text = "Choose an opponent";
            float left = .30f;
            foreach (var heroClass in new[] { HeroOccupation.FutureWarrior, HeroOccupation.Archaeologist, HeroOccupation.BibleScholar, HeroOccupation.Minister, HeroOccupation.ProdigalSon })
            {
                if (heroClass == trialHero) continue;
                AddButton(HeroOccupations.Name(heroClass), panel, left,left+.165f, () =>
                {
                    trialHero = heroClass;
                    UnityEngine.SceneManagement.SceneManager.LoadScene(ChapterScene(BoardChapter.Noah));
                },.71f,.98f);
                left += .173f;
            }
            if (trialHero == HeroOccupation.Minister)
                AddButton("Preview Resurrection", panel, .02f,.32f, () =>
                {
                    if (!moving && battle == null && !MenuIsOpen) StartCoroutine(PreviewMinisterRise());
                },.73f,.98f);
            var wrecker = Choice("Scaffold Wrecker / Timber mallet", BasicEnemy.ScaffoldWrecker, 2, .02f, .49f, .37f);
            Choice("Scaffold Wrecker / Banded maul", BasicEnemy.ScaffoldWrecker, 3, .51f, .98f, .37f);
            Choice("Rope Cutter / Work knife", BasicEnemy.RopeCutter, 2, .02f, .49f, .04f);
            Choice("Rope Cutter / Rope hook", BasicEnemy.RopeCutter, 3, .51f, .98f, .04f);
            EventSystem.current?.SetSelectedGameObject(wrecker.gameObject);
            while (true)
            {
                panel.gameObject.SetActive(run.Position == BoardSpace.Start && !moving && battle == null);
                yield return null;
            }

            Button Choice(string label, BasicEnemy enemy, int level, float left, float right, float bottom)
            {
                return AddButton(label, panel, left, right, () =>
                {
                    if (moving || battle != null || MenuIsOpen || run.Position != BoardSpace.Start) return;
                    if (trialHero != HeroOccupation.FutureWarrior) RefillTrialItems();
                    var encounter = run.Encounters.PlaceTrialOpponent(run.Position, enemy, level);
                    StartBattle(encounter);
                }, bottom, bottom + .29f);
            }
        }
        private IEnumerator PreviewMinisterRise()
        {
            moving = true;
            boardPanel.SetActive(false);
            HideBoardRenderers();
            battleStage.Show(BoardSpace.Warrior,occupation,BasicEnemy.ScaffoldWrecker,chapter,equipmentClip:EquippedCombatClip);
            yield return battleStage.ResurrectionActivation(reduceStoryMotion);
            battleStage.Hide();
            RestoreBoardRenderers();
            moving = false;
            boardPanel.SetActive(true);
            UpdateControls();
            EventSystem.current?.SetSelectedGameObject(rollButton.gameObject);
        }
    }
}
#endif
