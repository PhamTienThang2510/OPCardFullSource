Shader "Game/Battle Authored Particle"
{
    Properties
    {
        _MainTex ("Main Texture", 2D) = "black" {}
        _MainMask ("Mask", 2D) = "white" {}
        _DissolutionTex ("Dissolution Texture", 2D) = "white" {}
        _TintColor ("Tint", Color) = (1,1,1,1)
        _SrcBlend ("Source Blend", Float) = 5
        _DstBlend ("Destination Blend", Float) = 10
        _Cull ("Cull", Float) = 0
        _ZWrite ("Depth Write", Float) = 0
        _ZTest ("Depth Test", Float) = 4
        _Alpha ("Alpha Power", Float) = 1
        _MainPow ("Texture Power", Float) = 1
        _MainRotate ("Texture Rotation", Float) = 0
        _ScrollX ("Horizontal Scroll", Float) = 0
        _ScrollY ("Vertical Scroll", Float) = 0
        _Mask ("Use Mask", Float) = 0
        _Disso ("Use Dissolve", Float) = 0
        _DissolutionEXP0 ("Dissolution", Float) = 1
    }
    SubShader
    {
        Tags { "Queue"="Transparent" "RenderType"="Transparent" }
        Blend [_SrcBlend] [_DstBlend]
        Cull [_Cull]
        ZWrite [_ZWrite]
        ZTest [_ZTest]

        Pass
        {
            CGPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #include "UnityCG.cginc"

            struct Input
            {
                float4 vertex : POSITION;
                half4 color : COLOR;
                float2 uv : TEXCOORD0;
            };
            struct Varyings
            {
                float4 vertex : SV_POSITION;
                half4 color : COLOR;
                float2 uv : TEXCOORD0;
            };
            sampler2D _MainTex, _MainMask, _DissolutionTex;
            float4 _MainTex_ST, _MainMask_ST, _DissolutionTex_ST;
            half4 _TintColor;
            float _Alpha, _MainPow, _MainRotate, _ScrollX, _ScrollY, _Mask, _Disso, _DissolutionEXP0;

            Varyings vert(Input input)
            {
                Varyings output;
                output.vertex = UnityObjectToClipPos(input.vertex);
                output.uv = input.uv;
                output.color = input.color * _TintColor;
                return output;
            }

            half4 frag(Varyings input) : SV_Target
            {
                float2 uv = TRANSFORM_TEX(input.uv, _MainTex) - 0.5;
                float sine, cosine;
                sincos(radians(_MainRotate), sine, cosine);
                uv = mul(float2x2(cosine, -sine, sine, cosine), uv) + 0.5;
                uv += _Time.y * float2(_ScrollX, _ScrollY);
                half4 sampled = tex2D(_MainTex, uv);
                sampled.rgb = pow(max(sampled.rgb, 0.0001), max(_MainPow, 0.01));
                half alpha = pow(saturate(sampled.a), max(_Alpha, 0.01));
                if (_Mask > 0.5)
                    alpha *= tex2D(_MainMask, TRANSFORM_TEX(input.uv, _MainMask)).r;
                if (_Disso > 0.5)
                {
                    half dissolve = tex2D(_DissolutionTex, TRANSFORM_TEX(input.uv, _DissolutionTex)).r;
                    alpha *= saturate((dissolve + _DissolutionEXP0 - 1) * 8 + 1);
                }
                clip(alpha * input.color.a - 0.002);
                return half4(sampled.rgb, alpha) * input.color;
            }
            ENDCG
        }
    }
}
