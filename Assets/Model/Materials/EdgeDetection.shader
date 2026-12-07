Shader "Custom/EdgeDetectionShader"
{
    Properties
    {
        outline_color("Outline Color", Color) = (1,1,1,1)
        threshold("Threshold", Range(0.9, 1.0)) = 0.993
        thickness("Edge Thickness", Range(1, 10)) = 1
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

            CBUFFER_START(UnityPerMaterial)
                half4 outline_color;
                float threshold;
                int thickness;
            CBUFFER_END

            half4 frag(Varyings IN) : SV_Target
            {
                half4 color = SAMPLE_TEXTURE2D_X(
                    _BlitTexture,
                    sampler_LinearClamp,
                    IN.texcoord
                );

                float2 texcoord_left = IN.texcoord - float2(thickness / _ScaledScreenParams.x, 0.0);
                half4 color_left = SAMPLE_TEXTURE2D_X(
                    _BlitTexture,
                    sampler_LinearClamp,
                    texcoord_left
                );
                color = normalize(color);
                color_left = normalize(color_left);
                if (dot(color, color_left) > threshold) return color;
                return outline_color;
            }
            ENDHLSL
        }
    }
}