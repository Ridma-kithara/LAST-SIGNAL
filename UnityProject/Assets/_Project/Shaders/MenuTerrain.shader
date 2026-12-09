Shader "LAST SIGNAL/MenuTerrain"
{
    // Unlit vertex-coloured terrain shader used only by the main-menu
    // diorama. It keeps the authored height ramp readable under any lighting
    // and adds a cheap directional shade so ridges and valleys still read in
    // three dimensions.
    Properties
    {
        _Color ("Tint", Color) = (1,1,1,1)
    }
    SubShader
    {
        Tags { "RenderType" = "Opaque" "RenderPipeline" = "UniversalPipeline" }
        Pass
        {
            Name "MenuTerrain"
            HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"

            struct Attributes
            {
                float4 positionOS : POSITION;
                float3 normalOS   : NORMAL;
                float4 color      : COLOR;
            };

            struct Varyings
            {
                float4 positionHCS : SV_POSITION;
                float4 color       : COLOR;
                float3 normalWS    : TEXCOORD0;
            };

            float4 _Color;

            Varyings vert(Attributes input)
            {
                Varyings output;
                output.positionHCS = TransformObjectToHClip(input.positionOS.xyz);
                output.normalWS = TransformObjectToWorldNormal(input.normalOS);
                output.color = input.color * _Color;
                return output;
            }

            float4 frag(Varyings input) : SV_Target
            {
                float3 n = normalize(input.normalWS);
                float ridge = saturate(dot(n, normalize(float3(-0.45, 0.75, -0.35))));
                float shade = lerp(0.72, 1.12, ridge);
                return float4(input.color.rgb * shade, 1.0);
            }
            ENDHLSL
        }
    }
    Fallback Off
}
