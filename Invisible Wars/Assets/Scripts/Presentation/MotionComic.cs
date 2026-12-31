using System;
#if UNITY_EDITOR
using UnityEditor;
#endif
using UnityEngine;
using UnityEngine.UI;

namespace InvisibleWars
{
    // A storyboard uses line-local seconds. The player owns the audio and subtitles.
    [Serializable] internal sealed class ComicBook
    {
        public string id, voiceFolder, subtitles;
        public string[] sheets;
        public float[] seconds;
        public Layout[] layouts;
        public Beat[] beats;
        [Serializable] internal sealed class Layout
        {
            public string name;
            public Slot[] slots;
        }
        [Serializable] internal sealed class Slot
        {
            public float left, bottom, right, top, leanLeft, leanRight;
        }
        [Serializable] internal sealed class Beat
        {
            public int line;
            public float at, impact;
            public string note, layout, transition, fx, ease;
            public Panel[] panels;
            [NonSerialized] public Layout frame;
            [NonSerialized] public float start, end;
        }
        [Serializable] internal sealed class Panel
        {
            public int cell;
            public bool whole;
            public Vector3 from, to;
            public float delay;
            public Vector2 drift;
        }
    }

    internal sealed class MotionComic
    {
        internal const string WatchmanConfig = "Story/LastBroadcastMotion";
        internal const string DanielConfig = "Story/DanielFarewellMotion";
        internal const int DanielFinaleFirstLine = 33;
        internal const string SelahConfig = "Story/SelahFarewellMotion";
        internal const int SelahFinaleFirstLine = 40;
        internal const int SelahFinaleLastLine = 61;
#if UNITY_EDITOR
        internal const string DanielOption = "InvisibleWars.Daniel.MotionComic";
        internal const string SelahOption = "InvisibleWars.Selah.MotionComic";
        internal const string Option = "InvisibleWars.Watchman.MotionComic";
        const string Menu = "Tools/Invisible Wars/Motion Comic/Use Watchman motion comic";
        [MenuItem(Menu)]
        static void Toggle() => SessionState.SetBool(Option, !SessionState.GetBool(Option, true));
        [MenuItem(Menu, true)]
        static bool Check()
        {
            UnityEditor.Menu.SetChecked(Menu, SessionState.GetBool(Option, true));
            return true;
        }
        [MenuItem("Tools/Invisible Wars/Motion Comic/Select storyboard")]
        static void Select() => Selection.activeObject = Resources.Load<TextAsset>(WatchmanConfig);

        const string DanielMenu = "Tools/Invisible Wars/Motion Comic/Use Daniel farewell preview";
        [MenuItem(DanielMenu)]
        static void ToggleDaniel() => SessionState.SetBool(DanielOption, !SessionState.GetBool(DanielOption, true));
        [MenuItem(DanielMenu, true)]
        static bool CheckDaniel()
        {
            UnityEditor.Menu.SetChecked(DanielMenu, SessionState.GetBool(DanielOption, true));
            return true;
        }
#endif

#if UNITY_EDITOR
        const string SelahMenu = "Tools/Invisible Wars/Motion Comic/Use Selah motion comic";
        [MenuItem(SelahMenu)]
        static void ToggleSelah() => SessionState.SetBool(SelahOption, !SessionState.GetBool(SelahOption, true));
        [MenuItem(SelahMenu, true)]
        static bool CheckSelah()
        {
            UnityEditor.Menu.SetChecked(SelahMenu, SessionState.GetBool(SelahOption, true));
            return true;
        }
#endif

        readonly ComicBook book;
        readonly Texture2D[] sheets;
        readonly float[] offsets;
        readonly RectTransform root, caption;
        readonly Page current, outgoing;
        internal int BeatIndex { get; private set; }
        internal float Seconds { get; private set; }
        int lastLine = -1;

