Shader "InvisibleWars/PitchWall"
{
    Properties { _MainTex ("UI", 2D) = "white" {} _Phase ("Time", Float) = 0 }
    SubShader
    {
        Tags { "Queue"="Transparent" "RenderType"="Transparent" "IgnoreProjector"="True" }
        Cull Off ZWrite Off ZTest [unity_GUIZTestMode]
        Blend SrcAlpha OneMinusSrcAlpha
        Pass
        {
            CGPROGRAM
            #pragma vertex vert_img
            #pragma fragment frag
            #include "UnityCG.cginc"
            float _Phase;

            float hash(float n) { return frac(sin(n * 73.19) * 4375.18); }
            fixed4 frag(v2f_img i) : SV_Target
            {
                float2 uv = i.uv;
                float t = _Phase;
                // Pitch travels from the enemy's hand, breaking into droplets near the ground.
                float tar = 0;
                for (int k = 0; k < 6; k++)
                {
                    float u = (t - k * .023) / .38;
                    float2 pos = lerp(float2(.94,.52), float2(.39 + .13*hash(k),.13), saturate(u));
                    pos.y += .38 * sin(3.14159*saturate(u));
                    float d = length((uv-pos)*float2(1.65,1));
                    tar = max(tar, (1-smoothstep(.013,.030+.009*hash(k+5),d))*step(0,u)*(1-step(1,u)));
                }
                float spread = saturate((t-.32)*3.5);
                float x = (uv.x-.45)/max(.001,spread);
                float baseY = .13 + .08*x;
                float pool = (1-smoothstep(.89,1,length(float2(x/.38,(uv.y-baseY)/.065))))*spread;
                // An ember follows the pitch and lights the pool from right to left.
                float u = saturate((t-.41)/.22);
                float2 sparkPos = lerp(float2(.94,.50),float2(.65,.16),u);
                sparkPos.y += .09*sin(3.14159*u);
                float spark = (1-smoothstep(.009,.037,length((uv-sparkPos)*float2(1.65,1)))) * step(.41,t)*(1-step(.63,t));
                float lit = smoothstep(.60,.79,t-(.67-uv.x)*.32);
                float y = uv.y-baseY;
                float edge = saturate(1-pow(abs(x/.38),3));
                float wave = x*54 + sin(y*9-t*5)*1.5 + sin(x*19+t*4);
                float height = edge*(.20+.29*pow(.5+.5*sin(wave),1.4)+.10*(.5+.5*sin(x*27-t*6)));
                float flame = lit*smoothstep(-.035,.012,y)*(1-smoothstep(height-.018,height+.01,y))*smoothstep(.005,.055,edge);
                float core = saturate(1-y/max(.015,height));
                float3 fire = lerp(float3(.92,.16,.025),float3(1,.82,.23),core*core);
                float3 color = lerp(float3(.095,.054,.038),fire,flame);
                color = lerp(color,float3(1,.82,.37),spark);
                return fixed4(color,max(max(tar,pool),max(flame,spark)));
            }
            ENDCG
        }
    }
}