Shader "Game/Battle Spark"
{
    Properties
    {
        _MainTex ("Texture", 2D) = "white" {}
    }
    SubShader
    {
        Tags { "Queue"="Transparent" "RenderType"="Transparent" }
        Cull Off
        ZWrite Off
        Blend SrcAlpha One

        Pass
        {
            CGPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #include "UnityCG.cginc"

            struct Vertex
            {
                float4 position : POSITION;
                fixed4 color : COLOR;
                float2 uv : TEXCOORD0;
            };

            struct Fragment
            {
                float4 position : SV_POSITION;
                fixed4 color : COLOR;
                float2 uv : TEXCOORD0;
            };

            Fragment vert(Vertex input)
            {
                Fragment output;
                output.position = UnityObjectToClipPos(input.position);
                output.color = input.color;
                output.uv = input.uv;
                return output;
            }

            fixed4 frag(Fragment input) : SV_Target
            {
                float2 p = abs(input.uv * 2 - 1);
                float distance = length(p);
                float glow = 1 - smoothstep(0.02, 0.95, distance);
                float rays = (1 - smoothstep(0.01, 0.22, min(p.x, p.y))) * (1 - smoothstep(0.12, 1, max(p.x, p.y)));
                float core = 1 - smoothstep(0.02, 0.34, distance);
                return fixed4(lerp(input.color.rgb, fixed3(1, 1, 1), core * 0.75), max(glow * glow, rays) * input.color.a);
            }
            ENDCG
        }
    }
}
