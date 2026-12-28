using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

namespace InvisibleWars
{
    public sealed partial class BoardActors : MonoBehaviour
    {
        private AdventureRoads adventureRoads;
        private Vector3 Travel(Vector3 a, Vector3 b, float t) => adventureRoads ? adventureRoads.Between(a,b,t) : Vector3.Lerp(a,b,t);
        private readonly List<Sprite> sprites = new List<Sprite>();
        private readonly Dictionary<BoardEncounter, SpriteRenderer> markers = new Dictionary<BoardEncounter, SpriteRenderer>();
        private readonly Dictionary<BasicEnemy, Sprite> enemySprites = new Dictionary<BasicEnemy, Sprite>();
        private readonly Dictionary<BasicEnemy, Sprite[]> patrolWalks = new Dictionary<BasicEnemy, Sprite[]>();
        private SpriteRenderer heroImage,guardianMarker;
        internal void ShowGuardian(bool visible,bool spirit)
        {
            if(!heroImage)return;
            if(visible&&!guardianMarker){
                guardianMarker=new GameObject("Elior").AddComponent<SpriteRenderer>();
                guardianMarker.transform.SetParent(heroImage.transform,false);
                guardianMarker.sortingOrder=heroImage.sortingOrder-1;
                guardianMarker.sprite=CreateSprite(Resources.Load<Texture2D>("Elior/Guard_00"),.92f);
            }
            if(!guardianMarker)return;
            guardianMarker.enabled=visible&&heroImage.enabled;
            guardianMarker.flipX=heroImage.flipX;
            guardianMarker.transform.localPosition=new Vector3(heroImage.flipX?-.37f:.37f,.075f,0);
            guardianMarker.color=spirit?new Color(1,.86f,.54f,.45f):Color.white;
        }
        private Sprite heroIdle;
        private string boardGear;
        private bool DrublesMarker => boardGear?.StartsWith("Watchman")==true;
        private bool FacesRight => DrublesMarker || boardGear?.StartsWith("Selah")==true;
        internal SpriteRenderer WatchReviewMarker => heroImage;
        private Sprite[] heroWalk;
        private Transform[] spaces;
        private TMP_FontAsset levelFont;
        private Material markerMaterial;
        private MaterialPropertyBlock markerTexture;
        private SpriteRenderer[] confusionSparks;
        private Texture2D confusionStar;
        private BoardEncounters boardEncounters;
        private Sprite chariot;
        private Sprite[] chariotWalk;
        private System.Func<bool> reducedMotion;
        private SpriteRenderer campCommander;
        private readonly List<BoardEncounter> covered = new();
        private bool confused, steadyConfusion;
        private float confusionPhase;

        internal static string EnemyArtPrefix(BasicEnemy enemy) => enemy switch
        {
            BasicEnemy.Warrior => "BoardWarrior",
            BasicEnemy.Bowman => "BoardBowman",
            BasicEnemy.FalseProphet => "BoardProphet",
            BasicEnemy.FutureThug => "BoardThug",
            BasicEnemy.Firebrand or BasicEnemy.Hewer or BasicEnemy.RopeCutter or BasicEnemy.PitchBearer
                or BasicEnemy.ScaffoldWrecker or BasicEnemy.Overseer => "Board" + enemy,
            BasicEnemy.FalseGuide or BasicEnemy.CampInfiltrator or BasicEnemy.RavineAmbusher => "Board" + enemy,
            BasicEnemy.PossessedScout => "BoardRopeCutter",
            BasicEnemy.FalseMessenger => "BoardFalseGuide",
            BasicEnemy.ShepherdAmbusher => "BoardRavineAmbusher",
            BasicEnemy.ArmedInfiltrator => "BoardWarrior",
            _ => throw new System.ArgumentOutOfRangeException(nameof(enemy))
        };

        private System.Func<bool> paused;
        internal Vector3 DiscoveryPosition => new Vector3(heroImage.bounds.center.x, heroImage.bounds.max.y, heroImage.transform.position.z);
        private bool IsPaused => paused?.Invoke() == true;

