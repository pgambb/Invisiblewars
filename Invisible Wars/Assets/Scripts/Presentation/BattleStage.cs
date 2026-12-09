using System;
using System.Collections;
using UnityEngine;
using UnityEngine.UI;

namespace InvisibleWars
{
    public sealed class BattleStage : MonoBehaviour
    {
        internal static readonly Vector2 EnemyCardMin = new Vector2(0.72f, 0.53f);
        internal static readonly Vector2 EnemyCardMax = new Vector2(0.95f, 0.94f);
        internal static readonly Vector2 HeroCardMin = new Vector2(0.72f, 0.08f);
        internal static readonly Vector2 HeroCardMax = new Vector2(0.95f, 0.49f);

        private RawImage background;
        private GameObject backing;
        private GameObject cards;
        private Image heroCardArt;
        private Image enemyCardArt;
        private RawImage hero;
        private RawImage enemy;
        private RawImage heroAura;
        private RawImage departingSpirit;
        private Texture2D freedVillager;
        private Texture2D borrowedFace;
        private Material auraMaterial;
        private Image[] chargeSparks;
        private Color auraColor;
        private bool charging;
        private Image slash;
        private Image projectile;
        private Image[] lightning;
        private Image[] hazardPieces;
        private Texture2D[] heroSwing;
        private Texture2D[] heroHit;
        private Texture2D[] enemyHit;
        private Texture2D[] heroShield;
        private Texture2D[] enemySwing;
        private Texture2D[] heroFall;
        private Texture2D[] enemyFall;
        private Texture2D heroIdle;
        private Texture2D enemyIdle;
        private bool enemyIsRanged;
        private HeroOccupation heroOccupation;
        private BasicEnemy? opponent;
        private PrototypeAudio sound;

