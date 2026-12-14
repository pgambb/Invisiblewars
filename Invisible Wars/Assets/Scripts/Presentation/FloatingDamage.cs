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

        private void ShowDamageCue(int hp, int temporary = 0, bool enemy = false, bool onBoard = false)
        {
            if (damageLayer == null || hp <= 0 && temporary <= 0)
                return;
            int slot = System.Array.FindIndex(damageAnimations, animation => animation == null);
            if (slot < 0)
                return;
            int target = onBoard ? 0 : enemy ? 1 : 2;
            int lane = 0;
            for (int i = 0; i < damageAnimations.Length; i++)
                if (damageAnimations[i] != null && target == damageTargets[i])
                    lane++;
            damageTargets[slot] = target;
            string loss = hp > 0 ? $"−{hp} HP" : "";
            if (temporary > 0)
                loss += (hp > 0 ? "\n" : "") + $"<size=75%>−{temporary} temporary HP</size>";
            damageAnimations[slot] = StartCoroutine(AnimateDamageCue(slot, target, lane, loss));
        }

        private IEnumerator AnimateDamageCue(int slot, int target, int lane, string loss)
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
                label.rectTransform.anchoredPosition = center + new Vector2(lane * 32f, rise + (target == 0 ? 61f : 81f) + lane * 13f);
                label.color = new Color(1f, .31f, .29f, Mathf.Clamp01((1f - progress) * 2.5f));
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
