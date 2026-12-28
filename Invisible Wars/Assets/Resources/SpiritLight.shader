Shader "InvisibleWars/SpiritLight"
{
 Properties { [PerRendererData] _MainTex ("Fighter",2D)="white"{} _Mask("Equipment",2D)="black"{} _Power("Strength",Range(0,1))=0 _Evil("Fear",Float)=0 _Clock("Time",Float)=0 _Desaturate("Muted targets",Range(0,1))=0 _BurdenLight("Watchman radiance",Range(0,1))=0 _BurdenBreeze("Watchman wind",Range(0,1))=0 _Tint("Color",Color)=(1,.74,.3,1) }
 SubShader {
 Tags {"Queue"="Transparent" "RenderType"="Transparent"}
 Cull Off ZWrite Off ZTest [unity_GUIZTestMode] Blend SrcAlpha OneMinusSrcAlpha
 Pass {
 HLSLPROGRAM
 #pragma vertex vert
 #pragma fragment frag
 #include "UnityCG.cginc"
 sampler2D _MainTex,_Mask;
 float _Evil,_Power,_Clock,_Desaturate,_BurdenBreeze,_BurdenLight;
 half4 _Tint;
 struct v2f{float4 pos:SV_POSITION;float2 uv:TEXCOORD0;half4 color:COLOR;};
 v2f vert(appdata_full v){v2f o;o.pos=UnityObjectToClipPos(v.vertex);o.uv=v.texcoord.xy;o.color=v.color;return o;}
 half4 frag(v2f i):SV_Target {
    float2 poseUV = i.uv;
    if (_BurdenBreeze > 0)
    {
        float2 hem = (poseUV - float2(.475,.51)) * float2(12,9);
        float cloth = 1 - smoothstep(.40,1.26,length(hem));
        poseUV.x += .007 * cloth * _BurdenBreeze * sin(_Clock*10+poseUV.y*70);
    }
    half4 base=tex2D(_MainTex,poseUV);
    half4 mask=tex2D(_Mask,i.uv);
    float pulse=.78+.22*cos(_Clock*3.7+i.uv.y*21);
    half glow=0;
    [unroll] for(int k=0;k<8;k++)
    {
        float2 d=float2(sin(k*.785398),cos(k*.785398))*.014;
        half4 m=tex2D(_Mask,i.uv+d);
        glow+=lerp(m.r*m.a,tex2D(_MainTex,i.uv+d).a,_Evil);
    }
    glow*=.125;
    half amount=smoothstep(.12,1,_Power)*pulse;
    half radiant=mask.a*(.48*mask.r+.18*mask.g)+glow*.32;
    half corruption=abs(glow-base.a)*.95;
    base.rgb+=_Tint.rgb*amount*lerp(radiant,corruption,_Evil);
    base.rgb+=half3(1,.70,.30)*_BurdenLight*(.018+.10*pow(saturate(sin(i.uv.y*12-_Clock*3.4)),4))*base.a;
    base.rgb=lerp(_Tint.rgb,base.rgb,base.a);
    base.a=max(base.a,glow*amount*.83);
    base.rgb=lerp(base.rgb,dot(base.rgb,float3(.299,.587,.114)).xxx,_Desaturate);
    return base*i.color;
 }
 ENDHLSL
 }
 }
}