        public void Initialize(Transform hero, Transform[] boardSpaces, TMP_FontAsset font,
            BoardChapter chapter = BoardChapter.Genesis, System.Func<bool> isPaused = null, System.Func<bool> reduce = null)
        {
            spaces = boardSpaces;
            paused = isPaused;
            reducedMotion = reduce;
            levelFont = font;
            var outlineShader = Resources.Load<Shader>("PrototypeArt/BoardActorOutline");
            if (outlineShader != null)
            {
                markerMaterial = new Material(outlineShader);
                markerTexture = new MaterialPropertyBlock();
            }
            heroImage = hero.gameObject.AddComponent<SpriteRenderer>();
            heroImage.sortingOrder = 8;
            if(GetComponent<AdventureRoads>())hero.gameObject.AddComponent<AdventureDepthSort>();
            if (markerMaterial != null)
                heroImage.sharedMaterial = markerMaterial;
            SetOccupation(HeroOccupation.FutureWarrior);
            if (chapter == BoardChapter.Moses)
            {
                Sprite Art(string name, float size) => CreateSprite(Resources.Load<Texture2D>("Story/Moses" + name), size);
                chariot = Art("Chariot", .72f);
                chariotWalk = System.Array.ConvertAll(PrototypeArt.ReadFrames("MosesChariotWalk", 6), frame => CreateSprite(frame, .72f));
                var guard = Art("Guard", .68f);
                var archer = Art("Archer", .68f);
                foreach (BasicEnemy enemy in System.Enum.GetValues(typeof(BasicEnemy)))
                    enemySprites[enemy] = enemy == BasicEnemy.Bowman ? archer : guard;
                campCommander = CreateMarker("Last Camp commander", Art("Commander", .96f));
                campCommander.transform.position = Position(ExodusRoute.LastCamp);
                return;
            }

            foreach (BasicEnemy enemy in System.Enum.GetValues(typeof(BasicEnemy)))
            {
                string prefix = EnemyArtPrefix(enemy);
                enemySprites.Add(enemy, CreateSprite(PrototypeArt.ReadTexture(prefix), 0.69f));
                patrolWalks.Add(enemy, System.Array.ConvertAll(PrototypeArt.ReadFrames(prefix + "Walk", 6),
                    frame => CreateSprite(frame, 0.69f)));
            }

            if (chapter == BoardChapter.Abraham)
            {
                var sign = CreateSprite(PrototypeArt.ReadTexture("DeceptionSignpost"), .78f);
                foreach (var space in new[] { BoardSpace.FirstLie, BoardSpace.SecondLie })
                {
                    var post = new GameObject("Misleading signpost at " + space).AddComponent<SpriteRenderer>();
                    post.transform.SetParent(transform, false);
                    post.sprite = sign;localLandmarks.Add((post,space));
                    post.sortingOrder = 4;
                    post.transform.position = Position(space) + new Vector3(-.28f, .11f, 0);
                }
            }
            bossChapter=chapter;
            var (_, markerName) = chapter switch
            {
                BoardChapter.Jacob => ("BriarSower", "Sower of Strife Marker"),
                BoardChapter.Joseph => ("RimeBearer", "Grief Bearer Marker"),
                BoardChapter.Abraham => ("DustWitness", "False Witness Marker"),
                BoardChapter.Noah => ("FurnaceHerald", "Cinder Herald Marker"),
                BoardChapter.Wilderness => ("StormAccuser", "Accuser Marker"),
                _ => ("EarthSentinel", "Fallen Angel Marker")
            };
            var boss = CreateMarker(markerName,
                CreateSprite(BattleStage.CelestialArt(chapter,"Idle",0), 1.49f));
            boss.transform.position = BossMarkerPosition;
            bossMarker = boss;
            restingBossSprite = boss.sprite;
            bossFlightFrames = null;
            if (chapter == BoardChapter.Jacob)
            {
                var angel = CreateMarker("Jabbok angel marker", CreateSprite(PrototypeArt.ReadTexture("BoardFallenAngel"), .77f));
                angel.color = new Color(0.80f, 0.91f, 1f);
                angel.transform.position = Position(BoardSpace.JabbokBank)+new Vector3(-.64f,-.28f,0);
                var ladder = new GameObject("Ladder Landmark").AddComponent<SpriteRenderer>();
                ladder.transform.SetParent(transform, false);
                ladder.transform.position = angel.transform.position + new Vector3(0.27f, 0.16f);
                ladder.transform.rotation = Quaternion.Euler(0f, 0f, -11f);
                ladder.sortingOrder = 6;
                ladder.sprite = CreateLadder();
                foreach(var part in angel.GetComponentsInChildren<SpriteRenderer>(true))localLandmarks.Add((part,BoardSpace.JabbokBank));
                localLandmarks.Add((ladder,BoardSpace.JabbokBank));
            }
        }

