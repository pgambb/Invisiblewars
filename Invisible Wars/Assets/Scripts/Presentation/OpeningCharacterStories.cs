using System;
using System.Linq;
using UnityEngine;
using UnityEngine.EventSystems;

namespace InvisibleWars
{
    public sealed partial class BoardPrototypeController
    {
        // Only new-character selection enters this chain. Loading/restarting a board bypasses it.
        private void StartOpeningStory()
        {
            if (chapter != BoardChapter.Genesis) { StartStory(false); return; }
            var prologue = story?.prologue ?? Array.Empty<StoryPage>();
            // Keep the existing arrival briefing after the origin, without rewriting either script.
            int arrivalIndex = Array.FindIndex(prologue, page => page.scene == "FirstGarden");
            var setup = arrivalIndex < 0 ? prologue : prologue.Take(arrivalIndex).ToArray();
            var arrival = arrivalIndex < 0 ? Array.Empty<StoryPage>() : prologue.Skip(arrivalIndex).ToArray();
            StartStory(false, setup, () => StartCharacterOrigin(
                () => StartStory(false, arrival, BeginStoryBoard)));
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
