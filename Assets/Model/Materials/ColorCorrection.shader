Shader "Custom/ColorCorrectionShader"
{
    Properties
    {
        hue("Hue", Range(0,1)) = 0.5
        saturation("Saturation", Range(0,1)) = 0.5
        value("Value", Range(0,1)) = 0.5
    }
    SubShader
    {

        Tags
        {
            "RenderPipeline" = "UniversalPipeline"
        }

        Pass
        {
            ZTest Always
            ZWrite Off
            Cull Off

            HLSLPROGRAM
            #pragma vertex Vert
            #pragma fragment frag

            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            #include "Packages/com.unity.render-pipelines.core/Runtime/Utilities/Blit.hlsl"

            half4 frag(Varyings IN) : SV_Target
            {
                half4 color = SAMPLE_TEXTURE2D_X(
                    _BlitTexture,
                    sampler_LinearClamp,
                    IN.texcoord
                );
                return color;
            }
            ENDHLSL
        }
    }
}