        internal IEnumerator ShowMapActivation(HeroOccupation occupation, string effect, bool reduced)
        {
            if(occupation==HeroOccupation.Archaeologist&&effect=="Dodge"){
                var neutral=heroImage.sprite;
                var frames=PrototypeArt.ReadFrames("ArchaeologistDodge/"+(boardGear??"FieldWhip")+"Sidestep",17);
                var sprites=System.Array.ConvertAll(frames,texture=>texture?CreateSprite(texture,.85f):neutral);
                try{
                    for(float elapsed=0;elapsed<.8f;){
                        if(IsPaused){yield return null;continue;}
                        if(!reduced)SetMarkerSprite(heroImage,sprites[Mathf.Min(16,(int)(elapsed*20))]);
                        yield return null;elapsed+=Time.deltaTime;
                    }
                }finally{
                    SetMarkerSprite(heroImage,neutral);
                    foreach(var sprite in sprites)if(sprite&&sprite!=neutral)Object.Destroy(sprite);
                }
                yield break;
            }
            bool rise = effect == "Resurrection";
            string prefix = occupation == HeroOccupation.FutureWarrior ? "Warrior" : PrototypeArt.HeroPrefix(occupation);
            if (boardGear != null) prefix = boardGear;
            var poses = rise ? PrototypeArt.ReadFrames(prefix + "Fall", occupation == HeroOccupation.FutureWarrior || boardGear != null ? 6 : 4) : null;
            var rising = poses == null ? null : System.Array.ConvertAll(poses, pose => CreateSprite(pose, .85f));
            var layer = new GameObject(effect).AddComponent<SpriteRenderer>();
            layer.transform.SetParent(heroImage.transform, false);
            layer.sortingOrder = heroImage.sortingOrder + 2;
            var sheet = Resources.Load<Texture2D>("AbilityEffects/" + effect);
            Sprite frame = null;
            try
            {
                if (rise && !reduced) SetMarkerSprite(heroImage, rising[rising.Length - 1] ?? heroIdle);
                if (rise)
                {
                    var beam = Sprite.Create(Texture2D.whiteTexture, new Rect(0,0,1,1), new Vector2(.5f,1f),1);
                    layer.sprite = beam;
                    layer.transform.localPosition = Vector3.up * 4;
                    layer.color = new Color(1f,.86f,.47f,.48f);
                    for (float t=0; t<1; t+=IsPaused ? 0 : Time.deltaTime * 1.8f)
                    {
                        layer.transform.localScale = new Vector3(.36f, reduced ? 4f : 4f*t, 1);
                        yield return null;
                    }
                    Destroy(beam);
                }
                layer.transform.localPosition = Vector3.up * .45f;
                layer.transform.localScale = Vector3.one;
                layer.color = Color.white;
                int previous = -1;
                for (float t=0; t<1; t+=IsPaused ? 0 : Time.deltaTime / (reduced ? .4f : rise ? 1.45f : .65f))
                {
                    int i = reduced ? 18 : Mathf.Min(29,(int)(t*30));
                    if (sheet != null && i != previous)
                    {
                        int w=sheet.width/6, h=sheet.height/5;
                        if (frame != null) Destroy(frame);
                        frame = Sprite.Create(sheet,new Rect(i%6*w,(4-i/6)*h,w,h),Vector2.one*.5f,h/1.65f);
                        layer.sprite = frame;
                        previous = i;
                    }
                    if (rise)
                    {
                        int pose = Mathf.Clamp((int)((1f - t / .68f) * rising.Length), 0, rising.Length - 1);
                        SetMarkerSprite(heroImage, reduced || t >= .68f ? heroIdle : rising[pose] ?? heroIdle);
                    }
                    yield return null;
                }
            }
            finally
            {
                SetMarkerSprite(heroImage,heroIdle);
                if (rising != null) foreach (var pose in rising) ReleaseSprite(pose);
                if (frame != null) Destroy(frame);
                Destroy(layer.gameObject);
            }
        }

        public void SetOccupation(HeroOccupation occupation, string equipment = null)
        {
            if (heroWalk != null)
            {
                ReleaseSprite(heroIdle);
                foreach (var frame in heroWalk)
                    ReleaseSprite(frame);
            }
            boardGear = occupation is HeroOccupation.FutureWarrior or HeroOccupation.Psalmist or HeroOccupation.Watchman || (occupation == HeroOccupation.ProdigalSon && equipment != "LinenWrap") ? equipment : null;
            if(occupation==HeroOccupation.Watchman&&string.IsNullOrEmpty(boardGear))boardGear="Watchman0";
            string prefix = boardGear ?? PrototypeArt.HeroPrefix(occupation);
            heroIdle = CreateSprite(PrototypeArt.ReadTexture(prefix + (boardGear == null ? "Idle" : occupation is HeroOccupation.FutureWarrior or HeroOccupation.Psalmist or HeroOccupation.Watchman ? "Guard_00" : "Attack_00")), DrublesMarker?.657f:.85f);
            var walk = PrototypeArt.ReadFrames(prefix + "Walk", DrublesMarker?16:6);
            heroWalk = System.Array.ConvertAll(walk, frame => CreateSprite(frame, DrublesMarker?.657f:.85f));
            SetMarkerSprite(heroImage, heroIdle);
            heroImage.flipX = !FacesRight;
        }

        private void ReleaseSprite(Sprite sprite)
        {
            if (sprite != null)
            {
                sprites.Remove(sprite);
                Destroy(sprite);
            }
        }

        public void Reset(BoardEncounters encounters)
        {
            if (idolBadge != null) Destroy(idolBadge.gameObject);
            idolBadge = null;
            if (idolDestination != null) idolDestination.gameObject.SetActive(false);
            ResetGrove();
            boardEncounters = encounters;
            if (campCommander != null) campCommander.gameObject.SetActive(true);
            covered.Clear();
            SetConfusion(false);
            foreach (var marker in markers.Values)
            {
                marker.gameObject.SetActive(false);
                Destroy(marker.gameObject);
            }
            markers.Clear();
            edenEnemyArt.Clear();

            SetMarkerSprite(heroImage, heroIdle);
            heroImage.flipX = !FacesRight;
            foreach (var encounter in encounters.All)
            {
                string name = encounter.IsPatrol ? $"Patrol: {encounter.Enemy}" : $"Camp: {encounter.Enemy}";
                var marker = CreateMarker(name, encounter.IsPatrol && chariot != null ? chariot : enemySprites[encounter.Enemy]);
                marker.transform.position = Position(encounter.Space);
                AddLevelBadge(marker.transform, encounter.Level, encounter.IsPatrol);
                markers.Add(encounter, marker);
            }
        }

