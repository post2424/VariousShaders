Shader "Custom/VolumetricFogShader"
{
    Properties
    {
        _Color("Color", Color) = (1, 1, 1, 1)
        _MaxDistance("Max distance", Float) = 100
        _StepSize("Step size", Range(0.1, 20)) = 1
        _DensityMultiplier("Density multiplier", Range(0, 10)) = 0.03

        [HDR] _LightContribution("Light contribution", Color) = (1, 1, 1, 1)
        _LightScattering("Light scattering", Range(-0.9, 0.9)) = 0.2
    }

    SubShader
    {
        Tags { "RenderType" = "Opaque" "RenderPipeline" = "UniversalPipeline" }

        Pass
        {
            ZTest Always
            ZWrite Off
            Cull Off

            HLSLPROGRAM

            #pragma vertex Vert
            #pragma fragment frag

            #pragma multi_compile _ _MAIN_LIGHT_SHADOWS _MAIN_LIGHT_SHADOWS_CASCADE _MAIN_LIGHT_SHADOWS_SCREEN

            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Lighting.hlsl"
            #include "Packages/com.unity.render-pipelines.core/Runtime/Utilities/Blit.hlsl"
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/DeclareDepthTexture.hlsl"

            CBUFFER_START(UnityPerMaterial)
                float4 _Color;
                float _MaxDistance;
                float _DensityMultiplier;
                float _StepSize;
                float4 _LightContribution;
                float _LightScattering;
            CBUFFER_END

            float henyey_greenstein(float angle, float g)
            {
                float g2 = g * g;
                float denominator = pow(
                    max(1.0 + g2 - 2.0 * g * angle, 0.0001),
                    1.5
                );

                return (1.0 - g2) / (4.0 * PI * denominator);
            }

            half4 frag(Varyings IN) : SV_Target
            {
                float4 col = SAMPLE_TEXTURE2D_X(
                    _BlitTexture,
                    sampler_LinearClamp,
                    IN.texcoord
                );

                float depth = SampleSceneDepth(IN.texcoord);

                float3 worldPos = ComputeWorldSpacePosition(
                    IN.texcoord,
                    depth,
                    UNITY_MATRIX_I_VP
                );

                float3 entryPoint = _WorldSpaceCameraPos;
                float3 viewDir = normalize(worldPos - entryPoint);

                float viewLength = distance(worldPos, entryPoint);
                float distLimit = min(viewLength, _MaxDistance);

                float distTravelled = 0.0;
                float transmittance = 1.0;

                float3 scattering = 0.0;

                while (distTravelled < distLimit && transmittance > 0.01)
                {
                    float stepSize = min(_StepSize, distLimit - distTravelled);

                    float3 rayPos = entryPoint + viewDir * (distTravelled + stepSize * 0.5);

                    float density = _DensityMultiplier;

                    if (density > 0.0)
                    {
                        Light mainLight = GetMainLight(
                            TransformWorldToShadowCoord(rayPos)
                        );

                        float angle = dot(-viewDir, mainLight.direction);

                        float phase = henyey_greenstein(
                            angle,
                            _LightScattering
                        );

                        float attenuation = exp(-density * stepSize);

                        scattering +=
                            transmittance *
                            density *
                            stepSize *
                            mainLight.color.rgb *
                            _LightContribution.rgb *
                            phase *
                            mainLight.shadowAttenuation;

                        transmittance *= attenuation;
                    }

                    distTravelled += stepSize;
                }

                float3 fogColor = _Color.rgb + scattering;

                return half4(
                    lerp(col.rgb, fogColor, 1.0 - saturate(transmittance)),
                    col.a
                );
            }

            ENDHLSL
        }
    }
}