        internal MotionComic(RectTransform parent, int sibling, RectTransform dialogue, string voices, int lines,
            string config, int firstLine)
        {
            var data = Resources.Load<TextAsset>(config);
            if (!data) throw new FormatException("Missing motion comic storyboard");
            book = JsonUtility.FromJson<ComicBook>(data.text);
            if (!Resources.Load<TextAsset>(book.subtitles) || book.voiceFolder != voices || book.seconds.Length != lines ||
                book.beats[0].line != firstLine || book.beats[0].at != 0)
                throw new FormatException("Storyboard does not match narration");
            offsets = new float[lines + 1];
            for (int i = 0; i < lines; i++)
                offsets[i + 1] = offsets[i] + book.seconds[i] + .72f;

            sheets = Array.ConvertAll(book.sheets, Resources.Load<Texture2D>);
            if (Array.Exists(sheets, t => !t)) throw new FormatException("Missing painted sheet");
            float end = offsets[lines];
            int capacity = 0;
            for (int i = book.beats.Length - 1; i >= 0; i--)
            {
                var b = book.beats[i];
                b.frame = Array.Find(book.layouts, layout => layout.name == b.layout);
                b.start = offsets[b.line] + b.at;
                b.end = end;
                if (b.at < 0 || b.at >= book.seconds[b.line] || b.start >= end ||
                    b.panels.Length == 0 || b.frame?.slots.Length != b.panels.Length)
                    throw new FormatException("Invalid storyboard beat " + i);
                foreach (var p in b.panels)
                    if (p.cell < 0 || p.cell >= sheets.Length * 4 || p.from.z < 1 || p.to.z < 1 ||
                        p.delay < 0 || p.delay >= b.end - b.start)
                        throw new FormatException("Invalid panel on beat " + i);
                capacity = Mathf.Max(capacity, b.panels.Length);
                end = b.start;
            }

            caption = dialogue;
            root = Stretch(parent, book.id);
            try
            {
                root.SetSiblingIndex(sibling);
                outgoing = new Page(root, capacity);
                current = new Page(root, capacity);
            }
            catch
            {
                Close();
                throw;
            }
        }

        internal void Close()
        {
            root.gameObject.SetActive(false);
            UnityEngine.Object.Destroy(root.gameObject);
        }

        static RectTransform Stretch(Transform parent, string name)
        {
            var r = new GameObject(name, typeof(RectTransform)).GetComponent<RectTransform>();
            r.SetParent(parent, false);
            r.anchorMin = Vector2.zero;
            r.anchorMax = Vector2.one;
            r.offsetMin = r.offsetMax = Vector2.zero;
            return r;
        }

        internal void Follow(AudioSource voice, int line, bool held, float remaining, bool still)
        {
            // timeSamples resets to zero after natural completion. Keep the last
            // sample through a pause or a curtain hold, then ease through the tail.
            float seconds = lastLine == line ? Seconds : 0;
            lastLine = line;
            if (voice.isPlaying) seconds = (float)voice.timeSamples / voice.clip.frequency;
            else if (!held) seconds = Mathf.Max(seconds, voice.clip.length + .72f - remaining);
            Seek(line, seconds, still);
        }

        // Random access also handles Back, fast scan, and a seek across multiple reveals.
        internal void Seek(int line, float seconds, bool still)
        {
            Seconds = seconds;
            // Only the story player may advance the line, even on a long frame.
            float time = offsets[line] + Mathf.Clamp(seconds, 0, book.seconds[line] + .72f);
            while (BeatIndex > 0 && (book.beats[BeatIndex].line > line || time < book.beats[BeatIndex].start)) BeatIndex--;
            while (BeatIndex + 1 < book.beats.Length && book.beats[BeatIndex + 1].line <= line &&
                time >= book.beats[BeatIndex + 1].start) BeatIndex++;
            var b = book.beats[BeatIndex];
            float age = time - b.start;
            bool blending = BeatIndex > 0 && !still && age < .85f;
            float bottom = Mathf.Clamp((caption.anchoredPosition.y + caption.rect.height + 12) /
                Mathf.Max(1, root.rect.height), .18f, .48f);
            outgoing.container.gameObject.SetActive(blending);
            if (blending)
            {
                var previous = book.beats[BeatIndex - 1];
                outgoing.Draw(previous, sheets, previous.end - previous.start, bottom, false, false);
            }
            current.Draw(b, sheets, age, bottom, blending, still);
        }