        private readonly Dictionary<BoardEncounter, Renderer[]> edenEnemyArt = new();
        internal void SnapEdenEnemies()
        {
            foreach (var (enemy, marker) in markers)
            {
                marker.transform.position = Position(enemy.Space);
                if (enemy.Defeated) marker.gameObject.SetActive(false);
            }
            boardEncounters.EdenMoves.Clear();
        }

        private BoardRun edenObserver;
        private readonly Dictionary<BoardEncounter,BoardSpace> edenAnimating = new();

        readonly List<(SpriteRenderer icon,BoardSpace space)> localLandmarks=new();
        internal void RevealEdenActors(BoardRun run)
        {
            edenObserver = run;
            foreach(var (icon,space) in localLandmarks)icon.forceRenderingOff=!run.CanDetect(space);
            foreach(var marker in markers)
            {
                if(!edenEnemyArt.TryGetValue(marker.Key,out var art))
                    edenEnemyArt[marker.Key] = art = marker.Value.GetComponentsInChildren<Renderer>(true);
                bool visible = !marker.Key.Defeated && run.CanDetect(edenAnimating.TryGetValue(marker.Key, out var current) ? current : marker.Key.Space);
                if(run.Explores)
                {
                    var fade=marker.Value.GetComponent<EncounterVisibilityFade>()??marker.Value.gameObject.AddComponent<EncounterVisibilityFade>();
                    fade.Show(visible,IsPaused?0:Time.unscaledDeltaTime,reducedMotion?.Invoke()==true);
                }
                else foreach(var part in art) if(part != null) part.forceRenderingOff = !visible;
            }
            bool bossHidden = run.Explores ? !run.CanDetect(GrovePad) : !run.EdenSeen.Contains(GrovePad);
            foreach(var boss in new[]{campCommander,bossMarker,groveMarker,groveRam})if(boss)
            {
                if(run.Explores&&!groveAnimating)
                {
                    var fade=boss.GetComponent<EncounterVisibilityFade>()??boss.gameObject.AddComponent<EncounterVisibilityFade>();
                    fade.Show(!bossHidden,IsPaused?0:Time.unscaledDeltaTime,reducedMotion?.Invoke()==true);
                }
                else if(run.Explores) { /* Grove choreography owns its visual state. */ }
                else if(boss!=groveRam) boss.forceRenderingOff=bossHidden;
            }
            if (idolDestination && run.Idol?.NextSpace is BoardSpace next)
                idolDestination.forceRenderingOff = !run.CanDetect(next)||!run.CanDetect(run.Idol.Bearer.Space);
        }

        private SpriteRenderer idolBadge;
        private Sprite idolEmblem;
        private SpriteRenderer idolDestination;
        private TextMeshPro idolPulse;

        internal void ShowIdol(TravelingIdol idol)
        {
            if (idol?.Bearer == null || idol.Broken || idol.Bearer.Defeated || !markers.TryGetValue(idol.Bearer, out var bearer))
            {
                if (idolBadge != null) idolBadge.gameObject.SetActive(false);
                if (idolDestination != null) idolDestination.gameObject.SetActive(false);
                return;
            }
            if (idolBadge == null)
            {
                idolEmblem ??= CreateSprite(PrototypeArt.ReadTexture("AbrahamRamIdol"), .53f);
                idolBadge = new GameObject("Bearer standard").AddComponent<SpriteRenderer>();
                idolBadge.transform.SetParent(bearer.transform, false);
                edenEnemyArt.Remove(idol.Bearer);
                idolBadge.transform.localPosition = new Vector3(-.20f,.53f,0);
                idolBadge.sortingOrder = 14;
                idolBadge.sprite = idolEmblem;
            }
            idolBadge.gameObject.SetActive(true);
            idolBadge.color = idol.Standing ? Color.white : new Color(.75f,.64f,.83f,.83f);
            if (idol.NextSpace.HasValue)
            {
                if (idolDestination == null)
                {
                    idolDestination = new GameObject("Idol bearer next step").AddComponent<SpriteRenderer>();
                    idolDestination.transform.SetParent(transform,false);
                    idolDestination.sprite = idolEmblem;
                    idolDestination.sortingOrder = 7;
                    idolDestination.color = new Color(.84f,.62f,1,.68f);
                    idolDestination.transform.localScale = Vector3.one * .57f;
                }
                idolDestination.transform.position = Position(idol.NextSpace.Value) + new Vector3(.27f,-.09f,0);
            }
            if (idolDestination != null) idolDestination.gameObject.SetActive(idol.NextSpace.HasValue);
        }

        internal IEnumerator PulseIdolVisit(BoardSpace square, int amount, bool reduced)
        {
            if(edenObserver?.Explores==true&&!edenObserver.CanDetect(square))yield break;
            if (idolPulse == null)
            {
                idolPulse = new GameObject("Idol visit").AddComponent<TextMeshPro>();
                idolPulse.transform.SetParent(transform,false);
                idolPulse.font = levelFont;
                idolPulse.fontSize = 2.1f;
                idolPulse.sortingOrder = 18;
                idolPulse.alignment = TextAlignmentOptions.Center;
                idolPulse.outlineWidth = .22f;
            }
            idolPulse.gameObject.SetActive(true);
            idolPulse.text = $"+{amount} World Fear";
            for (float t=0; t<1; t+= IsPaused ? 0 : Time.unscaledDeltaTime)
            {
                idolPulse.transform.position = Position(square) + Vector3.up * (.91f + (reduced ? 0 : .18f*t));
                idolPulse.color = new Color(.88f,.65f,1,Mathf.Clamp01((1-t)*4));
                yield return null;
            }
            idolPulse.gameObject.SetActive(false);
        }

