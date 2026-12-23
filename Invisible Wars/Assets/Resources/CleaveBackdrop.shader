Shader "InvisibleWars/CleaveBackdrop" {
 Properties { [PerRendererData] _MainTex("Backdrop",2D)="white"{} _Dim("Dim",Float)=0 _Power("Cut",Float)=0 _Cut("Center",Vector)=(.7,.5,0,0) }
 SubShader { Tags {"Queue"="Transparent"} Cull Off ZWrite Off ZTest [unity_GUIZTestMode] Blend SrcAlpha OneMinusSrcAlpha
 Pass { CGPROGRAM
 #pragma vertex vert
 #pragma fragment frag
 #include "UnityCG.cginc"
 sampler2D _MainTex;float _Dim,_Power;float4 _Cut;float4 _Path[4];
 struct A{float4 vertex:POSITION;float2 uv:TEXCOORD0;fixed4 color:COLOR;};struct V{float4 vertex:SV_POSITION;float2 uv:TEXCOORD0;fixed4 color:COLOR;};
 V vert(A a){V o;o.vertex=UnityObjectToClipPos(a.vertex);o.uv=a.uv;o.color=a.color;return o;}
 fixed4 frag(V i):SV_Target{
 float nearest=100;float2 push=0;
 for(int j=0;j<3;j++){float2 a=_Path[j].xy,b=_Path[j+1].xy,d=b-a;float t=saturate(dot(i.uv-a,d)/max(dot(d,d),.000001));float2 delta=i.uv-(a+t*d);float dist=length(delta);
 if(dist<nearest){nearest=dist;push=delta/max(dist,.00001);}}
 float fade=exp(-nearest*160);float2 offset=push*_Power*fade;
 fixed4 c=tex2D(_MainTex,saturate(i.uv+offset));c.rgb*=1-_Dim;return c*i.color;}

 ENDCG }
 }
}
