using System;
using System.Collections;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

namespace InvisibleWars
{
    internal sealed partial class BrimstoneRain
    {
        Texture cobra,scaleTile;
        RawImage Tile(Texture texture,Vector2 p,float w,float h,float alpha=1,float angle=0){
            Sprite(4,p,Mathf.Max(.0001f,w),Mathf.Max(.0001f,h),Color.white,Mathf.Max(.002f,alpha),angle);
            var image=pool[cursor-1];
            image.texture=texture;image.material=null;
            image.uvRect=new Rect(0,0,1,1);
            return image;
        }
        internal IEnumerator CoilCast(RawImage caster,RectTransform victim,string clip,TriviaBattle.Coil result,
            TMP_Text label,Action<int,bool> damage,bool reduced,Func<bool> paused){
            var panel=(RectTransform)transform;
            ratio=panel.rect.height/Mathf.Max(1,panel.rect.width);
            cobra??=Resources.Load<Texture2D>("Serpent/Cobra");
            scaleTile??=Resources.Load<Texture2D>("Serpent/Scale");
            var release=Resources.Load<Texture2D>("Serpent/"+clip+"Release");
            var rod=Resources.Load<Texture2D>("Serpent/"+clip+"Rod");
            var hand=caster.rectTransform;
            var start=hand.anchoredPosition;var old=caster.texture;
            var home=victim.anchoredPosition;var size=victim.localScale;
            var ground=At(victim,.18f);
            float h=Mathf.Clamp(At(victim,.79f).y-ground.y,.129f,.36f);
            float width=h*.41f*ratio;
            float end=result.Success?3.88f:.86f;
            float[] beats={1.86f,2.18f,2.55f,2.99f};
            int shown=-1;
            try{
                for(float t=0;t<end;t+=Time.deltaTime){
                    while(paused())yield return null;
                    if(!victim||!caster)yield break;
                    cursor=0;
                    float step=Mathf.SmoothStep(0,1,Mathf.Min(t/.18f,(end-t)/.25f));
                    hand.anchoredPosition=start+Vector2.right*panel.rect.width*(reduced?0:.022f*step);
                    if(release&&rod)caster.texture=release;
                    float height=At(hand,1).y-At(hand,0).y;
                    var foot=At(hand,.14f);foot.x-=height*ratio*.064f;
                    var palm=At(hand,.46f);
                    float morph=Mathf.Clamp01(Mathf.Min((t-.19f)/.45f,(end-t)/.41f));
                    if(!result.Success)morph*=.42f;
                    if(release&&rod&&morph<1){
                        float cut=.12f+.51f*morph;
                        var staff=Tile(rod,At(hand,(1+cut)/2),height,height*(1-cut),1);
                        staff.uvRect=new Rect(caster.uvRect.x,cut,caster.uvRect.width,1-cut);
                    }
                    float tap=Mathf.Clamp01((t-.19f)/.45f);
                    if(tap>0)Sprite(2,foot,.32f*tap,.072f*tap,gold,1-tap);
                    Sprite(4,Vector2.Lerp(foot,palm,morph),.18f,.18f,gold,Mathf.Sin(morph*Mathf.PI));
                    if(!result.Success){
                        label.text="Invocation Failed";
                        RpgUi.Place(label.rectTransform,foot.x-.15f,palm.y+.04f,foot.x+.15f,palm.y+.11f);
                    }else{
                        float travel=Mathf.SmoothStep(0,1,(t-.63f)/.49f);
                        float wrap=Mathf.SmoothStep(0,1,(t-1.12f)/.62f);
                        float crush=Mathf.Clamp01((t-2.91f)/.24f);
                        float dissolve=Mathf.Clamp01((t-3.24f)/.47f);
                        float alpha=Mathf.Clamp01((t-.22f)*5)*(1-Mathf.Clamp01(dissolve*2));
                        int strike=-1;
                        for(int j=0;j<4;j++)if(t>=beats[j])strike=j;
                        float dt=strike<0?10:t-beats[strike];
                        float recoil=Mathf.Sin(Mathf.PI*Mathf.Clamp01(dt/.21f));
                        if(strike!=shown){
                            shown=strike;int total=strike==3?result.Loss:Math.Min(strike+1,result.Loss);
                            damage(total,strike==3);
                            label.text="−"+(total-Math.Min(strike,result.Loss));
                        }
                        if(!reduced){
                            victim.anchoredPosition=home+Vector2.right*recoil*panel.rect.width*.009f;
                            victim.localScale=Vector3.Scale(size,new Vector3(1,1-.092f*crush*(1-dissolve),1));
                        }
                        if(alpha>0){
                            Vector2 head=foot;
                            // A travelling wave feeds a three-turn helix. Rear arcs disappear behind the victim.
                            for(int i=0;i<=124;i++){
                                float u=i/124f, progress=Mathf.Clamp01(travel*2.1f-(1-u)*1.1f);
                                var p=Vector2.Lerp(foot,ground,progress);
                                p.y+=Mathf.Sin(18*progress-10*t)*.026f*Mathf.Sin(progress*Mathf.PI);
                                p.y+=Mathf.Sin(u*8+t*5)*.013f*(1-travel)*morph;
                                p.x+=ratio*(1-travel)*.068f*morph*u;
                                float coil=u*wrap;
                                float theta=coil*6*Mathf.PI;
                                float radius=width*(.87f+.23f*coil)*(1-.18f*crush);
                                p.x-=Mathf.Cos(theta)*radius*Mathf.Min(1,wrap*12);
                                p.y+=h*(.07f*wrap+.70f*coil-.056f*Mathf.Sin(theta));
                                float neck=Mathf.SmoothStep(0,1,(u-.83f)/.17f);
                                p.y+=neck*(1-travel)*.105f*morph;
                                p.y+=neck*wrap*h*.18f;
                                for(int j=0;j<3;j++){
                                    float snap=Mathf.Exp(-Mathf.Pow((t-beats[j])/.072f,2));
                                    p+=new Vector2(width*(1.05f+.13f*j),-h*(.16f+.13f*j))*snap*neck;
                                }
                                head=p;
                                if(wrap>.05f&&Mathf.Sin(theta)<-.38f&&u<.84f)continue;
                                float d=(.018f+.022f*Mathf.Min(1,u*4))*morph;
                                if(i%6==0)Sprite(4,p,d*1.7f,d*1.7f,gold,alpha*(.28f+crush*.4f));
                                if(d>.001f)Tile(scaleTile,p,d,d,alpha);
                            }
                            float hood=(.071f+.062f*wrap)*morph;
                            Sprite(4,head,hood*1.6f,hood*1.6f,gold,.56f*alpha);
                            if(hood>.001f)Tile(cobra,head,hood,hood,alpha,-13+Mathf.Sin(t*13)*9);
                            for(int j=0;j<18;j++){
                                float f=Mathf.Repeat(t*2+Rand(j),1);
                                Sprite(4,head+new Vector2(-.072f*f,.055f*(Rand(j+7)-.5f)),.009f,.009f,gold,alpha*(1-f));
                            }
                        }
                        var centre=ground+Vector2.up*h*.65f;
                        if(strike>=0){
                            Sprite(4,centre,.19f,.19f,gold,1-dt/.18f);
                            float x=ground.x,y=ground.y+h*.82f+dt*.09f;
                            RpgUi.Place(label.rectTransform,x-.065f,y,x+.065f,y+.061f);
                            label.color=new Color(1,.92f,.62f,Mathf.Clamp01(1-dt/.34f));
                        }
                        if(t>2.95f){
                            Sprite(4,centre,.44f,.45f,gold,Mathf.Sin(Mathf.PI*crush));
                            if(result.Poisoned)for(int j=0;j<24;j++){
                                float f=Mathf.Repeat(t*1.85f+Rand(j),1);
                                Sprite(4,centre+new Vector2(width*(Rand(j+4)*2-1),h*(f-.4f)),.046f,.046f,Color.green,.78f*(1-f));
                            }
                            if(result.Stunned)for(int j=0;j<3;j++){
                                float a=t*6+j*2.094f;
                                var p=ground+new Vector2(.043f*Mathf.Cos(a),h*1.05f+.013f*Mathf.Sin(a));
                                for(int k=0;k<3;k++)Sprite(4,p,.008f,.052f,gold,1,60*k+80*t);
                            }
                        }
                        if(dissolve>0)for(int j=0;j<175;j++){
                            float f=Mathf.Clamp01(dissolve*1.4f-.4f*Rand(j));
                            var p=Vector2.Lerp(centre+new Vector2(width*(Rand(j+5)*2-1),h*(Rand(j+8)-.5f)),palm,f);
                            p.y+=Mathf.Sin(f*Mathf.PI)*(.055f+.16f*Rand(j+3));
                            Sprite(4,p,.012f,.012f,gold,Mathf.Sin(f*Mathf.PI));
                        }
                    }
                    for(int i=cursor;i<pool.Count;i++)pool[i].enabled=false;
                    yield return null;
                }
            }finally{
                foreach(var img in pool)if(img)img.uvRect=new Rect(0,0,1,1);
                if(caster){caster.texture=old;hand.anchoredPosition=start;}
                if(victim){victim.anchoredPosition=home;victim.localScale=size;}
                if(panel)panel.gameObject.SetActive(false);
            }
        }
    }