        internal void RevealScoutedLevel(BoardEncounter enemy)
        {
            if (!markers.TryGetValue(enemy, out var marker)) return;
            var badge = marker.transform.Find("Enemy Level").GetComponent<TextMeshPro>();
            badge.text = enemy.IsPatrol ? $"> L{enemy.Level}" : $"L{enemy.Level}";
        }

        private void AddLevelBadge(Transform marker, int level, bool patrol)
        {
            var backing = new GameObject("Level badge backing").AddComponent<SpriteRenderer>();
            backing.transform.SetParent(marker, false);
            backing.transform.localPosition = new Vector3(.24f, .40f);
            backing.transform.localScale = new Vector3(patrol ? .34f : .27f, .20f, 1f);
            backing.sprite = MarkerPlate();
            backing.color = patrol ? new Color32(221, 149, 88, 255) : new Color32(189, 162, 112, 255);
            backing.sortingOrder = 7;
            var badge = new GameObject("Enemy Level").AddComponent<TextMeshPro>();
            badge.transform.SetParent(marker, false);
            badge.transform.localPosition = backing.transform.localPosition;
            badge.rectTransform.sizeDelta = new Vector2(.34f, .20f);
            badge.font = levelFont;
            badge.fontSize = 1.36f;
            badge.alignment = TextAlignmentOptions.Center;
            badge.color = new Color32(255, 235, 170, 255);
            badge.outlineWidth = 0.25f;
            badge.text = level == 0 ? (patrol ? ">" : "?") : patrol ? $"> L{level}" : $"L{level}";
            badge.sortingOrder = 8;
        }

        internal void SetConfusion(bool active, bool reducedMotion = false)
        {
            confused = active;
            steadyConfusion = reducedMotion;
            confusionPhase = .37f;
            if (confusionSparks == null && active)
            {
                confusionStar = ConfusionSwirl.CreateStar();
                var star = CreateSprite(confusionStar, .24f);
                confusionSparks = new SpriteRenderer[ConfusionSwirl.SparkCount];
                for (int i = 0; i < confusionSparks.Length; i++)
                {
                    var spark = new GameObject("Hero confusion spark").AddComponent<SpriteRenderer>();
                    spark.transform.SetParent(heroImage.transform, false);
                    spark.sprite = star;
                    spark.sortingOrder = 9;
                    confusionSparks[i] = spark;
                }
            }
            if (confusionSparks != null)
                foreach (var spark in confusionSparks)
                    spark.gameObject.SetActive(active);
            UpdateConfusionArt();
        }

        private void LateUpdate(){UpdateConfusionArt();TickDarknessTravel();}

        private void UpdateConfusionArt()
        {
            if (!confused)
                return;
            if (!steadyConfusion && !IsPaused)
                confusionPhase += Time.unscaledDeltaTime * 3.7f;
            for (int i = 0; i < confusionSparks.Length; i++)
            {
                var sample = ConfusionSwirl.Sample(i, confusionPhase);
                var spark = confusionSparks[i];
                spark.transform.localPosition = new Vector2(sample.Offset.x * .22f, .72f + sample.Offset.y * .065f);
                spark.transform.localScale = Vector3.one * sample.Scale;
                spark.color = sample.Tint;
            }
        }

        internal static float MapWalkSpeed=2.4f;
        internal static float MapWalkDelta=>Time.captureDeltaTime>0?Time.captureDeltaTime:Mathf.Min(Time.unscaledDeltaTime,.05f);
        internal float WalkProgress { get; private set; }
        internal bool HeroWalking { get; private set; }
        public IEnumerator MoveHero(Vector3 destination,Vector3[] trail=null)
        {
            adventureRoads ??= GetComponent<AdventureRoads>();
            Transform actor=heroImage.transform;Vector3 from=actor.position;
            float distance=0;
            float[] lengths=null;
            if(trail!=null && trail.Length>0)
            {
                lengths=new float[trail.Length];
                for(int i=0;i<trail.Length;i++)
                    lengths[i]=distance+=Vector3.Distance(i==0?from:trail[i-1],trail[i]);
                destination=trail[trail.Length-1];
            }
            else
            {
                var previous=from;
                for(int i=1;i<=32;i++){var point=Travel(from,destination,i/32f);distance+=Vector3.Distance(previous,point);previous=point;}
            }
            Vector3 Sample(float progress)
            {
                if(lengths==null)return Travel(from,destination,progress);
                float at=progress*distance;
                int i=0;
                while(i<lengths.Length-1 && lengths[i]<at)i++;
                return Vector3.Lerp(i==0?from:trail[i-1],trail[i],Mathf.InverseLerp(i==0?0:lengths[i-1],lengths[i],at));
            }
            if(distance<.001f)yield break;
            float duration=Mathf.Max(.65f,distance/MapWalkSpeed);
            int Nearest(Vector3 p){int found=0;float best=float.MaxValue;for(int i=0;i<spaces.Length;i++){float d=(spaces[i].position-p).sqrMagnitude;if(d<best){best=d;found=i;}}return found;}
            var observer=edenObserver;
            if(adventureRoads)observer?.BeginEdenPresentationTravel((BoardSpace)Nearest(from),(BoardSpace)Nearest(destination));
            HeroWalking=true;
            try
            {
                for(float elapsed=0;elapsed<duration;elapsed+=IsPaused?0:MapWalkDelta)
                {
                    if(IsPaused){yield return null;continue;}
                    float progress=WalkProgress=elapsed/duration;actor.position=Sample(progress);
                    float heading=Sample(Mathf.Min(1,progress+.01f)).x-actor.position.x;
                    if(!DrublesMarker||Mathf.Abs(heading)>.00001f)heroImage.flipX=FacesRight!=(heading>0);
                    int frame=DrublesMarker ? (int)(progress*Mathf.Max(1,Mathf.RoundToInt(duration*1.72f))*16)%16 : (int)(elapsed*10)%heroWalk.Length;
                    SetMarkerSprite(heroImage,reducedMotion?.Invoke()==true?heroIdle:heroWalk[frame]??heroIdle);
                    if(adventureRoads)observer?.ProgressEdenPresentationTravel(progress);
                    yield return null;
                }
                actor.position=destination;WalkProgress=1;
                if(adventureRoads)observer?.ProgressEdenPresentationTravel(1);
            }
            finally
            {
                HeroWalking=false;SetMarkerSprite(heroImage,heroIdle);
                if(adventureRoads)observer?.EndEdenPresentationTravel();
            }
        }

