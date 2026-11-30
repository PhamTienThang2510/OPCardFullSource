// UI shader for the hero showcase render texture (premultiplied alpha) with the RGB split
// the original plays on every cut of a hero's intro. _Split = 0 shows the texture unchanged.
Shader "Game/UI/Hero Stage"
{
    Properties
    {
        [PerRendererData] _MainTex ("Texture", 2D) = "black" {}
        _Split ("RGB split (uv)", Float) = 0
    }

    SubShader
    {
        Tags { "Queue" = "Transparent" "IgnoreProjector" = "True" "RenderType" = "Transparent" "PreviewType" = "Plane" }
        Cull Off
        ZWrite Off
        ZTest [unity_GUIZTestMode]
        Blend One OneMinusSrcAlpha

        Pass
        {
            CGPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #include "UnityCG.cginc"

            sampler2D _MainTex;
            float _Split;

            struct Input { float4 vertex : POSITION; float2 uv : TEXCOORD0; fixed4 color : COLOR; };
            struct Varyings { float4 position : SV_POSITION; float2 uv : TEXCOORD0; fixed4 color : COLOR; };

            Varyings vert(Input v)
            {
                Varyings o;
                o.position = UnityObjectToClipPos(v.vertex);
                o.uv = v.uv;
                o.color = v.color;
                return o;
            }

            fixed4 frag(Varyings i) : SV_Target
            {
                float2 offset = float2(_Split, _Split * 0.25);
                fixed4 red = tex2D(_MainTex, i.uv + offset);
                fixed4 mid = tex2D(_MainTex, i.uv);
                fixed4 blue = tex2D(_MainTex, i.uv - offset);
                fixed4 c = fixed4(red.r, mid.g, blue.b, max(mid.a, max(red.a, blue.a)));
                c.rgb *= i.color.rgb * i.color.a;
                c.a *= i.color.a;
                return c;
            }
            ENDCG
        }
    }
}
