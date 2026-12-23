using System;
using System.Collections.Generic;
using UnityEngine;
namespace InvisibleWars
{
    // Shared immutable resources: do not destroy these when a battle ends.
    internal static class DarknessCreatureArt
    {
        static readonly Dictionary<string,Texture2D[]> clips=new();
        static readonly Dictionary<string,Sprite> sprites=new();
        internal static Texture2D[] Frames(string creature,string clip)
        {
            string key=creature+"/"+clip;
            if(clips.TryGetValue(key,out var result))return result;
            int count=clip switch {"Idle"=>24,"Walk" or "Attack" or "Pounce" or "Stun"=>16,"Roar" or "Defeat"=>20,"Hit"=>10,"Appear" or "Vanish"=>12,_=>throw new ArgumentException(clip)};
            result=new Texture2D[count];
            for(int i=0;i<count;i++)result[i]=Resources.Load<Texture2D>($"DarknessCreatures/{key}/{i:000}") ?? throw new InvalidOperationException($"Missing creature frame {key}/{i:000}");
            return clips[key]=result;
        }
        internal static Sprite Sprite(string creature,string clip,int index,float height=1)
        {
            var frames=Frames(creature,clip);index=Mathf.Clamp(index,0,frames.Length-1);
            string key=$"{creature}/{clip}/{index}/{height}";
            if(!sprites.TryGetValue(key,out var sprite))sprites[key]=sprite=UnityEngine.Sprite.Create(frames[index],new Rect(0,0,384,384),new Vector2(.5f,.299f),384/height);
            return sprite;
        }
    }
}
