Shader "InvisibleWars/SpectralHand"
{
    Properties { _MainTex ("UI",2D)="white" {} _Grip ("Grip",Float)=0 _Break ("Break",Float)=0 }
    SubShader
    {
        Tags { "Queue"="Transparent" "RenderType"="Transparent" }
        Cull Off ZWrite Off ZTest [unity_GUIZTestMode] Blend SrcAlpha OneMinusSrcAlpha
        Pass
        {
            CGPROGRAM
            #pragma target 3.0
            #pragma vertex vert
            #pragma fragment frag
            #include "UnityCG.cginc"
            struct V {float4 vertex:POSITION;float4 color:COLOR;float2 uv:TEXCOORD0;};
            struct O {float4 pos:SV_POSITION;float4 color:COLOR;float2 uv:TEXCOORD0;};
            O vert(V v){O o;o.pos=UnityObjectToClipPos(v.vertex);o.uv=v.uv;o.color=v.color;return o;}
            float _Grip,_Break;
            float link(float2 p,float2 a,float2 b,float r)
            {
                float2 d=b-a;
                return length(p-a-d*saturate(dot(p-a,d)/max(.0001,dot(d,d))))-r;
            }
            float hand(float2 p)
            {
                float d=(length((p-float2(.37,.37))/float2(.16,.23))-1)*.16;
                d=min(d,link(p,float2(.26,.13),float2(.33,.29),.095));
                // Four knuckles rise behind the torso and curl across it from the left.
                for(int j=0;j<4;j++)
                {
                    float y=.38+j*.095;
                    float2 a=float2(.32+j*.013,y-.06);
                    float2 b=float2(.41+j*.027,y+.08);
                    float2 c=lerp(b+float2(.028,.18),b+float2(.16+.013*j,.05),_Grip);
                    float2 e=lerp(c+float2(.014,.075),c+float2(.105,-.027-.008*j),_Grip);
                    d=min(d,min(link(p,a,b,.043),min(link(p,b,c,.039),link(p,c,e,.032))));
                }
                float2 thumb=lerp(float2(.56,.28),float2(.60,.30),_Grip);
                d=min(d,min(link(p,float2(.41,.23),thumb,.054),link(p,thumb,lerp(float2(.70,.33),float2(.69,.43),_Grip),.042)));
                return d;
            }
            fixed4 frag(O i):SV_Target
            {
                float2 p=i.uv;
                float2 grid=float2(7,8);
                float2 home=floor(p*grid);
                float d=2;
                // Recover the scattered fragments from their original slanted cells.
                if (_Break>.001) for(int y=-1;y<=1;y++) for(int x=-1;x<=1;x++)
                {
                    float2 cell=home+float2(x,y);
                    float rnd=frac(sin(dot(cell,float2(21.3,77.1)))*731.4);
                    float2 q=p-_Break*(float2((cell.x-3)*.029,(cell.y-3)*.023+.034*rnd)-float2(0,.095*_Break));
                    float2 local=q*grid-cell;
                    local.x+=(local.y-.5)*.32;
                    float edge=min(min(local.x,1-local.x),min(local.y,1-local.y));
                    if(edge>=.055*_Break) d=min(d,hand(q));
                }
                if (_Break<.001) d=hand(p);
                float glow=exp(-max(0,d)*75);
                float rim=exp(-abs(d)*102);
                float alpha=(d<0 ? .64+.32*rim : .60*glow)*i.color.a;
                return float4(lerp(float3(.11,.40,.99),float3(.68,.95,1),rim),alpha);
            }
            ENDCG
        }
    }
}