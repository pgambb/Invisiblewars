using System.Collections;
using UnityEngine;
using UnityEngine.UI;

namespace InvisibleWars
{
    public sealed partial class BoardPrototypeController
    {
        private bool breadPlaying, breadTransition;
        private int breadLine;
        private AudioSource breadVoice, breadMusic;
        private Image breadCurtain;
        private Coroutine breadReading;

        private (string hymn, string narration) FlashbackAudio => campaignPrelude ? ("", "PreludeVoice") : StoryHero switch
        {
            HeroOccupation.BibleScholar => ("BeThouMyVision", "MairiVoice"),
            HeroOccupation.Archaeologist => ("AbideWithMe", "MateoVoice"),
            HeroOccupation.Watchman => ("", "WatchVoice"),
            HeroOccupation.Psalmist => ("SelahLyre", "SelahVoice"),
            HeroOccupation.Minister => ("WhereHeLeadsMe", "MinisterVoice"),
            HeroOccupation.ProdigalSon => ("JustAsIAm", "ProdigalVoice"),
            _ => ("GodOfOurFathers", "BreadVoice")
        };

        private AudioSource BreadSource(string label)
        {
            var child = new GameObject(label);
            child.transform.SetParent(storyRoot, false);
            var source = child.AddComponent<AudioSource>();
            source.playOnAwake = false;
            return source;
        }

        private void PlayBreadPassage(int line, string scene)
        {
            if (line == breadLine) return;
            if(reveal){Destroy(reveal.gameObject);reveal=null;}
            breadLine = line;
            if (!breadVoice)
            {
                breadVoice = BreadSource("Character flashback narration");
                breadMusic = BreadSource("Flashback hymn");
                breadMusic.loop = true;
                var veil = AddPanel("Flashback dissolve", storyRoot, Vector2.zero, Vector2.one);
                breadCurtain = veil.GetComponent<Image>();
                breadCurtain.color = Color.clear;
                breadCurtain.raycastTarget = false;
            }
            if (line == 0)
            {
                prototypeAudio.SetBreadMix(true);
                breadMusic.volume = 0;
                breadMusic.clip = string.IsNullOrEmpty(FlashbackAudio.hymn) ? null : Resources.Load<AudioClip>("PrototypeAudio/" + FlashbackAudio.hymn);
                if(breadMusic.clip)breadMusic.Play();
            }
            storyImage.color = Color.white;
            if (breadReading != null) StopCoroutine(breadReading);
            breadVoice.Stop();
            breadVoice.clip = Resources.Load<AudioClip>("PrototypeAudio/" + FlashbackAudio.narration + "/" + line);
            breadVoice.volume = prototypeAudio.MusicMuted ? 0 : prototypeAudio.MusicVolume;
            if (breadVoice.clip) breadVoice.Play();
            breadReading = StartCoroutine(ReadBreadPassage(scene));
        }

        private RectTransform reveal;
        private void RevealStrings(float seconds)
        {
            if(!reveal)
            {
                reveal=AddPanel("Seven strings",storyImage.rectTransform,Vector2.zero,Vector2.one);
                reveal.GetComponent<Image>().raycastTarget=false;
                for(int i=0;i<7;i++)
                {
                    var wire=AddPanel("String",reveal,Vector2.zero,Vector2.one).GetComponent<Image>();
                    wire.raycastTarget=false;
                }
            }
            float opacity=1-Mathf.SmoothStep(0,1,Mathf.InverseLerp(1.85f,3.2f,seconds));
            reveal.GetComponent<Image>().color=new Color(.01f,.01f,.04f,opacity);
            for(int i=0;i<7;i++)
            {
                var wire=(RectTransform)reveal.GetChild(i);
                float t=seconds-.22f*i;
                float x=.5f+(i-3)*.038f+.0028f*Mathf.Sin(t*31)*Mathf.Exp(-Mathf.Max(0,t)*2);
                RpgUi.Place(wire,x,.28f,x+.0017f,.85f);
                wire.GetComponent<Image>().color=new Color(1,.8f,.29f,opacity*Mathf.Clamp01(t*6));
            }
        }