        // Two pooled pages. The old composition holds while the next one develops.
        sealed class Page
        {
            internal readonly RectTransform container;
            readonly MotionPanel field, light;
            readonly MotionPanel[] art, trim;
            internal Page(RectTransform parent, int count)
            {
                container = Stretch(parent, "Page");
                MotionPanel Layer(string name)
                {
                    var layer = Stretch(container, name).gameObject;
                    layer.AddComponent<CanvasRenderer>();
                    var g = layer.AddComponent<MotionPanel>();
                    g.raycastTarget = false;
                    return g;
                }
                field = Layer("Underpainting");
                art = new MotionPanel[count];
                trim = new MotionPanel[count];
                for (int i = 0; i < count; i++)
                {
                    art[i] = Layer("Illustration");
                    trim[i] = Layer("Gilt edge");
                }
                light = Layer("Light and dust");
            }

            internal void Draw(ComicBook.Beat b, Texture2D[] sheets, float age, float bottom, bool blending, bool still)
            {
                bool bleed = b.layout == "bleed";
                bool rewind = b.transition == "rewind";
                float fade = blending ? Mathf.SmoothStep(0, 1, age / .62f) : 1;
                float clock = still ? 0 : age;
                var key = b.panels[0];
                field.Paint(sheets[key.cell / 4], key.whole ? -1 : key.cell, null, key.from,
                    0, fade, 1, bleed ? .038f : .13f, Vector2.zero);
                for (int i = 0; i < art.Length; i++)
                {
                    bool used = i < b.panels.Length;
                    art[i].enabled = used;
                    trim[i].enabled = used && !bleed;
                    if (!used) continue;
                    var p = b.panels[i];
                    float t = still ? .5f : Mathf.InverseLerp(p.delay, b.end - b.start, age);
                    if (b.ease == "out") t = 1 - (1-t)*(1-t);
                    else if (b.ease != "linear") t = Mathf.SmoothStep(0, 1, t);
                    var camera = Vector3.Lerp(p.from, p.to, t);
                    float entry = still || (!blending && p.delay == 0) ? 1 :
                        Mathf.SmoothStep(0, 1, (age - p.delay) / .74f);
                    bool wipe = b.transition == "ink" || p.delay > 0;
                    var slot = bleed ? null : b.frame.slots[i];
                    var offset = p.drift * (t - .5f);
                    bool fit = b.layout == "poster";
                    float alpha = wipe ? Mathf.Min(1, entry * 5) : entry;
                    float reveal = rewind ? -entry : wipe ? entry : 1;
                    art[i].Paint(sheets[p.cell / 4], p.whole ? -1 : p.cell, slot, camera, bottom, alpha, reveal, 1, offset, fit);
                    if (!bleed) trim[i].Paint(null, 0, slot, camera, bottom, alpha, reveal, 1, offset, fit);
                }
                light.Illuminate(b.fx, clock, still ? 0 : b.impact, fade, bottom, rewind && blending);
            }
        }
    }

    public sealed partial class BoardPrototypeController
    {
#if UNITY_EDITOR
        // Development shortcuts operate only in the class-menu preview.
        const string ComicMenu = "Tools/Invisible Wars/Motion Comic/Preview/";
        [MenuItem(ComicMenu + "Both escapes")]
        static void ReviewEscapes() => ReviewFrom(28);
        [MenuItem(ComicMenu + "Michael shows the vision")]
        static void ReviewVision() => ReviewFrom(53);
        [MenuItem(ComicMenu + "Hook and boulder")]
        static void ReviewBoulder() => ReviewFrom(107);
        static void ReviewFrom(int line) => ReviewHeroFrom(line, HeroOccupation.Watchman);