        public void Initialize(Transform screen, PrototypeAudio audio)
        {
            sound = audio;
            background = CreateImage("Battle Backdrop", screen, Vector2.zero, Vector2.one,
                AspectRatioFitter.AspectMode.None);
            background.transform.parent.SetAsFirstSibling();
            background.rectTransform.anchorMin = Vector2.zero;
            background.rectTransform.anchorMax = Vector2.one;
            background.rectTransform.offsetMin = background.rectTransform.offsetMax = Vector2.zero;
            background.color = new Color32(98, 117, 127, 255);

            backing = new GameObject("Battle Stage Backing", typeof(RectTransform), typeof(Image));
            var backingRect = (RectTransform)backing.transform;
            backingRect.SetParent(screen, false);
            backingRect.SetAsFirstSibling();
            backingRect.anchorMin = Vector2.zero;
            backingRect.anchorMax = Vector2.one;
            backingRect.offsetMin = backingRect.offsetMax = Vector2.zero;
            var matte = backing.GetComponent<Image>();
            matte.color = new Color32(17, 23, 34, 255);
            matte.raycastTarget = false;
            cards = new GameObject("Fighter Cards", typeof(RectTransform));
            var cardsRect = (RectTransform)cards.transform;
            cardsRect.SetParent(screen, false);
            cardsRect.anchorMin = Vector2.zero;
            cardsRect.anchorMax = Vector2.one;
            cardsRect.offsetMin = cardsRect.offsetMax = Vector2.zero;
            cardsRect.SetSiblingIndex(2);
            var heroCard = CreateCard("Hero card artwork", cardsRect, HeroCardMin, HeroCardMax, new Color32(26, 50, 53, 255));
            var enemyCard = CreateCard("Enemy card artwork", cardsRect, EnemyCardMin, EnemyCardMax, new Color32(54, 38, 48, 255));
            heroCardArt = heroCard.GetComponent<Image>();
            enemyCardArt = enemyCard.GetComponent<Image>();
            hero = CreateImage("Stage Hero", heroCard, new Vector2(0.12f, 0.20f), new Vector2(0.88f, 0.86f),
                AspectRatioFitter.AspectMode.FitInParent);
            enemy = CreateImage("Stage Enemy", enemyCard, new Vector2(0.12f, 0.20f), new Vector2(0.88f, 0.86f),
                AspectRatioFitter.AspectMode.FitInParent);
            // Blender's source sprites face screen-left. The hero stands on the left side.
            hero.uvRect = new Rect(1f, 0f, -1f, 1f);
            CreatePowerUpArt();
            departingSpirit = new GameObject("Departing Spirit", typeof(RectTransform), typeof(RawImage))
                .GetComponent<RawImage>();
            departingSpirit.transform.SetParent(enemyCard, false);
            departingSpirit.rectTransform.anchorMin = new Vector2(0.24f, 0.20f);
            departingSpirit.rectTransform.anchorMax = new Vector2(0.76f, 0.86f);
            departingSpirit.raycastTarget = false;
            departingSpirit.texture = PrototypeArt.ReadTexture("DepartingSpirit");

            var effect = new GameObject("Impact Slash", typeof(RectTransform), typeof(Image));
            effect.transform.SetParent(screen, false);
            slash = effect.GetComponent<Image>();
            slash.raycastTarget = false;
            slash.rectTransform.sizeDelta = new Vector2(138f, 11f);
            projectile = new GameObject("Bow Shot", typeof(RectTransform), typeof(Image)).GetComponent<Image>();
            projectile.transform.SetParent(screen, false);
            projectile.rectTransform.sizeDelta = new Vector2(34f, 4f);
            projectile.raycastTarget = false;
            projectile.color = new Color32(255, 224, 139, 255);
            slash.transform.SetSiblingIndex(3);
            projectile.transform.SetSiblingIndex(4);
            var bolt = new GameObject("Bible Lightning", typeof(RectTransform)).transform;
            bolt.SetParent(screen, false);
            bolt.SetSiblingIndex(5);
            lightning = new Image[7];
            for (int i = 0; i < lightning.Length; i++)
            {
                var segment = new GameObject("Lightning segment", typeof(RectTransform), typeof(Image)).GetComponent<Image>();
                segment.transform.SetParent(bolt, false);
                segment.raycastTarget = false;
                lightning[i] = segment;
            }
            var hazards = new GameObject("Noah Battle Hazards", typeof(RectTransform)).transform;
            hazards.SetParent(screen, false);
            hazards.SetSiblingIndex(6);
            hazardPieces = new Image[12];
            for (int i = 0; i < hazardPieces.Length; i++)
            {
                hazardPieces[i] = new GameObject("Hazard fragment", typeof(RectTransform), typeof(Image)).GetComponent<Image>();
                hazardPieces[i].transform.SetParent(hazards, false);
                hazardPieces[i].raycastTarget = false;
            }
            Hide();
        }

        public static string BackdropFor(BoardSpace space) => space switch
        {
            BoardSpace.Start or BoardSpace.Warrior or BoardSpace.Fork => "WildernessFields",
            BoardSpace.CreekBank or BoardSpace.CreekBridge => "WildernessFord",
            BoardSpace.LowerRoute or BoardSpace.DryCreek or BoardSpace.BramblePass or BoardSpace.Ravine or
                BoardSpace.Treasure or BoardSpace.HollowLog or BoardSpace.FoxTrail or BoardSpace.RavineEnd => "WildernessThorns",
            BoardSpace.PineGrove or BoardSpace.MossRock or BoardSpace.HighTrail or BoardSpace.Rejoin => "WildernessWoods",
            BoardSpace.RidgePath or BoardSpace.StandingStone or BoardSpace.Boss => "WildernessRidge",
            _ => "WildernessGlade"
        };

