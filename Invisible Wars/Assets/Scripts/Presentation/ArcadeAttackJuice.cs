using System.Collections;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

namespace InvisibleWars
{
    public sealed class ArcadeAttackJuice : MonoBehaviour
    {
        public const float HitStopSeconds = 0.07f;
        private const int PixelCount = 18;

        [Header("SpriteRenderer / Animator setup")]
        [SerializeField] private Animator animator;
        [SerializeField] private string attackTrigger = "Attack";
        [SerializeField] private Transform attacker;
        [SerializeField] private SpriteRenderer defender;
        [SerializeField] private Camera battleCamera;
        [SerializeField, Min(1)] private int windupMilliseconds = 215;
        [SerializeField, Min(1)] private int recoveryMilliseconds = 145;
        [SerializeField, Min(0)] private float lungeDistance = 0.55f;
        [SerializeField] private bool useAnimatorImpactEvent;
        [SerializeField] private UnityEvent onImpact;

        private static int freezeOwners;
        private static float scaleBeforeFreeze;
        private bool holdingFreeze;
        private float animatorSpeedBeforeFreeze;
        private Coroutine standaloneAttack;
        private bool eventImpact;
        private Transform source;
        private Transform destination;
        private Transform shakeRig;
        private Vector3 sourceRest;
        private Vector3 shakeRest;
        private Vector3 direction;
        private RawImage uiDefender;
        private SpriteRenderer worldDefender;
        private RectTransform uiPixelsRoot;
        private Image[] uiPixels;
        private SpriteRenderer[] worldPixels;
        private Material whiteFlash;
        private Material normalMaterial;
        private Sprite pixelSprite;
        private Vector3 impactPosition;
        private Color burstColor;
        private float burstStart = -1f;
        private float pixelScale;
        private float shakeAmount;

        public void PlayAttack()
        {
            if (standaloneAttack != null || !isActiveAndEnabled || attacker == null || defender == null)
                return;
            Begin(attacker, defender.transform, battleCamera == null ? null : battleCamera.transform, worldTarget: defender);
            eventImpact = false;
            if (animator != null && !string.IsNullOrEmpty(attackTrigger))
                animator.SetTrigger(attackTrigger);
            standaloneAttack = StartCoroutine(PlayStandalone());
        }

        // Place this event on the impact frame when Use Animator Impact Event is enabled.
        public void OnAttackImpact() => eventImpact = true;

        private IEnumerator PlayStandalone()
        {
            float windup = windupMilliseconds / 1000f;
            float recovery = recoveryMilliseconds / 1000f;
            float elapsed = 0f;
            while (useAnimatorImpactEvent ? !eventImpact && elapsed < windup + 0.35f : elapsed < windup)
            {
                Pose(Mathf.Min(elapsed, windup), windup, recovery, lungeDistance);
                yield return null;
                elapsed += Time.unscaledDeltaTime;
            }
            Pose(windup, windup, recovery, lungeDistance);
            onImpact?.Invoke();
            yield return Impact(new Color32(255, 228, 166, 255), 0.031f, 0.10f);
            for (float time = 0f; time < recovery; time += Time.unscaledDeltaTime)
            {
                Pose(windup + time, windup, recovery, lungeDistance);
                yield return null;
            }
            FinishMotion();
            while (burstStart >= 0f)
                yield return null;
            standaloneAttack = null;
        }

        internal void SetCanvas(Transform parent)
        {
            uiPixelsRoot = new GameObject("Impact Pixel Burst", typeof(RectTransform)).GetComponent<RectTransform>();
            uiPixelsRoot.SetParent(parent, false);
            uiPixelsRoot.anchorMin = Vector2.zero;
            uiPixelsRoot.anchorMax = Vector2.one;
            uiPixelsRoot.offsetMin = uiPixelsRoot.offsetMax = Vector2.zero;
            uiPixels = new Image[PixelCount];
            for (int i = 0; i < PixelCount; i++)
            {
                var pixel = new GameObject("Slash pixel", typeof(RectTransform), typeof(Image)).GetComponent<Image>();
                pixel.transform.SetParent(uiPixelsRoot, false);
                pixel.raycastTarget = false;
                uiPixels[i] = pixel;
            }
            uiPixelsRoot.gameObject.SetActive(false);
        }

