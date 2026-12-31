using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;
using TMPro;

namespace InvisibleWars
{
    public sealed partial class BoardPrototypeController
    {
        private Button storyBack, storyPause, storyScan, previewOriginButton;
        private bool storyPaused, scanningStory, previewingOrigin;
        private float scanDelay;
        private HeroOccupation StoryHero => previewingOrigin ? previewOccupation : occupation;

        // Reuse the normal player without selecting a class or creating a checkpoint.
        private void PreviewHeroStory()
        {
            if (storyRunning || MenuIsOpen || !classMenu.activeInHierarchy) return;
            previewingOrigin = true;
            occupationBackdrop.SetActive(false);
            StartCharacterOrigin(() =>
            {
                previewingOrigin = false;
                occupationBackdrop.SetActive(true);
                EventSystem.current?.SetSelectedGameObject(previewOriginButton.gameObject);
            });
        }

        private void InstallStoryControls()
        {
            storyBack = AddButton("Back", storyDialogue, 0, 0, StepBackStory);
            storyPause = AddButton("Pause", storyDialogue, 0, 0, PauseStory);
            storyScan = AddButton("Fast forward", storyDialogue, 0, 0, FastStory);
            void Place(Component control, float left, float right)
            {
                var r = (RectTransform)control.transform;
                r.anchorMin = new Vector2(left, 0);
                r.anchorMax = new Vector2(right, 0);
                r.offsetMin = new Vector2(4, 11);
                r.offsetMax = new Vector2(-4, 44);
            }
            Place(storySkip,.018f,.20f);
            Place(storyBack,.209f,.325f);
            Place(storyPause,.325f,.47f);
            Place(storyScan,.47f,.644f);
            Place(storyPageNumber,.644f,.746f);
            Place(storyContinue,.746f,.982f);
        }

        private void SyncStoryControls()
        {
            bool last = storyIndex >= compiledStory.Count - 1;
            storyBack.interactable = storyIndex > 0;
            storyScan.interactable = !last || scanningStory;
            storyPause.GetComponentInChildren<TMP_Text>(true).text = storyPaused ? "Resume" : "Pause";
            storyScan.GetComponentInChildren<TMP_Text>(true).text = scanningStory ? "Play" : "Fast forward";
            storySkip.GetComponentInChildren<TMP_Text>(true).text = previewingOrigin ? "Return to class" : "Skip prologue";
            if (previewingOrigin)
            {
                storySkip.gameObject.SetActive(!last);
                if (last) storyContinue.GetComponentInChildren<TMP_Text>(true).text = "Return to class";
            }
            if (!breadPlaying)
            {
                prototypeAudio?.HoldStoryAudio(storyPaused || scanningStory);
                HoldChapterNarration(storyPaused || scanningStory || MenuIsOpen);
            }
        }

        private void StepBackStory()
        {
            if (!CanAcceptStoryInput() || storyIndex == 0) return;
            BlockStoryInputForFrame();
            scanningStory = false;
            --storyIndex;
            ShowStoryPage();
            FadeStoryPanel();
        }

        private void PauseStory()
        {
            if (!CanAcceptStoryInput()) return;
            BlockStoryInputForFrame();
            scanningStory = false;
            storyPaused = !storyPaused;
            SyncStoryControls();
        }

        private void FastStory()
        {
            if (!CanAcceptStoryInput() || storyIndex+1 >= compiledStory.Count) return;
            BlockStoryInputForFrame();
            storyPaused = false;
            scanningStory = !scanningStory;
            scanDelay = 0;
            SyncStoryControls();
        }

        // Never invoke a story completion callback while scanning.
        private void TickStoryScan()
        {
            if (!scanningStory || !CanAcceptStoryInput()) return;
            if ((scanDelay -= Time.unscaledDeltaTime) > 0) return;
            scanDelay = reduceStoryMotion ? .8f : .45f;
            if (storyIndex+1 < compiledStory.Count) ++storyIndex;
            if (storyIndex+1 >= compiledStory.Count)
            {
                scanningStory = false;
                storyPaused = true;
                EventSystem.current?.SetSelectedGameObject(storyPause.gameObject);
            }
            ShowStoryPage();
        }
    }

    public sealed partial class PrototypeAudio
    {
        internal void HoldStoryAudio(bool hold)
        {
            void Halt(AudioSource s)
            {
                if (!s) return;
                if (hold) s.Pause(); else s.UnPause();
            }
            Halt(introMusic);
            Halt(introCue);
            Halt(neboRefrain);
        }
    }
}
