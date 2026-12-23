using System;
using System.IO;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using TMPro;
namespace InvisibleWars.Editor
{
    // Isolated editor presentation: no campaign controllers, saves, combat RNG or encounter activation.
    public static class DarknessPairReview
    {
        static readonly string Folder=Path.GetFullPath("../work/darkness-creatures");
        static readonly (string Name,int Count)[] Clips={ ("Idle",24),("Walk",16),("Attack",16),("Roar",20),("Pounce",16),("Hit",10),("Stun",16),("Defeat",20),("Appear",12),("Vanish",12) };
        static Sprite Image(Texture2D texture,float scale,Vector2 pivot)=>Sprite.Create(texture,new Rect(0,0,texture.width,texture.height),pivot,texture.height/scale,0,SpriteMeshType.FullRect);
        static SpriteRenderer Figure(string name,Sprite sprite,Vector3 position,int order)
        {var o=new GameObject(name).AddComponent<SpriteRenderer>();o.sprite=sprite;o.transform.position=position;o.sortingOrder=order;return o;}
        static TMP_Text Label(string text,Vector3 position,float size)
        {var t=new GameObject(text).AddComponent<TextMeshPro>();t.font=Resources.Load<TMP_FontAsset>("Fonts & Materials/LiberationSans SDF");t.text=text;t.fontSize=size;t.alignment=TextAlignmentOptions.Center;t.rectTransform.sizeDelta=new Vector2(17,1);t.transform.position=position;t.sortingOrder=20;return t;}
        public static void Run()
        {
            Directory.CreateDirectory(Folder);EditorSceneManager.NewScene(NewSceneSetup.EmptyScene,NewSceneMode.Single);
            var camera=new GameObject("Review camera").AddComponent<Camera>();camera.orthographic=true;camera.orthographicSize=4.5f;camera.aspect=16f/9;camera.transform.position=new Vector3(0,0,-10);camera.backgroundColor=new Color(.035f,.04f,.065f);camera.clearFlags=CameraClearFlags.SolidColor;
            var background=Figure("Genesis battlefield",Image(Resources.Load<Texture2D>("Battlefields/Genesis"),9,Vector2.one*.5f),Vector3.zero,-10);
            var human=Resources.Load<Texture2D>("PrototypeArt/BoardWarrior");
            var reference=Figure("Human scale reference",Image(human,4.6f,new Vector2(.5f,.3f)),new Vector3(-4,-1.3f),1);
            Label("HUMAN REFERENCE",new Vector3(-4,-2.25f),2);
            var actor=Figure("Original creature",null,new Vector3(1,-1.3f),2);
            var marker=Figure("Map-scale creature",null,new Vector3(6,1.65f),3);marker.transform.localScale=Vector3.one*.27f;
            Label("MAP SCALE",new Vector3(6,.7f),1.7f);
            var heading=Label("ORIGINAL DARKNESS CREATURES",new Vector3(0,3.7f),3);
            var caption=Label("",new Vector3(0,-3.35f),2.6f);
            Label("VISUAL PROTOTYPES / Campaign activation pending review",new Vector3(0,-4f),1.7f);
            var shade=new Texture2D(64,32,TextureFormat.RGBA32,false);
            for(int y=0;y<32;y++)for(int x=0;x<64;x++){float r=new Vector2((x-31.5f)/31.5f,(y-15.5f)/15.5f).magnitude;shade.SetPixel(x,y,new Color(.025f,.015f,.035f,Mathf.Clamp01(1-r)*.65f));}shade.Apply();
            var shadow=Figure("Ground contact shadow",Image(shade,.33f,Vector2.one*.5f),actor.transform.position,0);shadow.transform.localScale=new Vector3(2.5f,1,1);
            var target=RenderTexture.GetTemporary(1280,720,24);var frame=new Texture2D(1280,720,TextureFormat.RGBA32,false);var oldActive=RenderTexture.active;camera.targetTexture=target;
            int frames=0;
            try
            {
                using(var movie=new UnityEditor.Media.MediaEncoder(Path.Combine(Folder,"DarknessPair.mp4"),new UnityEditor.Media.VideoTrackAttributes{frameRate=new UnityEditor.Media.MediaRational(30),width=1280,height=720,includeAlpha=false}))
                foreach(string kind in new[]{"UncleanSpirit","RoaringLion"})
                {
                    heading.text=kind=="UncleanSpirit"?"UNCLEAN SPIRIT":"ROARING LION";
                    foreach(bool night in new[]{false,true})
                    {
                        background.color=night?new Color(.43f,.51f,.67f):Color.white;
                        foreach(var clip in Clips)
                        {
                            var poses=new Sprite[clip.Count];
                            for(int i=0;i<poses.Length;i++)
                            {
                                var texture=Resources.Load<Texture2D>($"DarknessCreatures/{kind}/{clip.Name}/{i:000}");
                                if(!texture||texture.width!=384||texture.height!=384)throw new Exception("Missing creature frame "+kind+clip.Name+i);
                                poses[i]=Image(texture,4.6f,new Vector2(.5f,.299f));
                            }
                            int count=clip.Name=="Idle"?60:clip.Name=="Walk"?60:Mathf.RoundToInt(clip.Count*1.5f);
                            caption.text=clip.Name+" / "+(night?"night":"day");
                            for(int i=0;i<count;i++)
                            {
                                float t=i/(float)(count-1);bool loop=clip.Name is "Idle" or "Walk" or "Stun";
                                int pose=loop?(int)(i*20f/30)%poses.Length:Mathf.Min(poses.Length-1,(int)(t*poses.Length));
                                actor.sprite=marker.sprite=poses[pose];
                                float travel=clip.Name=="Walk"?Mathf.Sin(t*Mathf.PI)*-2:clip.Name is "Attack" or "Pounce"?Mathf.Sin(t*Mathf.PI)*-1.25f:0;
                                actor.transform.position=new Vector3(1+travel,-1.3f);shadow.transform.position=actor.transform.position;
                                float alpha=clip.Name=="Appear"?t:clip.Name=="Vanish"?1-t:clip.Name=="Defeat"?1-Mathf.SmoothStep(0,1,(t-.5f)*2):1;
                                actor.color=marker.color=new Color(night?.78f:1,night?.82f:1,1,alpha);shadow.color=new Color(1,1,1,alpha);
                                camera.Render();RenderTexture.active=target;frame.ReadPixels(new Rect(0,0,1280,720),0,0);frame.Apply();
                                if(!movie.AddFrame(frame))throw new Exception("Creature movie rejected frame");frames++;
                                if(i==count/2&&clip.Name is "Idle" or "Attack" or "Roar")File.WriteAllBytes(Path.Combine(Folder,kind+"-"+clip.Name+"-"+(night?"night":"day")+".png"),frame.EncodeToPNG());
                            }
                            foreach(var sprite in poses)UnityEngine.Object.DestroyImmediate(sprite);
                        }
                    }
                }
                Debug.Log($"DarknessPairReview PASS: two original creatures, ten clips each, day/night and map scale, {frames} movie frames. Isolated art playback only; campaign rules and spawn activation unchanged.");
            }
            finally{camera.targetTexture=null;RenderTexture.active=oldActive;RenderTexture.ReleaseTemporary(target);UnityEngine.Object.DestroyImmediate(frame);}
        }
    }
}
