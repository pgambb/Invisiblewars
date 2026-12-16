using System;
using System.Collections;
using UnityEngine;

namespace InvisibleWars
{
    public sealed partial class BattleStage
    {
        private Color fearAuraTint;

        private RectTransform tarCoat;
        internal void SetTarCoat(bool visible)
        {
            if (visible && tarCoat == null)
            {
                tarCoat = new GameObject("Sticky pitch on hero",typeof(RectTransform)).GetComponent<RectTransform>();
                tarCoat.SetParent(hero.transform,false);
                RpgUi.Place(tarCoat,.35f,.42f,.63f,.63f);
                for (int i=0;i<14;i++)
                {
                    var drip = new GameObject("Tar drip",typeof(RectTransform),typeof(UnityEngine.UI.Image)).GetComponent<UnityEngine.UI.Image>();
                    drip.raycastTarget=false;
                    drip.transform.SetParent(tarCoat,false);
                    float x=.1f+.73f*Mathf.Repeat(i*.618f,1);
                    float y=.3f+.4f*Mathf.Sin(i*1.7f);
                    RpgUi.Place(drip.rectTransform,x,y,x+.045f+.08f*(i%3),y+.22f);
                    drip.color = new Color(.075f,.055f,.046f,.9f);
                }
            }
            if (tarCoat != null) tarCoat.gameObject.SetActive(visible);
        }

        internal IEnumerator ShowPitchCast(bool fire, bool reduced)
        {
            var from = (Vector2)techniqueEffects.InverseTransformPoint(enemy.rectTransform.position);
            var to = (Vector2)techniqueEffects.InverseTransformPoint(hero.rectTransform.position);
            from += Vector2.up * (fire ? 58 : 12);
            var rest = enemy.texture;
            var clay = new Color(.56f,.29f,.13f);
            var tar = new Color(.09f,.065f,.055f);
            techniqueEffects.gameObject.SetActive(true);
            sound.PlayTechnique(fire ? CombatTechnique.CallFireDown : CombatTechnique.Fieldcraft, casting:true);
            for (float elapsed = 0; elapsed < 1f; elapsed += Time.unscaledDeltaTime / (reduced ? .45f : .95f))
            {
                while (menuIsOpen?.Invoke() == true) yield return null;
                if (!reduced && enemySwing?.Length > 1)
                    enemy.texture = enemySwing[Mathf.Min(enemySwing.Length-1, Mathf.FloorToInt(elapsed*enemySwing.Length))];
                float p = Mathf.Clamp01(elapsed/.60f);
                Vector2 jar = Vector2.Lerp(from,to,p) + Vector2.up * (reduced ? 0 : 68*Mathf.Sin(p*Mathf.PI));
                for (int i=0; i<techniquePieces.Length; i++)
                {
                    float a = i*2.4f;
                    if (fire)
                    {
                        float u = Mathf.Clamp01(elapsed*1.8f - i*.55f/techniquePieces.Length);
                        var spread = new Vector2(Mathf.Cos(a),Mathf.Sin(a))*(8+30*u);
                        var color = u < .26f ? new Color(.87f,.86f,.71f) : Color.Lerp(Color.yellow, new Color(1,.22f,.04f), i%5/4f);
                        PutTechniqueLight(i,Vector2.Lerp(from,to,u)+spread,new Vector2(42,9+i%6),-8,color,Mathf.Clamp01((1-elapsed)*6));
                    }
                    else if (p < 1)
                    {
                        Vector2 offset = i==1 ? Vector2.up*13 : i==2 ? Vector2.up*18 : Vector2.zero;
                        PutTechniqueLight(i,jar+offset,i==0 ? new Vector2(24,26) : new Vector2(13,6),0,clay,i<3 ? 1:0);
                    }
                    else
                    {
                        float splash = Mathf.Clamp01((elapsed-.6f)*5);
                        var offset = new Vector2(Mathf.Cos(a)*35,Mathf.Sin(a)*48)*splash;
                        PutTechniqueLight(i,to+offset, new Vector2(8+i%12, 7+i%9+12*splash),a*32,tar,1);
                    }
                }
                yield return null;
            }
            enemy.texture = rest;
            techniqueEffects.gameObject.SetActive(false);
        }

