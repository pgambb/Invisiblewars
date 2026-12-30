using System;
using System.Linq;
using UnityEngine;
using UnityEngine.EventSystems;

namespace InvisibleWars
{
    public sealed partial class BoardPrototypeController
    {
        private bool campaignPrelude;

        // New campaigns share one prelude. Character origins are replayed from class selection.
        private void StartOpeningStory()
        {
            if (chapter != BoardChapter.Genesis) { StartStory(false); return; }
            var prologue = story?.prologue ?? Array.Empty<StoryPage>();
            campaignPrelude = prologue.Length > 0 &&
                Enumerable.Range(0, prologue.Length).All(line => Resources.Load<AudioClip>($"PrototypeAudio/PreludeVoice/{line}"));
            breadPlaying = campaignPrelude;
            breadLine = -1;
            StartStory(false, prologue, BeginStoryBoard);
        }

        private void StartCharacterOrigin(Action finished)
        {
            string resource = StoryHero switch
            {
                HeroOccupation.FutureWarrior => "BreadForTheRoad",
                HeroOccupation.BibleScholar => "TheLongRoadToBeginnings",
                HeroOccupation.Archaeologist => "WhatTheEarthCouldNotKeep",
                HeroOccupation.Watchman => "TheLastBroadcast",
                HeroOccupation.Psalmist => "TheSongTheyCouldNotSilence",
                HeroOccupation.Minister => "WhenTheShepherdMustLeave",
                HeroOccupation.ProdigalSon => "TheOneHeCameLookingFor",
                _ => null
            };
            var asset = resource == null ? null : Resources.Load<TextAsset>("Story/" + resource);
            var pages = asset ? JsonUtility.FromJson<ChapterStory>(asset.text)?.epilogue : null;
            if (pages == null || pages.Length == 0)
            {
                Debug.LogWarning("Character origin unavailable for " + occupation + "; continuing to the arrival briefing.");
                finished();
                return;
            }
            breadPlaying = true;
            breadLine = -1;
            StartStory(true, pages, finished);
        }

        private void BeginStoryBoard()
        {
            RestoreBoardRenderers();
            boardPanel.SetActive(true);
            SaveBoardStart();
            EventSystem.current?.SetSelectedGameObject(rollButton.gameObject);
        }
    }
}
