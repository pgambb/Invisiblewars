Shader "InvisibleWars/FieldDepth"
{
 Properties { [PerRendererData] _MainTex("Environment",2D)="white"{} _Rain("Storm",Float)=0 _Band("Layer",Float)=0 _Night("Night",Float)=0 _Breeze("Time",Float)=0 _Offset("Pan",Float)=0 }
 SubShader {
 Tags {"Queue"="Transparent" "RenderType"="Transparent"}
 Cull Off ZWrite Off ZTest [unity_GUIZTestMode] Blend SrcAlpha OneMinusSrcAlpha
 Pass {
 HLSLPROGRAM
 #pragma vertex vert
 #pragma fragment frag
 #include "UnityCG.cginc"
 sampler2D _MainTex;
 float _Rain,_Night,_Band,_Breeze,_Offset;
 struct v2f {float4 pos:SV_POSITION;float2 uv:TEXCOORD0;};
 v2f vert(appdata_base i){v2f o;o.pos=UnityObjectToClipPos(i.vertex);o.uv=i.texcoord.xy;return o;}
 half4 frag(v2f i):SV_Target {
    float2 uv=i.uv;
    float edge=smoothstep(.25,.5,abs(uv.x-.5));
    float sky=smoothstep(.86,.94,uv.y);
    float grass=edge*(1-smoothstep(.05,.25,uv.y));
    float alpha=1;
    if(_Band==1)alpha=1-smoothstep(.79,.87,uv.y);
    if(_Band==2)alpha=1-smoothstep(.62,.74,uv.y);
    if(_Band==3)alpha=1-smoothstep(.03,.14+edge*.12,uv.y);
    clip(alpha-.001);
    uv.x+=.007*sin(_Breeze*.14)*sky+.002*sin(uv.x*102+_Breeze*2.6)*grass;
    uv.x+=.0014*sin(uv.y*38+_Breeze)*edge;
    uv.x+=_Offset*(_Band-1)*.0025;
    half3 c=tex2D(_MainTex,clamp(uv,.002,.998)).rgb;
    float2 p=uv*float2(40,22)+float2(_Breeze*.3,-_Breeze*.55);
    float seed=frac(sin(dot(floor(p),float2(49.6,88.1)))*4145.3);
    float dust=step(.92,seed)*(1-smoothstep(.008,.056,length(frac(p)-.5)))*(.5+.5*cos(_Breeze*2+seed*128));
    if (_Rain>.5) {
        float2 cell=float2((uv.x-.14*uv.y)*145,uv.y*6+_Breeze*4.7);
        float drop=frac(sin(dot(floor(cell),float2(12.99,78.23)))*1523.6);
        float2 d=(frac(cell)-.5)*float2(13,12);
        c+=step(.78,drop)*.16*(1-smoothstep(.12,1,length(d)));
    }
    c=lerp(c,c*float3(.19,.31,.57)+float3(.012,.023,.068),_Night);
    c=c*(.92-.26*edge-.14*(1-smoothstep(.05,.42,uv.y)))+dust*half3(.71,.57,.24);
    return half4(c,alpha);
 }
 ENDHLSL
 }
 }
}