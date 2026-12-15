using System;
using System.Collections;
using UnityEngine;
using UnityEngine.UI;

namespace InvisibleWars
{
    public sealed partial class BattleStage : MonoBehaviour
    {
        internal static readonly Vector2 EnemyCardMin = new Vector2(.625f,.34f);
        internal static readonly Vector2 EnemyCardMax = new Vector2(.94f,.86f);
        internal static readonly Vector2 HeroCardMin = new Vector2(.06f,.34f);
        internal static readonly Vector2 HeroCardMax = new Vector2(.375f,.86f);

        private RawImage background;
        private ArcadeAttackJuice attackJuice;
        private BoardChapter activeChapter;
        private Texture2D[] borrowedFaceSwing;
        private static readonly AttackFrameTiming DisguiseTiming = new(134, 0, 50, 84, 38, 76);
        private GameObject backing;
        private GameObject cards;
        private Image heroCardArt;
        private Image enemyCardArt;
        private RawImage hero, ally;
        private Texture2D[] allyStrikes, allyBlocks, teamHeroKick;
        private CampaignAttackContact kickContact;
        private Texture2D callSignal;
        public Vector2 HeroScreenPosition => RectTransformUtility.WorldToScreenPoint(
            hero.canvas.worldCamera, hero.rectTransform.TransformPoint(hero.rectTransform.rect.center));
        internal Vector2 DiscoveryPosition => RectTransformUtility.WorldToScreenPoint(hero.canvas.worldCamera,
            hero.rectTransform.TransformPoint(new Vector2(hero.rectTransform.rect.center.x, hero.rectTransform.rect.yMax)));
        internal Vector3 DamageCuePosition(bool forEnemy)
        {
            var portrait = forEnemy ? enemy.rectTransform : hero.rectTransform;
            return portrait.TransformPoint(portrait.rect.center);
        }
        private RawImage enemy;
        private RawImage mosesLedge;
        private RawImage heroAura;
        private RawImage enemyAura, mantleAura;

        internal void SetEmberMantle(bool hot)
        {
            if (mantleAura == null) return;
            mantleAura.gameObject.SetActive(hot && auraMaterial != null);
            if (hot) mantleAura.texture = enemy.texture;
        }
        private float fearCueTime;
        private RawImage departingSpirit;
        private Texture2D freedVillager;
        private Texture2D borrowedFace;
        private Material auraMaterial;
        private Image[] chargeSparks;
        private Color auraColor;
        private bool charging;
        private Image slash;
        private Image projectile;
        private RectTransform holyLight;
        private RawImage fingertipGlow, beamHalo, beamCore;
        private CampaignAttackContact[] fingerPositions;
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
        private CampaignAttackContact attackContact, weaponTip, shieldFace;
        private static readonly AttackFrameTiming EquipmentSwing = new(430,0,65,80,100,95,90,72,105,85,100,85);
        private AttackFrameTiming? equippedStrike;
        private static readonly AttackFrameTiming HewerChop = new(405, 0, 65, 85, 120, 75, 60, 65, 85, 85, 90, 55);
        private static readonly AttackFrameTiming MalletBlow = new(550, 0, 75, 105, 130, 170, 70, 80, 105, 110, 95, 85);
        private static readonly AttackFrameTiming KnifeSlash = new(235, 0, 40, 45, 60, 45, 45, 42, 49, 55, 60, 60);
        private Texture2D[] captorGuard;
        private float guardStarted=-1f;
        private HeroOccupation heroOccupation;
        private BasicEnemy? opponent;
        private PrototypeAudio sound;
        private Func<bool> menuIsOpen;
        private RectTransform heroFrame;
        private RectTransform enemyFrame;
        private float idleElapsed;
        private bool striking;

