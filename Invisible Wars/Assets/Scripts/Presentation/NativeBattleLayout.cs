using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace InvisibleWars
{
    public sealed partial class BoardPrototypeController
    {
        private RectTransform nativeCommands, nativeTiers, nativeOutcomes, nativeSkillList;

        private static T LayoutComponent<T>(Component target) where T : Component =>
            target.GetComponent<T>() ?? target.gameObject.AddComponent<T>();

        private static void Own(RectTransform rect)
        {
            LayoutComponent<BattleLayoutOwned>(rect);
            rect.localScale = Vector3.one;
        }

        private static LayoutElement LayoutSize(RectTransform rect, float width, float height, bool stretch = false)
        {
            Own(rect);
            var size = LayoutComponent<LayoutElement>(rect);
            size.ignoreLayout = false;
            size.minWidth = 0;
            size.preferredWidth = width;
            size.minHeight = size.preferredHeight = height;
            size.flexibleWidth = stretch ? 1 : 0;
            size.flexibleHeight = 0;
            return size;
        }

        private static void ReadableBattleText(TMP_Text text)
        {
            text.margin = new Vector4(8, 8, 8, 8);
            text.textWrappingMode = TextWrappingModes.Normal;
            text.enableAutoSizing = true;
            text.fontSizeMin = 16;
            text.fontSizeMax = 28;
        }

        private static void IgnoreDecoration(Transform root)
        {
            foreach (Transform child in root)
                if (child.name is "Fine border" or "Interrupt glow" || child.name.EndsWith("nameplate"))
                {
                    LayoutComponent<LayoutElement>(child).ignoreLayout = true;
                    var rect = (RectTransform)child;
                    rect.anchorMin = Vector2.zero; rect.anchorMax = Vector2.one;
                    rect.offsetMin = rect.offsetMax = Vector2.zero;
                }
        }

        private static HorizontalOrVerticalLayoutGroup Stack(RectTransform rect, bool horizontal, int padding = 0)
        {
            Own(rect);
            HorizontalOrVerticalLayoutGroup group = horizontal
                ? LayoutComponent<HorizontalLayoutGroup>(rect) : LayoutComponent<VerticalLayoutGroup>(rect);
            group.padding = new RectOffset(padding, padding, padding, padding);
            group.spacing = 8;
            group.childAlignment = TextAnchor.UpperLeft;
            group.childControlWidth = group.childControlHeight = true;
            // Rows deliberately fill the menu width. Never expand row heights.
            group.childForceExpandWidth = true;
            group.childForceExpandHeight = false;
            IgnoreDecoration(rect);
            return group;
        }

        private static void FitFrame(RectTransform rect, Vector2 anchor)
        {
            Own(rect);
            rect.anchorMin = rect.anchorMax = rect.pivot = anchor;
            rect.anchoredPosition = Vector2.zero;
            var fit = LayoutComponent<ContentSizeFitter>(rect);
            fit.horizontalFit = fit.verticalFit = ContentSizeFitter.FitMode.PreferredSize;
        }

        private static RectTransform LayoutRow(string name, Transform parent, bool horizontal)
        {
            var rect = new GameObject(name, typeof(RectTransform)).GetComponent<RectTransform>();
            rect.SetParent(parent, false);
            Stack(rect, horizontal);
            return rect;
        }

        private const float NativeCommandWidth = 150;

        private static void NativeButton(Button button, Transform row, float height = 96)
        {
            if (!button) return;
            var rect = (RectTransform)button.transform;
            if (rect.parent != row) rect.SetParent(row, false);
            LayoutSize(rect, NativeCommandWidth, height, true);
            bool tier = button.GetComponent<DifficultyLockArt>();
            var contents = Stack(rect, !tier, 4);
            contents.childAlignment = TextAnchor.MiddleLeft;
            contents.childForceExpandWidth = false; // Text stretches explicitly; icons keep their native size.
            foreach (Transform child in rect)
            {
                if (child.TryGetComponent<TMP_Text>(out var text))
                {
                    ReadableBattleText(text);
                    LayoutSize(text.rectTransform, 100, tier ? child.name == "Difficulty lock reason" ? 32 : 112 : height - 8, true);
                }
                else if (child.name == "Control icon")
                {
                    LayoutSize((RectTransform)child, 24, 24);
                    child.GetComponent<Image>().preserveAspect = true;
                }
                else LayoutComponent<LayoutElement>(child).ignoreLayout = true;
            }
            rect.Find("Control icon")?.SetAsFirstSibling();
        }

        private void BuildNativeBattleLayout()
        {
            var panel = (RectTransform)battlePanel.transform;
            FitFrame(panel, Vector2.right);
            Stack(panel, false, 16);
            LayoutSize(battlePrompt.rectTransform, 1000, 64, true);
            LayoutSize(commandDetails.rectTransform, 1000, 88, true);
            commandDetails.raycastTarget = false;
            LayoutSize(commandReminder.rectTransform, 1000, 40, true);
            nativeCommands = LayoutRow("Action and reaction row", panel, true);
            nativeTiers = LayoutRow("Question tiers", panel, true);
            nativeOutcomes = LayoutRow("Battle outcome actions", panel, true);
            foreach (var button in difficultyButtons) NativeButton(button, nativeTiers, 176);
            foreach (var button in new[] { attackTab, skillsTab, pouchButton, saveFaithButton, shieldButton, takeHitButton })
                NativeButton(button, nativeCommands);
            foreach (var button in new[] { battleResetButton, defeatTitleButton, defeatQuitButton, continueBoardButton, storyEndingButton })
                NativeButton(button, nativeOutcomes);

            // A two-column skill drawer; the parent controls width, each column controls its own rows.
            combatBar.SetAsLastSibling();
            Stack(combatBar, true);
            nativeSkillList = LayoutRow("Learned skills", combatBar, false);
            var skillDetails = LayoutRow("Skill description and use", combatBar, false);
            LayoutSize(nativeSkillList, 380, 320);
            LayoutSize(skillDetails, 600, 320, true);
            skillInfo.transform.SetParent(skillDetails, false);
            LayoutSize(skillInfo.rectTransform, 600, 168, true);
            NativeButton(useSkill, skillDetails);
            var paging = LayoutRow("Skill pages", nativeSkillList, true);
            NativeButton(previousSkills, paging, 48);
            NativeButton(nextSkills, paging, 48);
            NativeFighterCard((RectTransform)heroHealthLabel.transform.parent, Vector2.zero);
            NativeFighterCard((RectTransform)enemyHealthLabel.transform.parent, new Vector2(.5f, 1));
            // Keep Battle Vitals directly under the banner: existing visibility code owns that parent.
            FitFrame(battleVitals.rectTransform, Vector2.one);
            LayoutSize(battleVitals.rectTransform, 360, 176);
            foreach (var text in panel.GetComponentsInChildren<TMP_Text>(true)) ReadableBattleText(text);
            foreach (var text in battleVitals.transform.parent.GetComponentsInChildren<TMP_Text>(true)) ReadableBattleText(text);
            battleVitals.margin = new Vector4(8, 72, 8, 8); // Reserve the Menu row using text padding.
        }

        private static void NativeFighterCard(RectTransform card, Vector2 anchor)
        {
            FitFrame(card, anchor);
            Stack(card, false, 12);
            foreach (Transform child in card)
            {
                if (child.TryGetComponent<TMP_Text>(out var text)) LayoutSize(text.rectTransform, 336, 40, true);
                else if (child.name == "Combat status panel")
                {
                    Stack((RectTransform)child, false, 8);
                    foreach (var status in child.GetComponentsInChildren<TMP_Text>(true))
                    {
                        Own(status.rectTransform);
                        var size = LayoutComponent<LayoutElement>(status);
                        size.minHeight = 40; size.preferredWidth = 320;
                    }
                }
                else if (!child.name.EndsWith("nameplate")) LayoutSize((RectTransform)child, 336, 12, true);
            }
        }

        // The board dock uses 18 for names, 14 for stats, 13 for hints and 20 for
        // buttons. Compensate for the smaller parent so the rendered text matches.
        private float BoardTextSize(float size) => layout.size == 3 ? size / SmallFrameScale : 28f;

        private bool CompactCommands => layout.size == 3 && battle?.Tabletop == true && !battle.IsFinished;
        private bool ReactionRows => battle == null || battle.EnemyAction && !battle.CounterCommitted;
        private float CompactTierHeight => ReactionRows ? 72 : 112;
        private float CommandPreviewHeight => layout.size == 3 ? 360 + CompactTierHeight - 72 : 488;

        // Apply when a turn changes AND when Arrange UI closes mid-turn. Keep a fixed
        // help row for all pointer targets and reserve extra lines for locked tiers.
        private void RefreshCommandSizing()
        {
            if (!nativeCommands) return;
            bool compact = CompactCommands;
            battlePrompt.fontSizeMax = BoardTextSize(18);
            commandDetails.fontSizeMax = BoardTextSize(13);
            skillInfo.fontSizeMax = BoardTextSize(14);
            heroHealthLabel.fontSizeMax = enemyHealthLabel.fontSizeMax = BoardTextSize(18);
            heroHealthNumber.fontSizeMax = enemyHealthNumber.fontSizeMax = BoardTextSize(14);
            fighterFaith.fontSizeMax = fighterFear.fontSizeMax = BoardTextSize(14);
            battleVitals.fontSizeMax = layout.size == 3 ? 16f : 28f; // Outside the scaled HUDs.
            foreach (var label in nativeCommands.GetComponentsInChildren<TMP_Text>(true))
                label.fontSizeMax = BoardTextSize(20);
            void Height(RectTransform rect, float height)
            {
                var size = rect.GetComponent<LayoutElement>();
                size.minHeight = size.preferredHeight = height;
            }
            Height(battlePrompt.rectTransform, compact ? 56 : 64);
            Height(commandDetails.rectTransform, compact ? 72 : 88);
            foreach (var button in difficultyButtons)
            {
                var rect = (RectTransform)button.transform;
                bool locked = rect.Find("Difficulty lock reason").gameObject.activeSelf;
                bool boss=battle?.IsBoss==true && battle.Tabletop && !battle.IsAngelTrial && !battle.IsFinished && !InMosesQuiz;
                float height = boss ? (locked?100:76) : compact && !locked ? CompactTierHeight : 176;
                Height(rect, height);
                var label = button.GetComponentInChildren<TMP_Text>(true);
                label.fontSizeMax = locked ? 16 : compact ? BoardTextSize(18) : 20;
                Height(label.rectTransform, boss && locked ? 52 : height == 176 ? 112 : height - 8);
                if(boss && !locked)label.fontSizeMax=26;
            }
        }

        private void RefreshNativeBattleMenu()
        {
            if (!nativeCommands) return;
            foreach (var button in new[] { tabletopReaction, tabletopDodge, tabletopParry, tabletopPower, tabletopCounter, tabletopClassReaction, tabletopDiscernment, tabletopDetails })
                NativeButton(button, nativeCommands);
            foreach (var button in new[] { attackTab, skillsTab, tabletopReaction, tabletopDodge, tabletopParry, tabletopPower, tabletopCounter, tabletopClassReaction, tabletopDiscernment, tabletopDetails, pouchButton, saveFaithButton, shieldButton, takeHitButton })
                if (button) button.transform.SetAsLastSibling();
            RefreshCommandSizing();
            PlaceCombatFrame((RectTransform)battlePanel.transform, LayoutPart.Commands);
            commandDetails.text = DefaultTableHelp;
            commandDetails.gameObject.SetActive(true);
        }
    }
}
