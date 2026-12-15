Shader "InvisibleWars/IdolMist"
{
    Properties
    {
        [PerRendererData] _MainTex ("Landscape", 2D) = "white" {}
        _Color ("Tint", Color) = (1,1,1,1)
        [HideInInspector] _RendererColor ("Renderer Color", Color) = (1,1,1,1)
        [HideInInspector] _Flip ("Flip", Vector) = (1,1,1,1)
        _Strength ("Haze", Range(0,1)) = 0
        _Drift ("Drift", Float) = 0
        _NightSweep ("Night shadow", Range(0,1)) = 0
    }
    SubShader
    {
        Tags { "Queue"="Transparent" "RenderType"="Transparent" }
        Cull Off ZWrite Off Blend One OneMinusSrcAlpha
        Pass
        {
            CGPROGRAM
            #pragma vertex SpriteVert
            #pragma fragment Mist
            #pragma multi_compile_instancing
            #include "UnitySprites.cginc"
            float _Strength, _Drift, _NightSweep;
            half4 Mist(v2f input) : SV_Target
            {
                half4 c = SampleSpriteTexture(input.texcoord) * input.color;
                float edge = input.texcoord.x + input.texcoord.y*.22 + .04*sin(input.texcoord.y*17);
                c.rgb *= 1 - .55 * _NightSweep * smoothstep(edge-.12, edge+.12, _NightSweep*1.5);
                half luma = dot(c.rgb, half3(.24,.65,.11));
                float2 uv = input.texcoord;
                half bank = .5 + .5 * sin(uv.y*17 + 1.9*sin(uv.x*8+_Drift) + .7*sin(uv.x*22-_Drift*.5));
                half3 dusk = lerp(c.rgb, luma*half3(.75,.86,1), .69);
                half3 fog = lerp(dusk,half3(.46,.53,.62), .09 + .16*bank*bank);
                return half4(lerp(c.rgb,fog,_Strength)*c.a,c.a);
            }
            ENDCG
        }
    }
}
