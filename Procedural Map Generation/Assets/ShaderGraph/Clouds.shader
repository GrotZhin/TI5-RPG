Shader "Custom/Clouds"
{
    Properties
    {
        _CorTopo ("Cor do topo", Color) = (1, 0.96, 0.92, 1)
        _CorBase ("Cor da base (sombra)", Color) = (0.55, 0.52, 0.68, 1)
        _Escala ("Escala das nuvens", Float) = 0.12
        _Vento ("Vento (X, Z)", Vector) = (0.25, 0.1, 0, 0)
        _Cobertura ("Cobertura", Range(0, 1)) = 0.6
        _Maciez ("Maciez", Range(0.02, 0.5)) = 0.2
        _Opacidade ("Opacidade por camada", Range(0, 1)) = 0.45
        _Distorcao ("Distorcao (redemoinho)", Range(0, 3)) = 1.2
        _Fade ("Fade ao encostar em objetos", Float) = 1.5
    }
    SubShader
    {
        Tags { "RenderPipeline"="UniversalPipeline" "Queue"="Transparent" "RenderType"="Transparent" }
        Pass
        {
            Blend SrcAlpha OneMinusSrcAlpha
            ZWrite Off
            Cull Off

            HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #pragma multi_compile_fog
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/DeclareDepthTexture.hlsl"

            CBUFFER_START(UnityPerMaterial)
                float4 _CorTopo, _CorBase, _Vento;
                float _Escala, _Cobertura, _Maciez, _Opacidade, _Distorcao, _Fade;
            CBUFFER_END

            struct Attributes { float4 pos : POSITION; float2 uv : TEXCOORD0; float4 cor : COLOR; };
            struct Varyings
            {
                float4 pos : SV_POSITION;
                float2 uv : TEXCOORD0;
                float3 mundo : TEXCOORD1;
                float altura : TEXCOORD2;
                float fog : TEXCOORD3;
            };

            Varyings vert (Attributes i)
            {
                Varyings o;
                o.mundo = TransformObjectToWorld(i.pos.xyz);
                o.pos = TransformWorldToHClip(o.mundo);
                o.uv = i.uv;
                o.altura = i.cor.r;
                o.fog = ComputeFogFactor(o.pos.z);
                return o;
            }

            float hash (float2 p)
            {
                p = frac(p * float2(123.34, 456.21));
                p += dot(p, p + 45.32);
                return frac(p.x * p.y);
            }

            float ruido (float2 p)
            {
                float2 i = floor(p), f = frac(p);
                f = f * f * (3 - 2 * f);
                return lerp(lerp(hash(i), hash(i + float2(1, 0)), f.x),
                            lerp(hash(i + float2(0, 1)), hash(i + float2(1, 1)), f.x), f.y);
            }

            float fbm (float2 p)
            {
                return ruido(p) * 0.57 + ruido(p * 2.03 + 17.1) * 0.29 + ruido(p * 4.01 + 41.7) * 0.14;
            }

            half4 frag (Varyings i) : SV_Target
            {
                float t = _Time.y;
                float2 p = (i.mundo.xz + _Vento.xy * t) * _Escala;
                float2 giro = float2(ruido(p + t * 0.05), ruido(p + 5.2 - t * 0.04)) - 0.5;
                p += giro * _Distorcao + i.altura * 0.15;

                float n = fbm(p);
                float corte = (1 - _Cobertura) + i.altura * 0.35;
                float a = smoothstep(corte, corte + _Maciez, n);

                float vizinho = fbm(p + float2(0.25, 0.25));
                float luz = saturate(i.altura + (n - vizinho) * 2);
                float3 cor = lerp(_CorBase.rgb, _CorTopo.rgb, luz);

                float2 tela = i.pos.xy / _ScaledScreenParams.xy;
                float cena = LinearEyeDepth(SampleSceneDepth(tela), _ZBufferParams);
                float eu = LinearEyeDepth(i.mundo, UNITY_MATRIX_V);
                a *= saturate((cena - eu) / max(_Fade, 0.01));
                a *= 1 - smoothstep(0.6, 1.0, length(i.uv * 2 - 1));

                cor = MixFog(cor, i.fog);
                return half4(cor, a * _Opacidade);
            }
            ENDHLSL
        }
    }
}
