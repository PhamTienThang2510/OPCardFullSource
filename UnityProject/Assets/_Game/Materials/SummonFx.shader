Shader "Game/Summon Fx"
{
    // Stand-in for the summon cutscene's original particle/sky shaders, whose exported code is empty.
    Properties
    {
        _MainTex ("Texture", 2D) = "white" {}
        _MainMask ("Mask (red)", 2D) = "white" {}
        _Color ("Tint", Color) = (1,1,1,1)
        _Lift ("Lift toward white", Range(0,1)) = 0
        [Enum(UnityEngine.Rendering.BlendMode)] _SrcBlend ("Source blend", Float) = 5
        [Enum(UnityEngine.Rendering.BlendMode)] _DstBlend ("Destination blend", Float) = 10
    }

    SubShader
    {
        Tags { "Queue" = "Transparent" "RenderType" = "Transparent" }
        Pass
        {
            Cull Off
            ZWrite Off
            Blend [_SrcBlend] [_DstBlend]

            CGPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #include "UnityCG.cginc"

            sampler2D _MainTex, _MainMask;
            float4 _MainTex_ST, _MainMask_ST;
            float4 _Color;
            float _Lift;

            struct Input
            {
                float4 vertex : POSITION;
                float2 uv : TEXCOORD0;
                fixed4 color : COLOR;
            };

            struct Varyings
            {
                float4 position : SV_POSITION;
                float2 uv : TEXCOORD0;
                float2 mask : TEXCOORD1;
                fixed4 color : COLOR;
            };

            Varyings vert(Input input)
            {
                Varyings output;
                output.position = UnityObjectToClipPos(input.vertex);
                output.uv = TRANSFORM_TEX(input.uv, _MainTex);
                output.mask = TRANSFORM_TEX(input.uv, _MainMask);
                output.color = input.color;
                return output;
            }

            fixed4 frag(Varyings input) : SV_Target
            {
                float4 color = tex2D(_MainTex, input.uv);
                color.rgb = lerp(color.rgb, 1, _Lift);
                color *= _Color * input.color;
                color.a *= tex2D(_MainMask, input.mask).r;
                return saturate(color);
            }
            ENDCG
        }
    }
}
