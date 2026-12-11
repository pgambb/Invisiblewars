Shader "InvisibleWars/BoardActorOutline"
{
    Properties
    {
        [PerRendererData] _MainTex ("Sprite Texture", 2D) = "white" {}
        _Color ("Tint", Color) = (1, 1, 1, 1)
        [HideInInspector] _RendererColor ("Renderer Color", Color) = (1, 1, 1, 1)
        [HideInInspector] _Flip ("Flip", Vector) = (1, 1, 1, 1)
    }
    SubShader
    {
        Tags { "Queue"="Transparent" "RenderType"="Transparent" "IgnoreProjector"="True" }
        Cull Off
        ZWrite Off
        Blend One OneMinusSrcAlpha

        Pass
        {
            CGPROGRAM
            #pragma vertex SpriteVert
            #pragma fragment OutlineFrag
            #pragma multi_compile_instancing
            #include "UnitySprites.cginc"

            float4 _MainTex_TexelSize;

            fixed4 OutlineFrag(v2f input) : SV_Target
            {
                fixed4 source = SampleSpriteTexture(input.texcoord);
                float2 step = _MainTex_TexelSize.xy * 2.2;
                half edge = max(
                    max(SampleSpriteTexture(input.texcoord + float2(step.x, 0)).a,
                        SampleSpriteTexture(input.texcoord - float2(step.x, 0)).a),
                    max(SampleSpriteTexture(input.texcoord + float2(0, step.y)).a,
                        SampleSpriteTexture(input.texcoord - float2(0, step.y)).a));
                half outline = saturate(edge - source.a);
                half alpha = (source.a + outline * 0.92) * input.color.a;
                half3 ink = half3(0.89, 0.77, 0.53);
                half3 rgb = source.rgb * input.color.rgb * source.a + ink * outline * 0.92;
                return half4(rgb * input.color.a, alpha);
            }
            ENDCG
        }
    }
}
