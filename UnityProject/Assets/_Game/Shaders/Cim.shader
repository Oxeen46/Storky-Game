// Oturum 28: yakında çizilen 3D çim ve çiçek. Yerler CimCizici'den gelir; rengi altındaki zeminin palet rengidir.
Shader "Storky/Cim"
{
    Properties
    {
        [MainTexture] _BaseMap ("Palet", 2D) = "white" {}
        _GolgeRengi ("Gölge rengi", Color) = (0.60, 0.64, 0.78, 1)
        _UcRengi ("Uç rengi çarpanı", Color) = (1.14, 1.12, 0.96, 1)
        _DipRengi ("Dip rengi çarpanı", Color) = (0.86, 0.90, 0.88, 1)
        _Ruzgar ("Rüzgâr (m)", Range(0, 0.4)) = 0.10
        _OrtamGucu ("Ortam ışığı gücü", Range(0, 2)) = 1
    }

    SubShader
    {
        Tags { "RenderType" = "Opaque" "RenderPipeline" = "UniversalPipeline" "Queue" = "Geometry+10" }

        Pass
        {
            Name "ForwardLit"
            Tags { "LightMode" = "UniversalForward" }
            Cull Off

            HLSLPROGRAM
            #pragma target 4.5
            #pragma vertex Kose
            #pragma fragment Parca
            #pragma multi_compile _ _MAIN_LIGHT_SHADOWS _MAIN_LIGHT_SHADOWS_CASCADE _MAIN_LIGHT_SHADOWS_SCREEN
            #pragma multi_compile_fragment _ _SHADOWS_SOFT _SHADOWS_SOFT_LOW _SHADOWS_SOFT_MEDIUM _SHADOWS_SOFT_HIGH

            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Lighting.hlsl"
            #include "StorkyAtmosfer.hlsl"

            CBUFFER_START(UnityPerMaterial)
                float4 _BaseMap_ST;
                half4 _GolgeRengi;
                half4 _UcRengi;
                half4 _DipRengi;
                float _Ruzgar;
                half _OrtamGucu;
            CBUFFER_END

            TEXTURE2D(_BaseMap);
            SAMPLER(sampler_BaseMap);

            // Yerler: konum + paket (satır 4, sütun 4, rastgele 8, zemin normali x 8, z 8 bit)
            struct Yer { float3 konum; uint paket; };
            StructuredBuffer<Yer> _Yerler;
            float _YerSayisi;
            float4 _CimMesafe;    // x tam sıklık mesafesi, y bitiş mesafesi
            float4 _LeylekYeri;   // xyz konum, w etki yarıçapı
            float4 _CimBosluk;    // xyz konum, w yarıçap: burada çim çıkmaz (yerdeki el ilanı); 0 ise boşluk yok

            struct Girdi
            {
                float4 positionOS : POSITION;
                float2 uv : TEXCOORD0;     // x: 1 taç yaprağı, 0 yeşil; y: boyda oran
                uint id : SV_InstanceID;
            };

            struct Cikti
            {
                float4 positionCS : SV_POSITION;
                float3 positionWS : TEXCOORD0;
                half3 renk : TEXCOORD1;
                half3 isik : TEXCOORD2;    // x doğrudan ışık payı, y z boş
            };

            half3 Palet(uint satir, uint sutun)
            {
                return SAMPLE_TEXTURE2D_LOD(_BaseMap, sampler_BaseMap, float2((sutun + 0.5) / 16.0, 1.0 - (satir + 0.5) / 16.0), 0).rgb;
            }

            Cikti Kose(Girdi g)
            {
                Cikti c;
                Yer y = _Yerler[g.id];
                uint satir = y.paket & 15u, sutun = (y.paket >> 4) & 15u;
                float r1 = ((y.paket >> 8) & 255u) / 255.0, r2 = frac(r1 * 37.7 + g.id * 0.618), r3 = frac(r1 * 91.3 + g.id * 0.414);
                float2 nxz = float2((y.paket >> 16) & 255u, (y.paket >> 24) & 255u) / 127.5 - 1.0;
                float3 n = float3(nxz.x, sqrt(saturate(1.0 - dot(nxz, nxz))), nxz.y);

                // uzaklaştıkça önce seyrelir, sonra küçülüp biter
                float uzak = distance(y.konum, _WorldSpaceCameraPos);
                float siklik = saturate((_CimMesafe.y - uzak) / (_CimMesafe.y - _CimMesafe.x));
                float boy = saturate((siklik - (g.id + 0.5) / _YerSayisi) * 6.0 + step(0.999, siklik));
                boy *= saturate((distance(y.konum.xz, _CimBosluk.xz) - _CimBosluk.w) * 8.0 + 1.0);

                float3 p = g.positionOS.xyz * lerp(0.75, 1.3, r2) * boy;
                float s, k;
                sincos(r1 * 6.2831853, s, k);
                p.xz = float2(p.x * k + p.z * s, -p.x * s + p.z * k);
                float3 w = y.konum + p;

                // rüzgâr dalgası ve leyleğin çevresinde yatma
                float h2 = g.uv.y * g.uv.y * boy;
                float dalga = sin(_Time.y * 1.7 + w.x * 0.22 + w.z * 0.31) + 0.5 * sin(_Time.y * 3.9 + w.x * 0.9 - w.z * 0.6 + r3 * 3.0);
                w.xz += float2(0.8, 0.45) * dalga * _Ruzgar * h2;
                float2 fark = w.xz - _LeylekYeri.xz;
                float m = length(fark);
                float it = saturate(1.0 - m / max(_LeylekYeri.w, 0.01)) * saturate(1.0 - abs(y.konum.y - _LeylekYeri.y));
                w.xz += fark / max(m, 0.05) * it * h2 * 0.35;
                w.y -= it * h2 * 0.12;

                half3 zemin = g.uv.x > 0.5 ? Palet(satir, sutun) : Palet(satir == 12u ? 0u : satir, satir == 12u ? 10u : sutun);
                half3 carpan = g.uv.x > 0.5 ? half3(1, 1, 1) : lerp(_DipRengi.rgb, _UcRengi.rgb, g.uv.y) * lerp(0.94, 1.06, r3);
                c.renk = zemin * carpan;
                // zeminle aynı faset ışığı (Dunya shader): çim yamaçta zeminden kopuk durmaz
                float fasetK = lerp(1.5, 1.0, saturate((1.0 - n.y) * 5.0));
                c.isik = saturate(dot(normalize(float3(n.x * fasetK, n.y, n.z * fasetK)), _MainLightPosition.xyz)).xxx;
                c.positionWS = w;
                c.positionCS = TransformWorldToHClip(w);
                return c;
            }

            half4 Parca(Cikti c) : SV_Target
            {
                Light gunes = GetMainLight(TransformWorldToShadowCoord(c.positionWS));
                half direkt = c.isik.x * gunes.shadowAttenuation;
                half3 ortam = SampleSH(float3(0, 1, 0)) * _OrtamGucu;
                half3 renk = c.renk * (gunes.color * direkt + ortam * lerp(_GolgeRengi.rgb, 1.0, direkt));
                return half4(StorkySisUygula(renk, c.positionWS), 1);
            }
            ENDHLSL
        }
    }
}
