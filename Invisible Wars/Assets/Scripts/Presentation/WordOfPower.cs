using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using UnityEngine;
using UnityEngine.UI;
using U=InvisibleWars.TriviaBattle.Tactical.Unit;
using static UnityEngine.Mathf;
namespace InvisibleWars {
public sealed partial class BoardPrototypeController {
 static string WordPath(string name){
#if UNITY_EDITOR
  return Path.Combine(Application.dataPath,"../../art/Word",name);
#else
  return Path.Combine(Application.dataPath,"../Word",name);
#endif
 }
 static AudioClip wordClip;
 static AudioClip WordAudio(){
  if(wordClip)return wordClip;
  byte[] bytes=File.ReadAllBytes(WordPath("Word.wav"));
  float[] pcm=new float[(bytes.Length-44)/2];
  for(int i=0;i<pcm.Length;i++)pcm[i]=BitConverter.ToInt16(bytes,44+2*i)/32768f;
  wordClip=AudioClip.Create("Living Scripture",pcm.Length,1,48000,false);
  wordClip.SetData(pcm,0);return wordClip;
 }
 IEnumerator WordFall(Figure f,U u){
  if(plates.TryGetValue(u,out var plate)&&plate)plate.gameObject.SetActive(false);
  if(f.captive!=null||IdolBearerFormation&&u==tactics.Foes[0]&&battleStage.TacticalFreedVillager)yield break;
  if(f.Creature!=null)prototypeAudio.PlayCreature(f.Creature,"Defeat");
  if(!reduceStoryMotion&&f.Fall!=null)foreach(var pose in f.Fall){
   if(pose)f.Image.texture=pose;
   for(float t=0;t<.065f;){yield return null;if(!MenuIsOpen)t+=Time.deltaTime;}
  }
  f.Image.gameObject.SetActive(false);f.Shade.gameObject.SetActive(false);
 }
 IEnumerator WordCast(Figure hero,Figure foe,U unit,string result,Action contact){
  bool quiet=reduceStoryMotion,hit=result.Contains("−");
  var origin=theater.anchoredPosition;
  Vector2 size=theater.rect.size;
  var allocated=new List<Texture2D>();
  Texture2D Read(string key,int i){
   string file=WordPath(key+i.ToString("00")+".png");
   if(!File.Exists(file))return null;
   var tex=new Texture2D(2,2,TextureFormat.RGBA32,false){wrapMode=TextureWrapMode.Clamp};
   tex.LoadImage(File.ReadAllBytes(file),true);allocated.Add(tex);return tex;
  }
  RawImage Layer(string label){
   var r=new GameObject(label,typeof(RectTransform),typeof(RawImage)).GetComponent<RawImage>();
   r.transform.SetParent(theater,false);r.raycastTarget=false;return r;
  }
  void At(RawImage r,Vector2 p,float s){
   r.rectTransform.anchorMin=r.rectTransform.anchorMax=Vector2.zero;
   r.rectTransform.sizeDelta=new Vector2(s,s);r.rectTransform.anchoredPosition=p;
  }
  Vector2 Base(Figure f){
   var r=f.Image.rectTransform;
   return (Vector2)theater.InverseTransformPoint(r.TransformPoint(new Vector2(r.rect.center.x,r.rect.yMin)))-theater.rect.min;
  }
  Canvas.ForceUpdateCanvases();
  var start=Base(hero);var end=Base(foe);
  float h=hero.Image.rectTransform.rect.height;
  var chest=end+Vector2.up*(foe.Image.rectTransform.rect.height*(foe.Creature!=null?.43f:.49f));
  var palm=start+h*new Vector2(.31f,.56f);
  Vector2 aim=(chest-palm).normalized;
  float gap=Vector2.Distance(palm,chest);
  string pose=EquippedCombatClip;
  if(!File.Exists(WordPath(pose+"00.png")))pose="OakStaff";
  string recoil=foe.Celestial?"Hit"+BattleStage.CelestialNames[(int)chapter]:
    unit.Data.Rank==3||tactics.TwinCaptors||foe.Creature!=null||ScriptedSoloFormation&&tactics.Foes.Count==1?"":"Hit"+BoardActors.EnemyArtPrefix(unit.Data.Type);
  var shade=Layer("Twilight");shade.transform.SetAsFirstSibling();RpgUi.Place(shade.rectTransform,-.3f,-.3f,1.3f,1.3f);
  var fx=new GameObject("Word of Power",typeof(RectTransform),typeof(WordFx)).GetComponent<WordFx>();
  fx.transform.SetParent(theater,false);fx.raycastTarget=false;RpgUi.Place(fx.rectTransform,0,0,1,1);
  fx.dir=aim;fx.palm=palm;fx.staff=start+h*new Vector2(-.077f,.136f);fx.ground=end+Vector2.up*(.20f*foe.Image.rectTransform.rect.height);
  fx.hit=chest;fx.h=h;fx.landed=hit;
  var flash=Layer("Word silhouette");
  flash.transform.SetParent(foe.Image.transform,false);
  RpgUi.Place(flash.rectTransform,0,0,1,1);
  var gleam=new Material(Resources.Load<Shader>("WordLight"));
  flash.material=gleam;flash.uvRect=foe.Image.uvRect;flash.color=Color.clear;
  var bible=Layer("Living Word");
  var glyphs=new RawImage[quiet?0:22];
  for(int i=0;i<glyphs.Length;i++){
   glyphs[i]=Layer("Letter");glyphs[i].texture=Read("Letter",i);
  }
  var label=GearPanel(theater,"Word impact",0,0,0,0,Color.clear);
  ShopText(label,result,0,0,1,1,25,Color.white);
  label.gameObject.SetActive(false);
  var audio=fx.gameObject.AddComponent<AudioSource>();audio.playOnAwake=false;
  audio.volume=prototypeAudio.MusicMuted?0:prototypeAudio.MusicVolume;
  audio.clip=WordAudio();
  bool shown=false,paused=false;
  int prior=-1;
  var oldHero=hero.Image.texture;var oldFoe=foe.Image.texture;
  try{
   if(!quiet)audio.Play();
   for(float elapsed=0;elapsed<(quiet?.64f:2.4f);){
    if(MenuIsOpen){if(!paused)audio.Pause();paused=true;yield return null;continue;}
    if(paused){audio.UnPause();paused=false;}
    float t=quiet?1.44f:elapsed;
    audio.volume=prototypeAudio.MusicMuted?0:prototypeAudio.MusicVolume;
    float U(float a,float b)=>Mathf.InverseLerp(a,b,t);
    float a=U(.45f,.64f)*(1-U(1.98f,2.27f));
    shade.color=new Color(.035f,.018f,.093f,.22f*U(0,.42f)*(1-U(1.83f,2.4f)));
    int k=Clamp(FloorToInt((t+.0001f)*30),0,72);
    if(k!=prior){
     hero.Image.texture=Read(pose,k)??hero.Idle;
     if(a>0)bible.texture=Read("Book",Clamp(k,13,68));
     if(k>=51&&hit){
      int m=Clamp(k-51,0,19);
      var hurt=recoil==""?null:Read(recoil,m);
      if(!hurt&&foe.Hit?.Length>0&&m<12)hurt=foe.Hit[Min(foe.Hit.Length-1,m*foe.Hit.Length/12)];
      foe.Image.texture=hurt??foe.Idle;
     }
     prior=k;
    }
    Vector2 book=start+h*new Vector2(.32f,.447f+.023f*Sin(6*t));
    At(bible,book,.49f*h);bible.color=new Color(1,1,1,.89f*a);
    float launch=U(1.45f,1.63f),pass=U(1.7f,1.91f);
    float range=Min(.88f*h,gap*.74f);
    Vector2 point=palm+aim*(Lerp(range,gap,launch*launch)+.46f*h*pass);
    if(!hit)point+=Vector2.up*h*(.09f+.40f*launch);
    fx.t=t;fx.book=book;fx.tip=point;fx.SetVerticesDirty();
    for(int i=0;i<glyphs.Length;i++){
     float j=i/22f,birth=.49f+.36f*j;
     float r=U(birth,1.1f),merge=Pow(U(1.16f,1.43f),2),rise=U(1.71f,2.37f);
     float theta=i*2.4f+5*r*r,z=Sin(theta),speed=Sin(76*i);
     var p=book+h*r*new Vector2(.24f*Cos(theta)+.08f,.08f+.25f*j+.08f*z);
     Vector2 q=point+aim*h*(-.72f+.65f*Repeat(j+.43f*U(1.42f,1.76f),1))+
         h*new Vector2(.28f*speed*rise,.035f*z+rise*(.16f+.36f*j));
     var g=glyphs[i];
     At(g,Vector2.Lerp(p,q,merge),h*Lerp(.077f+.019f*z,.046f+.02f*rise,merge));
     g.rectTransform.localRotation=Quaternion.Euler(0,42*Cos(theta),32*speed+rise*120);
     g.color=new Color(1,.83f+.17f*z,.27f+.33f*z,U(birth,birth+.08f)*(.85f+.15f*z)*(1-.45f*merge+.44f*rise)*(1-U(2,2.34f)));
    }
    if(!shown&&(quiet?elapsed>=.26f:t>=1.63f)){
     shown=true;contact();label.gameObject.SetActive(true);
     if(hit&&foe.Creature!=null)prototypeAudio.PlayCreature(foe.Creature,"Hit");
    }
    if(shown){
     float x=chest.x/size.x,y=(chest.y+h*(.245f+.083f*U(1.7f,2.26f)))/size.y;
     RpgUi.Place(label,x-.15f,y-.036f,x+.15f,y+.036f);
     if(!quiet&&hit){
      float shock=1-U(1.64f,1.85f);
      theater.anchoredPosition=origin+shock*h*.011f*new Vector2(Cos(t*81),Sin(t*57));
      flash.texture=foe.Image.texture;flash.color=new Color(1,1,1,.86f*shock);
     }
    }
    yield return null;
    {
     float next=elapsed+Min(.04f,Time.deltaTime);
     if(!quiet&&elapsed<1.63f&&next>=1.63f)next=1.63f;
     elapsed=next;
    }
   }
  }finally{
   if(theater)theater.anchoredPosition=origin;
   if(hero.Image)hero.Image.texture=oldHero;
   if(foe.Image){foe.Image.texture=oldFoe;foe.Image.color=foe.Tint;}
   foreach(var g in glyphs)if(g)Destroy(g.gameObject);
   Destroy(flash.gameObject);Destroy(gleam);Destroy(label.gameObject);Destroy(shade.gameObject);Destroy(bible.gameObject);Destroy(fx.gameObject);
   foreach(var tex in allocated)Destroy(tex);
  }
 }
}
}
