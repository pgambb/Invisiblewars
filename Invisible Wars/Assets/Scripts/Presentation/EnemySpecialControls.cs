using System.Collections;
using System.Linq;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.UI;
using UnityEngine.UI;
using UnityEngine;

namespace InvisibleWars
{
    public sealed partial class BoardPrototypeController
    {
        private bool fearCheckedForQuestion;
        private RectTransform cheapShotCover;
        private RawImage cheapShotFace;
        private int? swapChoiceLimit;

        private BibleQuestion DrawCheapShotReplacement()
        {
            var tier = activeQuestion.Difficulty;
            bool expanded = battle.ExpandsChoices && displayedChoiceCount == TriviaAttempt.ExpandedChoiceCount;
            if (StoryEnemy) return EnemyQuestions(tier).Draw(tier, QuestionFormat.MultipleChoice, expanded, activeQuestion);
            return questionDeck.Draw(tier, expanded, activeQuestion) ?? abrahamReviewDeck?.Draw(tier, expanded, activeQuestion)
                ?? boardFallbackDeck.Draw(tier, expanded, activeQuestion) ?? archiveDeck.Draw(tier, expanded, activeQuestion);
        }

        private bool AnswerInputHeld()
        {
            var module = EventSystem.current?.currentInputModule as InputSystemUIInputModule;
            return module?.submit?.action?.IsPressed() == true || Pointer.current?.press.isPressed == true ||
                answerKeys.actions.Any(action => action.controls.Any(control =>
                    control is UnityEngine.InputSystem.Controls.ButtonControl button && button.isPressed));
        }

        private IEnumerator SwapCheapShotQuestion(TriviaAttempt original, BibleQuestion replacement)
        {
            int visible = answerButtons.Count(b => b.gameObject.activeSelf && b.interactable);
            foreach (var button in answerButtons) button.interactable = false;
            answerKeys.Disable();
            wisdomButton?.gameObject.SetActive(false);
            RefreshTimeTreasures(false);
            EventSystem.current?.SetSelectedGameObject(null);
            if (cheapShotCover == null) CreateCheapShotCover();
            cheapShotCover.gameObject.SetActive(true);
            prototypeAudio.PlayCheapShotLaugh();
            double start = TriviaClock;
            do
            {
                float t = Mathf.Clamp01((float)((TriviaClock-start)/.75));
                cheapShotFace.rectTransform.localScale = Vector3.one * (reduceStoryMotion ? 1 : 1 + .07f*Mathf.Sin(t*19));
                yield return null;
            } while (original == trivia && !original.IsFinished && (TriviaClock-start < .75 || AnswerInputHeld() || MenuIsOpen));
            cheapShotCover.gameObject.SetActive(false);
            if (original != trivia || original.IsFinished) yield break;
            nextQuestionSeconds = questionTime;
            preserveQuestionOpening = true;
            swapChoiceLimit = visible;
            OpenQuestion(replacement);
            questionHeading.text += "  |  Cheap Shot";
        }

        private void CreateCheapShotCover()
        {
            cheapShotCover = AddPanel("Cheap Shot smoke", (RectTransform)questionPanel.transform, Vector2.zero, Vector2.one);
            cheapShotCover.GetComponent<Image>().color = new Color(.12f,.07f,.17f,1);
            cheapShotFace = new GameObject("Laughing smoke", typeof(RectTransform), typeof(RawImage)).GetComponent<RawImage>();
            cheapShotFace.transform.SetParent(cheapShotCover,false);
            RpgUi.Place(cheapShotFace.rectTransform,.30f,.24f,.70f,.93f);
            const int size = 128;
            var texture = new Texture2D(size,size,TextureFormat.RGBA32,false);
            var pixels = new Color32[size*size];
            for (int y=0;y<size;y++)
            for (int x=0;x<size;x++)
            {
                float u=(x+.5f)*2/size-1, v=(y+.5f)*2/size-1;
                float noise=Mathf.PerlinNoise(5+u*4,9+v*4);
                float smoke=Mathf.Clamp01((1-Mathf.Sqrt(u*u+v*v)+.37f*(noise-.5f))*2);
                var color=Color.Lerp(new Color(.24f,.10f,.30f),new Color(.78f,.65f,.84f),noise*smoke);
                float eye=(Mathf.Abs(u)-.33f)/.19f, lid=(v-.21f-.31f*(Mathf.Abs(u)-.33f))/.075f;
                float smile = -.20f + .74f*u*u;
                if (eye*eye+lid*lid<1) color=new Color(1f,.78f,.42f);
                if (Mathf.Abs(u)<.52f && v<smile && v>smile-.16f*(1-u*u/.271f)) color=new Color(.12f,.04f,.14f);
                color.a=smoke;
                pixels[y*size+x]=color;
            }
            texture.SetPixels32(pixels);texture.Apply(false,true);
            cheapShotFace.texture=texture;
            DockText("Swap notice",cheapShotCover,.10f,.06f,.90f,.23f,22,RpgUi.Ivory).text="Cheap Shot   |   New question";
        }


