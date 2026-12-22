Shader "InvisibleWars/BrimstoneRain" {
 Properties{[PerRendererData]_MainTex("Rock",2D)="white"{} _Mode("Pass",Float)=0 _Age("Age",Float)=0}
 SubShader{Tags{"Queue"="Transparent" "RenderType"="Transparent"}
 Cull Off ZWrite Off ZTest [unity_GUIZTestMode] Blend One OneMinusSrcAlpha
 Pass{
 CGPROGRAM
 #pragma vertex vert
 #pragma fragment frag
 #pragma target 3.0
 #include "UnityCG.cginc"
 sampler2D _MainTex;
 float _Mode,_Age;
 struct io{float4 pos:SV_POSITION;float2 uv:TEXCOORD0;float4 color:COLOR;};
 io vert(appdata_full i){io o;o.pos=UnityObjectToClipPos(i.vertex);o.color=i.color;o.uv=i.texcoord.xy;return o;}
 float hash(float2 p){return frac(sin(dot(p,float2(41.3,289.7)))*4312.32);}
 float noise(float2 p){
  float2 i=floor(p),f=frac(p);f=f*f*(3-2*f);
  return lerp(lerp(hash(i),hash(i+float2(1,0)),f.x),lerp(hash(i+float2(0,1)),hash(i+1),f.x),f.y);
 }
 float4 frag(io i):SV_Target{
  float2 uv=i.uv,p=uv*2-1;
  float r=length(p),t=_Age;
  float3 hot=float3(1,.34,.025),core=float3(1,.91,.42);
  float a=i.color.a;
  if(_Mode<.5){
   float2 q=uv*float2(8,5)+float2(t*.29,0);
   float n=noise(q)*.54+noise(q*2.2-t*.34)*.29+noise(q*5.3+t*.49)*.17;
   float cloud=smoothstep(.59,1,uv.y+n*.24);
   float flash=pow(saturate(sin(13*t)*.5+.5),10);
   float3 sky=lerp(float3(.82,.14,.008),float3(.038,.012,.019),smoothstep(.36,.72,n));
   sky+=hot*flash*saturate(.7-n)*1.6;
   return float4(lerp(float3(.042,.01,.014),sky,cloud),.55+cloud*.43)*a;
  }
  if(_Mode<1.5){
   float y=uv.y;
   float n=noise(float2(p.x*7,y*13-20*t));
   float d=abs(p.x+.24*(n-.5)*y)/max(.001,1-y);
   float flame=exp(-d*d*2.8)*smoothstep(0,.13,y)*(1-y);
   float smoke=exp(-p.x*p.x*4)*n*y*(1-y)*2;
   float2 v=(uv-float2(.5,.125))*float2(1.85,7.4);
   float angle=t*5+uv.x*.3;
   float2 s=mul(float2x2(cos(angle),-sin(angle),sin(angle),cos(angle)),v)+.5;
   float4 rock=tex2D(_MainTex,s)*step(max(abs(s.x-.5),abs(s.y-.5)),.499);
   float3 fire=lerp(float3(1,.08,0),core,saturate(flame*1.45))*flame;
   return float4(lerp(smoke*.047+fire*2,rock.rgb+.34*core,rock.a),saturate(smoke+flame+rock.a))*a;
  }
  if(_Mode<2.5){
   float d=abs(r-.74)+noise(p*13-t*6)*.09;
   return float4((hot+core*exp(-d*32))*exp(-d*9)*4,exp(-d*11))*a;
  }
  if(_Mode<3.5){
   float n=noise(p*3+float2(0,-t*1.4));
   return float4(.059,.037,.034,1)*a*saturate((1-r)*1.8)*n;
  }
  return float4(i.color.rgb*(exp(-r*r*5)+exp(-r*17)*2),0)*a;
 }
 ENDCG
 }
 }
}
