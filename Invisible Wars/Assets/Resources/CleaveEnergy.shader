Shader "InvisibleWars/CleaveEnergy" {
 SubShader { Tags {"Queue"="Transparent" "RenderType"="Transparent"} Cull Off ZWrite Off ZTest [unity_GUIZTestMode] Blend SrcAlpha One
 Pass { CGPROGRAM
 #pragma vertex vert
 #pragma fragment frag
 #include "UnityCG.cginc"
 struct A {float4 vertex:POSITION; fixed4 color:COLOR;}; struct V {float4 vertex:SV_POSITION; fixed4 color:COLOR;};
 V vert(A a){V o;o.vertex=UnityObjectToClipPos(a.vertex);o.color=a.color;return o;}
 fixed4 frag(V i):SV_Target{return i.color;}
 ENDCG }
 }
}
