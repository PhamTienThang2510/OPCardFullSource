Shader "Game/Voyage Reward Effects"
{
    SubShader
    {
        Tags { "Queue"="Transparent" "IgnoreProjector"="True" "RenderType"="Transparent" }
        Cull Off
        ZWrite Off
        ZTest [unity_GUIZTestMode]
        Blend SrcAlpha OneMinusSrcAlpha

        Pass
        {
            CGPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #pragma target 3.0
            #include "UnityCG.cginc"

            struct Varyings
            {
                float4 position : SV_POSITION;
                float2 uv : TEXCOORD0;
                fixed4 color : COLOR;
            };

            Varyings vert(appdata_full input)
            {
                Varyings output;
                output.position = UnityObjectToClipPos(input.vertex);
                output.uv = input.texcoord.xy;
                output.color = input.color;
                return output;
            }

            float Bubble(float2 p, float2 center, float size)
            {
                float2 q = (p - center) / size;
                q.x *= 1.45;
                float radius = length(q * float2(1, .89 + .09 * q.x));
                float body = 1 - smoothstep(.62, .82, radius);
                float rim = 1 - smoothstep(.025, .18, abs(radius - .68));
                float shine = 1 - smoothstep(.04, .47, length(q - float2(-.39,.34)));
                return body * .24 + rim * .3 + shine * .63;
            }

            float Caustics(float2 p, float time)
            {
                float2 cell = floor(p);
                float2 offset = frac(p);
                float nearest = 4;
                float next = 4;
                [unroll]
                for (int y = -1; y <= 1; y++)
                {
                    [unroll]
                    for (int x = -1; x <= 1; x++)
                    {
                        float2 neighbor = float2(x, y);
                        float2 id = cell + neighbor;
                        float2 seed = frac(sin(float2(dot(id, float2(127.1, 311.7)),
                            dot(id, float2(269.5, 183.3)))) * 43758.5453);
                        float2 sampleOffset = neighbor + .5 + .36 * sin(seed * 6.283 + time * .45) - offset;
                        float distanceSquared = dot(sampleOffset, sampleOffset);
                        next = min(next, max(nearest, distanceSquared));
                        nearest = min(nearest, distanceSquared);
                    }
                }
                return 1 - smoothstep(.016, .13, next - nearest);
            }

            fixed4 frag(Varyings input) : SV_Target
            {
                float2 p = input.uv * 2 - 1;
                float angle = atan2(p.y, p.x + .0001);
                float time = _Time.y;

                if (input.color.r < .5)
                {
                    float2 q = p * float2(1, 1.13);
                    float radius = length(q);
                    float wisps = .65 + .35 * sin(angle * 5 + radius * 12 - time * 1.8);
                    float haze = (1 - smoothstep(.37, .97, radius)) * smoothstep(.24, .49, radius);
                    float glints = pow(saturate(cos(angle * 9 - time * .95)), 28)
                        * (1 - smoothstep(.015, .08, abs(radius - .57 - .08 * sin(angle * 6 + time))));
                    float3 tint = lerp(float3(1,.23,.50), float3(1,.72,.22), .5 + .5 * sin(angle * 2 + time * .8));
                    return fixed4(lerp(tint, float3(1,.94,.70), glints), saturate(haze * wisps * .48 + glints * .8));
                }

                float radius = length(p);
                float edge = .93 + .066 * sin(angle * 5) + .037 * sin(angle * 13 + .4)
                    + .025 * sin(angle * 27 - time * .32);
                float body = 1 - smoothstep(edge - .025, edge + .03, radius);
                float glow = 1 - smoothstep(.13, .99, length(p - float2(-.08, -.04)));
                float2 currents = p * float2(10, 6) + .36 * sin(p.yx * 16 + time * .5);
                float veins = Caustics(currents, time) * smoothstep(.04, .76, glow);
                float3 water = lerp(float3(.018,.10,.26), float3(.13,.69,.94), glow);
                float bob = .045 * sin(time * 1.5);
                float bubbles = Bubble(p, float2(-.77,.27 + bob), .13)
                    + Bubble(p, float2(-.61,.53 - bob), .07)
                    + Bubble(p, float2(.73,-.35 - bob), .14)
                    + Bubble(p, float2(.56,-.49 + bob), .075);
                return fixed4(saturate(water + veins * float3(.035,.16,.2) + bubbles * float3(.25,.59,.68)),
                    saturate(body * .96 + bubbles));
            }
            ENDCG
        }
    }
}
