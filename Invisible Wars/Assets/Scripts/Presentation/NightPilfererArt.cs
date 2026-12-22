using System;
using System.Collections.Generic;
using UnityEngine;
namespace InvisibleWars
{
    // Approved creature clips shared by campaign combat and map playback.
    internal static class NightPilfererArt
    {
        internal static readonly Dictionary<string,int> Clips=new(){
            {"Idle",24},{"Run",12},{"Scramble",12},{"Inspect",20},{"Grab",12},{"Silver",12},
            {"Hit",8},{"Escape",16},{"Defeat",20},{"Appear",12},{"Vanish",12},{"Retreat",12}};
        static readonly Dictionary<string,Texture2D[]> cache=new();
        internal static Texture2D[] Frames(string name)
        {
            if(cache.TryGetValue(name,out var frames))return frames;
            frames=new Texture2D[Clips[name]];
            for(int i=0;i<frames.Length;i++){
                frames[i]=Resources.Load<Texture2D>($"NightPilferer/{name}/{i:000}");
                if(!frames[i])throw new InvalidOperationException($"Missing Night Pilferer {name} {i}");
            }
            return cache[name]=frames;
        }
    }
}
