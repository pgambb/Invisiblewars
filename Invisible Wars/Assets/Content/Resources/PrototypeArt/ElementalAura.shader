Shader "InvisibleWars/ElementalAura"
{
    Properties
    {
        [PerRendererData] _MainTex ("Fighter silhouette", 2D) = "white" {}
        _Element ("Fire, frost, storm, venom", Float) = 0
        _Phase ("Animation clock", Float) = 0
    }
    SubShader
    {
        Tags { "Queue"="Transparent" "RenderType"="Transparent" "IgnoreProjector"="True" }
        Cull Off ZWrite Off ZTest [unity_GUIZTestMode]
        Blend SrcAlpha OneMinusSrcAlpha
        Pass
        {
            HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #include "UnityCG.cginc"
            sampler2D _MainTex;
            float _Element, _Phase;
            struct App { float4 pos:POSITION; float2 uv:TEXCOORD0; };
            struct Pixel { float4 pos:SV_POSITION; float2 uv:TEXCOORD0; };
            Pixel vert(App v)
            {
                Pixel o;
                o.pos = UnityObjectToClipPos(v.pos);
                o.uv = v.uv;
                return o;
            }
            float maskAt(float2 p)
            {
                return tex2D(_MainTex,saturate(p)).a * step(0,min(p.x,p.y)) * step(max(p.x,p.y),1);
            }
            float hash(float2 p) { return frac(sin(dot(p,float2(127.1,311.7)))*43758.5453); }
            float noise(float2 p)
            {
                float2 cell=floor(p), f=frac(p);
                f=f*f*(3-2*f);
                return lerp(lerp(hash(cell),hash(cell+float2(1,0)),f.x),
                            lerp(hash(cell+float2(0,1)),hash(cell+1),f.x),f.y);
            }
            float rim(float2 uv,float r)
            {
                float2 a=float2(r,0), b=float2(.707*r,.707*r);
                return max(max(max(maskAt(uv+a),maskAt(uv-a)),max(maskAt(uv+a.yx),maskAt(uv-a.yx))),
                           max(max(maskAt(uv+b),maskAt(uv-b)),max(maskAt(uv+float2(b.x,-b.y)),maskAt(uv+float2(-b.x,b.y)))));
            }
            half4 frag(Pixel i):SV_Target
            {
                float2 p=i.uv;
                float outside=1-maskAt(p);
                float t=_Phase;
                float n=noise(p*12+float2(.35*t,-1.25*t));
                float fine=noise(p*30+float2(-.5*t,-2*t));
                float alpha;
                float3 color;
                if (_Element < .5)
                {
                    // Sample the silhouette below the pixel to pull tapered tongues upward.
                    float2 w=p+float2((n-.5)*.039,0);
                    float tongue = pow(.5+.5*sin(p.x*107 + 4*n + t*1.9),2);
                    float height=.02+.025*n+.105*tongue*(.38+.62*fine);
                    float hot=rim(w-float2(0,height*.15),.015);
                    float middle=rim(w-float2(0,height*.5),.023);
                    float tip=rim(w-float2(0,height),.018);
                    alpha=saturate(hot+middle*.82+tip*smoothstep(.36,.77,n)*.84);
                    color=lerp(float3(1,.14,.02),float3(1,.78,.17),hot*.9+middle*.1);
                }
                else if (_Element < 1.5)
                {
                    float edge=rim(p,.017);
                    float halo=rim(p,.038+.015*sin(t*1.5));
                    alpha=edge*.82+halo*(.20+.14*fine);
                    color=lerp(float3(.28,.66,1),float3(.85,.97,1),edge);
                }
                else if (_Element < 2.5)
                {
                    float2 q=p-.5;
                    float len=length(q), angle=atan2(q.y,q.x);
                    float jag=noise(float2(len*32,t*3))-.5;
                    float spoke=abs(sin(angle*4+len*5+jag*1.1+t*.48));
                    float branch=abs(sin(angle*4-len*8+jag*.65+t*.48));
                    float bolt=1-smoothstep(.018,.105,spoke);
                    float fork=(1-smoothstep(.02,.09,branch))*smoothstep(.48,.8,fine);
                    alpha=saturate(rim(p,.11)*(bolt+fork)+rim(p,.012)*.53);
                    color=lerp(float3(.37,.55,1),float3(.93,.97,1),bolt);
                }
                else
                {
                    float fog=rim(p+float2((n-.5)*.07,-.035*n),.06);
                    alpha=fog*smoothstep(.24,.76,n*.72+fine*.28)*.83;
                    color=lerp(float3(.18,.37,.11),float3(.61,.90,.26),n);
                }
                return half4(color,saturate(alpha)*outside);
            }
            ENDHLSL
        }
    }
}
