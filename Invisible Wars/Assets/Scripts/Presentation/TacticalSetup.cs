using System;
using System.IO;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;
using TMPro;
using T=InvisibleWars.TriviaBattle.Tactical;
using S=InvisibleWars.TriviaBattle.Tactical.Skill;
using U=InvisibleWars.TriviaBattle.Tactical.Unit;
namespace InvisibleWars
{
    public sealed partial class BoardPrototypeController
    {
        private static T.Spec[] squad;
        private static int testTier=3,testSeed=42,testHealth=-1,testFaith=-1,testWorld,theme;
        private static T.Balance ruleset=new();
        private static bool readyFixture;
        private int escortMode;
        private T.Escort travelingPair;
        private static readonly Color Leather=new Color32(32,22,19,246);
        private static readonly Color Patina=new Color32(43,104,97,255);
        private RectTransform planner;
        private Button TacButton(RectTransform p,string text,float x,float y,float r,float top,Action act,bool selected=false)
        {
            var button=AddButton(text,p,x,r,()=>act(),y,top);
            var label=button.GetComponentInChildren<TMP_Text>();
            label.fontSizeMin=12;label.fontSizeMax=23;
            if(selected)button.image.color=Patina;
            return button;
        }
#if UNITY_EDITOR || INVISIBLE_WARS_CONSTRUCT
        private IReadOnlyList<BasicEnemy> ConstructFormationRoster =>
            constructChapter == BoardChapter.Wilderness ? WildFoes : BoardEncounters.RosterFor(constructChapter);

        private void OpenTacticalSetup()
        {
            #if UNITY_EDITOR
            var path=Path.Combine(Application.dataPath,"../../planning/TacticalBalance.json");
#else
            var path=Path.Combine(Application.dataPath,"../TacticalBalance.json");
#endif
            ruleset=new T.Balance();
            if(File.Exists(path))
            {
                try{JsonUtility.FromJsonOverwrite(File.ReadAllText(path),ruleset);ruleset.Validate();}
                catch(Exception e){Debug.LogWarning(e.Message);ruleset=new T.Balance();}
            }
            foreach(Transform child in constructMenu)child.gameObject.SetActive(false);
            testHealth=testFaith=-1;
            squad=T.Generate(constructChapter,constructLevel,testTier,testSeed,ruleset,ConstructFormationRoster);
            DrawPlanner();
        }
        private void DrawPlanner()
        {
            if(planner){planner.gameObject.SetActive(false);Destroy(planner.gameObject);}
            var p=planner=GearPanel(constructMenu,"Tactical encounter",0,0,1,1,Leather);
            p.GetComponent<Image>().raycastTarget=true;
            RpgUi.Frame(p,RpgUi.Gold);
            int level=constructLevel;
            var roster=ConstructFormationRoster.ToList();
            bool genesis=constructChapter==BoardChapter.Genesis;
            ShopText(p,"TABLETOP    /    TACTICAL ENCOUNTERS        ·        "+HeroOccupations.Name(constructHero)+"   Lv "+level+"     /     "+constructChapter,.03f,.89f,.97f,.99f,30,RpgUi.Gold);
            void Field(float x,float y,float w,string label,Action cycle)
            {
                TacButton(p,label,x,y,x+w-.008f,y+.083f,()=>{cycle();DrawPlanner();});
            }
            void Amount(float x,string label,int value,int min,int max,Action<int> set)
            {
                Field(x,.79f,.04f,"−",()=>set(value<=min?max:value-1));
                ShopText(p,label+"  "+value,x+.035f,.79f,x+.15f,.87f,21,RpgUi.Ivory);
                Field(x+.153f,.79f,.04f,"+",()=>set(value>=max?min:value+1));
            }
            Amount(.025f,"HP",testHealth<0?HeroOccupations.MaxHealth(constructHero,level):testHealth,1,HeroOccupations.MaxHealth(constructHero,level),i=>testHealth=i);
            Amount(.215f,"Faith",testFaith<0?HeroOccupations.MaxFaith(constructHero,level):testFaith,0,HeroOccupations.MaxFaith(constructHero,level),i=>testFaith=i);
            Amount(.405f,"World",testWorld,0,99,i=>testWorld=i);
            Amount(.595f,"Seed",testSeed,1,9999,i=>testSeed=i);
            Field(.79f,.79f,.19f,"Budget   "+ruleset.budgets[testTier],()=>testTier=(testTier+1)%7);
            Field(.025f,.68f,.19f,"Enemies   "+squad.Length,()=>{
                int n=squad.Length%4+1;Array.Resize(ref squad,n);squad[n-1]??=new T.Spec(roster[0],level);});
            Field(.215f,.68f,.22f,"Roll formation",()=>squad=T.Generate(constructChapter,level,testTier,testSeed,ruleset,roster));
            if(genesis)Field(.435f,.68f,.29f,"Load   /   "+T.Themes[theme],()=>{squad=T.Formation(theme,level);testTier=theme==4?6:2;theme=(theme+1)%6;});
            if(constructHero==HeroOccupation.ProdigalSon)Field(.725f,.68f,.255f,new[]{"Angels / Fresh","Angels / Continue","Solo / Call for Aid"}[escortMode],()=>{escortMode=(escortMode+1)%3;readyFixture=false;});
            for(int i=0;i<squad.Length;i++)
            {
                var f=squad[i];float y=.55f-.105f*i;
                ShopText(p,"0"+(i+1),.02f,y,.095f,y+.08f,24,RpgUi.Gold);
                Field(.1f,y,.29f,f.Rank==3?"Fallen Angel":f.Type.ToString(),()=>{
                    if(f.Rank!=3){f.Type=roster[(roster.IndexOf(f.Type)+1)%roster.Count];f.Job=new T.Spec(f.Type,f.Level).Job;}});
                Field(.39f,y,.13f,"Lv "+f.Level,()=>f.Level=f.Level%15+1);
                Field(.52f,y,.22f,((TriviaBattle.FearRank)f.Rank).ToString(),()=>f.Rank=(f.Rank+1)%(genesis?4:3));
                Field(.74f,y,.24f,f.Job.ToString(),()=>f.Job=(T.Role)(((int)f.Job+1)%10));
            }
            int sum=squad.Sum(x=>ruleset.costs[x.Rank]);
            bool invalid=squad.Any(x=>x.Rank==2)&&squad.Any(x=>x.Rank==3)||squad.GroupBy(x=>x.Rank).Any(g=>g.Count()>Math.Min(ruleset.caps[g.Key],new[]{4,2,1,1}[g.Key]));
            string msg=invalid?"Rank limit exceeded":
                $"Threat   {sum} / {ruleset.budgets[testTier]}     ·     "+(sum>ruleset.budgets[testTier]||squad.Length>T.Limit(level)?"Manual override":"Within budget");
            ShopText(p,msg,.03f,.13f,.97f,.226f,22,RpgUi.Gold);
            TacButton(p,"Back",.03f,.03f,.21f,.12f,()=>{planner.gameObject.SetActive(false);Destroy(planner.gameObject);
                foreach(Transform child in constructMenu)if(child!=planner)child.gameObject.SetActive(true);
                OpenConstructMenu();});
            ShopText(p,"Select a field to cycle its value",.22f,.03f,.68f,.12f,19,RpgUi.Ivory);
            TacButton(p,"Begin encounter",.71f,.03f,.97f,.12f,LaunchConstruct,true).interactable=!invalid;
        }
#endif
    }
}
