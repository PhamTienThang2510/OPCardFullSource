Shader "Game/Map Flow"
{
    // Stand-in for the Adventure map's original water / whirlpool / glow shaders (exported without code):
    // a scrolling texture, cut by a scrolling mask and a still fade texture.
    Properties
    {
        _MainTex ("Texture", 2D) = "white" {}
        _MaskTex ("Mask (red, scrolls)", 2D) = "white" {}
        _FadeTex ("Fade (red, still)", 2D) = "white" {}
        _Color ("Tint", Color) = (1,1,1,1)
        _MainSpeed ("Texture speed", Vector) = (0,0,0,0)
        _MaskSpeed ("Mask speed", Vector) = (0,0,0,0)
        _Alpha ("Fade (animated)", Float) = 1
        [Enum(UnityEngine.Rendering.BlendMode)] _DstBlend ("Destination blend", Float) = 10
    }

    SubShader
    {
        Tags { "Queue" = "Transparent" "RenderType" = "Transparent" }
        Pass
        {
            Cull Off
            ZWrite Off
            Blend SrcAlpha [_DstBlend]

            CGPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #include "UnityCG.cginc"

            sampler2D _MainTex, _MaskTex, _FadeTex;
            float4 _MainTex_ST, _MaskTex_ST;
            float4 _Color, _MainSpeed, _MaskSpeed;
            float _MapClock; // global: seconds since the map opened
            float _Alpha;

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
                float2 main : TEXCOORD1;
                float2 mask : TEXCOORD2;
                fixed4 color : COLOR;
            };

            Varyings vert(Input input)
            {
                Varyings output;
                output.position = UnityObjectToClipPos(input.vertex);
                output.uv = input.uv;
                output.main = TRANSFORM_TEX(input.uv, _MainTex) + frac(_MainSpeed.xy * _MapClock);
                output.mask = TRANSFORM_TEX(input.uv, _MaskTex) + frac(_MaskSpeed.xy * _MapClock);
                output.color = input.color;
                return output;
            }

            fixed4 frag(Varyings input) : SV_Target
            {
                float4 color = tex2D(_MainTex, input.main) * _Color * input.color;
                color.a *= tex2D(_MaskTex, input.mask).r * tex2D(_FadeTex, input.uv).r * _Alpha;
                return saturate(color);
            }
            ENDCG
        }
    }
}
