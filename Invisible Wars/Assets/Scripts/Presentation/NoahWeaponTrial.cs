#if NOAH_WEAPON_TRIAL
using System.Collections;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace InvisibleWars
{
    public sealed partial class BoardPrototypeController
    {
        private static bool archaeologistTrial =
            System.Array.IndexOf(System.Environment.GetCommandLineArgs(), "-archaeologist-trial") >= 0;

        private void PrepareArchaeologistTrial()
        {
            if (!archaeologistTrial) return;
            run.AddScore(Mathf.Max(0, HeroOccupations.ScoreForLevel(4) - run.Score));
            treasures.Configure(run.HeroLevel, occupation);
            firstAdvancedSkill = AdvancedSkill.ImprovisedWeapon;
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
            AddText("Choose opponent", panel, new Vector2(.02f,.71f),new Vector2(.45f,1)).text = "Choose an opponent";
            AddButton(archaeologistTrial ? "Switch to Future Warrior" : "Try Archaeologist", panel, .46f,.98f, () =>
            {
                archaeologistTrial = !archaeologistTrial;
                UnityEngine.SceneManagement.SceneManager.LoadScene(ChapterScene(BoardChapter.Noah));
            },.71f,.98f);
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
                    if (archaeologistTrial) RefillTrialItems();
                    var encounter = run.Encounters.PlaceTrialOpponent(run.Position, enemy, level);
                    StartBattle(encounter);
                }, bottom, bottom + .29f);
            }
        }
    }
}
#endif