        [MenuItem(ComicMenu + "Daniel at the arch")]
        static void ReviewDaniel() => ReviewHeroFrom(MotionComic.DanielFinaleFirstLine, HeroOccupation.ProdigalSon);

        [MenuItem(ComicMenu + "Selah at the church")]
        static void ReviewSelah() => ReviewHeroFrom(MotionComic.SelahFinaleFirstLine, HeroOccupation.Psalmist);

        static void ReviewHeroFrom(int line, HeroOccupation hero)
        {
            var c = FindFirstObjectByType<BoardPrototypeController>();
            if (!Application.isPlaying || !c || !c.previewingOrigin || !c.breadPlaying ||
                c.StoryHero != hero || c.breadTransition || c.MenuIsOpen)
            {
                Debug.Log("Start the selected hero’s story from class selection and wait for the fade.");
                return;
            }
            if (c.storyIndex == line) return;
            c.storyPaused = c.scanningStory = false;
            c.storyIndex = line;
            c.ShowStoryPage();
        }

#endif
        MotionComic comic;
        MotionComic chapterComic;
        int chapterComicLine = -1;
        float chapterComicAge;
        string chapterVoiceFolder;
        AudioSource chapterVoice;
        bool chapterVoiceHeld, chapterVoiceAudible;

        private bool ChapterNarrated => chapterVoiceFolder != null;
        private string ChapterStoryKey => chapter + (storyIsEpilogue ? "Outro" : "Intro");

        private bool IsChapterStory => !breadPlaying && story != null &&
            (storyPages == story.prologue || storyPages == story.epilogue);

        private void PrepareChapterNarration()
        {
            if (!IsChapterStory) return;
            string folder = "BoardNarration/" + ChapterStoryKey;
            if (!Resources.Load<AudioClip>($"PrototypeAudio/{folder}/0")) return;
            chapterVoiceFolder = folder;
        }

        private void PlayChapterNarration(int line)
        {
            if (!ChapterNarrated) return;
            if (!chapterVoice) chapterVoice = BreadSource("Board narration");
            chapterVoice.Stop();
            chapterVoice.clip = Resources.Load<AudioClip>($"PrototypeAudio/{chapterVoiceFolder}/{line}");
            chapterVoiceHeld = chapterVoiceAudible = false;
            if (!chapterVoice.clip) return;
            chapterVoice.volume = prototypeAudio.MusicMuted ? 0 : prototypeAudio.MusicVolume;
            chapterVoice.Play();
            HoldChapterNarration(storyPaused || scanningStory || MenuIsOpen);
        }

        private void HoldChapterNarration(bool hold)
        {
            if (!chapterVoice || !chapterVoice.clip || hold == chapterVoiceHeld) return;
            chapterVoiceHeld = hold;
            if (hold) chapterVoice.Pause();
            else chapterVoice.UnPause();
        }

        void CloseChapterComic()
        {
            chapterComic?.Close();
            chapterComic = null;
            chapterComicLine = -1;
            chapterVoiceFolder = null;
            chapterVoiceHeld = chapterVoiceAudible = false;
            if (chapterVoice)
            {
                chapterVoice.Stop();
                chapterVoice.clip = null;
            }
        }

        void PaintChapterStory(int scene)
        {
            if (!IsChapterStory) return;
            if (chapterComic == null && chapterComicLine < 0)
            {
                string path = $"Story/Screening/{ChapterStoryKey}";
                if (Resources.Load<TextAsset>(path))
                {
                    try
                    {
                        chapterComic = new MotionComic(storyRoot, storyImage.transform.parent.GetSiblingIndex()+1,
                            storyDialogue, chapterVoiceFolder ?? "", storyPages.Length, path, 0);
                    }
                    catch (FormatException error) { Debug.LogWarning("Using original board story art. " + error.Message); }
                }
            }
            if (chapterComicLine != scene)
            {
                chapterComicLine = scene;
                chapterComicAge = 0f;
                PlayChapterNarration(scene);
            }
            chapterComic?.Seek(scene, chapterComicAge, reduceStoryMotion || scanningStory);
        }

