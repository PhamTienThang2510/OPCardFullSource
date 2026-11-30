// Evening sun rays over the main hub: an additive lens flare drawn on top of the 3D scene
// (the UI canvas still draws above it). Positions are in screen space, so any aspect works.
Shader "Game/Hub Sun Rays"
{
    Properties
    {
        _Center ("Flare centre (screen uv)", Vector) = (0.372, 0.555, 0, 0)
        _Warm ("Core color", Color) = (1, 0.86, 0.88, 1)
        _Pink ("Ray color", Color) = (1, 0.42, 0.55, 1)
        _Strength ("Strength", Range(0,2)) = 1
    }

    SubShader
    {
        Tags { "Queue" = "Overlay" "RenderType" = "Transparent" "IgnoreProjector" = "True" }

        Pass
        {
            Blend One OneMinusSrcColor
            ZWrite Off
            ZTest Always
            Cull Off

            CGPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #include "UnityCG.cginc"

            float4 _Center, _Warm, _Pink;
            float _Strength;

            struct Varyings
            {
                float4 position : SV_POSITION;
                float4 screen : TEXCOORD0;
            };

            Varyings vert(appdata_base input)
            {
                Varyings o;
                o.position = UnityObjectToClipPos(input.vertex);
                o.screen = ComputeScreenPos(o.position);
                return o;
            }

            // A soft dot of the given radius, in units of screen height.
            float spot(float2 p, float radius)
            {
                return saturate(1 - length(p) / radius);
            }

            // A long thin beam through the origin along the given angle.
            float beam(float2 p, float angle, float width, float reach)
            {
                float2 axis = float2(cos(angle), sin(angle));
                float along = dot(p, axis);
                float across = dot(p, float2(-axis.y, axis.x));
                return exp(-across * across / (width * width)) * exp(-along * along / (reach * reach));
            }

            fixed4 frag(Varyings i) : SV_Target
            {
                float aspect = _ScreenParams.x / _ScreenParams.y;
                float2 uv = i.screen.xy / i.screen.w;
                float2 p = (uv - _Center.xy) * float2(aspect, 1);
                float distance = length(p);
                float angle = atan2(p.y, p.x);
                float time = _Time.y;
                float pulse = 0.92 + 0.08 * sin(time * 1.3);

                // Fan of sun rays, slowly drifting.
                float fan = pow(saturate(0.5 + 0.5 * sin(angle * 11 + time * 0.22)), 5)
                          + 0.7 * pow(saturate(0.5 + 0.5 * sin(angle * 17 - time * 0.31 + 1.7)), 9);
                fan *= exp(-distance * 3.2) * smoothstep(0.015, 0.12, distance);

                // The two main diagonal streaks.
                float streak = beam(p, 0.47, 0.022, 0.42) * 0.75
                             + beam(p, 0.47, 0.085, 0.50) * 0.32
                             + beam(p, -0.62, 0.012, 0.22) * 0.35;

                float core = pow(spot(p, 0.034), 2) * 0.55;
                float halo = pow(spot(p, 0.36), 2) * 0.34;

                float3 color = _Warm.rgb * core + _Pink.rgb * (halo + streak * 0.62 + fan * 0.30);

                // Lens ghosts along the main streak.
                float2 axis = float2(cos(0.47), sin(0.47));
                color += float3(0.30, 0.55, 1.0) * smoothstep(0, 0.4, spot(p + axis * -0.52, 0.030)) * 0.16;
                color += _Pink.rgb * smoothstep(0, 0.4, spot(p + axis * -0.34, 0.014)) * 0.22;
                color += _Warm.rgb * smoothstep(0, 0.4, spot(p + axis * 0.27, 0.020)) * 0.14;

                return fixed4(saturate(color * pulse * _Strength), 1);
            }
            ENDCG
        }
    }
}
