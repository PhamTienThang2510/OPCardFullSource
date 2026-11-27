Shader "Game/Imported Model Preview"
{
    Properties
    {
        _MainTexture ("Color Texture", 2D) = "white" {}
        _Cutoff ("Alpha Cutoff", Range(0, 1)) = 0.25
    }

    SubShader
    {
        Tags { "RenderType"="TransparentCutout" "Queue"="AlphaTest" }
        LOD 150

        CGPROGRAM
        #pragma surface surf Lambert alphatest:_Cutoff
        #pragma target 2.0

        sampler2D _MainTexture;

        struct Input
        {
            float2 uv_MainTexture;
        };

        void surf(Input input, inout SurfaceOutput output)
        {
            fixed4 color = tex2D(_MainTexture, input.uv_MainTexture);
            output.Albedo = color.rgb;
            output.Alpha = color.a;
        }
        ENDCG
    }
    Fallback "Diffuse"
}