        internal void Begin(Transform movingFighter, Transform target, Transform shakeTarget,
            RawImage uiTarget = null, SpriteRenderer worldTarget = null)
        {
            CancelPresentation();
            source = movingFighter;
            destination = target;
            shakeRig = shakeTarget;
            sourceRest = source.localPosition;
            shakeRest = shakeRig == null ? Vector3.zero : shakeRig.localPosition;
            Vector3 path = target.position - source.position;
            path.z = 0f;
            direction = path.sqrMagnitude > 0.0001f ? path.normalized : Vector3.right;
            uiDefender = uiTarget;
            worldDefender = worldTarget;
        }

        internal void Pose(float elapsed, float impact, float recovery, float distance, float pullback = 0.32f)
        {
            if (source == null || distance == 0f)
                return;
            Vector3 localDirection = source.parent == null ? direction : source.parent.InverseTransformDirection(direction);
            float launch = Mathf.Max(0f, impact - 0.055f);
            float amount = elapsed < launch
                ? -pullback * Mathf.SmoothStep(0f, 1f, Mathf.InverseLerp(0f, launch, elapsed))
                : elapsed < impact
                    ? Mathf.Lerp(-pullback, 1f, Mathf.SmoothStep(0f, 1f, Mathf.InverseLerp(launch, impact, elapsed)))
                    : 1f - Mathf.SmoothStep(0f, 1f, Mathf.Clamp01((elapsed - impact - 0.012f) / Mathf.Max(0.01f, recovery - 0.012f)));
            source.localPosition = sourceRest + localDirection * (distance * amount);
        }

        internal IEnumerator Impact(Color tint, float pixels, float shake, bool flash = true)
        {
            if (!isActiveAndEnabled || destination == null)
                yield break;
            impactPosition = destination.position;
            burstColor = tint;
            pixelScale = pixels;
            shakeAmount = shake;
            burstStart = Time.unscaledTime;
            if (uiPixelsRoot != null)
                uiPixelsRoot.gameObject.SetActive(true);
            if (worldDefender != null)
                EnsureWorldPixels();
            if (flash)
                FlashWhite();
            RenderBurst();
            AcquireFreeze();
            try
            {
                yield return new WaitForSecondsRealtime(HitStopSeconds);
            }
            finally
            {
                ReleaseFreeze();
                RestoreMaterial();
            }
        }

        private void AcquireFreeze()
        {
            if (holdingFreeze)
                return;
            if (freezeOwners++ == 0)
            {
                scaleBeforeFreeze = Time.timeScale;
                Time.timeScale = 0f;
            }
            holdingFreeze = true;
            if (animator != null)
            {
                animatorSpeedBeforeFreeze = animator.speed;
                animator.speed = 0f;
            }
        }

        private void ReleaseFreeze()
        {
            if (!holdingFreeze)
                return;
            holdingFreeze = false;
            if (animator != null)
                animator.speed = animatorSpeedBeforeFreeze;
            if (--freezeOwners == 0)
                Time.timeScale = scaleBeforeFreeze;
        }

        private void FlashWhite()
        {
            if (whiteFlash == null)
            {
                var shader = Resources.Load<Shader>("PrototypeArt/AttackWhiteFlash");
                if (shader == null)
                    return;
                whiteFlash = new Material(shader);
            }
            if (uiDefender != null)
            {
                normalMaterial = uiDefender.material;
                uiDefender.material = whiteFlash;
            }
            else if (worldDefender != null)
            {
                normalMaterial = worldDefender.sharedMaterial;
                worldDefender.sharedMaterial = whiteFlash;
            }
        }

