using System;
using System.Collections;
using UnityEngine;

namespace InvisibleWars
{
    public sealed partial class BattleStage
    {
        private Color fearAuraTint;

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

        private void RenderEnemySpecial(FearSpecial move, RectTransform target, float elapsed, float impact, bool defending)
        {
            if (move == FearSpecial.None || elapsed < impact - 0.13f)
                return;
            techniqueEffects.gameObject.SetActive(true);
            Vector2 center = techniqueEffects.InverseTransformPoint(target.position);
            float progress = Mathf.Clamp01((elapsed - impact + 0.13f) / 0.40f);
            var tint = defending ? new Color(0.45f, 0.83f, 1f) : move switch
            {
                FearSpecial.VenomArrow => new Color(0.49f, 0.89f, 0.24f),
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
