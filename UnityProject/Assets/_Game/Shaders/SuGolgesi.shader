// Liman canavarının su altındaki gölgesi (YanLimanIzi.cs): gövde, yüzgeçler ve sallanan kuyruk; kenarları suda dağılır.
// Yatay dörtgene çizilir: uv.y ileri. Sudan sonra çizildiği için dalgayla titremez.
Shader "Storky/SuGolgesi"
{
    Properties
    {
        _Renk ("Renk", Color) = (0.02, 0.10, 0.16, 0.72)
        _Yumusaklik ("Kenar yumuşaklığı", Range(0.05, 0.8)) = 0.32
        _Sallanma ("Kuyruk sallanması", Range(0, 0.4)) = 0.13
        _Hiz ("Sallanma hızı", Float) = 3.2
    }

    SubShader
    {
        Tags { "RenderType" = "Transparent" "Queue" = "Transparent-5" "RenderPipeline" = "UniversalPipeline" }

        Pass
        {
            Tags { "LightMode" = "UniversalForward" }
            Blend SrcAlpha OneMinusSrcAlpha
            ZWrite Off
            Cull Off
            Offset -1, -1

            HLSLPROGRAM
            #pragma target 3.5
            #pragma vertex Kose
            #pragma fragment Parca
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            #include "StorkyAtmosfer.hlsl"

            CBUFFER_START(UnityPerMaterial)
                half4 _Renk;
                half _Yumusaklik;
                half _Sallanma;
                float _Hiz;
            CBUFFER_END

            struct Girdi { float4 yer : POSITION; float2 uv : TEXCOORD0; };
            struct Cikti { float4 ekran : SV_POSITION; float3 dunya : TEXCOORD0; float2 uv : TEXCOORD1; };

            Cikti Kose(Girdi g)
            {
                Cikti c;
                c.dunya = TransformObjectToWorld(g.yer.xyz);
                c.ekran = TransformWorldToHClip(c.dunya);
                c.uv = g.uv;
                return c;
            }

            // Yumuşak elips: içeride 1, kenarda söner
            half Elips(float2 p, float2 yer, float2 boy, float aci)
            {
                p -= yer;
                float s = sin(aci), k = cos(aci);
                p = float2(p.x * k - p.y * s, p.x * s + p.y * k) / boy;
                return 1.0 - smoothstep(1.0 - _Yumusaklik, 1.0 + _Yumusaklik, length(p));
            }

            half4 Parca(Cikti c) : SV_Target
            {
                float2 p = c.uv * 2.0 - 1.0;
                float t = _Time.y * _Hiz;
                // Suyun kırması: hafif titreşir; kuyruğa doğru sallanır
                p.x += 0.018 * sin(p.y * 17.0 + _Time.y * 2.6) + _Sallanma * sin(p.y * 2.6 + t) * (1.0 - smoothstep(-1.0, 0.35, p.y));
                float x = abs(p.x);

                half g = Elips(p, float2(0, 0.34), float2(0.30, 0.46), 0);                          // baş ve gövde
                g = max(g, Elips(p, float2(0, -0.08), float2(0.19, 0.44), 0));                      // bel
                g = max(g, Elips(p, float2(0, -0.48), float2(0.085, 0.34), 0));                     // kuyruk sapı
                g = max(g, Elips(float2(x, p.y), float2(0.33, 0.10), float2(0.22, 0.08), 0.75));    // yan yüzgeçler (geriye yatık)
                g = max(g, Elips(float2(x, p.y), float2(0.13, -0.80), float2(0.17, 0.065), 0.45));  // kuyruk yüzgeci

                half3 renk = lerp(_Renk.rgb, _Renk.rgb * half3(0.42, 0.54, 0.86), _StorkyGece);
                float sis = StorkySisMiktari(c.dunya);
                return half4(renk, g * _Renk.a * (1.0 - 0.8 * sis));
            }
            ENDHLSL
        }
    }
}
