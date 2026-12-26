Shader "InvisibleWars/ExodusPresence"
{
    Properties { _Fire ("Fire",2D)="black"{} _Cloud ("Cloud",2D)="black"{} }
    SubShader
    {
        Tags { "Queue"="Transparent" "RenderType"="Transparent" "DisableBatching"="True" }
        Pass
        {
            Cull Off ZWrite Off Blend One OneMinusSrcAlpha
            CGPROGRAM
            #pragma target 3.0
            #pragma vertex vert
            #pragma fragment frag
            #include "UnityCG.cginc"
            sampler2D _Cloud,_Fire,_CoastalArt;
            float4 _Phase,_Scale,_Camp;
            float _Summit;
            struct V {float4 pos:SV_POSITION;float2 p:TEXCOORD0;float2 world:TEXCOORD1;};
            V vert(float4 v:POSITION)
            {
                V o;
                o.pos=UnityObjectToClipPos(v);
                o.world=mul(unity_ObjectToWorld,v).xy;
                o.p=v.xy;
                return o;
            }
            float4 cell(sampler2D sheet,float2 uv,float f)
            {
                f=fmod(f,48);
                return tex2D(sheet,(clamp(uv,.003,.997)+float2(fmod(f,8),floor(f/8)))/float2(8,6));
            }
            float4 plume(sampler2D sheet,float2 p,float f)
            {
                float2 uv=float2(p.x+.5,.042+.943*p.y);
                float4 c=lerp(cell(sheet,uv,floor(f)),cell(sheet,uv,floor(f)+1),frac(f));
                c.a*=1-smoothstep(.46,.499,abs(p.x));
                return c;
            }
            float4 frag(V i):SV_Target
            {
                float t=_Phase.x,fire=_Phase.y,protect=_Phase.z;
                float2 p=i.p;
                float h=p.y/_Scale.x;
                float width=lerp(_Scale.y,_Scale.z,smoothstep(.62,.95,h));
                float radial=abs(p.x);
                float roll=sin(5*p.x+t*.92)+.46*cos(10*p.x-t*1.72)+.22*sin(17*p.x+t*3.2);
                float cap=h+smoothstep(.59,.94,h)*(.042*radial*radial+.042*roll-.043);
                float fringe=1-smoothstep(1.62,2.52,radial);
                float crown=fringe*(1-smoothstep(.84,1.03,cap));
                float facing=dot(float2(p.x,p.y*.045),_Camp.zw);
                float bright=smoothstep(-.56,.44,facing);
                float heat=sin(21*h-5*t+sin(5*p.x+4*t))+sin(43*h-11*t+cos(11*p.x-5*t))*.45;
                float radius=length(p*float2(1,1.84));
                float nearGround=pow(saturate(1-radius/_Scale.w),2);
                float pulse=.96+.054*sin(8*t)+.036*sin(13*t+heat);
                float3 gold=float3(1,.50,.105);
                float3 white=float3(1,.94,.62);
                float zone=fire*lerp(1,.08+.92*bright,protect);
                float halo=exp(-abs(p.x)*1.45)*smoothstep(-.45,.38,h)*(1-smoothstep(.83,1.15,h));
                // Refract the local coast only, leaving interaction markers untouched.
                float2 uv=i.world/float2(54,30.375)+.5;
                uv.x=(uv.x-1./3.)/1.093+1./3.;
                float2 displacement=float2(heat,.4*heat)*.0024*halo*zone*_Phase.w;
                float3 shimmer=tex2D(_CoastalArt,uv+displacement).rgb-tex2D(_CoastalArt,uv).rgb;
                float opacity=nearGround*lerp(.34,1-bright,protect)*.78;
                float3 c=shimmer*(1-_Summit)*.42+gold*(nearGround*.8+halo*.35)*zone*pulse;
                if(abs(p.x)<2.65 && h>-.06 && h<1.16)
                {
                    float2 q=float2((p.x-_Camp.x*protect)/(width*2.5),cap-_Camp.y*protect/_Scale.x);
                    q.x*=1-.26*_Summit;
                    q.x+=.012*sin(20*q.y-t*1.7)+.008*cos(43*q.y-2.7*t);
                    float4 cloud=plume(_Cloud,q,t*6.2);
                    float4 vapor=plume(_Cloud,float2(-q.x*.76+.06*sin(h*11+t),q.y*1.06),t*8.3+13);
                    cloud.a*=crown;
                    vapor.a*=crown;
                    float sun=pow(saturate(cloud.r*1.22+.17*sin(h*15-1.7*t)),3);
                    float billow=saturate(.51+.23*sin(q.y*32+t*.86+q.x*9)+.26*vapor.r);
                    float edge=1-smoothstep(.31,.99,cloud.a);
                    float3 silver=cloud.rgb*(1.02+bright*.49)+white*(sun*.32+.39*edge+.13*billow);
                    silver+=white*pow(saturate(vapor.r+.18),4)*(.14+.19*billow);
                    float3 storm=lerp(cloud.rgb*float3(.54,.64,.79),silver+gold*.59,bright);
                    float cover=max(_Summit,lerp(1-fire,1,protect));
                    opacity=lerp(opacity,1,vapor.a*cover*.41);
                    opacity=lerp(opacity,1,cover*cloud.a);
                    c=lerp(c,vapor.rgb+sun*gold*.38,vapor.a*cover*.41);
                    c=lerp(c,lerp(silver,storm,protect),cover*cloud.a);
                    float flameTop=cap+smoothstep(.56,.97,h)*(.073*radial+.029*heat+.024*sin(14*p.x-4*t));
                    float2 f=float2((p.x-.14*protect)/(_Scale.y*2.64)+.024*heat,flameTop);
                    float4 flame=plume(_Fire,f,t*17.4);
                    float4 tongues=plume(_Fire,float2(-f.x*.74+.092*sin(t*3-13*h),flameTop*1.04),t*13.1+9);
                    float4 core=plume(_Fire,float2(f.x*1.54+.043*sin(14*h-5*t),flameTop),t*22.6+21);
                    float side=fire*lerp(1,1-smoothstep(.25,1.08,radial),_Summit)*fringe*(1-smoothstep(.84,1,flameTop))*lerp(1,smoothstep(-.49,.26,facing+.12*heat+.15*roll),protect);
                    opacity=lerp(opacity,1,tongues.a*side*.89);
                    opacity=lerp(opacity,1,flame.a*side);
                    c=lerp(c,tongues.rgb*float3(1,.56,.26),tongues.a*side*.89);
                    c=lerp(c,flame.rgb*float3(1,.87,.59),flame.a*side);
                    c+=side*(core.a*white*(.36+core.g*.42)+gold*flame.a*.12)*pulse;
                    c+=gold*zone*.16*halo*pow(saturate(.52+.48*sin(18*atan2(p.x,p.y+1)+t*.7)),6);
                }
                float foot=length(float2(p.x,p.y*2.35));
                c+=zone*pulse*(gold*exp(-foot*2.25)+white*exp(-foot*foot*5));
                return float4(c,opacity)*(1-smoothstep(.87,1,max(abs(p.x)/5,max(-p.y/3,p.y/8))));
            }
            ENDCG
        }
    }
}
