Shader "LAST SIGNAL/Sky Gradient"
{
    Properties
    {
        _TopColor ("Zenith Colour", Color) = (0.035, 0.115, 0.26, 1)
        _MidColor ("Mid Sky Colour", Color) = (0.24, 0.43, 0.62, 1)
        _HorizonColor ("Horizon Colour", Color) = (0.78, 0.80, 0.74, 1)
        _HazeColor ("Horizon Haze", Color) = (0.86, 0.79, 0.66, 1)
        _GroundColor ("Below Horizon", Color) = (0.14, 0.17, 0.16, 1)
        _SunColor ("Sun Colour", Color) = (1.0, 0.88, 0.68, 1)
        _SunDirection ("Sun Direction", Vector) = (0.28, 0.55, -0.78, 0)
        _SunSize ("Sun Disc Size", Range(0.0005, 0.2)) = 0.013
        _SunGlow ("Sun Glow", Range(0, 6)) = 2.2
        _HorizonExponent ("Horizon Falloff", Range(0.4, 8)) = 1.9
        _Exposure ("Exposure", Range(0.1, 4)) = 0.95
        _CloudColor ("Cloud Colour", Color) = (0.94, 0.93, 0.88, 1)
        _CloudShadowColor ("Cloud Shadow Colour", Color) = (0.55, 0.60, 0.63, 1)
        _CloudCoverage ("Cloud Coverage", Range(0, 1)) = 0.52
        _CloudScale ("Cloud Scale", Range(0.2, 8)) = 1.6
        _CloudOpacity ("Cloud Opacity", Range(0, 1)) = 0.68
        _CloudSpeed ("Cloud Speed", Range(0, 0.2)) = 0.008
    }

    SubShader
    {
        Tags
        {
            "Queue" = "Background"
            "RenderType" = "Background"
            "PreviewType" = "Skybox"
            "RenderPipeline" = "UniversalPipeline"
        }
        Cull Off
        ZWrite Off
        ZTest LEqual

        Pass
        {
            Name "SkyGradient"
            Tags { "LightMode" = "SRPDefaultUnlit" }

            HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #pragma target 3.0

            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"

            struct Attributes
            {
                float4 positionOS : POSITION;
                UNITY_VERTEX_INPUT_INSTANCE_ID
            };

            struct Varyings
            {
                float4 positionCS : SV_POSITION;
                float3 direction : TEXCOORD0;
                UNITY_VERTEX_OUTPUT_STEREO
            };

            CBUFFER_START(UnityPerMaterial)
                float4 _TopColor;
                float4 _MidColor;
                float4 _HorizonColor;
                float4 _HazeColor;
                float4 _GroundColor;
                float4 _SunColor;
                float4 _SunDirection;
                float _SunSize;
                float _SunGlow;
                float _HorizonExponent;
                float _Exposure;
                float4 _CloudColor;
                float4 _CloudShadowColor;
                float _CloudCoverage;
                float _CloudScale;
                float _CloudOpacity;
                float _CloudSpeed;
            CBUFFER_END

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

            float Fbm(float2 p)
            {
                float total = 0.0;
                float amplitude = 0.55;
                float norm = 0.0;
                [unroll]
                for (int i = 0; i < 6; i++)
                {
                    total += ValueNoise(p) * amplitude;
                    norm += amplitude;
                    p = p * 2.03 + float2(17.1, 9.2);
                    amplitude *= 0.5;
                }
                return total / max(norm, 0.0001);
            }

            Varyings vert (Attributes input)
            {
                Varyings output;
                UNITY_SETUP_INSTANCE_ID(input);
                UNITY_INITIALIZE_VERTEX_OUTPUT_STEREO(output);
                output.positionCS = TransformObjectToHClip(input.positionOS.xyz);
                output.direction = input.positionOS.xyz;
                return output;
            }

            half4 frag (Varyings input) : SV_Target
            {
                float3 dir = normalize(input.direction);
                float up = saturate(dir.y);
                float3 sunDir = normalize(_SunDirection.xyz);

                // Three-stop atmospheric ramp: warm horizon, saturated mid sky,
                // deep zenith. The horizon term is deliberately broad so the sea
                // haze and the sky meet without a hard seam.
                float zenith = pow(up, 1.0 / max(_HorizonExponent, 0.001));
                float3 color = lerp(_HorizonColor.rgb, _MidColor.rgb,
                                    saturate(zenith * 1.55));
                color = lerp(color, _TopColor.rgb, saturate((zenith - 0.34) / 0.66));

                // Warm scattering around the sun direction, strongest near the
                // horizon where the atmospheric path is longest.
                float sun = saturate(dot(dir, sunDir));
                float horizonBand = pow(1.0 - up, 7.5);
                float sunHaze = pow(sun, 5.0) * horizonBand;
                color = lerp(color, _HazeColor.rgb, sunHaze * 0.55);

                // Below the horizon fades to a muted sea haze.
                color = lerp(color, _GroundColor.rgb, saturate(-dir.y * 2.4));

                // Sun disc and layered glow.
                float disc = smoothstep(1.0 - _SunSize, 1.0 - _SunSize * 0.35, sun);
                float glow = pow(sun, 8.0) * _SunGlow + pow(sun, 64.0) * _SunGlow * 0.8;
                color += _SunColor.rgb * (disc * 7.0 + glow);

                // Two cloud decks. Cumulus is projected on a virtual plane;
                // cirrus uses a second, much slower scale.
                float2 cloudUV = dir.xz / max(dir.y + 0.16, 0.05) * _CloudScale;
                cloudUV += float2(_Time.y * _CloudSpeed, _Time.y * _CloudSpeed * 0.62);
                float cloudNoise = Fbm(cloudUV);
                float detail = Fbm(cloudUV * 2.7 + float2(11.4, 3.8));
                float cloudMask = smoothstep(_CloudCoverage, _CloudCoverage + 0.17,
                                             cloudNoise * 0.82 + detail * 0.18);
                cloudMask *= smoothstep(0.015, 0.22, dir.y);

                float shadowMask = smoothstep(_CloudCoverage - 0.06,
                                              _CloudCoverage + 0.22, cloudNoise);
                float3 cloudColour = lerp(_CloudShadowColor.rgb, _CloudColor.rgb,
                                          saturate(1.0 - shadowMask * 0.55 +
                                                   sun * 0.35));
                cloudColour += _SunColor.rgb * pow(sun, 18.0) * 0.22;
                color = lerp(color, cloudColour, cloudMask * _CloudOpacity);

                // Thin high cirrus streaks.
                float2 cirrusUV = float2(dir.x, dir.z) / max(dir.y + 0.25, 0.08) * 3.4;
                cirrusUV += float2(_Time.y * 0.0035, _Time.y * 0.002);
                float cirrus = Fbm(cirrusUV * float2(0.55, 1.9));
                float cirrusMask = smoothstep(0.56, 0.76, cirrus) *
                                   smoothstep(0.10, 0.55, dir.y);
                color = lerp(color, _CloudColor.rgb, cirrusMask * 0.18);

                // Dither the final sky to break up 8-bit gradient banding.
                float dither = Hash21(input.positionCS.xy) - 0.5;
                color += dither / 255.0;

                return half4(color * _Exposure, 1.0);
            }
            ENDHLSL
        }
    }

    Fallback Off
}