        public void Show(BoardSpace space, HeroOccupation occupation, BasicEnemy? enemyType,
            BoardChapter chapter = BoardChapter.Genesis)
        {
            heroOccupation = occupation;
            opponent = enemyType;
            bool warrior = occupation == HeroOccupation.FutureWarrior;
            string prefix = PrototypeArt.HeroPrefix(occupation);
            heroSwing = PrototypeArt.ReadFrames(warrior ? "Swing" : prefix + "Swing", warrior ? 6 : 4);
            heroHit = PrototypeArt.ReadFrames(warrior ? "WarriorHit" : prefix + "Hit", 3);
            heroShield = PrototypeArt.ReadFrames(warrior ? "Shield" : prefix + "Guard", warrior ? 6 : 3);
            heroFall = PrototypeArt.ReadFrames(warrior ? "WarriorFall" : prefix + "Fall", warrior ? 6 : 4);
            heroIdle = warrior ? heroShield[0] : PrototypeArt.ReadTexture(prefix + "Idle");
            if (enemyType is BasicEnemy regular)
            {
                string enemyPrefix = BoardActors.EnemyArtPrefix(regular);
                enemyIdle = PrototypeArt.ReadTexture(enemyPrefix);
                enemySwing = PrototypeArt.ReadFrames(enemyPrefix + "Attack", 6);
                enemyFall = PrototypeArt.ReadFrames(enemyPrefix + "Defeat", 5);
                enemyHit = PrototypeArt.ReadFrames(enemyPrefix + "Hit", 3);
                freedVillager = PrototypeArt.ReadTexture(enemyPrefix + "Freed");
            }
            else
            {
                string bossArt = chapter == BoardChapter.Abraham ? "FalseWitness" : chapter == BoardChapter.Noah ? "Cinder" : "Angel";
                enemySwing = PrototypeArt.ReadFrames(bossArt + "Swing", 6);
                enemyFall = PrototypeArt.ReadFrames(bossArt + "Fall", 6);
                enemyHit = PrototypeArt.ReadFrames(bossArt + "Hit", 3);
                freedVillager = null;
                enemyIdle = enemySwing[0];
            }
            enemyIsRanged = enemyType == BasicEnemy.Bowman;
            borrowedFace = chapter == BoardChapter.Abraham && !enemyType.HasValue
                ? PrototypeArt.ReadTexture("BoardAbrahamDisguiseIdle") : null;
            var backdrop = chapter == BoardChapter.Abraham
                ? Resources.Load<Texture2D>(enemyType.HasValue ? "Story/AbrahamWilderness" : "Story/AbrahamBasin")
                : chapter == BoardChapter.Noah
                ? Resources.Load<Texture2D>(space is BoardSpace.Rejoin or BoardSpace.SupportBeams or BoardSpace.RopeStacks
                    or BoardSpace.ToolShed or BoardSpace.RidgePath or BoardSpace.StandingStone or BoardSpace.Boss
                    ? "Story/NoahForecourt" : "Story/NoahValley")
                : PrototypeArt.ReadTexture(BackdropFor(enemyType.HasValue ? space : BoardSpace.Boss));
            SetTexture(background, backdrop);
            bool scenicCards = chapter != BoardChapter.Genesis;
            background.color = scenicCards ? new Color32(177, 174, 171, 255) : new Color32(98, 117, 130, 255);
            heroCardArt.color = new Color32(26, 50, 53, scenicCards ? (byte)188 : (byte)255);
            enemyCardArt.color = new Color32(54, 38, 48, scenicCards ? (byte)155 : (byte)255);
            enemy.rectTransform.localScale = Vector3.one * (scenicCards && !enemyType.HasValue ? 1.20f : 1f);
            SetTexture(hero, heroIdle);
            SetTexture(enemy, enemyIdle);
            hero.color = enemy.color = Color.white;
            backing.SetActive(true);
            cards.SetActive(true);
            background.gameObject.SetActive(true);
            hero.gameObject.SetActive(true);
            enemy.gameObject.SetActive(true);
        }

        public void Hide()
        {
            ClearPowerUp();
            background.gameObject.SetActive(false);
            backing.SetActive(false);
            cards.SetActive(false);
            hero.gameObject.SetActive(false);
            enemy.gameObject.SetActive(false);
            departingSpirit.gameObject.SetActive(false);
            slash.gameObject.SetActive(false);
            projectile.gameObject.SetActive(false);
            lightning[0].transform.parent.gameObject.SetActive(false);
            hazardPieces[0].transform.parent.gameObject.SetActive(false);
        }

