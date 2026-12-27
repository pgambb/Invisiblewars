Shader "InvisibleWars/WordLight" {
 Properties { [PerRendererData] _MainTex("Figure",2D)="white"{} }
 SubShader{
  Tags { "Queue"="Transparent" "RenderType"="Transparent" }
  Cull Off ZWrite Off ZTest [unity_GUIZTestMode] Blend SrcAlpha OneMinusSrcAlpha
  Pass{
   HLSLPROGRAM
   #pragma vertex vert
   #pragma fragment frag
   #include "UnityCG.cginc"
   sampler2D _MainTex;
   struct Pixel{ float4 pos:SV_POSITION; float2 uv:TEXCOORD0; half4 color:COLOR; };
   Pixel vert(appdata_full v){Pixel p;p.pos=UnityObjectToClipPos(v.vertex);p.uv=v.texcoord.xy;p.color=v.color;return p;}
   half4 frag(Pixel p):SV_Target{
    float a=tex2D(_MainTex,p.uv).a;
    float b=0;
    [unroll] for(int j=0;j<8;j++)b+=tex2D(_MainTex,p.uv+.013*float2(cos(j*.785398),sin(j*.785398))).a;
    b*=.125;
    return half4(1,.76+.24*b,.19+.72*b,max(a,.84*b)*p.color.a);
   }
   ENDHLSL
  }
 }
}