        public IEnumerator ShowEnemyHealing(Action onHeal)
        {
            sound.PlayTechnique(CombatTechnique.Fieldcraft, casting: true);
            onHeal();
            yield return ShowStatusParticles(enemy.rectTransform, new Color(0.48f, 1f, 0.52f), true);
        }

        public IEnumerator ShowBurnResolution(bool doused)
        {
            sound.PlayTechnique(doused ? CombatTechnique.SteadyMind : CombatTechnique.CallFireDown, casting: true);
            yield return ShowStatusParticles(hero.rectTransform,
                doused ? new Color(0.49f, 0.85f, 1f) : new Color(1f, 0.37f, 0.11f), doused);
        }

        private IEnumerator ShowStatusParticles(RectTransform target, Color tint, bool rising)
        {
            ResetIdlePose();
            techniqueEffects.gameObject.SetActive(true);
            Vector2 center = techniqueEffects.InverseTransformPoint(target.position);
            const float seconds = 0.52f;
            for (float time = 0f; time < seconds; time += Time.unscaledDeltaTime)
            {
                float progress = time / seconds;
                for (int i = 0; i < techniquePieces.Length; i++)
                {
                    float angle = i * 2.39996f;
                    float spread = 24f + (i % 7) * 6f;
                    var offset = new Vector2(Mathf.Cos(angle) * spread, Mathf.Sin(angle) * spread * 0.64f);
                    offset += Vector2.up * (rising ? 86f : 38f) * progress;
                    PutTechniqueLight(i, center + offset, Vector2.one * (6f + i % 5 * 2f),
                        45f + progress * 80f, tint, 1f - progress);
                }
                yield return null;
            }
            techniqueEffects.gameObject.SetActive(false);
        }

        public IEnumerator ShowFaithSiphon(bool reduced)
        {
            Vector2 start = techniqueEffects.InverseTransformPoint(hero.rectTransform.position);
            Vector2 end = techniqueEffects.InverseTransformPoint(enemy.rectTransform.position);
            var blue = new Color(.25f, .72f, 1f);
            var purple = new Color(.76f, .28f, .98f);
            techniqueEffects.gameObject.SetActive(true);
            float duration = reduced ? .4f : .9f;
            for (float elapsed = 0; elapsed < duration; elapsed += Time.unscaledDeltaTime)
            {
                while (menuIsOpen?.Invoke() == true) yield return null;
                float t = elapsed / duration;
                for (int i = 0; i < techniquePieces.Length; i++)
                {
                    float phase = i * 2.4f;
                    float p = reduced ? (i % 2) : Mathf.Clamp01(1.45f * t - .45f * i / techniquePieces.Length);
                    Vector2 offset = new Vector2(Mathf.Cos(phase + p * 15), Mathf.Sin(phase + p * 15)) * 22;
                    PutTechniqueLight(i, Vector2.Lerp(start, end, p) + offset, Vector2.one * (5 + i % 4),
                        45, Color.Lerp(blue, purple, Mathf.InverseLerp(.42f,.58f,p)), Mathf.Sin(Mathf.PI*t));
                }
                yield return null;
            }
            techniqueEffects.gameObject.SetActive(false);
        }

