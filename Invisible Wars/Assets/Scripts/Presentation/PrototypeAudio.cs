using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace InvisibleWars
{
    public sealed partial class PrototypeAudio : MonoBehaviour
    {
        private const float TravelVolume = 0.32f;
        private const float CombatVolume = 0.28f;
        private const float CrossfadeSeconds = 0.6f;
        private const float OutcomeVolume = 0.44f;
        private const float HymnBreakSeconds = 1.5f;
        private const string VolumeKey = "MusicVolume";
        private const string MuteKey = "MusicMuted";

        private AudioSource travel;
        private AudioSource boardHymn;
        private AudioSource neboRefrain;
        private AudioSource introMusic;
        private AudioSource introCue;
        private AudioSource combat;
        private AudioSource effects;
        private AudioSource attack;
        private AudioSource outcome;
        private AudioSource dice;
        private AudioClip battleLoop;
        private AudioClip bossLoop;
        private AudioClip timerTick;
        private AudioClip cheapShotLaugh;
        private AudioClip fearCharge;
        private AudioClip encounterCue;
        private AudioClip bossEncounterCue;
        private AudioClip treasureTrumpet, discoveryChime;

        internal void PlayDiscovery()
        {
            if (MusicMuted) return;
            if (!discoveryChime)
            {
                const int rate = 24000;
                var samples = new float[rate * 3 / 4];
                for (int i = 0; i < samples.Length; i++)
                {
                    float t = (float)i / rate;
                    samples[i] = Bell(t, 784f) + .8f * Bell(t - .10f, 1174.66f);
                }
                discoveryChime = AudioClip.Create("Discovery chime", samples.Length, 1, rate, false);
                discoveryChime.SetData(samples, 0);
            }
            Play(discoveryChime, .48f * MusicVolume);
        }

        private static float Bell(float t, float frequency)
        {
            if (t < 0) return 0;
            float phase = t * frequency * 2f * Mathf.PI;
            return .48f * Mathf.Clamp01(t / .005f) * Mathf.Exp(-9f * t) *
                (Mathf.Sin(phase) + .15f * Mathf.Sin(phase * 2.01f));
        }
        private readonly Dictionary<CombatTechnique, AudioClip> techniqueClips = new Dictionary<CombatTechnique, AudioClip>();
        private AudioClip sword;
        private AudioClip staff;
        private AudioClip brawlerImpact;
        private AudioClip whip;
        private AudioClip lightning;
        private AudioClip bow;
        private AudioClip heavy;
        private AudioClip guard;
        private AudioClip victory;
        private AudioClip defeat;
        private AudioClip diceRattle;
        private AudioClip diceBounce;
        private AudioClip diceSettle;
        private Coroutine fade;
        private bool inCombat;
        private bool outcomePlayed;

        private float travelMix;
        private float combatMix;
        private bool boardMap;
        private bool hymnStarted;
        private bool hymnPaused;
        private float hymnBreak;
        private bool introActive;
        private bool introArrived;
        private float introMix;
        private float introBed = 1f;

        public float MusicVolume { get; private set; }
        public bool MusicMuted { get; private set; }

        public void Initialize(BoardChapter chapter = BoardChapter.Genesis)
        {
            MusicVolume = Mathf.Clamp01(PlayerPrefs.GetFloat(VolumeKey, 1f));
            MusicMuted = PlayerPrefs.GetInt(MuteKey, 0) != 0;
            travel = CreateSource("Travel Music");
            combat = CreateSource("Battle Music");
            effects = CreateSource("Gameplay Sound Effects");
            attack = CreateSource("Battle Attack Sound");
            attack.volume = 0.46f;
            outcome = CreateSource("Battle Outcome Music");
            dice = CreateSource("Dice Sound Effects");
            StartCoroutine(selahScore.Load(System.IO.Path.Combine(Application.streamingAssetsPath,"SelahAudio")));
            travelMix = TravelVolume;
            if (chapter == BoardChapter.Genesis)
            {
                introMusic = CreateSource("Intro Music");
                introMusic.clip = Load("TheFirstGate");
                introMusic.loop = true;
                introCue = CreateSource("Intro Story Cues");
            }

            christmasMusic = IsChristmasMusicDate(System.DateTime.Now);
            var hymn = LoadBoardHymn(christmasMusic);
            if (hymn != null)
            {
                boardHymn = CreateSource("Board Hymn");
                boardHymn.clip = hymn;
                boardHymn.volume = 0f;
            }
            StartLoop(travel, "BoardTravel", MusicMuted ? 0f : TravelVolume * MusicVolume);
            StartLoop(combat, "BattleAction", 0f);
            battleLoop = combat.clip;
            bossLoop = Load("BossAssault");
            ApplyMusicVolume();

            timerTick = Load("TimerTick");
            fearCharge = Load("FearCharge");
            encounterCue = Load("EncounterCue");
            bossEncounterCue = Load("BossEncounterCue");
            foreach (CombatTechnique technique in System.Enum.GetValues(typeof(CombatTechnique)))
            {
                if (technique != CombatTechnique.None)
                    techniqueClips[technique] = Load(technique.ToString());
            }
            sword = Load("SwordSwing");
            staff = Load("StaffSwing");
            brawlerImpact = Load("BrawlerImpact");
            whip = Load("WhipCrack");
            lightning = Load("BibleLightning");
            bow = Load("BowShot");
            heavy = Load("HeavySwing");
            guard = Load("GuardImpact");
            victory = Load("BattleVictory");
            defeat = Load("BattleDefeat");
            diceRattle = Load("DiceRattle");
            diceBounce = Load("DiceBounce");
            diceSettle = Load("DiceSettle");
        }


        private bool christmasMusic;
        private double nextCalendarCheck;

        internal static bool IsChristmasMusicDate(System.DateTime localDate) =>
            localDate.Month == 12 && localDate.Day >= 15;

        private static readonly string[] BoardSongs =
        {
            "GenesisPowerInTheBlood", "NoahEternalFatherStrongToSave", "AbrahamStandingOnThePromises",
            "JacobNearerMyGodToThee", "JosephGreatIsThyFaithfulness", "MosesTellItToJesus",
            "WildernessStormyBanks", "WildernessNeboRefrain", "GodOfOurFathers", "BeThouMyVision",
            "AbideWithMe", "WhereHeLeadsMe", "JustAsIAm"
        };
        private static readonly string[] ChristmasSongs =
        {
            "ChristmasJoy", "ChristmasManger", "ChristmasFaithful", "ChristmasSilentNight",
            "ChristmasNoel", "ChristmasKings", "ChristmasDeck"
        };
        private readonly System.Random soundtrackRandom = new System.Random();
        private readonly List<string> remainingSongs = new List<string>();
        private string lastSong;

        private AudioClip LoadBoardHymn(bool christmas)
        {
            if (remainingSongs.Count == 0)
                remainingSongs.AddRange(christmas ? ChristmasSongs : BoardSongs);
            while (remainingSongs.Count > 0)
            {
                int index = soundtrackRandom.Next(remainingSongs.Count);
                if (remainingSongs.Count > 1 && remainingSongs[index] == lastSong)
                    index = (index + 1) % remainingSongs.Count;
                string song = remainingSongs[index];
                remainingSongs.RemoveAt(index);
                var clip = Load(song);
                if (clip == null) continue;
                lastSong = song;
                return clip;
            }
            return null;
        }

        private void UpdateSeason(System.DateTime localDate)
        {
            bool christmas = IsChristmasMusicDate(localDate);
            if (boardHymn == null || christmas == christmasMusic) return;
            remainingSongs.Clear();
            christmasMusic = christmas;
            boardHymn.Stop();
            boardHymn.clip = LoadBoardHymn(christmas);
            hymnStarted = hymnPaused = false;
            hymnBreak = 0f;
        }

        public void SetCombat(bool active, bool boss = false, bool seaSpirit = false)
        {
            if (inCombat == active)
                return;

            inCombat = active;
            if (active)
            {
                outcome.Stop();
                outcomePlayed = false;
                var loop = seaSpirit ? Resources.Load<AudioClip>("PrototypeAudio/ThreeWaters") : boss && bossLoop != null ? bossLoop : battleLoop;
                if (combat.clip != loop)
                {
                    combat.Stop();
                    combat.clip = loop;
                    combatMix = 0f;
                    ApplyMusicVolume();
                    if (loop != null)
                        combat.Play();
                }
            }
            else
                StopAttack();
            SetMix(active ? 0f : TravelVolume, active ? CombatVolume : 0f, !active && outcome.isPlaying);
        }

        public void SetMusicVolume(float value)
        {
            MusicVolume = Mathf.Clamp01(value);
            PlayerPrefs.SetFloat(VolumeKey, MusicVolume);
            ApplyMusicVolume();
        }

        public void SetMusicMuted(bool muted)
        {
            MusicMuted = muted;
            PlayerPrefs.SetInt(MuteKey, muted ? 1 : 0);
            ApplyMusicVolume();
        }

        private AudioSource idolMusic, idolBell;
        private bool idolActive;
        private float idolMix;

        internal void SetIdolMusic(bool active)
        {
            if (idolActive == active) return;
            idolActive = active;
            if (active && idolMusic == null)
            {
                idolMusic = CreateSource("Idol procession");
                idolMusic.clip = Load("BearerLament");
                idolMusic.loop = true;
                idolBell = CreateSource("Idol bronze bell");
                idolBell.clip = Load("IdolBronzeBell");
            }
            ApplyMusicVolume();
            if (active && !idolMusic.isPlaying) idolMusic.Play();
            if (!active && idolBell != null) idolBell.Stop();
        }

        internal void TollIdolBell()
        {
            if (idolBell != null) idolBell.Play();
        }

        private bool seaAmbience;

        private bool breadActive;
        internal void SetBreadMix(bool active)
        {
            breadActive = active;
            ApplyMusicVolume();
        }

        private bool neboFarewell;

        internal void SetNeboFarewell(bool active)
        {
            neboFarewell = active;
            if (neboRefrain != null) neboRefrain.Stop();
            ApplyMusicVolume();
        }

        internal void PlayNeboRefrain()
        {
            if (neboRefrain == null)
            {
                neboRefrain = CreateSource("Mount Nebo farewell");
                neboRefrain.clip = Load("WildernessNeboRefrain");
                neboRefrain.loop = true;
            }
            ApplyMusicVolume();
            if (!neboRefrain.isPlaying) neboRefrain.Play();
        }

        public void SetBoardMap(bool onMap, bool sea = false)
        {
            bool useHymn = onMap && boardHymn != null;
            if (boardMap == useHymn && seaAmbience == sea)
                return;
            seaAmbience = sea;
            boardMap = useHymn;
            ApplyMusicVolume();
        }

        public void SetIntroStory(bool active)
        {
            if (introMusic == null || introMusic.clip == null || introActive == active)
                return;

            introActive = active;
            if (active)
            {
                introArrived = false;
                introBed = 1f;
                introMusic.Play();
            }
            ApplyMusicVolume();
        }

        public void PlayIntroSceneCue(string scene)
        {
            if (!introActive)
                return;

            var cue = scene switch
            {
                "Threshold" => "IntroGate",
                "InterferenceRevised" => "IntroInterference",
                "FirstGarden" => "IntroArrival",
                _ => null
            };
            if (cue == null)
                return;

            introArrived = scene == "FirstGarden";
            introCue.Stop();
            introCue.clip = Load(cue);
            if (introCue.clip != null)
                introCue.Play();
        }

        private float cinematicMusicGain=1;
        internal void SetCinematicMusicGain(float gain){cinematicMusicGain=Mathf.Clamp01(gain);ApplyMusicVolume();}
        private void ApplyMusicVolume()
        {
            float master = MusicMuted || breadActive ? 0f : MusicVolume*cinematicMusicGain;
            float travelLevel = travelMix * master * (1f - introMix);
            // Keep the same procession source running through encounter transitions.
            float idolLevel=TravelVolume*master*(1f-introMix);
            if (idolMusic != null) idolMusic.volume = boardMap || inCombat ? idolLevel * idolMix * (inCombat?performanceGain:1) : 0f;
            if (idolBell != null) idolBell.volume = master * .53f;
            if(neboRefrain!=null)neboRefrain.volume=.24f*master;
            travel.volume = boardMap || seaAmbience || neboFarewell ? 0f : travelLevel;
            combat.volume = combatMix * master * (1f-idolMix) * performanceGain;
            outcome.volume = OutcomeVolume * master;
            if (boardHymn != null)
                boardHymn.volume = boardMap && !neboFarewell ? travelLevel * (1f - idolMix) : 0f;
            if (introMusic != null)
            {
                introMusic.volume = 0.36f * introBed * introMix * master;
                introCue.volume = 0.45f * introMix * master;
            }
        }

        private void Update()
        {
            MixPerformances();
            double now = Time.realtimeSinceStartupAsDouble;
            if (now >= nextCalendarCheck)
            {
                nextCalendarCheck = now + 1;
                UpdateSeason(System.DateTime.Now);
            }
            float target = idolActive ? 1f : 0f;
            if (idolMix != target)
            {
                idolMix = Mathf.MoveTowards(idolMix, target, Time.unscaledDeltaTime / .9f);
                ApplyMusicVolume();
                if (idolMix == 0 && idolMusic != null) idolMusic.Stop();
            }
            if (introActive || introMix > 0f)
            {
                introMix = Mathf.MoveTowards(introMix, introActive ? 1f : 0f, Time.unscaledDeltaTime / CrossfadeSeconds);
                introBed = Mathf.MoveTowards(introBed, introArrived ? 0.32f : 1f, Time.unscaledDeltaTime / 1.6f);
                ApplyMusicVolume();
                if (!introActive && introMix == 0f)
                {
                    introMusic.Stop();
                    introCue.Stop();
                }
            }
            if (boardHymn == null)
                return;
            if (!boardMap || inCombat || outcome.isPlaying)
            {
                if (boardHymn.isPlaying)
                {
                    boardHymn.Pause();
                    hymnPaused = true;
                }
                return;
            }

            if (hymnPaused)
            {
                boardHymn.UnPause();
                hymnPaused = false;
                return;
            }

            if (hymnBreak > 0f)
            {
                hymnBreak = Mathf.Max(0f, hymnBreak - Time.unscaledDeltaTime);
                if (hymnBreak > 0f)
                    return;
            }

            if (!hymnStarted)
            {
                hymnStarted = true;
                boardHymn.loop = false;
                boardHymn.Play();
                return;
            }

            if (!boardHymn.isPlaying)
            {
                hymnStarted = false;
                boardHymn.clip = LoadBoardHymn(christmasMusic);
                hymnBreak = HymnBreakSeconds;
                return;
            }


        }

        public void PlayOutcome(bool won)
        {
            if (!inCombat || outcomePlayed)
                return;
            var clip = won ? victory : defeat;
            if (clip == null)
                return;
            outcomePlayed = true;
            outcome.clip = clip;
            outcome.Play();
            SetMix(0f, 0f, false, 0.16f);
        }

        public void PlayDiceRoll() => Play(dice, diceRattle, 0.23f);

        public void PlayDiceBounce(int contact) => Play(dice, diceBounce, contact == 1 ? 0.33f : 0.21f);

        public void PlayDiceSettle() => Play(dice, diceSettle, 0.32f);

        public void PlayTimerTick() => Play(timerTick, 0.16f);

        private AudioClip thunder,rumble;
        internal void SerpentSound(string clip)=>Play(Resources.Load<AudioClip>("Serpent/"+clip),.66f);
        internal void BrimstoneSound(bool success)
        {
            if(success)Play(thunder??=Resources.Load<AudioClip>("Brimstone/Thunder"),.68f);
            else Play(rumble??=Resources.Load<AudioClip>("Brimstone/Rumble"),.53f);
        }
        public void PlayTechnique(CombatTechnique technique, bool casting = false)
        {
            if (techniqueClips.TryGetValue(technique, out var clip))
                Play(clip, casting ? 0.23f : 0.46f);
        }

        public void PlayTreasureTrumpet()
        {
            if (treasureTrumpet == null)
            {
                const int rate = 24000;
                float[] notes = { 392f, 523.25f, 659.25f, 784f };
                float[] samples = new float[rate];
                int start = 0;
                for (int n = 0; n < notes.Length; n++)
                {
                    int length = Mathf.RoundToInt(rate * (n == notes.Length - 1 ? .40f : .16f));
                    for (int i = 0; i < length; i++)
                    {
                        float t = (float)i / rate;
                        float angle = 2 * Mathf.PI * notes[n] * t;
                        float envelope = Mathf.Clamp01(i / 310f) * Mathf.Clamp01((length - i) / 1450f);
                        samples[start + i] = envelope * .48f * (Mathf.Sin(angle) + .32f * Mathf.Sin(2 * angle)
                            + .21f * Mathf.Sin(3 * angle) + .09f * Mathf.Sin(5 * angle));
                    }
                    start += length + 300;
                }
                treasureTrumpet = AudioClip.Create("Gideon’s trumpet", samples.Length, 1, rate, false);
                treasureTrumpet.SetData(samples, 0);
            }
            Play(treasureTrumpet, .55f);
        }

        public void PlayCheapShotLaugh()
        {
            if (cheapShotLaugh == null)
            {
                const int rate = 22050;
                float[] samples = new float[rate * 3 / 5];
                float phase = 0;
                for (int i = 0; i < samples.Length; i++)
                {
                    float t = (float)i / rate;
                    float syllable = t % .2f / .2f;
                    phase += 2 * Mathf.PI * (210 - 60 * t + 66 * Mathf.Sin(syllable * Mathf.PI)) / rate;
                    float envelope = Mathf.Sin(Mathf.PI * syllable);
                    samples[i] = .36f * envelope * envelope * (Mathf.Sin(phase) + .3f * Mathf.Sin(phase*3) + .22f*Mathf.Sin(phase*5));
                }
                cheapShotLaugh = AudioClip.Create("Cheap Shot chuckle", samples.Length, 1, rate, false);
                cheapShotLaugh.SetData(samples,0);
            }
            Play(cheapShotLaugh,.44f);
        }

        private static readonly AudioClip[] weatherCues = new AudioClip[5];
        internal void PlayWeather(int kind)
        {
            if (!weatherCues[kind])
            {
                const int rate = 22050;
                var data = new float[rate];
                var random = new System.Random(741 + kind);
                float noise = 0;
                for (int i=0;i<data.Length;i++)
                {
                    float t=i/(float)rate;
                    noise = .85f*noise + .15f*((float)random.NextDouble()*2-1);
                    float wave = kind switch {
                        1 => noise*2 + .2f*Mathf.Sin(2*Mathf.PI*(65*t+12*t*t)),
                        2 => Bell(t,940)+.5f*Bell(t-.12f,1390),
                        3 => noise+Mathf.Sin(2*Mathf.PI*(155*t-62*t*t))*Mathf.Exp(-9*t),
                        _ => Bell(t,480)+.5f*Bell(t-.1f,720) };
                    data[i]=.45f*wave*Mathf.Min(1,t*40)*Mathf.Exp(-3*t)*(1-t);
                }
                var clip=AudioClip.Create("Weather cue "+kind,data.Length,1,rate,false);
                clip.SetData(data,0); weatherCues[kind]=clip;
            }
            Play(weatherCues[kind],.55f);
        }

        internal void PlayCreature(string creature,string cue)=>Play(Resources.Load<AudioClip>("DarknessAudio/"+creature+cue),cue=="Roar"?.62f:.48f);
        internal void PlayChorus() => Play(Resources.Load<AudioClip>("Siege/Chorus"), .62f);
        private AudioClip companionStun;
        internal void PlayCompanionStun()=>Play(companionStun??=Load("CompanionStun"),.68f);
        internal void PlayFlurryHit(bool finish)=>Play(finish?Load("FlurryFinish"):brawlerImpact,finish?.90f:.66f);
        internal void PlayLegendary(string cue)=>Play(Load(cue),cue.StartsWith("Spear")?.32f:.68f);
        internal void PlayCleave(int phase)=>Play(Load(phase switch{0=>"CleavePlant",1=>"CleaveWhistle",2=>"CleaveCrack",3=>"CleaveImpact",_=>"CleaveDecay"}),phase==0?.42f:phase==2?.42f:.34f);
        internal void PlayDodgeFoley(bool roll)=>Play(Load(roll?"DodgeCloth":"DodgeScuff"),.52f);
        internal void PlayFlurryWindup()=>Play(Load("FlurryRise"),.28f);
        internal void PlayRoarChallenge(int beat,bool ground=false)=>Play(Load(ground?"RoarGround":"RoarChallenge"),.35f+.15f*beat);
        internal void PlayProvokingRoar()=>Play(Load("ProvokingRoar"),.78f);
        public void PlayFearCharge() => Play(fearCharge, 0.38f);

        public void PlayEncounter(bool boss) => Play(boss ? bossEncounterCue : encounterCue, boss ? .56f : .48f);

        public void PlayAttack(bool playerAttacks, HeroOccupation hero, BasicEnemy? enemy)
        {
            if(playerAttacks&&hero==HeroOccupation.Psalmist)return;
            if (playerAttacks && hero == HeroOccupation.ProdigalSon)
            {
                Play(brawlerImpact,.78f);
                return;
            }
            var clip = playerAttacks ? hero switch
            {
                HeroOccupation.BibleScholar => staff,
                HeroOccupation.Archaeologist => whip,
                HeroOccupation.Minister => lightning,
                _ => sword
            } : enemy switch
            {
                BasicEnemy.Warrior => sword,
                BasicEnemy.Bowman => bow,
                BasicEnemy.FalseProphet => staff,
                _ => heavy
            };
            attack.clip = clip;
            if (clip != null)
                attack.Play();
        }

        public void StopAttack() => attack.Stop();

        private readonly Dictionary<HeroOccupation, AudioClip> defenseClips = new();
        internal void PlayOverhead(FearSpecial special)
        {
            string clip = special switch
            {
                FearSpecial.LightningStorm or FearSpecial.LightningStormII => "SkyThunder",
                FearSpecial.ChillingRain or FearSpecial.ChillingRainII => "SkyRain",
                FearSpecial.HailOfStones or FearSpecial.FallingDebris => "SkyStones",
                FearSpecial.CargoNet => "SkyNet",
                FearSpecial.AshShower => "SkyAsh",
                _ => null
            };
            if (clip != null) Play(Load(clip), .55f);
        }

        private AudioClip staffBlock, bracedBlock;
        internal void PlayDefense(HeroOccupation occupation, bool basicBlock = false)
        {
            if(occupation==HeroOccupation.Psalmist)return;
            if (basicBlock && occupation == HeroOccupation.BibleScholar)
            {
                Play(staffBlock ??= Load("StaffBlock"), .65f);
                return;
            }
            if (basicBlock && occupation == HeroOccupation.ProdigalSon)
            {
                Play(bracedBlock ??= Load("BracedGuard"), .65f);
                return;
            }
            if (!defenseClips.TryGetValue(occupation, out var clip))
            {
                clip = Load(occupation switch
                {
                    HeroOccupation.Minister => "MinisterWard",
                    HeroOccupation.Archaeologist => "FieldSlab",
                    HeroOccupation.BibleScholar => "ScholarEvade",
                    HeroOccupation.ProdigalSon => "BearerGuard",
                    _ => "KnightBrace"
                });
                defenseClips.Add(occupation, clip);
            }
            Play(clip, .65f);
        }

        private AudioClip nightHorn;
        internal void PlayNightHorn() => Play(nightHorn ??= Load("UnnaturalNightHorn"), .65f);

        private AudioClip trapClank;
        internal void PlayTrapClank() => Play(trapClank ??= Load("BearTrapClank"), .65f);

        private AudioClip rebukeGlass;
        internal void PlayRebukeGlass() => Play(rebukeGlass ??= Load("RebukeGlass"), .6f);

        public void PlayBlock()
        {
            StopAttack();
            Play(guard, 0.28f);
        }

        private AudioSource CreateSource(string label)
        {
            var source = new GameObject(label).AddComponent<AudioSource>();
            source.transform.SetParent(transform, false);
            source.playOnAwake = false;
            source.spatialBlend = 0f;
            return source;
        }

        private static void StartLoop(AudioSource source, string name, float volume)
        {
            source.clip = Load(name);
            source.loop = true;
            source.volume = volume;
            if (source.clip != null)
                source.Play();
        }

        private static AudioClip Load(string name) => Resources.Load<AudioClip>("PrototypeAudio/" + name);

        private readonly System.Random decoyPitch=new System.Random();
        private readonly AudioClip[] springSounds = new AudioClip[4];
        internal void DecoySound(int force)
        {
            int variant=decoyPitch.Next(4);
            if(!springSounds[variant])
            {
                const int rate=24000;
                var samples=new float[rate*2];
                var noise=new System.Random(77+variant);
                for(int i=0;i<samples.Length;i++)
                {
                    float t=i*(.94f+.04f*variant)/rate;
                    float Tone(float f)=>Mathf.Sin(6.283185f*f);
                    float r=(float)noise.NextDouble()*2-1;
                    float wood=(.41f*Tone(149*t)+.21f*Tone(337*t)+.39f*r)*Mathf.Exp(-32*t);
                    float spring=.28f*Tone(122*t+10*(1-Mathf.Exp(-14*t))+1.65f*Tone(3.1f*t))*Mathf.Exp(-3*t);
                    float k=t-.095f;
                    float bell=k<0?0:(.15f*Tone(932*k)+.09f*Tone(1563*k))*Mathf.Exp(-9*k);
                    float sparkle=0;
                    for(int j=0;j<4;j++){
                        float s=t-.25f-.142f*j;
                        if(s>0)sparkle+=.067f*Tone((1319+j*220)*s)*Mathf.Exp(-9*s);
                    }
                    samples[i]=wood+spring+bell+sparkle+.025f*(r+Tone(640*t+.7f*Tone(6*t)))*Mathf.Exp(-2*t)*Mathf.Abs(Tone(2.6f*t));
                }
                var clip=AudioClip.Create("Decoy recoil",samples.Length,1,rate,false);
                clip.SetData(samples,0);springSounds[variant]=clip;
            }
            Play(springSounds[variant],.55f+.08f*Mathf.Min(3,force));
        }

        internal void CastSound(string effect)
        {
            var clip=Resources.Load<AudioClip>("PrototypeAudio/CastOut"+effect);
            if(clip)Play(clip,effect=="Command"?.82f:.38f);
        }
        internal void PlayDeclaration(bool voice)
        {
            var clip=Resources.Load<AudioClip>("PrototypeAudio/Minister"+(voice?"Declaration":"Authority"));
            if(clip)Play(clip,voice?.76f:.48f);
        }
        private AudioClip wardRise,wardShatter;
        private int wardRiseFrame=-1,wardShatterFrame=-1;
        internal void PlayWard(bool broken)
        {
            // A group gaining/losing wards together is one audible event. Identical
            // synchronous voices otherwise add coherently and clip the output.
            if((broken?wardShatterFrame:wardRiseFrame)==Time.frameCount)return;
            if(broken)wardShatterFrame=Time.frameCount;else wardRiseFrame=Time.frameCount;
            var clip=broken?wardShatter:wardRise;
            if(!clip)
            {
                const int rate=44100;
                var samples=new float[rate/2];
                for(int i=0;i<samples.Length;i++)
                {
                    float t=(float)i/rate,env=Mathf.Clamp01(t*350)*Mathf.Exp(-t*(broken?10:7));
                    float phase=2*Mathf.PI*t*(broken?1040:218+530*t);
                    samples[i]=env*(.4f*Mathf.Sin(phase)+.28f*Mathf.Sin(phase*1.51f)+.23f*Mathf.Sin(phase*2.74f));
                }
                clip=AudioClip.Create(broken?"Shatter":"Ward",samples.Length,1,rate,false);
                clip.SetData(samples,0);
                if(broken)wardShatter=clip;else wardRise=clip;
            }
            Play(clip,.56f);
        }

        private void Play(AudioClip clip, float volume) => Play(effects, clip, volume);

#if UNITY_EDITOR
        public static System.Action<string> ReviewCue;
#endif
        private static void Play(AudioSource source, AudioClip clip, float volume)
        {
            if (clip != null){
#if UNITY_EDITOR
                ReviewCue?.Invoke(source.name+":"+clip.name+":"+volume.ToString("F3",System.Globalization.CultureInfo.InvariantCulture));
#endif
                source.PlayOneShot(clip, volume);
            }
        }

        private void SetMix(float travelTarget, float combatTarget, bool waitForOutcome, float duration = CrossfadeSeconds)
        {
            if (fade != null)
                StopCoroutine(fade);
            fade = StartCoroutine(ChangeMix(travelTarget, combatTarget, waitForOutcome, duration));
        }

        private IEnumerator ChangeMix(float travelTarget, float combatTarget, bool waitForOutcome, float duration)
        {
            if (waitForOutcome)
            {
                yield return Crossfade(0f, 0f, 0.16f);
                while (outcome.isPlaying)
                    yield return null;
            }
            yield return Crossfade(travelTarget, combatTarget, duration);
            fade = null;
        }

        private IEnumerator Crossfade(float travelTarget, float combatTarget, float duration)
        {
            float travelStart = travelMix;
            float combatStart = combatMix;
            for (float elapsed = 0f; elapsed < duration; elapsed += Time.unscaledDeltaTime)
            {
                float progress = Mathf.SmoothStep(0f, 1f, elapsed / duration);
                travelMix = Mathf.Lerp(travelStart, travelTarget, progress);
                combatMix = Mathf.Lerp(combatStart, combatTarget, progress);
                ApplyMusicVolume();
                yield return null;
            }

            travelMix = travelTarget;
            combatMix = combatTarget;
            ApplyMusicVolume();
        }
    }
}
