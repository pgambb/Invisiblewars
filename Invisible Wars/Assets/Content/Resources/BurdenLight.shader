Shader "Watchman/BurdenLight" {
 Properties {
  [PerRendererData] _MainTex("Silhouette",2D)="white"{}
  _Locks("Curls",2D)="black"{}
  _Power("Charge",Float)=0
  _Clock("Time",Float)=0
 }
 SubShader {
  Tags {"Queue"="Transparent" "RenderType"="Transparent" "IgnoreProjector"="True"}
  ZWrite Off ZTest [unity_GUIZTestMode] Cull Off Blend SrcAlpha OneMinusSrcAlpha
  Pass {
   CGPROGRAM
   #pragma vertex vert
   #pragma fragment frag
   #pragma target 3.0
   #include "UnityCG.cginc"
   struct v2f {float4 vertex:SV_POSITION;float2 uv:TEXCOORD0;};
   v2f vert(appdata_base v){v2f o;o.vertex=UnityObjectToClipPos(v.vertex);o.uv=(v.texcoord.xy-.5)*1.36+.5;return o;}
   sampler2D _MainTex,_Locks;
   float _Power,_Clock;
   float rim(float2 uv,float r) {
    float a=0;
    [unroll]for(int i=0;i<12;i++){
     float angle=i*.523599;
     a+=tex2D(_MainTex,uv+r*float2(cos(angle),sin(angle))).a;
    }
    return a/12;
   }
   float4 frag(v2f i):SV_Target{
    float2 uv=i.uv;float p=_Power;float t=_Clock;
    float2 q=uv-float2(.505,.53);
    float sway=sin(q.y*21-t*2.4+q.x*27)*.008;
    float flutter=sin(uv.x*93+sin(q.y*12-t*1.6)*1.7+t*.8);
    float2 v=uv-float2(sway,p*(.012+.008*flutter));
    float core=rim(uv,.009+.012*p);
    float glow=rim(v,.026+.025*p);
    float e=length((q-float2(sway,0))*float2(4.7,2.33));
    float outer=1-smoothstep(.54,1.09+.42*p+.055*flutter,e);
    float light=saturate(2.1*core+1.22*glow+.58*outer);
    float a=light*(.29+.71*sqrt(p));
    float3 col=lerp(float3(.68,.87,1),1,saturate(light*1.58));
    [unroll]for(int j=0;j<14;j++){
     float h=frac(j*.38197+t*(.18+.02*(j%5)));
     float2 spot=float2((j%2==0?-1:1)*(.136+.114*frac(j*.618)+sin(t+j+h*5)*.028),-.34+.77*h);
     float2 offsetUV=abs(q-spot);
     float glint=saturate(1-(offsetUV.x*238+offsetUV.y*77))*sin(h*3.14159);
     a=saturate(a+glint*p*1.4);col=lerp(col,1,glint);
    }
    float4 hair=tex2D(_Locks,saturate(uv));
    hair.a*=smoothstep(0,.29,p);
    float alpha=hair.a+a*(1-hair.a);
    return float4(lerp(col,hair.rgb,hair.a/max(.0001,alpha)),alpha);
   }
   ENDCG
  }
 }
}
