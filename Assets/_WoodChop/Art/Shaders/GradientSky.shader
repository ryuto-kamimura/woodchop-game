// 上が濃い青、地平線が明るい水色の空（docs/art.md の「デザインの基準」）。
Shader "WoodChop/GradientSky"
{
    Properties
    {
        _HorizonColor ("Horizon Color", Color) = (0.82, 0.94, 1, 1)
        _TopColor ("Top Color", Color) = (0.35, 0.65, 0.96, 1)
        _Height ("Gradient Height", Range(0.05, 1)) = 0.45
    }

    SubShader
    {
        Tags { "Queue" = "Background" "RenderType" = "Background" "PreviewType" = "Skybox" "RenderPipeline" = "UniversalPipeline" }
        Cull Off
        ZWrite Off

        Pass
        {
            HLSLPROGRAM
            #pragma vertex Vert
            #pragma fragment Frag
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"

            CBUFFER_START(UnityPerMaterial)
                half4 _HorizonColor;
                half4 _TopColor;
                half _Height;
            CBUFFER_END

            struct Attributes { float4 positionOS : POSITION; };
            struct Varyings { float4 positionCS : SV_POSITION; float3 dir : TEXCOORD0; };

            Varyings Vert(Attributes input)
            {
                Varyings o;
                o.positionCS = TransformObjectToHClip(input.positionOS.xyz);
                o.dir = input.positionOS.xyz;
                return o;
            }

            half4 Frag(Varyings input) : SV_Target
            {
                float y = normalize(input.dir).y;
                half3 c = lerp(_HorizonColor.rgb, _TopColor.rgb, saturate(y / _Height));
                return half4(c, 1);
            }
            ENDHLSL
        }
    }
}
