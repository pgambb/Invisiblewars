using System.Collections;
using System.Linq;
using UnityEngine;
using UnityEngine.UI;
using T=InvisibleWars.TriviaBattle.Tactical;
using U=InvisibleWars.TriviaBattle.Tactical.Unit;

namespace InvisibleWars
{
    public sealed partial class BoardPrototypeController
    {
        sealed class Captive
        {
            internal RawImage host,swine,shadow,spirit;
            internal CastOutVeil veil;
            internal Texture2D idle;
            internal Texture2D[] hit;
            internal Vector3 point;
            internal float time;
        }
        Texture2D[] trot,possessed,shudder,free;
        static void SwineIcon(RawImage icon)
        {
            icon.texture=PrototypeArt.ReadTexture("CastSwineBound_00");
            icon.uvRect=new Rect(.07f,.12f,.86f,.76f);
        }

        CastOutVeil Trail()
        {
            var fx=new GameObject("Spirit trail",typeof(RectTransform),typeof(CanvasRenderer),typeof(CastOutVeil)).GetComponent<CastOutVeil>();
            fx.rectTransform.SetParent(theater,false);
            RpgUi.Place(fx.rectTransform,0,0,1,1);
            fx.still=reduceStoryMotion;fx.raycastTarget=false;
            return fx;
        }
        void StageSprite(RawImage image,Vector2 pos,float height,float ratio=1)
        {
            float w=height*ratio*theater.rect.height/theater.rect.width;
            RpgUi.Place(image.rectTransform,pos.x-w/2,pos.y-height/2,pos.x+w/2,pos.y+height/2);
        }
        void PigAt(Captive c,Vector3 p)
        {
            c.point=p;
            float h=.23f*p.z;
            StageSprite(c.swine,(Vector2)p+Vector2.up*h*.28f,h);
            StageSprite(c.shadow,p,h*.14f,4.7f);
            c.veil.pig=p;c.veil.size=h;c.veil.SetVerticesDirty();
        }
        void BoundIdle(Figure f,U x)
        {
            var c=f.captive;
            if(!reduceStoryMotion)c.time+=Time.deltaTime;
            float time=c.time;
            var p=f.Foot;
            p.x+=.027f*(x.BanishTotal-x.BanishTurns)+(reduceStoryMotion?0:.013f*Mathf.Sin(time*4+x.Id));
            c.swine.texture=possessed[(int)(time*12)%possessed.Length];
            c.veil.clock=time;c.veil.chain=.25f+.75f*x.BanishTurns/x.BanishTotal;
            PigAt(c,p);
        }
        Captive Pig(Figure f)
        {
            trot??=PrototypeArt.ReadFrames("CastSwineRun",10);
            possessed??=PrototypeArt.ReadFrames("CastSwineBound",16);
            shudder??=PrototypeArt.ReadFrames("CastSwineHit",5);
            free??=PrototypeArt.ReadFrames("CastSwineFree",6);
            var c=new Captive{host=f.Image,idle=f.Idle,hit=f.Hit,
                shadow=battleStage.TacticalArt("Trotter shadow",null),
                swine=battleStage.TacticalArt("Swine",trot[0]),veil=Trail(),
                spirit=battleStage.TacticalArt("Extracted spirit",PrototypeArt.ReadTexture("DepartingSpirit"))};
            c.shadow.color=new Color(1,1,1,.63f);
            c.spirit.raycastTarget=c.swine.raycastTarget=c.shadow.raycastTarget=false;
            c.spirit.color=Color.clear;
            return c;
        }
        void Transfer(RawImage spirit,CastOutVeil fx,float u)
        {
            fx.flight=u;fx.SetVerticesDirty();
            float a=Mathf.Sin(Mathf.Clamp01(u)*Mathf.PI);
            StageSprite(spirit,fx.Path(Mathf.Clamp01(u)),fx.size*(.28f+.63f*a));
            spirit.color=new Color(.38f,.09f,.53f,a);
        }
        IEnumerator CommandSpirits()
        {
            var t=tactics;
            var results=t.Events.Where(e=>e.cue is T.Cue.Banish or T.Cue.CastMiss).ToArray();
            if(results.Length==0)yield break;
            var hero=cast[t.Hero];
            var glow=new GameObject("Cast Out authority",typeof(RectTransform),typeof(CanvasRenderer),typeof(MinisterAuthority)).GetComponent<MinisterAuthority>();
            glow.rectTransform.SetParent(theater,false);
            RpgUi.Place(glow.rectTransform,0,0,1,1);
            glow.still=reduceStoryMotion;glow.raycastTarget=false;
            glow.height=hero.Image.rectTransform.rect.height*.72f;
            Vector2 Anchor(float x,float y){
                var r=hero.Image.rectTransform;
                return theater.InverseTransformPoint(r.TransformPoint(Rect.NormalizedToPoint(r.rect,new Vector2(x,y))));
            }
            glow.book=Anchor(.42f,.58f);glow.palm=Anchor(.765f,.59f);
            glow.targets=new Vector2[0];
            var dark=GearPanel(theater,"Gathering wind",0,0,1,1,Color.clear);
            dark.SetAsFirstSibling();
            var shade=dark.GetComponent<Image>();
            var pigs=results.Select(e=>e.cue==T.Cue.Banish?Pig(cast[e.to]):null).ToArray();
            var labels=results.Select(e=>{
                var p=cast[e.to].Foot;
                var label=GearPanel(layoutScreen,"Cast Out result",p.x-.096f,p.y+.17f,p.x+.096f,p.y+.229f,Color.clear);
                ShopText(label,e.text,0,0,1,1,22,RpgUi.Gold);label.gameObject.SetActive(false);return label;
            }).ToArray();
            SetFaith(t.Faith);
            prototypeAudio.CastSound("Command");
            bool arrival=false,rush=false,squeal=false;
            for(float s=0;s<3.45f;s+=Time.deltaTime)
            {
                while(MenuIsOpen)yield return null;
                float finish=Mathf.Clamp01((s-3)/.45f);
                glow.clock=s<1.1f?s:1.1f+finish*1.15f;glow.SetVerticesDirty();
                if(shade)shade.color=new Color(0,0,0,.22f*Mathf.Clamp01(s*2)*(1-finish));
                hero.Image.texture=hero.Declaration[reduceStoryMotion?9:Mathf.RoundToInt(9*Mathf.Min(1,s/.88f,1-finish))];
                if(pigs.Any(p=>p!=null)){
                    if(!arrival&&s>.91f){prototypeAudio.CastSound("Snort");arrival=true;}
                    if(!rush&&s>1.58f){prototypeAudio.CastSound("Rush");rush=true;}
                    if(!squeal&&s>2.52f){prototypeAudio.CastSound("Squeal");squeal=true;}
                }
                for(int i=0;i<pigs.Length;i++)
                {
                    var c=pigs[i];var e=results[i];var f=cast[e.to];
                    labels[i].gameObject.SetActive(s>2.46f);
                    if(c==null)continue;
                    float run=Mathf.InverseLerp(.7f,1.61f,s);
                    float u=(s-1.66f)/.93f;
                    float collapse=Mathf.InverseLerp(.27f,.95f,u);
                    var point=f.Foot;
                    point.x+=reduceStoryMotion?0:Mathf.Lerp(1.15f-point.x,.092f,1-(1-run)*(1-run));
                    point.x+=reduceStoryMotion?.092f:-.092f*Mathf.SmoothStep(0,1,collapse);
                    point.y-=.024f*(1-collapse);
                    c.shadow.gameObject.SetActive(run>0);c.swine.gameObject.SetActive(run>0);
                    PigAt(c,point);
                    c.swine.texture=u>=1?possessed[reduceStoryMotion?0:(int)(s*13)%16]:trot[reduceStoryMotion?0:(int)(s*22)%10];
                    c.veil.clock=reduceStoryMotion?0:s;c.veil.dust=run>0&&run<1?1:0;c.veil.chain=collapse;
                    if(u<0)continue;
                    if(f.Ward)RemoveWard(f,true);
                    c.veil.source=(Vector2)f.Foot+Vector2.up*.126f*f.Foot.z;
                    c.veil.dest=(Vector2)point+Vector2.up*.055f*point.z;
                    Transfer(c.spirit,c.veil,u);
                    c.host.texture=collapse>0?f.Fall[Mathf.RoundToInt((f.Fall.Length-1)*.76f*collapse)]:f.Hit[0];
                    if(T.HostFor(e.to.Data)==T.Host.Spirit)c.host.color=new Color(1,1,1,1-collapse);
                    else{
                        var host=f.Foot;host.x+=Mathf.Min(.04f,.90f-host.x)*collapse;host.y+=.012f*collapse;
                        Position(f,host);
                        c.host.color=Color.Lerp(f.Tint,new Color(.67f,.61f,.78f,.78f),collapse);
                        if(!reduceStoryMotion)c.host.rectTransform.localRotation=Quaternion.Euler(0,0,-14*Mathf.Sin(Mathf.PI*Mathf.Clamp01(u)));
                    }
                }
                yield return null;
            }
            hero.Image.texture=hero.Idle;Destroy(glow.gameObject);Destroy(dark.gameObject);
            for(int i=0;i<pigs.Length;i++){
                Destroy(labels[i].gameObject);
                var c=pigs[i];if(c==null)continue;
                var f=cast[results[i].to];f.captive=c;
                f.Image=c.swine;f.Hit=shudder;f.Idle=possessed[0];
                f.Shade.gameObject.SetActive(false);
                c.host.rectTransform.localRotation=Quaternion.identity;
                c.veil.flight=-1;
                BoundIdle(f,results[i].to);
            }
        }

