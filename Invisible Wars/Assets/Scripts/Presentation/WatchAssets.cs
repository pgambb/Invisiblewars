using System;
using System.IO;
using System.Linq;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using T=InvisibleWars.TriviaBattle.Tactical;
using S=InvisibleWars.TriviaBattle.Tactical.Skill;
namespace InvisibleWars {
internal static class WatchAssets {
 internal static readonly string[] Growth={"","Burden Bearer, Stand Firm and Hold Ground","Altar Call","Watchman’s Warning","Going Live","Mighty Man of Valor","Greater Stand Firm","Wrecking Ball","Unshakeable","Gates of Gaza","Pillars of Strength","Iron Grip","Sixth Conviction link","Second Wind","Greater Altar Call","The Spirit of the Lord"};
 internal const string Actions="<b>Hook Strike</b> deals physical damage and spends whole points from your chain on the primary target.\n\n<b>Stand Firm</b> costs 2 Faith. Block and counter the selected attacker. At level 6 a complete stop adds 1 damage.\n\n<b>Hold Ground</b> gives up an attack. Repeat until Burden is full. On repeats, correct defenses earn only Burden. Land a physical hit to reset.\n\n<b>Altar Call</b> finishes weakened foes. Answer correctly, then roll for the hook. Commit Faith and whole Burden even on failure. Guard and evasion still apply.";
 internal static string Passives=>"<b>Burden Bearer</b> stores half of active prevention, up to 3/4/5/6. Each whole Burden absorbs 1 damage per direct hit, up to 3. A wrong attack answer pauses defensive rewards until a physical hit or Hold Ground.\n\n<b>Conviction</b> rewards correct defense, perfect phases and interrupts. Gain at most two per round.\n\n"+string.Join("\n",Growth.Select((s,i)=>i+"   "+s).Skip(2));
 internal static string Name(string id)=>id switch{"Call"=>"Altar Call","Hook"=>"Hook Strike","Stand"=>"Stand Firm","Hold"=>"Hold Ground","Live"=>"Going Live","Unshake"=>"Unshakeable","Wall"=>"Barricade","Spirit"=>"Spirit","Ball"=>"Wrecking Ball","Valor"=>"Mighty Man of Valor","Warning"=>"Watchman’s Warning",_=>id};
 internal static string BallDescription=>
  $"Ground slam targets all enemies. Base damage {string.Join("/",Enumerable.Range(1,4).Select(T.BallBaseDamage))} each. " +
  $"Base stun {string.Join("/",Enumerable.Range(1,4).Select(T.BallBaseStun))}% for one action. At 3+ links, Guard −1 for the hit check.";
 internal static string Forecast(string id,int v,T t){
  if(id=="Call"){
   int low=t.CallForecast(t.Focus,v),high=t.CallForecast(t.Focus,v,t.Weapon);
   return high>low?$"{low}-{high} HP":low==0?"Blocked":low+" HP";
  }
  if(id=="Ball"){
   var odds=t.ChainTargetsFor(true).Select(x=>t.BallStunChance(x,v)).ToArray();
   int low=odds.Length==0?0:odds.Min(),high=odds.Length==0?0:odds.Max();
   return $"{T.BallBaseDamage(v)} base each · Stun {(low==high?$"{low}%":$"{low}–{high}%")}";
  }
  string raw=id switch{"Stand"=>"Counter","Dodge"=>"Evade","Block"=>"Block","Unshake"=>"Pool 8","Warning"=>"3 phases","Wall"=>"10 HP","Valor"=>t.Second==null?"6":"5 / 3","Hurl"=>"5 / 3","Pillars"=>(v+1)+" / "+(v==1?1:v==4?3:2),_=>"Hook"};
  if(id=="Valor"){
   string odds=t.ValorChance(t.Focus,v)+"%"+(t.Second==null?"":" / "+t.ValorChance(t.Second,v)+"%");
   return raw+(t.PullBank>0?$" (+{t.PullBank})":"")+" · Stun "+odds;
  }
  return !t.Defense&&id!="Wall"&&id!="Warning"&&t.Bank>=100&&!t.ReserveStatus.Contains("Deposits")?raw+" +"+t.Bank/100:raw;
 }
 [Serializable] internal class Marker{public string id;public float x,y,fx,fy,bx,by;}
 [Serializable] class Sheet{public Marker[] frames;}
 static Dictionary<string,Marker> poses, warningPoses;
 internal static Marker Pose(string id){
  if(id.StartsWith("Warning",StringComparison.Ordinal)){
   warningPoses??=JsonUtility.FromJson<Sheet>(File.ReadAllText(Path.Combine(Root,"warning-motion.json"))).frames.ToDictionary(p=>p.id);
   return warningPoses[id];
  }
  poses??=JsonUtility.FromJson<Sheet>(File.ReadAllText(Path.Combine(Root,"motion.json"))).frames.ToDictionary(p=>p.id);
  return poses[id];
 }
#if UNITY_EDITOR
 internal static string Root=>Path.GetFullPath(Path.Combine(Application.dataPath,"../../art/Watchman"));
#else
 internal static string Root=>Path.GetFullPath(Path.Combine(Application.dataPath,"../Watchman"));
#endif
 static readonly Dictionary<string,Texture2D> cache=new();
 static Texture2D gate;
 internal static Texture2D Gate{get{
  if(!gate){gate=new Texture2D(2,2,TextureFormat.RGBA32,false);gate.LoadImage(File.ReadAllBytes(Path.Combine(Root,"Drubles","Wall62.png")),true);}
  return gate;
 }}
 internal static Rect Cell(int n)=>new Rect((n%2)*.5f+.0025f,n%4<2?.5025f:.0025f,.495f,.495f);
 internal static void Family(RawImage image){image.texture=Resources.Load<Texture2D>("Story/WatchSequence3");image.uvRect=Cell(11);}
 internal static Texture2D Actor(string name){
  int i=0;
  if(name.Length>=3)int.TryParse(name.Substring(name.Length-2),out i);
  int gear=0;
  foreach(char c in name.Split('_')[0])if(c>='0'&&c<='4')gear=c-'0';
  string key=name.Contains("Walk")?"Walk"+(i%16).ToString("00"):name.Contains("Portrait")?"Portrait":name.Contains("Fall")||name.Contains("Defeat")?"Defeat"+Math.Min(32,i*6).ToString("00"):name.Contains("Hit")?"Hit"+Math.Min(30,i*6).ToString("00"):name.Contains("Attack")?"Strike"+Math.Min(35,i*3).ToString("00"):(name.Contains("Lit")?"L":"G")+gear+"_"+(i%7).ToString("00");
  if(cache.TryGetValue(key,out var frame)&&frame)return frame;
  var path=Path.Combine(Root,"Board",key+".png");
  if(!File.Exists(path))path=Path.Combine(Root,"Board","G0_00.png");
  if(!File.Exists(path))return null;
  frame=new Texture2D(2,2,TextureFormat.RGBA32,false){name=key,wrapMode=TextureWrapMode.Clamp};
  frame.LoadImage(File.ReadAllBytes(path),true);
  return cache[key]=frame;
 }
}
public sealed partial class BoardPrototypeController {
 Button watchPhoto;
 RectTransform photoPanel;
 void WatchPhoto(){
  if(photoPanel){photoPanel.gameObject.SetActive(true);photoPanel.SetAsLastSibling();return;}
  photoPanel=GearPanel(characterSheet,"Family photograph",.17f,.045f,.83f,.95f,new Color(.05f,.09f,.14f,1));
  var pic=new GameObject("Family",typeof(RectTransform),typeof(RawImage)).GetComponent<RawImage>();
  pic.transform.SetParent(photoPanel,false);RpgUi.Place(pic.rectTransform,.035f,.26f,.965f,.97f);
  WatchAssets.Family(pic);pic.raycastTarget=false;
  ShopText(photoPanel,"Four reasons to come home. One reason to go.",.02f,.135f,.98f,.26f,22,RpgUi.Ivory);
  AddButton("Put away",photoPanel,.33f,.67f,()=>photoPanel.gameObject.SetActive(false),.02f,.13f);
 }
 // Idle crop is exactly one half the height of the action canvas. Preserve pixel scale and boot origin.
 const float ActorHeight=.552f;
 string watchSkill="Hook";
 T.Shot watchShot;
 bool watchMemory;
 List<Choice> WatchChoices(){
  var t=tactics;
  var list=new List<Choice>();
  foreach(var option in t.Menu().Skip(1)){
   var o=option;
   string details=o.id switch{
    "Hold"=>!o.legal?"":(t.heldLast?"Hold again. Correct defenses build only Burden until you land a hit.":"Give up this attack. Defend normally. You can keep holding until Burden is full."),
    "Block"=>"Block the incoming attacks.",
    "Stand"=>"Counter the selected attacker. A perfect stop adds one at level 6.",
    "Unshake"=>"Spend 5 Conviction for up to 8 prevention across this defense. Return up to 4 per source.",
    "Call"=>$"{t.PullChance(t.Focus)}% pull. Spend {t.PullBank} Burden even if you miss. Weaken foes to improve odds.",
    "Warning"=>"3 Faith. Answer correctly for 3 enemy phases. Correct defenses reduce enemy Strike by 1. Each phase absorbs 1 damage (2 at 3+ links), shared with the altar even on a miss.",
    "Live"=>"Hook plus three rounds of extra damage and eligible Faith. Mistakes shorten it.",
    "Valor"=>"Deal 6 base damage solo or 5 to the primary and 3 to the second enemy. Each hit may stun a survivor for one action. See the odds for each difficulty.",
    "Ball"=>WatchAssets.BallDescription,
    "Wall"=>"Protect yourself and an active altar with a shared 10 HP gate for three phases.",
    "Hurl"=>"Strike two neighbors and remove temporary wards.",
    "Pillars"=>"Strike up to four, break wards and test stun resistance. Three-round cooldown.",
    "Spirit"=>"Once per battle. Spend 5 links and 12 Faith for three attacks and three defenses.",
    "Reserve"=>"Reserve 6 current and maximum Faith. Freeze the chain. Store half your active prevention as healing.",
    "Cancel"=>"Lose stored healing. No Faith refund. Deposits stay spent.",
    "Release"=>"Restore stored whole HP once. Resume the chain without spending your attack.",
    _=>"Avoid incoming attacks with a shared defense answer."
   };
   list.Add(new Choice{Name=o.title,Icon=9,Cost=o.price,Hint=details,WatchPreview=o.id is "Ball" or "Valor"?o.id:null,
    Reason=o.legal?null:o.id=="Hold"?t.HoldReason:"Unavailable this phase",Run=()=>WatchSelect(o)});
  }
  if(!t.Defense&&t.Level>=5&&t.Taunter==null&&t.Living.Count(x=>!x.InPit)>2)
   list.Add(new Choice{Name="Select Second Target",Hint="Cycle Valor’s second enemy without spending a turn. Primary: "+Title(t.Focus)+" · Second: "+Title(t.Second),Icon=9,
    Run=()=>{t.CyclePair();if(t.Menu().Any(x=>x.id=="Valor"&&x.legal)){watchSkill="Valor";tactic=S.Attack;}DisplayTactics();ToggleList("Skills");}});
  return list;
 }
 void WatchSelect(T.Choice o){
  var t=tactics;
  CloseFlyout();
  if(o.free||o.id=="Hold"){
   t.Play(o.id,1,true);
   t.Book.SyncFormation(t);
   if(o.id=="Hold"){if(t.Finished)FinishFormation();else NewPhase();return;}
   if(o.id=="Release"){StartCoroutine(WatchRelease());return;}
   DisplayTactics();return;
  }
  watchSkill=o.id;tactic=t.Defense?o.id=="Dodge"?S.Dodge:S.Block:S.Attack;DisplayTactics();
 }
 IEnumerator WatchRelease(){
  playingMoves=true;OnlyPlates();
  yield return WatchClip("Wind",69,null,null,watchMemory?"Wind":"Memory");
  watchMemory=true;playingMoves=false;DisplayTactics();
 }
 void WatchHud(T t,CombatDockView dock){
  if(t.GateHP>0&&cast.TryGetValue(t.Hero,out var guard)){
   var gate=new GameObject("Gates of Gaza",typeof(RectTransform),typeof(RawImage)).GetComponent<RawImage>();
   gate.transform.SetParent(tagLayer,false);gate.raycastTarget=false;gate.texture=WatchAssets.Gate;
   var p=guard.Foot;float height=.37f*p.z,ww=height*.65f*theater.rect.height/Mathf.Max(1,theater.rect.width);
   gate.uvRect=new Rect(.299f,.266f,.136f,.372f);
   RpgUi.Place(gate.rectTransform,p.x+ww*.6f,p.y,p.x+ww*1.6f,p.y+height);
  }
  if(!t.Defense&&watchSkill=="Ball"){
   int faith=t.Menu().First(x=>x.id=="Ball").price;
   dock.Intent.text=$"All Enemies · {faith} Faith";
  }else if(!t.Defense&&watchSkill=="Valor"){
   var second=t.ChainTargetsFor(false).FirstOrDefault(x=>x!=t.Focus);
   dock.Intent.text=second==null?"Single target":"Second · "+Title(second);
  }
  if(cast.TryGetValue(t.Hero,out var bearer))BurdenPlate(bearer.Foot,t.Bank,3+(t.Level-1)/4);
  if(!t.Defense&&watchSkill=="Call"&&t.Focus!=null){
   int odds=t.PullChance(t.Focus);
   bool sure=t.Level>=14&&4L*t.Focus.HP<=t.Focus.Max;
   bool earn=t.CanEarnFromCall;
   float h=earn?.76f:.58f;
   float bottom=layout.positions[(int)LayoutPart.ActionDock].y<.5f?1.11f:-.11f-h;
   var ribbon=GearPanel(control,"Altar Call odds",.316f,bottom,.684f,bottom+h,new Color(.024f,.043f,.101f,.96f));
   if(earn){
    ShopText(ribbon,"+1 Burden if the slam hits and the target survives",.01f,.016f,.99f,.25f,21,new Color(.55f,.95f,1f)).raycastTarget=false;
    ribbon=GearPanel(ribbon,"Odds",0,.232f,1,1,Color.clear);
   }
   var color=odds>=80?new Color(.45f,1f,.67f):odds>=50?new Color(1f,.84f,.27f):new Color(1f,.45f,.4f);
   var rating=ShopText(ribbon,$"{odds}%",.01f,.13f,.233f,.88f,48,color);
   rating.fontStyle=TMPro.FontStyles.Bold;rating.raycastTarget=false;
   var cost=t.Menu().First(c=>c.id=="Call").price;
   ShopText(ribbon,$"Altar Call   ·   {cost} Faith   ·   Target {t.Focus.HP}/{t.Focus.Max} HP",.215f,.53f,.995f,.97f,25,RpgUi.Gold).raycastTarget=false;
   string mod=sure?"Guaranteed pull":$"{T.PullBase(t.Focus.HP,t.Focus.Max)}% base + {t.PullBoost}% chain"+(t.Level>=14?" + 10%":"");
   ShopText(ribbon,mod+$"   ·   Spend {t.PullBank} Burden",.212f,.08f,.99f,.52f,22,Color.white).raycastTarget=false;
  }
  dock.Hero.text="Drubles   "+t.Conviction+"/"+(t.Level>=12?6:5)+" links";
  var label=dock.Extra;label.enableAutoSizing=true;label.fontSizeMin=10;
  label.richText=true;label.text=$"<b><color=#FFFFFF>Burden  {t.Bank/100f:0.##}/{3+(t.Level-1)/4}</color></b> · Soak {t.BurdenSoak}  "+(t.pausedGains?(t.CanHold?"Gains paused · hit or hold":"Gains paused · land a hit"):t.chainOnly&&t.ReserveStatus==""?"Burden only":t.ReserveStatus)+"  "+t.Buffs+(t.Siege?"  Altar "+run.AltarHp:"");
 }
 IEnumerator PresentWatch(T.Shot shot){
  var t=tactics;
  var aura=cast[t.Hero].BurdenAura;
  aura?.BeginShot(shot);
  var warning=GetWatchWarning();
  warning.Begin(shot);
  if(!shot.def){
   string id=shot.id;
   if(id=="Call"&&!shot.landed)id="Snag";else if(!shot.ok)id="Strike";
   if(id=="Hook")id="Strike";
   var n=id switch{"Call"=>78,"Snag"=>51,"Warning"=>72,"Live"=>45,"Valor"=>66,"Ball"=>69,"Wall"=>63,"Hurl"=>66,"Pillars"=>69,"Spirit"=>114,_=>36};
   if(!shot.ok&&shot.id is ("Valor" or "Ball" or "Warning")){
    var missed=WatchNotice(WatchAssets.Name(shot.id)+" · Failed",.5f,.28f,.36f);
    try{
     for(float elapsed=0;elapsed<.85f;){
      if(!MenuIsOpen&&Time.timeScale>0)elapsed+=Time.unscaledDeltaTime;
      yield return null;
     }
    }finally{if(missed)Destroy(missed.gameObject);}
   }
   else if(shot.contacts.Count>0)yield return PresentChain(shot,n);
   else yield return WatchClip(id,n,shot,null,!shot.ok||id=="Snag"?null:shot.charged?"Charged":id);
   if(id=="Live"||id=="Spirit")yield return WatchClip("Strike",36,shot,null,null);
   if(shot.liveRecipient is T.Unit recipient&&cast.TryGetValue(recipient,out var liveFigure)){
    var p=liveFigure.Foot;
    SetHealth(recipient,recipient.HP);
    var extra=WatchNotice("Going Live · −1 HP",p.x,Mathf.Min(.965f,p.y+.366f*p.z),.19f);
    try{
     for(float elapsed=0;elapsed<.68f;){
      if(!MenuIsOpen&&Time.timeScale>0){
       if(!recipient.Alive&&liveFigure.Fall?.Length>0)
        liveFigure.Image.texture=liveFigure.Fall[reduceStoryMotion?liveFigure.Fall.Length-1:Mathf.Min(liveFigure.Fall.Length-1,(int)(elapsed*12))]??liveFigure.Idle;
       else if(!reduceStoryMotion)WatchHurt(liveFigure,elapsed);
       elapsed+=Time.unscaledDeltaTime;
      }
      yield return null;
     }
    }finally{
     if(extra)Destroy(extra.gameObject);
     if(recipient.Alive&&liveFigure.Image)liveFigure.Image.texture=liveFigure.Idle;
    }
   }
  }else{
   int k=0;
   if(shot.hits.Length==0&&t.Siege&&shot.asked)yield return WatchClip(shot.ok?"Straight":"Failed",34,shot,null,shot.ok?"Full":"Failed");
   foreach(var hit in shot.hits){
    bool air=shot.id=="Block"&&hit.stop==hit.raw&&hit.kind==TableAttackKind.Melee;
    string id=shot.id=="Dodge"?shot.ok?"Dodge":"Hit":shot.id=="Unshake"&&shot.ok?"Unshake":hit.stop==0?"Failed":shot.id=="Stand"?"Stand":hit.stop<hit.raw?"Partial":hit.source.Data.Rank==3?"Upper":new[]{"Straight","Hook","Upper","Ground"}[(k+++shot.round)%4];
    yield return WatchClip(id,id=="Upper"?39:id=="Unshake"?36:34,shot,hit,air?shot.links>=3?"Air":"AirSoft":id=="Stand"||id=="Dodge"||id=="Unshake"?id:hit.stop==0?"Failed":hit.result);
   }
  }
  aura?.FinishShot();
  warning.End();
  SetFaith(t.Faith);
  foreach(var u in t.Foes.Concat(new[]{t.Hero})){
   if(!cast.TryGetValue(u,out var f))continue;
   SetHealth(u,u.HP);
   if(!u.Alive)FinishDefeatedFigure(u,f);
  }
  if(t.Finished&&t.Hero.Alive)yield return WatchClip("Victory",60,null,null,null);
  if(!t.Hero.Alive&&cast.TryGetValue(t.Hero,out var fallen)){
   fallen.Image.gameObject.SetActive(true);
   yield return WatchClip("Defeat",33,null,null,null);
   fallen.Image.gameObject.SetActive(false);
  }
 }
 static void WatchHurt(Figure f,float time){
  if(f.Hit!=null&&f.Hit.Length>0)f.Image.texture=f.Hit[Mathf.Min(f.Hit.Length-1,(int)(time*11))]??f.Idle;
 }
 IEnumerator WatchClip(string name,int frames,T.Shot shot,T.PunchHit hit,string sound){
  var t=tactics;
  var hero=cast[t.Hero];
  var img=hero.Image;var original=img.texture;var tex=new Texture2D(2,2,TextureFormat.RGBA32,false);
  var audio=img.gameObject.AddComponent<AudioSource>();
  audio.volume=prototypeAudio.MusicMuted?0:prototypeAudio.MusicVolume;
  bool warningCast=name=="Warning";
  var warning=GetWatchWarning();
  AudioSource horn=null;
  if(warningCast){
   horn=img.gameObject.AddComponent<AudioSource>();
   horn.volume=audio.volume*.48f;
   horn.clip=Resources.Load<AudioClip>("PrototypeAudio/Drubles/WarningHorn");
   if(sound!=null)audio.clip=Resources.Load<AudioClip>("PrototypeAudio/Drubles/WarningVoice");
  }
  if(sound!=null&&!warningCast)audio.clip=Resources.Load<AudioClip>("PrototypeAudio/Drubles/"+sound);
  if(audio.clip&&!reduceStoryMotion&&!warningCast)audio.Play();
  float pause=sound=="Memory"?4.1f:0;
  RectTransform insert=null;TMPro.TMP_Text words=null;
  if(!reduceStoryMotion&&(sound=="Memory"||name=="Call"||name=="Spirit"||warningCast)){
   bool picture=sound=="Memory";
   insert=GearPanel(theater,"Watchman cue",picture?.35f:.304f,picture?.31f:warningCast?.16f:.75f,picture?.69f:.696f,picture?.746f:warningCast?.233f:.836f,new Color(.033f,.068f,.093f,.94f));
   if(picture){
    var family=new GameObject("Photograph",typeof(RectTransform),typeof(RawImage)).GetComponent<RawImage>();
    family.transform.SetParent(insert,false);WatchAssets.Family(family);family.raycastTarget=false;
    RpgUi.Place(family.rectTransform,.02f,.235f,.98f,.98f);
   }
   words=ShopText(insert,"",.015f,.012f,.985f,picture?.23f:.99f,picture?23:31,RpgUi.Gold);
   words.raycastTarget=false;insert.gameObject.SetActive(false);
  }
  RectTransform benefit=null;
  float duration=reduceStoryMotion?(warningCast||hit?.warning>0||shot?.warningCheck==true||hit?.warningCheck==true||shot?.warningAltar>0?.95f:.5f):frames/30f+pause;
  var target=hit?.source??(shot!=null&&shot.index>=0?t.Foes[shot.index]:null);
  Figure foe=null;if(target!=null)cast.TryGetValue(target,out foe);
  var wave=new GameObject("Impact",typeof(RectTransform),typeof(RawImage)).GetComponent<RawImage>();
  wave.transform.SetParent(theater,false);wave.raycastTarget=false;wave.enabled=false;
  var ring=new Texture2D(2,2,TextureFormat.RGBA32,false);
  var arrows=hit!=null&&hit.source.Data.Type==BasicEnemy.Bowman&&foe!=null&&!reduceStoryMotion?MakeArrows(false,false):null;
  Texture2D reaction=null;
  string toss=null;
  if(name=="Call"&&target!=null&&target.Data.Rank<3&&target.Data.Creature==null&&!t.Siege){
   toss=target.Data.EncounterId ?? BoardActors.EnemyArtPrefix(target.Data.Type);
   if(File.Exists(Path.Combine(WatchAssets.Root,"Toss",toss+"Toss_18.png")))reaction=new Texture2D(2,2,TextureFormat.RGBA32,false);
  }
  string track=name;
  float reach=798;
  if(foe!=null&&(name=="Call"||name=="Strike"||name=="Snag")){
   float screenGap=(foe.Foot.x-hero.Foot.x)*theater.rect.width/Mathf.Max(1,theater.rect.height);
   float distance=300+720*screenGap/(ActorHeight*hero.Foot.z);
   if(distance>894){
    int end=Mathf.Clamp(990+200*Mathf.RoundToInt((distance-990)/200),990,2390);
    track=name+end+"_";reach=end;
   }
  }
  float time=0;int prev=-1;bool frozen=false, warned=false, hornPlayed=false, touched=false;
  try{
   while(time<duration){
    if(MenuIsOpen){if(!frozen){audio.Pause();if(horn)horn.Pause();}frozen=true;yield return null;continue;}
    if(frozen){audio.UnPause();if(horn)horn.UnPause();frozen=false;}
    if(warningCast&&!warned&&time>=(reduceStoryMotion?0:.35f)){
     warned=true;
     if(audio.clip){
#if UNITY_EDITOR
      PrototypeAudio.JudgmentReviewAudio?.Invoke(audio.clip,.90f);
#endif
      audio.Play();
     }
    }
    if(warningCast&&shot?.ok==true&&!hornPlayed&&time>=(reduceStoryMotion?.05f:.65f)){
     hornPlayed=true;
     benefit=WatchNotice($"Watchman’s Warning Active · {shot.warningPhases} phases",.5f,.28f,.39f);
     if(horn.clip){
#if UNITY_EDITOR
      PrototypeAudio.JudgmentReviewAudio?.Invoke(horn.clip,.36f);
#endif
      horn.Play();
     }
    }
    if(shot?.def==true&&!touched&&time>=(reduceStoryMotion?.15f:.5f)){
     touched=true;
     if(hit?.warning>0||hit==null&&shot.warningHero>0)warning.Impact(false);
     if(hit==null&&shot.warningAltar>0)warning.Impact(true);
     int stopped=hit?.warning??shot.warningHero;
     string effect=hit?.warningCheck==true||hit==null&&shot.warningCheck?"Enemy Strike −1":"";
     if(stopped>0)effect+=(effect==""?"":" · ")+$"{stopped} damage prevented";
     if(hit==null&&shot.warningAltar>0)effect+=(effect==""?"":" · ")+$"Altar saved {shot.warningAltar} HP";
     if(effect!="")benefit=WatchNotice("Warning · "+effect,.5f,.28f,.49f);
    }
    if(insert){
     bool on=sound=="Memory"?time>.52f&&time<5.37f:name=="Call"?time>1.18f&&time<2.05f:warningCast?sound!=null&&time>.35f&&time<1.48f:time>.19f&&time<2.58f;
     insert.gameObject.SetActive(on);
     if(on)words.text=sound=="Memory"?(time<3.22f?"Daddy? When are you coming home?":"I’m coming home, sweetheart."):name=="Call"?"REPENT!":warningCast?"STAND FAST!":"Lord… strengthen me, I pray thee.";
    }
    float d=reduceStoryMotion?name=="Call"?1.6f:warningCast?.65f:.5f:time<=1?time:Mathf.Max(1,time-pause);
    if(hit!=null&&hit.stop==hit.raw&&d>.5f)d=Mathf.Max(.5f,d-.067f);
    int frame=Math.Min(frames-1,(int)(d*30));
    if(prev!=frame){
     prev=frame;
     var path=Path.Combine(WatchAssets.Root,"Drubles",track+frame.ToString("00")+".png");
     if(!File.Exists(path)){Debug.LogWarning("Missing "+path);break;}
     tex.LoadImage(File.ReadAllBytes(path),false);img.texture=tex;
     var foot=hero.Foot;
     var marker=WatchAssets.Pose(track+frame.ToString("00"));
     float height=ActorHeight*foot.z,width=height*1.77778f*theater.rect.height/Mathf.Max(1,theater.rect.width);
     RpgUi.Place(img.rectTransform,foot.x-.234375f*width,foot.y-.27778f*height,foot.x+(tex.width-300)/1280f*width,foot.y+.72222f*height);
     if(hero.BurdenAura is { } aura){
      var hook=new Vector2(foot.x+(marker.x-300)/1280f*width,foot.y+(520-marker.y)/720f*height);
      var fist=new Vector2(foot.x+(marker.fx-300)/1280f*width,foot.y+(520-marker.fy)/720f*height);
      var root=(Vector2)foot;
      if(warningCast)root.x+=width*(marker.bx-300)/1280f;
      if(name is "Dodge" or "Hit")root.x+=Mathf.Clamp((marker.fx-361.91f)/1280f,-.16f,.16f)*width*.75f;
      aura.Track(root,height*.36f,hook,fist);
      if(warningCast&&shot?.ok==true)warning.Cast(d,fist);
      if(shot?.def==true&&(hit==null||hit.stop>0)&&d>=.5f)aura.Contact();
      if(shot?.spent>0&&(shot.id is not ("Live" or "Spirit")||name=="Strike")){
       float contact=name switch{"Call"=>1.64f,"Snag"=>.78f,"Hurl"=>1.65f,
        "Pillars"=>1.49f,_=>.55f};
       aura.Release(d,contact);
      }
     }
     if(arrows!=null){
      if(frame<15)FlyArrows(arrows,foe,hero,.21f+.177f*Mathf.Clamp01((d-.1f)/.37f),false);
      else foreach(var arrow in arrows)arrow.gameObject.SetActive(false);
     }
     bool intercept=name!="Dodge"&&hit!=null&&hit.stop==hit.raw&&hit.raw>0;
     bool ultimate=name=="Spirit"&&frame>=77;
     if(!reduceStoryMotion&&(intercept&&frame>=15&&frame<34||ultimate&&frame<98)){
      int links=ultimate?6:shot.links;
      int band=links==0?0:links<=2?2:links<=4?4:6;
      ring.LoadImage(File.ReadAllBytes(Path.Combine(WatchAssets.Root,"Board",$"Air{band}_{frame-(ultimate?77:15):00}.png")),false);
      wave.enabled=true;wave.texture=ring;
           var pt=WatchAssets.Pose(name+"15");
      float center=foot.x+(ultimate?0:(pt.fx-300)/1280f)*width,top=foot.y+(ultimate?.20f:(520-pt.fy)/720f)*height;
      RpgUi.Place(wave.rectTransform,center-.375f*width,top-.5f*height,center+.375f*width,top+.5f*height);
     }else wave.enabled=false;
     if(shot!=null&&!shot.def&&name!="Call"&&name!="Strike"&&!reduceStoryMotion){
      float impact=name switch{"Hurl"=>1.65f,"Pillars"=>1.49f,_=>100f};
      if(d>=impact&&d<impact+.43f)for(int i=0;i<Math.Min(shot.hp.Length,t.Foes.Count);i++){
       var unit=t.Foes[i];if(unit.HP<shot.hp[i]&&cast.TryGetValue(unit,out var harmed))WatchHurt(harmed,d-impact);
      }
     }
     if(foe!=null&&reduceStoryMotion&&reaction){
      // Use one grounded pose at the actor's own slot without the flying arc.
      reaction.LoadImage(File.ReadAllBytes(Path.Combine(WatchAssets.Root,"Toss",toss+"Toss_52.png")),false);
      foe.Image.texture=reaction;
      var at=foe.Foot;
      float half=.255f*at.z,wide=half*theater.rect.height/Mathf.Max(1,theater.rect.width);
      RpgUi.Place(foe.Image.rectTransform,at.x-wide,at.y+.046f*at.z-half,at.x+wide,at.y+.046f*at.z+half);
     }
     if(foe!=null&&!reduceStoryMotion){
      var p=foe.Foot;
      if(hit!=null){
       if(hit.kind==TableAttackKind.Melee){
        var knuckles=WatchAssets.Pose(name+"15");
        float grip=hit.stop>0?(knuckles.fx-300)/1280f:.026f;
        float offset=Mathf.Clamp((520-knuckles.fy)/720f-.175f,0,.071f);
        var meet=new Vector3(foot.x+width*grip+.065f*p.z*theater.rect.height/Mathf.Max(1,theater.rect.width),foot.y+height*offset,p.z);
        p=Vector3.Lerp(p,meet,Mathf.SmoothStep(0,1,d/.46f)-Mathf.SmoothStep(0,1,(d-.54f)/.55f));
        if(hit.stop>0)p.x+=.029f*Mathf.Sin(Mathf.PI*Mathf.Clamp01((d-.5f)/.48f));
       }
       if(foe.Attack!=null&&foe.Attack.Length>0)foe.Image.texture=foe.Attack[Math.Min(foe.Attack.Length-1,(int)(Mathf.Clamp(hit.stop>0&&d>.5f?1-d:d,0,.7f)*7))]??foe.Idle;
      }else if(name=="Snag"){
       float sidestep=Mathf.SmoothStep(0,1,(d-.34f)/.31f)-Mathf.SmoothStep(0,1,(d-1.15f)/.44f);
       var avoid=new Vector3(foot.x+width*(reach-300)/1280f-.016f,foot.y+.046f*p.z,p.z);
       p=Vector3.Lerp(p,avoid,sidestep);
       if(foe.Attack!=null&&foe.Attack.Length>0)foe.Image.texture=foe.Attack[Mathf.RoundToInt(sidestep*(foe.Attack.Length-1))]??foe.Idle;
      }else if(name=="Strike"&&shot.landed){
       var contact=new Vector3(foot.x+width*(reach-300)/1280f,foot.y+height*.16f-.11f*p.z,p.z);
       p=Vector3.Lerp(p,contact,Mathf.SmoothStep(0,1,(d-.35f)/.20f)-Mathf.SmoothStep(0,1,(d-.61f)/.39f));
       if(d>=.55f&&d<=.92f){p.x+=.021f*Mathf.Sin((d-.55f)*8.49f);WatchHurt(foe,d-.55f);}
      }else if(name=="Call"&&d>=.55f){
       float dx=d<=1.68f?(marker.x-300)/1280f:.103f;
       float dy=d<=1.68f?(520-marker.y)/720f:.088f;
       if(d>=.69f)WatchHurt(foe,d-.69f);
       var slam=new Vector3(foot.x+width*dx,foot.y+height*dy-.104f*p.z,p.z);
       p=Vector3.Lerp(p,slam,Mathf.Clamp01((d-.63f)*14.28f)-Mathf.Clamp01((d-2.13f)*2.4f));
      }
      if(reaction&&frame>=18&&frame<76){
       reaction.LoadImage(File.ReadAllBytes(Path.Combine(WatchAssets.Root,"Toss",toss+"Toss_"+frame.ToString("00")+".png")),false);
       foe.Image.texture=reaction;
       float hh=.51f*p.z,ww=hh*theater.rect.height/Mathf.Max(1,theater.rect.width);
       float cy=p.y+.104f*p.z-(d>1.61f?.045f*Mathf.Clamp01((2.51f-d)*3):0);
       if(d>2.15f)cy+=height*.11f*Mathf.Sin(Mathf.Clamp01((d-2.15f)/.38f)*Mathf.PI);
       RpgUi.Place(foe.Image.rectTransform,p.x-ww*.5f,cy-hh*.5f,p.x+ww*.5f,cy+hh*.5f);
      }else Position(foe,p);
     }
    }
    yield return null;time+=Mathf.Min(.055f,Time.unscaledDeltaTime);
   }
  }finally{
   if(img){img.texture=original;Position(hero,hero.Foot);}
   if(foe!=null&&foe.Image){foe.Image.texture=foe.Idle;Position(foe,foe.Foot);}
   if(shot!=null&&!shot.def)foreach(var u in t.Foes)if(cast.TryGetValue(u,out var victim)&&victim.Image)victim.Image.texture=victim.Idle;
   if(arrows!=null)foreach(var a in arrows)Destroy(a.gameObject);
   if(benefit)Destroy(benefit.gameObject);
   if(insert)Destroy(insert.gameObject);
   if(reaction)Destroy(reaction);
   Destroy(ring);Destroy(wave.gameObject);Destroy(tex);Destroy(audio);if(horn)Destroy(horn);
  }
 }
}
}