        private void PrepareEnemySpecial()
        {
            if (fearCheckedForQuestion)
                return;
            fearCheckedForQuestion = true;
            bool HasTierAtLeast(QuestionDifficulty required) =>
                Enumerable.Range(0, (int)QuestionDifficulty.VeryHard + 1)
                    .Select(tier => (QuestionDifficulty)tier).Where(TierAvailable)
                    .Any(tier => battle.PickDifficulty(tier, TierAvailable, 0) >= required ||
                        battle.PickDifficulty(tier, TierAvailable, 99) >= required);
            if (battle.TryReadyFear(run, Random.Range(0, 100), Random.Range(0, 100), HasTierAtLeast,
                () => StoryEnemy ? storyPool.HasExpanded : questionDeck.HasExpandedQuestions || abrahamReviewDeck?.HasExpandedQuestions == true || boardFallbackDeck.HasExpandedQuestions || archiveDeck.HasExpandedQuestions, beforeCommit: battle.NeedsEarlyFear) ||
                HasTierAtLeast(battle.FearCounterTier) && Random.Range(0, 100) < battle.EnemyChance(20) &&
                (constructFighting || Enumerable.Range(0, 4).Any(i => (StoryEnemy ? EnemyQuestions((QuestionDifficulty)i).Count((QuestionDifficulty)i, QuestionFormat.TrueFalse) : binaryDeck.CountAt((QuestionDifficulty)i)) > 0)) && battle.TryReadyTwist(run))
            {
                if (battle.ArmedSpecial != FearSpecial.None)
                    battleStage.ReadyFear(battle.ArmedSpecial, reduceStoryMotion);
                else if (battle.PitchWallTurns > 0)
                    battleStage.SetPitchWall(true, reduceStoryMotion);
            }
        }

        private string EnemyTelegraph()
        {
            var move = battle.ArmedSpecial;
            string name = FearSpecials.Name(move);
            string tier = DifficultyName(battle.FearCounterTier);
            string label = $"{name} (Rank {battle.FearAbilityRank}, {battle.GiftFearCost(move)} Fear)";
            if (move == FearSpecial.PitchToss) return label + ". Jar lands when you choose difficulty. Next two timers run 20% faster.";
            if (!FearSpecials.CanInterrupt(move) && move != FearSpecial.None)
                return label + (TriviaBattle.IsField(move) ? ". Field rises on resolution. Use shelter or cleansing." : ". Activates on resolution.");
            if (move == FearSpecial.DreadBlade)
                return $"{label}: Attack and the surviving enemy counters for {FearSpecials.StrikeAmount(move)} damage. Defend and answer {tier} or higher to block it.";
            if (FearSpecials.IsDirect(move))
                return $"{label}: {FearSpecials.StrikeAmount(move)} damage. Defend and answer {tier} or higher to stop it.";
            int amount = battle.ArmedEffectAmount(run);
            string outcome = move switch
            {
                FearSpecial.FieryFurnace => "1 Burn per 12 accumulated answering seconds; maximum one pulse per question",
                FearSpecial.DeepFreeze => "gain 10% Cold per question; the timer accelerates from 50%",
                FearSpecial.PitchToss => "sticky pitch speeds the next two question timers by 20%",
                FearSpecial.Renewal => $"heal {amount} HP",
                FearSpecial.Shakedown => $"steal up to {Mathf.Min(amount, battle.Faith)} Faith instead of the normal HP hit",
                FearSpecial.CheapShot => "swap the next unanswered multiple-choice question",
                FearSpecial.TwistedWords => "turn the next question into True or False",
                FearSpecial.BreakConcentration => "remove an extra prepaid scan turn",
                FearSpecial.PlayerStunFaith or FearSpecial.PlayerStunItems =>
                    $"lock {(move == FearSpecial.PlayerStunFaith ? "Faith abilities" : "items")} for {(battle.IsBoss ? "1d4 turns" : "1 turn")}",
                FearSpecial.Shaken => $"drain up to {battle.ShakenBudget} Faith over four questions",
                FearSpecial.EmberBrand => $"inflict Burning for {battle.BurnStrength} HP per tick",
                FearSpecial.StormField => battle.RangedAttack || battle.Defending ? "your ranged or defensive answer avoids contact on a hit" :
                    "contact or whip follow-up can take an electrical counter; throw only to stay safe",
                FearSpecial.FrostGale => "a 3 HP blast of cold",
                FearSpecial.VenomThorns => "poison for 2 extra HP on qualifying hits this encounter",
                FearSpecial.FalseTestimony when battle.ArmedFaithTarget != null => $"lock {battle.ArmedFaithTarget} next turn",
                _ => amount > 0 ? $"{amount} HP hit" : null
            };
            return $"{label}{(outcome == null ? "" : $": {outcome}")}.\nAnswer {tier} or higher to stop it.";
        }

