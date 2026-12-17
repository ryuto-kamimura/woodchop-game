// ポップ調の海（docs/art.md の「デザインの基準」）。
// 島の中心からの距離で浅瀬色から沖の色へ変え、細い波の筋と太陽の照り返しを足す。
Shader "WoodChop/StylizedWater"
{
    Properties
    {
        _ShallowColor ("Shallow Color", Color) = (0.51, 0.94, 0.92, 1)
        _DeepColor ("Deep Color", Color) = (0.27, 0.64, 0.87, 1)
        _Center ("Center (XZ)", Vector) = (0, 0, 0, 0)
        _NearDistance ("Near Distance", Float) = 25
        _FarDistance ("Far Distance", Float) = 70
        _WaveScale ("Wave Scale", Float) = 0.22
        _WaveSpeed ("Wave Speed", Float) = 0.15
        _WaveStrength ("Wave Strength", Range(0, 1)) = 0.07
        _Glint ("Sun Glint", Range(0, 1)) = 0.12
    }

    SubShader
    {
        Tags { "RenderType" = "Opaque" "RenderPipeline" = "UniversalPipeline" "Queue" = "Geometry" }

        Pass
        {
            Name "Water"
            Tags { "LightMode" = "UniversalForward" }

            HLSLPROGRAM
            #pragma vertex Vert
            #pragma fragment Frag
            #pragma multi_compile_fog

            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Lighting.hlsl"

            CBUFFER_START(UnityPerMaterial)
                half4 _ShallowColor;
                half4 _DeepColor;
                float4 _Center;
                float _NearDistance;
                float _FarDistance;
                float _WaveScale;
                float _WaveSpeed;
                half _WaveStrength;
                half _Glint;
            CBUFFER_END

            struct Attributes { float4 positionOS : POSITION; };
            struct Varyings
            {
                float4 positionCS : SV_POSITION;
                float3 positionWS : TEXCOORD0;
                half fogFactor : TEXCOORD1;
            };

            Varyings Vert(Attributes input)
            {
                Varyings o;
                VertexPositionInputs pos = GetVertexPositionInputs(input.positionOS.xyz);
                o.positionCS = pos.positionCS;
                o.positionWS = pos.positionWS;
                o.fogFactor = ComputeFogFactor(pos.positionCS.z);
                return o;
            }

            half4 Frag(Varyings input) : SV_Target
            {
                float2 p = input.positionWS.xz;
                float d = length(p - _Center.xz);
                float t = smoothstep(_NearDistance, _FarDistance, d);
                half3 color = lerp(_ShallowColor.rgb, _DeepColor.rgb, t);

                // 揺らいだ縞で、細い明るい波の筋を作る
                float2 q = p * _WaveScale;
                float warp = sin(q.x * 1.7 + _Time.y * _WaveSpeed * 3.0) * 1.3 + sin(q.y * 2.3 - _Time.y * _WaveSpeed * 2.0) * 1.1;
                float band = frac((q.x + q.y) * 0.5 + warp * 0.35 + _Time.y * _WaveSpeed);
                float stripe = smoothstep(0.95, 0.98, band) * (1.0 - smoothstep(0.98, 1.0, band));
                color += stripe * _WaveStrength * 4.0 * (1.0 - t * 0.7);

                // 太陽の照り返し
                Light light = GetMainLight();
                float3 v = normalize(GetWorldSpaceViewDir(input.positionWS));
                float3 h = normalize(light.direction + v);
                color += pow(saturate(h.y), 220.0) * _Glint * 8.0 * light.color;

                color = MixFog(color, input.fogFactor);
                return half4(color, 1);
            }
            ENDHLSL
        }
    }
}
