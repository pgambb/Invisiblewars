Shader "InvisibleWars/ExodusSparks"
{
    SubShader
    {
        Tags { "Queue"="Transparent" "RenderType"="Transparent" "DisableBatching"="True" }
        Pass
        {
            Cull Off ZWrite Off Blend SrcAlpha One
            CGPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #include "UnityCG.cginc"
            float4 _Phase;
            float _Height;
            struct V {float4 pos:SV_POSITION;float2 uv:TEXCOORD0;float4 color:COLOR;};
            V vert(float4 v:POSITION,float4 seed:TEXCOORD0)
            {
                float t=_Phase.x;
                float age=frac(seed.x+t*(.18+.34*seed.y));
                float theta=seed.z*61+t*(.6+seed.y)+age*5;
                float dust=step(seed.w,.115);
                float span=(.46+1.14*seed.y+age*.54);
                float2 center=float2(span*cos(theta)+sin(4*theta)*.12,age*_Height*(.49+.64*seed.z));
                center=lerp(center,float2(cos(theta),sin(theta)*.28)*(.45+age*2.45),dust);
                float r=lerp(.011+.041*pow(seed.z,6),.18+seed.y*.28,dust);
                float fade=saturate(age*6)*saturate(2-2*age)*step(seed.w,_Phase.w);
                float power=lerp(_Phase.y*(.6+.35*sin(seed.x*57+t*7)),.038,dust);
                power*=lerp(1,smoothstep(-1,.3,center.x),_Phase.z);
                V o;
                o.pos=UnityObjectToClipPos(float4(center+v.xy*r*float2(1,lerp(1.85,.48,dust)),0,1));
                o.uv=v.xy;
                o.color=float4(1,.44+seed.x*.5,.12,fade*power);
                return o;
            }
            float4 frag(V i):SV_Target
            {
                float a=saturate(1-dot(i.uv,i.uv));
                return float4(i.color.rgb,i.color.a*a*a);
            }
            ENDCG
        }
    }
}
