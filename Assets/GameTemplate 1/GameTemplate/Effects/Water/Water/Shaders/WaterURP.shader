Shader "Custom/WaterURP"
{
    Properties
    {
        _WaterColor ("Water Color", Color) = (0.12, 0.42, 0.48, 0.85)
        _BumpMap ("Normal Map", 2D) = "bump" {}
        _WaveScale ("Wave Scale", Range(0.001, 0.15)) = 0.063
        WaveSpeed ("Wave Speed", Vector) = (19, 9, -16, -7)
        _WaveOffset ("Wave Offset", Vector) = (0, 0, 0, 0)
        _WaveScale4 ("Wave Scale 4", Vector) = (0.063, 0.063, 0.0252, 0.02835)
        _WaveStrength ("Wave Strength", Range(0, 1)) = 0.25
    }

    SubShader
    {
        Tags
        {
            "RenderPipeline" = "UniversalPipeline"
            "RenderType" = "Transparent"
            "Queue" = "Transparent"
        }

        Pass
        {
            Name "Water"
            Tags { "LightMode" = "UniversalForward" }

            Blend SrcAlpha OneMinusSrcAlpha
            ZWrite Off
            Cull Off

            HLSLPROGRAM

            #pragma vertex vert
            #pragma fragment frag

            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"

            TEXTURE2D(_BumpMap);
            SAMPLER(sampler_BumpMap);

            CBUFFER_START(UnityPerMaterial)
                float4 _WaterColor;
                float4 _WaveOffset;
                float4 _WaveScale4;
                float _WaveScale;
                float _WaveStrength;
            CBUFFER_END

            struct Attributes
            {
                float4 positionOS : POSITION;
            };

            struct Varyings
            {
                float4 positionHCS : SV_POSITION;
                float2 uv0 : TEXCOORD0;
                float2 uv1 : TEXCOORD1;
            };

            Varyings vert(Attributes input)
            {
                Varyings output;

                float3 worldPos = TransformObjectToWorld(input.positionOS.xyz);

                output.positionHCS = TransformWorldToHClip(worldPos);

                float4 temp = float4(
                    worldPos.x,
                    worldPos.z,
                    worldPos.x,
                    worldPos.z
                ) * _WaveScale4 + _WaveOffset;

                output.uv0 = temp.xy;
                output.uv1 = temp.wz;

                return output;
            }

            half4 frag(Varyings input) : SV_Target
            {
                half3 normal1 = UnpackNormal(
                    SAMPLE_TEXTURE2D(_BumpMap, sampler_BumpMap, input.uv0)
                );

                half3 normal2 = UnpackNormal(
                    SAMPLE_TEXTURE2D(_BumpMap, sampler_BumpMap, input.uv1)
                );

                half3 normal = (normal1 + normal2) * 0.5;

                half wave = saturate(length(normal.xy) * _WaveStrength);

                half4 color = _WaterColor;
                color.rgb += wave * 0.12h;

                return color;
            }

            ENDHLSL
        }
    }
}