        public IEnumerator MovePatrols()
        {
            adventureRoads ??= GetComponent<AdventureRoads>();
            // Exploration resolves all patrol decisions before playback. Animate that one
            // hour together so the hero doesn't wait for a queue of distant walkers.
            bool eden=edenObserver?.Explores==true;
            var camera=eden?Camera.main:null;
            bool InView(Vector3 a,Vector3 b)
            {
                if(!camera)return true;
                var p=camera.WorldToViewportPoint(a);
                var q=camera.WorldToViewportPoint(b);
                return Mathf.Max(p.x,q.x)>=-.12f && Mathf.Min(p.x,q.x)<=1.12f &&
                       Mathf.Max(p.y,q.y)>=-.15f && Mathf.Min(p.y,q.y)<=1.15f;
            }
            IEnumerator Patrol(BoardEncounter walker,BoardSpace[] path)
            {
                if (walker.Darkness!=null || walker.Defeated || !markers.TryGetValue(walker, out var marker)) yield break;
                bool pilferer=walker==boardEncounters.NightThief;
                if(pilferer)thiefStride??=System.Array.ConvertAll(NightPilfererArt.Frames("Run"),frame=>CreateSprite(frame,.69f));
                var idle = chariot ? chariot : pilferer?PilfererMarker:enemySprites[walker.Enemy];
                var frames = chariot ? chariotWalk : pilferer?thiefStride:patrolWalks[walker.Enemy];
                foreach (var space in path)
                {
                    var start = marker.transform.position;
                    var end = Position(space);
                    edenAnimating[walker] = space;
                    if (start!=end && InView(start,end) && (!eden || edenObserver.CanDetect(space)||(eden&&edenObserver.CanDetect((BoardSpace)System.Array.FindIndex(spaces,p=>Vector3.Distance(p.position,start)<.1f)))))
                    {
                        marker.flipX = end.x > start.x;
                        if(chariot)
                        {
                            float distance=Vector3.Distance(end,heroImage.transform.position);
                            GetComponent<ExodusSpectacle>()?.Sound("Hooves",end,Mathf.Lerp(.5f,.09f,Mathf.Clamp01(distance/7)));
                        }
                        for (float t = 0; t < 1; t += IsPaused ? 0 : MapWalkDelta * 4)
                        {
                            marker.transform.position = Travel(start, end, t);
                            if (adventureRoads) marker.flipX = Travel(start,end,Mathf.Min(1,t+.01f)).x > marker.transform.position.x;
                            SetMarkerSprite(marker, reducedMotion?.Invoke()==true ? idle : frames[(int)(t * frames.Length) % frames.Length] ?? idle);
                            yield return null;
                        }
                    }
                    if(edenObserver?.Explores==true&&!edenObserver.CanDetect(space))
                        marker.GetComponent<EncounterVisibilityFade>()?.Show(false,0,true);
                    marker.transform.position = end;
                }
                edenAnimating.Remove(walker);
                SetMarkerSprite(marker, idle);
            }
            var routes=chariot?boardEncounters.ChariotMoves:boardEncounters.EdenMoves;
            // The board reuses these route buffers while an animation can still be in progress.
            var walking = new List<IEnumerator>(routes.Count);
            foreach (var (walker, path) in routes)
                walking.Add(Patrol(walker, path.ToArray()));
            if(eden)
            {
                while(walking.Count>0)
                {
                    for(int i=walking.Count-1;i>=0;i--)
                        if(!walking[i].MoveNext())walking.RemoveAt(i);
                    if(walking.Count>0)yield return null;
                }
            }
            else foreach (var patrol in walking) yield return patrol;
            if(chariot)yield break;
            var moves = new List<(SpriteRenderer Marker, Sprite Idle, Sprite[] Walk, Vector3 Start, Vector3 End, float Duration)>();
            float totalSeconds = 0f;
            foreach (var (encounter, marker) in markers)
            {
                if (encounter.Defeated)
                {
                    marker.gameObject.SetActive(false);
                    continue;
                }
                if (encounter.IsPatrol && !encounter.Defeated && !marker.name.StartsWith("Patrol:"))
                {
                    marker.name = $"Patrol: {encounter.Enemy}";
                    marker.transform.Find("Enemy Level").GetComponent<TextMeshPro>().text = encounter.HasProfile ? $"> L{encounter.Level}" : ">";
                    marker.transform.Find("Encounter ground marker").GetComponent<SpriteRenderer>().color = new Color32(255, 186, 117, 255);
                }

                Vector3 destination = Position(encounter.Space);
                if ((encounter.IsPatrol || encounter == boardEncounters.NightThief) && !encounter.Defeated && marker.transform.position != destination)
                {
                    Vector3 start = marker.transform.position;
                    if(eden && (!InView(start,destination) || !edenObserver.CanDetect(encounter.Space) &&
                        !edenObserver.CanDetect((BoardSpace)System.Array.FindIndex(spaces,p=>Vector3.Distance(p.position,start)<.1f))))
                    {
                        marker.transform.position=destination;
                        continue;
                    }
                    float duration = Mathf.Clamp(Vector3.Distance(start, destination) / 8f, 0.38f, 1.15f);
                    if (!Mathf.Approximately(start.x, destination.x))
                        marker.flipX = destination.x > start.x;
                    if(encounter==boardEncounters.NightThief){
                        thiefStride??=System.Array.ConvertAll(NightPilfererArt.Frames("Run"),frame=>CreateSprite(frame,.69f));
                        duration=Mathf.Clamp(Vector3.Distance(start,destination)/14f,.20f,.65f);
                        moves.Add((marker,PilfererMarker,thiefStride,start,destination,duration));
                    }
                    else moves.Add((marker, enemySprites[encounter.Enemy], patrolWalks[encounter.Enemy], start, destination, duration));
                    totalSeconds = Mathf.Max(totalSeconds, duration);
                }
            }

            if (moves.Count == 0)
                yield break;

            for (float elapsed = 0f; elapsed < totalSeconds; elapsed += IsPaused ? 0f : Time.unscaledDeltaTime)
            {
                if (IsPaused) { yield return null; continue; }
                foreach (var (marker, idle, walk, start, end, duration) in moves)
                {
                    float progress = Mathf.Clamp01(elapsed / duration);
                    marker.transform.position = Travel(start, end, progress);
                    SetMarkerSprite(marker, progress < 1f ? walk[(int)(elapsed * 14f) % walk.Length] ?? idle : idle);
                }
                yield return null;
            }
            foreach (var (marker, idle, _, _, end, _) in moves)
            {
                marker.transform.position = end;
                SetMarkerSprite(marker, idle);
            }
        }

