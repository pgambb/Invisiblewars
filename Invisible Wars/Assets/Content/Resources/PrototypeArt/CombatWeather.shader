Shader "InvisibleWars/CombatWeather"
{
 Properties { _WardOnly("Hero layer",Float)=0 _Cast("Cast",Float)=-10 _Mode("Field",Float)=0 _Pitch("Pitch",Float)=0 _Cold("Cold",Float)=0 _Ward("Ward",Float)=0 _Toss("Toss",Float)=-10 _Motion("Motion",Float)=1 }
 SubShader { Tags {"Queue"="Transparent" "RenderType"="Transparent"} Cull Off ZWrite Off ZTest Always Blend SrcAlpha OneMinusSrcAlpha
 Pass {
 CGPROGRAM
 #pragma vertex vert
 #pragma fragment frag
 #include "UnityCG.cginc"
 struct io {float4 vertex:SV_POSITION;float2 uv:TEXCOORD0;};
 io vert(appdata_base v){io o;o.vertex=UnityObjectToClipPos(v.vertex);o.uv=v.texcoord;return o;}
 float _WardOnly,_Cast,_Mode,_Pitch,_Cold,_Ward,_Toss,_Motion;
 float4 frag(io i):SV_Target {
 float2 u=i.uv; float t=_Time.y*_Motion;
 float edge=saturate(length((u-.5)*float2(1.35,1.5)));
 float4 c=float4(0,0,0,0);
 if(_Mode==1){
 float2 brick=u*float2(14,9);brick.x+=.5*fmod(floor(brick.y),2);
 float mortar=smoothstep(.02,.12,min(frac(brick.x),frac(brick.y)));
 float arch=smoothstep(.35,.37,length((u-float2(.52,.16))*float2(1.8,.85)));
 float flame=.21+.08*sin(37*u.x+t*3)+.045*sin(91*u.x-t*5);
 float fire=smoothstep(flame+.04,flame-.04,u.y);
 c=float4(lerp(lerp(float3(.39,.09,.022),float3(.16,.04,.026),mortar)*(.55+arch),float3(1,.37,.045),fire),.72+.24*fire);}
 if(_Mode==2||_Cold>0){float ice=saturate((edge-.32)*2.2+.12*sin(u.x*73+sin(u.y*37+t)));
 c=lerp(c,float4(.48,.84,1,saturate(ice*(.55+_Cold*.4))),max(ice,.15));}
 if(_Pitch>0){float k=saturate((_Time.y-_Toss)*1.6)*_Motion+(1-_Motion);
 float2 pos=lerp(float2(.78,.45),float2(.23,.31),k);pos.y+=sin(k*3.14159)*.26;
 float blob=length((u-pos)*float2(1.7,lerp(1,3.5,k)));
 if(blob<.035+.015*k+.005*sin(u.x*260))c=float4(.11,.066,.025,.94);}
 if(_Ward>0){float2 q=(u-float2(.5,.50))*float2(.56,.49);
 float reveal=lerp(1,saturate((_Time.y-_Cast)*2),_Motion);
 float d=length(q);float ring=1-smoothstep(.004,.014,abs(d-.205*reveal));
 if(_Ward==3 || _Ward==2){
 // Woven mantle: two hanging panels cross the shoulders and unfurl.
 float y=saturate((.14-q.y)/.28);
 float threadDistance=abs(abs(q.x)-(.025+.055*y));
 float cloth=(1-smoothstep(.014,.023,threadDistance))*step(q.y,.14)*step(.14-.28*reveal,q.y);
 float weave=.45+.45*pow(cos((q.y+q.x*.3)*160),4);
 float3 dye=_Ward==3?lerp(float3(.94,.83,.58),float3(.21,.33,.56),weave):float3(.29,.7,.96);
 c=lerp(c,float4(dye,.9),cloth);}
 else if(_Ward==5){
 float pulse=1-smoothstep(.005,.018,abs(length(q*float2(1,3))-.14));
 c=lerp(c,float4(1,.61,.21,.8),pulse*reveal);}
 else if(_Ward==4){float shaft=saturate(1-abs(q.x)*7)*smoothstep(-.23,.25,q.y);
 c=lerp(c,float4(1,.85,.49,.48),shaft*reveal);}
 else if(d<.22)c=lerp(c,float4(.33,.78,1,.6+.12*sin(3*t)),ring+.15*saturate(1-d/.2));}
 return c;}
 ENDCG
 }
 }
}