        private void CreatePowerUpArt()
        {
            heroAura = new GameObject("Hero Aura", typeof(RectTransform), typeof(RawImage)).GetComponent<RawImage>();
            heroAura.transform.SetParent(hero.transform, false);
            heroAura.rectTransform.anchorMin = Vector2.zero;
            heroAura.rectTransform.anchorMax = Vector2.one;
            heroAura.rectTransform.offsetMin = heroAura.rectTransform.offsetMax = Vector2.zero;
            heroAura.uvRect = hero.uvRect;
            heroAura.raycastTarget = false;
            var shader = Resources.Load<Shader>("PrototypeArt/HeroAura");
            if (shader != null)
            {
                auraMaterial = new Material(shader);
                heroAura.material = auraMaterial;
            }

            chargeSparks = new Image[8];
            for (int i = 0; i < chargeSparks.Length; i++)
            {
                var spark = new GameObject("Faith Spark", typeof(RectTransform), typeof(Image)).GetComponent<Image>();
                spark.transform.SetParent(hero.transform, false);
                spark.rectTransform.localRotation = Quaternion.Euler(0f, 0f, 45f);
                spark.raycastTarget = false;
                chargeSparks[i] = spark;
            }
        }

        public IEnumerator PowerUp(bool defense)
        {
            auraColor = defense ? new Color(0.40f, 0.77f, 1f) : new Color(1f, 0.73f, 0.24f);
            charging = true;
            heroAura.texture = hero.texture;
            heroAura.gameObject.SetActive(auraMaterial != null);
            const float seconds = 0.36f;
            for (float elapsed = 0f; elapsed < seconds; elapsed += Time.unscaledDeltaTime)
            {
                float progress = elapsed / seconds;
                float pulse = Mathf.Sin(progress * Mathf.PI);
                heroAura.color = new Color(auraColor.r, auraColor.g, auraColor.b, 0.45f + 0.55f * pulse);
                hero.color = Color.Lerp(Color.white, auraColor, 0.38f * pulse);
                for (int i = 0; i < chargeSparks.Length; i++)
                {
                    var spark = chargeSparks[i];
                    float angle = i * 2f * Mathf.PI / chargeSparks.Length + progress * 0.65f;
                    float radius = Mathf.Lerp(0.16f, 0.42f, Mathf.SmoothStep(0f, 1f, progress));
                    Vector2 direction = new Vector2(Mathf.Cos(angle), Mathf.Sin(angle));
                    spark.rectTransform.anchoredPosition = Vector2.Scale(direction * radius, hero.rectTransform.rect.size);
                    spark.rectTransform.sizeDelta = Vector2.one * (3f + 4f * pulse);
                    spark.color = new Color(auraColor.r, auraColor.g, auraColor.b, pulse);
                    spark.gameObject.SetActive(true);
                }
                yield return null;
            }

            charging = false;
            hero.color = Color.white;
            foreach (var spark in chargeSparks)
                spark.gameObject.SetActive(false);
            heroAura.color = auraColor;
        }

        public void ClearPowerUp()
        {
            charging = false;
            heroAura.gameObject.SetActive(false);
            foreach (var spark in chargeSparks)
                spark.gameObject.SetActive(false);
        }

        private void LateUpdate()
        {
            if (heroAura == null || !heroAura.gameObject.activeSelf)
                return;
            if (heroAura.texture != hero.texture)
                heroAura.texture = hero.texture;
            if (!charging)
                heroAura.color = new Color(auraColor.r, auraColor.g, auraColor.b,
                    0.72f + 0.14f * Mathf.Sin(Time.unscaledTime * 5f));
        }

        private void OnDestroy()
        {
            if (auraMaterial != null)
                Destroy(auraMaterial);
        }