    public sealed partial class BoardPrototypeController
    {
        TriviaBattle.Venom pendingVenom;
        IEnumerator SerpentCast(bool formation){
            var t=formation?tactics:null;
            var caster=formation?cast[t.Hero].Image:battleStage.FireCaster;
            var result=formation?t.Serpent:battle.Serpent;
            var enemy=formation?cast[t.CoilTarget].Image.rectTransform:battle.Frogs==null?battleStage.FireOpponent.rectTransform:bodies[battle.CoilTarget];
            if(result.Poisoned)pendingVenom=formation?t.CoilTarget.Poison:battle.Venoms[battle.CoilTarget];
            BeginStorm(formation);
            var label=ShopText(layoutScreen,"",0,0,1,1,31,RpgUi.Gold);
            label.raycastTarget=false;
            label.gameObject.AddComponent<Outline>();
            prototypeAudio.SerpentSound(result.Success?"Call":"Miss");
            if(!formation)battleStage.HoldStaff();
            try{
                yield return storm.CoilCast(caster,enemy,EquippedCombatClip,result,label,(n,crushed)=>{
                    if(crushed)pendingVenom=null;
                    if(formation)SetHealth(t.CoilTarget,t.CoilTarget.before-n);
                },reduceStoryMotion,()=>MenuIsOpen);
            }finally{
                pendingVenom=null;
                if(label)Destroy(label.gameObject);
                if(!formation)battleStage.FirePose(false);
                else if(cast.TryGetValue(t.CoilTarget,out var fig)&&fig.Image){
                    var a=t.CoilTarget;
                    if(fig.Ward&&a.WardTier==0)RemoveWard(fig,true);
                    if(a.before<=result.Loss){
                        fig.Image.gameObject.SetActive(false);fig.Shade.gameObject.SetActive(false);
                        if(plates.TryGetValue(a,out var r))r.gameObject.SetActive(false);
                    }
                }
            }
        }
        void InsightCue(int rank){
            prototypeAudio.SerpentSound("Insight");
            StartCoroutine(ShowInsight(rank));
        }
        IEnumerator ShowInsight(int rank){
            var label=ShopText(layoutScreen,rank==2?"Discernment II":"Discernment",.38f,.89f,.62f,.96f,24,RpgUi.Gold);
            label.raycastTarget=false;
            label.gameObject.AddComponent<Outline>();
            var eye=Stamp(label.rectTransform,DiscernmentIcon(rank-1),-.08f,.14f,.06f,.86f);
            eye.raycastTarget=false;
            var group=label.gameObject.AddComponent<CanvasGroup>();
            for(float t=0;t<1.15f&&label;t+=Time.unscaledDeltaTime){
                group.alpha=Mathf.Clamp01((1.15f-t)*3);
                yield return null;
            }
            if(label)Destroy(label.gameObject);
        }
        static Texture2D venomDrop;
        static Texture2D VenomDrop(){
            if(venomDrop)return venomDrop;
            venomDrop=new Texture2D(48,48,TextureFormat.RGBA32,false){name="Venom droplet"};
            for(int y=0;y<48;y++)for(int x=0;x<48;x++){
                float dx=x-23.5f,dy=y-17;
                float distance=dy<6?Mathf.Sqrt(dx*dx+dy*dy)-16:Mathf.Abs(dx)-15+.66f*(dy-6);
                Color c=Color.Lerp(new Color(.12f,.5f,.04f),new Color(.7f,1,.08f),y/30f);
                if((dx+7)*(dx+7)+dy*dy*.45f<10)c=Color.white;
                venomDrop.SetPixel(x,y,distance>0?Color.clear:distance>-2?new Color(.03f,.1f,.01f):c);
            }
            venomDrop.Apply(false,true);return venomDrop;
        }
        void PoisonBadge(RectTransform root,TriviaBattle.Venom venom){
            var badge=ShopText(root,"",1,0,1.24f,.65f,18,new Color(.78f,1,.47f));
            badge.raycastTarget=false;badge.gameObject.AddComponent<Outline>().effectColor=Color.black;
            var drop=Stamp(badge.rectTransform,VenomDrop(),-.47f,.03f,.22f,.99f);
            drop.raycastTarget=false;drop.uvRect=new Rect(0,0,1,1);
            var bubble=Stamp(badge.rectTransform,VenomDrop(),0,0,.29f,.39f);
            bubble.raycastTarget=false;bubble.uvRect=new Rect(.15f,.04f,.7f,.68f);
            StartCoroutine(Bubbles(badge,bubble,venom));
        }
        IEnumerator Bubbles(TMP_Text badge,RawImage bubble,TriviaBattle.Venom venom){
            int shown=-1;
            while(badge){
                int current=pendingVenom==venom?0:venom.Turns;
                if(shown!=current){
                    shown=current;badge.gameObject.SetActive(shown>0);
                    badge.text=shown.ToString();
                }
                if(shown>0){
                    float t=Mathf.Repeat(Time.time*.72f,1);
                    float x=-.31f+.13f*Mathf.Sin(t*6);
                    RpgUi.Place(bubble.rectTransform,x,.73f+t,x+.25f,1.07f+t);
                    bubble.color=new Color(1,1,1,.74f*Mathf.Sin(t*Mathf.PI));
                }
                yield return null;
            }
        }
        IEnumerator VenomPulse(RectTransform body,string msg)=>StatusPulse(body,msg,new Color(.55f,1,.18f));
        IEnumerator StatusPulse(RectTransform body,string msg,Color tint){
            var pos=layoutScreen.InverseTransformPoint(body.TransformPoint(body.rect.center));
            var label=ShopText(layoutScreen,msg,.38f,.46f,.62f,.54f,26,tint);
            label.raycastTarget=false;label.gameObject.AddComponent<Outline>();
            var img=body.GetComponent<RawImage>();
            var old=img?img.color:Color.white;
            try{
                for(float t=0;t<1;t+=Time.deltaTime*2){
                    if(img)img.color=Color.Lerp(old,tint,.44f*Mathf.Sin(t*Mathf.PI));
                    label.rectTransform.localPosition=pos+Vector3.up*(30+45*t);
                    yield return null;
                }
            }finally{
                if(img)img.color=old;
                if(label)Destroy(label.gameObject);
            }
        }
        IEnumerator WithVenom(IEnumerator action){
            queuedGuardianDamage=battle.Elior!=null?battle.GuardianStrikeDamage:0;
            try{
                if(battle.CompanionRoll!=null&&battle.AllyFollowedUp)
                    yield return RollCompanionDie(battleStage.FireCaster,battle.CompanionRoll);
                battleStage.DeferEnemyDefeat=battle.EscortFight!=null||battle.Elior!=null;
                bool team=battle.EscortFight!=null&&battle.LastTeamSize>0&&!battle.LastTableDefense;
                if(team){
                    angelsMoving=true;
                    if(chapterSword)chapterSword.gameObject.SetActive(false);
                    if(battle.LastTeamSize==3&&chapterShield)chapterShield.gameObject.SetActive(false);
                }
                try{yield return action;}
                finally{if(team){angelsMoving=false;TickAngels();}}
                if(battle.ChapterWave!=null)yield return ShowFearWave(battle.ChapterWave,null);
                if(battle.EscortFight!=null)yield return PresentAngels(battle.EscortFight);
                if(battle.CompanionRoll!=null&&soloElior&&battle.Elior!=null)
                    yield return PresentGuardianStrike();
                yield return battleStage.FinishCompanionPresentation();
                if(battle.IsFinished&&soloElior&&battle.Elior!=null&&departedGuardianBattle!=battle){
                    praying=soloElior;
                    try{yield return Depart(soloElior);}
                    finally{departedGuardianBattle=battle;praying=null;}
                }
                for(int i=0;i<battle.PoisonLoss.Length;i++)if(battle.PoisonLoss[i]>0)
                    yield return VenomPulse(battle.Frogs==null?battleStage.FireOpponent.rectTransform:bodies[i],"Poison −"+battle.PoisonLoss[i]);
            }finally{queuedGuardianDamage=0;}
        }
    }
}