        public void Initialize(Transform screen, PrototypeAudio audio, Func<bool> menuIsOpen = null)
        {
            sound = audio;
            this.menuIsOpen = menuIsOpen;
            background = CreateImage("Battle Backdrop", screen, Vector2.zero, Vector2.one,
                AspectRatioFitter.AspectMode.EnvelopeParent);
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
            hero = CreateImage("Stage Hero", heroCard, new Vector2(-0.14f, 0.20f), new Vector2(1.14f, 0.99f),
                AspectRatioFitter.AspectMode.FitInParent);
            enemy = CreateImage("Stage Enemy", enemyCard, new Vector2(-0.14f, 0.20f), new Vector2(1.14f, 0.99f),
                AspectRatioFitter.AspectMode.FitInParent);
            ally = CreateImage("Man of Valour", cardsRect, new Vector2(.06f,.43f), new Vector2(.30f,.87f),
                AspectRatioFitter.AspectMode.FitInParent);
            ally.uvRect = new Rect(1f,0f,-1f,1f);
            ally.gameObject.SetActive(false);
            heroFrame = (RectTransform)hero.transform.parent;
            enemyFrame = (RectTransform)enemy.transform.parent;
            // Blender's source sprites face screen-left. The hero stands on the left side.
            hero.uvRect = new Rect(1f, 0f, -1f, 1f);
            tossedItem = new GameObject("Improvised weapon",typeof(RectTransform),typeof(RawImage)).GetComponent<RawImage>();
            tossedItem.transform.SetParent(cardsRect,false);
            tossedItem.raycastTarget = false;
            tossedItem.rectTransform.sizeDelta = new Vector2(36,36);
            tossedItem.gameObject.SetActive(false);
            CreatePowerUpArt();
            CreateStatusArt();
            CreateTechniqueArt(cardsRect);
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
            holyLight = new GameObject("Minister holy light", typeof(RectTransform)).GetComponent<RectTransform>();
            holyLight.SetParent(cardsRect,false);
            var glow = PrototypeArt.ReadTexture("MinisterRadiance");
            var ray = PrototypeArt.ReadTexture("MinisterRay");
            beamHalo = CreateLightLayer("Golden beam",ray);
            beamCore = CreateLightLayer("Beam core",ray);
            fingertipGlow = CreateLightLayer("Light at fingertip",glow);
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
            attackJuice = gameObject.AddComponent<ArcadeAttackJuice>();
            attackJuice.SetCanvas(screen);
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

        private Texture2D[] throwFrames;
        private CampaignAttackContact[] throwingHand;
        private RawImage tossedItem;

        internal void EquipCombatGear(string clip)
        {
            if (heroOccupation == HeroOccupation.Archaeologist)
            {
                throwFrames = PrototypeArt.ReadFrames(clip + "Throw",10);
                throwingHand = new CampaignAttackContact[throwFrames.Length];
                for (int i = 0; i < throwingHand.Length; i++)
                    throwingHand[i] = CampaignAttackContact.Find(clip + "Throw" + i);
            }
            if (heroOccupation == HeroOccupation.ProdigalSon)
            {
                teamHeroKick = PrototypeArt.ReadFrames(clip + "Kick",8);
                kickContact = CampaignAttackContact.Find(clip + "Kick");
                callSignal = PrototypeArt.ReadTexture(clip + "Signal_00");
            }
            int attackFrames = heroOccupation == HeroOccupation.Minister ? 14 : 10;
            if (heroOccupation == HeroOccupation.Minister)
            {
                fingerPositions = new CampaignAttackContact[attackFrames];
                for (int i=0;i<attackFrames;i++) fingerPositions[i] = CampaignAttackContact.Find(clip+"Finger"+i);
            }
            heroSwing = PrototypeArt.ReadFrames(clip + "Attack", attackFrames);
            heroHit = PrototypeArt.ReadFrames(clip + "Hit", 3);
            heroShield = PrototypeArt.ReadFrames(clip + "Guard", 7);
            heroFall = PrototypeArt.ReadFrames(clip + "Fall", 6);
            weaponTip = CampaignAttackContact.Find(clip + "Attack");
            shieldFace = CampaignAttackContact.Find(clip + "Guard");
            heroIdle = heroShield[0];
            if (!striking) hero.texture = heroIdle;
        }

        public void Show(BoardSpace space, HeroOccupation occupation, BasicEnemy? enemyType,
            BoardChapter chapter = BoardChapter.Genesis, bool angelTrial = false, bool chariot = false, int enemyLevel = 1, int weaponRank = 0, string equipmentClip = null, bool groveSpirit = false)
        {
            heroOccupation = occupation;
            opponent = enemyType;
            equippedStrike = chapter == BoardChapter.Noah ? enemyType switch
            {
                BasicEnemy.Hewer => HewerChop,
                BasicEnemy.ScaffoldWrecker => MalletBlow,
                BasicEnemy.RopeCutter => KnifeSlash,
                _ => (AttackFrameTiming?)null
            } : null;
            if (chapter is BoardChapter.Jacob or BoardChapter.Joseph && enemyType == BasicEnemy.PossessedScout)
                equippedStrike = KnifeSlash;
            string attackClip;
            captorGuard=null;
            guardStarted=-1f;
            ally.gameObject.SetActive(false);
            if (occupation == HeroOccupation.ProdigalSon && allyStrikes == null)
            {
                allyStrikes = PrototypeArt.ReadFrames("AidStrike",14);
                allyBlocks = PrototypeArt.ReadFrames("AidShield",6);
            }
            string prefix = PrototypeArt.HeroPrefix(occupation);
            if (EquipmentLoadout.Supports(occupation))
                EquipCombatGear(equipmentClip ?? default(EquipmentLoadout).Clip(weaponRank, 0, occupation));
            else
            {
                heroSwing = PrototypeArt.ReadFrames(prefix + "Swing", 4);
                heroHit = PrototypeArt.ReadFrames(prefix + "Hit", 3);
                heroShield = PrototypeArt.ReadFrames(prefix + "Guard", 3);
                heroFall = PrototypeArt.ReadFrames(prefix + "Fall", 4);
                heroIdle = PrototypeArt.ReadTexture(prefix + "Idle");
                weaponTip = shieldFace = null;
            }
            if (chapter == BoardChapter.Moses)
            {
                string art = !enemyType.HasValue ? "Commander" : chariot ? "Chariot" : enemyType == BasicEnemy.Bowman ? "Archer" : "Guard";
                enemyIdle = Resources.Load<Texture2D>("Story/Moses" + art);
                attackClip = "Moses" + art + "Attack";
                enemySwing = PrototypeArt.ReadFrames(attackClip, 6);
                enemyHit = PrototypeArt.ReadFrames("Moses" + art + "Hit", 3);
                enemyFall = PrototypeArt.ReadFrames("Moses" + art + "Defeat", 5);
                freedVillager = null;
            }
            else if (!groveSpirit && enemyType is BasicEnemy regular)
            {
                string enemyPrefix = chapter == BoardChapter.Wilderness ? BoardPrototypeController.WildRunnerArt(regular) : BoardActors.EnemyArtPrefix(regular);
                string freedPrefix = enemyPrefix;
                if (equippedStrike.HasValue)
                    enemyPrefix = regular switch
                    {
                        BasicEnemy.ScaffoldWrecker => enemyLevel >= 3 ? "WreckerBanded" : "WreckerTimber",
                        BasicEnemy.RopeCutter or BasicEnemy.PossessedScout => enemyLevel >= 3 ? "CutterHook" : "CutterKnife",
                        _ => enemyLevel >= 3 ? "HewerBearded" : "HewerWood"
                    };
                enemyIdle = PrototypeArt.ReadTexture(enemyPrefix);
                bool captors=enemyPrefix=="WildCaptors";
                if(captors) captorGuard=PrototypeArt.ReadFrames("WildCaptorsGuard",8);
                attackClip = enemyPrefix + "Attack";
                enemySwing = PrototypeArt.ReadFrames(attackClip, captors ? 12 : equippedStrike.HasValue ? 10 : 6);
                enemyFall = PrototypeArt.ReadFrames(enemyPrefix + "Defeat", 5);
                enemyHit = PrototypeArt.ReadFrames(enemyPrefix + "Hit", 3);
                freedVillager = captors ? null : PrototypeArt.ReadTexture(freedPrefix + "Freed");
            }
            else
            {
                string bossArt = groveSpirit ? "GroveSpirit" : angelTrial ? "Angel" : chapter is BoardChapter.Jacob or BoardChapter.Noah ? "Cinder"
                    : chapter is BoardChapter.Joseph or BoardChapter.Abraham ? "FalseWitness" : "Angel";
                attackClip = bossArt + "Swing";
                enemySwing = PrototypeArt.ReadFrames(attackClip, 6);
                enemyFall = PrototypeArt.ReadFrames(bossArt + "Fall", 6);
                enemyHit = PrototypeArt.ReadFrames(bossArt + "Hit", 3);
                freedVillager = null;
                enemyIdle = enemySwing[0];
            }
            activeChapter = chapter;
            attackContact = CampaignAttackContact.Find(attackClip);
            enemyIsRanged = attackContact?.style == "bow" || (attackContact == null && enemyType == BasicEnemy.Bowman);
            borrowedFace = !groveSpirit && chapter == BoardChapter.Abraham && !enemyType.HasValue
                ? PrototypeArt.ReadTexture("BoardAbrahamDisguiseIdle") : null;
            borrowedFaceSwing = borrowedFace == null ? null : PrototypeArt.ReadFrames("BoardAbrahamDisguiseSwing", 4);
            var backdrop = chapter == BoardChapter.Wilderness ? Resources.Load<Texture2D>("Story/WildernessPursuit") : chapter == BoardChapter.Moses ? Resources.Load<Texture2D>("Story/MosesExodus") : chapter == BoardChapter.Jacob
                ? Resources.Load<Texture2D>(enemyType.HasValue ? "Story/JacobNight" : "Story/JacobFord")
                : chapter == BoardChapter.Joseph
                ? Resources.Load<Texture2D>(enemyType.HasValue ? "Story/JosephCanaan" : "Story/JosephEncampment")
                : chapter == BoardChapter.Abraham
                ? Resources.Load<Texture2D>(enemyType.HasValue ? "Story/AbrahamWilderness" : "Story/AbrahamBasin")
                : chapter == BoardChapter.Noah
                ? Resources.Load<Texture2D>(space is BoardSpace.Rejoin or BoardSpace.SupportBeams or BoardSpace.RopeStacks
                    or BoardSpace.ToolShed or BoardSpace.RidgePath or BoardSpace.StandingStone or BoardSpace.Boss
                    ? "Story/NoahForecourt" : "Story/NoahValley")
                : PrototypeArt.ReadTexture(BackdropFor(enemyType.HasValue ? space : BoardSpace.Boss));
            if(captorGuard!=null && mosesLedge==null)
            {
                mosesLedge=CreateImage("Moses on a sheltered ledge",cards.transform,new Vector2(.77f,.53f),
                    new Vector2(.96f,.78f),AspectRatioFitter.AspectMode.FitInParent);
                mosesLedge.transform.parent.SetAsFirstSibling();
                SetTexture(mosesLedge,PrototypeArt.ReadTexture("WildMosesLedge"));
            }
            if(mosesLedge!=null)mosesLedge.gameObject.SetActive(captorGuard!=null);
            SetTexture(background, backdrop);
            bool scenicCards = chapter != BoardChapter.Genesis;
            background.color = Color.white;
            heroCardArt.color = new Color32(27, 21, 18, 0);
            enemyCardArt.color = new Color32(27, 21, 18, 0);
            enemy.rectTransform.localScale = Vector3.one * (scenicCards && !enemyType.HasValue ? 1.20f : 1f);
            SetTexture(hero, heroIdle);
            SetTexture(enemy, enemyIdle);
            SetEmberMantle(false);
            hero.color = enemy.color = Color.white;
            backing.SetActive(true);
            cards.SetActive(true);
            background.gameObject.SetActive(true);
            hero.gameObject.SetActive(true);
            enemy.gameObject.SetActive(true);
        }

        internal void ResetInterruptedPlayback()
        {
            holyLight.gameObject.SetActive(false);
            tossedItem.gameObject.SetActive(false);
            attackJuice.CancelPresentation();
            striking = false;
            ResetIdlePose();
            ClearPowerUp();
            ClearFear();
            ally.gameObject.SetActive(false);
            slash.gameObject.SetActive(false);
            projectile.gameObject.SetActive(false);
            techniqueEffects.gameObject.SetActive(false);
            hero.texture = heroIdle;
            enemy.texture = enemyIdle;
        }

        public void Hide()
        {
            ClearScanLock();
            SetFieldAltar(0,true);
            tossedItem.gameObject.SetActive(false);
            attackJuice.CancelPresentation();
            striking = false;
            ResetIdlePose();
            ClearPowerUp();
            ClearFear();
            SetConfusion(false, steadyStatusArt);
            techniqueEffects.gameObject.SetActive(false);
            background.gameObject.SetActive(false);
            backing.SetActive(false);
            cards.SetActive(false);
            hero.gameObject.SetActive(false);
            enemy.gameObject.SetActive(false);
            departingSpirit.gameObject.SetActive(false);
            slash.gameObject.SetActive(false);
            projectile.gameObject.SetActive(false);
            holyLight.gameObject.SetActive(false);
            hazardPieces[0].transform.parent.gameObject.SetActive(false);
        }

        private void CreatePowerUpArt()
        {
            var shader = Resources.Load<Shader>("PrototypeArt/HeroAura");
            if (shader != null)
                auraMaterial = new Material(shader);
            heroAura = CreateAura("Hero Aura", hero);
            mantleAura = CreateAura("Ember Mantle", enemy);
            mantleAura.color = new Color(1f, .46f, .10f, .82f);
            enemyAura = CreateAura("Enemy Fear Aura", enemy);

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

        private RawImage CreateAura(string name, RawImage fighter)
        {
            var aura = new GameObject(name, typeof(RectTransform), typeof(RawImage)).GetComponent<RawImage>();
            aura.transform.SetParent(fighter.transform, false);
            aura.rectTransform.anchorMin = Vector2.zero;
            aura.rectTransform.anchorMax = Vector2.one;
            aura.rectTransform.offsetMin = aura.rectTransform.offsetMax = Vector2.zero;
            aura.uvRect = fighter.uvRect;
            aura.raycastTarget = false;
            aura.material = auraMaterial;
            aura.gameObject.SetActive(false);
            return aura;
        }

        public void ReadyFear(FearSpecial move)
        {
            bool guard = FearSpecials.GuardAmount(move) > 0;
            guardStarted=move==FearSpecial.CoveringGuard ? Time.unscaledTime : -1f;
            fearAuraTint = FearColor(move);
            enemyAura.material = fearAuraTint == TimerCue && timeAuraMaterial != null ? timeAuraMaterial : auraMaterial;
            SetFearOrbs(move);
            fearCueTime = Time.unscaledTime;
            enemyAura.texture = enemy.texture;
            enemyAura.color = fearAuraTint;
            enemyAura.gameObject.SetActive(auraMaterial != null);
            if (guard)
                sound.PlayTechnique(CombatTechnique.ShieldOfFaith, casting: true);
            else
                sound.PlayFearCharge();
        }

        public void ClearFear()
        {
            if(guardStarted>=0 && captorGuard!=null){guardStarted=-1f;enemy.texture=enemyIdle;}
            enemyAura.gameObject.SetActive(false);
            foreach (var orb in fearOrbs)
                orb.gameObject.SetActive(false);
        }

        public IEnumerator PowerUp(bool defense, CombatTechnique technique = CombatTechnique.None)
        {
            auraColor = technique != CombatTechnique.None ? TechniqueColor(technique)
                : defense ? new Color(0.40f, 0.77f, 1f) : new Color(1f, 0.73f, 0.24f);
            sound.PlayTechnique(technique, casting: true);
            charging = true;
            ResetIdlePose();
            heroAura.texture = hero.texture;
            heroAura.gameObject.SetActive(auraMaterial != null);
            const float seconds = 0.36f;
            for (float elapsed = 0f; elapsed < seconds; elapsed += Time.unscaledDeltaTime)
            {
                float progress = elapsed / seconds;
                float pulse = Mathf.Sin(progress * Mathf.PI);
                heroAura.color = new Color(auraColor.r, auraColor.g, auraColor.b, 0.45f + 0.55f * pulse);
                hero.color = Color.Lerp(Color.white, auraColor, 0.38f * pulse);
                if (technique != CombatTechnique.None)
                    AnimateTechnique(technique, hero.rectTransform, progress, charging: true);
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
            techniqueEffects.gameObject.SetActive(false);
        }

        public void ClearPowerUp()
        {
            charging = false;
            heroAura.gameObject.SetActive(false);
            foreach (var spark in chargeSparks)
                spark.gameObject.SetActive(false);
        }

        private void ResetIdlePose()
        {
            idleElapsed = 0f;
            heroFrame.anchoredPosition = Vector2.zero;
            enemyFrame.anchoredPosition = Vector2.zero;
        }

        private void UpdateIdlePose()
        {
            if (cards == null || !cards.activeInHierarchy || striking || charging ||
                techniqueEffects.gameObject.activeSelf || Time.timeScale == 0f || menuIsOpen?.Invoke() == true)
                return;

            if(captorGuard!=null && guardStarted>=0)
                enemy.texture=captorGuard[Mathf.Min(7,(int)((Time.unscaledTime-guardStarted)*16))];
            idleElapsed += Time.unscaledDeltaTime;
            float weight = Mathf.Clamp01(idleElapsed / 0.16f);
            float beat = idleElapsed * 7.5f;
            if (hero.gameObject.activeSelf && hero.texture != null && hero.texture == heroIdle && hero.color.a > 0f)
                heroFrame.anchoredPosition = FighterSway(beat, weight);
            if (enemy.gameObject.activeSelf && enemy.texture != null && enemy.texture == enemyIdle && enemy.color.a > 0f)
                enemyFrame.anchoredPosition = FighterSway(beat + 2.1f, weight);
        }

        private static Vector2 FighterSway(float beat, float weight)
        {
            float step = Mathf.Sin(beat);
            return new Vector2(3.5f * step, 5f * step * step) * weight;
        }

        private void LateUpdate()
        {
            UpdateIdlePose();
            UpdateStatusArt();
            UpdateScanLock();
            if (mantleAura != null && mantleAura.gameObject.activeSelf) mantleAura.texture = enemy.texture;
            if (enemyAura != null && enemyAura.gameObject.activeSelf)
            {
                if (enemyAura.texture != enemy.texture)
                    enemyAura.texture = enemy.texture;
                float pulse = Mathf.Sin((Time.unscaledTime - fearCueTime) * 7f);
                enemyAura.color = new Color(fearAuraTint.r, fearAuraTint.g, fearAuraTint.b, 0.76f + 0.18f * pulse);
            }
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
            if (timeAuraMaterial != null)
                Destroy(timeAuraMaterial);
            if (statusPip != null)
                Destroy(statusPip);
            if (confusionStar != null)
                Destroy(confusionStar);
            if (scanLock != null)
                Destroy(scanLock.texture);
        }

        public void SignalForAid()
        {
            hero.texture = callSignal;
            sound.PlayTechnique(CombatTechnique.ShieldOfFaith, casting: true);
        }

        private IEnumerator StaffDash(bool reduced, Action onImpact, bool paired = false)
        {
            const int contact = 9;
            var frame = (RectTransform)ally.transform.parent;
            var sprite = ally.rectTransform;
            ally.color = Color.white;
            ally.gameObject.SetActive(true);
            frame.anchoredPosition = Vector2.zero;
            sprite.localScale = Vector3.one * (4.75f / 3.55f);
            Canvas.ForceUpdateCanvases();
            Vector2 homeMin = frame.anchorMin, homeMax = frame.anchorMax;
            // Align in card-layout coordinates so a canvas resize also moves the contact point.
            float enemyCenter = (EnemyCardMin.x + EnemyCardMax.x) * .5f;
            float ferruleOffset = .32f * (homeMax.x - homeMin.x) * sprite.localScale.x;
            float travel = enemyCenter - (homeMax.x + homeMin.x) * .5f - ferruleOffset;
            Vector3 heroHome = heroFrame.localPosition;
            Vector3 kickTravel = Vector3.zero;
            if (paired && !reduced)
            {
                Vector3 target = enemy.rectTransform.TransformPoint(Vector3.down * enemy.rectTransform.rect.height * .065f);
                kickTravel = heroFrame.parent.InverseTransformVector(target - kickContact.WorldPoint(hero.rectTransform,true));
                kickTravel.z = 0;
            }
            void DashPose(float progress)
            {
                Vector2 shift = Vector2.right * (travel * progress);
                frame.anchorMin = homeMin + shift;
                frame.anchorMax = homeMax + shift;
                if (!paired) return;
                heroFrame.localPosition = heroHome + kickTravel * progress;
                hero.texture = teamHeroKick[Mathf.Min(5,Mathf.FloorToInt(progress*6))];
            }
            slash.gameObject.SetActive(false);
            if (!reduced)
            {
                for (int i = 0; i < contact; i++)
                {
                    ally.texture = allyStrikes[i];
                    for (float elapsed = 0; elapsed < .06f; elapsed += Time.unscaledDeltaTime)
                    {
                        while (menuIsOpen?.Invoke() == true) yield return null;
                        DashPose(Mathf.SmoothStep(0, 1, (i + elapsed / .06f) / contact));
                        yield return null;
                    }
                }
            }
            DashPose(1);
            ally.texture = allyStrikes[contact];
            if (paired)
            {
                enemy.texture = enemyHit[0];
                sound.PlayAttack(true,HeroOccupation.ProdigalSon,null);
            }
            ShowImpact(enemy, false, true);
            sound.PlayAttack(true, HeroOccupation.BibleScholar, null);
            onImpact?.Invoke();
            for (float elapsed = 0; elapsed < .39f; elapsed += Time.unscaledDeltaTime)
            {
                while (menuIsOpen?.Invoke() == true) yield return null;
                float recovery = Mathf.InverseLerp(.11f, .39f, elapsed);
                if (!reduced)
                {
                    ally.texture = allyStrikes[contact + Mathf.Min(4, (int)(5 * recovery))];
                    DashPose(1 - .12f * recovery);
                    if (paired)
                    {
                        heroFrame.localPosition = heroHome + kickTravel * (1f-Mathf.SmoothStep(0,1,recovery));
                        hero.texture = teamHeroKick[recovery <= 0 ? 5 : recovery < .7f ? 6 : 7];
                    }
                }
                ally.color = new Color(1, 1, 1, 1 - Mathf.InverseLerp(.55f, 1, recovery));
                yield return null;
            }
            ally.gameObject.SetActive(false);
            ally.color = Color.white;
            sprite.localScale = Vector3.one;
            DashPose(0);
            if (paired)
            {
                heroFrame.localPosition = heroHome;
                hero.texture = heroIdle;
            }
        }

        private IEnumerator ShieldBash(bool reduced)
        {
            var frame = (RectTransform)ally.transform.parent;
            Vector2 homeMin = frame.anchorMin, homeMax = frame.anchorMax;
            float travel = EnemyCardMin.x + .06f - (homeMin.x + homeMax.x) * .5f;
            frame.anchoredPosition = Vector2.zero;
            ally.gameObject.SetActive(true);
            bool hit = false;
            for (float t = 0; !hit || t < 1f; t += Time.unscaledDeltaTime / (reduced ? .28f : .71f))
            {
                while (menuIsOpen?.Invoke() == true) yield return null;
                float rush = reduced ? 1f : Mathf.SmoothStep(0,1,Mathf.Clamp01(t/.48f));
                float leap = reduced ? 0f : Mathf.Clamp01((t-.56f)/.44f);
                Vector2 shift = new Vector2(travel * rush + leap * .22f, leap * (1.8f - leap) * .95f);
                frame.anchorMin = homeMin + shift;
                frame.anchorMax = homeMax + shift;
                ally.texture = allyBlocks[Mathf.Min(5, Mathf.FloorToInt(rush*3f + leap*2f))];
                if (!hit && rush >= 1f)
                {
                    hit = true;
                    ShowImpact(enemy, true, true);
                    enemy.texture = enemyHit[0];
                }
                yield return null;
            }
            ally.gameObject.SetActive(false);
            frame.anchorMin = homeMin;
            frame.anchorMax = homeMax;
        }


        private IEnumerator ShieldAid(bool reduced)
        {
            var frames = allyBlocks;
            var frame = (RectTransform)ally.transform.parent;
            var layout = (RectTransform)frame.parent;
            float offset = layout.rect.width;
            ally.gameObject.SetActive(true);
            for (float t = 0; t < 1; t += Time.unscaledDeltaTime / (reduced ? .35f : .55f))
            {
                while (menuIsOpen?.Invoke() == true) yield return null;
                int index = reduced ? 3 : Mathf.Min(frames.Length - 1, (int)(t * frames.Length));
                ally.texture = frames[index];
                float reach = reduced ? 1f : Mathf.Sin(t * Mathf.PI);
                frame.anchoredPosition = Vector2.right * offset * (.025f + .042f * reach);
                yield return null;
            }
            ally.gameObject.SetActive(false);
        }

        public IEnumerator Strike(bool playerAttacks, bool blocked, bool defeated, Action onImpact,
            FearSpecial special = FearSpecial.None, CombatTechnique technique = CombatTechnique.None, int multiplier = 1,
            bool allyResponds = false, bool reduced = false, int teamSize = 0, Treasure? improvisedItem = null)
        {
            bool fieldBlock = !playerAttacks && technique is (CombatTechnique.Fieldcraft or CombatTechnique.ImprovedFieldcraft);
            if (fieldBlock)
            {
                var impact = onImpact;
                onImpact = () => { ScatterFieldAltar(); impact(); };
            }
            striking = true;
            ResetIdlePose();
            guardStarted=-1f;
            if(captorGuard!=null && !playerAttacks)
            {
                float duration=reduced ? .28f : .86f;
                bool landed=false,firstContact=false;
                var pairCard=enemyCardArt.rectTransform;
                var homeMin=pairCard.anchorMin;
                var homeMax=pairCard.anchorMax;
                float heroCenter=(HeroCardMin.x+HeroCardMax.x)*.5f;
                float pairCenter=(homeMin.x+homeMax.x)*.5f;
                Vector2 reach=Vector2.right*(heroCenter+.050f-pairCenter);
                ClearFear();
                if(allyResponds)yield return ShieldAid(reduced);
                for(float t=0;t<duration;t+=Time.unscaledDeltaTime)
                {
                    while(menuIsOpen?.Invoke()==true)yield return null;
                    float phase=t/duration;
                    enemy.texture=enemySwing[Mathf.Min(11,Mathf.FloorToInt(phase*12))];
                    float approach=phase<.27f ? Mathf.SmoothStep(0,1,phase/.27f)
                        : phase<.69f ? 1 : Mathf.SmoothStep(1,0,(phase-.69f)/.31f);
                    Vector2 offset=reduced?Vector2.zero:reach*approach;
                    pairCard.anchorMin=homeMin+offset;pairCard.anchorMax=homeMax+offset;
                    if(!firstContact && phase>=.28f)
                    {
                        firstContact=true;sound.PlayAttack(false,heroOccupation,opponent);
                        if(special==FearSpecial.PincerStrike)ShowImpact(hero,blocked,false);
                    }
                    if (blocked)
                        hero.texture = shieldFace != null ? KnightGuardPose(t, duration*.28f, duration*.66f)
                            : FrameAt(heroShield,t);
                    if(!landed && phase>=.64f)
                    {
                        landed=true;sound.PlayAttack(false,heroOccupation,opponent);
                        ShowImpact(hero,blocked,false);onImpact();
                        if(!blocked)hero.texture=heroHit[0];
                    }
                    yield return null;
                }
                if(!landed)onImpact();
                pairCard.anchorMin=homeMin;pairCard.anchorMax=homeMax;
                enemyFrame.anchoredPosition=Vector2.zero;
                slash.gameObject.SetActive(false);enemy.texture=enemyIdle;hero.texture=heroIdle;
                if(defeated){sound.PlayOutcome(false);yield return FallAndFade(hero,heroFall);}
                striking=false;yield break;
            }
            if (playerAttacks && teamSize == 3)
            {
                yield return ShieldBash(reduced);
                yield return StaffDash(reduced,null);
                enemy.texture = enemyHit[0];
                // The normal punch below delivers the combined damage on its contact frame.
            }
            else if (playerAttacks && teamSize == 2)
            {
                yield return StaffDash(reduced, onImpact, paired: true);
                slash.gameObject.SetActive(false);
                enemy.texture = enemyIdle;
                if (defeated)
                {
                    sound.PlayOutcome(true);
                    if (freedVillager != null) yield return FreeVillager();
                    else yield return FallAndFade(enemy, enemyFall);
                }
                striking = false;
                yield break;
            }
            var attacker = playerAttacks ? hero : enemy;
            var defender = playerAttacks ? enemy : hero;
            bool throwing = playerAttacks && heroOccupation == HeroOccupation.Archaeologist && improvisedItem.HasValue;
            var attacks = throwing ? throwFrames : playerAttacks ? heroSwing : enemySwing;
            if (throwing)
            {
                tossedItem.texture = PrototypeArt.ReadTexture("Improvised" + ImprovisedProp(improvisedItem.Value));
                tossedItem.transform.SetAsLastSibling();
                tossedItem.gameObject.SetActive(true);
            }
            var hits = playerAttacks ? enemyHit : heroHit;
            var target = (RectTransform)defender.transform.parent;
            Vector2 targetRest = target.anchoredPosition;
            bool casting = playerAttacks && heroOccupation == HeroOccupation.Minister;
            bool ranged = !playerAttacks && enemyIsRanged;

            bool hasHazard = !playerAttacks && special is (FearSpecial.CinderWave or FearSpecial.VenomThorns
                or FearSpecial.FallingDebris or FearSpecial.CinderHaste or FearSpecial.PitchMark or FearSpecial.EmberBrand);
            bool fire = technique == CombatTechnique.CallFireDown;
            bool doubleStrike = technique == CombatTechnique.DoubleStrike;
            bool heroContactAttack = playerAttacks && weaponTip != null && !fire && !throwing;
            AttackFrameTiming timing = playerAttacks ? (heroContactAttack || throwing ? EquipmentSwing : AttackFrameTiming.ForHero(heroOccupation))
                : equippedStrike ?? attackContact?.Timing ?? AttackFrameTiming.ForEnemy(opponent, activeChapter);
            float impactDelay = fire ? Mathf.Max(0f, 0.65f - timing.Impact)
                : hasHazard ? Mathf.Max(0f, 0.29f - timing.Impact) : 0f;
            float repeatAt = doubleStrike ? timing.Impact + 0.085f : 0f;
            float impactTime = timing.Impact + impactDelay + repeatAt;
            float recovery = Mathf.Max(timing.Duration - timing.Impact, fire ? 0.54f : 0.15f);
            float swingSeconds = Mathf.Max(impactTime + recovery, impactTime + 0.24f);
            float release = ranged ? timing.Release : Mathf.Max(0f, impactTime - 0.055f);
            float attackCueTime = casting || (playerAttacks && heroOccupation == HeroOccupation.ProdigalSon) ? impactTime : doubleStrike ? timing.Impact - 0.055f : release;
            float distance = fire || casting || throwing ? 0f : ranged || hasHazard ? 8f
                : playerAttacks && heroOccupation == HeroOccupation.Archaeologist ? 18f : 36f;
            var movingFrame = attacker.transform.parent;
            Canvas.ForceUpdateCanvases();
            attackJuice.Begin(movingFrame, defender.transform, cards.transform, uiTarget: defender);
            bool contactAttack = heroContactAttack || (!playerAttacks && !ranged && (equippedStrike.HasValue || attackContact != null && !hasHazard));
            bool knightBlock = !playerAttacks && blocked && shieldFace != null;
            Vector3 aim = knightBlock ? shieldFace.WorldPoint(hero.rectTransform,true)
                : defender.rectTransform.TransformPoint(Vector3.up * (defender.rectTransform.rect.height * .045f));
            Vector3 swingOrigin = movingFrame.localPosition;
            Vector3 meleeTravel = Vector3.zero;
            if (contactAttack && !reduced)
            {
                var parent = movingFrame.parent;
                var tip = heroContactAttack ? weaponTip : attackContact;
                if (tip != null)
                {
                    meleeTravel = parent.InverseTransformVector(aim - tip.WorldPoint(attacker.rectTransform,heroContactAttack));
                    meleeTravel.z = 0;
                }
                else
                {
                    float defenderX = parent.InverseTransformPoint(aim).x;
                    float reachFraction = opponent is BasicEnemy.RopeCutter or BasicEnemy.PossessedScout ? .30f : .40f;
                    float weaponReach = parent.InverseTransformVector(attacker.transform.TransformVector(
                        Vector3.right * attacker.rectTransform.rect.width * reachFraction)).magnitude;
                    meleeTravel.x = Mathf.Min(0f, defenderX - swingOrigin.x + weaponReach);
                }
            }
            bool attackHeard = false;
            bool impactShown = false;
            bool firstStrikeShown = false;
            for (float elapsed = 0f; elapsed < swingSeconds; elapsed += Time.unscaledDeltaTime)
            {
                float cycle = doubleStrike && elapsed >= repeatAt ? elapsed - repeatAt : elapsed;
                float localImpact = timing.Impact + impactDelay;
                float artTime = cycle < timing.Impact ? cycle
                    : cycle < localImpact ? timing.Impact - 0.001f : cycle - impactDelay;
                if (contactAttack)
                {
                    float approach = elapsed <= impactTime
                        ? Mathf.SmoothStep(0f, 1f, Mathf.InverseLerp(heroContactAttack || opponent == BasicEnemy.RopeCutter ? .025f : .12f, heroContactAttack ? timing.Impact : impactTime, elapsed))
                        : 1f - Mathf.SmoothStep(0f, 1f, Mathf.InverseLerp(impactTime + .08f, swingSeconds, elapsed));
                    movingFrame.localPosition = swingOrigin + meleeTravel * approach;
                }
                else
                    attackJuice.Pose(cycle, localImpact, doubleStrike && elapsed < repeatAt ? 0.085f : recovery,
                        distance, ranged ? 0.48f : 0.32f);
                if (playerAttacks && special == FearSpecial.BorrowedFace && borrowedFace != null && elapsed < impactTime)
                    enemy.texture = borrowedFaceSwing?[DisguiseTiming.Frame(elapsed)] ?? borrowedFace;
                Texture2D idle = playerAttacks ? heroIdle : enemyIdle;
                attacker.texture = artTime < timing.Duration && attacks is { Length: > 0 }
                    ? attacks[Mathf.Min(timing.Frame(artTime), attacks.Length - 1)] ?? idle : idle;
                if (casting)
                {
                    // Present the release pose even if a slow frame spans the moment of impact.
                    float lightTime = !impactShown ? Mathf.Min(elapsed,impactTime) : elapsed;
                    int pose = timing.Frame(Mathf.Min(artTime,lightTime));
                    attacker.texture = attacks[pose];
                    aim = defender.rectTransform.TransformPoint(Vector3.up * defender.rectTransform.rect.height * .045f);
                    DrawMinisterLight(lightTime,timing,pose,aim,reduced);
                }
                if (throwing && !impactShown)
                {
                    int frame = Mathf.Min(9,timing.Frame(Mathf.Min(artTime,timing.Duration-.001f)));
                    Vector3 hand = throwingHand[Mathf.Min(frame,3)].WorldPoint(hero.rectTransform,true);
                    float flight = Mathf.InverseLerp(.245f,impactTime,elapsed);
                    tossedItem.rectTransform.position = Vector3.Lerp(hand,aim,flight)
                        + hero.rectTransform.TransformVector(Vector3.up * (reduced ? 0 : 32*Mathf.Sin(Mathf.PI*flight)));
                    tossedItem.rectTransform.localRotation = Quaternion.Euler(0,0,reduced ? 0 : -190*flight);
                }
                if (heroContactAttack && !impactShown && elapsed >= impactTime)
                {
                    attacker.texture = attacks[5];
                    movingFrame.localPosition = swingOrigin + meleeTravel;
                }
                if (!playerAttacks && !impactShown && elapsed >= impactTime && (equippedStrike.HasValue || attackContact != null))
                {
                    attacker.texture = attacks[attackContact != null ? 3 : timing.Frame(timing.Impact)];
                    if (contactAttack) movingFrame.localPosition = swingOrigin + meleeTravel;
                }
                if (!attackHeard && elapsed >= attackCueTime)
                {
                    if (technique == CombatTechnique.None || !playerAttacks)
                        sound.PlayAttack(playerAttacks, heroOccupation, opponent);
                    if (playerAttacks)
                        sound.PlayTechnique(technique);
                    attackHeard = true;
                }
                if (knightBlock) hero.texture = KnightGuardPose(elapsed,impactTime,impactTime+.095f);
                else if (blocked && !playerAttacks && elapsed >= impactTime - 0.08f)
                    hero.texture = FrameAt(heroShield, elapsed - impactTime + 0.14f);
                if (ranged && elapsed >= release && elapsed < impactTime)
                {
                    projectile.gameObject.SetActive(true);
                    Vector3 bow = attackContact?.WorldPoint(attacker.rectTransform) ?? attacker.rectTransform.position;
                    projectile.rectTransform.position = Vector3.Lerp(bow, aim,
                        Mathf.InverseLerp(release, impactTime, elapsed));
                    Vector3 path = aim - bow;
                    projectile.rectTransform.localRotation = Quaternion.Euler(0f, 0f, Mathf.Atan2(path.y, path.x) * Mathf.Rad2Deg);
                }
                if (technique != CombatTechnique.None)
                {
                    float effectProgress = fire || doubleStrike ? elapsed / swingSeconds
                        : Mathf.Clamp01((elapsed - impactTime + 0.08f) / 0.34f);
                    if (!fieldBlock) AnimateTechnique(technique, defender.rectTransform, effectProgress, multiplier: multiplier);
                }
                if (!playerAttacks && special is (FearSpecial.RangingShot or FearSpecial.CriticalShot))
                    RenderArcherShot(special, defender.rectTransform, elapsed, impactTime, reduced);
                else if (technique == CombatTechnique.None && !hasHazard)
                    RenderEnemySpecial(special, defender.rectTransform, elapsed, impactTime, playerAttacks);
                if (hasHazard)
                    AnimateHazard(special, attacker.rectTransform, defender.rectTransform, elapsed, impactTime);

                if (doubleStrike && !firstStrikeShown && elapsed >= timing.Impact)
                {
                    firstStrikeShown = true;
                    if (heroContactAttack)
                    {
                        movingFrame.localPosition = swingOrigin + meleeTravel;
                        attacker.texture = attacks[5];
                        ShowImpact(defender,blocked,true);
                    }
                    else attackJuice.Pose(timing.Impact, timing.Impact, 0.085f, distance);
                    yield return attackJuice.Impact(TechniqueColor(technique), 3f, 4f);
                }
                if (elapsed >= impactTime)
                {
                    if (playerAttacks && special == FearSpecial.BorrowedFace)
                        enemy.texture = enemyIdle;
                    if (playerAttacks && special==FearSpecial.CoveringGuard && captorGuard!=null) enemy.texture=captorGuard[7];
                    else if (playerAttacks && equippedStrike.HasValue && blocked) enemy.texture = enemyHit[0];
                    else if (!blocked && hits != null)
                        defender.texture = FrameAt(hits, elapsed - impactTime) ?? defender.texture;
                    if (!impactShown)
                    {
                        impactShown = true;
                        if (throwing) tossedItem.gameObject.SetActive(false);
                        projectile.gameObject.SetActive(false);
                        if (!casting || blocked)
                            ShowImpact(defender, blocked, playerAttacks);
                        if (!playerAttacks && technique != CombatTechnique.None)
                            sound.PlayTechnique(technique);
                        if (allyResponds && playerAttacks) yield return StaffDash(reduced, onImpact);
                        else
                        {
                            if (allyResponds) yield return ShieldAid(reduced);
                            onImpact();
                        }
                        Color tint = ImpactTint(technique, blocked, casting, special);
                        yield return attackJuice.Impact(tint, fire ? 6f : blocked ? 3f : 4f,
                            fire ? 11f : blocked ? 4f : 7f, flash: !blocked);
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
                }
                yield return null;
            }

            if (!impactShown)
            {
                if (!attackHeard)
                    sound.PlayAttack(playerAttacks, heroOccupation, opponent);
                if (casting) DrawMinisterLight(impactTime,timing,timing.Frame(impactTime),aim,reduced);
                if (!casting || blocked)
                    ShowImpact(defender, blocked, playerAttacks);
                if (allyResponds && playerAttacks) yield return StaffDash(reduced, onImpact);
                else
                {
                    if (allyResponds) yield return ShieldAid(reduced);
                    onImpact();
                }
                yield return attackJuice.Impact(ImpactTint(technique, blocked, casting, special), 4f, 6f, flash: !blocked);
            }

            tossedItem.gameObject.SetActive(false);
            attackJuice.FinishMotion();
            sound.StopAttack();
            techniqueEffects.gameObject.SetActive(false);
            slash.gameObject.SetActive(false);
            projectile.gameObject.SetActive(false);
            holyLight.gameObject.SetActive(false);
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
            striking = false;
        }

        private static Color ImpactTint(CombatTechnique technique, bool blocked, bool casting, FearSpecial special)
        {
            if (blocked || casting)
                return new Color32(111, 229, 255, 255);
            if (technique != CombatTechnique.None)
                return TechniqueColor(technique);
            return special switch
            {
                FearSpecial.EmberBrand or FearSpecial.FirebrandCharge or FearSpecial.CinderWave => new Color32(255, 116, 44, 255),
                FearSpecial.VenomArrow or FearSpecial.VenomThorns => new Color32(145, 240, 66, 255),
                _ => new Color32(255, 224, 139, 255)
            };
        }

        private void AnimateHazard(FearSpecial special, RectTransform attacker, RectTransform defender,
            float elapsed, float impactTime)
        {
            bool debris = special == FearSpecial.FallingDebris;
            bool smoke = special == FearSpecial.CinderHaste;
            bool pitch = special == FearSpecial.PitchMark;
            bool wave = special == FearSpecial.CinderWave;
            bool thorns = special == FearSpecial.VenomThorns;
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
                if (thorns)
                {
                    float rise = Mathf.SmoothStep(0f, 1f, travel);
                    piece.rectTransform.localPosition = end + new Vector3(offset.x * 42f, -65f + rise * (40f + 12f * offset.y));
                    piece.rectTransform.localRotation = Quaternion.Euler(0f, 0f, offset.x * 35f);
                    piece.rectTransform.sizeDelta = new Vector2(4f, 30f * rise);
                    piece.color = new Color(.41f,.67f,.20f, charge * (1f - scatter));
                    continue;
                }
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

        private RawImage CreateLightLayer(string label, Texture2D glow)
        {
            var image = new GameObject(label,typeof(RectTransform),typeof(RawImage)).GetComponent<RawImage>();
            image.transform.SetParent(holyLight,false);
            image.texture = glow;
            image.raycastTarget = false;
            return image;
        }

        private void DrawMinisterLight(float elapsed, AttackFrameTiming timing, int pose, Vector3 target, bool reduced)
        {
            float charge = Mathf.InverseLerp(.46f,timing.Release,elapsed);
            float fade = 1f - Mathf.InverseLerp(timing.Impact+.045f,timing.Impact+.22f,elapsed);
            holyLight.gameObject.SetActive(charge > 0 && fade > 0);
            if (!holyLight.gameObject.activeSelf) return;
            holyLight.SetAsLastSibling();
            Vector3 start = holyLight.InverseTransformPoint(fingerPositions[pose].WorldPoint(hero.rectTransform,true));
            Vector3 end = holyLight.InverseTransformPoint(target);
            float travel = Mathf.InverseLerp(timing.Release,timing.Impact,elapsed);
            Vector3 delta = (end - start) * travel;
            fingertipGlow.rectTransform.localPosition = start;
            float radius = (reduced ? 23f : 52f) * charge;
            fingertipGlow.rectTransform.sizeDelta = Vector2.one * radius;
            fingertipGlow.color = new Color(1f,.88f,.48f,charge*fade);
            DrawRay(beamHalo,reduced ? 8 : 22,new Color(1,.69f,.21f,.92f*fade));
            DrawRay(beamCore,reduced ? 3 : 7,new Color(1,1,.88f,fade));

            void DrawRay(RawImage layer,float width,Color tint)
            {
                layer.rectTransform.localPosition = start + delta*.5f;
                layer.rectTransform.sizeDelta = new Vector2(delta.magnitude,width);
                layer.rectTransform.localRotation = Quaternion.Euler(0,0,Mathf.Atan2(delta.y,delta.x)*Mathf.Rad2Deg);
                layer.color = tint;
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

        internal static string ImprovisedProp(Treasure item) => item switch
        {
            Treasure.Fieldstone or Treasure.SmoothStone or Treasure.JordanStone => "Stone",
            Treasure.LampOil or Treasure.ElishaOil or Treasure.ElijahWater or Treasure.OilAndWine => "Bottle",
            Treasure.CanaWaterpot or Treasure.MannaJar => "Jar",
            Treasure.HearthCake or Treasure.CakeAndWater or Treasure.RavensBread or Treasure.FiveLoaves => "Loaf",
            Treasure.HealingScroll or Treasure.SafePassage => "Scroll",
            Treasure.ScribesBookmark => "Bookmark",
            Treasure.OliveLeaf or Treasure.HedgeOfProtection => "Leaf",
            Treasure.HemToken or Treasure.Camouflage => "Cloth",
            Treasure.FishCoin => "Coin",
            Treasure.ScarletCord => "Cord",
            Treasure.FishingNet => "Net",
            Treasure.BronzeSerpent => "Serpent",
            _ => "Pouch"
        };

        private Texture2D KnightGuardPose(float elapsed, float impact, float release)
        {
            if (elapsed < impact)
                return heroShield[Mathf.FloorToInt(3 * Mathf.InverseLerp(Mathf.Max(0,impact-.26f),impact,elapsed))];
            if (elapsed <= release) return heroShield[3];
            return heroShield[Mathf.Min(6,4+(int)((elapsed-release)/.09f))];
        }

        private void ShowImpact(RawImage defender, bool blocked, bool playerAttacks)
        {
            slash.rectTransform.position = blocked && !playerAttacks && shieldFace != null
                ? shieldFace.WorldPoint(hero.rectTransform,true) : defender.rectTransform.position;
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