        public IEnumerator Strike(bool playerAttacks, bool blocked, bool defeated, Action onImpact,
            FearSpecial special = FearSpecial.None)
        {
            var attacker = playerAttacks ? hero : enemy;
            var defender = playerAttacks ? enemy : hero;
            var attacks = playerAttacks ? heroSwing : enemySwing;
            var hits = playerAttacks ? enemyHit : heroHit;
            var target = (RectTransform)defender.transform.parent;
            Vector2 targetRest = target.anchoredPosition;
            bool casting = playerAttacks && heroOccupation == HeroOccupation.Minister;
            bool ranged = !playerAttacks && enemyIsRanged;

            bool hasHazard = special is FearSpecial.CinderWave or FearSpecial.FirebrandCharge
                or FearSpecial.FallingDebris or FearSpecial.CinderHaste or FearSpecial.PitchMark;
            float impactTime = ranged ? 0.34f : !playerAttacks ? opponent switch
            {
                BasicEnemy.Hewer or BasicEnemy.ScaffoldWrecker => 0.29f,
                BasicEnemy.RopeCutter => 0.14f,
                _ => hasHazard ? 0.29f : 0.18f
            } : 0.18f;
            float swingSeconds = impactTime + 0.29f;
            float attackCueTime = casting ? impactTime : ranged ? 0.15f : 0.07f;
            bool attackHeard = false;
            bool impactShown = false;
            for (float elapsed = 0f; elapsed < swingSeconds; elapsed += Time.unscaledDeltaTime)
            {
                attacker.texture = !playerAttacks && special == FearSpecial.BorrowedFace && borrowedFace != null && elapsed < impactTime
                    ? borrowedFace : FrameAt(attacks, elapsed) ?? (playerAttacks ? heroIdle : enemyIdle);
                if (!attackHeard && elapsed >= attackCueTime)
                {
                    sound.PlayAttack(playerAttacks, heroOccupation, opponent);
                    attackHeard = true;
                }
                if (blocked && !playerAttacks && elapsed >= impactTime - 0.08f)
                    hero.texture = FrameAt(heroShield, elapsed - impactTime + 0.14f);
                if (ranged && elapsed >= 0.15f && elapsed < impactTime)
                {
                    projectile.gameObject.SetActive(true);
                    projectile.rectTransform.position = Vector3.Lerp(attacker.rectTransform.position, defender.rectTransform.position,
                        Mathf.InverseLerp(0.15f, impactTime, elapsed));
                    Vector3 path = defender.rectTransform.position - attacker.rectTransform.position;
                    projectile.rectTransform.localRotation = Quaternion.Euler(0f, 0f, Mathf.Atan2(path.y, path.x) * Mathf.Rad2Deg);
                }
                if (hasHazard)
                    AnimateHazard(special, attacker.rectTransform, defender.rectTransform, elapsed, impactTime);
                if (elapsed >= impactTime)
                {
                    if (!blocked && hits != null)
                        defender.texture = FrameAt(hits, elapsed - impactTime) ?? defender.texture;
                    if (!impactShown)
                    {
                        projectile.gameObject.SetActive(false);
                        if (casting)
                            ShowLightning(attacker.rectTransform, defender.rectTransform);
                        if (!casting || blocked)
                            ShowImpact(defender, blocked, playerAttacks);
                        onImpact();
                        impactShown = true;
                    }

                    float progress = Mathf.Clamp01((elapsed - impactTime) / 0.24f);
                    float recoil = (1f - progress) * (blocked ? 5f : 12f);
                    target.anchoredPosition = targetRest + Vector2.up * (playerAttacks ? recoil : -recoil);
                    defender.color = Color.Lerp(blocked ? new Color(0.55f, 0.90f, 1f)
                        : new Color(1f, 0.52f, 0.46f), Color.white, progress);
                    slash.rectTransform.localScale = new Vector3(Mathf.Lerp(0.22f, 1.18f, progress), 1f, 1f);
                    Color color = slash.color;
                    color.a = 1f - progress;
                    slash.color = color;
                    if (casting)
                    {
                        foreach (var segment in lightning)
                            segment.color = new Color(0.66f, 0.89f, 1f, 1f - progress);
                    }
                }

                yield return null;
            }

            if (!impactShown)
            {
                if (!attackHeard)
                    sound.PlayAttack(playerAttacks, heroOccupation, opponent);
                if (casting)
                    ShowLightning(attacker.rectTransform, defender.rectTransform);
                if (!casting || blocked)
                    ShowImpact(defender, blocked, playerAttacks);
                onImpact();
                yield return null;
            }

            sound.StopAttack();
            slash.gameObject.SetActive(false);
            projectile.gameObject.SetActive(false);
            lightning[0].transform.parent.gameObject.SetActive(false);
            hazardPieces[0].transform.parent.gameObject.SetActive(false);
            hero.texture = heroIdle;
            enemy.texture = enemyIdle;
            target.anchoredPosition = targetRest;
            defender.color = Color.white;
            if (defeated)
            {
                sound.PlayOutcome(playerAttacks);
                if (playerAttacks && freedVillager != null)
                    yield return FreeVillager();
                else
                    yield return FallAndFade(defender, playerAttacks ? enemyFall : heroFall);
            }
        }

