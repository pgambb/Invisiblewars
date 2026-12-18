using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace InvisibleWars
{
    [Serializable]
    internal sealed class PrayerProgress
    {
        public int inherited, peak;
        public bool used;
        public List<string> defeats = new();
        internal int Total => Math.Min(100, inherited + peak);
        internal bool Credit(int cost, ref int attempt)
        {
            if (cost <= 0 || Total >= 100) return false;
            attempt = Math.Min(100 - inherited, attempt + cost);
            if (attempt <= peak) return false;
            peak = attempt;
            return true;
        }

        internal bool RecordDefeat(string key, int level, Func<int> roll)
        {
            if (used || Total < 100) return false;
            defeats ??= new List<string>();
            if (defeats.Contains(key)) return false;
            defeats.Add(key);
            used = roll() < 5 + level - 1;
            return true;
        }

        internal PrayerProgress NextChapter() => new PrayerProgress { inherited = Total, used = used };
    }

    public sealed partial class BoardPrototypeController
    {
        private PrayerProgress prayer;
        private int attemptFaith;
        private Button effectCancel, packButton;
        private bool arranging;
        private Treasure? swapSource;

        private void PayBoardFaith(int cost)
        {
            warriorFaith -= cost;
            RecordFaithPaid(cost);
        }

        private void RecordFaithPaid(int cost)
        {
            LogGenesis("faith-spent", cost.ToString());
            if (prayer != null && prayer.Credit(cost, ref attemptFaith)) SavePrayer();
        }

        private void SavePrayer()
        {
            try { SaveStore.UpdatePrayer(saveId, chapter, prayer); }
            catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
            { Debug.LogWarning("Could not save campaign prayer progress: " + ex.Message); }
        }

        private IEnumerator PlaySecondStrike()
        {
            battlePanel.SetActive(false);
            yield return battleStage.Strike(true, false, battle.EnemyHealth == 0, UpdateBattleVitals,
                technique: CombatTechnique.DoubleStrike, reduced: reduceStoryMotion);
            ShowBattleTurn("Double Strike landed.");
        }

        private bool HandleCombatSurvival(Action resume)
        {
            var effect = battle.SurvivalEffect;
            if (effect == null) return false;
            battle.SurvivalEffect = null;
            StartCoroutine(PresentSurvival(effect, resume));
            return true;
        }

        private IEnumerator PresentSurvival(string effect, Action resume)
        {
            battlePanel.SetActive(false);
            bool rise = effect == "Resurrection";
            if (InMosesQuiz)
                yield return boardActors.ShowMapActivation(occupation, rise || effect == "Dodge" ? effect : "BackpackSacrifice", reduceStoryMotion);
            else if (rise) yield return battleStage.ResurrectionActivation(reduceStoryMotion);
            else yield return battleStage.ScholarEvasion(effect != "Dodge", reduceStoryMotion);
            if (rise) effect = "Resurrection restored your health. Your Faith and carried items are gone.";
            OpenNotice(effect, resume);
        }

        private void OpenNotice(string text, Action resume)
        {
            OpenBoardConfirmation(text, resume);
            effectCancel.gameObject.SetActive(false);
            effectAccept.GetComponentInChildren<TMP_Text>(true).text = "Continue";
        }

        private bool TryCampaignMiracle(string cause)
        {
            if (prayer == null || prayer.used || prayer.Total < 100) return false;
            string key = $"{run.Position}/{run.RollNumber}/{cause}";
            if (!prayer.RecordDefeat(key, run.HeroLevel, () => UnityEngine.Random.Range(0,100))) return false;
            SavePrayer();
            if (!prayer.used) return false;
            bool boss = battle?.IsBoss == true;
            if (battle != null)
            {
                warriorFaith = battle.Faith;
                if (InMosesQuiz) EndMosesQuiz();
                else { battle = null; CloseBattleView(); }
            }
            warriorHealth = Mathf.Min(HeroMaxHealth, UnityEngine.Random.Range(1,7) + UnityEngine.Random.Range(1,7));
            run.FinishMovement();
            FinishMosesMove();
            battlePanel.SetActive(false);
            battleVitals.transform.parent.gameObject.SetActive(false);
            boardPanel.SetActive(false);
            moving = true;
            StartCoroutine(PresentCampaignMiracle(boss));
            return true;
        }

        private IEnumerator PresentCampaignMiracle(bool boss)
        {
            yield return boardActors.ShowMapActivation(occupation, "Resurrection", reduceStoryMotion);
            OpenNotice("This is my child in whom I am well pleased.", () =>
            {
                moving = false;
                if (altarDefense && run.Encounters.At(run.Position) is BoardEncounter patrol) StartBattle(patrol);
                else if (boss) StartBattle(null);
                else ResumeBoard($"You stand again with {warriorHealth} HP.");
            });
        }
    }
}
