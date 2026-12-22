using System.Collections;
using UnityEngine;
using UnityEngine.UI;

namespace InvisibleWars
{
    public sealed partial class BattleStage
    {
        private RawImage activationArt;

        private IEnumerator PlayActivation(string effect, bool onHero, bool reducedMotion, float seconds, bool revive = false, RawImage unit = null)
        {
            var sheet = Resources.Load<Texture2D>("AbilityEffects/" + effect);
            if (sheet == null || !cards.activeInHierarchy) yield break;
            if (activationArt == null)
            {
                activationArt = new GameObject("Ability activation", typeof(RectTransform), typeof(RawImage))
                    .GetComponent<RawImage>();
                activationArt.rectTransform.SetParent(cards.transform, false);
                activationArt.raycastTarget = false;
            }
            var target = unit ? unit : onHero ? hero : enemy;
            var rect = activationArt.rectTransform;
            rect.position = target.rectTransform.TransformPoint(target.rectTransform.rect.center);
            rect.sizeDelta = Vector2.one * Mathf.Clamp(target.rectTransform.rect.height * 1.4f, 100f, 370f);
            rect.SetAsLastSibling();
            activationArt.texture = sheet;
            activationArt.gameObject.SetActive(true);
            try
            {
                if (revive) hero.gameObject.SetActive(true);
                float duration = reducedMotion ? .40f : seconds;
                for (float elapsed = 0; elapsed < duration;)
                {
                    float t = Mathf.Clamp01(elapsed / duration);
                    if (revive)
                    {
                        int pose = Mathf.Clamp(Mathf.FloorToInt((1f - t / .68f) * heroFall.Length), 0, heroFall.Length - 1);
                        SetTexture(hero, reducedMotion || t >= .68f ? heroIdle : heroFall[pose]);
                        hero.color = Color.Lerp(new Color(.65f,.54f,.45f), Color.white, reducedMotion ? 1f : t);
                    }
                    int frame = reducedMotion ? 18 : Mathf.Min(29, (int)(30 * t));
                    activationArt.uvRect = new Rect(frame % 6 / 6f, (4 - frame / 6) / 5f, 1f / 6, 1f / 5);
                    float alpha = reducedMotion ? Mathf.Min(1f, t * 8f, (1f - t) * 6f) : 1f;
                    activationArt.color = new Color(1f, 1f, 1f, alpha);
                    yield return null;
                    if (menuIsOpen?.Invoke() != true) elapsed += Time.unscaledDeltaTime;
                }
            }
            finally
            {
                if (revive && hero != null) { SetTexture(hero, heroIdle); hero.color = Color.white; }
                if (activationArt != null) activationArt.gameObject.SetActive(false);
            }
        }

        internal IEnumerator AdvancedActivation(AdvancedSkill skill, bool reduce) =>
            PlayActivation(skill.ToString(), skill == AdvancedSkill.Offering || skill == AdvancedSkill.CrossReference, reduce, .48f);

        internal IEnumerator ClassActivation(HeroOccupation occupation, int slot, bool reduce)
        {
            string effect = (occupation, slot) switch
            {
                (HeroOccupation.Archaeologist, 1) => "GuidedSurvey",
                (HeroOccupation.Archaeologist, 2) => "ExposeWeakness",
                (HeroOccupation.BibleScholar, 1) => "Discernment",
                (HeroOccupation.Minister, 1) => "HealingPrayer",
                (HeroOccupation.Minister, 2) => "RebukeDarkness",
                _ => null
            };
            if (effect != null)
                yield return PlayActivation(effect, effect is "Discernment" or "HealingPrayer", reduce, .55f);
        }

        internal IEnumerator ResurrectionActivation(bool reduce)
        {
            bool previous = striking;
            striking = true;
            try
            {
                if (heroOccupation == HeroOccupation.Minister && !reduce && hero.texture == heroIdle)
                {
                    foreach (var pose in heroFall)
                    {
                        SetTexture(hero,pose);
                        for (float elapsed=0; elapsed < .085f;)
                        {
                            yield return null;
                            if (menuIsOpen?.Invoke() != true) elapsed += Time.unscaledDeltaTime;
                        }
                    }
                }
                yield return PlayActivation("Resurrection",true,reduce,1.45f,revive:true);
            }
            finally { striking = previous; }
        }

        private IEnumerator GroundedEvasion(bool reduced)
        {
            bool previous=striking;striking=true;
            var home=hero.rectTransform.anchoredPosition;
            try{
                for(float elapsed=0;elapsed<.8f;){
                    if(menuIsOpen?.Invoke()==true||Time.timeScale==0){yield return null;continue;}
                    hero.texture=ArchaeologistEvasion.Frame(heroShield[0].name,ArchaeologistEvasion.Clip.Sidestep,elapsed/.8f,reduced,heroIdle);
                    hero.rectTransform.anchoredPosition=home;
                    yield return null;elapsed+=Time.unscaledDeltaTime;
                }
            }finally{hero.texture=heroIdle;hero.rectTransform.anchoredPosition=home;striking=previous;}
        }

        internal IEnumerator ScholarEvasion(bool sacrificed, bool reduce) =>
            !sacrificed&&heroOccupation==HeroOccupation.Archaeologist ? GroundedEvasion(reduce) :
            PlayActivation(sacrificed ? "BackpackSacrifice" : "Dodge", true, reduce, .6f);
    }
}
