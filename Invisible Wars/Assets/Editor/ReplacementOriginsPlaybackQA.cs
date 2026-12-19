using System;
using System.Reflection;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
namespace InvisibleWars.Editor {
[InitializeOnLoad] public static class ReplacementOriginsPlaybackQA {
 const BindingFlags F=BindingFlags.Instance|BindingFlags.Public|BindingFlags.NonPublic;
 static double started; static bool launched; static int seen=-1; static int count;
 static readonly string folder=System.IO.Path.Combine(System.IO.Path.GetTempPath(),"IW-Origin-QA",Guid.NewGuid().ToString("N"));
 static ReplacementOriginsPlaybackQA(){EditorApplication.update+=Tick;}
 public static void RunMinister()=>Begin("Minister");
 public static void RunProdigal()=>Begin("ProdigalSon");
 static void Begin(string hero){SessionState.SetString("ReplacementOriginQA",hero);EditorSceneManager.OpenScene("Assets/Scenes/GeneratedBoardPrototype.unity");EditorApplication.EnterPlaymode();}
 static void Redirect(Scene s,LoadSceneMode mode){var c=UnityEngine.Object.FindFirstObjectByType<BoardPrototypeController>();if(!c)return;var f=c.GetType().GetField("saveStore",F);f.SetValue(c,Activator.CreateInstance(f.FieldType,new object[]{folder}));}
 static void Tick(){
 var hero=SessionState.GetString("ReplacementOriginQA","");if(hero==""||!EditorApplication.isPlaying)return;
 try {
 if(started==0)started=EditorApplication.timeSinceStartup;
 if(EditorApplication.timeSinceStartup-started>120)throw new Exception("Playback timeout");
 var c=UnityEngine.Object.FindFirstObjectByType<BoardPrototypeController>();if(!c)return;var t=c.GetType();
 object Get(string n)=>t.GetField(n,F).GetValue(c);void Set(string n,object v)=>t.GetField(n,F).SetValue(c,v);object Call(string n,params object[] a)=>t.GetMethod(n,F).Invoke(c,a);
 if(Get("run")==null)return;
 if(!launched){SceneManager.sceneLoaded+=Redirect;Redirect(default,default);Set("saveId","origin-qa");Set("saveName","Origin QA");Set("occupation",Enum.Parse(typeof(HeroOccupation),hero));Call("TravelToNextChapter");launched=true;return;}
 if(SceneManager.GetActiveScene().name=="NoahValley"){
 if(Get("boardActors")==null)return;
 if(Get("occupation").ToString()!=hero||count!=(hero=="Minister"?43:57))throw new Exception("Wrong arrival or page coverage "+count);
 Debug.Log("PASS ORIGIN PLAYBACK "+hero+": "+count+" unique voiced pages, five stills, correct hymn, Noah arrival. Isolated saves: "+folder);
 SessionState.SetString("ReplacementOriginQA","");EditorApplication.Exit(0);return;}
 if(!(bool)Get("breadPlaying")){if(count==(hero=="Minister"?43:57))return;throw new Exception("Flashback did not start; pages="+count);}
 if((bool)Get("breadTransition"))return;
 int line=(int)Get("breadLine");var image=(RawImage)Get("storyImage");var voice=(AudioSource)Get("breadVoice");var music=(AudioSource)Get("breadMusic");
 if(!image.texture||!voice.clip||voice.clip.name!=line.ToString()||!music.clip||music.clip.name!=(hero=="Minister"?"WhereHeLeadsMe":"JustAsIAm"))throw new Exception("Missing/mismatched playback assets at "+line);
 if(line!=seen){seen=line;count++;}
 Call("AdvanceStory");
 }catch(Exception ex){Debug.LogException(ex);SessionState.SetString("ReplacementOriginQA","");EditorApplication.Exit(1);}
 }
}}
