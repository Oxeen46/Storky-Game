// Storky su shader'ı: deniz ve nehir. Düz gölgeli (faset) hafif kıpırtı, derinliğe göre renk,
// kıyıda ve kayaların çevresinde köpük şeridi, güneş pırıltısı, gölge ve Storky atmosfer sisi.
// Derinlik, kamera derinlik dokusundaki deniz tabanından okunur.
// Yükseklik hissi (Safa, Oturum 45): yaklaştıkça beliren ince ağ dokusu (iki ölçek) ve uçan leyleğin suya düşen gölgesi ile
// halkaları. Leyleğin yerini LeylekEfektleri global verir.
Shader "Storky/Su"
{
    Properties
    {
        [Header(Renk)]
        _KiyiRengi ("Kıyı (çok sığ)", Color) = (0.55, 0.92, 0.86, 1)
        _SigRengi ("Sığ", Color) = (0.18, 0.78, 0.80, 1)
        _DerinRengi ("Derin", Color) = (0.07, 0.36, 0.62, 1)
        _SigDerinlik ("Sığ derinliği (m)", Float) = 2.5
        _DerinDerinlik ("Derin derinliği (m)", Float) = 12
        _KiyiSeffaflik ("Kıyıda saydamlık", Range(0, 1)) = 0.45
        _SeffaflikDerinlik ("Saydamlık derinliği (m)", Float) = 1.6

        [Header(Kopuk)]
        _KopukRengi ("Köpük rengi", Color) = (0.97, 0.99, 1, 1)
        _KopukGenislik ("Köpük şeridi (m)", Float) = 0.7
        _KopukDalgaMesafe ("Açılan köpük çizgisi mesafesi (m)", Float) = 2.4
        _KopukHiz ("Köpük hızı", Float) = 0.18

        [Header(Kipirti)]
        _DalgaYukseklik ("Kıpırtı yüksekliği (m)", Float) = 0.22
        _DalgaBoyu ("Kıpırtı boyu (m)", Float) = 26
        _DalgaHiz ("Kıpırtı hızı", Float) = 0.6
        _DalgaSonum ("Kıpırtının söndüğü mesafe (m)", Float) = 450
        _IzgaraAdimi ("Izgara adımı (m, 0 = taşınmaz)", Float) = 5

        [Header(Yukseklik hissi)]
        _DokuBoyu ("İnce doku hücresi (m)", Float) = 1.9
        _DokuGucu ("Doku gücü", Range(0, 1)) = 0.5
        _KusGolgesi ("Leylek gölgesi", Range(0, 1)) = 0.5

        [Header(Isik)]
        _ParlamaGucu ("Güneş pırıltısı", Range(0, 3)) = 1.1
        _ParlamaKeskinlik ("Pırıltı keskinliği", Range(8, 512)) = 160
        _GokYansima ("Gök yansıması", Range(0, 1)) = 0.35
        _GolgeGucu ("Gölge koyuluğu", Range(0, 1)) = 0.35
    }

    SubShader
    {
        Tags { "RenderType" = "Transparent" "Queue" = "Transparent-10" "RenderPipeline" = "UniversalPipeline" }

        Pass
        {
            Name "ForwardLit"
            Tags { "LightMode" = "UniversalForward" }
            Blend SrcAlpha OneMinusSrcAlpha
            ZWrite On
            Cull Back

            HLSLPROGRAM
            #pragma target 4.5
            #pragma vertex Kose
            #pragma fragment Parca
            #pragma multi_compile _ _MAIN_LIGHT_SHADOWS _MAIN_LIGHT_SHADOWS_CASCADE _MAIN_LIGHT_SHADOWS_SCREEN
            #pragma multi_compile_fragment _ _SHADOWS_SOFT _SHADOWS_SOFT_LOW _SHADOWS_SOFT_MEDIUM _SHADOWS_SOFT_HIGH
            #pragma multi_compile_instancing

            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Lighting.hlsl"
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/DeclareDepthTexture.hlsl"
            #include "StorkyAtmosfer.hlsl"

            // Materyal değerleri
            CBUFFER_START(UnityPerMaterial)
                half4 _KiyiRengi;
                half4 _SigRengi;
                half4 _DerinRengi;
                float _SigDerinlik;
                float _DerinDerinlik;
                half _KiyiSeffaflik;
                float _SeffaflikDerinlik;
                half4 _KopukRengi;
                float _KopukGenislik;
                float _KopukDalgaMesafe;
                float _KopukHiz;
                float _DalgaYukseklik;
                float _DalgaBoyu;
                float _DalgaHiz;
                float _DalgaSonum;
                float _IzgaraAdimi;
                half _ParlamaGucu;
                half _ParlamaKeskinlik;
                half _GokYansima;
                half _GolgeGucu;
                float _DokuBoyu;
                half _DokuGucu;
                half _KusGolgesi;
            CBUFFER_END

            float4 _StorkyKus;      // xyz: leyleğin altı, w: suyun üstünde uçuyor (0/1)
            float4 _StorkyKusYon;   // xy: baktığı yön (dünya xz), z: hız (0-1)

            struct Girdi
            {
                float4 positionOS : POSITION;
                UNITY_VERTEX_INPUT_INSTANCE_ID
            };

            struct Cikti
            {
                float4 positionCS : SV_POSITION;
                float3 positionWS : TEXCOORD0;
                float duzY : TEXCOORD1; // kıpırtısız su yüzeyi yüksekliği
                UNITY_VERTEX_OUTPUT_STEREO
            };

            // Basit gürültü yardımcıları
            float Karistir(float2 p)
            {
                return frac(sin(dot(p, float2(127.1, 311.7))) * 43758.5453);
            }

            float DegerGurultu(float2 p)
            {
                float2 i = floor(p);
                float2 f = frac(p);
                f = f * f * (3.0 - 2.0 * f);
                float a = Karistir(i);
                float b = Karistir(i + float2(1, 0));
                float c = Karistir(i + float2(0, 1));
                float d = Karistir(i + float2(1, 1));
                return lerp(lerp(a, b, f.x), lerp(c, d, f.x), f.y);
            }

            // Ağ dokusu: kıpırdayan hücrelerin sınırında ince, kıvrımlı açık çizgi (0-1)
            half AgCizgisi(float2 p, float zaman, float piksel, float kalin)
            {
                p += 0.22 * sin(p.yx * 2.7 + zaman * 0.6) + 0.10 * sin(p.yx * 6.1 - zaman * 0.4);
                float2 i = floor(p), f = frac(p);
                float d1 = 8.0, d2 = 8.0;
                for (int y = -1; y <= 1; y++)
                for (int x = -1; x <= 1; x++)
                {
                    float2 k = float2(x, y);
                    float2 r = float2(Karistir(i + k), Karistir(i + k + 57.3));
                    float2 fark = k + 0.5 + 0.38 * sin(zaman + 6.2831853 * r) - f;
                    float d = dot(fark, fark);
                    if (d < d1) { d2 = d1; d1 = d; }
                    else if (d < d2) d2 = d;
                }
                float kenar = sqrt(d2) - sqrt(d1);
                float yumusak = max(kalin * 1.6, piksel * 1.5);
                return (1.0 - smoothstep(kalin, kalin + yumusak, kenar)) * saturate(kalin * 2.6 / yumusak + 0.35);
            }

            // Kıpırtı: farklı yönlerde üç yumuşak dalga
            float Kipirti(float2 xz, float zaman)
            {
                float k = 6.2831853 / max(_DalgaBoyu, 0.01);
                float h = sin(dot(xz, float2(0.80, 0.60)) * k + zaman * _DalgaHiz * 1.0);
                h += 0.6 * sin(dot(xz, float2(-0.45, 0.89)) * k * 1.37 + zaman * _DalgaHiz * 1.3);
                h += 0.35 * sin(dot(xz, float2(0.99, -0.14)) * k * 2.11 + zaman * _DalgaHiz * 1.7);
                return h / 1.95;
            }

            Cikti Kose(Girdi g)
            {
                Cikti c = (Cikti)0;
                UNITY_SETUP_INSTANCE_ID(g);
                UNITY_INITIALIZE_VERTEX_OUTPUT_STEREO(c);

                float3 konum = TransformObjectToWorld(g.positionOS.xyz);

                // deniz ızgarası kamerayla birlikte, ızgara adımına oturarak taşınır (kayma görünmez)
                if (_IzgaraAdimi > 0)
                {
                    float2 kaydir = floor(_WorldSpaceCameraPos.xz / _IzgaraAdimi) * _IzgaraAdimi;
                    konum.xz += kaydir;
                }

                c.duzY = konum.y;
                float mesafe = length(konum.xz - _WorldSpaceCameraPos.xz);
                float sonum = saturate(1.0 - mesafe / max(_DalgaSonum, 1.0));
                konum.y += Kipirti(konum.xz, _Time.y) * _DalgaYukseklik * sonum * sonum;

                c.positionWS = konum;
                c.positionCS = TransformWorldToHClip(konum);
                return c;
            }

            half4 Parca(Cikti c) : SV_Target
            {
                float3 konum = c.positionWS;
                float3 bakis = normalize(_WorldSpaceCameraPos - konum);

                // düz gölgeli normal: üçgenin kendi yüzü
                float3 n = normalize(cross(ddy(konum), ddx(konum)));
                n = n.y < 0 ? -n : n;

                // altındaki zeminin derinliği (dikey)
                float2 ekranUV = GetNormalizedScreenSpaceUV(c.positionCS);
                float hamDerinlik = SampleSceneDepth(ekranUV);
                #if UNITY_REVERSED_Z
                    bool gokMu = hamDerinlik <= 1e-6;
                #else
                    bool gokMu = hamDerinlik >= 1.0 - 1e-6;
                #endif
                float3 zemin = ComputeWorldSpacePosition(ekranUV, hamDerinlik, UNITY_MATRIX_I_VP);
                float derinlik = gokMu ? 1000.0 : max(c.duzY - zemin.y, 0.0);

                // derinliğe göre renk: kıyı → sığ → derin
                half3 renk = lerp(_KiyiRengi.rgb, _SigRengi.rgb, saturate(derinlik / max(_SigDerinlik * 0.35, 0.01)));
                renk = lerp(renk, _SigRengi.rgb, saturate(derinlik / max(_SigDerinlik, 0.01)));
                renk = lerp(renk, _DerinRengi.rgb, smoothstep(_SigDerinlik, _DerinDerinlik, derinlik));

                // ışık: faset yüzler güneşe göre hafif açılıp koyulaşır
                float4 golgeKoord = TransformWorldToShadowCoord(konum);
                Light gunes = GetMainLight(golgeKoord);
                half golge = lerp(1.0, gunes.shadowAttenuation, _GolgeGucu);
                half ndl = saturate(dot(n, gunes.direction));
                renk *= lerp(0.82, 1.06, ndl) * golge;
                renk *= lerp(1.0, gunes.color, 0.25);

                // gece: ışık azalınca deniz de kararır (rengi ışıktan değil derinlikten gelir)
                renk = lerp(renk, renk * half3(0.13, 0.23, 0.42) + half3(0.0, 0.004, 0.014), _StorkyGece);
                half3 kopukRengi = _KopukRengi.rgb * lerp(half3(1, 1, 1), half3(0.40, 0.52, 0.82), _StorkyGece);

                // gök yansıması: yandan bakınca su göğün rengini alır
                half fresnel = pow(1.0 - saturate(dot(n, bakis)), 4.0);
                float3 yansimaYonu = reflect(-bakis, n);
                renk = lerp(renk, StorkyGokRengi(yansimaYonu), fresnel * _GokYansima);

                // güneş pırıltısı: güneşe dönük fasetler parlar
                float3 yarim = normalize(gunes.direction + bakis);
                half parlama = pow(saturate(dot(n, yarim)), _ParlamaKeskinlik) * _ParlamaGucu * gunes.shadowAttenuation;
                renk += gunes.color * parlama;

                // ince ağ dokusu: iri ağ uzaktan, sık ağ ancak alçalınca seçilir; yüksekliği gözle ölçtürür
                float uzak = distance(konum, _WorldSpaceCameraPos);
                float2 agYeri = konum.xz / max(_DokuBoyu, 0.1);
                float piksel = max(length(ddx(agYeri)), length(ddy(agYeri)));
                float gurultu = DegerGurultu(konum.xz * 0.35 + _Time.y * 0.15);
                half ag = 0.0;
                [branch] if (uzak < 260.0)
                {
                    // çizgiler bütün bir ağ değil, dalga sırtı gibi kopuk parçalardır
                    half iriMaske = smoothstep(0.48, 0.72, DegerGurultu(konum.xz * 0.085 - _Time.y * 0.05));
                    half sikMaske = smoothstep(0.42, 0.70, DegerGurultu(konum.xz * 0.42 + 9.0 + _Time.y * 0.12));
                    ag = AgCizgisi(agYeri * 0.24 + 3.7, _Time.y * 0.5, piksel * 0.24, 0.011) * iriMaske * 0.7 * (1.0 - smoothstep(90.0, 260.0, uzak));
                    [branch] if (uzak < 60.0) ag = max(ag, AgCizgisi(agYeri, _Time.y * 0.9, piksel, 0.03) * sikMaske * (1.0 - smoothstep(14.0, 60.0, uzak)));
                }
                renk = lerp(renk, renk * 1.18 + half3(0.10, 0.13, 0.13) * lerp(1.0, 0.35, _StorkyGece), ag * _DokuGucu);

                // leylek: altına düşen gölge alçaldıkça küçülür ve koyulaşır; suya çok yakınken halkalar açılır
                [branch] if (_StorkyKus.w > 0.5)
                {
                    float yuksek = _StorkyKus.y - c.duzY;
                    float2 fark = konum.xz - _StorkyKus.xz;
                    float mesafe = length(fark);
                    if (yuksek > -0.5 && yuksek < 30.0 && mesafe < 9.0)
                    {
                        yuksek = max(yuksek, 0.0);
                        float olcek = 1.0 + yuksek * 0.055, kenarlik = 0.12 + yuksek * 0.05;
                        float2 yerel = float2(dot(fark, float2(_StorkyKusYon.y, -_StorkyKusYon.x)), dot(fark, _StorkyKusYon.xy)) / olcek;
                        float govde = length(yerel / float2(0.17, 0.55)), kanat = length((yerel - float2(0, 0.08)) / float2(0.95, 0.2));
                        half golgeLeke = 1.0 - smoothstep(1.0 - kenarlik, 1.0 + kenarlik * 2.0, min(govde, kanat));
                        half guc = 1.0 - yuksek / 30.0;
                        renk *= 1.0 - golgeLeke * _KusGolgesi * guc * guc;

                        half yakin = saturate(1.0 - yuksek / 4.0);
                        float halkaYeri = mesafe * 0.8 - _Time.y * 1.5 + DegerGurultu(konum.xz * 1.6) * 0.35;
                        half halka = smoothstep(0.80, 0.87, frac(halkaYeri)) * (1.0 - smoothstep(0.90, 0.97, frac(halkaYeri)));
                        halka *= smoothstep(0.30, 0.55, DegerGurultu(konum.xz * 2.4 + 31.0));
                        renk = lerp(renk, kopukRengi, halka * yakin * yakin * 0.42 * saturate(1.0 - mesafe / 3.4) * smoothstep(0.35, 0.9, mesafe));
                    }
                }

                // köpük: kıyıya yapışık şerit ve açığa doğru açılıp sönen ikinci çizgi
                float serit = _KopukGenislik * (0.65 + 0.7 * gurultu);
                half kopuk = derinlik < serit ? 1.0 : 0.0;
                float evre = frac(_Time.y * _KopukHiz + gurultu * 0.15);
                float cizgiYeri = evre * _KopukDalgaMesafe + serit;
                float cizgiKalinlik = 0.18 * (1.0 - evre) + 0.04;
                half cizgi = abs(derinlik - cizgiYeri) < cizgiKalinlik ? (1.0 - evre) : 0.0;
                kopuk = max(kopuk, cizgi * step(0.35, gurultu));
                kopuk *= gokMu ? 0.0 : 1.0;
                renk = lerp(renk, kopukRengi * lerp(0.85, 1.0, golge), kopuk);

                // kıyıda hafif saydamlık (kum altta görünür)
                half alfa = lerp(_KiyiSeffaflik, 1.0, saturate(derinlik / max(_SeffaflikDerinlik, 0.01)));
                alfa = max(alfa, kopuk);

                renk = StorkySisUygula(renk, konum);
                return half4(renk, alfa);
            }
            ENDHLSL
        }
    }
}
