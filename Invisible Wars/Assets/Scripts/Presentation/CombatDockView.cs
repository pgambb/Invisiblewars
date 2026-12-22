using UnityEngine;
using UnityEngine.UI;
using TMPro;
namespace InvisibleWars
{
    public sealed partial class BoardPrototypeController
    {
        // Both rules engines use this presentation. No boss-specific colors or row geometry.
        private sealed class CombatDockView
        {
            internal RectTransform Party,Target,Life,Resource,TargetLife;
            internal TMP_Text Hero,Hp,Faith,Extra,Enemy,Stats,Intent;
        }
        private CombatDockView BuildCombatDock(RectTransform parent,bool targetSummary=true)
        {
            parent.GetComponent<Image>().color=Coffee;
            RpgUi.Frame(parent,Brass);
            var v=new CombatDockView();
            v.Party=GearPanel(parent,"Party",.016f,.04f,.222f,.96f,Color.clear);
            v.Target=GearPanel(parent,"Target",.24f,.04f,.445f,.96f,Color.clear);
            foreach(float x in new[]{.23f,.453f})GearPanel(parent,"Rule",x,.09f,x+.001f,.91f,Brass);
            TMP_Text Line(RectTransform r,float y,int size=23)=>ShopText(r,"",0,y,1,y+.238f,size,Parchment,TextAlignmentOptions.Left);
            v.Hero=Line(v.Party,.75f,25);v.Hp=Line(v.Party,.5f);v.Faith=Line(v.Party,.25f);v.Extra=Line(v.Party,0,21);
            v.Life=DockBar(v.Party,.44f,.575f,.99f,1,1);v.Resource=DockBar(v.Party,.44f,.325f,.99f,1,1,true);
            if(targetSummary){
                v.Enemy=Line(v.Target,.75f,26);v.Stats=Line(v.Target,.25f);v.Intent=Line(v.Target,0,21);
                v.TargetLife=DockBar(v.Target,0,.57f,.99f,1,1);
            }
            return v;
        }
        private static int CombatSkillOrder(string name)=>name switch {
            "Guided Survey"=>0,"Expose Weakness"=>1,"Expose Weakness II"=>2,"Fault Line"=>3,"Trap"=>4,
            "Fieldcraft"=>5,"Improved Fieldcraft"=>6,"Summon Treasure"=>7,_=>20};
    }
}
