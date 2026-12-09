Shader "LAST SIGNAL/Water"
{
    Properties
    {
        _BaseMap ("Water Detail", 2D) = "white" {}
        _NormalMap ("Water Normals", 2D) = "bump" {}
        _DepthMap ("Island Depth (R, 0-8 m)", 2D) = "black" {}
        _DepthMapWorldSize ("Depth Map World Size", Float) = 260
        _DeepColor ("Deep Colour", Color) = (0.012, 0.070, 0.105, 1)
        _ShallowColor ("Shallow Colour", Color) = (0.075, 0.30, 0.315, 1)
        _HorizonColor ("Horizon Reflection", Color) = (0.55, 0.68, 0.72, 1)
        _FoamColor ("Foam Colour", Color) = (0.88, 0.92, 0.88, 1)
        _NormalStrength ("Normal Strength", Range(0, 2)) = 0.65
        _Smoothness ("Smoothness", Range(0, 1)) = 0.94
        _FresnelPower ("Fresnel Power", Range(1, 8)) = 3.8
        _WaveHeight ("Wave Height", Range(0, 0.6)) = 0.16
        _WaveScale ("Wave Scale", Range(0.02, 1)) = 0.16
        _WaveSpeed ("Wave Speed", Range(0, 2)) = 0.55
        _FoamAmount ("Foam Amount", Range(0, 1)) = 0.35
        _FoamDistance ("Shore Foam Width (m)", Range(0.05, 5)) = 1.15
        _DepthFade ("Depth Colour Fade (m)", Range(0.2, 8)) = 2.6
        _RefractionStrength ("Refraction", Range(0, 1)) = 0.35
        _SpecularIntensity ("Sun Specular", Range(0, 6)) = 1.7
        _Alpha ("Deep Alpha", Range(0.4, 1)) = 0.97
    }

    SubShader
    {
        Tags
        {
            "RenderType" = "Transparent"
            "Queue" = "Transparent-10"
            "RenderPipeline" = "UniversalPipeline"
            "IgnoreProjector" = "True"
        }

        Pass
        {
            Name "ForwardLit"
            Tags { "LightMode" = "UniversalForward" }
            Blend SrcAlpha OneMinusSrcAlpha
            ZWrite Off
            Cull Back

            HLSLPROGRAM
            #pragma target 3.5
            #pragma vertex vert
            #pragma fragment frag
            #pragma multi_compile _ _MAIN_LIGHT_SHADOWS _MAIN_LIGHT_SHADOWS_CASCADE _MAIN_LIGHT_SHADOWS_SCREEN
            #pragma multi_compile_fragment _ _SHADOWS_SOFT _SHADOWS_SOFT_LOW _SHADOWS_SOFT_MEDIUM _SHADOWS_SOFT_HIGH
            #pragma multi_compile_fog
            #pragma multi_compile_instancing

            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Lighting.hlsl"
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/DeclareDepthTexture.hlsl"
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/DeclareOpaqueTexture.hlsl"

            TEXTURE2D(_BaseMap);
            SAMPLER(sampler_BaseMap);
            TEXTURE2D(_NormalMap);
            SAMPLER(sampler_NormalMap);
            TEXTURE2D(_DepthMap);
            SAMPLER(sampler_DepthMap);

            CBUFFER_START(UnityPerMaterial)
                float4 _BaseMap_ST;
                float4 _NormalMap_ST;
                half4 _DeepColor;
                half4 _ShallowColor;
                half4 _HorizonColor;
                half4 _FoamColor;
                half _NormalStrength;
                half _Smoothness;
                half _FresnelPower;
                half _WaveHeight;
                half _WaveScale;
                half _WaveSpeed;
                half _FoamAmount;
                half _FoamDistance;
                half _DepthFade;
                half _RefractionStrength;
                half _SpecularIntensity;
                half _Alpha;
                float _DepthMapWorldSize;
            CBUFFER_END

            struct Attributes
            {
                float4 positionOS : POSITION;
                float2 uv : TEXCOORD0;
                UNITY_VERTEX_INPUT_INSTANCE_ID
            };

            struct Varyings
            {
                float4 positionCS : SV_POSITION;
                float2 uv : TEXCOORD0;
                float3 positionWS : TEXCOORD1;
                float3 normalWS : TEXCOORD2;
                float wave : TEXCOORD3;
                float fogFactor : TEXCOORD4;
                UNITY_VERTEX_INPUT_INSTANCE_ID
                UNITY_VERTEX_OUTPUT_STEREO
            };

            float WaveSum(float2 p, float t)
            {
                float w = 0.0;
                w += sin(p.x * 0.21 + t * 0.55) * 0.55;
                w += sin(p.y * 0.17 - t * 0.43 + 1.7) * 0.45;
                w += sin((p.x + p.y) * 0.09 + t * 0.31) * 0.70;
                w += sin((p.x - p.y) * 0.33 - t * 0.72) * 0.22;
                return w * 0.25;
            }

            Varyings vert(Attributes input)
            {
                Varyings output = (Varyings)0;
                UNITY_SETUP_INSTANCE_ID(input);
                UNITY_TRANSFER_INSTANCE_ID(input, output);
                UNITY_INITIALIZE_VERTEX_OUTPUT_STEREO(output);

                float3 positionWS = TransformObjectToWorld(input.positionOS.xyz);
                float t = _Time.y * _WaveSpeed;
                float height = WaveSum(positionWS.xz, t) * _WaveHeight;
                float dx = (WaveSum(positionWS.xz + float2(0.6, 0.0), t) -
                            WaveSum(positionWS.xz - float2(0.6, 0.0), t)) * _WaveHeight / 1.2;
                float dz = (WaveSum(positionWS.xz + float2(0.0, 0.6), t) -
                            WaveSum(positionWS.xz - float2(0.0, 0.6), t)) * _WaveHeight / 1.2;

                positionWS.y += height;
                output.positionWS = positionWS;
                output.positionCS = TransformWorldToHClip(positionWS);
                output.uv = TRANSFORM_TEX(input.uv, _BaseMap);
                // Vertex waves are far too coarse on a 26 m ocean grid; their
                // interpolated normals produced a hard glitter seam across the
                // sea. Keep the tiny displacement but let the normal map own
                // the shading.
                output.normalWS = float3(0.0, 1.0, 0.0);
                output.wave = height;
                output.fogFactor = ComputeFogFactor(output.positionCS.z);
                return output;
            }

            // Sine interference produced visible herringbone bands at
            // grazing angles. Hash-based value noise has no directional
            // frequency and reads as foam rather than woven fabric.
            float Hash21(float2 p)
            {
                p = frac(p * float2(123.34, 456.21));
                p += dot(p, p + 45.32);
                return frac(p.x * p.y);
            }

            float ValueNoise(float2 p)
            {
                float2 i = floor(p);
                float2 f = frac(p);
                f = f * f * (3.0 - 2.0 * f);
                float a = Hash21(i);
                float b = Hash21(i + float2(1.0, 0.0));
                float c = Hash21(i + float2(0.0, 1.0));
                float d = Hash21(i + float2(1.0, 1.0));
                return lerp(lerp(a, b, f.x), lerp(c, d, f.x), f.y);
            }

            float FoamNoise(float2 p, float t)
            {
                float2 drift = float2(t * 0.021, -t * 0.014);
                float n = ValueNoise(p + drift) * 0.62;
                n += ValueNoise(p * 2.63 + drift * 1.7 + 19.3) * 0.27;
                n += ValueNoise(p * 6.11 + drift * 2.3 - 7.7) * 0.11;
                return saturate(n);
            }

            half4 frag(Varyings input) : SV_Target
            {
                UNITY_SETUP_INSTANCE_ID(input);
                UNITY_SETUP_STEREO_EYE_INDEX_POST_VERTEX(input);

                float2 screenUV = GetNormalizedScreenSpaceUV(input.positionCS);
                // A baked height-field depth map drives the body colour, foam
                // and alpha. The screen depth texture is not always available
                // on a manually rendered evidence camera, where sampling it
                // returned the sky depth and turned every shallow metre into
                // deep navy. The opaque colour texture still supplies the
                // refracted sand/rock detail.
                float2 depthUV = (input.positionWS.xz + _DepthMapWorldSize * 0.5) /
                                 _DepthMapWorldSize;
                half bakedDepth = SAMPLE_TEXTURE2D(_DepthMap, sampler_DepthMap,
                                                   depthUV).r * 8.0;
                float waterDepth = bakedDepth + 0.03;

                float3 viewDir = normalize(_WorldSpaceCameraPos.xyz - input.positionWS);
                float2 uvA = input.positionWS.xz * 0.11 + _Time.y * float2(0.020, 0.010);
                float2 uvB = input.positionWS.xz * 0.047 - _Time.y * float2(0.013, 0.019);
                float2 uvC = input.positionWS.xz * 0.34 + _Time.y * float2(0.035, -0.022);
                half3 nA = UnpackNormalScale(SAMPLE_TEXTURE2D(_NormalMap, sampler_NormalMap, uvA), _NormalStrength);
                half3 nB = UnpackNormalScale(SAMPLE_TEXTURE2D(_NormalMap, sampler_NormalMap, uvB), _NormalStrength * 0.75);
                half3 nC = UnpackNormalScale(SAMPLE_TEXTURE2D(_NormalMap, sampler_NormalMap, uvC), _NormalStrength * 0.45);
                half3 tangentNormal = normalize(nA + nB + nC * 0.7);
                // Flatten the normal contribution with distance: at 300+ m the
                // tiling is below a pixel and reads as moire / oil slicks.
                float camDistance = distance(_WorldSpaceCameraPos.xz, input.positionWS.xz);
                half rippleFade = saturate(1.0 - camDistance / 320.0);
                float3 normalWS = normalize(input.normalWS +
                    float3(tangentNormal.x, 0.0, tangentNormal.y) * (0.95 * rippleFade));

                half facing = saturate(dot(normalWS, viewDir));
                half fresnel = pow(1.0 - facing, _FresnelPower);

                // Depth-graded body colour.
                half depthT = saturate(waterDepth / _DepthFade);
                half3 water = lerp(_ShallowColor.rgb, _DeepColor.rgb, depthT);

                // Refracted opaque scene: visible sand and rocks through the
                // shallows, fading out as the water body deepens.
                float2 refractionOffset = tangentNormal.xy * _RefractionStrength *
                                          saturate(waterDepth / 1.4) * 0.03;
                half3 refracted = SampleSceneColor(screenUV + refractionOffset);
                // Refraction disappears with depth. Leaving 35% of the opaque
                // scene mixed into 6 m of water turned the whole seabed brown.
                half refraction = saturate(waterDepth / 0.45) * (1.0 - depthT);
                water = lerp(water, refracted * half3(0.82, 0.94, 0.94), refraction * 0.55);

                // Sky / probe reflection tinted by the horizon band. The
                // analytic horizon term keeps the sea blue when the probe is
                // unavailable; do not add an ambient wash.
                float3 reflectVector = reflect(-viewDir, normalWS);
                half3 reflection = GlossyEnvironmentReflection(
                    reflectVector, input.positionWS, 1.0 - _Smoothness, 1.0);
                // Use the actual sky/probe radiance, only lightly tinted by
                // the horizon band. The previous heavily tinted reflection
                // made every viewing angle collapse to the same navy body
                // colour and erased the cloud break-up.
                half3 reflectedSky = lerp(_HorizonColor.rgb, reflection, 0.72);
                water = lerp(water, reflectedSky,
                             saturate(0.12 + fresnel * 0.62));

                Light mainLight = GetMainLight(TransformWorldToShadowCoord(input.positionWS));
                float3 halfDir = normalize(mainLight.direction + viewDir);
                half spec = pow(saturate(dot(normalWS, halfDir)), lerp(32.0, 720.0, _Smoothness));
                half broad = pow(saturate(dot(normalWS, halfDir)), 96.0);
                half3 specular = mainLight.color *
                                 (spec + broad * 0.03) * _SpecularIntensity *
                                 mainLight.shadowAttenuation;

                // Shore foam only. The 26 m ocean vertices interpolate the
                // wave height over huge triangles; driving crest foam from it
                // painted straight dotted lines to the horizon. The noise
                // perturbs the outer edge so the surf breaks into irregular
                // tongues instead of a painted white ribbon.
                half shore = 1.0 - saturate(waterDepth / _FoamDistance);
                shore = pow(shore, 1.45);
                half foamNoise = FoamNoise(input.positionWS.xz * 2.3, _Time.y);
                // Keep the noise inside the surf band. An unmasked noise term
                // painted pale patches across deep water like ice floes.
                half foam = saturate(shore * 1.30 - 0.12 +
                                     (foamNoise - 0.5) * 0.58 * shore) *
                            _FoamAmount;

                half3 colour = water + specular;
                colour = lerp(colour, _FoamColor.rgb, foam);
                colour = MixFog(colour, input.fogFactor);

                half alpha = lerp(0.70h, _Alpha, saturate(waterDepth / 2.5));
                alpha = saturate(max(alpha, foam * 0.58h));
                return half4(colour, alpha);
            }
            ENDHLSL
        }
    }
    FallBack "Universal Render Pipeline/Lit"
}