        internal IEnumerator KickAltar(BoardEncounter patrol, BoardCampsite site, bool reduced)
        {
            if (!markers.TryGetValue(patrol, out var marker)) yield break;
            var origin = marker.transform.position;
            var rotation = marker.transform.localRotation;
            bool facing = marker.flipX;
            float side = site.AltarPosition.x >= origin.x ? 1f : -1f;
            marker.flipX = side > 0;
            try
            {
                for (float t = 0; t < 1f; t += IsPaused ? 0 : Time.unscaledDeltaTime / .75f)
                {
                    if (!reduced)
                    {
                        float strike = t < .40f ? Mathf.InverseLerp(.15f,.40f,t) : 1f - Mathf.InverseLerp(.40f,.90f,t);
                        float windup = Mathf.Sin(Mathf.PI * Mathf.Clamp01(t / .25f));
                        marker.transform.position = origin + new Vector3(side * (.26f * strike - .09f * windup), .05f * strike, 0);
                        marker.transform.localRotation = rotation * Quaternion.Euler(0,0,side * (10f * strike - 8f * windup));
                        if (patrolWalks.TryGetValue(patrol.Enemy, out var walk))
                            SetMarkerSprite(marker, walk[t < .25f ? 1 : t < .62f ? 3 : 5] ?? enemySprites[patrol.Enemy]);
                    }
                    site.ScatterStones(Mathf.InverseLerp(.4f,1f,t), side, reduced);
                    yield return null;
                }
            }
            finally
            {
                marker.transform.position = origin;
                marker.transform.localRotation = rotation;
                marker.flipX = facing;
                SetMarkerSprite(marker, chariot != null ? chariot : enemySprites[patrol.Enemy]);
            }
        }

        internal void ClearLastCamp() => campCommander.gameObject.SetActive(false);

