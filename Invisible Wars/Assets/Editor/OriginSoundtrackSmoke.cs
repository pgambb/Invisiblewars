using System;
using System.Collections.Generic;
using System.Reflection;
using UnityEngine;
namespace InvisibleWars.Editor {
public static class OriginSoundtrackSmoke {
    public static void Run() {
        var pick = typeof(PrototypeAudio).GetMethod("LoadBoardHymn", BindingFlags.Instance | BindingFlags.NonPublic);
        foreach (bool winter in new[]{false,true}) {
            var game = new GameObject("Playlist check");
            var audio = game.AddComponent<PrototypeAudio>();
            int count = winter ? 7 : 13;
            string previous = null;
            for (int bag = 0; bag < 3; bag++) {
                var names = new HashSet<string>();
                for (int i = 0; i < count; i++) {
                    var clip = (AudioClip)pick.Invoke(audio,new object[]{winter});
                    if (!clip || !names.Add(clip.name) || clip.name == previous || clip.name.StartsWith("Christmas") != winter)
                        throw new Exception("Bad playlist draw");
                    previous = clip.name;
                }
            }
            UnityEngine.Object.DestroyImmediate(game);
        }
        foreach (var name in new[]{"Minister","ProdigalSon"}) {
            bool minister=name=="Minister";
            var script=Resources.Load<TextAsset>("Story/"+(minister?"WhenTheShepherdMustLeave":"TheOneHeCameLookingFor"));
            var type=typeof(BoardPrototypeController).GetNestedType("ChapterStory",BindingFlags.NonPublic);
            var story=JsonUtility.FromJson(script.text,type);
            var pages=(Array)type.GetField("epilogue").GetValue(story);
            if(pages.Length!=(minister?43:57))throw new Exception("Page count");
            var frames=new HashSet<string>();
            for(int i=0;i<pages.Length;i++) {
                var page=pages.GetValue(i);
                var frame=(string)page.GetType().GetField("scene").GetValue(page);
                frames.Add(frame);
                if(!Resources.Load<Texture2D>("Story/"+frame)||!Resources.Load<AudioClip>("PrototypeAudio/"+(minister?"MinisterVoice":"ProdigalVoice")+"/"+i))throw new Exception("Missing page asset "+i);
            }
            if(frames.Count!=5)throw new Exception("Frame count");
        }
        Debug.Log("PASS five scenes per hero, all 100 voiced pages, 60 seasonal and regular playlist draws.");
    }
}}
