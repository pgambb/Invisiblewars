using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using T=InvisibleWars.TriviaBattle.Tactical;

namespace InvisibleWars
{
    public sealed partial class BoardPrototypeController
    {
        private static readonly Dictionary<string,Texture2D[]> eliorFrames=new();
        static Texture2D[] EliorClip(string name,int count)
        {
            if(!eliorFrames.TryGetValue(name,out var frames)){
                frames=new Texture2D[count];
                for(int i=0;i<count;i++)frames[i]=Resources.Load<Texture2D>($"Elior/{name}_{i:00}");
                eliorFrames.Add(name,frames);
            }
            return frames;
        }
        static Texture2D EliorFrame(string name,int i)=>EliorClip(name,44)[i];
        static Texture2D EliorPose(AngelicSpirit spirit)
        {
            if(!spirit)return EliorFrame("Guard",(int)(Time.time*20)%44);
            if(spirit.Age<1.55f)return EliorClip("Rise",18)[Mathf.Clamp((int)((spirit.Age-.23f)*15),0,17)];
            return EliorFrame("Ghost",(int)(Time.time*12.57f)%44);
        }
        private List<Choice> GuardianChoices(T t,TriviaBattle book)
        {
            var list=new List<Choice>();
            var g=book.Elior;
            foreach(var spec in EliorState.Orders){
                if(g.Level<spec.level)continue;
                book.GuardianOrderReady(spec.order,t==null?run:t.Board,out string reason);
                if(spec.order==GuardianOrder.Cleanse&&t?.Hero.Curse>0)reason=g.Reason(spec.order,t.Faith,false,true);
                bool summon=spec.order==GuardianOrder.Summon;
                list.Add(new Choice{Name=spec.title,Cost=spec.cost,Icon=spec.icon,
                    Hint=(summon?"Màiri":"Elior")+"'s Faith · "+spec.hint,Reason=reason,Run=()=>{
                        if(!(t==null?book.Issue(spec.order,run):t.Issue(spec.order)))return;
                        if(summon&&!constructFighting)RecordFaithPaid(10);
                        if(t==null){RefreshChapterDock();TickElior();}else DisplayTactics();
                        var art=t==null?soloElior:cast[t.Companion].Image;
                        if(art)StartCoroutine(EliorMove(art,summon?"Summon":"Pray",spec.order switch{
                            GuardianOrder.Shelter or GuardianOrder.Intercede or GuardianOrder.Vigil=>CombatTechnique.ShieldOfFaith,
                            GuardianOrder.Counsel=>CombatTechnique.SteadyMind,
                            GuardianOrder.Cleanse=>CombatTechnique.ScripturalRebuke,
                            _=>CombatTechnique.DivineIntervention}));
                    }});
            }
            return list;
        }
        RawImage soloElior;
        RawImage praying;
        void TickElior()
        {
            if(boardActors)boardActors.ShowGuardian(occupation==HeroOccupation.BibleScholar&&!onBattleStage&&
                boardPanel&&boardPanel.activeInHierarchy&&!storyRunning&&run?.Guardian?.HP!=0,run?.Guardian?.Ghost==true);
            var g=onBattleStage&&tactics==null?battle?.Elior:null;
            if(g==null||g.HP<=0&&(!soloElior||praying!=soloElior)){
                if(soloElior)soloElior.gameObject.SetActive(false);
                return;
            }

            if(!soloElior){
                soloElior=battleStage.GuardianImage();
                soloElior.uvRect=new Rect(1,0,-1,1);
            }
            soloElior.gameObject.SetActive(true);
            if(praying==soloElior)return;
            var aura=AngelicSpirit.Set(soloElior,g.Ghost?AngelicSpirit.Kind.Holy:AngelicSpirit.Kind.Human,true);
            soloElior.texture=EliorPose(g.Ghost?aura:null);
        }
        IEnumerator Depart(RawImage image)
        {
            image.GetComponent<AngelicSpirit>()?.FinishArrival();
            var aura=AngelicSpirit.Set(image,AngelicSpirit.Kind.Holy);
            for(float u=1;image&&u>0;u-=Time.deltaTime/1.25f){
                aura.Transition=u;yield return null;
            }
            if(image){aura.Transition=null;AngelicSpirit.Set(image,AngelicSpirit.Kind.Human);image.gameObject.SetActive(false);}
        }
        IEnumerator EliorMove(RawImage image,string clip,CombatTechnique effect=CombatTechnique.DivineIntervention)
        {
            praying=image;
            if(clip=="Catch")prototypeAudio.PlayBlock();
            else if(clip!="Strike")prototypeAudio.PlayTechnique(effect);
            var frames=clip=="Summon"?null:EliorClip(clip,clip=="Pray"?18:clip=="Catch"?12:clip=="Strike"?16:18);
            for(float u=0;image&&u<1;u+=Time.deltaTime/(frames==null?1.55f:.86f)){
                image.texture=frames==null?EliorPose(image.GetComponent<AngelicSpirit>()):frames[(int)(u*frames.Length)];
                if(clip=="Pray")battleStage.TacticalTechnique(effect,image,u,reduceStoryMotion);
                yield return null;
            }
            if(clip=="Pray")battleStage.EndTacticalTechnique();
            if(image&&image==soloElior&&battle?.Elior?.HP==0)yield return Depart(image);
            praying=null;
        }
    }
    public sealed partial class BattleStage
    {
        internal RawImage GuardianImage(){
            var art=Illustration(cards.transform,"Elior",null);
            float w=.19f*Screen.height/Screen.width;
            RpgUi.Place(art.rectTransform,.395f-w,.44f,.395f+w,.82f);
            return art;
        }
    }
}
