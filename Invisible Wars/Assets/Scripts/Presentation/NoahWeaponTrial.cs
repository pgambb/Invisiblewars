#if NOAH_WEAPON_TRIAL
using System.Collections;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace InvisibleWars
{
    public sealed partial class BoardPrototypeController
    {
        private IEnumerator OpenWeaponTrial()
        {
            yield return null;
            FinishStory();
            var panel = AddPanel("Trial opponents", boardPanel.transform,
                new Vector2(.12f, 1.11f), new Vector2(.88f, 2.75f));
            RpgUi.Frame(panel, new Color32(177, 137, 79, 190));
            AddText("Choose opponent", panel, new Vector2(0,.71f), Vector2.one).text = "Choose an opponent";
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
                    var encounter = run.Encounters.PlaceTrialOpponent(run.Position, enemy, level);
                    StartBattle(encounter);
                }, bottom, bottom + .29f);
            }
        }
    }
}
#endif
