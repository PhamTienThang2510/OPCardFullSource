// Toon shading for hero models from AssetResources/Heros/. Their bundled material uses
// Custom/Mytoon2_URP_Low, which only exists as an exported stub (renders flat white), so
// HeroModelLoader swaps in this shader at runtime and keeps the model's own texture.
Shader "Game/Hero Toon"
{
    Properties
    {
        _MainTex ("Texture", 2D) = "white" {}
        _Color ("Tint", Color) = (1,1,1,1)
        _ShadowColor ("Shadow color", Color) = (0.72,0.68,0.8,1)
        _ShadowSize ("Shadow size", Range(0,1)) = 0.45
        _ShadowBlend ("Shadow softness", Range(0.001,0.5)) = 0.06
        _RimColor ("Rim color", Color) = (1,1,1,1)
        _RimSize ("Rim size", Range(0,1)) = 0.25
        _RimStrength ("Rim strength", Range(0,1)) = 0.25
        _OutlineColor ("Outline color", Color) = (0.08,0.06,0.08,1)
        _OutlineWidth ("Outline width", Range(0,0.02)) = 0.004
        _FlashColor ("Flash color", Color) = (1,1,1,1)
        _BattleGrade ("Battle color grade", Range(0,1)) = 0
        _FlashAmount ("Flash amount", Range(0,1)) = 0
    }

    SubShader
    {
        Tags { "RenderType" = "Opaque" "Queue" = "Geometry" }

        Pass
        {
            Name "TOON"
            Tags { "LightMode" = "ForwardBase" }
            Cull Back

            CGPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #include "UnityCG.cginc"

            sampler2D _MainTex;
            float4 _MainTex_ST;
            fixed4 _Color, _ShadowColor, _RimColor, _FlashColor, _LightColor0;
            float _ShadowSize, _ShadowBlend, _RimSize, _RimStrength, _FlashAmount, _BattleGrade;

            struct Varyings
            {
                float4 position : SV_POSITION;
                float2 uv : TEXCOORD0;
                float3 normal : TEXCOORD1;
                float3 view : TEXCOORD2;
            };

            Varyings vert(appdata_base input)
            {
                Varyings o;
                o.position = UnityObjectToClipPos(input.vertex);
                o.uv = TRANSFORM_TEX(input.texcoord, _MainTex);
                o.normal = UnityObjectToWorldNormal(input.normal);
                o.view = WorldSpaceViewDir(input.vertex);
                return o;
            }

            fixed4 frag(Varyings i) : SV_Target
            {
                fixed4 albedo = tex2D(_MainTex, i.uv) * _Color;
                float3 n = normalize(i.normal);
                // Directional main light, or a fixed key light when the scene has none.
                float3 ld = _WorldSpaceLightPos0.xyz;
                float3 l = (_WorldSpaceLightPos0.w < 0.5 && dot(ld, ld) > 1e-4) ? normalize(ld) : normalize(float3(0.4, 0.8, -0.45));
                float halfLambert = dot(n, l) * 0.5 + 0.5;
                float lit = smoothstep(_ShadowSize - _ShadowBlend, _ShadowSize + _ShadowBlend, halfLambert);
                fixed3 light = any(_LightColor0.rgb) ? saturate(_LightColor0.rgb) : fixed3(1, 1, 1);
                fixed3 color = albedo.rgb * lerp(_ShadowColor.rgb, light, lit);
                float rim = 1 - saturate(dot(normalize(i.view), n));
                color += _RimColor.rgb * smoothstep(1 - _RimSize, 1, rim) * _RimStrength * lit;
                // Keep the character texture readable while giving its shaded side a cool violet cast.
                float luminance = dot(color, float3(0.2126, 0.7152, 0.0722));
                float3 battleColor = lerp(luminance.xxx, color, 0.88);
                battleColor *= lerp(float3(0.86, 0.83, 0.98), float3(1.02, 0.98, 0.96), lit);
                color = lerp(color, battleColor, _BattleGrade);
                color = lerp(color, _FlashColor.rgb, _FlashAmount);
                return fixed4(color, 1);
            }
            ENDCG
        }

        Pass
        {
            Name "OUTLINE"
            Tags { "LightMode" = "Always" }
            Cull Front

            CGPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #include "UnityCG.cginc"

            fixed4 _OutlineColor;
            float _OutlineWidth;

            float4 vert(appdata_base input) : SV_POSITION
            {
                float4 clip = UnityObjectToClipPos(input.vertex);
                float3 viewNormal = mul((float3x3)UNITY_MATRIX_IT_MV, input.normal);
                float2 offset = normalize(TransformViewToProjection(viewNormal.xy));
                clip.xy += offset * _OutlineWidth * 0.25 * clip.w;
                return clip;
            }

            fixed4 frag() : SV_Target
            {
                return lerp(_OutlineColor, fixed4(0.22, 0.20, 0.26, 1), 0.75);
            }
            ENDCG
        }
    }
    Fallback "Unlit/Texture"
}
