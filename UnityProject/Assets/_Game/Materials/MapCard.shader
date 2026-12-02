Shader "Game/Map Card"
{
    // Stand-in for the Adventure map's original card shaders (exported without code). The opening clip
    // animates the properties below, so their names must stay exactly as the original ones.
    Properties
    {
        _MainTex ("Texture", 2D) = "white" {}
        _Color ("Tint", Color) = (1,1,1,1)
        [Enum(BaseColor,0,Cloud,1,Island,2,Alpha,3)] _Mode ("Faded by", Float) = 0
        _BaseColor ("Base colour (animated)", Color) = (1,1,1,1)
        _A ("Cloud fade (animated, 0-2)", Float) = 2
        _alplha ("Island fade (animated)", Float) = 1
        _Alpha ("Fade (animated)", Float) = 1
        _AniTime ("Island fold (animated, 1 closed)", Float) = 0
        _Spine ("Fold line, object x", Float) = 0
        _Half ("Half width, object units", Float) = 0
    }

    SubShader
    {
        Tags { "Queue" = "Transparent" "RenderType" = "Transparent" "DisableBatching" = "True" }
        Pass
        {
            Cull Off
            ZWrite Off
            Blend SrcAlpha OneMinusSrcAlpha

            CGPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #include "UnityCG.cginc"

            sampler2D _MainTex;
            float4 _MainTex_ST, _Color, _BaseColor;
            float _Mode, _A, _alplha, _Alpha, _AniTime, _Spine, _Half;

            struct Input
            {
                float4 vertex : POSITION;
                float2 uv : TEXCOORD0;
                float2 fold : TEXCOORD1; // x runs 0 - 0.5 - 1 across the two halves of an island card
            };

            struct Varyings
            {
                float4 position : SV_POSITION;
                float2 uv : TEXCOORD0;
            };

            Varyings vert(Input input)
            {
                Varyings output;
                float4 vertex = input.vertex;
                if (_Mode > 1.5 && _Mode < 2.5)
                {
                    // Pop-up book: both halves swing open around the middle line.
                    float side = (0.5 - input.fold.x) * 2.0;
                    float angle = saturate(_AniTime) * 1.48;
                    vertex.x = _Spine + side * _Half * cos(angle);
                    vertex.y += abs(side) * _Half * sin(angle);
                }
                output.position = UnityObjectToClipPos(vertex);
                output.uv = TRANSFORM_TEX(input.uv, _MainTex);
                return output;
            }

            fixed4 frag(Varyings input) : SV_Target
            {
                float4 color = tex2D(_MainTex, input.uv) * _Color;
                float fade = _Mode < 0.5 ? _BaseColor.a
                    : _Mode < 1.5 ? _A * 0.5
                    : _Mode < 2.5 ? _alplha : _Alpha;
                color.a *= fade;
                return saturate(color);
            }
            ENDCG
        }
    }
}