        private string EnemyInterruptHint(QuestionDifficulty difficulty)
        {
            string hint = string.Empty;
            if (FearSpecials.IsDirect(battle.ArmedSpecial)) return battle.Defending ? "\n"+battle.DefensePreview(difficulty) : "\nSurviving enemy strikes back";
            if (battle.ArmedSpecial == FearSpecial.FalseTruce)
                hint = $"\nGuarded hit: {battle.TruceRetaliationChance}% chance to retaliate for 2 damage";
            else if (battle.ArmedSpecial == FearSpecial.StormField && (battle.RangedAttack || battle.Defending)) hint = "\nCorrect: avoid field contact";
            else if (battle.CanInterruptArmedSpecial(difficulty))
                hint = "\nCorrect: interrupt";
            else if (FearSpecials.CanInterrupt(battle.ArmedSpecial))
            {
                int remaining = battle.RemainingArmedEffect(difficulty, run);
                hint = battle.ArmedSpecial switch
                {
                    FearSpecial.Renewal => $"\nCorrect: enemy heals {remaining} HP",
                    FearSpecial.Shakedown => $"\nCorrect: lose up to {Mathf.Min(remaining, battle.Faith)} Faith",
                    _ => remaining > 0 ? $"\nCorrect: take a {remaining} HP counter" : "\nCorrect: special still lands"
                };
            }
            if (battle.Burning && difficulty >= battle.BurningTier)
                hint += "\nCorrect: douse Burning";
            return hint;
        }


        private string EnemySpecialFeedback()
        {
            string charge = battle.LastChargeBlock > 0 ? $"\nGather Dread blocked {battle.LastChargeBlock} damage." : "";
            string text = battle.LastSpecialUsed == FearSpecial.None ? string.Empty
                : $"\n{FearSpecials.Name(battle.LastSpecialUsed)} used ({battle.LastFearCost} Fear).";
            if (battle.LastSpecialUsed == FearSpecial.FireCurse)
                text = battle.LastGuardCritical ? "\nCritical flaming weapon hit (+1)." : "\nFlaming weapon hit.";
            if (battle.FieldResult != null) text += "\n" + battle.FieldResult;
            if (battle.GroveSpirit && battle.LastEnemyHitDamage > 0)
                text += battle.SpiritResisted > 0 ? $"\nSpirit resisted {battle.SpiritResisted} damage." : "\nSpirit struck for full damage.";
            if (battle.LastAdvancedEffect != null)
                text += "\n" + battle.LastAdvancedEffect;
            if (battle.LastPitchIgnited) text += "\nYou crossed the burning pitch and caught fire. A correct Hard or higher answer douses it.";
            if (battle.LastMantleIgnited) text += "\nEmber Mantle ignited you. Burning starts next question (1 HP). A correct Hard or higher answer douses it.";
            if (battle.LastMiracleDamage > 0)
                text += $"\nWorking of Miracles reflected {battle.LastMiracleDamage} HP.";
            if (battle.LastShakenTransfer > 0)
                text += $"\nShaken: -{battle.LastShakenTransfer} Faith, +{battle.LastShakenTransfer} enemy Fear.";
            else if (battle.LastShakenTransfer == 0)
                text += "\nShaken: no Faith to drain this question.";
            if (battle.LastSpecialUsed == FearSpecial.Shaken && battle.ShakenQuestions == 4)
                text += "\nShaken for the next four questions.";
            if (battle.LastFaithStolen > 0)
                text += $"\n{battleEnemyName} stole {battle.LastFaithStolen} Faith.";
            if (battle.LastEnemyHealing > 0)
                text += $"\n{battleEnemyName} recovered {battle.LastEnemyHealing} HP.";
            if (battle.LastSpecialDamage > 0 && battle.LastIncomingDamage > 0)
                text += $"\nCounterattack: {battle.LastSpecialDamage} HP before defenses.";
            if (battle.LastFaithLock != null)
                text += $"\n{battle.LastFaithLock} locked for the next turn.";
            if (battle.LastEnemyStunRoll > 0)
                text += $"\nStun roll: {battle.LastEnemyStunRoll}. No enemy Fear for {battle.EnemyStunTurns} " +
                    (battle.EnemyStunTurns == 1 ? "turn." : "turns.");
            if (battle.LastSpecialUsed == FearSpecial.EmberBrand)
                text += $"\nBurning: a correct {DifficultyName(battle.BurningTier)} or higher answer puts it out.";
            if (battle.LastPassiveTechnique == CombatTechnique.DivineIntervention && battle.LastBurnDamage == 0 && battle.Burning &&
                battle.LastIncomingDamage == 0)
                text += "\nDivine Intervention protected you from the flame.";
            if (battle.LastBurnResisted > 0) text += "\nChest piece blocked 1 Burning damage.";
            if (battle.LastPoisonResisted > 0) text += "\nChest piece blocked 1 poison damage.";
            if (battle.LastBurnExtinguished)
                text += "\nThe flame goes out.";
            else if (battle.LastBurnDamage > 0)
                text += $"\nBurning dealt {battle.LastBurnDamage} HP.";
            if (battle.LastSpecialDamage > 0 && battle.PendingDamage > 0)
                text += "\nYou can choose a defense after continuing.";
            return text + charge;
        }
    }
}
