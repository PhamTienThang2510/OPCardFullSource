Shader "Game/Main Hub Scenery"
{
    Properties
    {
        _MainTex ("Texture", 2D) = "white" {}
        _Color ("Tint", Color) = (1,1,1,1)
        _Cutoff ("Alpha cutoff", Range(0,1)) = 0
        [Toggle] _Spin ("Windmill", Float) = 0
        [Toggle] _Water ("Water", Float) = 0
        _WaterHorizon ("Water horizon", Color) = (0.47, 0.43, 0.65, 1)
        _WaterFlow ("Water flow (world X and Z)", Vector) = (0,0,0,0)
        _CliffCurve ("Cliff curve", Float) = 0
        _CliffWidth ("Cliff half width", Float) = 11
        _CliffWrap ("Cliff horizontal wrap", Float) = 4.3
        _CliffLift ("Cliff center lift", Float) = 0.08
        _CliffArch ("Cliff arch height", Float) = -0.44
        _CliffSlope ("Cliff side slope", Float) = -0.30
        _WaveFoam ("Wave foam", Range(0,1)) = 0
        [Enum(UnityEngine.Rendering.CullMode)] _Cull ("Cull", Float) = 2
        [Enum(UnityEngine.Rendering.BlendMode)] _SrcBlend ("Source blend", Float) = 1
        [Enum(UnityEngine.Rendering.BlendMode)] _DstBlend ("Destination blend", Float) = 0
        [Toggle] _ZWrite ("Depth write", Float) = 1
    }

    SubShader
    {
        Pass
        {
            Cull [_Cull]
            Blend [_SrcBlend] [_DstBlend]
            ZWrite [_ZWrite]

            CGPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #include "UnityCG.cginc"

            sampler2D _MainTex;
            float4 _MainTex_ST;
            fixed4 _Color;
            float _Cutoff;
            float _Water;
            fixed4 _WaterHorizon;
            float4 _WaterFlow;
            float _WaveFoam;
            float _Spin;
            float _CliffCurve;
            float _CliffWidth;
            float _CliffWrap;
            float _CliffLift;
            float _CliffArch;
            float _CliffSlope;

            struct Varyings
            {
                float4 position : SV_POSITION;
                float2 uv : TEXCOORD0;
                float3 world : TEXCOORD1;
            };

            Varyings vert(appdata_base input)
            {
                Varyings output;
                output.world = mul(unity_ObjectToWorld, input.vertex).xyz;
                // The scenery camera views the shelf along X, with local Z running along the ridge.
                float along = clamp(input.vertex.z / max(_CliffWidth, 0.01), -1.3, 1.3);
                float bend = along * along;
                output.world.x -= _CliffCurve * bend * _CliffWrap;
                output.world.y += _CliffCurve * (_CliffLift - bend * _CliffArch + along * _CliffSlope);
                output.position = UnityWorldToClipPos(output.world);
                output.uv = TRANSFORM_TEX(input.texcoord, _MainTex);
                return output;
            }

            float WaterLatticeValue(float2 corner)
            {
                float3 hash = frac(corner.xyx * .1031);
                hash += dot(hash, hash.yzx + 33.33);
                return frac((hash.x + hash.y) * hash.z);
            }

            float WaterNoise(float2 position)
            {
                float2 cell = floor(position);
                float2 blend = frac(position);
                blend = blend * blend * (3 - 2 * blend);
                // Neighboring cells must evaluate their shared corners from identical coordinates.
                float bottom = lerp(WaterLatticeValue(cell), WaterLatticeValue(cell + float2(1, 0)), blend.x);
                float top = lerp(WaterLatticeValue(cell + float2(0, 1)),
                    WaterLatticeValue(cell + float2(1, 1)), blend.x);
                return lerp(bottom, top, blend.y);
            }

            fixed4 frag(Varyings input) : SV_Target
            {
                float2 uv = input.uv;
                if (_Spin > 0.5)
                {
                    float angle = 0.36 + _Time.y * 0.13;
                    float sine, cosine;
                    sincos(angle, sine, cosine);
                    uv = mul(float2x2(cosine, -sine, sine, cosine), uv - 0.5) + 0.5;
                }
                fixed4 color = tex2D(_MainTex, uv) * _Color;
                clip(color.a - _Cutoff);
                if (_Water > 0.5 && dot(_WaterFlow.xy, _WaterFlow.xy) > 1e-6)
                {
                    float speed = length(_WaterFlow.xy);
                    float2 dir = _WaterFlow.xy / speed;
                    float2 across = float2(-dir.y, dir.x);
                    float2 offset = input.world.xz - _WorldSpaceCameraPos.xz;
                    float along = dot(input.world.xz, dir) - speed * _Time.y;
                    float side = dot(input.world.xz, across);
                    float warp = WaterNoise(float2(along * .75, side * 2.4));
                    float2 streamUV = float2(along, side + (warp - .5) * .18);
                    float ribbons = WaterNoise(streamUV * float2(1.5, 12));
                    float threads = WaterNoise(streamUV * float2(2.8, 33) + 17);
                    float swells = WaterNoise(streamUV * float2(.85, 4.8) + 31);
                    float depth = saturate(length(offset) / 35);
                    float glints = smoothstep(.45, .85, ribbons) * (.035 + .08 * threads);
                    color.rgb = lerp(_Color.rgb, _WaterHorizon.rgb, depth) * lerp(.87, 1.17, swells);
                    color.rgb += fixed3(.58, .67, 1) * glints;
                    float foamBodies = smoothstep(.67, .85, ribbons * .72 + swells * .28);
                    float foamThreads = smoothstep(.76, .91, threads) * smoothstep(.47, .7, ribbons);
                    float foam = saturate(foamBodies + foamThreads * .78);
                    color.rgb = lerp(color.rgb, fixed3(.92, .95, 1), foam * _WaveFoam);
                }
                else if (_Water > 0.5)
                {
                    float2 offset = input.world.xz - _WorldSpaceCameraPos.xz;
                    float2 travel = _WaterFlow.xy * _Time.y;
                    float2 flowOffset = offset - travel;
                    float wave = sin(flowOffset.y * 19 + sin(flowOffset.x * 5) + _Time.y * 3);
                    float ripple = sin(flowOffset.y * 37 - flowOffset.x * 4 - _Time.y * 2);
                    float glint = pow(saturate(wave * 0.5 + 0.5), 8) * saturate(ripple);
                    float depth = saturate(length(offset) / 35);
                    color.rgb = lerp(_Color.rgb, _WaterHorizon.rgb, depth) + glint * 0.1;
                    if (_WaveFoam > 0.0)
                    {
                        float2 wavePosition = input.world.xz - travel;
                        float phase = wavePosition.x * 9 + wavePosition.y * 2;
                        phase += sin(wavePosition.y * 1.9 + _Time.y) * 2.1 - _Time.y * 2.8;
                        float crest = smoothstep(0.84, 0.99, sin(phase));
                        float breaks = smoothstep(-0.15, 0.65, sin(wavePosition.y * 3.1 + phase * 0.27));
                        color.rgb = lerp(color.rgb, fixed3(0.81, 0.89, 1), crest * breaks * _WaveFoam);
                    }
                }
                return color;
            }
            ENDCG
        }
    }
}
