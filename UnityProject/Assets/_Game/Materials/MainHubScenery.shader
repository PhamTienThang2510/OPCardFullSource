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
        _CliffCurve ("Cliff curve", Float) = 0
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
            float _WaveFoam;
            float _Spin;
            float _CliffCurve;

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
                // The rocky shelf wraps around the bay on a shallow arc.
                float along = clamp(input.vertex.z / 11.0, -1.3, 1.3);
                float bend = along * along;
                output.world.x -= _CliffCurve * bend * 4.3;
                output.world.y += _CliffCurve * (0.08 + bend * 0.44 - along * 0.30);
                output.position = UnityWorldToClipPos(output.world);
                output.uv = TRANSFORM_TEX(input.texcoord, _MainTex);
                return output;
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
                if (_Water > 0.5)
                {
                    float2 offset = input.world.xz - _WorldSpaceCameraPos.xz;
                    float wave = sin(offset.y * 19 + sin(offset.x * 5) + _Time.y * 3);
                    float ripple = sin(offset.y * 37 - offset.x * 4 - _Time.y * 2);
                    float glint = pow(saturate(wave * 0.5 + 0.5), 8) * saturate(ripple);
                    float depth = saturate(length(offset) / 35);
                    color.rgb = lerp(_Color.rgb, _WaterHorizon.rgb, depth) + glint * 0.1;
                    if (_WaveFoam > 0.0)
                    {
                        float2 wavePosition = input.world.xz;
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