        public IEnumerator ShowShieldPin(bool reduced)
        {
            var previous = hero.texture;
            if (heroShield?.Length > 0) hero.texture = heroShield[heroShield.Length - 1];
            Vector2 shield = techniqueEffects.InverseTransformPoint(hero.rectTransform.position);
            shield += new Vector2(32, 8);
            Vector2 bow = techniqueEffects.InverseTransformPoint(enemy.rectTransform.position);
            float angle = Mathf.Atan2(shield.y-bow.y, shield.x-bow.x) * Mathf.Rad2Deg;
            Vector2 shaft = (bow - shield).normalized;
            techniqueEffects.gameObject.SetActive(true);
            for (float t = 0; t < .52f; t += Time.unscaledDeltaTime)
            {
                while (menuIsOpen?.Invoke() == true) yield return null;
                Vector2 tip = reduced ? shield : Vector2.Lerp(bow,shield,Mathf.Clamp01(t/.20f));
                PutTechniqueLight(0, tip + shaft*22, new Vector2(44,4), angle, new Color(.93f,.76f,.47f), 1);
                for (int i = 1; i < techniquePieces.Length; i++)
                {
                    float a = i * 2.4f;
                    Vector2 dir = new Vector2(Mathf.Cos(a),Mathf.Sin(a));
                    float p = reduced ? .45f : Mathf.InverseLerp(.20f,.52f,t);
                    PutTechniqueLight(i, shield + dir*(8+24*p), new Vector2(6,3), a*Mathf.Rad2Deg,
                        new Color(.72f,.87f,1f), t >= .20f ? 1-p : 0);
                }
                yield return null;
            }
            hero.texture = previous;
            techniqueEffects.gameObject.SetActive(false);
        }

        public IEnumerator ShowPoisonDrop(bool reduced)
        {
            Vector2 center = techniqueEffects.InverseTransformPoint(hero.rectTransform.position);
            techniqueEffects.gameObject.SetActive(true);
            for (float t=0; t<.52f; t+=Time.unscaledDeltaTime)
            {
                while (menuIsOpen?.Invoke()==true) yield return null;
                float p = t/.52f;
                Vector2 drop = center + new Vector2(26, reduced ? 0 : 17-47*p*p);
                for (int i=0;i<techniquePieces.Length;i++)
                {
                    float h=(float)i/(techniquePieces.Length-1);
                    float width = 1+14*Mathf.Sin(Mathf.PI*Mathf.Pow(h,.60f));
                    PutTechniqueLight(i,drop+Vector2.up*h*23,new Vector2(width,3),0,
                        new Color(.74f,.35f,.95f),1-Mathf.InverseLerp(.65f,1,p));
                }
                yield return null;
            }
            techniqueEffects.gameObject.SetActive(false);
        }

        public IEnumerator ShowTruceFlag(bool reduced)
        {
            Vector2 hand = techniqueEffects.InverseTransformPoint(enemy.rectTransform.position);
            hand += new Vector2(-40, 37);
            techniqueEffects.gameObject.SetActive(true);
            for (float t = 0; t < .65f; t += Time.unscaledDeltaTime)
            {
                while (menuIsOpen?.Invoke() == true) yield return null;
                float alpha = 1 - Mathf.InverseLerp(.43f,.65f,t);
                PutTechniqueLight(0, hand + Vector2.up * 30, new Vector2(4,60), 0, Color.gray, alpha);
                for (int i = 1; i < techniquePieces.Length; i++)
                {
                    float u = (float)i / (techniquePieces.Length - 1);
                    float wave = reduced ? 0 : Mathf.Sin(t * 13 - u * 5) * u * 6;
                    PutTechniqueLight(i, hand + new Vector2(-u * 52, 45 + wave), new Vector2(4,27 - u * 4), 0, Color.white, alpha);
                }
                yield return null;
            }
            techniqueEffects.gameObject.SetActive(false);
        }

        public IEnumerator ShowPinningWeb(bool reduced)
        {
            techniqueEffects.gameObject.SetActive(true);
            Vector2 foot = techniqueEffects.InverseTransformPoint(hero.rectTransform.position);
            foot += Vector2.down * hero.rectTransform.rect.height * .32f;
            for (float t = 0; t < .48f; t += Time.unscaledDeltaTime)
            {
                while (menuIsOpen?.Invoke() == true) yield return null;
                float scale = reduced ? 1 : Mathf.Clamp01(t / .22f);
                for (int i = 0; i < techniquePieces.Length; i++)
                {
                    float a = i % 8 * Mathf.PI / 4;
                    Vector2 direction = new Vector2(Mathf.Cos(a), .55f * Mathf.Sin(a));
                    bool spoke = i < 8;
                    float r = spoke ? 24 : 11 + (i / 8) * 10;
                    PutTechniqueLight(i, foot + direction * r * scale,
                        new Vector2(spoke ? 49 : r * .76f, 3) * scale,
                        Mathf.Atan2(direction.y,direction.x)*Mathf.Rad2Deg + (spoke ? 0 : 90),
                        new Color(.72f,.85f,1f), 1 - Mathf.InverseLerp(.34f,.48f,t));
                }
                yield return null;
            }
            techniqueEffects.gameObject.SetActive(false);
        }

