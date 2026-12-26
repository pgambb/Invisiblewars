using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.UI;
using U=InvisibleWars.TriviaBattle.Tactical.Unit;
using T=InvisibleWars.TriviaBattle.Tactical;

namespace InvisibleWars
{
    public sealed partial class BoardPrototypeController
    {
        [Serializable] sealed class AnchorTrack { public float[] frames=Array.Empty<float>(); }
        sealed class Restraint
        {
            internal U unit;
            internal int hand,index,body;
            internal bool caught;
            internal float release=-1;
            internal Texture2D[] poses;
            internal readonly JudgmentPath path=new();
        }
        sealed class JudgmentScene
        {
            internal T encounter;
            internal JudgmentMesh front,back;
            internal Texture2D[] angel,staff;
            internal float[] fists,bodies;
            internal readonly List<Restraint> rows=new();
            internal double started;
            internal float beat;
            internal float previous=-1,lastSound=-1;
            internal int returnFrame=-1;
            internal Outline aura;
        }
        JudgmentScene judgment;
#if UNITY_EDITOR
        double? judgmentReviewTime;
        double JudgmentClock=>judgmentReviewTime??InkTime;
#else
        double JudgmentClock=>InkTime;
#endif
        static readonly string[] struggleClips={"Warrior","BoardBowman","BoardThug","BoardProphet"};
        static Texture2D[] JudgmentClip(string name,int count)
        {
            var frames=new Texture2D[count];
            for(int i=0;i<count;i++)
                frames[i]=Resources.Load<Texture2D>($"Judgment/{name}_{i:00}");
            return frames;
        }
        void ClearJudgment()
        {
            var scene=judgment;
            if(scene==null)return;
            judgment=null;
            if(scene.front)Destroy(scene.front.gameObject);
            if(scene.back)Destroy(scene.back.gameObject);
            if(scene.aura){scene.aura.enabled=false;Destroy(scene.aura);}
            if(cast.TryGetValue(scene.encounter.Companion,out var angel)&&angel.Image&&scene.encounter.Companion.Alive)
                angel.Image.texture=angel.Idle;
        }
        void BeginJudgment()
        {
            ClearJudgment();
            var t=tactics;
            var guardian=cast[t.Companion].Image;
            var scene=judgment=new JudgmentScene{
                encounter=t,front=JudgmentMesh.Layer(theater,"Judgment · front"),back=JudgmentMesh.Layer(theater,"Judgment · rear"),
                angel=JudgmentClip("Elior",58),staff=JudgmentClip(EquippedCombatClip,13),
                fists=JsonUtility.FromJson<AnchorTrack>(Resources.Load<TextAsset>("Judgment/Fists").text).frames,
                bodies=JsonUtility.FromJson<AnchorTrack>(Resources.Load<TextAsset>("Judgment/Bodies").text).frames,
                aura=guardian.gameObject.AddComponent<Outline>()
            };
            scene.back.transform.SetAsFirstSibling();
            scene.aura.effectDistance=new Vector2(4f,-4f);
            var targets=t.Events.Where(e=>e.cue==T.Cue.Judgment).Select(e=>e.to)
                .OrderByDescending(a=>cast[a].Foot.y).ToArray();
            for(int i=0;i<targets.Length;i++){
                var a=targets[i];
                int body=a.Data.Rank==3||a.Data.Creature!=null||t.Siege||!constructFighting&&t.Foes.Count==1&&ScriptedSoloFormation?-1:
                    Array.IndexOf(struggleClips,a.Data.Type==BasicEnemy.Warrior?"Warrior":BoardActors.EnemyArtPrefix(a.Data.Type));
                scene.rows.Add(new Restraint{unit=a,index=i,hand=i*2<targets.Length?1:0,body=body,
                    caught=a.Chained,poses=body>=0?JudgmentClip(struggleClips[body],16):null});
            }
            scene.started=JudgmentClock;
            TickJudgment();
        }
        IEnumerator CastChains()
        {
            if(!tactics.Correct){
                yield return StatusPulse(cast[tactics.Hero].Image.rectTransform,"Chains · Miss",Brass);
                yield break;
            }
            BeginJudgment();
            while(judgment!=null&&(MenuIsOpen||!reduceStoryMotion&&JudgmentClock-judgment.started<1.91))yield return null;
            SetFaith(tactics.Faith);
        }
        Vector2 Socket(RawImage image,float x,float y)
        {
            var r=image.rectTransform;
            Vector2 p=r.rect.min+Vector2.Scale(r.rect.size,new Vector2(image.uvRect.width<0?1-x:x,y));
            return theater.InverseTransformPoint(r.TransformPoint(p));
        }
        void TickJudgment()
        {
            var scene=judgment;
            if(scene==null)return;
            if(tactics!=scene.encounter||!scene.front||!cast.TryGetValue(tactics.Companion,out var angel)||!angel.Image){
                ClearJudgment();return;
            }
            var t=tactics;
            float now=(float)(JudgmentClock-scene.started);
            float age=reduceStoryMotion?Mathf.Max(2,now):now;
            float clock=reduceStoryMotion?0:age;
            var front=scene.front;var back=scene.back;
            front.ResetPieces();back.ResetPieces();
            if(front.transform.GetSiblingIndex()!=theater.childCount-1)front.transform.SetAsLastSibling();
            float pitch=theater.rect.height*.016f;
            var hero=cast[t.Hero];
            void Sound(float at,ChainSound sound)
            {
                if(scene.previous<at&&age>=at&&!reduceStoryMotion)prototypeAudio.JudgmentSound(sound);
            }
            Sound(.39f,ChainSound.Staff);Sound(.405f,ChainSound.Resonance);
            Sound(.52f,ChainSound.Manifest);Sound(.8f,ChainSound.Rattle);
            if(t.Guardian.Maintaining>0)Sound(1.50f,ChainSound.Tension);
            if(age<.69f)
            {
                int n=Mathf.Min(12,(int)(age*20));
                hero.Image.texture=scene.staff[n]??hero.Idle;
                if(age>.39f){
                    float u=(age-.39f)/.30f;
                    var p=Socket(hero.Image,.553f,.138f);
                    for(int i=0;i<84;i++){
                        float a=i*Mathf.PI/42;
                        front.Spark(p+new Vector2(Mathf.Cos(a),.28f*Mathf.Sin(a))*pitch*12*u,pitch*(1.35f-u),1-u);
                    }
                }
            }
            else if(scene.previous<.69f)hero.Image.texture=hero.Idle;
            int held=t.Guardian.Maintaining;
            if(!reduceStoryMotion)scene.beat+=Mathf.Max(0,age-Mathf.Max(1.70f,scene.previous))*(.65f+held*.105f);
            float beat=reduceStoryMotion?0:scene.beat;
            int pose=age<1.70f?(int)(age*20):34+(int)(beat*20)%24;
            bool bracing=t.Guardian.Active&&!t.Guardian.Stunned&&t.Companion.Alive;
            if(scene.returnFrame>=0){
                float returnAge=age-scene.returnFrame/1000f;
                if(returnAge>=.38f||reduceStoryMotion||!bracing){ClearJudgment();return;}
                pose=Mathf.Clamp(15-(int)(returnAge*42),0,15);
            }
            if(bracing&&(held>0||!playingMoves||age<1.91f))angel.Image.texture=scene.angel[pose];
            scene.aura.enabled=bracing;
            scene.aura.effectColor=new Color(1,.73f,.14f,Mathf.Min(.88f,age*2)*(.90f+.02f*held));
            if(bracing&&age>.28f)front.Spark(Socket(angel.Image,scene.fists[pose*6+4],scene.fists[pose*6+5]),pitch*.92f);
            if(held>0&&age>3.2f&&age-scene.lastSound>4.6f&&!reduceStoryMotion&&!reviewing&&!cardQuestion&&trivia==null){
                prototypeAudio.JudgmentSound(ChainSound.Strain);scene.lastSound=age;
            }
            bool breaking=false,visible=false;
            foreach(var row in scene.rows)
            {
                var a=row.unit;
                if(!cast.TryGetValue(a,out var enemy)||!enemy.Image)continue;
                float hit=1.15f+row.index*.06f;
                if(!row.caught&&scene.previous<hit&&age>=hit)breaking=true;
                if(row.caught&&!a.Chained&&row.release<0){row.release=age;breaking=true;}
                float release=row.release<0?0:(age-row.release)/.53f;
                if(reduceStoryMotion&&!a.Chained)continue;
                if(release>=1||!row.caught&&age>hit+.5f)continue;
                visible=true;
                if(age<.40f)continue;
                int socket=pose*6+2*row.hand;
                var origin=Socket(angel.Image,scene.fists[socket],scene.fists[socket+1]);
                float phase=clock*(.74f+.11f*row.index)+row.index*.29f;
                float effort=Mathf.Sin(phase*5.2f);
                float height=enemy.Image.rectTransform.rect.height;
                float cx=.5f,cy=.50f,hx=.5f,hy=.39f;
                if(enemy.Creature!=null||t.Siege){cy=.435f;hy=.445f;}
                if(row.caught&&age>=hit&&a.Alive&&!a.InPit&&row.poses!=null&&a.Stun==0&&release<.55f&&(!playingMoves||age<1.91f||a.Chained))
                {
                    int k=reduceStoryMotion?0:(int)(phase*12+release*15)%16;
                    int body=(16*row.body+k)*4;
                    cx=scene.bodies[body];cy=scene.bodies[body+1];hx=scene.bodies[body+2];hy=scene.bodies[body+3];
                    enemy.Image.texture=row.poses[k];
                    if(!playingMoves||age<1.91f){
                        var foot=enemy.Foot;
                        float jerk=Mathf.Clamp01((age-hit-.16f)/.40f);
                        foot.x-=reduceStoryMotion?0:.012f*Mathf.Sin(jerk*Mathf.PI);
                        Position(enemy,foot);
                    }
                }
                var chest=Socket(enemy.Image,cx,cy);
                var hips=Socket(enemy.Image,hx,hy);
                row.path.Draw(front,back,origin,chest,hips,height,pitch,age,clock,release,row.caught,effort,row.index);
            }
            if(breaking&&!reduceStoryMotion)prototypeAudio.JudgmentSound(ChainSound.Break);
            if(!visible&&scene.returnFrame<0){
                if(reduceStoryMotion||!bracing){ClearJudgment();return;}
                scene.returnFrame=(int)(age*1000);
            }
            scene.previous=age;
        }
    }
}
