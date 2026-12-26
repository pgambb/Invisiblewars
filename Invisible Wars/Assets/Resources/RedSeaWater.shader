Shader "InvisibleWars/RedSeaWater"
{
    Properties
    {
        _Coast ("Coast",2D)="white"{}
        _Bed ("Sediment",2D)="white"{}
        _Face ("Current",2D)="white"{}
        _Ripple ("Periodic gradients",2D)="gray"{}
    }
    SubShader
    {
        Tags {"Queue"="Transparent" "RenderType"="Transparent"}
        Cull Off ZWrite Off Blend SrcAlpha OneMinusSrcAlpha
        Pass
        {
            CGPROGRAM
            #pragma target 3.0
            #pragma vertex vert
            #pragma fragment frag
            #include "UnityCG.cginc"
            sampler2D _Coast,_Bed,_Face,_Ripple;
            float4 _Phase,_Tint;
            struct Input {float4 vertex:POSITION;float2 uv:TEXCOORD0;float4 profile:TEXCOORD1;};
            struct Output {float4 vertex:SV_POSITION;float2 p:TEXCOORD0;float2 uv:TEXCOORD1;float4 profile:TEXCOORD2;};
            Output vert(Input i)
            {
                Output o;
                o.vertex=UnityObjectToClipPos(i.vertex);
                o.p=mul(unity_ObjectToWorld,i.vertex).xy;
                o.uv=i.uv;o.profile=i.profile;
                return o;
            }
            float4 frag(Output i):SV_Target
            {
                float2 p=i.p;
                float side=i.uv.x, d=i.uv.y;
                float t=_Phase.x, wind=_Phase.y, crash=_Phase.z;
                float width=i.profile.x, height=i.profile.y, surge=i.profile.z, fold=i.profile.w;
                float2 uv=p/float2(54,30.375)+.5;
                // Inverse of the shared seam offset in the 3-column coastal painting.
                float split=2./3.+.031;
                uv.x=uv.x<split ? (uv.x-1./3.)/1.093+1./3. : (uv.x-split)/.907+2./3.;
                float shore=smoothstep(5.53,6.35,p.x)*(1-smoothstep(24.55,25.56,p.x));
                float bank=smoothstep(5.28,6.47,p.x)*(1-smoothstep(24.65,26.22,p.x));
                float2 a=tex2D(_Ripple,p*float2(.085,.135)+float2(-.062,.027)*t).rg*2-1;
                float2 b=tex2D(_Ripple,p*float2(.18,.23)+float2(.045,-.061)*t).rg*2-1;
                float2 n=a+.53*b;
                float chop=dot(n,float2(.58,.42));
                float energy=wind+surge+crash;
                float rim=d-width;
                float2 flow=n*(.028+.054*energy);
                flow.y-=side*(.23*wind+.33*surge)*sin(t*1.9-d*1.25+p.x*.51);
                float3 ocean=tex2D(_Coast,uv+flow/float2(54,30.375)).rgb*_Tint.rgb;
                float caps=smoothstep(.83-.23*energy,1.27-.18*energy,chop)*saturate(.64+.65*b.x);
                ocean+=float3(.55,.85,1)*(.032*chop+caps*(.19+.29*energy));
                float wake=(1-smoothstep(.1,2.7,abs(rim)))*surge;
                ocean+=float3(.08,.33,.42)*wake;
                float3 col=ocean;
                float alpha=shore;
                if(width+height+crash>.0001)
                {
                    // No animation parameters enter the sediment lookup.
                    float2 bedUV=float2((p.x-4.7)/22.2,(p.y-.15*(p.x-15.8))/7.4+.5);
                    float3 sand=tex2D(_Bed,bedUV).rgb;
                    float wet=smoothstep(-.87,.08,rim+.08*chop);
                    float caustic=pow(saturate(1-abs(n.x+n.y*.46)),12);
                    sand*=lerp(float3(.59,.65,.72),float3(1,.96,.86),smoothstep(0,1.65,width));
                    sand*=lerp(float3(1,1,1),float3(.23,.47,.57),wet);
                    sand+=caustic*(.042+.18*wet)*float3(.57,.95,1);
                    float dry=1-smoothstep(-.11,.075,rim+.11*chop);
                    col=lerp(col,sand,dry);
                    alpha=max(alpha,dry*bank);
                    float foot=rim+chop*.095;
                    float curl=fold*min(height,2.6)*.57;
                    float crest=height-curl+(.096*chop+.053*sin(p.x*5+side*t*3))*saturate(height);
                    float y=saturate((foot+curl*.32)/max(.08,crest+curl*.32));
                    float wall=smoothstep(-.07,.08,foot+curl*.32)*(1-smoothstep(-.22,.27,foot-crest))*saturate(4*height);
                    float2 faceUV=float2((p.x-4)/23,.055+.91*y);
                    faceUV.x=side>0?faceUV.x:1-faceUV.x;
                    faceUV+=.019*n+float2(.015*sin(t*.83+y*4),.036*sin(t*1.7+p.x*2));
                    faceUV=clamp(faceUV,.003,.997);
                    float3 current=tex2D(_Face,faceUV).rgb;
                    float cascade=tex2D(_Face,float2(faceUV.x,frac(faceUV.y*.78+t*.24+side*.23))).r;
                    current*=float3(.62,.83,.94)*(.84+.17*chop+.13*sin(4*y+t+p.x));
                    current+=float3(.55,.93,1)*cascade*cascade*(.43+.4*y);
                    float froth=tex2D(_Face,float2(frac(p.x*.09+side*.024*t),.86+.12*a.y)).r;
                    current+=float3(.27,.51,.66)*smoothstep(.77,1,y+.22*chop)*froth;
                    col=lerp(col,current,wall);
                    float crestFoam=1-smoothstep(.025,.23,abs(foot-crest+.22*b.y));
                    float baseFoam=1-smoothstep(.01,.21+.25*surge,abs(foot+.095*b.x));
                    float foam=max(crestFoam,baseFoam)*saturate(height*3)*(.32+.59*chop+.52*froth);
                    foam+=crash*(1-smoothstep(.15,3.3,d+.56*chop))*(.6+chop*.52+.33*froth);
                    col=lerp(col,float3(.85,.98,1),saturate(foam));
                    alpha=max(alpha,bank*saturate(wall+foam));
                }
                return float4(col,alpha);
            }
            ENDCG
        }
    }
}