        IEnumerator ReleaseHost(U unit,bool defeated)
        {
            var f=cast[unit];
            var c=f.captive;
            if(c==null)yield break;
            var liberated=defeated&&T.HostFor(unit.Data)==T.Host.Possessed;
            if (liberated)
            {
                string prefix = unit.Data.EncounterId ?? BoardActors.EnemyArtPrefix(unit.Data.Type);
                c.host.texture = PrototypeArt.ReadTexture(prefix + "Freed") ?? c.idle;
            }
            var start=c.point;
            c.swine.gameObject.SetActive(true);
            c.veil.source=(Vector2)start+Vector2.up*.056f*start.z;
            c.veil.dest=(Vector2)f.Foot+Vector2.up*(defeated?.36f:.125f)*start.z;
            prototypeAudio.CastSound("Rush");
            for(float s=0;s<1.32f;s+=Time.deltaTime){
                while(MenuIsOpen)yield return null;
                float exit=Mathf.InverseLerp(.64f,1.32f,s);
                float u=s/.63f;
                c.veil.clock=reduceStoryMotion?0:s;c.veil.chain=1-Mathf.Clamp01(u);c.veil.dust=exit>0?1:0;
                Transfer(c.spirit,c.veil,u);
                c.swine.texture=exit>0?trot[reduceStoryMotion?0:(int)(s*22)%10]:free[Mathf.Min(5,(int)(s*10))];
                var point=start;
                if(exit>0)c.swine.uvRect=new Rect(1,0,-1,1);
                if(!reduceStoryMotion)point.x=Mathf.Lerp(start.x,1.12f,exit);
                PigAt(c,point);
                if(exit>0){
                    c.host.color=new Color(1,1,1,defeated?1-exit:Mathf.Min(1,exit*4));
                    if(!defeated)c.host.texture=f.Fall[Mathf.RoundToInt((f.Fall.Length-1)*.76f*(1-exit))];
                }
                yield return null;
            }
            f.Image=c.host;f.Hit=c.hit;f.Idle=c.idle;f.captive=null;
            f.Image.color=f.Tint;f.Image.texture=f.Idle;Position(f,f.Foot);
            f.Image.gameObject.SetActive(!defeated);f.Shade.gameObject.SetActive(!defeated);
            Destroy(c.swine.gameObject);Destroy(c.veil.gameObject);Destroy(c.shadow.gameObject);Destroy(c.spirit.gameObject);
        }