        internal IEnumerator TakeVolleyCover(BoardEncounters encounters, List<BoardSpace> targets, bool reduced)
        {
            foreach (var encounter in encounters.All)
                if (!encounter.Defeated && targets.Contains(encounter.Space) && markers.ContainsKey(encounter))
                    covered.Add(encounter);
            for (float t = 0; t < 1; t += IsPaused ? 0 : Time.deltaTime * 2.8f)
            {
                foreach (var encounter in covered)
                {
                    var marker = markers[encounter];
                    float dodge = Mathf.SmoothStep(0, 1, t);
                    float hop = reduced ? 0 : Mathf.Sin(t * Mathf.PI) * .19f;
                    var offset = new Vector3(reduced ? 0 : dodge * .42f, hop + dodge * .1f);
                    marker.transform.position = Position(encounter.Space) + offset;
                    marker.color = new Color(1, 1, 1, 1 - dodge);
                }
                yield return null;
            }
            foreach (var encounter in covered) markers[encounter].gameObject.SetActive(false);
        }

        internal void RestoreVolleyCover()
        {
            foreach (var encounter in covered)
                if (!encounter.Defeated && markers.TryGetValue(encounter, out var marker))
                {
                    marker.transform.position = Position(encounter.Space);
                    marker.color = Color.white;
                    marker.gameObject.SetActive(true);
                }
            covered.Clear();
        }

        public void Remove(BoardEncounter encounter)
        {
            if (encounter != null && markers.TryGetValue(encounter, out var marker))
                marker.gameObject.SetActive(false);
        }

        private Vector3 Position(BoardSpace space) =>
            spaces[(int)space].position;

        private SpriteRenderer CreateMarker(string label, Sprite sprite)
        {
            var marker = new GameObject(label).AddComponent<SpriteRenderer>();
            marker.transform.SetParent(transform, false);
            marker.sortingOrder = 6;
            if(GetComponent<AdventureRoads>())marker.gameObject.AddComponent<AdventureDepthSort>();
            if (markerMaterial != null)
                marker.sharedMaterial = markerMaterial;
            SetMarkerSprite(marker, sprite);
            var plate = new GameObject("Encounter ground marker").AddComponent<SpriteRenderer>();
            plate.transform.SetParent(marker.transform, false);
            plate.transform.localPosition = new Vector3(0f, 0.025f, 0f);
            plate.transform.localScale = new Vector3(.37f, .16f, 1f);
            plate.sprite = MarkerPlate();
            plate.color = label.StartsWith("Patrol:") ? new Color32(255, 186, 117, 255) : new Color32(228, 213, 169, 225);
            plate.sortingOrder = 5;
            return marker;
        }

        private void SetMarkerSprite(SpriteRenderer marker, Sprite sprite)
        {
            if (marker.sprite == sprite)
                return;
            marker.sprite = sprite;
            if (markerMaterial != null && sprite != null)
            {
                markerTexture.SetTexture("_MainTex", sprite.texture);
                marker.SetPropertyBlock(markerTexture);
            }
        }

        private Sprite markerPlate;
        private Texture2D markerPlateTexture;
        private Texture2D ladderTexture;

        private Sprite CreateLadder()
        {
            const int width = 12;
            const int height = 22;
            ladderTexture = new Texture2D(width, height, TextureFormat.RGBA32, false) { filterMode = FilterMode.Point };
            for (int y = 0; y < height; y++)
            for (int x = 0; x < width; x++)
            {
                bool rail = x is 2 or 3 or 8 or 9;
                bool rung = x >= 2 && x <= 9 && y >= 3 && y <= 19 && y % 5 is 0 or 1;
                bool highlight = x is 2 or 8 || (rung && y % 5 == 1);
                ladderTexture.SetPixel(x, y, rail || rung
                    ? highlight ? new Color32(239, 210, 149, 255) : new Color32(128, 91, 56, 255)
                    : Color.clear);
            }
            ladderTexture.Apply();
            return CreateSprite(ladderTexture, 0.55f);
        }

        private Sprite MarkerPlate()
        {
            if (markerPlate != null)
                return markerPlate;
            const int size = 32;
            markerPlateTexture = new Texture2D(size, size, TextureFormat.RGBA32, false) { filterMode = FilterMode.Point };
            for (int y = 0; y < size; y++)
            for (int x = 0; x < size; x++)
            {
                float distance = (new Vector2(x + 0.5f, y + 0.5f) - Vector2.one * size / 2f).magnitude;
                markerPlateTexture.SetPixel(x, y, distance > 15 ? Color.clear :
                    distance > 11 ? Color.white : new Color32(45, 27, 32, 240));
            }
            markerPlateTexture.Apply();
            markerPlate = Sprite.Create(markerPlateTexture, new Rect(0, 0, size, size), Vector2.one * 0.5f, size);
            sprites.Add(markerPlate);
            return markerPlate;
        }

        private Sprite CreateSprite(Texture2D texture, float height)
        {
            if (texture == null)
                return null;

            var sprite = Sprite.Create(texture, new Rect(0, 0, texture.width, texture.height),
                new Vector2(0.50f, height==.657f?.20f:.17f), texture.height / height, 0, SpriteMeshType.FullRect);
            sprites.Add(sprite);
            return sprite;
        }

        private void OnDestroy()
        {
            foreach (var sprite in sprites)
                Destroy(sprite);
            if (markerMaterial != null)
                Destroy(markerMaterial);
            if (markerPlateTexture != null)
                Destroy(markerPlateTexture);
            if (ladderTexture != null)
                Destroy(ladderTexture);
            if (confusionStar != null)
                Destroy(confusionStar);
        }
    }
}
