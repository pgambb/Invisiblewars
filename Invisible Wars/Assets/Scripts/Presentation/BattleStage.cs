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
        internal Vector3 EffectTop(bool forEnemy)
        {
            var portrait=forEnemy ? enemy.rectTransform : hero.rectTransform;
            return portrait.TransformPoint(new Vector2(portrait.rect.center.x,portrait.rect.yMax));
        }
        internal Vector3 DamageCuePosition(bool forEnemy)
        {
            var portrait = forEnemy ? enemy.rectTransform : hero.rectTransform;
            return portrait.TransformPoint(portrait.rect.center);
        }
        private RawImage enemy;
        internal static readonly Color NightTint=new Color(.45f,.39f,.54f);
        internal void ShadeNightEnemy() => enemy.color = NightTint;
        private RawImage mosesLedge;
        private RawImage heroAura;
        private RawImage enemyAura, mantleAura;
        private Material fireAura, specialAura;
        private bool reducedElements;
        private float elementClock;

        private void FitElementalAura(RawImage aura)
        {
            aura.rectTransform.localScale = Vector3.one * 1.3f;
            Rect uv = enemy.uvRect;
            aura.uvRect = new Rect(uv.x - uv.width*.15f, uv.y - uv.height*.15f, uv.width*1.3f, uv.height*1.3f);
        }

        internal void SetEmberMantle(bool hot, bool reduced = false)
        {
            if (mantleAura == null) return;
            mantleAura.gameObject.SetActive(hot);
            reducedElements = reduced;
            if (hot)
            {
                FitElementalAura(mantleAura);
                mantleAura.texture = enemy.texture;
            }
        }
        private EarthRampartArt rampart;
        internal void SetRampart(int strength, bool reduced)
        {
            if (rampart == null)
            {
                if (strength == 0) return;
                rampart = new GameObject("Earth Rampart", typeof(RectTransform), typeof(EarthRampartArt)).GetComponent<EarthRampartArt>();
                rampart.transform.SetParent(cards.transform, false);
                RpgUi.Place(rampart.rectTransform, .61f, .47f, .73f, .66f);
                rampart.raycastTarget = false;
            }
            rampart.SetStrength(strength, reduced);
        }
        private RawImage pitchWall;
        private Material pitchMaterial;
        private float pitchTime;

        internal void SetPitchWall(bool visible, bool reduced)
        {
            reducedElements = reduced;
            if (pitchWall == null && visible)
            {
                var shader = Resources.Load<Shader>("PrototypeArt/PitchWall");
                if (shader == null) return;
                pitchMaterial = new Material(shader);
                pitchWall = new GameObject("Burning pitch barrier", typeof(RectTransform), typeof(RawImage)).GetComponent<RawImage>();
                pitchWall.transform.SetParent(cards.transform, false);
                pitchWall.raycastTarget = false;
                pitchWall.material = pitchMaterial;
                RpgUi.Place(pitchWall.rectTransform, .45f, .45f, .81f, .74f);
                pitchWall.gameObject.SetActive(false);
            }
            if (pitchWall == null) return;
            if (visible && !pitchWall.gameObject.activeSelf)
            {
                pitchTime = 0;
                pitchMaterial.SetFloat("_Phase", reduced ? 1.3f : 0);
            }
            pitchWall.gameObject.SetActive(visible);
        }
        private float fearCueTime;
        private Texture2D[] skyBowFrames;
        private CampaignAttackContact skyBowGrip;
        private Image skyArrow;
        private float overheadElapsed = -1f;
        private bool overheadBow;
        private Texture2D[] edenLiftFrames;
        private bool overheadStones;
        private RawImage departingSpirit;
        private Texture2D freedVillager;
        internal Texture2D TacticalFreedVillager=>freedVillager;
        internal Rect EnemyFacing => enemy.uvRect;
        internal (Texture2D idle,Texture2D[] attack,Texture2D[] hit,Texture2D[] fall) TacticalSoloEnemyArt()=>
            (enemyIdle,enemySwing,enemyHit,enemyFall);
        private bool rescuingVillager;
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
        private TMPro.TextMeshProUGUI volleyCaption;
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
        internal bool EnemyUsesRangedWeapon => enemyIsRanged;
        private CampaignAttackContact attackContact, weaponTip, shieldFace;
        internal bool HasLashContact => weaponTip!=null;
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
            AngelicSpirit.Set(ally,AngelicSpirit.Kind.Holy);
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
            volleyCaption = new GameObject("Volley caption", typeof(RectTransform)).AddComponent<TMPro.TextMeshProUGUI>();
            volleyCaption.transform.SetParent(hazards, false);
            volleyCaption.rectTransform.sizeDelta = new Vector2(350f, 56f);
            volleyCaption.alignment = TMPro.TextAlignmentOptions.Center;
            volleyCaption.fontSize = 32f;
            volleyCaption.fontStyle = TMPro.FontStyles.Bold;
            volleyCaption.color = new Color32(255, 211, 143, 255);
            volleyCaption.outlineColor = Color.black;
            volleyCaption.outlineWidth = .22f;
            volleyCaption.raycastTarget = false;
            volleyCaption.text = "Raining Arrows";
            volleyCaption.gameObject.SetActive(false);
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
            int attackFrames = heroOccupation == HeroOccupation.Psalmist ? 18 : heroOccupation == HeroOccupation.Minister ? 14 : 10;
            if (heroOccupation == HeroOccupation.Minister)
            {
                fingerPositions = new CampaignAttackContact[attackFrames];
                for (int i=0;i<attackFrames;i++) fingerPositions[i] = CampaignAttackContact.Find(clip+"Finger"+i);
            }
            rebukePoses = heroOccupation == HeroOccupation.BibleScholar ? PrototypeArt.ReadFrames(clip + "Rebuke",3) : null;
            heroSwing = PrototypeArt.ReadFrames(clip + "Attack", attackFrames);
            heroHit = PrototypeArt.ReadFrames(clip + "Hit", 3);
            heroShield = PrototypeArt.ReadFrames(clip + "Guard", 7);
            overheadKnight = heroOccupation == HeroOccupation.FutureWarrior ? PrototypeArt.ReadFrames(clip + "Overhead",3) : null;
            heroFall = PrototypeArt.ReadFrames(clip + "Fall", 6);
            weaponTip = CampaignAttackContact.Find(clip + "Attack");
            shieldFace = CampaignAttackContact.Find(clip + "Guard");
            heroIdle = heroShield[0];
            EquipElias(clip);
            EquipGuard();
            if (!striking) hero.texture = heroIdle;
        }

        public void Show(BoardSpace space, HeroOccupation occupation, BasicEnemy? enemyType,
            BoardChapter chapter = BoardChapter.Genesis, bool angelTrial = false, bool chariot = false, int enemyLevel = 1, int weaponRank = 0, string equipmentClip = null, bool groveSpirit = false, int crossingSpirit = -1)
        {
            rescuingVillager=false;
            enemyStunned=false;enemyStunStars?.ResetPose();
            EndWarning();
            ClearField();
            HideSwarmStandIn(false);
            pilferer=false;pilfererFinished=false;
            heroGuard=foeGuard=null;
            heroOccupation = occupation;
            hero.uvRect = (occupation==HeroOccupation.Psalmist||occupation==HeroOccupation.Watchman)?new Rect(0,0,1,1):new Rect(1,0,-1,1);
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
                allyStrikes = BoardPrototypeController.SwordFrames("Strike",14);
                allyBlocks = PrototypeArt.ReadFrames("AidShield",6);
                overheadBearer = PrototypeArt.ReadFrames("AidOverhead",3);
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
            // The Red Sea toads were rendered facing right, unlike the other opponents.
            // Reset on each encounter because the stage is reused.
            enemy.uvRect = crossingSpirit >= 0 ? new Rect(1, 0, -1, 1) : new Rect(0, 0, 1, 1);
            if (crossingSpirit >= 0)
            {
                string art = BoardPrototypeController.SpiritArt[crossingSpirit];
                attackClip = art + "Attack";
                enemyIdle = PrototypeArt.ReadTexture(art);
                enemySwing = PrototypeArt.ReadFrames(attackClip, 6);
                enemyHit = PrototypeArt.ReadFrames(art+"Hit", 3);
                enemyFall = PrototypeArt.ReadFrames(art+"Defeat", 5);
                freedVillager = null;
            }
            else if (chapter == BoardChapter.Moses && !groveSpirit)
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
                string bossArt = groveSpirit ? "GroveSpirit" : angelTrial ? "Angel" : chapter switch {
                    BoardChapter.Noah => "FurnaceHerald", BoardChapter.Abraham => "DustWitness",
                    BoardChapter.Jacob => "BriarSower", BoardChapter.Joseph => "RimeBearer",
                    BoardChapter.Wilderness => "StormAccuser", _ => "EarthSentinel" };
                attackClip = bossArt + "Swing";
                enemySwing = PrototypeArt.ReadFrames(attackClip, 6);
                enemyFall = PrototypeArt.ReadFrames(bossArt + "Fall", 6);
                enemyHit = PrototypeArt.ReadFrames(bossArt + "Hit", 3);
                freedVillager = null;
                enemyIdle = enemySwing[0];
            }
            CancelOverheadCue();
            edenLiftFrames = attackClip == "EarthSentinelSwing" ? PrototypeArt.ReadFrames("EarthSentinelLift", 8) : null;
            string skyClip = chapter == BoardChapter.Moses ? "MosesArcherSkyAttack" : "BoardBowmanSkyAttack";
            skyBowFrames = enemyType == BasicEnemy.Bowman ? PrototypeArt.ReadFrames(skyClip, 6) : null;
            LoadEnemyWarnings(attackClip,skyClip);
            skyBowGrip = skyBowFrames != null ? CampaignAttackContact.Find(skyClip) : null;
            activeChapter = chapter;
            attackContact = CampaignAttackContact.Find(attackClip);
            LoadCelestial(!enemyType.HasValue && !groveSpirit && !angelTrial && crossingSpirit < 0,chapter);
            EquipFoeGuard();
            enemyIdentity=angelTrial?AngelicSpirit.Kind.Holy:celestialIdle!=null?AngelicSpirit.Kind.Fallen:
                groveSpirit||crossingSpirit>=0?AngelicSpirit.Kind.Demon:AngelicSpirit.Enemy(enemyType);
            AngelicSpirit.Set(enemy,enemyIdentity,angelTrial);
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
                mosesLedge=CreateImage("Moses on a sheltered ledge",cards.transform,new Vector2(.41f,.59f),
                    new Vector2(.59f,.84f),AspectRatioFitter.AspectMode.FitInParent);
                mosesLedge.transform.parent.SetAsFirstSibling();
                SetTexture(mosesLedge,PrototypeArt.ReadTexture("WildMosesLedge"));
            }
            if(mosesLedge!=null)mosesLedge.gameObject.SetActive(captorGuard!=null);
            if (weatherArt != null) weatherArt.gameObject.SetActive(false);
            if (wardArt != null) wardArt.gameObject.SetActive(false);
            SetTexture(background, backdrop);
            bool scenicCards = chapter != BoardChapter.Genesis;
            background.color = Color.white;
            heroCardArt.color = new Color32(27, 21, 18, 0);
            enemyCardArt.color = new Color32(27, 21, 18, 0);
            enemy.rectTransform.localScale = Vector3.one * (celestialIdle!=null ? (chapter==BoardChapter.Wilderness?1.72f:1.60f) : !enemyType.HasValue && !angelTrial && !groveSpirit && chapter != BoardChapter.Moses ? 1.52f : crossingSpirit >= 0 ? 1.25f : scenicCards && !enemyType.HasValue ? 1.20f : 1f);
            SetTexture(hero, heroIdle);
            SetTexture(enemy, enemyIdle);
            if (rampart != null) rampart.ResetArt();
            SetPitchWall(false, false);
            SetPitchWeapon(false, false, false);
            SetTarCoat(false);
            SetEmberMantle(false);
            enemy.enabled = true;
            SetThiefItem(null);
            hero.color = enemy.color = Color.white;
            backing.SetActive(true);
            cards.SetActive(true);
            background.gameObject.SetActive(true);
            hero.gameObject.SetActive(true);
            enemy.gameObject.SetActive(true);
        }

        internal void ResetInterruptedPlayback()
        {
            ClearRebuke();
            HideExtendedWhip();
            ClearDefensePose();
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
            EndVeil();
            SetChainSnare(false, false);
            SetDreadGuard(false,false);
            ClearRebuke();
            ClearScanLock();
            ClearDefensePose();
            HideExtendedWhip();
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
            var elementalShader = Resources.Load<Shader>("PrototypeArt/ElementalAura");
            if (elementalShader != null)
            {
                fireAura = new Material(elementalShader);
                specialAura = new Material(elementalShader);
                mantleAura.material = fireAura;
            }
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

        private RawImage veilCurtain;
        private Material veilMaterial;
        private float veilTime;

        private void ShowVeil()
        {
            if (veilCurtain == null)
            {
                veilCurtain = new GameObject("Veil of Confusion", typeof(RectTransform), typeof(RawImage)).GetComponent<RawImage>();
                veilCurtain.rectTransform.SetParent(hero.transform, false);
                veilCurtain.rectTransform.anchorMin = new Vector2(.12f, -.04f);
                veilCurtain.rectTransform.anchorMax = new Vector2(.88f, 1.04f);
                veilCurtain.rectTransform.offsetMin = veilCurtain.rectTransform.offsetMax = Vector2.zero;
                veilCurtain.raycastTarget = false;
                veilMaterial = new Material(Resources.Load<Shader>("PrototypeArt/VeilRain"));
                veilCurtain.material = veilMaterial;
            }
            veilTime = reducedElements ? 2.4f : 0f;
            veilMaterial.SetFloat("_Phase", veilTime);
            veilCurtain.gameObject.SetActive(true);
        }

        public void EndVeil()
        {
            if (veilCurtain != null) veilCurtain.gameObject.SetActive(false);
        }

        public void ReadyFear(FearSpecial move, bool reduced = false)
        {
            if (move==FearSpecial.None || rescuingVillager) { ClearFear(); return; }
            CancelOverheadCue();
            overheadStones = edenLiftFrames != null && move is (FearSpecial.HailOfStones or FearSpecial.FallingDebris);
            overheadBow = move == FearSpecial.RainingArrows && skyBowFrames != null && skyBowGrip != null;
            if (overheadBow || FearSpecials.IsOverhead(move) && enemySwing != null)
                overheadElapsed = 0f;
            bool guard = FearSpecials.GuardAmount(move) > 0;
            guardStarted=move==FearSpecial.CoveringGuard ? Time.unscaledTime : -1f;
            fearAuraTint = FearColor(move);
            enemyAura.material = fearAuraTint == TimerCue && timeAuraMaterial != null ? timeAuraMaterial : auraMaterial;
            reducedElements = reduced;
            if (move == FearSpecial.VeilOfConfusion) ShowVeil();
            int element = move switch
            {
                FearSpecial.FirebrandCharge or FearSpecial.AshShower or FearSpecial.EmberBrand or FearSpecial.CinderWave => 0,
                FearSpecial.ChillingRain or FearSpecial.ChillingRainII or FearSpecial.FrostGale => 1,
                FearSpecial.LightningStorm or FearSpecial.LightningStormII or FearSpecial.StormField => 2,
                FearSpecial.VenomThorns => 3,
                _ => -1
            };
            if (element >= 0 && specialAura != null)
            {
                specialAura.SetFloat("_Element", element);
                enemyAura.material = specialAura;
                FitElementalAura(enemyAura);
            }
            else
            {
                enemyAura.rectTransform.localScale = Vector3.one;
                enemyAura.uvRect = enemy.uvRect;
            }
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

        private void CancelOverheadCue()
        {
            if (overheadElapsed < 0f) return;
            overheadElapsed = -1f;
            enemy.texture = enemyIdle;
            enemyAura.texture = enemyIdle;
            if (skyArrow != null) skyArrow.gameObject.SetActive(false);
        }

        private void UpdateOverheadCue()
        {
            if (overheadElapsed < 0f || menuIsOpen?.Invoke() == true) return;
            overheadElapsed += Time.unscaledDeltaTime;
            if (overheadStones)
            {
                const float liftDuration = 1.4f;
                if (overheadElapsed >= liftDuration)
                {
                    CancelOverheadCue();
                    return;
                }
                int frame = reducedElements ? 3 : (int)(overheadElapsed * edenLiftFrames.Length / liftDuration);
                enemy.texture = edenLiftFrames[frame];
                enemyAura.texture = enemy.texture;
                return;
            }
            const float release = .32f;
            const float settle = .64f;
            const float finish = .92f;
            if (overheadElapsed >= finish)
            {
                CancelOverheadCue();
                return;
            }
            var frames = overheadBow ? skyBowFrames : enemySwing;
            int pose = overheadElapsed < .09f ? 0 : overheadElapsed < release ? 1 :
                overheadElapsed < .42f ? 2 : overheadElapsed < .51f ? 3 : 4;
            enemy.texture = overheadElapsed < settle ? frames[Mathf.Min(pose, frames.Length-1)] : enemyIdle;
            enemyAura.texture = enemy.texture;
            if (!overheadBow || overheadElapsed < release) return;
            if (skyArrow == null)
            {
                skyArrow = Instantiate(projectile, projectile.transform.parent);
                skyArrow.name = "Raining Arrows warning shot";
                skyArrow.rectTransform.sizeDelta = new Vector2(44f,3f);
                void Feather(float x,float y,float angle,Color color)
                {
                    var vane = new GameObject("Arrow detail", typeof(RectTransform), typeof(Image)).GetComponent<Image>();
                    vane.raycastTarget = false;
                    vane.color = color;
                    vane.transform.SetParent(skyArrow.transform,false);
                    vane.rectTransform.sizeDelta = new Vector2(9f,3f);
                    vane.rectTransform.anchoredPosition = new Vector2(x,y);
                    vane.rectTransform.localRotation = Quaternion.Euler(0,0,angle);
                }
                Feather(18f,2f,-28f,Color.white);
                Feather(18f,-2f,28f,Color.white);
                Feather(-19f,2f,-28f,new Color(.9f,.66f,.34f));
                Feather(-19f,-2f,28f,new Color(.9f,.66f,.34f));
            }
            skyArrow.gameObject.SetActive(true);
            var parent = (RectTransform)skyArrow.transform.parent;
            Vector3 origin = parent.InverseTransformPoint(skyBowGrip.WorldPoint(enemy.rectTransform));
            float direction = hero.rectTransform.position.x < enemy.rectTransform.position.x ? -1f : 1f;
            float distance = reducedElements ? 65f : Mathf.Max(90f, parent.rect.yMax - origin.y + 40f);
            float flight = Mathf.InverseLerp(release, finish, overheadElapsed);
            skyArrow.rectTransform.localPosition = origin + new Vector3(direction, 1f) * (flight * distance);
            skyArrow.rectTransform.localRotation = Quaternion.Euler(0f, 0f, direction < 0 ? 135f : 45f);
            skyArrow.color = new Color(1f,.89f,.62f, reducedElements ? 1f-flight : 1f);
        }

        public void ClearFear()
        {
            EndWarning();
            CancelOverheadCue();
            if(guardStarted>=0 && captorGuard!=null){guardStarted=-1f;enemy.texture=enemyIdle;}
            ClearEnemyLight();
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

        private float idleElapsed;
        private void ResetIdlePose()
        {
            idleElapsed = 0f;
            heroFrame.anchoredPosition = Vector2.zero;
            enemyFrame.anchoredPosition = Vector2.zero;
        }

        private RectTransform dreadRing;
        private bool dreadReduced;
        internal void SetDreadGuard(bool active, bool reduced)
        {
            dreadReduced = reduced;
            if (dreadRing == null && active)
            {
                dreadRing = new GameObject("Gather Dread",typeof(RectTransform)).GetComponent<RectTransform>();
                dreadRing.SetParent(enemy.rectTransform,false);
                for (int i=0;i<12;i++)
                {
                    var mote = StatusPip("Rising Fear",dreadRing);
                    mote.gameObject.SetActive(true);
                    mote.color = Color.Lerp(new Color(.46f,.11f,.75f),new Color(.97f,.63f,1),i%3*.45f);
                }
            }
            if (dreadRing != null)
            {
                if (!active && dreadRing.gameObject.activeSelf && !striking) enemy.texture=enemyIdle;
                dreadRing.gameObject.SetActive(active);
            }
        }
        private float dreadPhase;
        private void DrawDreadGuard()
        {
            if (dreadRing == null || !dreadRing.gameObject.activeInHierarchy) return;
            if (!dreadReduced && menuIsOpen?.Invoke()!=true) dreadPhase+=Time.unscaledDeltaTime;
            float size=enemy.rectTransform.rect.height;
            for (int i=0;i<dreadRing.childCount;i++)
            {
                var mote=(RectTransform)dreadRing.GetChild(i);
                float t=Mathf.Repeat(i/12f+(dreadReduced ? 0 : dreadPhase*.56f),1);
                float angle=i*2.4f+(dreadReduced ? 0 : dreadPhase*2.2f);
                mote.anchoredPosition=size*new Vector2(Mathf.Cos(angle)*(.34f-.16f*t),-.35f+.70f*t);
                mote.sizeDelta=Vector2.one*size*(.018f+.018f*Mathf.Sin(t*Mathf.PI));
            }
            if (!striking && !charging && enemy.texture==enemyIdle)
            {
                enemyFrame.anchoredPosition=Vector2.down*size*.028f;
                if (enemySwing?.Length>1) enemy.texture=enemySwing[1];
            }
        }

        private UnityEngine.UI.RawImage flamingWeapon;
        private Material weaponFlameMaterial;
        private bool smashPose, stillFlame;
        internal void SetPitchWeapon(bool active, bool braced, bool reduced)
        {
            if (active && flamingWeapon == null)
            {
                var shader = Resources.Load<Shader>("PrototypeArt/PitchWall");
                if (!shader) return;
                weaponFlameMaterial = new Material(shader);
                flamingWeapon = new GameObject("Flaming weapon", typeof(RectTransform), typeof(RawImage)).GetComponent<RawImage>();
                flamingWeapon.transform.SetParent(enemy.transform, false);
                flamingWeapon.material = weaponFlameMaterial;
                flamingWeapon.raycastTarget = false;
            }
            if (smashPose && !braced && !striking && enemy != null) enemy.texture = enemyIdle;
            smashPose = active && braced;
            stillFlame = reduced;
            if (flamingWeapon != null) flamingWeapon.gameObject.SetActive(active);
            UpdatePitchWeapon();
        }

        private void UpdatePitchWeapon()
        {
            if (flamingWeapon == null || !flamingWeapon.gameObject.activeSelf) return;
            var frame = enemy.rectTransform;
            var tip = attackContact?.WorldPoint(frame) ?? frame.TransformPoint(new Vector3(-frame.rect.width*.15f, 0));
            flamingWeapon.rectTransform.position = tip;
            flamingWeapon.rectTransform.sizeDelta = new Vector2(frame.rect.width*.22f, frame.rect.height*.17f);
            if (menuIsOpen?.Invoke() != true) weaponFlameMaterial.SetFloat("_Phase", stillFlame ? 1.3f : Time.time);
            if (smashPose && !striking && !charging && enemySwing?.Length > 1)
            {
                enemy.texture = enemySwing[1];
                enemyFrame.anchoredPosition = Vector2.down * frame.rect.height * .045f;
            }
        }

        private void UpdateIdlePose()
        {
            UpdatePitchWeapon();
            if(striking||charging||warningActive||techniqueEffects.gameObject.activeSelf)enemyStunStars?.SuspendPose();
            if (cards == null || !cards.activeInHierarchy || striking || charging ||
                techniqueEffects.gameObject.activeSelf || Time.timeScale == 0f || menuIsOpen?.Invoke() == true)
                return;

            if(captorGuard!=null && guardStarted>=0)
                enemy.texture=captorGuard[Mathf.Min(7,(int)((Time.unscaledTime-guardStarted)*16))];
            // Editor frame recording can take longer than the simulated frame.
            float dt=Time.captureDeltaTime>0 ? Time.captureDeltaTime : Time.unscaledDeltaTime;
            if(!celebrating)heroGuard?.Tick(hero,heroIdle,dt,reducedElements);
            idleElapsed += dt;
            bool statusPose=enemyStunStars&&enemyStunStars.TickPose(enemyIdle,enemy.isActiveAndEnabled&&enemy.color.a>0&&!pilfererFinished,dt,reducedElements);
            if(!statusPose && !warningActive && !smashPose && !pilfererFinished)
                foeGuard?.Tick(enemy,enemyIdle,dt,reducedElements);
        }

        private void LateUpdate()
        {
            if (rampart != null && !(menuIsOpen?.Invoke() ?? false)) rampart.Advance(Time.unscaledDeltaTime);
            UpdateRebukeFragments();
            UpdateIdlePose();
            DrawDreadGuard();
            UpdateOverheadCue();
            DrawKnight();
            RefreshField();
            UpdateWarning(Time.unscaledDeltaTime);
            if (veilCurtain != null && veilCurtain.isActiveAndEnabled && !reducedElements && menuIsOpen?.Invoke() != true)
            {
                veilTime += Time.unscaledDeltaTime;
                veilMaterial.SetFloat("_Phase", veilTime);
            }
            UpdateSnareOrbit();
            if (pitchWall != null && pitchWall.isActiveAndEnabled && !reducedElements && !(menuIsOpen?.Invoke() ?? false))
            {
                pitchTime += Time.unscaledDeltaTime;
                pitchMaterial.SetFloat("_Phase", pitchTime);
            }
            UpdateStatusArt();
            UpdateScanLock();
            if ((mantleAura != null && mantleAura.gameObject.activeSelf) || (enemyAura != null && enemyAura.gameObject.activeSelf))
            {
                if (!reducedElements && !(menuIsOpen?.Invoke() ?? false)) elementClock += Time.unscaledDeltaTime;
                float phase = reducedElements ? 0.75f : elementClock;
                if (fireAura != null) fireAura.SetFloat("_Phase", phase);
                if (specialAura != null) specialAura.SetFloat("_Phase", phase);
            }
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
            DisposeField();
            if(allyStrikes!=null)foreach(var frame in allyStrikes)if(frame)Destroy(frame);
            if (faithArmor) Destroy(faithArmor);
            if (veilMaterial != null) Destroy(veilMaterial);
            if (weatherMaterial != null) Destroy(weatherMaterial);
            if (wardMaterial != null) Destroy(wardMaterial);
            if (auraMaterial != null)
                Destroy(auraMaterial);
            if (timeAuraMaterial != null)
                Destroy(timeAuraMaterial);
            if (pitchMaterial != null) Destroy(pitchMaterial);
            if (weaponFlameMaterial != null) Destroy(weaponFlameMaterial);
            if (rebukeMaterial != null) Destroy(rebukeMaterial);
            if (fireAura != null) Destroy(fireAura);
            if (specialAura != null) Destroy(specialAura);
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

        private IEnumerator SwordDash(bool reduced, Action onImpact, bool paired = false)
        {
            const int contact = 9;
            var frame = (RectTransform)ally.transform.parent;
            var sprite = ally.rectTransform;
            ally.color = Color.white;
            ally.gameObject.SetActive(true);
            frame.anchoredPosition = Vector2.zero;
            sprite.localScale = Vector3.one;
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
            sound.PlayAttack(true, HeroOccupation.FutureWarrior, null);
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

        internal bool DeferEnemyDefeat;
        private bool enemyDefeatPending;
        private IEnumerator PresentEnemyDefeat()
        {
            if(DeferEnemyDefeat){enemyDefeatPending=true;yield break;}
            sound.PlayOutcome(true);
            if(pilferer)yield return PilfererDefeat();
            else if(freedVillager!=null)yield return FreeVillager();
            else yield return FallAndFade(enemy,enemyFall);
        }
        internal IEnumerator FinishCompanionPresentation()
        {
            DeferEnemyDefeat=false;
            if(!enemyDefeatPending)yield break;
            enemyDefeatPending=false;
            yield return PresentEnemyDefeat();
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
            bool shieldHeard = false;
            var frame = (RectTransform)ally.transform.parent;
            var layout = (RectTransform)frame.parent;
            float offset = layout.rect.width;
            Vector2 home = frame.anchoredPosition;
            ally.gameObject.SetActive(true);
            for (float t = 0; t < 1; t += Time.unscaledDeltaTime / (reduced ? .35f : .55f))
            {
                while (menuIsOpen?.Invoke() == true) yield return null;
                int index = reduced ? 3 : Mathf.Min(frames.Length - 1, (int)(t * frames.Length));
                ally.texture = frames[index];
                if (!shieldHeard && t >= .4f) { sound.PlayDefense(HeroOccupation.ProdigalSon); shieldHeard = true; }
                float reach = reduced ? 1f : Mathf.Sin(t * Mathf.PI);
                frame.anchoredPosition = Vector2.right * offset * (.025f + .042f * reach);
                yield return null;
            }
            frame.anchoredPosition = home;
            ally.gameObject.SetActive(false);
        }

        internal RectTransform DecoyStage=>(RectTransform)cards.transform;
        private RawImage decoyAim;
        private RawImage DecoyAim()
        {
            if(!decoyAim)
            {
                var frame=new GameObject("Decoy contact",typeof(RectTransform),typeof(CanvasGroup)).GetComponent<RectTransform>();
                frame.SetParent(DecoyStage,false);
                RpgUi.Place(frame,.37f,.47f,.46f,.725f);
                frame.GetComponent<CanvasGroup>().alpha=0;
                decoyAim=new GameObject("Aim",typeof(RectTransform),typeof(RawImage)).GetComponent<RawImage>();
                decoyAim.rectTransform.SetParent(frame,false);decoyAim.raycastTarget=false;
                RpgUi.Place(decoyAim.rectTransform,0,0,1,1);
            }
            return decoyAim;
        }

        public IEnumerator Strike(bool playerAttacks, bool blocked, bool defeated, Action onImpact,
            FearSpecial special = FearSpecial.None, CombatTechnique technique = CombatTechnique.None, int multiplier = 1,
            bool allyResponds = false, bool reduced = false, int teamSize = 0, Treasure? improvisedItem = null,
            bool stance = false, bool stanceBlocked = false, bool scanDodge = false, bool improvedCover = false, bool decoyHit=false, bool enemyDodged=false, bool dodgeAttempt=false, bool dodgeCorrect=true, bool dodgeDamaged=false, bool rangedDefense=false)
        {
            // Carry the wind-up into playback. Do not lower a drawn bow or raised
            // weapon and replay its anticipation before the actual contact frame.
            Texture heldPose = !playerAttacks && warningActive ? warningFrames[warningLast] : null;
            EndWarning();
            if (!playerAttacks && FearSpecials.IsOverhead(special)) sound.PlayOverhead(special);
            archaeologistDodgeActive=!playerAttacks&&!decoyHit&&heroOccupation==HeroOccupation.Archaeologist&&(dodgeAttempt||scanDodge||rangedDefense&&blocked);
            chapterDodgeClip=ArchaeologistEvasion.Choose(dodgeCorrect,dodgeDamaged,rangedDefense,FearSpecials.IsOverhead(special),false);
            bool fieldBlock = !archaeologistDodgeActive&&!playerAttacks && technique is (CombatTechnique.Fieldcraft or CombatTechnique.ImprovedFieldcraft);
            bool bearerDeployed = !playerAttacks && heroOccupation == HeroOccupation.ProdigalSon && allyResponds;
            bool showDefense = !decoyHit && !playerAttacks && (archaeologistDodgeActive || bearerDeployed || stance || fieldBlock || blocked && (technique == CombatTechnique.SteadyMind || technique == CombatTechnique.ShieldOfFaith));
            bool caught = !archaeologistDodgeActive&&(bearerDeployed || (stance ? stanceBlocked || fieldBlock : fieldBlock || blocked));
            if (showDefense)
            {
                raisedImprovedSlab = improvedCover || technique == CombatTechnique.ImprovedFieldcraft;
                overheadDefense = FearSpecials.IsOverhead(special);
                basicGuardPose = stance && !bearerDeployed;
                BeginDefensePose();
                var impact = onImpact;
                onImpact = () =>
                {
                    if (caught) sound.PlayDefense(heroOccupation, basicGuardPose);
                    impact();
                };
            }
            if (!playerAttacks) ClearFear();
            else CancelOverheadCue();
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
                if (showDefense && caught && UsesCoverProp) heroCenter = Mathf.InverseLerp(((RectTransform)cards.transform).rect.xMin, ((RectTransform)cards.transform).rect.xMax, cards.transform.InverseTransformPoint(CoverContactPoint()).x);
                Vector2 reach=Vector2.right*(heroCenter+.050f-pairCenter);
                ClearFear();
                if(allyResponds && !bearerDeployed)yield return ShieldAid(reduced);
                for(float t=0;t<duration;t+=Time.unscaledDeltaTime)
                {
                    while(menuIsOpen?.Invoke()==true)yield return null;
                    float phase=t/duration;
                    enemy.texture=heldPose && phase<.23f ? heldPose : enemySwing[Mathf.Min(11,Mathf.FloorToInt(phase*12))];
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
                    if (showDefense) DrawDefensePose(t, duration*.64f, reduced, caught, improvedCover || technique == CombatTechnique.ImprovedFieldcraft, scanDodge);
                    if(!landed && phase>=.64f)
                    {
                        landed=true;sound.PlayAttack(false,heroOccupation,opponent);
                        ShowImpact(hero,blocked,false);onImpact();
                        if(!blocked)hero.texture=heroHit[0];
                    }
                    yield return null;
                }
                if(!landed)onImpact();
                if (showDefense) ClearDefensePose();
                pairCard.anchorMin=homeMin;pairCard.anchorMax=homeMax;
                enemyFrame.anchoredPosition=Vector2.zero;
                slash.gameObject.SetActive(false);enemy.texture=enemyIdle;hero.texture=heroIdle;
                if(defeated){sound.PlayOutcome(false);yield return FallAndFade(hero,heroFall);}
                striking=false;yield break;
            }
            if (playerAttacks && teamSize == 3)
            {
                yield return ShieldBash(reduced);
                yield return SwordDash(reduced,null);
                enemy.texture = enemyHit[0];
                // The normal punch below delivers the combined damage on its contact frame.
            }
            else if (playerAttacks && teamSize == 2)
            {
                yield return SwordDash(reduced, onImpact, paired: true);
                slash.gameObject.SetActive(false);
                enemy.texture = enemyIdle;
                if (defeated)
                {
                    yield return PresentEnemyDefeat();
                }
                striking = false;
                yield break;
            }
            var attacker = playerAttacks ? hero : enemy;
            var defender = playerAttacks ? enemy : decoyHit ? DecoyAim() : hero;
            bool throwing = playerAttacks && heroOccupation == HeroOccupation.Archaeologist && improvisedItem.HasValue;
            if (!playerAttacks) SelectCelestialStrike(special);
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
            bool ranged = !playerAttacks && enemyIsRanged && !FearSpecials.IsOverhead(special);

            bool hasHazard = !playerAttacks && (FearSpecials.IsOverhead(special) || special is (FearSpecial.RainingArrows or FearSpecial.TwinCut or FearSpecial.Undertow or FearSpecial.BrineMist or FearSpecial.ChainSnare or FearSpecial.WaterWave or FearSpecial.CinderWave or FearSpecial.VenomThorns or FearSpecial.FrostGale or FearSpecial.StormField
                or FearSpecial.FallingDebris or FearSpecial.CinderHaste or FearSpecial.PitchMark or FearSpecial.EmberBrand));
            bool fire = technique == CombatTechnique.CallFireDown;
            bool doubleStrike = technique == CombatTechnique.DoubleStrike;
            bool heroContactAttack = playerAttacks && weaponTip != null && !fire && !throwing;
            AttackFrameTiming timing = playerAttacks ? (heroContactAttack || throwing ? EquipmentSwing : AttackFrameTiming.ForHero(heroOccupation))
                : equippedStrike ?? attackContact?.Timing ?? AttackFrameTiming.ForEnemy(opponent, activeChapter);
            float impactDelay = fire ? Mathf.Max(0f, 0.65f - timing.Impact)
                : hasHazard ? Mathf.Max(0f, (special == FearSpecial.RainingArrows ? .85f : .29f) - timing.Impact) : 0f;
            float repeatAt = doubleStrike ? timing.Impact + 0.085f : 0f;
            float impactTime = timing.Impact + impactDelay + repeatAt;
            float recovery = Mathf.Max(timing.Duration - timing.Impact, fire ? 0.54f : 0.15f);
            float swingSeconds = fire ? FireRainSeconds : Mathf.Max(impactTime + recovery, impactTime + 0.24f);
            if(archaeologistDodgeActive)swingSeconds=Mathf.Max(swingSeconds,ArchaeologistEvasion.Duration(chapterDodgeClip));
            chapterDodgeEnd=swingSeconds;
            float release = ranged ? timing.Release : Mathf.Max(0f, impactTime - 0.055f);
            float attackCueTime = casting || (playerAttacks && heroOccupation == HeroOccupation.ProdigalSon) ? impactTime : doubleStrike ? timing.Impact - 0.055f : release;
            float distance = fire || casting || throwing ? 0f : ranged || hasHazard ? 8f
                : playerAttacks && heroOccupation == HeroOccupation.Archaeologist ? 18f : 36f;
            var movingFrame = attacker.transform.parent;
            Canvas.ForceUpdateCanvases();
            attackJuice.Begin(movingFrame, defender.transform, cards.transform, uiTarget: defender);
            bool warriorSwing = opponent == BasicEnemy.Warrior && (!hasHazard || special == FearSpecial.TwinCut);
            bool contactAttack = heroContactAttack || (!playerAttacks && !ranged && !FearSpecials.IsOverhead(special) &&
                (equippedStrike.HasValue || warriorSwing || attackContact != null && !hasHazard));
            bool groundLightShield = showDefense && heroOccupation == HeroOccupation.Minister && !overheadDefense;
            bool wardContact = groundLightShield || showDefense && caught && UsesCoverProp;
            bool knightBlock = !overheadDefense && !wardContact && !playerAttacks && blocked && shieldFace != null;
            Vector3 aim = wardContact ? CoverContactPoint() : knightBlock ? shieldFace.WorldPoint(hero.rectTransform,true)
                : defender.rectTransform.TransformPoint(Vector3.up * (defender.rectTransform.rect.height * .045f));
            bool spiritStrike=playerAttacks && spiritTarget && spiritTarget.gameObject.activeInHierarchy;
            if(spiritStrike) aim=spiritTarget.position;
            Vector3 swingOrigin = movingFrame.localPosition;
            Vector3 meleeTravel = Vector3.zero;
            if (contactAttack && !reduced)
            {
                if(depthField && playerAttacks && heroCardArt.transform.GetSiblingIndex()<enemyCardArt.transform.GetSiblingIndex())
                    heroCardArt.transform.SetSiblingIndex(enemyCardArt.transform.GetSiblingIndex());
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
            bool whipStrike = heroContactAttack && heroOccupation == HeroOccupation.Archaeologist;
            if (whipStrike) meleeTravel *= .12f;
            bool attackHeard = false;
            bool impactShown = false;
            bool firstStrikeShown = false;
            double rainStart = Time.realtimeSinceStartupAsDouble;
            for (float elapsed = 0f; elapsed < swingSeconds; elapsed = fire
                ? (float)(Time.realtimeSinceStartupAsDouble-rainStart) : elapsed+Time.unscaledDeltaTime)
            {
                if(!fire)while(menuIsOpen?.Invoke()==true||Time.timeScale==0)yield return null;
                if (fire && menuIsOpen?.Invoke() == true)
                {
                    double pausedAt = Time.realtimeSinceStartupAsDouble;
                    while (menuIsOpen?.Invoke() == true) yield return null;
                    rainStart += Time.realtimeSinceStartupAsDouble-pausedAt;
                }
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
                    if(depthField && !reduced)
                    {
                        float arc=Mathf.Sin(approach*Mathf.PI);
                        movingFrame.localPosition+=Vector3.down*(arc*.032f*((RectTransform)cards.transform).rect.height);
                        float depth=spiritStrike ? BattlefieldFormation.Scale(spiritTarget.anchorMin.y+.026f) : 1;
                        float scale=Mathf.Lerp(1,depth,approach)+.04f*arc;
                        movingFrame.localScale=Vector3.one*scale;
                        if(spiritStrike)
                        {
                            Vector3 tipOffset=movingFrame.parent.InverseTransformPoint(aim)-swingOrigin-meleeTravel;
                            movingFrame.localPosition+=tipOffset*(1-scale);
                        }
                    }
                }
                else
                    attackJuice.Pose(cycle, localImpact, doubleStrike && elapsed < repeatAt ? 0.085f : recovery,
                        distance, ranged ? 0.48f : 0.32f);
                if (playerAttacks && special == FearSpecial.BorrowedFace && borrowedFace != null && elapsed < impactTime)
                    enemy.texture = borrowedFaceSwing?[DisguiseTiming.Frame(elapsed)] ?? borrowedFace;
                Texture2D idle = playerAttacks ? heroIdle : enemyIdle;
                attacker.texture = artTime < timing.Duration && attacks is { Length: > 0 }
                    ? attacks[Mathf.Min(timing.Frame(artTime), attacks.Length - 1)] ?? idle : idle;
                if(!heldPose && !reduced && artTime>=0 && artTime<.084f && timing.Frame(artTime)==0 && elapsed<impactTime)
                {
                    var loop=playerAttacks?heroGuard:foeGuard;
                    if(loop!=null)attacker.texture=loop.WindUp(artTime,attacker.texture);
                }
                if (fire && rebukePoses?.Length == 3)
                {
                    float lift = Mathf.Min(elapsed/.28f,(FireRainSeconds-elapsed)/.30f);
                    attacker.texture = rebukePoses[Mathf.Clamp(Mathf.FloorToInt(lift*3),0,2)] ?? heroIdle;
                }
                if (heldPose && elapsed < (ranged ? release : impactTime * .82f))
                    attacker.texture = heldPose;
                if (casting)
                {
                    // Present the release pose even if a slow frame spans the moment of impact.
                    float lightTime = !impactShown ? Mathf.Min(elapsed,impactTime) : elapsed;
                    int pose = timing.Frame(Mathf.Min(artTime,lightTime));
                    attacker.texture = attacks[pose];
                    aim = spiritStrike ? spiritTarget.position : defender.rectTransform.TransformPoint(Vector3.up * defender.rectTransform.rect.height * .045f);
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
                    if(!spiritStrike) movingFrame.localPosition = swingOrigin + meleeTravel;
                }
                if (whipStrike)
                {
                    float crack = !impactShown && elapsed >= impactTime ? impactTime : elapsed;
                    float extension = Mathf.Min(Mathf.InverseLerp(impactTime-.10f,impactTime,crack),
                        1-Mathf.InverseLerp(impactTime+.035f,impactTime+.15f,crack));
                    if (extension > 0) attacker.texture = attacks[5];
                    DrawExtendedWhip(aim,extension,reduced);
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
                if (showDefense) DrawDefensePose(!impactShown ? Mathf.Min(elapsed,impactTime) : elapsed, impactTime, reduced, caught, improvedCover || technique == CombatTechnique.ImprovedFieldcraft, scanDodge);
                if (ranged && elapsed >= release && elapsed < impactTime)
                {
                    projectile.gameObject.SetActive(true);
                    Vector3 bow = attackContact?.WorldPoint(attacker.rectTransform) ?? attacker.rectTransform.position;
                    projectile.rectTransform.position = Vector3.Lerp(bow, aim,
                        Mathf.InverseLerp(release, impactTime, elapsed));
                    Vector3 path = aim - bow;
                    projectile.rectTransform.localRotation = Quaternion.Euler(0f, 0f, Mathf.Atan2(path.y, path.x) * Mathf.Rad2Deg);
                }
                if (technique != CombatTechnique.None&&!archaeologistDodgeActive)
                {
                    float effectProgress = fire || doubleStrike ? elapsed / swingSeconds
                        : Mathf.Clamp01((elapsed - impactTime + 0.08f) / 0.34f);
                    if (!fieldBlock) AnimateTechnique(technique, defender.rectTransform, effectProgress, multiplier: multiplier, reduced: reduced);
                }
                if (!playerAttacks && special is (FearSpecial.RangingShot or FearSpecial.CriticalShot))
                    RenderArcherShot(special, defender.rectTransform, elapsed, impactTime, reduced);
                else if (technique == CombatTechnique.None && !hasHazard)
                    RenderEnemySpecial(special, defender.rectTransform, elapsed, impactTime, playerAttacks);
                if (hasHazard)
                    AnimateHazard(special, attacker.rectTransform, defender.rectTransform, elapsed, impactTime, reduced);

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
                        if (!enemyDodged && !fire && (!casting || blocked))
                            ShowImpact(defender, blocked, playerAttacks);
                        if (!playerAttacks && technique != CombatTechnique.None)
                            sound.PlayTechnique(technique);
                        if (allyResponds && playerAttacks) yield return SwordDash(reduced, onImpact);
                        else
                        {
                            if (allyResponds && !bearerDeployed) yield return ShieldAid(reduced);
                            onImpact();
                        }
                        Color tint = ImpactTint(technique, blocked, casting, special);
                        if (!enemyDodged && !fire) yield return attackJuice.Impact(tint, blocked ? 3f : 4f,
                            blocked ? 4f : 7f, flash: !blocked);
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
                if(enemyDodged && playerAttacks && pilferer){
                    float dodge=Mathf.Sin(Mathf.Clamp01(elapsed/swingSeconds)*Mathf.PI);
                    target.anchoredPosition=targetRest+Vector2.right*(reduced?0:target.rect.width*.09f*dodge);
                    defender.texture=reduced?enemyIdle:enemyHit[Mathf.Min(enemyHit.Length-1,(int)(elapsed/swingSeconds*enemyHit.Length))];
                    defender.color=Color.white;
                }
                yield return null;
            }

            if (!impactShown)
            {
                if (showDefense) DrawDefensePose(impactTime,impactTime,reduced,caught,improvedCover || technique == CombatTechnique.ImprovedFieldcraft,scanDodge);
                if (whipStrike)
                {
                    attacker.texture = attacks[5];
                    movingFrame.localPosition = swingOrigin + meleeTravel;
                    DrawExtendedWhip(aim,1,reduced);
                }
                if (!attackHeard)
                    sound.PlayAttack(playerAttacks, heroOccupation, opponent);
                if (casting) DrawMinisterLight(impactTime,timing,timing.Frame(impactTime),aim,reduced);
                if (!enemyDodged && !fire && (!casting || blocked))
                    ShowImpact(defender, blocked, playerAttacks);
                if (allyResponds && playerAttacks) yield return SwordDash(reduced, onImpact);
                else
                {
                    if (allyResponds && !bearerDeployed) yield return ShieldAid(reduced);
                    onImpact();
                }
                yield return attackJuice.Impact(ImpactTint(technique, blocked, casting, special), 4f, 6f, flash: !blocked);
            }

            HideExtendedWhip();
            tossedItem.gameObject.SetActive(false);
            if(depthField && contactAttack) movingFrame.localScale=Vector3.one;
            if(depthField && heroCardArt.transform.GetSiblingIndex()>enemyCardArt.transform.GetSiblingIndex())
                heroCardArt.transform.SetSiblingIndex(enemyCardArt.transform.GetSiblingIndex());
            attackJuice.FinishMotion();
            sound.StopAttack();
            techniqueEffects.gameObject.SetActive(false);
            slash.gameObject.SetActive(false);
            projectile.gameObject.SetActive(false);
            holyLight.gameObject.SetActive(false);
            hazardPieces[0].transform.parent.gameObject.SetActive(false);
            hero.texture = heroIdle;
            enemy.texture = enemyIdle;
            if (showDefense) ClearDefensePose();
            target.anchoredPosition = targetRest;
            defender.color = Color.white;
            if (defeated)
            {
                if (playerAttacks) yield return PresentEnemyDefeat();
                else { sound.PlayOutcome(false); yield return FallAndFade(defender, heroFall); }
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
            float elapsed, float impactTime, bool reduced)
        {
            bool debris = special == FearSpecial.FallingDebris;
            bool smoke = special == FearSpecial.CinderHaste;
            bool pitch = special == FearSpecial.PitchMark;
            bool wave = special == FearSpecial.CinderWave;
            bool thorns = special == FearSpecial.VenomThorns;
            var root = (RectTransform)hazardPieces[0].transform.parent;
            root.gameObject.SetActive(true);
            Vector3 end = root.InverseTransformPoint(coverBraced ? CoverContactPoint() : defender.position);
            Vector3 start = debris ? end + Vector3.up * 195f : root.InverseTransformPoint(attacker.position);
            float travel = Mathf.InverseLerp(0.11f, impactTime, elapsed);
            float scatter = Mathf.InverseLerp(impactTime, impactTime + 0.24f, elapsed);
            volleyCaption.gameObject.SetActive(special == FearSpecial.RainingArrows);
            if (special == FearSpecial.RainingArrows)
            {
                volleyCaption.rectTransform.localPosition = end + Vector3.up * 146f;
                float pulse = reduced ? 1f : .75f + .25f * Mathf.Cos(elapsed * Mathf.PI * 3f);
                volleyCaption.alpha = pulse * (1f - scatter);
            }
            float charge = Mathf.InverseLerp(0f, 0.11f, elapsed);
            for (int i = 0; i < hazardPieces.Length; i++)
            {
                var piece = hazardPieces[i];
                float angle = i * 2.39996f;
                var offset = new Vector3(Mathf.Cos(angle), Mathf.Sin(angle), 0f);
                float spread = Mathf.Lerp(15f, wave ? 68f : 42f, scatter);
                piece.rectTransform.localPosition = Vector3.Lerp(start, end, travel) + offset * spread;
                if (FearSpecials.IsOverhead(special) && special is not (FearSpecial.RainingArrows or FearSpecial.FallingDebris))
                {
                    bool bolt = special is FearSpecial.LightningStorm or FearSpecial.LightningStormII;
                    bool rain = special is FearSpecial.ChillingRain or FearSpecial.ChillingRainII;
                    bool net = special == FearSpecial.CargoNet;
                    float lane = bolt ? i / 4 - 1 : i % 5 - 2;
                    float fall = Mathf.Clamp01(travel * 1.5f - (bolt ? i / 4 : i % 3) * .12f);
                    float y = (1-fall)*210 + (bolt ? (i%4)*16 : net ? (i/5)*8 : (i%3)*9);
                    piece.rectTransform.localPosition = end + new Vector3(lane*(net ? 9 : 22) + (bolt ? (i%2)*5 : 0),y);
                    piece.rectTransform.sizeDelta = bolt || rain ? new Vector2(bolt ? 4 : 2,bolt ? 22 : 15) :
                        net ? new Vector2(2,34) : Vector2.one*(special == FearSpecial.HailOfStones ? 11 : 5);
                    piece.rectTransform.localRotation = Quaternion.Euler(0,0,net ? (i%2==0 ? 45 : -45) : bolt ? (i%2==0 ? 23 : -23) : 12);
                    Color color = bolt ? new Color(.76f,.87f,1) : rain ? Color.cyan : net ? new Color(.54f,.39f,.22f) :
                        special == FearSpecial.AshShower ? new Color(.47f,.36f,.30f) : new Color(.54f,.48f,.4f);
                    color.a = charge*(1-scatter);
                    piece.color = color;
                    continue;
                }
                if (special is FearSpecial.RainingArrows or FearSpecial.TwinCut or FearSpecial.BrineMist or FearSpecial.Undertow)
                {
                    bool arrows = special == FearSpecial.RainingArrows;
                    bool cuts = special == FearSpecial.TwinCut;
                    var front = Vector3.Lerp(start,end,travel);
                    piece.rectTransform.localPosition = arrows ? end + new Vector3((i%5-2)*24, (1-travel)*(170+i*4)-i%3*12,0)
                        : cuts ? end+new Vector3((i%2==0?1:-1)*(i*5-23),i*6-30,0)
                        : front + new Vector3(offset.x*57,offset.y*31+16*Mathf.Sin(angle+travel*8),0);
                    piece.rectTransform.sizeDelta = arrows ? new Vector2(4,32) : cuts ? new Vector2(9,30) : Vector2.one*(12+i%4*5);
                    piece.rectTransform.localRotation = Quaternion.Euler(0,0,arrows ? -20 : cuts ? (i%2==0?45:-45) : angle*60);
                    piece.color = arrows || cuts ? new Color(.98f,.80f,.51f,1-scatter) : new Color(.19f,.78f,.92f,(1-scatter)*.85f);
                    continue;
                }
                if (FearSpecials.IsDirect(special))
                {
                    float fraction=(i+1f)/hazardPieces.Length;
                    bool chain=special==FearSpecial.ChainSnare;
                    Vector3 front=Vector3.Lerp(start,end,travel);
                    if (chain)
                    {
                        piece.rectTransform.localPosition=Vector3.Lerp(start,front,fraction)+Vector3.up*(Mathf.Sin(fraction*Mathf.PI)*(1-travel)*85);
                        bool weight=i==hazardPieces.Length-1;
                        piece.rectTransform.sizeDelta=weight ? Vector2.one*30 : new Vector2(18,i%2==0 ? 6 : 10);
                        piece.rectTransform.localRotation=Quaternion.Euler(0,0,weight ? 45 : i%2*28);
                        piece.color=new Color(.70f,.58f,.48f,1-scatter);
                    }
                    else
                    {
                        float crest=Mathf.Sin(fraction*Mathf.PI);
                        piece.rectTransform.localPosition=front+new Vector3((fraction-.5f)*110,crest*53-35+scatter*30,0);
                        piece.rectTransform.sizeDelta=new Vector2(15,25+crest*41);
                        piece.rectTransform.localRotation=Quaternion.Euler(0,0,28-60*fraction);
                        piece.color=Color.Lerp(new Color(.06f,.43f,.76f,1-scatter),new Color(.73f,.96f,1,1-scatter),crest);
                    }
                    continue;
                }
                if (special == FearSpecial.StormField)
                {
                    Vector3 Node(int index)
                    {
                        float fraction = (float)index / hazardPieces.Length;
                        float bend = reduced ? 0f : Mathf.Sin(fraction * Mathf.PI) * Mathf.Sin(index * 2.37f + travel * 4f) * 24f;
                        return Vector3.Lerp(start, Vector3.Lerp(start, end, travel), fraction) + Vector3.up * bend;
                    }
                    Vector3 a = Node(i), b = Node(i + 1), segment = b - a;
                    piece.rectTransform.localPosition = (a + b) * .5f;
                    piece.rectTransform.localRotation = Quaternion.Euler(0, 0, Mathf.Atan2(segment.y, segment.x)*Mathf.Rad2Deg);
                    piece.rectTransform.sizeDelta = new Vector2(segment.magnitude + 1f, 3f);
                    piece.color = new Color(.65f,.82f,1f, charge * (1f - scatter));
                    continue;
                }
                if (special == FearSpecial.FrostGale)
                {
                    piece.rectTransform.localRotation = Quaternion.Euler(0, 0, -18f + offset.y * 12f);
                    piece.rectTransform.sizeDelta = new Vector2(18f + 8f * travel, 3f);
                    piece.color = new Color(.63f,.89f,1f,charge * (1f - scatter));
                    continue;
                }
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
            rescuingVillager=true;
            AngelicSpirit.Set(enemy,AngelicSpirit.Kind.Human);
            ClearFear();
            SetEmberMantle(false);
            SetPitchWeapon(false,false,reducedElements);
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

        internal void DrawMinisterLight(float elapsed, AttackFrameTiming timing, int pose, Vector3 target, bool reduced, RawImage caster=null)
        {
            float charge = Mathf.InverseLerp(.46f,timing.Release,elapsed);
            float fade = 1f - Mathf.InverseLerp(timing.Impact+.045f,timing.Impact+.22f,elapsed);
            holyLight.gameObject.SetActive(charge > 0 && fade > 0);
            if (!holyLight.gameObject.activeSelf) return;
            holyLight.SetAsLastSibling();
            Vector3 start = holyLight.InverseTransformPoint(fingerPositions[pose].WorldPoint((caster?caster:hero).rectTransform,true));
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

        internal void ClearMinisterLight()=>holyLight.gameObject.SetActive(false);
        internal bool MinisterLightVisible=>holyLight.gameObject.activeInHierarchy&&beamCore.rectTransform.sizeDelta.x>1&&beamCore.color.a>.8f;

        internal void ShieldHazard(FearSpecial move,RectTransform source,RectTransform shield,float elapsed,float impact,bool reduced)
        {
            hazardPieces[0].transform.parent.SetAsLastSibling();
            AnimateHazard(move,source,shield,elapsed,impact,reduced);
        }
        internal void EndShieldHazard()=>hazardPieces[0].transform.parent.gameObject.SetActive(false);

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
            Treasure.CanaWaterpot or Treasure.MannaJar or Treasure.WaterCruse or Treasure.LentilPottage => "Jar",
            Treasure.HearthCake or Treasure.CakeAndWater or Treasure.RavensBread or Treasure.FiveLoaves or Treasure.Bread => "Loaf",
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
            slash.rectTransform.position = playerAttacks && spiritTarget ? spiritTarget.position : !playerAttacks && coverBraced ? CoverContactPoint() : blocked && !playerAttacks && shieldFace != null
                ? shieldFace.WorldPoint(hero.rectTransform,true) : defender.rectTransform.position;
            slash.rectTransform.localRotation = Quaternion.Euler(0f, 0f, playerAttacks ? 30f : -30f);
            slash.color = blocked ? new Color32(111, 229, 224, 255) : new Color32(255, 224, 139, 255);
            slash.gameObject.SetActive(true);
            if (blocked && (!defensePoseActive || playerAttacks))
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
