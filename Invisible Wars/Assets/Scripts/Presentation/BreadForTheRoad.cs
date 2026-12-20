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

        private (string hymn, string narration) FlashbackAudio => occupation switch
        {
            HeroOccupation.BibleScholar => ("BeThouMyVision", "MairiVoice"),
            HeroOccupation.Archaeologist => ("AbideWithMe", "MateoVoice"),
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
                breadMusic.clip = Resources.Load<AudioClip>("PrototypeAudio/" + FlashbackAudio.hymn);
                breadMusic.Play();
            }
            storyImage.color = Color.white;
            if (breadReading != null) StopCoroutine(breadReading);
            breadVoice.Stop();
            breadVoice.clip = Resources.Load<AudioClip>("PrototypeAudio/" + FlashbackAudio.narration + "/" + line);
            breadVoice.volume = prototypeAudio.MusicMuted ? 0 : prototypeAudio.MusicVolume;
            if (breadVoice.clip) breadVoice.Play();
            breadReading = StartCoroutine(ReadBreadPassage(scene));
        }

        private IEnumerator ReadBreadPassage(string scene)
        {
            float remaining = breadVoice.clip ? breadVoice.clip.length + 0.72f : float.PositiveInfinity;
            bool paused = false;
            while (breadPlaying && remaining > 0)
            {
                bool menu = MenuIsOpen;
                if (menu != paused)
                {
                    if (menu) { breadVoice.Pause(); breadMusic.Pause(); }
                    else { breadVoice.UnPause(); breadMusic.UnPause(); }
                    paused = menu;
                }
                float volume = prototypeAudio.MusicMuted ? 0 : prototypeAudio.MusicVolume;
                breadVoice.volume = volume;
                breadMusic.volume = scene == "Bread4" ? 0 : .18f * volume;
                if (!menu && !breadTransition) remaining -= Time.unscaledDeltaTime;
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
            if (displayedArt == "Bread4") yield return WaitWhilePlaying(2f);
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
            if (breadReading != null) StopCoroutine(breadReading);
            breadReading = null;
            breadVoice.Stop();
            breadMusic.Stop();
            // The Eden briefing reuses this story panel immediately after the final fade.
            breadCurtain.color = Color.clear;
            prototypeAudio.SetBreadMix(false);
            breadPlaying = breadTransition = false;
        }
    }
}