        private void AnimateHazard(FearSpecial special, RectTransform attacker, RectTransform defender,
            float elapsed, float impactTime)
        {
            bool debris = special == FearSpecial.FallingDebris;
            bool smoke = special == FearSpecial.CinderHaste;
            bool pitch = special == FearSpecial.PitchMark;
            bool wave = special == FearSpecial.CinderWave;
            var root = (RectTransform)hazardPieces[0].transform.parent;
            root.gameObject.SetActive(true);
            Vector3 end = root.InverseTransformPoint(defender.position);
            Vector3 start = debris ? end + Vector3.up * 195f : root.InverseTransformPoint(attacker.position);
            float travel = Mathf.InverseLerp(0.11f, impactTime, elapsed);
            float scatter = Mathf.InverseLerp(impactTime, impactTime + 0.24f, elapsed);
            float charge = Mathf.InverseLerp(0f, 0.11f, elapsed);
            for (int i = 0; i < hazardPieces.Length; i++)
            {
                var piece = hazardPieces[i];
                float angle = i * 2.39996f;
                var offset = new Vector3(Mathf.Cos(angle), Mathf.Sin(angle), 0f);
                float spread = Mathf.Lerp(15f, wave ? 68f : 42f, scatter);
                piece.rectTransform.localPosition = Vector3.Lerp(start, end, travel) + offset * spread;
                piece.rectTransform.localRotation = Quaternion.Euler(0f, 0f, i * 31f + 110f * travel);
                piece.rectTransform.sizeDelta = new Vector2(debris ? 23f : 15f, debris ? 6f : 10f) * (wave ? 1.35f : 1f);
                Color tint = debris ? new Color(0.53f, 0.33f, 0.16f) : smoke ? new Color(0.39f, 0.32f, 0.35f)
                    : pitch ? new Color(0.19f, 0.09f, 0.09f) : Color.Lerp(new Color(0.94f, 0.25f, 0.08f),
                        new Color(1f, 0.79f, 0.30f), (i % 3) / 2f);
                tint.a = charge * (1f - scatter);
                piece.color = tint;
            }
        }

        private IEnumerator FreeVillager()
        {
            var shadow = departingSpirit.rectTransform;
            shadow.anchoredPosition = Vector2.zero;
            shadow.localScale = Vector3.one * 0.55f;
            departingSpirit.gameObject.SetActive(true);
            const float duration = 1.16f;
            for (float elapsed = 0f; elapsed < duration; elapsed += Time.unscaledDeltaTime)
            {
                float progress = elapsed / duration;
                float lift = Mathf.SmoothStep(0f, 1f, progress);
                shadow.anchoredPosition = new Vector2(-20f * lift, 105f * lift);
                shadow.localScale = Vector3.one * Mathf.Lerp(0.55f, 1.45f, lift);
                departingSpirit.color = new Color(1f, 1f, 1f,
                    Mathf.SmoothStep(0f, 1f, progress / 0.17f) * (1f - Mathf.SmoothStep(0f, 1f, (progress - 0.5f) / 0.5f)));
                enemy.texture = progress < 0.58f ? FrameAt(enemyFall, elapsed * 0.64f) : freedVillager;
                float flash = Mathf.Max(0f, 1f - Mathf.Abs(progress - 0.58f) * 9f);
                enemy.color = Color.Lerp(Color.white, new Color(0.65f, 0.84f, 1f), flash);
                yield return null;
            }
            departingSpirit.gameObject.SetActive(false);
            enemy.texture = freedVillager;
            enemy.color = Color.white;
        }

