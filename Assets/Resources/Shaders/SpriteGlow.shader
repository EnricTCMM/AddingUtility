Shader "Custom/SpriteGlow"
{
    Properties
    {
        [PerRendererData] _MainTex ("Sprite Texture", 2D) = "white" {}
        _Color ("Sprite Color", Color) = (1,1,1,1)

        [HDR] _GlowColor ("Glow Color", Color) = (1,0,0,1)

        _GlowRadius ("Glow Radius", Range(0,20)) = 5
        _GlowSoftness ("Glow Softness", Range(0.1,5)) = 2
        _GlowIntensity ("Glow Intensity", Range(0,10)) = 2

        [HideInInspector] _RendererColor ("Renderer Color", Color) = (1,1,1,1)
        [HideInInspector] _Flip ("Flip", Vector) = (1,1,1,1)
    }

    SubShader
    {
        Tags
        {
            "Queue" = "Transparent"
            "RenderType" = "Transparent"
            "RenderPipeline" = "UniversalPipeline"
            "CanUseSpriteAtlas" = "True"
        }

        Cull Off
        Lighting Off
        ZWrite Off
        Blend SrcAlpha OneMinusSrcAlpha

        Pass
        {
            Name "SpriteGlow"

            HLSLPROGRAM

            #pragma vertex vert
            #pragma fragment frag

            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"

            struct Attributes
            {
                float4 positionOS : POSITION;
                float2 uv : TEXCOORD0;
                float4 color : COLOR;
            };

            struct Varyings
            {
                float4 positionCS : SV_POSITION;
                float2 uv : TEXCOORD0;
                float4 color : COLOR;
            };

            TEXTURE2D(_MainTex);
            SAMPLER(sampler_MainTex);

            float4 _MainTex_TexelSize;

            CBUFFER_START(UnityPerMaterial)
                float4 _Color;
                float4 _GlowColor;
                float _GlowRadius;
                float _GlowSoftness;
                float _GlowIntensity;
            CBUFFER_END

            float4 _RendererColor;
            float4 _Flip;

            Varyings vert(Attributes v)
            {
                Varyings o;

                float3 position = v.positionOS.xyz;
                position.xy *= _Flip.xy;

                o.positionCS = TransformObjectToHClip(position);
                o.uv = v.uv;
                o.color = v.color * _Color * _RendererColor;

                return o;
            }

            half4 frag(Varyings i) : SV_Target
            {
                half4 sprite = SAMPLE_TEXTURE2D(
                    _MainTex,
                    sampler_MainTex,
                    i.uv
                ) * i.color;

                float alpha = sprite.a;

                float maxAlpha = 0;

                const int SAMPLES = 16;

                for (int j = 0; j < SAMPLES; j++)
                {
                    float angle =
                        6.2831853 * j / SAMPLES;

                    float2 direction = float2(
                        cos(angle),
                        sin(angle)
                    );

                    float2 offset =
                        direction *
                        _GlowRadius *
                        _MainTex_TexelSize.xy;

                    float neighbourAlpha =
                        SAMPLE_TEXTURE2D(
                            _MainTex,
                            sampler_MainTex,
                            i.uv + offset
                        ).a;

                    maxAlpha = max(maxAlpha, neighbourAlpha);
                }

                float halo = saturate(
                    maxAlpha * _GlowSoftness
                );

                halo *= (1.0 - alpha);

                float3 glow =
                    _GlowColor.rgb *
                    _GlowIntensity *
                    halo;

                float3 finalColor =
                    sprite.rgb * alpha + glow;

                float finalAlpha =
                    saturate(alpha + halo * _GlowColor.a);

                // Convert premultiplied RGB back to straight RGB
                // for the configured alpha blending.
                finalColor /= max(finalAlpha, 0.0001);

                return half4(finalColor, finalAlpha);
            }

            ENDHLSL
        }
    }
}