        private void RestoreMaterial()
        {
            if (whiteFlash == null)
                return;
            if (uiDefender != null && uiDefender.material == whiteFlash)
                uiDefender.material = normalMaterial;
            if (worldDefender != null && worldDefender.sharedMaterial == whiteFlash)
                worldDefender.sharedMaterial = normalMaterial;
        }

        private void EnsureWorldPixels()
        {
            if (worldPixels == null)
            {
                var white = Texture2D.whiteTexture;
                pixelSprite = Sprite.Create(white, new Rect(0, 0, white.width, white.height),
                    new Vector2(0.5f, 0.5f), white.width);
                worldPixels = new SpriteRenderer[PixelCount];
                for (int i = 0; i < PixelCount; i++)
                {
                    var pixel = new GameObject("Slash pixel", typeof(SpriteRenderer)).GetComponent<SpriteRenderer>();
                    pixel.transform.SetParent(transform, false);
                    pixel.sprite = pixelSprite;
                    worldPixels[i] = pixel;
                }
            }
            foreach (var pixel in worldPixels)
            {
                pixel.sortingLayerID = worldDefender.sortingLayerID;
                pixel.sortingOrder = worldDefender.sortingOrder + 3;
                pixel.gameObject.SetActive(true);
            }
        }

        private void LateUpdate()
        {
            if (burstStart >= 0f)
                RenderBurst();
        }

        private void RenderBurst()
        {
            float time = Time.unscaledTime - burstStart;
            float progress = Mathf.InverseLerp(HitStopSeconds, HitStopSeconds + 0.16f, time);
            if (progress >= 1f)
            {
                HideBurst();
                return;
            }
            Vector3 across = new Vector3(-direction.y, direction.x, 0f);
            float scatter = Mathf.Sqrt(progress);
            for (int i = 0; i < PixelCount; i++)
            {
                float fan = (i % 9 - 4) / 4f;
                float reach = (i % 5 + 3) * scatter;
                Vector3 offset = (direction * (reach + fan * 2f) + across * fan * (2f + reach)) * pixelScale;
                Color color = Color.Lerp(burstColor, Color.white, (i % 4) * 0.22f);
                color.a = 1f - progress;
                float size = pixelScale * (i % 3 + 1) * (1f - progress * 0.7f);
                if (uiPixels != null)
                {
                    var pixel = uiPixels[i];
                    pixel.rectTransform.position = impactPosition + uiPixelsRoot.TransformVector(offset);
                    pixel.rectTransform.sizeDelta = new Vector2(size * (i % 2 + 1), size);
                    pixel.color = color;
                }
                else if (worldPixels != null)
                {
                    var pixel = worldPixels[i];
                    pixel.transform.position = impactPosition + offset;
                    pixel.transform.localScale = new Vector3(size * (i % 2 + 1), size, 1f);
                    pixel.color = color;
                }
            }
            if (shakeRig != null)
            {
                Vector3 shake = (direction * Mathf.Cos(progress * 24f) + across * 0.25f * Mathf.Sin(progress * 21f)) *
                    shakeAmount * (1f - progress);
                shakeRig.localPosition = shakeRest + shake;
            }
        }

        private void HideBurst()
        {
            burstStart = -1f;
            if (uiPixelsRoot != null)
                uiPixelsRoot.gameObject.SetActive(false);
            if (worldPixels != null)
                foreach (var pixel in worldPixels)
                    pixel.gameObject.SetActive(false);
            if (shakeRig != null)
                shakeRig.localPosition = shakeRest;
        }

        internal void FinishMotion()
        {
            if (source != null)
                source.localPosition = sourceRest;
            source = null;
        }

        internal void CancelPresentation()
        {
            ReleaseFreeze();
            RestoreMaterial();
            FinishMotion();
            HideBurst();
        }

        private void OnDisable()
        {
            StopAllCoroutines();
            standaloneAttack = null;
            CancelPresentation();
        }

        private void OnDestroy()
        {
            Destroy(whiteFlash);
            Destroy(pixelSprite);
        }
    }
}
