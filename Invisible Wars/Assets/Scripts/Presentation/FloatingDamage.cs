using System.Collections;
using TMPro;
using UnityEngine;

namespace InvisibleWars
{
    public sealed partial class BoardPrototypeController
    {
        private RectTransform damageLayer;
        private readonly TMP_Text[] damageLabels = new TMP_Text[6];
        private readonly Coroutine[] damageAnimations = new Coroutine[6];
        private readonly int[] damageTargets = new int[6];

        private void CreateDamageCues(Transform screen)
        {
            damageLayer = AddPanel("Floating damage", screen, Vector2.zero, Vector2.one);
            var backing = damageLayer.GetComponent<UnityEngine.UI.Image>();
            backing.enabled = false;
            backing.raycastTarget = false;
            for (int i = 0; i < damageLabels.Length; i++)
            {
                var label = AddText("Damage", damageLayer, Vector2.one * .5f, Vector2.one * .5f);
                label.rectTransform.sizeDelta = new Vector2(162f, 55f);
                label.enableAutoSizing = false;
                label.fontSize = 21f;
                label.fontStyle = FontStyles.Bold;
                label.outlineWidth = .17f;
                label.gameObject.SetActive(false);
                damageLabels[i] = label;
            }
        }

        private void ShowDamageCue(int hp, int temporary = 0, bool enemy = false, bool onBoard = false, bool poison = false)
        {
            if (damageLayer == null || hp <= 0 && temporary <= 0)
                return;
            string loss = hp > 0 ? $"−{hp} HP" : "";
            if (poison && hp > 0)
                loss += "\n<size=65%><color=#DCA2FF>Includes 1 poison HP</color></size>";
            if (temporary > 0)
                loss += (hp > 0 ? "\n" : "") + $"<size=75%>−{temporary} temporary HP</size>";
            FloatCombatText(loss, onBoard ? 0 : enemy ? 1 : 2, new Color(1f,.42f,.36f));
        }

        private void FloatCombatText(string caption, int target, Color tint)
        {
            if (damageLayer == null) return;
            int slot = System.Array.FindIndex(damageAnimations, animation => animation == null);
            if (slot < 0)
                return;
            int lane = 0;
            for (int i = 0; i < damageAnimations.Length; i++)
                if (damageAnimations[i] != null && target == damageTargets[i])
                    lane++;
            damageTargets[slot] = target;
            damageAnimations[slot] = StartCoroutine(AnimateDamageCue(slot, target, lane, caption, tint));
        }

        private IEnumerator AnimateDamageCue(int slot, int target, int lane, string loss, Color tint)
        {
            var label = damageLabels[slot];
            label.text = loss;
            label.gameObject.SetActive(true);
            const float duration = .86f;
            for (float elapsed = 0f; elapsed < duration; elapsed += MenuIsOpen ? 0f : Time.unscaledDeltaTime)
            {
                Vector2 center;
                if (target == 0)
                {
                    var point = boardCamera.WorldToScreenPoint(hero.position);
                    RectTransformUtility.ScreenPointToLocalPointInRectangle(damageLayer, point, label.canvas.worldCamera, out center);
                }
                else
                {
                    center = damageLayer.InverseTransformPoint(battleStage.DamageCuePosition(target == 1));
                }
                float progress = elapsed / duration;
                float rise = reduceStoryMotion ? 0f : Mathf.SmoothStep(0f, 35f, progress);
                label.rectTransform.anchoredPosition = center + new Vector2(0f, rise + (target == 0 ? 61f : 81f) + lane * 34f);
                tint.a = Mathf.Clamp01((1f - progress) * 2.5f);
                label.color = tint;
                yield return null;
            }
            label.gameObject.SetActive(false);
            damageAnimations[slot] = null;
        }

        private void ClearDamageCues()
        {
            for (int i = 0; i < damageAnimations.Length; i++)
            {
                if (damageAnimations[i] == null)
                    continue;
                StopCoroutine(damageAnimations[i]);
                damageAnimations[i] = null;
                damageLabels[i].gameObject.SetActive(false);
            }
        }
    }
}
