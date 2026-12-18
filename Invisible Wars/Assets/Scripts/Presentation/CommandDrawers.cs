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
        private Button mapActions, attackTab, skillsTab, useSkill, previousSkills, nextSkills;
        private TMP_Text skillInfo;
        private CombatSlot inspected;
        private bool skillsOpen;
        private readonly bool[] visibleTiers = new bool[4];
        private int skillPage;
        private const int SkillsPerPage = 3;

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
            skillInfo = DockText("Selected ability", combatBar,.49f,.30f,.98f,.99f,16f,RpgUi.Ivory);
            useSkill = AddButton("Use skill", combatBar,.53f,.94f, UseInspectedSkill,.02f,.28f);
            previousSkills = AddButton("Previous", combatBar,.015f,.222f, () => PageSkills(-1),.01f,.22f);
            nextSkills = AddButton("Next", combatBar,.233f,.44f, () => PageSkills(1),.01f,.22f);
        }

        private void SelectTableDefense(bool dodge)
        {
            if (MenuIsOpen || trivia != null || !battle.EnemyAction || battle.ClassReactionCommitted ||
                battle.CounterCommitted || (!dodge && !battle.CanTableBlock)) return;
            battle.TableDodge = dodge;
            ShowTabletopOptions();
        }

        private void LayoutTableReactions()
        {
            var commands = new[] { tabletopReaction, tabletopDodge, tabletopCounter, tabletopClassReaction, tabletopDiscernment, pouchButton }
                .Where(button => button && button.gameObject.activeSelf).ToArray();
            // Keep the same command rail and four card positions as Attack.
            // Share a row between ordinary defenses only when a class adds extra commands.
            bool pairedDefenses = commands.Length > 4 && tabletopReaction.gameObject.activeSelf;
            int rows = commands.Length - (pairedDefenses ? 1 : 0);
            float rowHeight = Mathf.Min(.23f, .73f / rows);
            for (int i = 0; i < commands.Length; i++)
            {
                var command = commands[i];
                int row = pairedDefenses && i > 0 ? i-1 : i;
                float top = .75f - row * rowHeight;
                float x = pairedDefenses && i == 1 ? .105f : .02f;
                float right = pairedDefenses && i == 0 ? .103f : .19f;
                Position(command,x,top-rowHeight+.008f,right,top);
                bool selected = battle.ClassReactionCommitted ? command == tabletopClassReaction :
                    command == (battle.TableDodge ? tabletopDodge : tabletopReaction);
                command.image.color = selected ? RpgUi.Faith : RpgUi.Deep;
            }
            pouchButton.GetComponentInChildren<TMP_Text>(true).text = "Pouch";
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
            skillsOpen = false;
            combatBar.gameObject.SetActive(false);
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
            pouchButton.GetComponentInChildren<TMP_Text>(true).text = "Pouch";
            attackTab.image.color = RpgUi.Faith;
            skillsTab.image.color = RpgUi.Deep;
        }

        private void SwitchSkillDrawer(bool open)
        {
            if (!open)
            {
                if (skillsOpen)
                {
                    skillsOpen = false;
                    combatBar.gameObject.SetActive(false);
                    for (int i=0; i<difficultyButtons.Length; i++)
                        difficultyButtons[i].gameObject.SetActive(visibleTiers[i]);
                    attackTab.image.color = RpgUi.Faith;
                    skillsTab.image.color = RpgUi.Deep;
                }
                attackTab.Select();
                return;
            }
            skillsOpen = true;
            skillPage = 0;
            combatTooltip.gameObject.SetActive(false);
            for (int i=0; i<difficultyButtons.Length; i++)
            {
                visibleTiers[i] = difficultyButtons[i].gameObject.activeSelf;
                difficultyButtons[i].gameObject.SetActive(false);
            }
            RpgUi.Place(combatBar,.202f,.025f,.985f,.715f);
            combatBar.gameObject.SetActive(true);
            attackTab.image.color = RpgUi.Deep;
            skillsTab.image.color = RpgUi.Faith;
            PageSkills(0);
        }

        private void PageSkills(int direction)
        {
            var learned = combatSlots.Take(combatSlotCount).Where(s => s.Learned).ToArray();
            int lastPage = Mathf.Max(0,(learned.Length-1)/SkillsPerPage);
            skillPage = Mathf.Clamp(skillPage+direction,0,lastPage);
            foreach (var slot in combatSlots) slot.Button.gameObject.SetActive(false);
            var page = learned.Skip(skillPage*SkillsPerPage).Take(SkillsPerPage).ToArray();
            for (int i=0; i<page.Length; i++)
            {
                var slot = page[i];
                float top = .99f - .25f*i;
                slot.Button.gameObject.SetActive(true);
                Position(slot.Button,.01f,top-.235f,.45f,top);
                slot.Label.text = slot.Title;
                slot.Chains.SetActive(false);
                RpgUi.Place(slot.Label.rectTransform,.09f,.01f,.99f,.99f);
            }
            previousSkills.gameObject.SetActive(lastPage>0);
            nextSkills.gameObject.SetActive(lastPage>0);
            previousSkills.interactable = skillPage>0;
            nextSkills.interactable = skillPage<lastPage;
            InspectCombatSlot(page.FirstOrDefault());
            inspected?.Button.Select();
        }

        private void InspectCombatSlot(CombatSlot slot)
        {
            inspected = slot;
            skillInfo.text = slot?.Details ?? "No skills learned.";
            for (int i=0; i<combatSlotCount; i++)
            {
                var row = combatSlots[i];
                if (row.Button.gameObject.activeSelf)
                    row.Button.image.color = row == slot ? new Color32(46,80,72,255)
                        : row.Glowing ? new Color32(123,91,46,255) : RpgUi.Deep;
            }
            useSkill.interactable = slot?.Use != null;
        }

        private void UseInspectedSkill()
        {
            if (!skillsOpen || inspected?.Use == null || MenuIsOpen || AdvancementOpen ||
                pouchPanel.activeSelf || trivia != null || !battlePanel.activeInHierarchy) return;
            var action = inspected.Use;
            combatPickerSource = skillsTab;
            SwitchSkillDrawer(false);
            action();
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
