using System;
using System.IO;
using UnityEditor;
using UnityEngine;
using UnityEngine.UI;

namespace InvisibleWars.Editor
{
    public static partial class CombatVisualReview
    {
        const string GuardKey="InvisibleWars.GuardReview";
        static int recorded, previousFrame=-1;
        static Vector3[] positions;
        static Texture[] previousPose=new Texture[2];
        static int[] transitions=new int[2];
        static bool question;
        public static void RunGuard()
        {
            SessionState.SetBool(GuardKey,true);
            Run();
        }

        static void RecordGuard(BoardPrototypeController c)
        {
            if(!prepared)
            {
                Set(c,"playtestQuestions",true);
                Prepare(c,"prodigal-attack");
                Time.captureFramerate=30;
                prepared=true;
                previousFrame=Time.frameCount+6;
                Directory.CreateDirectory(Path.Combine(Folder,"guard"));
                return;
            }
            if(Time.frameCount<=previousFrame)return;
            previousFrame=Time.frameCount;
            var stage=Get(c,"battleStage");
            if(recorded==300)
            {
                playbackCheck??=CheckGuardReturn(c,(BattleStage)stage);
                if(playbackCheck.MoveNext())return;
                SessionState.EraseBool(GuardKey);
                SessionState.EraseBool(Key);
                EditorApplication.Exit(0);
                return;
            }
            if(recorded==180 && !question)
            {
                Set(c,"constructFighting",true);
                Call(c,"ChooseAttackDifficulty",QuestionDifficulty.Hard);
                question=true;
                return;
            }
            if(question && !((GameObject)Get(c,"questionPanel")).activeInHierarchy)
                throw new Exception("Expected an active Construct question");
            Capture(c,$"guard/frame{recorded:000}",1280,720);
            var objects=new[]{"heroFrame","enemyFrame","hero","enemy","playerShade","foeShade"};
            bool first=positions==null;
            positions??=new Vector3[objects.Length];
            for(int i=0;i<objects.Length;i++)
            {
                var obj=(Component)Get(stage,objects[i]);
                var p=((RectTransform)obj.transform).anchoredPosition3D;
                if(first) positions[i]=p;
                if((p-positions[i]).magnitude>.02f)throw new Exception($"Moved {objects[i]} {positions[i]} to {p} on {recorded}");
                if(i!=2 && i!=3)continue;
                var tex=((RawImage)obj).texture;
                if(!tex.name.Contains("Stance_")) throw new Exception($"Lost guard {objects[i]} {tex.name} frame {recorded}");
                if(previousPose[i-2]!=tex)transitions[i-2]++;
                previousPose[i-2]=tex;
            }
            if(++recorded<300)return;
            if(transitions[0]<285 || transitions[1]<285) throw new Exception("Guard playback stalled");
            Debug.Log($"PASS fixed guards and shadows for 300 frames including 120 question frames. Pose counts {transitions[0]}, {transitions[1]}");
        }

        static System.Collections.IEnumerator CheckGuardReturn(BoardPrototypeController c,BattleStage stage)
        {
            var hero=(RawImage)Get(stage,"hero");
            var foe=(RawImage)Get(stage,"enemy");
            foreach(var action in new[]{"attack","block","hit","dodge","parry-counter","special","victory","defeat"})
            {
                if(action=="defeat")
                {
                    Prepare(c,"prodigal-attack");
                    yield return null;
                }
                int impacts=0;
                bool done=false;
                System.Collections.IEnumerator Play()
                {
                    yield return stage.Strike(action is "attack" or "special" or "victory",
                        action is "dodge" or "parry-counter" or "block",action is "victory" or "defeat",()=>impacts++,
                        stance:action=="block",stanceBlocked:action=="block",scanDodge:action=="dodge",
                        technique:action=="special"?CombatTechnique.DoubleStrike:CombatTechnique.None);
                    if(action=="parry-counter") yield return stage.Strike(true,false,false,()=>impacts++);
                    done=true;
                }
                stage.StartCoroutine(Play());
                while(!done)yield return null;
                for(int i=0;i<9;i++)yield return null;
                bool guardingHero=hero.color.a>0 && hero.texture.name.Contains("Stance_");
                bool guardingFoe=foe.color.a>0 && foe.texture.name.Contains("Stance_");
                if(impacts!=(action=="parry-counter"?2:1) || guardingHero!=(action!="defeat") || guardingFoe!=(action!="victory"))
                    throw new Exception($"Guard return {action} impacts {impacts} {hero.texture.name} {foe.texture.name}");
            }
            Debug.Log("PASS guard recovery, dodge, parry counter, special, victory and defeat");
            Time.captureFramerate=0;
        }
    }
}
