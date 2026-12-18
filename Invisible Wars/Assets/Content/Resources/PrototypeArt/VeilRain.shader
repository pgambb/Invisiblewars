Shader "InvisibleWars/VeilRain"
{
    Properties { _Phase ("Elapsed", Float) = 0 }
    SubShader
    {
        Tags { "Queue"="Transparent" "RenderType"="Transparent" }
        Cull Off ZWrite Off ZTest [unity_GUIZTestMode]
        Blend SrcAlpha OneMinusSrcAlpha
        Pass
        {
            CGPROGRAM
            #pragma vertex vert_img
            #pragma fragment frag
            #include "UnityCG.cginc"
            float _Phase;
            float hash(float n) { return frac(sin(n * 37.17 + 9.7) * 4375.61); }
            fixed4 frag(v2f_img i) : SV_Target
            {
                float2 uv = i.uv;
                float col = floor(uv.x * 23);
                float speed = 3 + 4 * hash(col);
                float y = uv.y * 21 + _Phase * speed + hash(col + 37) * 19;
                float trail = frac((floor(y) + hash(col + 2) * 4) / 12);
                float2 cell = frac(float2(uv.x * 23, y));
                float glyph = hash(col * 71 + floor(y));
                float2 stroke = abs(cell - .5);
                float stem = step(stroke.x, .068) * step(stroke.y, .32);
                float bars = step(abs(stroke.y - .19), .052) * step(stroke.x, .24);
                float slash = step(abs(cell.x - (.21 + .58 * (glyph > .5 ? cell.y : 1-cell.y))), .06) * step(stroke.y,.30);
                float ink = saturate(stem + bars * step(.33,glyph) + slash);
                float rim = smoothstep(0,.12,uv.x)*smoothstep(0,.12,1-uv.x)*smoothstep(0,.08,uv.y)*smoothstep(0,.08,1-uv.y);
                float entry = smoothstep(0,.18, _Phase * 1.8 - (1-uv.y) - hash(col)*.18);
                float bright = pow(1-trail,2);
                return fixed4(lerp(float3(.16,.51,.36),float3(.69,1,.88),bright),
                    rim * entry * (.025 + ink * (.14 + .76 * bright)));
            }
            ENDCG
        }
    }
}
