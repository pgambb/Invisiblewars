using System.Collections;
using UnityEngine;
using UnityEngine.UI;

namespace InvisibleWars
{
    public sealed partial class BoardPrototypeController
    {
        private TriviaAttempt fieldAttempt;
        private double fieldAt;
        private void StartFieldClock(TriviaAttempt attempt)
        {
            if (battle == null || !battle.HasExposure || battle.Journey != TriviaBattle.JourneyQuiz.None) return;
            fieldAttempt = attempt;
            fieldAt = TriviaClock;
            StartCoroutine(TrackField(attempt, questionHeading.text));
        }
        private IEnumerator TrackField(TriviaAttempt attempt, string heading)
        {
            while (fieldAttempt == attempt && trivia == attempt && !attempt.IsFinished && battle != null)
            {
                SampleField();
                if (battle.WarriorHealth == 0)
                {
                    attempt.TryExpire(double.MaxValue);
                    ShowQuestionResult(attempt);
                    yield break;
                }
                questionHeading.text = heading + "  |  " + battle.FieldStatus;
                yield return null;
            }
        }
        private void SampleField()
        {
            double now = TriviaClock;
            int hp = battle.WarriorHealth;
            if ((cheapShotCover == null || !cheapShotCover.gameObject.activeSelf) && battle.CountExposure(now - fieldAt))
            {
                run.RecordWarriorDamage(Mathf.Max(0,hp-battle.WarriorHealth));
                UpdateBattleVitals();
                prototypeAudio.PlayWeather(battle.WarriorHealth < hp ? 1 : 4);
                battleStage.ShowField(battle, reduceStoryMotion);
                FloatCombatText(battle.FieldResult,0,battle.WarriorHealth < hp ? RpgUi.Health : RpgUi.Faith);
            }
            fieldAt = now;
        }
        private void FinishFieldClock(TriviaAttempt attempt)
        {
            if (fieldAttempt != attempt || battle == null) return;
            SampleField();
            fieldAttempt = null;
        }
    }

    public sealed partial class BattleStage
    {
        private Material weatherMaterial, wardMaterial;
        private RawImage wardArt;
        private IEnumerator RaiseQuench()
        {
            if (heroShield == null || heroShield.Length < 7 || striking) yield break;
            for (int i=0;i<7 && !striking;i++)
            {
                if (heroShield[i]) hero.texture=heroShield[i];
                yield return new WaitForSeconds(.085f);
            }
            if (!striking) hero.texture=heroIdle;
        }
        private RawImage weatherArt;
        private TriviaBattle weatherBattle;
        private FearSpecial shownField;
        private int shownCold, shownPitch, shownProtection;
        internal void ShowField(TriviaBattle battle, bool reduced)
        {
            if (weatherBattle != battle)
            {
                weatherBattle = battle;
                shownField = FearSpecial.None;
                shownCold = shownPitch = shownProtection = 0;
            }
            int protection = battle.Believing ? 8 : battle.ShelterPoints;
            bool visible = !battle.IsFinished && (battle.HasExposure || protection > 0);
            if (!visible && weatherArt == null) return;
            if (weatherArt == null)
            {
                weatherArt = new GameObject("Combat environment",typeof(RectTransform),typeof(RawImage)).GetComponent<RawImage>();
                var rect = weatherArt.rectTransform;
                rect.SetParent(background.transform,false);
                rect.anchorMin=Vector2.zero; rect.anchorMax=Vector2.one;
                rect.offsetMin=rect.offsetMax=Vector2.zero;
                weatherArt.raycastTarget=false;
                weatherMaterial=new Material(Resources.Load<Shader>("PrototypeArt/CombatWeather"));
                weatherArt.material=weatherMaterial;
                wardArt=new GameObject("Hero environmental protection",typeof(RectTransform),typeof(RawImage)).GetComponent<RawImage>();
                wardArt.raycastTarget=false;
                var wr=wardArt.rectTransform;
                wr.SetParent(hero.rectTransform,false); wr.anchorMin=Vector2.zero; wr.anchorMax=Vector2.one;
                wr.offsetMin=wr.offsetMax=Vector2.zero;
                wardMaterial=new Material(weatherMaterial); wardMaterial.SetFloat("_WardOnly",1);
                wardArt.material=wardMaterial;
            }
            weatherArt.gameObject.SetActive(visible);
            wardArt.gameObject.SetActive(visible && protection>0);
            bool pitch = battle.PitchQuestions > shownPitch;
            int field = battle.EnvironmentMove == FearSpecial.FieryFurnace ? 1 : battle.EnvironmentMove == FearSpecial.DeepFreeze ? 2 : 0;
            if (visible && (shownField != battle.EnvironmentMove || pitch || shownCold/25 < battle.ColdPercent/25 || protection > shownProtection))
            {
                sound.PlayWeather(pitch ? 3 : protection > shownProtection ? 4 : field==1 ? 1 : 2);
                if (protection > shownProtection)
                {
                    wardMaterial.SetFloat("_Cast",Time.time);
                    if (battle.Occupation == HeroOccupation.FutureWarrior && !reduced) StartCoroutine(RaiseQuench());
                }
                if (pitch) weatherMaterial.SetFloat("_Toss",Time.time);
            }
            weatherMaterial.SetFloat("_Mode",field);
            weatherMaterial.SetFloat("_Pitch",battle.PitchQuestions);
            weatherMaterial.SetFloat("_Cold",battle.ColdPercent/100f);
            wardMaterial.SetFloat("_Motion",reduced?0:1);
            wardMaterial.SetFloat("_Ward",protection>0 ? (int)battle.Occupation+1 : 0);
            weatherMaterial.SetFloat("_Motion",reduced?0:1);
            shownField=battle.EnvironmentMove; shownPitch=battle.PitchQuestions;
            shownProtection=protection; shownCold=battle.ColdPercent;
        }
    }
}
