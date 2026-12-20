using System;
using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace InvisibleWars
{
    public sealed partial class BoardPrototypeController
    {
        private static readonly Color HealingLight = new Color32(129, 255, 141, 255);
        private static readonly Color FaithLight = new Color32(104, 203, 255, 255);
        private RectTransform itemRollOverlay, itemDiceRow, recoveryLayer;
        private TMP_Text itemRollHeading, itemRollResult, recoveredHp, recoveredFaith;
        private RawImage[] recoveryStreams;
        private Texture2D recoveryGlow;
        private Texture2D tetrahedronFace, cubeFace;
        private Coroutine recoveryAnimation;
        private bool ItemRollInProgress => itemRollOverlay != null && itemRollOverlay.gameObject.activeSelf;

        private void CreateItemPresentation(Transform screen)
        {
            itemRollOverlay = AddPanel("Item dice overlay", screen, Vector2.zero, Vector2.one);
            itemRollOverlay.GetComponent<Image>().color = new Color32(13, 10, 8, 165);
            var tray = AddPanel("Item roll tray", itemRollOverlay, new Vector2(.12f, .33f), new Vector2(.88f, .67f));
            RpgUi.Frame(tray, RpgUi.Gold);
            itemRollHeading = AddText("Item name", tray, new Vector2(.04f, .74f), new Vector2(.96f, .96f));
            itemRollHeading.fontSizeMax = 25f;
            itemRollHeading.color = RpgUi.Gold;
            itemRollResult = AddText("Dice results", tray, new Vector2(.04f, .06f), new Vector2(.96f, .23f));
            itemDiceRow = AddPanel("Item dice", tray, new Vector2(.09f, .27f), new Vector2(.91f, .72f));
            itemDiceRow.GetComponent<Image>().enabled = false;
            itemRollOverlay.gameObject.SetActive(false);

            recoveryLayer = AddPanel("Item recovery art", screen, Vector2.zero, Vector2.one);
            recoveryLayer.GetComponent<Image>().enabled = false;
            recoveryStreams = new RawImage[8];
            for (int i = 0; i < recoveryStreams.Length; i++)
            {
                var stream = new GameObject("Rising recovery light", typeof(RectTransform), typeof(RawImage)).GetComponent<RawImage>();
                stream.transform.SetParent(recoveryLayer, false);
                stream.rectTransform.anchorMin = stream.rectTransform.anchorMax = Vector2.one * .5f;
                stream.raycastTarget = false;
                recoveryStreams[i] = stream;
            }
            recoveredHp = CreateRecoveryLabel("HP restored");
            recoveredFaith = CreateRecoveryLabel("Faith restored");
            recoveryLayer.gameObject.SetActive(false);
        }

        private TMP_Text CreateRecoveryLabel(string name)
        {
            var label = AddText(name, recoveryLayer, Vector2.one * .5f, Vector2.one * .5f);
            label.rectTransform.sizeDelta = new Vector2(165, 38);
            label.fontSizeMax = 25f;
            label.fontStyle = FontStyles.Bold;
            label.outlineWidth = .22f;
            label.outlineColor = new Color32(21, 24, 25, 255);
            return label;
        }

        private void RollItemDice(Treasure item, int sides, int count, Action<int> apply) =>
            StartCoroutine(ShowItemDice(TreasureInventory.Name(item), sides, count, apply, item));

        private IEnumerator ShowItemDice(string title, int sides, int count, Action<int> apply, Treasure? item = null)
        {
            if (count == 0)
            {
                apply(0);
                yield break;
            }

            StopItemRecovery();
            var dice = new (RectTransform Face, TMP_Text Value, int Result)[count];
            float width = Mathf.Min(.135f, .88f / count);
            int total = 0;
            for (int i = 0; i < count; i++)
            {
                float x = .5f + (i - (count - 1) * .5f) * width;
                var face = AddPanel($"d{sides} die {i + 1}", itemDiceRow, new Vector2(x - width * .43f, .09f),
                    new Vector2(x + width * .43f, .91f));
                face.GetComponent<Image>().enabled = false;
                var art = new GameObject("Die artwork", typeof(RectTransform), typeof(RawImage), typeof(AspectRatioFitter))
                    .GetComponent<RawImage>();
                art.transform.SetParent(face, false);
                art.GetComponent<AspectRatioFitter>().aspectMode = AspectRatioFitter.AspectMode.FitInParent;
                art.texture = sides == 4 ? (tetrahedronFace ??= CreateDieFace(true)) : (cubeFace ??= CreateDieFace(false));
                art.raycastTarget = false;
                var value = AddText("Face value", face, new Vector2(.05f, .15f), new Vector2(.95f, sides == 4 ? .74f : .96f));
                value.fontSizeMax = 34f;
                value.fontStyle = FontStyles.Bold;
                var kind = AddText("Die type", face, new Vector2(.05f, -.19f), new Vector2(.95f, .10f));
                kind.text = $"d{sides}";
                kind.fontSizeMax = 13f;
                kind.color = RpgUi.Gold;
                int result = UnityEngine.Random.Range(1, sides + 1);
                dice[i] = (face, value, result);
                total += result;
            }

            itemRollHeading.text = title;
            itemRollResult.text = $"Rolling {count}d{sides}…";
            itemRollOverlay.gameObject.SetActive(true);
            EventSystem.current?.SetSelectedGameObject(null);
            prototypeAudio.PlayDiceRoll();
            const float duration = .7f;
            bool bounced = false;
            for (float elapsed = 0f; elapsed < duration; elapsed += MenuIsOpen ? 0f : Time.unscaledDeltaTime)
            {
                float progress = elapsed / duration;
                if (!bounced && progress >= .48f)
                {
                    prototypeAudio.PlayDiceBounce(1);
                    bounced = true;
                }
                for (int i = 0; i < count; i++)
                {
                    var die = dice[i];
                    die.Value.text = (1 + (Mathf.FloorToInt(elapsed * 24) + i) % sides).ToString();
                    if (!reduceStoryMotion)
                    {
                        float tumble = Mathf.Sin(progress * 14f + i) * (1f - progress);
                        die.Face.localRotation = Quaternion.Euler(tumble * 31f, tumble * 24f, tumble * 28f);
                        die.Face.localScale = Vector3.one * (1f + Mathf.Abs(Mathf.Sin(progress * 9f + i)) * (1f - progress) * .16f);
                        die.Face.anchoredPosition = Vector2.up * (Mathf.Abs(Mathf.Sin(progress * Mathf.PI * 2f)) * (1f - progress) * 24f);
                    }
                }
                yield return null;
            }
            var values = new string[count];
            for (int i = 0; i < count; i++)
            {
                var die = dice[i];
                die.Face.localRotation = Quaternion.identity;
                die.Face.localScale = Vector3.one;
                die.Face.anchoredPosition = Vector2.zero;
                values[i] = die.Value.text = die.Result.ToString();
            }
            itemRollResult.text = count == 1 ? $"Rolled {total}" : $"{string.Join(" + ", values)} = {total}";
            if (item is Treasure.HearthCake or Treasure.ElijahWater)
                itemRollResult.text += $"  |  {TreasureInventory.ProvisionPercent(total)}% of max {(item == Treasure.HearthCake ? "HP" : "Faith")}";
            prototypeAudio.PlayDiceSettle();
            for (float elapsed = 0f; elapsed < .8f; elapsed += MenuIsOpen ? 0f : Time.unscaledDeltaTime)
                yield return null;

            foreach (var die in dice)
                Destroy(die.Face.gameObject);
            itemRollOverlay.gameObject.SetActive(false);
            apply(total);
        }

        private static Texture2D CreateDieFace(bool tetrahedron)
        {
            const int size = 96;
            var texture = new Texture2D(size, size, TextureFormat.RGBA32, false)
                { name = tetrahedron ? "Tetrahedral item die" : "Cubic item die", wrapMode = TextureWrapMode.Clamp };
            var pixels = new Color32[size * size];
            var rim = new Color32(211, 178, 111, 255);
            var face = new Color32(121, 86, 52, 255);
            var light = new Color32(174, 132, 74, 255);
            var shade = new Color32(69, 47, 35, 255);
            for (int y = 0; y < size; y++)
            for (int x = 0; x < size; x++)
            {
                float outline = tetrahedron
                    ? Mathf.Min(y - 13f, Mathf.Min((x - 5f) * 1.88f - (y - 13f), (90f - x) * 1.88f - (y - 13f)))
                    : Mathf.Min(Mathf.Min(x - 8f, 88f - x), Mathf.Min(y - 8f, 88f - y));
                if (outline < 0f)
                    continue;
                bool brightEdge = tetrahedron ? x < 48f && (x - 5f) * 1.88f - (y - 13f) < 13f
                    : y > 77 || x < 18;
                bool darkEdge = tetrahedron ? x > 48f && (90f - x) * 1.88f - (y - 13f) < 18f
                    : y < 18 || x > 77;
                pixels[y * size + x] = outline < 2f ? rim : brightEdge ? light : darkEdge ? shade : face;
            }
            texture.SetPixels32(pixels);
            texture.Apply(false, true);
            return texture;
        }

        private RawImage hedgeShell;
        private Texture2D hedgeGlow, hedgeGlass;
        private float hedgeElapsed, trapHedgeTime;
        private TriviaBattle visibleHedgeBattle;

        private void UpdateHedgeVisual()
        {
            bool armed = battle?.HedgeReady == true && !battle.IsFinished;
            bool trap = trapHedgeTime > 0f;
            if (!armed && !trap)
            {
                if (hedgeShell != null) hedgeShell.enabled = false;
                visibleHedgeBattle = null;
                return;
            }

            if (hedgeShell == null)
            {
                hedgeShell = new GameObject("Hedge of Protection", typeof(RectTransform), typeof(RawImage)).GetComponent<RawImage>();
                hedgeShell.transform.SetParent(recoveryLayer.parent, false);
                hedgeShell.transform.SetSiblingIndex(recoveryLayer.GetSiblingIndex());
                hedgeShell.raycastTarget = false;
                hedgeGlass = CreateHedgeShell(false);
                hedgeGlow = CreateHedgeShell(true);
            }
            if (armed && visibleHedgeBattle != battle) hedgeElapsed = 0f;
            visibleHedgeBattle = armed ? battle : null;
            float delta = MenuIsOpen ? 0f : Time.unscaledDeltaTime;
            hedgeElapsed += delta;
            trapHedgeTime = Mathf.Max(0f, trapHedgeTime - delta);
            bool staged = armed && onBattleStage;
            Vector2 point = staged ? battleStage.HeroScreenPosition : (Vector2)boardCamera.WorldToScreenPoint(hero.position);
            var parent = (RectTransform)hedgeShell.transform.parent;
            var canvas = parent.GetComponentInParent<Canvas>();
            RectTransformUtility.ScreenPointToLocalPointInRectangle(parent, point, canvas.worldCamera, out var center);
            float height = staged ? 2f * Vector2.Distance(point, battleStage.DiscoveryPosition) / canvas.scaleFactor
                : Mathf.Abs(boardCamera.WorldToScreenPoint(hero.position + Vector3.up).y - point.y) / canvas.scaleFactor;
            float phase = reduceStoryMotion ? 1.2f : hedgeElapsed;
            float close = Mathf.SmoothStep(.12f, 1f, phase / .48f);
            float shine = Mathf.Clamp01(1f - Mathf.Abs(phase - .58f) / .17f);
            float aura = Mathf.SmoothStep(0f, 1f, (phase - .72f) / .38f);
            hedgeShell.texture = aura > .95f ? hedgeGlow : hedgeGlass;
            hedgeShell.enabled = true;
            hedgeShell.rectTransform.anchoredPosition = center;
            hedgeShell.rectTransform.sizeDelta = new Vector2(height * .82f * close, height);
            hedgeShell.color = Color.Lerp(new Color(.36f,.78f,1f, Mathf.Lerp(.82f,.29f,aura)), Color.white, shine * .85f);
        }

        private static Texture2D CreateHedgeShell(bool glow)
        {
            const int size = 128;
            var image = new Texture2D(size, size, TextureFormat.RGBA32, false) { name = "Hedge shield glow", wrapMode = TextureWrapMode.Clamp };
            var pixels = new Color32[size * size];
            for (int y = 0; y < size; y++)
            for (int x = 0; x < size; x++)
            {
                float radius = new Vector2(2f*x/(size-1)-1f, 2f*y/(size-1)-1f).magnitude;
                float rim = Mathf.Exp(-Mathf.Pow((radius-.86f)/.065f,2f));
                float glass = .23f * Mathf.Clamp01((.91f-radius)*12f);
                pixels[y*size+x] = new Color(1f,1f,1f,glow ? Mathf.Exp(-Mathf.Pow((radius-.70f)/.21f,2f)) : Mathf.Clamp01(rim+glass));
            }
            image.SetPixels32(pixels);
            image.Apply(false,true);
            return image;
        }

        private void PlayItemRecovery(int hp, int faith, bool inBattle = false)
        {
            if (hp <= 0 && faith <= 0)
                return;
            StopItemRecovery();
            recoveryAnimation = StartCoroutine(ShowItemRecovery(hp, faith, inBattle));
        }

        private void StopItemRecovery()
        {
            if (recoveryAnimation == null)
                return;
            StopCoroutine(recoveryAnimation);
            recoveryLayer.gameObject.SetActive(false);
            recoveryAnimation = null;
        }

        private IEnumerator ShowItemRecovery(int hp, int faith, bool inBattle)
        {
            if (recoveryGlow == null)
            {
                recoveryGlow = new Texture2D(32, 64, TextureFormat.RGBA32, false) { name = "Recovery light gradient" };
                var pixels = new Color32[32 * 64];
                for (int y = 0; y < 64; y++)
                for (int x = 0; x < 32; x++)
                {
                    float across = Mathf.Pow(1f - Mathf.Abs(2f * x / 31f - 1f), 2f);
                    float along = Mathf.Sin(Mathf.PI * y / 63f);
                    pixels[y * 32 + x] = new Color32(255, 255, 255, (byte)(255f * across * along));
                }
                recoveryGlow.SetPixels32(pixels);
                recoveryGlow.Apply(false, true);
            }
            recoveryLayer.gameObject.SetActive(true);
            recoveredHp.gameObject.SetActive(hp > 0);
            recoveredFaith.gameObject.SetActive(faith > 0);
            recoveredHp.text = $"+{hp} HP";
            recoveredFaith.text = $"+{faith} Faith";
            bool both = hp > 0 && faith > 0;
            const float duration = 1.65f;
            for (float elapsed = 0f; elapsed < duration; elapsed += MenuIsOpen ? 0f : Time.unscaledDeltaTime)
            {
                Vector2 screenPoint = inBattle ? battleStage.HeroScreenPosition : (Vector2)boardCamera.WorldToScreenPoint(hero.position);
                var canvasCamera = recoveryLayer.GetComponentInParent<Canvas>().worldCamera;
                RectTransformUtility.ScreenPointToLocalPointInRectangle(recoveryLayer, screenPoint, canvasCamera, out Vector2 center);
                float scale = inBattle ? 1.45f : 1f;
                float progress = elapsed / duration;
                float alpha = Mathf.Min(1f, progress * 10f) * Mathf.Clamp01((1f - progress) * 4f);
                float lift = reduceStoryMotion ? 0f : progress * 52f;
                float halfWidth = recoveryLayer.rect.width * .5f;
                float halfHeight = recoveryLayer.rect.height * .5f;
                Vector2 position = center + Vector2.up * ((inBattle ? 86f : 62f) + lift);
                position.x = Mathf.Clamp(position.x, -halfWidth + 90, halfWidth - 90);
                position.y = Mathf.Clamp(position.y, -halfHeight + 65, halfHeight - 42);
                recoveredHp.rectTransform.anchoredPosition = position + Vector2.up * (both ? 22f : 0f);
                recoveredFaith.rectTransform.anchoredPosition = position;
                recoveredHp.color = WithAlpha(HealingLight, alpha);
                recoveredFaith.color = WithAlpha(FaithLight, alpha);

                for (int i = 0; i < recoveryStreams.Length; i++)
                {
                    var stream = recoveryStreams[i];
                    stream.texture = recoveryGlow;
                    float phase = i * .9f + (reduceStoryMotion ? 0f : progress * 7f);
                    stream.rectTransform.anchoredPosition = center + scale * new Vector2(Mathf.Sin(phase) * 31f,
                        (inBattle ? 0f : 17f) + Mathf.Cos(phase) * 10f + lift * .5f);
                    stream.rectTransform.sizeDelta = new Vector2(20f + i * 2f, 82f + i * 8f) * scale;
                    stream.rectTransform.localRotation = Quaternion.Euler(0, 0, Mathf.Sin(phase) * 17f);
                    stream.color = WithAlpha(hp > 0 && (!both || i % 2 == 0) ? HealingLight : FaithLight, alpha * .55f);
                }
                yield return null;
            }
            recoveryLayer.gameObject.SetActive(false);
            recoveryAnimation = null;
        }

        private static Color WithAlpha(Color color, float alpha) => new Color(color.r, color.g, color.b, alpha);
    }
}
