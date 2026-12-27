using UnityEngine;
using UnityEngine.UI;
using TMPro;
namespace InvisibleWars
{
    public sealed partial class BoardPrototypeController
    {
        // Shared by the campaign, tactical simulator and Arrange UI.
        private sealed class CombatDockView
        {
            internal RectTransform Party,Target,Life,Resource,TargetLife;
            internal TMP_Text Hero,Hp,Faith,Armor,Extra,Enemy,Stats,Intent;
        }
        private static (string portrait,string emblem,Color32 enamel) HeroArt(HeroOccupation hero)=>hero switch
        {
            HeroOccupation.FutureWarrior=>("elias","knight",new Color32(24,142,148,255)),
            HeroOccupation.BibleScholar=>("mairi","scholar",new Color32(128,77,169,255)),
            HeroOccupation.Archaeologist=>("mateo","archaeologist",new Color32(204,144,78,255)),
            HeroOccupation.Watchman=>("watchman","attack",new Color32(209,144,56,255)),
            HeroOccupation.Psalmist=>("selah","star",new Color32(19,115,87,255)),
            HeroOccupation.Minister=>("jonah-bell","bible",new Color32(255,255,255,255)),
            HeroOccupation.ProdigalSon=>("daniel","prodigal",new Color32(164,52,70,255)),
            _=>throw new System.ArgumentOutOfRangeException(nameof(hero))
        };

        private void DrawHeroSeal(RectTransform seal, HeroOccupation hero)
        {
            if(hero==HeroOccupation.Watchman){
                InkArt(seal,"medallion",.04f,.04f,.96f,.96f);
                var face=new GameObject("Drubles",typeof(RectTransform),typeof(RawImage)).GetComponent<RawImage>();face.transform.SetParent(seal,false);RpgUi.Place(face.rectTransform,.05f,.05f,.95f,.95f);face.raycastTarget=false;
                face.texture=WatchAssets.Actor("WatchmanPortrait");return;
            }
            var art=HeroArt(hero);
            bool minister=hero==HeroOccupation.Minister;
            if(minister)InkArt(seal,"rays",0,0,1,1);
            else
            {
                InkArt(seal,"medallion",.059f,.059f,.941f,.941f);
                InkArt(seal,"enamel",.059f,.059f,.941f,.941f).color=art.enamel;
            }
            float inset=minister ? .1375f:.035f;
            if(hero==HeroOccupation.Psalmist)
            {
                var mask=InkArt(seal,"enamel",.074f,.074f,.926f,.926f);
                mask.gameObject.AddComponent<Mask>().showMaskGraphic=false;
                InkArt(mask.rectTransform,art.portrait,.01f,-.015f,1.14f,.95f).preserveAspect=true;
            }
            else InkArt(seal,art.portrait,inset,minister ? .109f:.021f,1-inset,minister ? .834f:.951f).preserveAspect=true;
            if(minister)InkArt(seal,"lily",.01f,-.05f,.88f,.315f);
            else InkArt(seal,art.emblem,.005f,-.014f,.342f,.323f).preserveAspect=true;
        }

        private CombatDockView BuildCombatDock(RectTransform parent,HeroOccupation hero,bool targetSummary=true)
        {
            parent.GetComponent<Image>().color=Color.clear;
            var v=new CombatDockView();
            v.Party=GearPanel(parent,"Party",0,0,.254f,1,Color.clear);
            InkArt(v.Party,"resource-ink",-.02f,-.04f,1.04f,1.045f);
            var seal=GearPanel(v.Party,"Portrait",0,.085f,.322f,.985f,Color.clear);
            DrawHeroSeal(seal, hero);
            v.Hero=ShopText(v.Party,"",.32f,.704f,.855f,.916f,27,Parchment,TextAlignmentOptions.Left);
            v.Hero.fontStyle=FontStyles.Bold;
            InkArt(v.Party,"armor",.785f,.25f,.975f,.78f);
            v.Armor=ShopText(v.Party,"",.806f,.347f,.954f,.569f,21,Parchment);
            v.Armor.fontStyle=FontStyles.Bold;
            RectTransform Meter(string key,float y,out TMP_Text label)
            {
                var track=InkArt(v.Party,key+"-track",.30f,y,.8f,y+.258f).rectTransform;
                label=ShopText(track,"",.11f,.32f,.89f,.96f,22,Parchment,TextAlignmentOptions.Left);
                var lane=GearPanel(track,"Fill bounds",.073f,.095f,.927f,.266f,Color.clear);
                return InkArt(lane,key+"-fill",0,0,1,1).rectTransform;
            }
            v.Life=Meter("hp",.45f,out v.Hp);
            v.Resource=Meter("faith",.185f,out v.Faith);
            v.Extra=ShopText(v.Party,"",hero==HeroOccupation.Psalmist?.305f:.205f,.006f,.949f,.19f,20,Parchment);
            v.Extra.fontSizeMin=12;
            v.Target=GearPanel(parent,"Target",.254f,.04f,.459f,.96f,Color.clear);
            if(targetSummary)
            {
                InkArt(v.Target,"row",-.014f,-.02f,1.065f,1.025f);
                TMP_Text Line(float y,int size)=>ShopText(v.Target,"",.061f,y,.909f,y+.239f,size,Parchment,TextAlignmentOptions.Left);
                v.Enemy=Line(.708f,25);v.Stats=Line(.277f,22);v.Intent=Line(.067f,21);
                v.Enemy.fontStyle=FontStyles.Bold;
                var lane=GearPanel(v.Target,"HP",.061f,.572f,.874f,.654f,Color.black);
                v.TargetLife=InkArt(lane,"hp-fill",0,0,1,1).rectTransform;
            }
            return v;
        }
        private static int CombatSkillOrder(string name)=>name switch {
            "Release Chains"=>-2,"Chains of Judgment"=>-1,"Guided Survey"=>0,"Expose Weakness"=>1,"Expose Weakness II"=>2,"Fault Line"=>3,"Trap"=>4,
            "Fieldcraft"=>5,"Improved Fieldcraft"=>6,"Summon Treasure"=>7,_=>20};
    }
}
