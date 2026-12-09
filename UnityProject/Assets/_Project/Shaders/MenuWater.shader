Shader "LAST SIGNAL/MenuWater"
{
    // Stylised storm water for the D24 main-menu diorama. Deliberately not a
    // physically based ocean: two scrolling wave-normal samples give movement,
    // a fresnel term lifts the grazing angle, and a tight highlight keeps a
    // little sparkle without the broad specular sheet a Lit material produces
    // on a 2.4 km plane. Unlit by scene lights so the menu look is stable.
    Properties
    {
        _BaseColor ("Deep Water", Color) = (0.016, 0.036, 0.048, 1)
        _ShallowColor ("Sheen", Color) = (0.10, 0.14, 0.16, 1)
        _HorizonColor ("Horizon Haze", Color) = (0.055, 0.070, 0.082, 1)
        _BumpMap ("Wave Normals", 2D) = "bump" {}
        _BumpScale ("Wave Strength", Range(0, 1)) = 0.42
        _WaveTiling ("Wave Tiling", Float) = 210
        _ScrollA ("Scroll A", Vector) = (0.012, 0.006, 0, 0)
        _ScrollB ("Scroll B", Vector) = (-0.009, 0.012, 0, 0)
    }
    SubShader
    {
        Tags
        {
            "RenderType" = "Opaque"
            "RenderPipeline" = "UniversalPipeline"
            "Queue" = "Geometry"
        }
        Pass
        {
            Name "MenuWater"
            HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"

            struct Attributes
            {
                float4 positionOS : POSITION;
                float3 normalOS   : NORMAL;
                float2 uv         : TEXCOORD0;
            };

            struct Varyings
            {
                float4 positionHCS : SV_POSITION;
                float2 uv          : TEXCOORD0;
                float3 positionWS  : TEXCOORD1;
                float3 normalWS    : TEXCOORD2;
            };

            TEXTURE2D(_BumpMap);
            SAMPLER(sampler_BumpMap);

            CBUFFER_START(UnityPerMaterial)
                float4 _BaseColor;
                float4 _ShallowColor;
                float4 _HorizonColor;
                float _BumpScale;
                float _WaveTiling;
                float4 _ScrollA;
                float4 _ScrollB;
            CBUFFER_END

            Varyings vert(Attributes input)
            {
                Varyings output;
                output.positionHCS = TransformObjectToHClip(input.positionOS.xyz);
                output.positionWS = TransformObjectToWorld(input.positionOS.xyz);
                output.normalWS = TransformObjectToWorldNormal(input.normalOS);
                output.uv = input.uv;
                return output;
            }

            float3 WaveNormal(float2 uv)
            {
                return UnpackNormalScale(
                    SAMPLE_TEXTURE2D(_BumpMap, sampler_BumpMap, uv), _BumpScale);
            }

            float4 frag(Varyings input) : SV_Target
            {
                float2 baseUV = input.uv * _WaveTiling;
                float3 a = WaveNormal(baseUV + _ScrollA.xy * _Time.y);
                float3 b = WaveNormal(baseUV * 1.73 + _ScrollB.xy * _Time.y);
                float3 tangentNormal = normalize(a + b - float3(0.0, 0.0, 1.0));

                float3 up = normalize(input.normalWS);
                float3 tangent = normalize(cross(up, float3(0.0, 0.0, 1.0)) +
                                           1e-5);
                float3 bitangent = cross(tangent, up);
                float3 normal = normalize(tangent * tangentNormal.x +
                                          bitangent * tangentNormal.y +
                                          up * tangentNormal.z);

                float3 viewDir = normalize(_WorldSpaceCameraPos -
                                           input.positionWS);
                float fresnel = pow(1.0 - saturate(dot(normal, viewDir)), 5.0);
                float3 colour = lerp(_BaseColor.rgb, _ShallowColor.rgb, fresnel * 0.55);

                // One tight highlight from the menu key light direction.
                float3 sunDir = normalize(float3(-0.42, 0.72, -0.34));
                float3 halfDir = normalize(sunDir + viewDir);
                float specular = pow(saturate(dot(normal, halfDir)), 340.0);
                colour += specular * 0.22;

                // Distant water settles into the same haze as the sky horizon.
                float distanceToCamera = distance(_WorldSpaceCameraPos,
                                                  input.positionWS);
                float haze = saturate((distanceToCamera - 160.0) / 780.0);
                colour = lerp(colour, _HorizonColor.rgb, haze * 0.85);

                return float4(colour, 1.0);
            }
            ENDHLSL
        }
    }
    Fallback Off
}
