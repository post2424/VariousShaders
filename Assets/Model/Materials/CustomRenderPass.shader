Shader "Custom/InvertScreen"
{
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
                half4 outline_color = half4(0.5, 0, 0, 1);
                float outline_threshhold = 0.995;
                half4 color = SAMPLE_TEXTURE2D_X(
                    _BlitTexture,
                    sampler_LinearClamp,
                    IN.texcoord
                );

                float2 texcoord_left = IN.texcoord - float2(1.0 / _ScaledScreenParams.x, 0.0);
                half4 color_left = SAMPLE_TEXTURE2D_X(
                    _BlitTexture,
                    sampler_LinearClamp,
                    texcoord_left
                );
                color = normalize(color);
                color_left = normalize(color_left);
                if (dot(color, color_left) > outline_threshhold) return color;
                return outline_color;
            }
            ENDHLSL
        }
    }
}