        private void RenderArcherShot(FearSpecial move, RectTransform target, float elapsed, float impact, bool reduced)
        {
            techniqueEffects.gameObject.SetActive(true);
            Vector2 end = techniqueEffects.InverseTransformPoint(coverBraced ? CoverContactPoint() : target.position);
            Vector2 start = techniqueEffects.InverseTransformPoint(enemy.rectTransform.position);
            float travel = Mathf.InverseLerp(impact - .18f, impact, elapsed);
            bool ranging = move == FearSpecial.RangingShot;
            Color color = ranging ? new Color(.96f,.53f,.27f) : new Color(1,.87f,.24f);
            for (int i = 0; i < techniquePieces.Length; i++)
            {
                float a = i * Mathf.PI * 2 / techniquePieces.Length;
                Vector2 radial = new Vector2(Mathf.Cos(a), Mathf.Sin(a));
                bool trail = !reduced && elapsed < impact && travel > 0;
                Vector2 position = trail ? Vector2.Lerp(start,end, Mathf.Clamp01(travel - i * .009f))
                    : end + radial * (ranging ? 35 : 20 + 45 * Mathf.Clamp01((elapsed-impact)/.18f));
                float alpha = elapsed < impact ? (ranging || trail ? .85f : 0) : 1 - Mathf.InverseLerp(impact,impact+.19f,elapsed);
                PutTechniqueLight(i, position, trail ? new Vector2(18,4) : new Vector2(8,3),
                    trail ? Mathf.Atan2(end.y-start.y,end.x-start.x)*Mathf.Rad2Deg : a*Mathf.Rad2Deg + (ranging ? 90 : 0), color, alpha);
            }
        }

        private void RenderEnemySpecial(FearSpecial move, RectTransform target, float elapsed, float impact, bool defending)
        {
            if (move == FearSpecial.None || elapsed < impact - 0.13f)
                return;
            techniqueEffects.gameObject.SetActive(true);
            Vector2 center = techniqueEffects.InverseTransformPoint(coverBraced ? CoverContactPoint() : target.position);
            float progress = Mathf.Clamp01((elapsed - impact + 0.13f) / 0.40f);
            var tint = defending ? new Color(0.45f, 0.83f, 1f) : move switch
            {
                FearSpecial.VenomArrow or FearSpecial.VenomThorns => new Color(0.49f, 0.89f, 0.24f),
                FearSpecial.EmberBrand => new Color(1f, 0.42f, 0.12f),
                FearSpecial.Shakedown or FearSpecial.CounterfeitReward => new Color(0.98f, 0.72f, 0.23f),
                _ => new Color(0.73f, 0.35f, 1f)
            };
            bool strike = FearSpecials.StrikeAmount(move) > 0;
            for (int i = 0; i < techniquePieces.Length; i++)
            {
                float angle = i * 2.39996f;
                float radius = Mathf.Lerp(24f, 78f + i % 4 * 9f, progress);
                Vector2 offset = new Vector2(Mathf.Cos(angle) * radius, Mathf.Sin(angle) * radius * 0.72f);
                if (strike)
                    offset = new Vector2((i % 15 - 7f) * 9f, (i % 15 - 7f) * 4f + (i / 15 - 0.5f) * 43f);
                Vector2 size = strike ? new Vector2(15f, 4f + progress * 5f) : Vector2.one * (6f + i % 3 * 3f);
                PutTechniqueLight(i, center + offset, size, strike ? 26f : angle * Mathf.Rad2Deg,
                    tint, Mathf.Sin(Mathf.PI * progress));
            }
        }
    }
}
