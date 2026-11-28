// Stand-in for the original "MS/effect_alpha_cut" (exported as an empty stub): the ship's wake / bow foam and the
// chest's foam in the voyage scene. White (× _Color) with alpha = scrolling mask × scrolling noise × _Alpha, using the
// original material properties unchanged (OP_Guaji_mat001..004).
Shader "Game/Voyage Wake"
{
    Properties
    {
        _MainTex ("MainTex", 2D) = "white" {}
        _Main_Tiling_Offset ("Main_Tiling_Offset", Vector) = (1,1,0,0)
        _MainSpeed ("MainSpeed", Vector) = (0,0,0,0)
        [HDR] _Color ("Color", Color) = (1,1,1,1)
        _NoiseTex ("NoiseTex", 2D) = "white" {}
        _NoiseSpeed ("NoiseSpeed", Vector) = (0,0,0,0)
        _Noise_Tiling_Offset ("Noise_Tiling_Offset", Vector) = (1,1,0,0)
        _MaskTex ("MaskTex", 2D) = "white" {}
        _MaskSpeed ("MaskSpeed", Vector) = (0,0,0,0)
        _Mask_Tiling_Offset ("Mask_Tiling_Offset", Vector) = (1,1,0,0)
        _smoothStop ("smoothStop", Range(0, 0.5)) = 0
        _Alpha ("Alpha", Range(0, 1)) = 1
    }
    SubShader
    {
        Tags { "Queue"="Transparent" "RenderType"="Transparent" "IgnoreProjector"="True" }
        Blend SrcAlpha OneMinusSrcAlpha
        Cull Off
        ZWrite Off

        Pass
        {
            CGPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #include "UnityCG.cginc"

            sampler2D _MainTex, _NoiseTex, _MaskTex;
            float4 _Main_Tiling_Offset, _MainSpeed, _Noise_Tiling_Offset, _NoiseSpeed, _Mask_Tiling_Offset, _MaskSpeed;
            half4 _Color;
            float _smoothStop, _Alpha;

            struct Input { float4 vertex : POSITION; float2 uv : TEXCOORD0; half4 color : COLOR; };
            struct Varyings { float4 vertex : SV_POSITION; float2 uv : TEXCOORD0; half4 color : COLOR; };

            Varyings vert(Input input)
            {
                Varyings output;
                output.vertex = UnityObjectToClipPos(input.vertex);
                output.uv = input.uv;
                output.color = input.color;
                return output;
            }

            float2 Scroll(float2 uv, float4 tilingOffset, float4 speed)
            {
                return uv * tilingOffset.xy + tilingOffset.zw + speed.xy * _Time.y;
            }

            half4 frag(Varyings input) : SV_Target
            {
                half4 main = tex2D(_MainTex, Scroll(input.uv, _Main_Tiling_Offset, _MainSpeed));
                half mask = tex2D(_MaskTex, Scroll(input.uv, _Mask_Tiling_Offset, _MaskSpeed)).r;
                half noise = tex2D(_NoiseTex, Scroll(input.uv, _Noise_Tiling_Offset, _NoiseSpeed)).r;
                half alpha = mask * noise;
                if (_smoothStop > 0) alpha = smoothstep(_smoothStop, _smoothStop * 2 + 0.001, alpha) * alpha;
                alpha = saturate(alpha * _Alpha * _Color.a * main.a);
                return half4(main.rgb * _Color.rgb, alpha);
            }
            ENDCG
        }
    }
}
