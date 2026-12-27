using UnityEngine;
using UnityEngine.UI;
using TMPro;

namespace InvisibleWars {
public sealed partial class BoardPrototypeController {
 void BurdenPlate(Vector3 foot,int charge,int cap) {
  float size=Mathf.Clamp(1+.05f*Steps(LayoutPart.Plates),.7f,1.3f);
  float y=Mathf.Min(foot.y-.009f,foot.y-.023f+(layout.positions[(int)LayoutPart.Plates].y-.5f)*.13333f);
  var edge=GearPanel(tagLayer,"Stored Burden",foot.x-.061f*size,y-.059f*size,foot.x+.061f*size,y,new Color(.98f,.756f,.316f,.98f));
  var plate=GearPanel(edge,"Meter",.008f,.031f,.992f,.969f,new Color(.033f,.066f,.135f,1));
  var name=ShopText(plate,"BURDEN",.033f,.227f,.488f,.958f,23,RpgUi.Gold);
  var number=ShopText(plate,$"{charge/100f:0.##}/{cap}",.49f,.195f,.98f,1,37,Color.white);
  name.fontStyle=number.fontStyle=FontStyles.Bold;
  name.raycastTarget=number.raycastTarget=false;
  for(int i=0;i<cap;i++){
   float x=.042f+i*.93f/cap;
   var slot=GearPanel(plate,"Capacity",x,.084f,x+.93f/cap-.014f,.224f,new Color(.253f,.286f,.355f));
   float f=Mathf.Clamp01(charge*.01f-i);
   if(f>0)GearPanel(slot,"Power",0,0,f,1,charge>=cap*100?Color.white:RpgUi.Gold);
  }
 }
}
internal sealed class BurdenGlow:MonoBehaviour {
 RawImage layer,actor;
 Material aura;
 Texture pose;
 static readonly Texture2D[] locks=new Texture2D[7];
 void OnDisable(){if(layer)layer.enabled=false;}
 void OnDestroy(){if(layer)Destroy(layer.gameObject);if(aura)Destroy(aura);}
 void LateUpdate(){
  if(layer&&(!actor||actor.texture!=pose||!actor.enabled))layer.enabled=false;
 }
 internal void Pose(RawImage image,int charge,int cap,int frame,bool still){
  if(charge<=0||!image.texture){OnDisable();return;}
  if(!layer){
   actor=image;
   aura=new Material(Resources.Load<Shader>("BurdenLight"));
   layer=new GameObject("Burden light",typeof(RectTransform),typeof(RawImage)).GetComponent<RawImage>();
   layer.transform.SetParent(transform.parent,false);
   layer.material=aura;layer.raycastTarget=false;
  }
  if(layer.transform.GetSiblingIndex()+1!=transform.GetSiblingIndex()){
   int i=transform.GetSiblingIndex();
   layer.transform.SetSiblingIndex(layer.transform.GetSiblingIndex()<i?i-1:i);
  }
  var rt=image.rectTransform;
  var margin=(rt.anchorMax-rt.anchorMin)*.18f;
  var lo=rt.anchorMin-margin;var hi=rt.anchorMax+margin;
  RpgUi.Place(layer.rectTransform,lo.x,lo.y,hi.x,hi.y);
  layer.enabled=true;layer.texture=pose=image.texture;
  if(!locks[frame])locks[frame]=Resources.Load<Texture2D>("WatchHair/Wave"+frame);
  aura.SetTexture("_Locks",locks[frame]);
  aura.SetFloat("_Power",Mathf.Clamp01(charge/(cap*100f)));
  aura.SetFloat("_Clock",still?0:Time.time);
 }
}
}
