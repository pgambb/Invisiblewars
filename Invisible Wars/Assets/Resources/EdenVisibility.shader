Shader "InvisibleWars/EdenVisibility"
{
    Properties { _MainTex ("Landscape", 2D) = "white" {} _VisibilityMask("Explored R, current G",2D)="black" {} }
    SubShader
    {
        Cull Off ZWrite Off ZTest Always
        Pass
        {
            CGPROGRAM
            #pragma vertex vert_img
            #pragma fragment frag
            #include "UnityCG.cginc"
            sampler2D _MainTex, _VisibilityMask;
            float4 _ViewRect;
            float _TravelBlend;
            fixed4 frag(v2f_img i):SV_Target
            {
                float2 world=_ViewRect.xy+i.uv*_ViewRect.zw;
                float2 maskUV=(world+float2(27,15.25))/float2(54,30.5);
                float3 mask=tex2D(_VisibilityMask,maskUV).rgb;
                float2 state=float2(mask.r,lerp(mask.g,mask.b,_TravelBlend));
                float4 landscape=tex2D(_MainTex,i.uv);
                float brightness=lerp(lerp(.78,.90,state.r),1,state.g);
                float saturation=lerp(lerp(.65,.88,state.r),1,state.g);
                float grey=dot(landscape.rgb,float3(.299,.587,.114));
                return float4(lerp(grey.xxx,landscape.rgb,saturation)*brightness,landscape.a);
            }
            ENDCG
        }
    }
}
