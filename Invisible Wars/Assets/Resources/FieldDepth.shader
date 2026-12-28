Shader "InvisibleWars/FieldDepth"
{
 Properties { [PerRendererData] _MainTex("Environment",2D)="white"{} _Rain("Storm",Float)=0 _Band("Layer",Float)=0 _Night("Night",Float)=0 _Breeze("Time",Float)=0 _Offset("Pan",Float)=0 _IdolStrength("Idol influence",Float)=0 _IdolDrift("Idol drift",Float)=0 _BurdenPressure("Burden surge",Vector)=(0,0,0,0) _WatchPressure("Watchman pressure",Vector)=(0,0,0,0) _WatchImpulse("Watchman impact",Float)=0 _Moon("Moon mask: centre, radius, aspect",Vector)=(0,0,0,0) }
 SubShader {
 Tags {"Queue"="Transparent" "RenderType"="Transparent"}
 Cull Off ZWrite Off ZTest [unity_GUIZTestMode] Blend SrcAlpha OneMinusSrcAlpha
 Pass {
 HLSLPROGRAM
 #pragma vertex vert
 #pragma fragment frag
 #include "UnityCG.cginc"
 sampler2D _MainTex;
 float _Rain,_Night,_Band,_Breeze,_Offset,_IdolStrength,_IdolDrift;
 float4 _Moon,_WatchPressure,_BurdenPressure;
 float _WatchImpulse;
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
    float warm=0;
    if(_WatchPressure.w>0)
    {
        float2 v=(uv-_WatchPressure.xy)*float2(1,.64);
        float r=length(v);
        float band=exp(-pow((r-_WatchPressure.z)*22,2))*_WatchPressure.w;
        float soil=1-smoothstep(.24,.56,uv.y);
        float2 away=v/max(.03,r);
        uv-=away*band*(.003+.012*soil);
        uv.x+=_WatchImpulse;
        uv.y+=_WatchImpulse*.32;
        warm=band*(.016+.039*soil);
    }
    if(_BurdenPressure.w>0)
    {
        float2 v=(uv-_BurdenPressure.xy)*float2(1,2.7);
        float radius=length(v);
        float spread=exp(-pow((radius-_BurdenPressure.z)*13,2))*_BurdenPressure.w;
        uv-=v/max(.026,radius)*float2(.019,.006)*spread;
        warm+=spread*.066;
    }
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
    // The opaque lunar disc covers the painted sun, tracking the same UV pan as the scenery.
    // Analytic surface detail needs no texture or duplicate nighttime background.
    if(_Night>.5 && _Moon.z>0) {
        float2 m=(uv-_Moon.xy)*float2(_Moon.w,1)/_Moon.z;
        float radius=length(m);
        float aa=max(fwidth(radius),.008);
        float disc=1-smoothstep(1-aa,1+aa,radius);
        float maria=(1-smoothstep(.23,.48,length(m-float2(-.24,.24))))*.20;
        maria+=(1-smoothstep(.13,.31,length(m-float2(.29,.05))))*.16;
        maria+=(1-smoothstep(.16,.34,length(m-float2(.06,-.35))))*.14;
        float grain=sin(m.x*33+sin(m.y*19))*sin(m.y*29+m.x*7)*.018;
        float limb=sqrt(saturate(1-radius*radius));
        half3 lunar=half3(.72,.79,.86)*( .80+.20*limb-maria+grain);
        float halo=exp(-radius*radius*1.8)*.065;
        c+=half3(.40,.52,.68)*halo;
        c=lerp(c,lunar,disc);
    }
    // Match the board IdolMist palette without tinting characters or the UI.
    half luma=dot(c,half3(.24,.65,.11));
    float bank=.5+.5*sin(uv.y*17+1.9*sin(uv.x*8+_IdolDrift)+.7*sin(uv.x*22-_IdolDrift*.5));
    half3 dusk=lerp(c,luma*half3(.75,.86,1),.69);
    half3 fog=lerp(dusk,half3(.46,.53,.62),.09+.16*bank*bank);
    c=lerp(c,fog,_IdolStrength)+warm*half3(1,.67,.23);
    return half4(c,alpha);
 }
 ENDHLSL
 }
 }
}