using System;
using UnityEngine;

namespace InvisibleWars
{
    public sealed partial class BattleStage
    {
        internal static readonly string[] CelestialNames={"Genesis","Noah","Abraham","Jacob","Joseph","Lucifer","Nebo"};
        [Serializable] private sealed class BladeContacts { public CampaignAttackContact[] attacks; }
        private Texture2D[] celestialIdle, converge, enclosure, overhead, rush, slashFrames;
        private CampaignAttackContact[] bladeContacts;
        private float chargeClock, pulse;
        private bool wasDrawing;
        private float wingPhase;
        internal Texture2D[] TacticalCelestialIdle=>celestialIdle;
        internal Texture2D[] TacticalCelestialRoar=>converge;

        internal Texture2D[] TacticalCelestialStrike(FearSpecial move)
        {
            if(celestialIdle==null)return null;
            return CelestialStrikeIndex(move) switch {1=>overhead,2=>rush,_=>slashFrames};
        }
        internal static Texture2D CelestialArt(BoardChapter chapter,string take,int frame) =>
            Resources.Load<Texture2D>("Celestial/"+CelestialNames[(int)chapter]+"/"+take+"_"+frame.ToString("00"));
        private void LoadCelestial(bool boss, BoardChapter chapter)
        {
            celestialIdle=null;
            wasDrawing=false;
            // The Red Sea adversary appears in ExodusSpectacle. The Last Camp
            // commander and Jacob's wrestling trial keep their existing identities.
            if (!boss || chapter==BoardChapter.Moses) return;
            string path="Celestial/"+CelestialNames[(int)chapter]+"/";
            if (!Resources.Load<Texture2D>(path+"Idle_00")) return;
            Texture2D[] Frames(string name,int count)
            {
                var textures=new Texture2D[count];
                for(int i=0;i<count;i++)
                {
                    var texture=Resources.Load<Texture2D>(path+name+"_"+i.ToString("00"));
                    if (!texture) throw new InvalidOperationException(path+name+" frame "+i);
                    texture.filterMode=FilterMode.Bilinear;
                    textures[i]=texture;
                }
                return textures;
            }
            bladeContacts=JsonUtility.FromJson<BladeContacts>(Resources.Load<TextAsset>(path+"Contacts").text).attacks;
            celestialIdle=Frames("Watch",35);
            wingPhase=GuardPhase();
            enemyIdle=celestialIdle[0];
            readyFrames=Frames("Ready",6);
            enemyHit=Frames("Hit",3);
            enemyFall=Frames("Fall",6);
            converge=Frames("Gather",5);
            enclosure=Frames("Guard",5);
            slashFrames=Frames("Strike",6);
            rush=Frames("Lunge",6);
            overhead=Frames("Heavy",6);
            edenLiftFrames=overhead;
            enemySwing=slashFrames;
            attackContact=bladeContacts[0];
        }
        private void SelectCelestialStrike(FearSpecial move)
        {
            if (celestialIdle==null) return;
            int index=CelestialStrikeIndex(move);
            enemySwing=index==1?overhead:index==2?rush:slashFrames;
            attackContact=bladeContacts[index];
        }
        private int CelestialStrikeIndex(FearSpecial move)=>FearSpecials.IsOverhead(move)||move==FearSpecial.SplinteringBlow||activeChapter==BoardChapter.Wilderness
            ?1:move==FearSpecial.None?0:2;
        internal Vector3 CrystalCentre => celestialIdle==null ? enemy.transform.position :
            enemy.rectTransform.TransformPoint(Vector3.Scale(enemy.rectTransform.rect.size,new Vector2(-.03f,.091f)));
        internal void AnimateCelestial(bool draw,float urgency,bool reduced)
        {
            if (celestialIdle==null || !cards.activeInHierarchy || striking || warningActive || charging ||
                menuIsOpen?.Invoke()==true || !enemy.enabled || enemy.color.a<=0) return;
            if(draw)enemyStunStars?.SuspendPose();
            if(enemyStunned||!draw&&enemyStunStars?.Recovering==true)return;
            if (draw)
            {
                if (!wasDrawing) chargeClock=pulse=0;
                chargeClock+=Time.unscaledDeltaTime;
                pulse+=Time.unscaledDeltaTime*Mathf.Lerp(4,15,urgency*urgency);
                int frame=reduced?4:Mathf.Min(4,(int)(chargeClock*6));
                enemy.texture=converge[frame];
            }
            else if (wasDrawing || Array.IndexOf(celestialIdle,enemy.texture as Texture2D)>=0)
                enemy.texture=celestialIdle[reduced?0:(int)(idleElapsed*10+wingPhase*35)%35];
            wasDrawing=draw;
        }
        internal float CrystalPulse => .5f+.5f*Mathf.Sin(pulse);
    }
}
