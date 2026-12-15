using System;
using System.Collections;
using UnityEngine;
using UnityEngine.UI;

namespace InvisibleWars
{
    public sealed partial class BoardActors
    {
        private SpriteRenderer bossMarker, groveMarker, groveRam;
        private Sprite restingBossSprite, flyingBossSprite;
        private void ResetGrove()
        {
            if (groveMarker) groveMarker.gameObject.SetActive(false);
            if (groveRam) groveRam.gameObject.SetActive(false);
            if (!bossMarker) return;
            bossMarker.gameObject.SetActive(true);
            bossMarker.transform.position = Position(BoardSpace.Boss);
            bossMarker.color = Color.white;
            SetMarkerSprite(bossMarker,restingBossSprite);
        }

        internal IEnumerator GroveFlight(bool leaving,bool reduced,Func<bool> paused)
        {
            if (!bossMarker) yield break;
            if (!groveMarker)
                groveMarker = CreateMarker("Idol grove",CreateSprite(PrototypeArt.ReadTexture("AbrahamGrove"),1.38f));
            Vector3 pad = Position(BoardSpace.Boss);
            groveMarker.transform.position = pad;
            groveMarker.gameObject.SetActive(true);
            bossMarker.gameObject.SetActive(true);
            flyingBossSprite ??= CreateSprite(PrototypeArt.ReadTexture("BoardFallenAngel"),1.1f);
            SetMarkerSprite(bossMarker,flyingBossSprite);
            if (groveRam) groveRam.gameObject.SetActive(false);
            float duration = reduced ? .6f : leaving ? 1.30f : 2.25f;
            for (float elapsed=0;elapsed<duration;elapsed+=paused()?0:Time.unscaledDeltaTime)
            {
                float t=elapsed/duration;
                float high=leaving?t:1-t;
                float angle=t*2*Mathf.PI;
                Vector3 offset = leaving ? new Vector3(.35f*t,2.1f*t*t,0) :
                    new Vector3(.85f*Mathf.Sin(angle)*Mathf.Sin(Mathf.PI*t),
                        2.1f*high+.28f*Mathf.Sin(angle*2)*Mathf.Sin(Mathf.PI*t),0);
                bossMarker.transform.position=pad+(reduced?Vector3.zero:offset);
                bossMarker.color=new Color(1,1,1,1-Mathf.SmoothStep(0,1,high));
                float growth=Mathf.SmoothStep(0,1,high);
                groveMarker.transform.localScale=Vector3.one*(reduced?1:Mathf.Max(.01f,growth));
                groveMarker.color=new Color(1,1,1,growth);
                yield return null;
            }
            if (leaving)
            {
                bossMarker.gameObject.SetActive(false);
                groveMarker.transform.localScale=Vector3.one;
                groveMarker.color=Color.white;
            }
            else ResetGrove();
        }

        internal IEnumerator RecallIdol(TravelingIdol idol,bool reduced,Func<bool> paused)
        {
            Vector3 start=idolBadge ? idolBadge.transform.position : Position(idol.Bearer.Space);
            Vector3 finish=Position(BoardSpace.Boss)+Vector3.up*.22f;
            Vector3 sky=(start+finish)*.5f+Vector3.up*3;
            var line=new GameObject("Idol lightning").AddComponent<LineRenderer>();
            line.transform.SetParent(transform,false);
            var material=new Material(Shader.Find("Sprites/Default"));
            line.sharedMaterial=material;
            line.sortingOrder=19;
            line.widthMultiplier=reduced?.06f:.09f;
            line.startColor=new Color(.79f,.64f,1);
            line.endColor=new Color(1,.97f,.86f);
            line.positionCount=11;
            for(int leg=0;leg<2;leg++)
            {
                if(leg==1) ShowIdol(null);
                Vector3 a=leg==0?start:sky,b=leg==0?sky:finish;
                for(float t=0;t<1;t+=paused()?0:Time.unscaledDeltaTime/.45f)
                {
                    for(int i=0;i<11;i++)
                    {
                        float part=i*.1f*(reduced?1:Mathf.Min(1,t*2));
                        var bend=Vector3.right*(Mathf.Sin(i*4.2f)*Mathf.Sin(part*Mathf.PI)*.17f);
                        line.SetPosition(i,Vector3.Lerp(a,b,part)+(reduced?Vector3.zero:bend));
                    }
                    yield return null;
                }
            }
            Destroy(line.gameObject);
            Destroy(material);
            if(!groveRam) groveRam=CreateMarker("Summoned idol",idolEmblem ?? CreateSprite(PrototypeArt.ReadTexture("AbrahamRamIdol"),.53f));
            groveRam.transform.position=finish;
            groveRam.sortingOrder=15;
            groveRam.gameObject.SetActive(true);
            for(float t=0;t<.55f;t+=paused()?0:Time.unscaledDeltaTime) yield return null;
        }
    }

