Shader "XR Discovery/Vocabulary Glass Shards"
{
    Properties
    {
        _BaseColor ("Answer tint", Color) = (0.12, 0.9, 0.22, 0.2)
        _Flight ("Flight progress", Range(0,1)) = 0
        _Burst ("Correct answer burst", Range(0,1)) = 1
    }
    SubShader
    {
        Tags { "RenderPipeline"="UniversalPipeline" "RenderType"="Transparent" "Queue"="Transparent" }
        Pass
        {
            Name "Glass Shards"
            Blend SrcAlpha OneMinusSrcAlpha
            ZWrite Off
            Cull Back

            HLSLPROGRAM
            #pragma vertex Vert
            #pragma fragment Frag
            #pragma multi_compile_instancing
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"

            CBUFFER_START(UnityPerMaterial)
                half4 _BaseColor;
                float _Flight;
                float _Burst;
            CBUFFER_END

            struct Attributes
            {
                float3 position : POSITION;
                float3 normal : NORMAL;
                float4 pivotAndSeed : TEXCOORD0;
                half4 bevel : COLOR;
                UNITY_VERTEX_INPUT_INSTANCE_ID
            };
            struct Varyings
            {
                float4 positionCS : SV_POSITION;
                half4 color : COLOR0;
                UNITY_VERTEX_OUTPUT_STEREO
            };

            float3 RotateShard(float3 v, float3 axis, float sine, float cosine)
            {
                return v * cosine + cross(axis, v) * sine + axis * dot(axis, v) * (1 - cosine);
            }

            Varyings Vert(Attributes input)
            {
                UNITY_SETUP_INSTANCE_ID(input);
                Varyings output = (Varyings)0;
                UNITY_INITIALIZE_VERTEX_OUTPUT_STEREO(output);
                float3 pivot = input.pivotAndSeed.xyz;
                float seed = input.pivotAndSeed.w;
                float3 radial = normalize(pivot);
                // A staggered release lets the red shell buckle before the pieces drop.
                float lag = seed * lerp(0.18, 0.035, _Burst);
                float t = saturate((_Flight - lag) / (1 - lag));
                float3 axis = normalize(cross(radial, float3(0.42, 1, -0.28)) + float3(0.15, 0, 0.05));
                float s, c;
                sincos(t * (seed - 0.45) * lerp(3.2, 9.0, _Burst), s, c);
                float3 offset = radial * t * lerp(0.15, 0.95, _Burst) * (0.7 + seed * 0.6);
                offset.y += lerp(0.02, 0.62, _Burst) * t - (0.75 + seed * 0.35) * t * t;
                float3 p = pivot + offset + RotateShard(input.position - pivot, axis, s, c);
                float3 world = TransformObjectToWorld(p);
                output.positionCS = TransformWorldToHClip(world);

                half3 n = TransformObjectToWorldNormal(RotateShard(input.normal, axis, s, c));
                half3 eye = GetWorldSpaceNormalizeViewDir(world);
                half grazing = 1 - saturate(abs(dot(n, eye)));
                // A broad reflection and brighter cut edges keep the thin panes readable in motion.
                half3 reflected = reflect(-eye, n);
                half reflection = saturate(dot(reflected, half3(-0.35, 0.82, -0.45)));
                half gleam = reflection * reflection * reflection * reflection;
                half edge = input.bevel.r * (0.48 + 0.52 * saturate(reflected.y + 0.4));
                half highlight = saturate(0.035 + 0.48 * edge + 0.42 * gleam + 0.14 * grazing);
                half3 color = lerp(_BaseColor.rgb * (0.70 + seed * 0.30), half3(0.85, 0.97, 1.0), highlight);
                half opacity = saturate(_BaseColor.a + lerp(-0.04, 0.025, _Burst) + 0.36 * edge + 0.20 * grazing + 0.18 * gleam);
                output.color = half4(color, opacity * (1 - smoothstep(0.55, 1, _Flight)));
                return output;
            }

            half4 Frag(Varyings input) : SV_Target { return input.color; }
            ENDHLSL
        }
    }
}