        void TickChapterComic()
        {
            if (!storyRunning) return;
            bool held = MenuIsOpen || storyPaused || scanningStory;
            if (ChapterNarrated && chapterVoice)
            {
                chapterVoice.volume = prototypeAudio.MusicMuted ? 0 : prototypeAudio.MusicVolume;
                HoldChapterNarration(held);
            }
            if (chapterComic == null || held) return;
            if (ChapterNarrated && chapterVoice && chapterVoice.clip)
            {
                if (chapterVoice.isPlaying)
                {
                    chapterComicAge = chapterVoice.time;
                    chapterVoiceAudible |= chapterVoice.timeSamples > 0;
                }
                else if (chapterVoiceAudible)
                    chapterComicAge += Mathf.Min(Time.unscaledDeltaTime, .1f);
            }
            else
                chapterComicAge += Time.unscaledDeltaTime;
            chapterComic.Seek(chapterComicLine, chapterComicAge, reduceStoryMotion);
            if (chapterVoiceAudible && chapterVoice && chapterVoice.clip && !chapterVoice.isPlaying &&
                chapterComicAge >= chapterVoice.clip.length + .72f && storyIndex + 1 < compiledStory.Count)
                AdvanceStory();
        }
        bool comicFailed;
        void CloseComic()
        {
            comic?.Close();
            comic = null;
        }

        void SyncComic(bool held, float remaining)
        {
            string config = null;
            int firstLine = 0;
            if (campaignPrelude)
                config = "Story/Screening/GenesisPrelude";
            else if (StoryHero == HeroOccupation.Watchman)
            {
#if UNITY_EDITOR
                if (SessionState.GetBool(MotionComic.Option, true))
#endif
                    config = MotionComic.WatchmanConfig;
            }
            else if (StoryHero == HeroOccupation.ProdigalSon && breadLine >= MotionComic.DanielFinaleFirstLine)
            {
#if UNITY_EDITOR
                if (SessionState.GetBool(MotionComic.DanielOption, true))
#endif
                    config = MotionComic.DanielConfig;
                firstLine = MotionComic.DanielFinaleFirstLine;
            }
            else if (StoryHero == HeroOccupation.Psalmist &&
                breadLine >= MotionComic.SelahFinaleFirstLine && breadLine <= MotionComic.SelahFinaleLastLine)
            {
#if UNITY_EDITOR
                if (SessionState.GetBool(MotionComic.SelahOption, true))
#endif
                    config = MotionComic.SelahConfig;
                firstLine = MotionComic.SelahFinaleFirstLine;
            }
            else
                config = StoryHero switch
                {
                    HeroOccupation.FutureWarrior => "Story/Screening/EliasOrigin",
                    HeroOccupation.Archaeologist => "Story/Screening/MateoOrigin",
                    HeroOccupation.BibleScholar => "Story/Screening/MairiOrigin",
                    HeroOccupation.Minister => "Story/Screening/JonahOrigin",
                    _ => null
                };
            if (config == null || comicFailed || !breadVoice.clip)
            {
                if (comic != null) CloseComic();
                return;
            }
            try
            {
                comic ??= new MotionComic(storyRoot, storyImage.transform.parent.GetSiblingIndex()+1,
                    storyDialogue, FlashbackAudio.narration, storyPages.Length, config, firstLine);
                comic.Follow(breadVoice, breadLine, held, remaining, reduceStoryMotion || scanningStory);
            }
            catch (Exception error)
            {
                CloseComic();
                comicFailed = true;
                Debug.LogWarning("Using original story art. " + error);
            }
        }
    }
}
