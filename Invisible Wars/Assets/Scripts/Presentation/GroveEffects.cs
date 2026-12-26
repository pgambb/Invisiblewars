using System;
using System.Collections;
using UnityEngine;
using UnityEngine.UI;

namespace InvisibleWars
{
    public sealed partial class BoardActors
    {
        private SpriteRenderer bossMarker, groveMarker, groveRam;
        private SpriteRenderer GroveOpponentMarker => campCommander ? campCommander : bossMarker;
        private BoardSpace GrovePad => campCommander ? ExodusRoute.LastCamp :
            bossChapter == BoardChapter.Wilderness ? (BoardSpace)WildernessRace.Nebo : BoardSpace.Boss;
        // Keep the summit landing clear for the escort, including after a board reset.
        private Vector3 BossMarkerPosition => Position(GrovePad) +
            (bossChapter == BoardChapter.Wilderness ? Vector3.right * 1.05f : Vector3.zero);
        private bool groveAnimating;
        private Sprite restingBossSprite;
        private BoardChapter bossChapter;
        private Sprite[] bossFlightFrames;
        private void ResetGrove()
        {
            if (groveMarker) groveMarker.gameObject.SetActive(false);
            if (groveRam) groveRam.gameObject.SetActive(false);
            var marker = GroveOpponentMarker;
            if (!marker) return;
            marker.gameObject.SetActive(true);
            marker.transform.position = BossMarkerPosition;
            marker.color = Color.white;
            if (!campCommander) SetMarkerSprite(marker,restingBossSprite);
        }

        internal IEnumerator GroveFlight(bool leaving,bool reduced,Func<bool> paused)
        {
            var marker = GroveOpponentMarker;
            if (!marker) yield break;
            groveAnimating=true;
            try {
            if (!groveMarker)
                groveMarker = CreateMarker("Idol grove",CreateSprite(PrototypeArt.ReadTexture("AbrahamGrove"),1.38f));
            Vector3 pad = BossMarkerPosition;
            groveMarker.transform.position = pad;
            groveMarker.gameObject.SetActive(true);
            marker.gameObject.SetActive(true);
            if (!campCommander && !reduced && bossFlightFrames == null)
            {
                bossFlightFrames=new Sprite[8];
                for(int i=0;i<8;i++) bossFlightFrames[i]=CreateSprite(
                    BattleStage.CelestialArt(bossChapter,"Gather",i<=4?i:8-i),1.49f);
            }
            if (!campCommander) SetMarkerSprite(marker, restingBossSprite);
            if (groveRam) groveRam.gameObject.SetActive(false);
            float duration = reduced ? .6f : leaving ? 1.30f : 2.25f;
            for (float elapsed=0;elapsed<duration;elapsed+=paused()?0:Time.unscaledDeltaTime)
            {
                if (!campCommander && !reduced) SetMarkerSprite(marker, bossFlightFrames[(int)(elapsed * 12f) % bossFlightFrames.Length] ?? restingBossSprite);
                float t=elapsed/duration;
                float high=leaving?t:1-t;
                float angle=t*2*Mathf.PI;
                Vector3 offset = leaving ? new Vector3(.35f*t,2.1f*t*t,0) :
                    new Vector3(.85f*Mathf.Sin(angle)*Mathf.Sin(Mathf.PI*t),
                        2.1f*high+.28f*Mathf.Sin(angle*2)*Mathf.Sin(Mathf.PI*t),0);
                marker.transform.position=pad+(reduced || campCommander ?Vector3.zero:offset);
                marker.color=new Color(1,1,1,1-Mathf.SmoothStep(0,1,high));
                float growth=Mathf.SmoothStep(0,1,high);
                groveMarker.transform.localScale=Vector3.one*(reduced?1:Mathf.Max(.01f,growth));
                groveMarker.color=new Color(1,1,1,growth);
                yield return null;
            }
            if (leaving)
            {
                marker.gameObject.SetActive(false);
                groveMarker.transform.localScale=Vector3.one;
                groveMarker.color=Color.white;
            }
            else ResetGrove();
            } finally {groveAnimating=false;}
        }

        internal IEnumerator RecallIdol(TravelingIdol idol,bool reduced,Func<bool> paused)
        {
            if(edenObserver?.Explores==true&&(!edenObserver.CanDetect(idol.Bearer.Space)||!edenObserver.CanDetect(GrovePad))){ShowIdol(null);yield break;}
            Vector3 start=idolBadge ? idolBadge.transform.position : Position(idol.Bearer.Space);
            Vector3 finish=Position(GrovePad)+Vector3.up*.22f;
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
}
