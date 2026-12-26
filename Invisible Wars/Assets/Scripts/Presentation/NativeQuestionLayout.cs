using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace InvisibleWars
{
    public sealed partial class BoardPrototypeController
    {
        private RectTransform nativeAnswers, nativeQuestionTools, nativeVerseBlanks;

        private void RefreshQuestionSizing()
        {
            if (!nativeAnswers) return;
            questionHeading.fontSizeMax = questionPrompt.fontSizeMax = BoardTextSize(18);
            questionClock.fontSizeMax = questionPoints.fontSizeMax = BoardTextSize(14);
            foreach (var label in nativeAnswers.GetComponentsInChildren<TMP_Text>(true))
                label.fontSizeMax = BoardTextSize(20);
        }

        private void RefreshNativeQuestionLayout(bool verse)
        {
            var panel = (RectTransform)questionPanel.transform;
            if (!nativeAnswers)
            {
                FitFrame(panel, Vector2.right);
                Stack(panel, false, 32);
                var frameSize = LayoutSize(panel, 1040, 0);
                frameSize.minHeight = frameSize.preferredHeight = -1; // Let the vertical group supply its content height.
                LayoutComponent<LayoutElement>(questionPlate).ignoreLayout = true;
                questionPlate.anchorMin = Vector2.zero;
                questionPlate.anchorMax = Vector2.one;
                questionPlate.offsetMin = questionPlate.offsetMax = Vector2.zero;
                Own(questionPlate);
                questionPlate.SetAsFirstSibling();

                var heading = LayoutRow("Question heading and clock", panel, true);
                InkHeading(heading);
                heading.GetComponent<HorizontalLayoutGroup>().padding=new RectOffset(68,98,0,0);
                questionHeading.transform.SetParent(heading, false);
                LayoutSize(questionHeading.rectTransform, 700, 72, true);
                var points = (RectTransform)questionPoints.transform.parent;
                points.SetParent(heading, false);
                Stack(points, false);
                LayoutSize(points, 160, 72);
                LayoutSize(questionPoints.rectTransform, 160, 72, true);
                questionClock.transform.SetParent(heading, false);
                LayoutSize(questionClock.rectTransform, 120, 72);
                questionTimerFill.parent.SetAsLastSibling();
                LayoutSize((RectTransform)questionTimerFill.parent, 1000, 12, true);
                questionPrompt.transform.SetAsLastSibling();
                LayoutSize(questionPrompt.rectTransform, 1000, 112, true);
                nativeVerseBlanks = LayoutRow("Verse blanks", panel, true);
                foreach (var button in verseBlanks) NativeButton(button, nativeVerseBlanks, 64);
                nativeAnswers = new GameObject("Answer grid", typeof(RectTransform), typeof(GridLayoutGroup)).GetComponent<RectTransform>();
                nativeAnswers.SetParent(panel, false);
                Own(nativeAnswers);
                var grid = nativeAnswers.GetComponent<GridLayoutGroup>();
                grid.constraint = GridLayoutGroup.Constraint.FixedColumnCount;
                grid.spacing = new Vector2(8, 8);
                foreach (var button in answerButtons) NativeButton(button, nativeAnswers, 88);
                nativeQuestionTools = LayoutRow("Question actions", panel, true);
                NativeButton(verseSubmit, nativeQuestionTools, 64);
                NativeButton(oilClockButton, nativeQuestionTools, 64);
                NativeButton(girdleClockButton, nativeQuestionTools, 64);
            }
            PlaceCombatFrame(panel, LayoutPart.Question);
            NativeButton(wisdomButton, nativeQuestionTools, 64);
            nativeVerseBlanks.gameObject.SetActive(verse);
            var answers = nativeAnswers.GetComponent<GridLayoutGroup>();
            answers.constraintCount = verse ? 4 : 2;
            answers.cellSize = new Vector2(verse ? 238 : 484, 88);
            foreach (var text in panel.GetComponentsInChildren<TMP_Text>(true)) ReadableBattleText(text);
            foreach(var button in panel.GetComponentsInChildren<ManuscriptButton>(true))
            {
                var group=button.GetComponent<HorizontalLayoutGroup>();
                if(group)group.padding=new RectOffset(18,28,4,4);
            }
            questionPrompt.margin=new Vector4(22,5,22,5);
            RefreshQuestionSizing();
        }
    }
}
