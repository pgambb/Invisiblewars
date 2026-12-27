using System.Collections;
using System.Collections.Generic;
using System.Linq;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace InvisibleWars
{
    public sealed partial class BoardPrototypeController
    {
        [System.Serializable]
        private sealed class TrailClue
        {
            public string space;
            public string heading;
            public string text;
        }

        [System.Serializable]
        private sealed class TrailClues
        {
            public TrailClue[] clues;
        }

        private readonly HashSet<BoardSpace> seenClues = new HashSet<BoardSpace>();
        private readonly Dictionary<BoardSpace, TrailClue> clues = new Dictionary<BoardSpace, TrailClue>();
        private GameObject cluePanel;
        private TMP_Text clueText;
        private Button clueContinue;
        private Button boardMasterButton;
        private BibleQuestion[] abrahamReviewQuestions;
        private QuestionDeck abrahamReviewDeck;

        private int HeroMaxHealth => HeroOccupations.MaxHealth(occupation, run?.HeroLevel ?? 1) - (hipInjury ? 2 : 0);

        private static string ChapterQuestionBank(BoardChapter board) => board switch
        {
            BoardChapter.Noah => "Noah Questions",
            BoardChapter.Abraham => "Abraham Questions",
            BoardChapter.Jacob => "Jacob Questions",
            BoardChapter.Joseph => "Joseph Questions",
            BoardChapter.Moses => "Moses Questions",
            BoardChapter.Wilderness => "Wilderness Questions",
            _ => BibleQuestionBank.PrototypeResourceName
        };

        private void LoadAbrahamReview(BibleQuestionBank genesisBank)
        {
            var noahBank = Resources.Load<BibleQuestionBank>("Noah Questions");
            abrahamReviewQuestions = (genesisBank?.GetReviewedQuestions() ?? System.Array.Empty<BibleQuestion>())
                .Concat(noahBank?.GetReviewedQuestions() ?? System.Array.Empty<BibleQuestion>())
                .Where(GenesisReferenceInScope).ToArray();
        }

        private static bool GenesisReferenceInScope(BibleQuestion question)
        {
            var reference = question.ScriptureReference;
            if (reference.Contains(";"))
                return false;
            var match = System.Text.RegularExpressions.Regex.Match(reference, @"^Genesis (\d+):");
            return match.Success && int.TryParse(match.Groups[1].Value, out int number) && number is >= 1 and <= 21;
        }

        private void ResetAbrahamReview()
        {
            seenClues.Clear();
            if (abrahamReviewQuestions != null)
                abrahamReviewDeck = new QuestionDeck(abrahamReviewQuestions,
                    new System.Random(Random.Range(0, int.MaxValue)), usedQuestions);
        }

        private int BoardQuestionCountAt(QuestionDifficulty difficulty) =>
            questionDeck.CountAt(difficulty) + (abrahamReviewDeck?.CountAt(difficulty) ?? 0) + boardFallbackDeck.CountAt(difficulty) + archiveDeck.CountAt(difficulty);

        private BibleQuestion DrawBoardQuestion(QuestionDifficulty difficulty, bool expanded = false)
        {
            if (expanded)
            {
                var expandedQuestion = questionDeck.Draw(difficulty, expandedOnly: true)
                    ?? abrahamReviewDeck?.Draw(difficulty, expandedOnly: true)
                    ?? boardFallbackDeck.Draw(difficulty, expandedOnly: true)
                    ?? archiveDeck.Draw(difficulty, expandedOnly: true);
                if (expandedQuestion != null)
                    return expandedQuestion;
            }
            if (abrahamReviewDeck != null && UnityEngine.Random.Range(0, 100) < 30)
                return abrahamReviewDeck.Draw(difficulty) ?? questionDeck.Draw(difficulty) ?? DrawFallback();
            return questionDeck.Draw(difficulty) ?? abrahamReviewDeck?.Draw(difficulty) ?? DrawFallback();

            BibleQuestion DrawFallback() =>
                boardFallbackDeck.Draw(difficulty) ?? archiveDeck.Draw(difficulty);
        }

        private string ApplyPromotion(int previous)
        {
            int level = run.HeroLevel;
            run.Angels?.Promote(level);
            treasures?.Configure(level, occupation);
            if (level == previous)
                return string.Empty;
            int increase = HeroOccupations.MaxHealth(occupation, level) - HeroOccupations.MaxHealth(occupation, previous);
            int faithGrowth = HeroOccupations.MaxFaith(occupation, level) - HeroOccupations.MaxFaith(occupation, previous);
            if (battle != null)
            {
                int before = battle.Faith;
                battle.PromoteHero(level);
                faithGrowth = battle.Faith - before;
                if (occupation == HeroOccupation.BibleScholar && previous < 6 && level >= 6)
                    battleStage.EquipCombatGear(EquippedCombatClip);
            }
            else
            {
                warriorHealth += increase;
                int before = warriorFaith;
                warriorFaith = Mathf.Min(BoardMaxFaith, warriorFaith + Mathf.Max(0, faithGrowth));
                faithGrowth = warriorFaith - before;
            }
            string skill = string.Empty;
            if(occupation==HeroOccupation.Watchman)for(int i=previous+1;i<=level;i++)skill+=" "+WatchAssets.Growth[i]+".";
            if(occupation==HeroOccupation.Psalmist)for(int i=previous+1;i<=level;i++)skill+=" "+Psalmist.Growth[i]+".";
            if (level > previous)
            {
                skillPulsePending |= occupation != HeroOccupation.Watchman && occupation != HeroOccupation.Psalmist && previous < 2 && level >= 2;
                giftPulsePending |= previous < 5 && level >= 5;
                if (occupation != HeroOccupation.Watchman && occupation != HeroOccupation.Psalmist && previous < 2 && level >= 2) skill += " Choose a Skill on the board.";
                if (previous < 5 && level >= 5) skill += " Choose a Gift on the board.";
            }
            if(previous<7&&level>=7&&occupation==HeroOccupation.BibleScholar)skill+=" Discernment II now leaves two choices or places two books.";
            if (previous < 3 && level >= 3 && occupation is not (HeroOccupation.BibleScholar or HeroOccupation.Psalmist or HeroOccupation.Watchman))
                skill += occupation == HeroOccupation.ProdigalSon ? " Ally strike increased to +2 damage." :
                    $" {HeroOccupations.MasterAbility(occupation).Name} unlocked.";
            if (previous < 4 && level >= 4)
            {
                skill += " +1 normal item slot.";
                if (firstAdvancedSkill != AdvancedSkill.None)
                {
                    var pair = AdvancedSkills.For(occupation);
                    skill += $" {AdvancedSkills.Name(firstAdvancedSkill == pair.First ? pair.Second : pair.First)} learned.";
                }
            }
            if (previous < 6 && level >= 6) skill += " +1 treasure slot. " + (occupation switch
            {
                HeroOccupation.FutureWarrior => "Double Strike can now ready before each question.",
                HeroOccupation.Archaeologist => "Expose Weakness II unlocked.",
                HeroOccupation.BibleScholar => "Dodge and backpack unlocked.",
                HeroOccupation.ProdigalSon => "Steadfast unlocked.",
                HeroOccupation.Watchman or HeroOccupation.Psalmist => "",
                _ => "Resurrection unlocked."
            });
            if (previous < 13 && level >= 13) skill += " Attack training now gives +2 Strike and +2 damage.";
            else if (previous < 9 && level >= 9) skill += " Attack training now gives +1 Strike and +1 damage.";
            return $"\nLevel {level} · +{increase} HP · +{faithGrowth} Faith{skill}";
        }

        private void CreateCampaignControls(Transform screen, RectTransform boardControls)
        {
            boardMasterButton = AddButton("Level ability", boardControls, 0.638f, 0.753f, UseBoardMasterAbility, DockButtonBottom, DockButtonTop);
            boardMasterButton.gameObject.SetActive(false);
            if (chapter is not (BoardChapter.Abraham or BoardChapter.Jacob))
                return;
            var asset = Resources.Load<TextAsset>(chapter == BoardChapter.Jacob ? "Story/JacobClues" : "Story/AbrahamClues");
            if (asset != null)
                foreach (var clue in JsonUtility.FromJson<TrailClues>(asset.text).clues)
                    if (System.Enum.TryParse(clue.space, out BoardSpace space))
                        clues.Add(space, clue);

            var panel = AddPanel("Trail clue", screen, new Vector2(0.12f, 0.27f), new Vector2(0.88f, 0.69f));
            cluePanel = panel.gameObject;
            clueText = AddText("Clue text", panel, new Vector2(0.05f, 0.28f), new Vector2(0.95f, 0.94f));
            clueContinue = AddButton("Follow the trail", panel, 0.27f, 0.73f, () => cluePanel.SetActive(false), 0.07f, 0.24f);
            cluePanel.SetActive(false);
        }

        private IEnumerator ShowAbrahamClue(BoardSpace space)
        {
            if (!clues.TryGetValue(space, out var clue) || !seenClues.Add(space))
                yield break;
            SignalDiscovery();
            clueText.text = $"<b>{clue.heading}</b>\n{clue.text}";
            cluePanel.SetActive(true);
            EventSystem.current?.SetSelectedGameObject(clueContinue.gameObject);
            yield return new WaitUntil(() => !cluePanel.activeSelf);
        }

        private IEnumerator ResolveDeception()
        {
            if (treasures.TryConsume(Treasure.JordanStone))
            {
                ResumeBoard("The Jordan Memorial Stone guarded your mind against the lie.");
                yield break;
            }
            moving = true;
            UpdateControls();
            int penalty = Random.Range(1, 7);
            message.text = $"A lie sent you down the wrong path. Roll to see how far you retrace.";
            boardActors.SetConfusion(true, reduceStoryMotion);
            int retraced = 0;
            BoardEncounter encounter = null;
            try
            {
                yield return prototypeArt.RollDie(penalty);
                run.MovePatrols(freezeNextPatrols, false);
                freezeNextPatrols = false;
                yield return PresentPatrolMove();
                if (run.BearerAtHero) encounter = run.Idol.Bearer;
                while (encounter == null && retraced < penalty && run.TryRetraceStep(out var step))
                {
                    SyncAltar();
                    yield return boardActors.MoveHero(spaces[(int)step].position);
                    boardPath.SetRoute(step, false, -1);
                    ShowLocation(step);
                    PlayItemRecovery(0, RecoverAltarFaith());
                    retraced++;
                    encounter = run.Encounters.At(step);
                    if (encounter != null) break;
                }
            }
            finally
            {
                if (boardActors != null)
                    boardActors.SetConfusion(false);
            }
            moving = false;
            if (encounter != null)
            {
                run.FinishMovement();
                StartBattle(encounter);
                yield break;
            }
            ResumeBoard($"Deceived · went back {retraced} {(retraced == 1 ? "space" : "spaces")}.");
        }

        private bool CanUseBoardMasterAbility => !moving && run.CanRoll && run.HeroLevel >= 3 && !run.BoardAbilityUsed &&
            warriorFaith >= HeroOccupations.MasterAbilityCost &&
            (occupation == HeroOccupation.Archaeologist || occupation == HeroOccupation.FutureWarrior && warriorHealth < HeroMaxHealth);

        private void UpdateAbrahamControls()
        {
            boardMasterButton.gameObject.SetActive(CanUseBoardMasterAbility);
            if (boardMasterButton.gameObject.activeSelf)
                boardMasterButton.GetComponentInChildren<TMP_Text>().text = HeroOccupations.MasterAbility(occupation).Name + " · 4 Faith";
            if (!run.NeedsRoute || chapter != BoardChapter.Abraham)
                return;
            bool atWell = run.Position == BoardSpace.StoneCistern;
            upperButton.GetComponentInChildren<TMP_Text>().text = atWell ? "Visit the camp" : "Grazing Trail · Supplies";
            lowerButton.GetComponentInChildren<TMP_Text>().text = atWell ? "Follow the well track" : "Guarded Ravine · Shorter";
        }

        private void UseBoardMasterAbility()
        {
            if (!CanUseBoardMasterAbility || !run.TryUseBoardAbility())
                return;
            PayBoardFaith(HeroOccupations.MasterAbilityCost);
            if (occupation == HeroOccupation.Archaeologist)
                OfferLoot(RandomTreasure(), "Summon Treasure.");
            else
            {
                int restored = Mathf.Min(4, HeroMaxHealth - warriorHealth);
                warriorHealth += restored;
                ResumeBoard($"Lay on Hands restored {restored} HP.");
            }
        }

        private void UseBattleMasterAbility()
        {
            if (battle == null || !battle.TryUseMasterAbility(run))
                return;
            UpdateBattleVitals();
            if (occupation == HeroOccupation.Archaeologist)
            {
                battlePanel.SetActive(false);
                OfferLoot(RandomTreasure(), "Summon Treasure.", result => ShowBattleTurn(result));
            }
            else if (occupation == HeroOccupation.BibleScholar)
            {
                battlePanel.SetActive(false);
                StartCoroutine(ShowScholarMasterActivation());
            }
            else
                ShowBattleTurn(HeroOccupations.MasterAbility(occupation).Name + " used.");
        }

        private IEnumerator ShowScholarMasterActivation()
        {
            yield return battleStage.ClassActivation(HeroOccupation.BibleScholar, 1, reduceStoryMotion);
            ShowBattleTurn(HeroOccupations.MasterAbility(occupation).Name + " used.");
        }

        private static Treasure RandomTreasure() => CampaignLoot.Draw(LootSource.Cache, Random.Range(0, 100), Random.Range(0, 100));
    }
}
