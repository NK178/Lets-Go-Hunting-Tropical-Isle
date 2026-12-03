Shader "Custom/GlassShatterShader"
{
    Properties
    {
        _CrackNormal("Crack Normal Map", 2D) = "bump" {}
        _CrackMask("Crack Mask (white = crack)", 2D) = "black" {}
        _CrackTint("Crack Tint", Color) = (0.85, 0.95, 1, 1)
        _Strength("Distortion Strength", Range(0, 0.1)) = 0.03
        _Tiling("Crack Tiling", Float) = 1
        _Progress("Progress", Range(0, 1)) = 0
        _Softness("Edge Softness", Range(0.01, 0.5)) = 0.1
        _ImpactPoint("Impact Point (UV)", Vector) = (0.5, 0.5, 0, 0)
        _Intensity("Overall Intensity", Range(0, 1)) = 1
    }

    SubShader
    {
        Tags { "RenderPipeline" = "UniversalPipeline" }

        Pass
        {
            Name "GlassShatter"
            ZTest Always
            ZWrite Off
            Cull Off

            HLSLPROGRAM
            #pragma vertex Vert
            #pragma fragment Frag

            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"

            TEXTURE2D_X(_BlitTexture);

            TEXTURE2D(_CrackNormal);
            SAMPLER(sampler_CrackNormal);
            TEXTURE2D(_CrackMask);
            SAMPLER(sampler_CrackMask);

            float4 _CrackTint;
            float _Strength;
            float _Tiling;
            float _Progress;
            float _Softness;
            float4 _ImpactPoint;
            float _Intensity;

            struct appData { uint vertexID : SV_VertexID; };

            struct v2f {
                float4 positionHCS : SV_POSITION;
                float2 uv : TEXCOORD0;
            };

            v2f Vert(appData input)
            {
                v2f o;
                float2 uv = float2((input.vertexID << 1) & 2, input.vertexID & 2);
                o.uv = uv;
                o.positionHCS = float4(uv * 2.0f - 1.0f, 0.0f, 1.0f);
                #if UNITY_UV_STARTS_AT_TOP
                    o.uv.y = 1.0f - o.uv.y;
                #endif
                return o;
            }

            half4 Frag(v2f i) : SV_Target
            {
                float2 uv = i.uv;
                float aspect = _ScreenParams.x / _ScreenParams.y;

                // Vector from impact point, corrected for aspect so shapes aren't stretched
                float2 d = uv - _ImpactPoint.xy;
                d.x *= aspect;
                float dist = length(d);

                // Reveal: cracks spread outward from the impact as Progress goes 0 -> 1
                float radius = _Progress * 2.0;
                float reveal = 1.0 - smoothstep(radius - _Softness, radius, dist);

                // Crack texture UVs centered on the impact point
                float2 crackUV = d * _Tiling + 0.5;

                // Normal map -> UV offset
                float4 nSample = SAMPLE_TEXTURE2D(_CrackNormal, sampler_CrackNormal, crackUV);
                float3 n = UnpackNormal(nSample);   // use nSample.xy * 2 - 1 if not imported as Normal Map
                float2 offset = n.xy * _Strength * reveal;
                offset.x /= aspect;                 // back to screen UV space

                // Sample the screen with distorted UVs
                float2 distUV = saturate(uv + offset);
                float3 col = SAMPLE_TEXTURE2D_X(_BlitTexture, sampler_LinearClamp, distUV).rgb;

                // Optional: chromatic aberration at the shard edges
                // float3 ca;
                // ca.r = SAMPLE_TEXTURE2D_X(_BlitTexture, sampler_LinearClamp, saturate(uv + offset * 1.2)).r;
                // ca.g = col.g;
                // ca.b = SAMPLE_TEXTURE2D_X(_BlitTexture, sampler_LinearClamp, saturate(uv + offset * 0.8)).b;
                // col = ca;

                // Draw the bright cracks on top
                float crack = SAMPLE_TEXTURE2D(_CrackMask, sampler_CrackMask, crackUV).r;
                col += crack * reveal * _CrackTint.rgb;

                // Overall fade
                float3 original = SAMPLE_TEXTURE2D_X(_BlitTexture, sampler_LinearClamp, uv).rgb;
                float3 outRgb = lerp(original, col, saturate(_Intensity));
                return half4(outRgb, 1);
            }
            ENDHLSL
        }
    }
}