Shader "Custom/EdgeDetectionShader"
{
    Properties
    {
        resolution("resolution", Range(1, 255)) = 255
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
                int resolution;
            CBUFFER_END

            half4 frag(Varyings IN) : SV_Target
            {
                half4 color = SAMPLE_TEXTURE2D_X(
                    _BlitTexture,
                    sampler_LinearClamp,
                    IN.texcoord
                );
                float t = round(color.r * resolution) / resolution;
                float red = lerp(0, 1, t);
                
                t = round(color.g * resolution) / resolution;
                float green = lerp(0, 1, t);
                
                t = round(color.b * resolution) / resolution;
                float blue = lerp(0, 1, t);
                
                return half4(red,green,blue,color.a);
            }
            ENDHLSL
        }
    }
}
