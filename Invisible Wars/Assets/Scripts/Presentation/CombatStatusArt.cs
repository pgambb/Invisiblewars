using UnityEngine;
using UnityEngine.UI;

namespace InvisibleWars
{
    public sealed partial class BattleStage
    {
        private static readonly Color DamageCue = new Color32(245, 63, 67, 255);
        private static readonly Color HealCue = new Color32(83, 224, 126, 255);
        private static readonly Color GuardCue = new Color32(88, 174, 255, 255);
        private static readonly Color TimerCue = new Color32(24, 22, 34, 255);
        private static readonly Color DisruptionCue = new Color32(184, 117, 244, 255);
        private static readonly Color ResourceCue = new Color32(247, 178, 73, 255);
        private readonly RawImage[] fearOrbs = new RawImage[2];
        private readonly RawImage[] heroConditions = new RawImage[15];
        private readonly RawImage[] confusionSparks = new RawImage[ConfusionSwirl.SparkCount];
        private Texture2D statusPip;
        private Texture2D confusionStar;
        private Material timeAuraMaterial;
        private bool heroBurning;
        internal bool heroShocked, heroChilled;
        private bool heroPoisoned;
        private bool heroPitchMarked;
        private bool steadyStatusArt;
        private bool heroConfused;
        private float confusionPhase;

        private void CreateStatusArt()
        {
            statusPip = new Texture2D(16, 16, TextureFormat.RGBA32, false) { filterMode = FilterMode.Point };
            for (int y = 0; y < 16; y++)
            for (int x = 0; x < 16; x++)
            {
                float radius = (new Vector2(x + 0.5f, y + 0.5f) - Vector2.one * 8f).magnitude;
                statusPip.SetPixel(x, y, radius >= 8f ? Color.clear : new Color(1, 1, 1, radius < 5f ? 1f : 0.40f));
            }
            statusPip.Apply();
            if (auraMaterial != null)
            {
                timeAuraMaterial = new Material(auraMaterial);
                timeAuraMaterial.SetFloat("_HaloDestination", (float)UnityEngine.Rendering.BlendMode.OneMinusSrcAlpha);
            }
            for (int i = 0; i < fearOrbs.Length; i++)
                fearOrbs[i] = StatusPip("Fear effect orb", enemy.rectTransform);
            for (int i = 0; i < heroConditions.Length; i++)
                heroConditions[i] = StatusPip("Hero status particle", hero.rectTransform);
            confusionStar = ConfusionSwirl.CreateStar();
            for (int i = 0; i < confusionSparks.Length; i++)
            {
                confusionSparks[i] = StatusPip("Hero confusion spark", hero.rectTransform);
                confusionSparks[i].texture = confusionStar;
            }
        }

        private RawImage StatusPip(string name, RectTransform parent)
        {
            var pip = new GameObject(name, typeof(RectTransform), typeof(RawImage)).GetComponent<RawImage>();
            pip.rectTransform.SetParent(parent, false);
            pip.texture = statusPip;
            pip.raycastTarget = false;
            pip.gameObject.SetActive(false);
            return pip;
        }

        private static Color FearColor(FearSpecial move)
        {
            if (FearSpecials.GuardAmount(move) > 0 || move == FearSpecial.CoverWeakSpot)
                return GuardCue;
            if (FearSpecials.StrikeAmount(move) > 0 || move is FearSpecial.RainingArrows or FearSpecial.EmberBrand or FearSpecial.VenomArrow or FearSpecial.VenomThorns or FearSpecial.PitchMark)
                return DamageCue;
            return move switch
            {
                FearSpecial.Renewal => HealCue,
                FearSpecial.DreadCry or FearSpecial.CinderHaste or FearSpecial.CutTheSeconds or
                    FearSpecial.PinningShot or FearSpecial.Intimidation or FearSpecial.Urgency => TimerCue,
                FearSpecial.CounterfeitReward or FearSpecial.Shakedown or FearSpecial.RallySaboteurs => ResourceCue,
                _ => DisruptionCue
            };
        }

        private void SetFearOrbs(FearSpecial move)
        {
            bool combined = move == FearSpecial.Ambush;
            fearOrbs[0].color = DamageCue;
            fearOrbs[1].color = TimerCue;
            foreach (var orb in fearOrbs)
                orb.gameObject.SetActive(combined);
            if (combined)
                fearAuraTint = new Color32(163, 62, 176, 255);
        }

        public void SetHeroConditions(bool burning, bool poisoned, bool pitchMarked, bool reducedMotion)
        {
            heroBurning = burning;
            heroPoisoned = poisoned;
            heroPitchMarked = pitchMarked;
            steadyStatusArt = reducedMotion;
        }

        internal void SetConfusion(bool active, bool reducedMotion = false)
        {
            steadyStatusArt = reducedMotion;
            if (heroConfused == active)
                return;
            heroConfused = active;
            confusionPhase = .37f;
            UpdateConfusionArt();
        }

