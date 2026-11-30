// Cel lighting for the captain standing in the main hub. The key light is fixed in view space,
// so the shading stays the same whatever the harbour scene's own light does.
Shader "Game/Hub Hero"
{
    Properties
    {
        _MainTex ("Texture", 2D) = "white" {}
        _Color ("Tint", Color) = (1,1,1,1)
        _LightDir ("Key light (view space)", Vector) = (0.55, 0.6, 0.55, 0)
        _LitColor ("Lit tint", Color) = (1.04, 1.01, 0.97, 1)
        _ShadowColor ("Shadow tint", Color) = (0.72, 0.62, 0.74, 1)
        _ShadowSize ("Shadow size", Range(0,1)) = 0.56
        _ShadowBlend ("Shadow softness", Range(0.001,0.5)) = 0.035
        _RimColor ("Sky rim", Color) = (1, 0.72, 0.78, 1)
        _RimStrength ("Rim strength", Range(0,1)) = 0.45
        _FootShade ("Shade toward the feet", Range(0,1)) = 0.2
        _OutlineColor ("Outline color", Color) = (0.13, 0.07, 0.09, 1)
        _OutlineWidth ("Outline width", Range(0,0.02)) = 0.0045
    }

    SubShader
    {
        Tags { "RenderType" = "Opaque" "Queue" = "Geometry" }

        Pass
        {
            Cull Back

            CGPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #include "UnityCG.cginc"

            sampler2D _MainTex;
            float4 _MainTex_ST, _LightDir;
            float4 _Color, _LitColor, _ShadowColor, _RimColor;
            float _ShadowSize, _ShadowBlend, _RimStrength, _FootShade;

            struct Varyings
            {
                float4 position : SV_POSITION;
                float2 uv : TEXCOORD0;
                float3 normal : TEXCOORD1;
                float3 viewPosition : TEXCOORD2;
                float height : TEXCOORD3;
            };

            Varyings vert(appdata_base input)
            {
                Varyings o;
                o.position = UnityObjectToClipPos(input.vertex);
                o.uv = TRANSFORM_TEX(input.texcoord, _MainTex);
                o.normal = mul((float3x3)UNITY_MATRIX_V, UnityObjectToWorldNormal(input.normal));
                o.viewPosition = UnityObjectToViewPos(input.vertex);
                o.height = mul(unity_ObjectToWorld, input.vertex).y;
                return o;
            }

            fixed4 frag(Varyings i) : SV_Target
            {
                float4 albedo = tex2D(_MainTex, i.uv) * _Color;
                float3 n = normalize(i.normal);
                float halfLambert = dot(n, normalize(_LightDir.xyz)) * 0.5 + 0.5;
                float lit = smoothstep(_ShadowSize - _ShadowBlend, _ShadowSize + _ShadowBlend, halfLambert);
                float3 color = albedo.rgb * lerp(_ShadowColor.rgb, _LitColor.rgb, lit);

                // The legs fall away from the sky light, which gives the low camera its depth.
                color *= lerp(1 - _FootShade, 1, smoothstep(0.2, 1.4, i.height));

                // Evening sky bouncing on the edge opposite the key light.
                float rim = 1 - saturate(dot(n, normalize(-i.viewPosition)));
                rim = smoothstep(0.62, 0.82, rim) * saturate(-n.x * 1.6 + 0.2);
                color = lerp(color, saturate(color + _RimColor.rgb * 0.55), rim * _RimStrength);
                return fixed4(color, 1);
            }
            ENDCG
        }

        Pass
        {
            Cull Front

            CGPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #include "UnityCG.cginc"

            float4 _OutlineColor;
            float _OutlineWidth;

            float4 vert(appdata_base input) : SV_POSITION
            {
                float4 clip = UnityObjectToClipPos(input.vertex);
                float3 viewNormal = mul((float3x3)UNITY_MATRIX_IT_MV, input.normal);
                float2 offset = normalize(TransformViewToProjection(viewNormal.xy));
                // Same thickness horizontally and vertically on a wide screen.
                offset.x *= _ScreenParams.y / _ScreenParams.x;
                clip.xy += offset * _OutlineWidth * 0.5 * clip.w;
                return clip;
            }

            fixed4 frag() : SV_Target
            {
                return _OutlineColor;
            }
            ENDCG
        }
    }
    Fallback "Unlit/Texture"
}