        private IEnumerator ReadBreadPassage(string scene)
        {
            float remaining = breadVoice.clip ? breadVoice.clip.length + 0.72f : float.PositiveInfinity;
            bool watchman = StoryHero == HeroOccupation.Watchman;
            bool daniel = StoryHero == HeroOccupation.ProdigalSon;
            bool selah = StoryHero == HeroOccupation.Psalmist;
            bool fullComic = campaignPrelude || StoryHero is HeroOccupation.FutureWarrior or HeroOccupation.Archaeologist or HeroOccupation.BibleScholar or HeroOccupation.Minister;
            bool followComic = fullComic || watchman || daniel || selah;
            bool useComicClock = fullComic || watchman || daniel && breadLine >= MotionComic.DanielFinaleFirstLine ||
                selah && breadLine >= MotionComic.SelahFinaleFirstLine && breadLine <= MotionComic.SelahFinaleLastLine;
            bool paused = false;
            while (breadPlaying && (remaining > 0 || storyPaused || scanningStory || MenuIsOpen || paused || breadVoice.isPlaying))
            {
                bool menu = MenuIsOpen || storyPaused || scanningStory;
                if (menu != paused)
                {
                    if (menu) { breadVoice.Pause(); breadMusic.Pause(); }
                    else { breadVoice.UnPause(); breadMusic.UnPause(); }
                    paused = menu;
                }
                float volume = prototypeAudio.MusicMuted ? 0 : prototypeAudio.MusicVolume;
                breadVoice.volume = volume;
                breadMusic.volume = scene == "Bread4" ? 0 : .18f * volume;
                if (!menu && !breadTransition) {
                    remaining -= Time.unscaledDeltaTime;
                    if (useComicClock && breadVoice.isPlaying) remaining = Mathf.Max(remaining, .72f);
                }
                if (followComic) SyncComic(menu, remaining);
                if(!campaignPrelude&&scene=="SelahOrigin6"&&!reduceStoryMotion&&breadVoice.clip)
                    RevealStrings(breadVoice.clip.length+.72f-remaining);
                yield return null;
            }
            breadReading = null;
            if (breadPlaying) AdvanceStory();
        }

        private bool BeginBreadTransition()
        {
            int next = storyIndex + 1;
            bool final = next >= compiledStory.Count;
            if (!final && storyPages[compiledStory[next].Scene].scene == displayedArt) return false;
            breadTransition = true;
            if (breadReading != null) StopCoroutine(breadReading);
            breadReading = null;
            breadVoice.Stop();
            StartCoroutine(DissolveBread(next, final));
            return true;
        }

        private IEnumerator DissolveBread(int next, bool final)
        {
            if (!campaignPrelude && displayedArt == "Bread4") yield return WaitWhilePlaying(2f);
            yield return FadeBread(0, 1);
            if (final)
            {
                yield return WaitWhilePlaying(.35f);
                FinishStory();
                yield break;
            }
            storyIndex = next;
            ShowStoryPage();
            yield return FadeBread(1, 0);
            breadTransition = false;
        }

        private IEnumerator FadeBread(float from, float to)
        {
            float duration = reduceStoryMotion ? 0 : .65f;
            for (float time = 0; time < duration; time += MenuIsOpen ? 0 : Time.unscaledDeltaTime)
            {
                breadCurtain.color = new Color(0, 0, 0, Mathf.Lerp(from, to, time / duration));
                yield return null;
            }
            breadCurtain.color = new Color(0, 0, 0, to);
        }

        private void EndBreadPlayback()
        {
            CloseComic();
            comicFailed = false;
            if(reveal)Destroy(reveal.gameObject);
            if (breadReading != null) StopCoroutine(breadReading);
            breadReading = null;
            breadVoice.Stop();
            breadMusic.Stop();
            breadCurtain.color = Color.clear;
            prototypeAudio.SetBreadMix(false);
            breadPlaying = breadTransition = campaignPrelude = false;
        }
    }
}
