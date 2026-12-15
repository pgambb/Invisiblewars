using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace InvisibleWars
{
    public sealed partial class BoardPrototypeController
    {
        private static readonly Color DiscoveryGold = new Color32(255, 223, 71, 255);
        private TMP_Text discoveryMark, skillMark, giftMark;
        private bool skillPulsePending, giftPulsePending;
        private int discoveryFrame = -1;
        private Coroutine discoveryAnimation;

        private TMP_Text MarkAdvancementButton(Button button)
        {
            var rect = (RectTransform)button.transform;
            var label = button.GetComponentInChildren<TMP_Text>(true);
            label.rectTransform.offsetMin += new Vector2(12,0);
            var mark = DockText("Pending choice",rect,.02f,.06f,.18f,.94f,21,DiscoveryGold);
            mark.alignment = TextAlignmentOptions.Center;
            mark.fontStyle = FontStyles.Bold;
            mark.text = "!";
            return mark;
        }

        private IEnumerator PulseChoice(TMP_Text mark)
        {
            for (float time = 0; time < 1.5f && mark.gameObject.activeInHierarchy; time += Time.unscaledDeltaTime)
            {
                float pulse = Mathf.Sin(Mathf.PI * time / .75f);
                mark.transform.localScale = Vector3.one * (reduceStoryMotion ? 1f : 1f + .24f * pulse * pulse);
                mark.color = Color.Lerp(DiscoveryGold,Color.white,.6f * pulse * pulse);
                yield return null;
            }
            mark.transform.localScale = Vector3.one;
            mark.color = DiscoveryGold;
        }

        private void HideChoiceCue()
        {
            if (discoveryAnimation == null) return;
            StopCoroutine(discoveryAnimation);
            discoveryAnimation = null;
            discoveryMark.gameObject.SetActive(false);
        }

        private void SignalDiscovery()
        {
            if (discoveryFrame == Time.frameCount || !layoutScreen) return;
            discoveryFrame = Time.frameCount;
            if (!discoveryMark)
            {
                discoveryMark = DockText("Discovery",layoutScreen,.5f,.5f,.5f,.5f,42,DiscoveryGold);
                discoveryMark.rectTransform.sizeDelta = new Vector2(58,64);
                discoveryMark.fontStyle = FontStyles.Bold;
                discoveryMark.alignment = TextAlignmentOptions.Center;
                discoveryMark.enableAutoSizing = false;
                discoveryMark.fontSize = 42;
                discoveryMark.text = "!";
                var material = discoveryMark.fontMaterial;
                material.EnableKeyword("GLOW_ON");
                material.SetColor(ShaderUtilities.ID_GlowColor, new Color(1f,.72f,.05f,.55f));
                material.SetFloat(ShaderUtilities.ID_GlowOuter,.28f);
                discoveryMark.UpdateMeshPadding();
            }
            discoveryMark.transform.SetAsLastSibling();
            if (discoveryAnimation != null) StopCoroutine(discoveryAnimation);
            prototypeAudio.PlayDiscovery();
            discoveryAnimation = StartCoroutine(ShowDiscovery());
        }

        private IEnumerator ShowDiscovery()
        {
            discoveryMark.gameObject.SetActive(true);
            for (float elapsed = 0; elapsed < 1.45f; elapsed += MenuIsOpen ? 0 : Time.unscaledDeltaTime)
            {
                Vector2 point = onBattleStage ? battleStage.DiscoveryPosition :
                    (Vector2)boardCamera.WorldToScreenPoint(boardActors.DiscoveryPosition);
                RectTransformUtility.ScreenPointToLocalPointInRectangle(layoutScreen, point, null, out var position);
                var bounds = layoutScreen.rect;
                position.x = Mathf.Clamp(position.x,bounds.xMin + 30,bounds.xMax - 30);
                position.y = Mathf.Clamp(position.y + 16f + (reduceStoryMotion ? 0f : 7f * elapsed),
                    bounds.yMin + 32,bounds.yMax - 32);
                discoveryMark.rectTransform.localPosition = position;
                discoveryMark.alpha = 1f - Mathf.InverseLerp(.9f,1.45f,elapsed);
                yield return null;
            }
            discoveryMark.gameObject.SetActive(false);
            discoveryAnimation = null;
        }
    }
}