        private void ShowLightning(RectTransform caster, RectTransform defender)
        {
            Vector3 from = caster.TransformPoint(caster.rect.width * 0.20f, -caster.rect.height * 0.09f, 0f);
            Vector3 to = defender.position;
            var root = (RectTransform)lightning[0].transform.parent;
            from = root.InverseTransformPoint(from);
            to = root.InverseTransformPoint(to);
            var axis = (to - from).normalized;
            Vector3 across = new Vector3(-axis.y, axis.x, 0f);
            root.gameObject.SetActive(true);
            Vector3 start = from;
            for (int i = 0; i < lightning.Length; i++)
            {
                var end = Vector3.Lerp(from, to, (i + 1f) / lightning.Length);
                if (i < lightning.Length - 1)
                    end += across * (i % 2 == 0 ? 18f : -15f);
                Vector3 direction = end - start;
                var segment = lightning[i];
                segment.rectTransform.localPosition = (start + end) / 2f;
                segment.rectTransform.sizeDelta = new Vector2(direction.magnitude + 2f, 5f);
                segment.rectTransform.localRotation = Quaternion.Euler(0f, 0f, Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg);
                segment.color = new Color(0.66f, 0.89f, 1f, 1f);
                start = end;
            }
        }

        private static IEnumerator FallAndFade(RawImage fighter, Texture2D[] frames)
        {
            foreach (var frame in frames)
            {
                if (frame != null)
                    fighter.texture = frame;
                yield return new WaitForSecondsRealtime(1f / 12f);
            }

            const float fadeSeconds = 0.42f;
            for (float elapsed = 0f; elapsed < fadeSeconds; elapsed += Time.unscaledDeltaTime)
            {
                Color color = fighter.color;
                color.a = 1f - Mathf.SmoothStep(0f, 1f, elapsed / fadeSeconds);
                fighter.color = color;
                yield return null;
            }

            fighter.gameObject.SetActive(false);
        }

        private void ShowImpact(RawImage defender, bool blocked, bool playerAttacks)
        {
            slash.rectTransform.position = defender.rectTransform.position;
            slash.rectTransform.localRotation = Quaternion.Euler(0f, 0f, playerAttacks ? 30f : -30f);
            slash.color = blocked ? new Color32(111, 229, 224, 255) : new Color32(255, 224, 139, 255);
            slash.gameObject.SetActive(true);
            if (blocked)
                sound.PlayBlock();
        }

        private static RectTransform CreateCard(string name, Transform parent, Vector2 min, Vector2 max, Color color)
        {
            var image = new GameObject(name, typeof(RectTransform), typeof(Image)).GetComponent<Image>();
            image.transform.SetParent(parent, false);
            image.rectTransform.anchorMin = min;
            image.rectTransform.anchorMax = max;
            image.rectTransform.offsetMin = image.rectTransform.offsetMax = Vector2.zero;
            image.color = color;
            image.raycastTarget = false;
            return image.rectTransform;
        }

        private static Texture2D FrameAt(Texture2D[] frames, float seconds) =>
            frames[Mathf.Clamp(Mathf.FloorToInt(seconds * 12f), 0, frames.Length - 1)];

        private static RawImage CreateImage(string name, Transform canvas, Vector2 min, Vector2 max,
            AspectRatioFitter.AspectMode mode)
        {
            var frame = new GameObject(name + " Frame", typeof(RectTransform));
            var bounds = (RectTransform)frame.transform;
            bounds.SetParent(canvas, false);
            bounds.anchorMin = min;
            bounds.anchorMax = max;
            bounds.offsetMin = bounds.offsetMax = Vector2.zero;

            var content = new GameObject(name, typeof(RectTransform), typeof(RawImage), typeof(AspectRatioFitter));
            content.transform.SetParent(bounds, false);
            content.GetComponent<AspectRatioFitter>().aspectMode = mode;
            var image = content.GetComponent<RawImage>();
            image.raycastTarget = false;
            return image;
        }

        private static void SetTexture(RawImage image, Texture2D texture)
        {
            image.texture = texture;
            if (texture != null)
                image.GetComponent<AspectRatioFitter>().aspectRatio = (float)texture.width / texture.height;
        }
    }
}
