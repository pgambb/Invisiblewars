using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.UI;
using T=InvisibleWars.TriviaBattle.Tactical;

namespace InvisibleWars
{
    public sealed partial class BoardPrototypeController
    {
        float declarationTime;
        IEnumerator DeclareRebuke(HashSet<int> played)
        {
            var t=tactics;
            // Consume only resolved strikes, including their immediately preceding cover.
            // Poison, interruptions, companion actions and other follow-ups keep their own cues.
            for(int i=0;i<t.Events.Count;i++)
            {
                var e=t.Events[i];
                if(e.from!=t.Hero||e.to.Id<4||e.cue is not (T.Cue.Attack or T.Cue.Swing))continue;
                if(i>0&&t.Events[i-1].cue==T.Cue.Guard)played.Add(i-1);
                played.Add(i);
            }
            var hits=played.OrderBy(i=>i).Select(i=>t.Events[i]).ToArray();
            if(hits.Length==0)yield break;
            var hero=cast[t.Hero];
            var units=hits.Select(e=>cast[e.to]).ToArray();
            var images=units.Select(f=>f.Image).ToArray();
            var original=images.Select(im=>im.rectTransform.localScale).ToArray();
            var ghosts=new RawImage[hits.Length];
            var labels=new RectTransform[hits.Length];
            var home=theater.anchoredPosition;
            Vector2 Anchor(RawImage im,float x,float y)
            {
                var r=im.rectTransform;
                return theater.InverseTransformPoint(r.TransformPoint(Rect.NormalizedToPoint(r.rect,new Vector2(x,y))));
            }
            MinisterAuthority Layer(bool back)
            {
                var layer=new GameObject(back?"Authority":"Rebuke wave",typeof(RectTransform),typeof(CanvasRenderer),typeof(MinisterAuthority)).GetComponent<MinisterAuthority>();
                layer.rectTransform.SetParent(theater,false);
                RpgUi.Place(layer.rectTransform,0,0,1,1);
                if(back)layer.transform.SetAsFirstSibling();
                layer.backdrop=back;layer.still=reduceStoryMotion;layer.raycastTarget=false;
                layer.height=hero.Image.rectTransform.rect.height*.72f;
                layer.book=Anchor(hero.Image,.42f,.58f);
                layer.palm=Anchor(hero.Image,.765f,.59f);
                layer.targets=images.Select(im=>Anchor(im,.50f,.53f)).ToArray();
                layer.feet=units.Select(f=>Rect.NormalizedToPoint(theater.rect,f.Foot)).ToArray();
                // Celestial wings extend well beyond the torso. Anchor the breakup
                // to each sprite's own bounds, including the current boss scale.
                layer.wings=units.Select(f=>f.Celestial?f.Image.rectTransform.rect.size:Vector2.zero).ToArray();
                layer.struck=hits.Select(e=>e.cue!=T.Cue.Swing&&e.hp<e.to.before).ToArray();
                return layer;
            }
            var back=Layer(true);
            for(int i=0;i<hits.Length;i++)
            {
                var image=images[i];
                if(units[i].captive==null && !units[i].Celestial && back.struck[i] && !reduceStoryMotion)
                {
                    var ghost=ghosts[i]=battleStage.TacticalArt("Displaced shadow",image.texture);
                    ghost.uvRect=image.uvRect;ghost.raycastTarget=false;ghost.color=Color.clear;
                    ghost.transform.SetSiblingIndex(image.transform.GetSiblingIndex());
                    var r=image.rectTransform;
                    RpgUi.Place(ghost.rectTransform,r.anchorMin.x,r.anchorMin.y,r.anchorMax.x,r.anchorMax.y);
                }
                var foot=units[i].Foot;
                var label=labels[i]=GearPanel(layoutScreen,"Rebuke result",foot.x-.106f,foot.y+.09f,foot.x+.106f,foot.y+.165f,Color.clear);
                ShopText(label,hits[i].text,0,0,1,1,24,Color.white);
                label.gameObject.SetActive(false);
            }
            var front=Layer(false);
            var origins=front.feet.ToArray();
            bool voice=false,landed=false;
            prototypeAudio.PlayDeclaration(false);
            try
            {
                for(float s=0;s<2.25f;s+=Time.deltaTime)
                {
                    while(MenuIsOpen)yield return null;
                    declarationTime=s;
                    if(s>=.85f&&!voice){voice=true;prototypeAudio.PlayDeclaration(true);}
                    int frame=s<.4f?(int)(s*12.5f):s<.85f?5+(int)((s-.4f)*8):s<1.85f?9:Mathf.Clamp((int)((2.25f-s)*25),0,9);
                    hero.Image.texture=hero.Declaration[reduceStoryMotion?9:frame];
                    back.clock=front.clock=s;back.SetVerticesDirty();front.SetVerticesDirty();
                    if(s>=1.4f)
                    {
                        if(!landed){SetFaith(t.Faith);if(detail)detail.gameObject.SetActive(false);}
                        float age=s-1.4f;
                        float recoil=Mathf.SmoothStep(0,1,(age-.08f)/.15f)*(1-Mathf.SmoothStep(0,1,(age-.32f)/.42f));
                        float buckle=Mathf.Sin(Mathf.PI*Mathf.Clamp01((age-.21f)/.54f));
                        if(!reduceStoryMotion)theater.anchoredPosition=home+Vector2.right*(Mathf.Sin(age*76)*5*Mathf.Exp(-age*15));
                        for(int i=0;i<hits.Length;i++)
                        {
                            var e=hits[i];var f=units[i];var im=images[i];
                            if(!landed)
                            {
                                SetHealth(e.to,e.hp);SetFear(e.to,e.to.Fear);labels[i].gameObject.SetActive(true);
                                if(e.text.Contains("Dark Shield"))RemoveWard(f,true);
                                if(e.hp==0&&plates.TryGetValue(e.to,out var plate))plate.gameObject.SetActive(false);
                            }
                            if(!front.struck[i])continue;
                            im.color=Color.Lerp(f.Tint,new Color(1,.86f,.47f),1-Mathf.Clamp01(age/.32f));
                            if(reduceStoryMotion)continue;
                            im.texture=f.Hit[Mathf.Clamp((int)((age-.08f)*6),0,f.Hit.Length-1)]??f.Idle;
                            var point=f.Foot;
                            point.x+=Mathf.Min(.06f,(.96f-point.x)*.5f)*recoil;
                            point.y-=.016f*buckle;
                            im.rectTransform.localScale=Vector3.Scale(original[i],new Vector3(1,1-.14f*buckle,1));
                            Position(f,point);
                            front.targets[i]=Anchor(im,.50f,.52f);
                            front.feet[i]=Rect.NormalizedToPoint(theater.rect,point);
                            var g=ghosts[i];
                            if(!g)continue;
                            float u=Mathf.Clamp01(age/.4f);
                            g.rectTransform.anchoredPosition=front.feet[i]-origins[i]+new Vector2(.41f*u,.36f*u)*im.rectTransform.rect.height;
                            g.rectTransform.localScale=new Vector3(1.05f,1.05f+.19f*u,1);
                            g.color=new Color(.19f,.015f,.28f,.80f*Mathf.Sin(u*Mathf.PI));
                        }
                        landed=true;
                    }
                    yield return null;
                }
            }
            finally
            {
                if(theater)theater.anchoredPosition=home;
                if(hero.Image)hero.Image.texture=hero.Idle;
                if(back)Destroy(back.gameObject);
                if(front)Destroy(front.gameObject);
                for(int i=0;i<hits.Length;i++)
                {
                    if(labels[i])Destroy(labels[i].gameObject);
                    if(ghosts[i])Destroy(ghosts[i].gameObject);
                    if(!images[i])continue;
                    images[i].rectTransform.localScale=original[i];images[i].color=units[i].Tint;
                    images[i].texture=hits[i].hp>0?units[i].Idle:units[i].Hit[0];
                    Position(units[i],units[i].Foot);
                }
            }
            foreach(var e in hits.Where(e=>e.hp==0))
            {
                var f=cast[e.to];
                if(f.captive!=null||!f.Image.gameObject.activeSelf)continue;
                if(f.Creature!=null)prototypeAudio.PlayCreature(f.Creature,"Defeat");
                foreach(var pose in f.Fall)
                {
                    f.Image.texture=pose??f.Idle;
                    yield return WaitWhilePlaying(.065f);
                }
                f.Image.gameObject.SetActive(false);f.Shade.gameObject.SetActive(false);
            }
        }
    }
}
