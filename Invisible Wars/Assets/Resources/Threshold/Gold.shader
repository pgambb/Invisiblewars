Shader "InvisibleWars/Threshold/Gold"
{
 Properties { _MainTex("Gold",2D)="white"{} }
 SubShader { Tags { "Queue"="Transparent" "RenderType"="Transparent" }
 Cull Off Lighting Off ZWrite Off ZTest Always Blend SrcAlpha OneMinusSrcAlpha
 Pass {
 CGPROGRAM
 #include "UnityCG.cginc"
 #pragma vertex vert
 #pragma fragment frag
 sampler2D _MainTex;
 float _Sweep;
 struct app { float4 vertex:POSITION;float2 uv:TEXCOORD0;float4 color:COLOR; };
 struct v2f {float4 pos:SV_POSITION;float2 uv:TEXCOORD0;float4 color:COLOR;};
 v2f vert(app v){v2f o;o.pos=UnityObjectToClipPos(v.vertex);o.uv=v.uv;o.color=v.color;return o;}
 float4 frag(v2f i):SV_Target{
   float4 c=tex2D(_MainTex,i.uv);
   float d=abs(i.uv.x+.11*i.uv.y-_Sweep);
   c.rgb+=float3(1.1,.89,.62)*(.4*exp(-22.*d)+1.2*exp(-125.*d))*smoothstep(.04,.6,c.r);
   return c*i.color;
 }
 ENDCG
 }
 }
}
