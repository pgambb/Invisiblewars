using System.Linq;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace InvisibleWars
{
    public sealed partial class BoardPrototypeController
    {
        private RectTransform mapDrawer;
        private readonly System.Collections.Generic.List<Button> mapCommands = new();
        private Button mapActions, attackTab, skillsTab;
        private bool skillsOpen => flyout && tactics==null;

        private static void Position(Button button, float x, float y, float right, float top)
            => RpgUi.Place((RectTransform)button.transform, x, y, right, top);

        private void CreateMapActions(RectTransform dock)
        {
            mapActions = AddButton("Actions", dock, .483f, .625f, ToggleMapActions, DockButtonBottom, DockButtonTop);
            mapDrawer = AddPanel("Map actions", dock, new Vector2(.595f, 1.04f), new Vector2(.85f, 2.20f));
            RpgUi.Frame(mapDrawer, RpgUi.Gold);
            mapDrawer.gameObject.SetActive(false);
            RegisterMapAction(fieldActionButton);
            RegisterMapAction(boardMasterButton);
            RegisterMapAction(scoutButton);
            RegisterMapAction(josephTalk);
        }

        private void RegisterMapAction(Button button)
        {
            if (!button || !mapDrawer || button.transform.parent == mapDrawer) return;
            mapCommands.Add(button);
            button.transform.SetParent(mapDrawer, false);
            button.onClick.AddListener(() => mapDrawer.gameObject.SetActive(false));
        }

        private void ToggleMapActions()
        {
            mapDrawer.gameObject.SetActive(!mapDrawer.gameObject.activeSelf);
            if (mapDrawer.gameObject.activeSelf)
            {
                RefreshMapActions();
                mapDrawer.GetComponentInChildren<Button>()?.Select();
            }
        }

        private void RefreshMapActions()
        {
            if (!mapActions) return;
            if (mapDrawer.gameObject.activeSelf && mapDrawer.GetSiblingIndex() < mapDrawer.parent.childCount - 1) mapDrawer.SetAsLastSibling();
            bool directions = upperButton.gameObject.activeSelf || lowerButton.gameObject.activeSelf;
            mapActions.gameObject.SetActive(!directions);
            bool any = mapCommands.Exists(button => button.gameObject.activeSelf);
            mapActions.interactable = any && !moving;
            if (directions || !any || moving || !boardPanel.activeInHierarchy || MenuIsOpen ||
                AdvancementOpen || pouchPanel.activeSelf) mapDrawer.gameObject.SetActive(false);
            if (!mapDrawer.gameObject.activeSelf) return;
            int count = mapCommands.Count(button => button.gameObject.activeSelf);
            RpgUi.Place(mapDrawer,.595f,1.04f,.85f,1.12f + .39f*count);
            int index = 0;
            foreach (RectTransform child in mapDrawer)
            {
                if (!child.gameObject.activeSelf || !child.TryGetComponent<Button>(out var row)) continue;
                float top = 1f - index++ / (float)count;
                Position(row, .04f, top - .93f/count, .96f, top-.04f/count);
            }
        }

        private void CreateCommandTabs(RectTransform panel)
        {
            attackTab = AddButton("Attack", panel,.02f,.19f, () => SwitchSkillDrawer(false),.48f,.70f);
            skillsTab = AddButton("Skills", panel,.02f,.19f, () => SwitchSkillDrawer(!skillsOpen),.25f,.46f);
        }

        private void SelectTableDefense(bool dodge)
        {
            if (MenuIsOpen || trivia != null || !battle.TrySelectTableReaction(dodge ? TableReaction.Dodge : TableReaction.Block)) return;
            ShowTabletopOptions();
        }

        private void LayoutTableReactions()
        {
            var commands = new[] { tabletopReaction, tabletopDodge, tabletopParry, tabletopPower, tabletopCounter, tabletopClassReaction, tabletopDiscernment, pouchButton }
                .Where(button => button && button.gameObject.activeSelf).ToArray();
            foreach (var command in commands)
            {
                bool selected = battle.PowerDefenseCommitted ? command == tabletopPower : battle.ClassReactionCommitted ? command == tabletopClassReaction :
                    command == (battle.TableParry ? tabletopParry : battle.TableDodge ? tabletopDodge : tabletopReaction);
                command.image.color = selected ? RpgUi.Faith : RpgUi.Deep;
            }
            pouchButton.GetComponentInChildren<TMP_Text>(true).text = "Items";
            PositionTierTiles();
        }

        private void PositionTierTiles()
        {
            for (int i = 0; i < difficultyButtons.Length; i++)
            {
                float x = .207f + i * .195f;
                Position(difficultyButtons[i], x,.13f,x+.185f,.64f);
            }
        }

        private void ApplyCommandLayout(bool choosing)
        {
            if(skillsOpen) CloseFlyout();
            bool hero = choosing && !(battle.Tabletop && battle.EnemyAction && !battle.CounterCommitted);
            attackTab.gameObject.SetActive(hero);
            skillsTab.gameObject.SetActive(hero && !battle.CounterCommitted);
            commandReminder.gameObject.SetActive(false);
            saveFaithButton.gameObject.SetActive(false);
            if (choosing && battle.Tabletop && battle.EnemyAction && !battle.CounterCommitted) return;
            Position(pouchButton,hero ? .02f : .85f,.025f,hero ? .19f : .98f,hero ? .23f : .34f);
            if (!hero)
            {
                for (int i=0; i<difficultyButtons.Length; i++)
                    Position(difficultyButtons[i], .05f+.23f*i,.402f,.26f+.23f*i,.648f);
                return;
            }
            if (!battle.Tabletop) RpgUi.Place(battlePrompt.rectTransform,.025f,.72f,.98f,.98f);
            if (battle.CommittedActionSlot > 0 && battle.CommittedFaith > 0)
            {
                var ability = battle.CommittedActionSlot <= 3
                    ? HeroOccupations.Action(occupation,battle.CommittedActionSlot,run.HeroLevel)
                    : HeroOccupations.MasterAbility(occupation);
                battlePrompt.text += $"  |  {ability.Name} ({battle.CommittedFaith} Faith)";
            }
            PositionTierTiles();
            for (int i = 0; i < difficultyButtons.Length; i++)
            {

                if (!battle.Tabletop && battle.Turn == BattleTurn.ChooseAction && !InMosesQuiz && !battle.IsAngelTrial)
                    difficultyButtons[i].interactable = TierAvailable((QuestionDifficulty)i);
            }
            pouchButton.GetComponentInChildren<TMP_Text>(true).text = "Items";
            attackTab.image.color = RpgUi.Faith;
            skillsTab.image.color = RpgUi.Deep;
        }

        private void SwitchSkillDrawer(bool open)
        {
            if(open) ChapterList(1);
            else CloseFlyout();
        }

        private bool CloseCommandDrawer()
        {
            if (mapDrawer && mapDrawer.gameObject.activeInHierarchy)
            {
                mapDrawer.gameObject.SetActive(false);
                mapActions.Select();
                return true;
            }
            if (!skillsOpen || !battlePanel.activeInHierarchy) return false;
            SwitchSkillDrawer(false);
            skillsTab.Select();
            return true;
        }
    }
}