    public sealed partial class BattleStage
    {
        private RectTransform fieldStones;
        private readonly RawImage[] fieldRocks=new RawImage[7];
        private int altarRank;
        private float buildTime, scatterTime=-1;
        internal void ScatterFieldAltar()
        {
            if(altarRank>0 && scatterTime<0) scatterTime=0;
        }

        internal void SetFieldAltar(int rank,bool reduced)
        {
            if(rank==0)
            {
                if(fieldStones) fieldStones.gameObject.SetActive(false);
                altarRank=0;
                scatterTime=-1;
                return;
            }
            if(!fieldStones)
            {
                fieldStones=new GameObject("Fieldcraft stone altar",typeof(RectTransform)).GetComponent<RectTransform>();
                fieldStones.SetParent(hero.rectTransform,false);
                fieldStones.anchorMin=fieldStones.anchorMax=new Vector2(.84f,.12f);
                fieldStones.sizeDelta=Vector2.zero;
                var stone=PrototypeArt.ReadTexture("ImprovisedStone");
                for(int i=0;i<fieldRocks.Length;i++)
                {
                    var rock=new GameObject("Altar stone",typeof(RectTransform),typeof(RawImage)).GetComponent<RawImage>();
                    rock.rectTransform.SetParent(fieldStones,false);
                    rock.texture=stone;
                    rock.raycastTarget=false;
                    fieldRocks[i]=rock;
                }
            }
            fieldStones.gameObject.SetActive(true);
            if(rank!=altarRank) { altarRank=rank; buildTime=0; }
            float dt=menuIsOpen?.Invoke()==true?0:Time.unscaledDeltaTime;
            buildTime+=dt;
            if(scatterTime>=0)
            {
                scatterTime+=dt;
                if(scatterTime>.72f){scatterTime=-1;buildTime=0;}
            }
            float unit=hero.rectTransform.rect.height*.093f;
            for(int i=0;i<fieldRocks.Length;i++)
            {
                int layer=i/3;
                bool cap=i==6;
                float x=cap?0:(i%3-1)*.79f;
                float y=cap?(rank==1?.54f:1.08f):layer*.54f;
                var rock=fieldRocks[i];
                rock.gameObject.SetActive((rank==2||layer!=1)&&scatterTime<.45f);
                rock.rectTransform.sizeDelta=new Vector2(cap?2.3f:1.2f,.85f)*unit;
                float t=Mathf.Clamp01(scatterTime/.45f);
                float rise=reduced?0:(1-Mathf.Clamp01((buildTime-i*.035f)/.28f))*.8f;
                rock.rectTransform.anchoredPosition=new Vector2(x+(reduced?0:(i%2==0?1:-1)*(1+i*.18f)*t),
                    y+rise+(reduced?0:1.5f*Mathf.Sin(Mathf.PI*t)))*unit;
                rock.rectTransform.localRotation=Quaternion.Euler(0,0,reduced?0:(i%2==0?85:-85)*t);
                rock.color=new Color(.87f,.81f,.72f,scatterTime>=0?1-t:Mathf.Clamp01((buildTime-i*.035f)/.16f));
            }
        }
    }
}