        static bool HasDepartingSpirit(U unit) => unit.Data != null && unit.before > 0 &&
            T.HostFor(unit.Data) == T.Host.Possessed;

        void FinishDefeatedFigure(U unit, Figure figure)
        {
            if (figure.captive != null || figure.released) return;
            // Keep the fallen host in place for the result and the spirit's departure.
            figure.Freed = HasDepartingSpirit(unit) && !unit.InPit;
            if (figure.Freed)
            {
                figure.Image.texture = figure.Fall.LastOrDefault(frame => frame) ?? figure.Idle;
                figure.Image.color = figure.Tint;
                Position(figure, figure.Foot);
            }
            figure.Image.gameObject.SetActive(figure.Freed);
            figure.Shade.gameObject.SetActive(figure.Freed);
        }

        IEnumerator LiberateFallen(U[] fallen)
        {
            foreach (var unit in fallen)
            {
                var figure = cast[unit];
                figure.released = true;
                if (figure.captive != null)
                {
                    yield return ReleaseHost(unit, true);
                    continue;
                }
                if (!HasDepartingSpirit(unit)) continue;

                string prefix = unit.Data.EncounterId ?? BoardActors.EnemyArtPrefix(unit.Data.Type);
                var freed = IdolBearerFormation && unit == tactics.Foes[0]
                    ? battleStage.TacticalFreedVillager : PrototypeArt.ReadTexture(prefix + "Freed");
                var spirit = battleStage.TacticalArt("Departing spirit", PrototypeArt.ReadTexture("DepartingSpirit"));
                var fx = Trail();
                fx.size = .22f * figure.Foot.z;
                fx.source = (Vector2)figure.Foot + Vector2.up * .06f;
                fx.dest = fx.source + Vector2.up * (reduceStoryMotion ? .045f : .33f);

                if (figure.Freed && figure.Light)
                {
                    figure.Light.Identity = AngelicSpirit.Kind.Human;
                    figure.Light.SetTaunt(false, false);
                    figure.Light.SetLevel(0, false);
                }
                try
                {
                    for (float age = 0; age < .64f; age += Time.deltaTime)
                    {
                        while (MenuIsOpen) yield return null;
                        if (figure.Freed && freed && age >= .26f) figure.Image.texture = freed;
                        Transfer(spirit, fx, age / .46f);
                        yield return null;
                    }
                    if (figure.Freed && freed) figure.Image.texture = freed;
                }
                finally
                {
                    Destroy(spirit.gameObject);
                    Destroy(fx.gameObject);
                }
            }
        }
    }
}
