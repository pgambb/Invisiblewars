using UnityEngine;

namespace InvisibleWars
{
    // One continuous path per foe, sampled in the local units of the stage.
    internal sealed class JudgmentPath
    {
        const int Steps=64, WrapSteps=96;
        readonly Vector2[] points=new Vector2[Steps+WrapSteps+1];
        readonly float[] arc=new float[Steps+WrapSteps+1];
        internal void Draw(JudgmentMesh front,JudgmentMesh back,Vector2 fist,Vector2 chest,Vector2 hips,
            float height,float pitch,float age,float clock,float release,bool caught,float pull,int index)
        {
            float launch=Mathf.Clamp01((age-.80f-index*.06f)/.35f);
            float wrap=Mathf.Clamp01((age-1.15f-index*.06f)/.50f);
            float form=Mathf.Clamp01((age-.4f)/.36f);
            var foot=hips-Vector2.up*height*.112f;
            float radius=.147f*height;
            var end=foot-Vector2.right*(radius*.68f);
            Vector2 ray=end-fist;
            float tension=Mathf.SmoothStep(0,1,wrap);
            float curve=(.23f-.047f*index)*(1-tension)+(.055f-.062f*index)*tension+.027f*pull;
            float wave=clock*8+index*2;
            points[0]=fist;
            for(int i=1;i<=Steps;i++)
            {
                float u=i/(float)Steps;
                float sway=Mathf.Sin(u*Mathf.PI)*(curve+(.046f-.032f*tension)*Mathf.Sin(u*14-wave));
                points[i]=fist+ray*u+Vector2.up*(sway*height);
            }
            for(int i=1;i<=WrapSteps;i++)
            {
                float u=i/(float)WrapSteps;
                float a=u*5*Mathf.PI;
                var p=Vector2.Lerp(foot,chest+Vector2.up*(height*.084f),u);
                float r=radius*(.68f+.38f*Mathf.SmoothStep(0,1,u*2)+.11f*(1-tension));
                points[Steps+i]=p-new Vector2(r*Mathf.Cos(a),r*.25f*Mathf.Sin(a));
            }
            for(int i=1;i<arc.Length;i++)arc[i]=arc[i-1]+(points[i]-points[i-1]).magnitude;
            float run=arc[Steps],total=arc[arc.Length-1];
            float length=Mathf.Lerp(0,Mathf.Min(run,4*pitch),form);
            length=Mathf.Lerp(length,run,launch);
            if(caught)length+=(total-run)*wrap;
            float snap=caught?release:wrap;
            length*=1-Mathf.SmoothStep(0,1,Mathf.Clamp01((snap-.16f)*1.5f));
            int segment=1,link=0;
            for(float distance=0;distance<length;distance+=pitch,link++)
            {
                while(segment<arc.Length-1&&arc[segment]<distance)segment++;
                var v=points[segment]-points[segment-1];
                float t=Mathf.InverseLerp(arc[segment-1],arc[segment],distance);
                Vector2 pos=points[segment-1]+v*t;
                bool hidden=segment>Steps&&Mathf.Sin((segment-1+t-Steps)*5*Mathf.PI/WrapSteps)<0;
                float crack=snap>0&&snap<.39f&&link%3!=0?Mathf.Sin(snap*8):0;
                float glint=Mathf.Pow(Mathf.Max(0,Mathf.Cos(link*.4f-wave)),14)*.41f;
                var mesh=hidden?back:front;
                mesh.Link(pos,v.normalized*pitch,.28f+(link%2)*Mathf.PI*.5f+.12f*Mathf.Sin(wave+link),Mathf.Max(glint,crack));
                if(link%6==0&&glint>.14f)mesh.Spark(pos,pitch*glint*2);
                if(launch<1&&link%2==0)front.Spark(pos+Vector2.up*pitch*Mathf.Sin(wave+link),pitch*.6f);
            }
            if(age<.86f)
            {
                for(int i=0;i<22;i++){
                    float a=i*2.4f+clock*4;
                    float distance=(1-form)*height*.22f*(.5f+.1f*(i%5));
                    front.Spark(fist+new Vector2(Mathf.Cos(a),Mathf.Sin(a))*distance,pitch*.65f,Mathf.Sin(form*Mathf.PI));
                }
            }
            if(snap<=0||snap>=1)return;
            for(int i=0;i<34;i++)
            {
                float a=i*2.4f;
                var dir=new Vector2(Mathf.Cos(a),Mathf.Sin(a));
                var pos=Vector2.Lerp(chest,foot,(i%7)/7f)+dir*height*(.08f+snap*(.13f+.06f*(i%4)))-Vector2.up*height*.26f*snap*snap;
                if(i%4==0)front.Link(pos,dir*(pitch*.67f*(1-snap)),a+snap*10,.7f*(1-snap));
                front.Spark(pos,pitch*(1-snap));
            }
        }
    }
}
