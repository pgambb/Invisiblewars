Shader "InvisibleWars/HeroAura"
{
    Properties
    {
        [PerRendererData] _MainTex ("Fighter Sprite", 2D) = "white" {}
        [Enum(UnityEngine.Rendering.BlendMode)] _HaloDestination ("Halo Destination", Float) = 1
    }

    SubShader
    {
        Tags { "Queue" = "Transparent" "RenderType" = "Transparent" "IgnoreProjector" = "True" }
        Cull Off
        ZWrite Off
        ZTest [unity_GUIZTestMode]
        Blend SrcAlpha [_HaloDestination]

        Pass
        {
            HLSLPROGRAM
            #pragma vertex Vert
            #pragma fragment Frag
            #include "UnityCG.cginc"

            sampler2D _MainTex;
            float4 _MainTex_TexelSize;

            struct Attributes { float4 position : POSITION; float2 uv : TEXCOORD0; half4 color : COLOR; };
            struct Varyings { float4 position : SV_POSITION; float2 uv : TEXCOORD0; half4 color : COLOR; };

            Varyings Vert(Attributes input)
            {
                Varyings output;
                output.position = UnityObjectToClipPos(input.position);
                output.uv = input.uv;
                output.color = input.color;
                return output;
            }

            half AlphaAt(float2 uv)
            {
                float2 inset = _MainTex_TexelSize.xy * 0.5;
                return tex2D(_MainTex, clamp(uv, inset, 1.0 - inset)).a;
            }

            half Surround(float2 uv, float radius)
            {
                float2 d = _MainTex_TexelSize.xy * radius;
                half horizontal = max(AlphaAt(uv + float2(d.x, 0)), AlphaAt(uv - float2(d.x, 0)));
                half vertical = max(AlphaAt(uv + float2(0, d.y)), AlphaAt(uv - float2(0, d.y)));
                float2 diagonal = d * 0.7071;
                half corners = max(max(AlphaAt(uv + diagonal), AlphaAt(uv - diagonal)),
                    max(AlphaAt(uv + float2(diagonal.x, -diagonal.y)), AlphaAt(uv + float2(-diagonal.x, diagonal.y))));
                return max(max(horizontal, vertical), corners);
            }

            half4 Frag(Varyings input) : SV_Target
            {
                half outside = 1.0 - AlphaAt(input.uv);
                half edge = Surround(input.uv, 1.9);
                half halo = Surround(input.uv, 3.5);
                return half4(input.color.rgb, input.color.a * outside * (edge * 0.78 + halo * 0.22));
            }
            ENDHLSL
        }
    }
}
