Shader "InvisibleWars/AngelicSpirit" {
 Properties {
  [PerRendererData] _MainTex("Frame",2D)="white"{}
  _Surface("Surface and N.V",2D)="black"{}
  _BodyOpacity("Body",Range(0,1))=.55
  _FaceOpacity("Face",Range(0,1))=.8
  _WingOpacity("Wings",Range(0,1))=.5
  _WeaponOpacity("Weapon",Range(0,1))=.7
  _OutlineColor("Radiance",Color)=(1,.72,.14,1)
  _OutlineThickness("Outline pixels",Range(.5,4))=1.4
  _GlowIntensity("Glow",Range(0,2))=1
  _Reveal("Manifest",Range(0,1))=1
  _Light("Shaft",Range(0,1))=0
  _Spirit("Translucency",Range(0,1))=1
  _Clock("Time",Float)=0
  _Mapped("Baked normals",Float)=0
  _Embers("Embers",Float)=1
 }
 SubShader {
  Tags {"Queue"="Transparent" "RenderType"="Transparent" "IgnoreProjector"="True"}
  Cull Off Lighting Off ZWrite Off ZTest [unity_GUIZTestMode]
  Blend One OneMinusSrcAlpha
  Pass {
   CGPROGRAM
   #pragma vertex vert
   #pragma fragment frag
   #pragma target 3.0
   #include "UnityCG.cginc"
   sampler2D _MainTex,_Surface;
   float4 _OutlineColor;
   float _BodyOpacity,_FaceOpacity,_WingOpacity,_WeaponOpacity,_OutlineThickness,_GlowIntensity;
   float _Reveal,_Light,_Clock,_Mapped,_Spirit,_Embers;
   struct data {float4 vertex:SV_POSITION;float2 uv:TEXCOORD0;float4 color:COLOR;};
   data vert(appdata_full i){
    data o;o.vertex=UnityObjectToClipPos(i.vertex);o.uv=i.texcoord.xy;o.color=i.color;return o;
   }
   float4 frag(data i):SV_Target{
    float2 uv=i.uv;
    float4 src=tex2D(_MainTex,uv);
    float2 px=fwidth(uv)*_OutlineThickness;
    float3 surface=tex2D(_Surface,uv).rgb;
    #ifndef UNITY_COLORSPACE_GAMMA
    surface=LinearToGammaSpace(surface);
    #endif
    // The source is already depth resolved in Blender. Never blend hidden faces.
    float high=0,low=1,halo=0,crease=0;
    [unroll] for(int n=0;n<8;n++){
     float2 d=px*float2(cos(n*.785398),sin(n*.785398));
     float4 side=tex2D(_MainTex,uv+d);
     high=max(high,side.a);low=min(low,side.a);
     crease=max(crease,abs(Luminance(src.rgb)-Luminance(side.rgb))*side.a);
     halo+=tex2D(_MainTex,uv+3*d).a*.08+tex2D(_MainTex,uv+6*d).a*.045;
    }
    float pulse=sin(_Clock*1.570796);
    float3 gold=_OutlineColor.rgb;
    float power=_GlowIntensity*(1+.11*pulse);
    // Legacy frames have no normal pass. Use the alpha contour's local slope.
    float ndv=lerp(saturate(1-(high-low)*.85),surface.g,_Mapped);
    float rim=pow(saturate(1-ndv),2.5);
    float opacity=surface.r>.81?_WingOpacity:surface.r>.515?_WeaponOpacity:surface.r>.24?_FaceOpacity:_BodyOpacity;
    if(_Mapped<.5)opacity=(uv.y>.61&&src.r>src.b*1.18)?_FaceOpacity:Luminance(src.rgb)>.59?_WeaponOpacity:_BodyOpacity;
    float show=smoothstep(uv.y*.42,uv.y*.42+.58,_Reveal);
    float a=src.a*lerp(1,saturate(opacity+.018*pulse),_Spirit)*show;
    float edge=saturate(high-low)*saturate(power)*show;
    if(gold.r>gold.g*10)gold*=lerp(.12,1,src.a);
    float3 base=src.rgb*i.color.rgb+gold*(rim*.32+crease*.24+surface.b*.29*_Mapped)*power;
    // Preserve the blue-violet cloth when a bright green plate shines through it.
    float cloth=_Mapped*(1-step(.24,surface.r))*smoothstep(.0,.012,src.b-src.g);
    base+=cloth*float3(.10,.09,.40);
    base+=surface.b*_Mapped*float3(.13,.1,.055);
    float3 col=lerp(base*a,gold*1.35+float3(.16,.16,.13),edge);
    a+=edge*(1-a);
    float bloom=(halo*.76+high*.16)*(1-src.a)*show;
    float shaft=exp(-130*pow(abs(uv.x-.5),2))*smoothstep(.08,.28,uv.y)*smoothstep(0,.18,1-uv.y)*_Light;
    float spark=0;
    [unroll] for(int j=0;j<12;j++){
     float t=frac(_Clock*(.18+.008*j)+j*.618);
     float2 p=float2(.5+(.34-.25*_Light)*sin(j*28.18+t*1.8),.13+.83*t);
     float2 delta=(p-uv)/px;
     spark+=sin(t*3.14159)*exp(-dot(delta,delta)*.84);
    }
    col+=gold*(bloom*power+shaft+spark*_Embers*(show+_Light)*1.8);
    return float4(col,a)*i.color.a;
   }
   ENDCG
  }
 }
}
