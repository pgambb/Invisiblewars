Shader "InvisibleWars/EliasFaith"
{
    Properties
    {
        [PerRendererData] _MainTex ("Hero",2D) = "white" {}
        _Zones ("Light regions",2D) = "black" {}
        _Faith ("Faith",Range(0,1)) = 0
        _Clock ("Animation",Float) = 0
        _Glow ("Crystal intensity",Range(0,2)) = 0.62
        _Radiance ("Full armor intensity",Range(0,2)) = 0.48
        _Cleave ("Cleave charge",Range(0,1)) = 0
        _Speed ("Seam speed",Range(0,4)) = 0.64
    }
    SubShader
    {
        Tags { "Queue"="Transparent" "RenderType"="Transparent" }
        Cull Off ZWrite Off ZTest [unity_GUIZTestMode]
        Blend SrcAlpha OneMinusSrcAlpha
        Pass
        {
            HLSLPROGRAM
            #pragma vertex Vert
            #pragma fragment Frag
            #include "UnityCG.cginc"
            sampler2D _MainTex, _Zones;
            float _Faith, _Clock, _Glow, _Radiance, _Speed, _Cleave;
            struct Data { float4 pos:POSITION; float2 uv:TEXCOORD0; half4 color:COLOR; };
            struct Pixel { float4 pos:SV_POSITION; float2 uv:TEXCOORD0; half4 color:COLOR; };
            Pixel Vert(Data v)
            {
                Pixel o; o.pos=UnityObjectToClipPos(v.pos); o.uv=v.uv; o.color=v.color; return o;
            }
            half3 zones(float2 uv)
            {
                half4 z=tex2D(_Zones,uv);
                return z.rgb*z.a;
            }
            half4 Frag(Pixel p):SV_Target
            {
                half4 c=tex2D(_MainTex,p.uv);
                half3 z=zones(p.uv);
                half3 spread=0;
                [unroll] for(int i=0;i<8;i++)
                {
                    float a=i*0.785398;
                    float2 d=float2(cos(a),sin(a));
                    spread += zones(p.uv+d*.007)+zones(p.uv+d*.017)*.6;
                }
                spread /= 12.8;
                half full=step(.9999,_Faith);
                half power=smoothstep(.12,.83,_Faith);
                half seam=min(z.r,z.b);
                half crystal=z.r-seam;
                half wave=pow(saturate(.5+.5*cos((p.uv.y+p.uv.x*.38-_Clock*_Speed)*24)),4);
                half cold=_Glow*((crystal+spread.r*1.6)*(.13+power)+power*(z.g*.39+spread.g*.34));
                half warm=full*_Radiance*((z.b-seam)+spread.b+seam*wave*2);
                half halo=spread.g*full*_Radiance;
                c.rgb*=1-crystal*(1-power)*.28;
                c.rgb+=half3(.43,.88,1)*(cold+halo)+half3(1,.79,.45)*warm;
                half shieldCharge=saturate(_Cleave*4)*(z.b-seam);
                half bodyCharge=saturate((_Cleave-.15)*3)*crystal;
                half bladeCharge=saturate((_Cleave-.35)*2)*(z.g+spread.g*.8);
                c.rgb+=half3(.55,1,1)*(shieldCharge*.8+bodyCharge+bladeCharge*1.6);
                c.rgb=lerp(half3(.62,.93,1),c.rgb,c.a);
                c.a=max(c.a,halo);
                return c*p.color;
            }
            ENDHLSL
        }
    }
}