        private void UpdateConfusionArt()
        {
            bool visible = heroConfused && hero.color.a > 0f;
            if (visible && !steadyStatusArt && menuIsOpen?.Invoke() != true)
                confusionPhase += Time.unscaledDeltaTime * 3.7f;
            var bounds = hero.rectTransform.rect.size;
            // Anchor to the helmet or head inside the transparent sprite frame.
            float headHeight = heroOccupation switch
            {
                HeroOccupation.BibleScholar => .83f,
                HeroOccupation.Archaeologist => .82f,
                _ => .80f
            };
            var anchor = new Vector2(.5f, headHeight);
            Vector2 orbit = new Vector2(bounds.x * .112f, bounds.y * .03f);
            float size = Mathf.Clamp(bounds.y * .065f, 13f, 23f);
            for (int i = 0; i < confusionSparks.Length; i++)
            {
                var spark = confusionSparks[i];
                if (spark.gameObject.activeSelf != visible)
                    spark.gameObject.SetActive(visible);
                if (!visible)
                    continue;
                var sample = ConfusionSwirl.Sample(i, steadyStatusArt ? .37f : confusionPhase);
                var rect = spark.rectTransform;
                rect.anchorMin = rect.anchorMax = anchor;
                rect.anchoredPosition = Vector2.up * (size * .84f) + Vector2.Scale(orbit, sample.Offset);
                rect.sizeDelta = Vector2.one * (size * sample.Scale);
                spark.color = sample.Tint;
            }
        }

        private void UpdateStatusArt()
        {
            if (cards == null || !cards.activeInHierarchy)
                return;
            UpdateConfusionArt();
            float time = steadyStatusArt ? 0f : Time.unscaledTime;
            var bounds = enemy.rectTransform.rect.size;
            for (int i = 0; i < fearOrbs.Length; i++)
            {
                var orb = fearOrbs[i];
                if (!orb.gameObject.activeSelf)
                    continue;
                float angle = (steadyStatusArt ? 0f : (time - fearCueTime) * 2.7f) + i * Mathf.PI;
                orb.rectTransform.anchoredPosition = new Vector2(Mathf.Cos(angle) * bounds.x * 0.28f,
                    Mathf.Sin(angle) * bounds.y * 0.16f);
                orb.rectTransform.sizeDelta = Vector2.one * Mathf.Clamp(bounds.y * 0.085f, 10f, 26f);
            }

            var heroBounds = hero.rectTransform.rect.size;
            for (int i = 0; i < heroConditions.Length; i++)
            {
                int type = i / 3;
                bool active = hero.color.a > 0f && (type == 0 ? heroBurning : type == 1 ? heroPoisoned : type == 2 ? heroPitchMarked : type == 3 ? heroShocked : heroChilled);
                var particle = heroConditions[i];
                if (particle.gameObject.activeSelf != active)
                    particle.gameObject.SetActive(active);
                if (!active)
                    continue;
                if (type >= 3)
                {
                    float phaseAngle = time*(type == 3 ? 12 : 2) + i*2.1f;
                    particle.rectTransform.anchoredPosition = Vector2.Scale(heroBounds,new Vector2(.20f*Mathf.Cos(phaseAngle),.22f*Mathf.Sin(phaseAngle)));
                    particle.rectTransform.localRotation = Quaternion.Euler(0,0,Mathf.Sin(phaseAngle*2)*38);
                    particle.rectTransform.sizeDelta = new Vector2(type == 3 ? 3 : 9,type == 3 ? 22 : 9);
                    particle.color = type == 3 ? new Color(.74f,.84f,1) : new Color(.55f,.93f,1,.8f);
                    continue;
                }
                float phase = Mathf.Repeat(time * (type == 0 ? 1.25f : 0.6f) + (i % 3) / 3f, 1f);
                float side = (i % 3 - 1) * 0.075f;
                float x = side + (type == 0 ? -0.18f : type == 1 ? 0.18f : 0.02f);
                float y = type == 0 ? -0.35f + 0.26f * phase : type == 1 ? -0.27f + 0.14f * phase : -0.04f - 0.26f * phase;
                particle.rectTransform.anchoredPosition = Vector2.Scale(heroBounds, new Vector2(x, y));
                particle.rectTransform.sizeDelta = type == 0 ? new Vector2(7f, 14f) : type == 1 ? Vector2.one * 19f : new Vector2(4f, 10f);
                Color tint = type == 0 ? new Color32(255, 114, 42, 255) : type == 1 ? new Color32(100, 185, 78, 255) :
                    new Color32(79, 54, 48, 255);
                tint.a = (type == 1 ? 0.52f : 0.88f) * (1f - 0.85f * phase);
                particle.color = tint;
            }
        }
    }
}
