using UnityEngine;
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
}
