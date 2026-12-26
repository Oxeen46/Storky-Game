// Ic mekan pencere cami: arkasinda binanin oyundaki gercek yerinden cekilmis 360 derece goruntu (kup harita).
// Goruntuyle birlikte her yonun uzakligi da cekilir; bakis isini bu uzakliklarda yurutulup gercekten degdigi yer bulunur:
// leylek yurudukce yakindaki agac hizli, uzaktaki deniz yavas kayar, zemin duvarin dibinde baslar (Oturum 42).
// _Donus: ic sahne ile distaki bina arasindaki Y donusu (derece); goruntuyu cekerken KupHaritaCekici yazar.
Shader "Storky/PencereKupHarita"
{
    Properties
    {
        _KupHarita ("Kup harita", Cube) = "" {}
        _Uzaklik ("Uzaklik (1/m)", Cube) = "black" {}
        _Donus ("Y donusu (derece)", Float) = 0
        _CekimYuksekligi ("Cekim noktasi: dis kapinin zemininden (m)", Float) = 1
        _Kayma ("Yurudukce kayma (1: gercek olcu)", Range(0, 1)) = 1
        _DisPay ("Dis duvar ic duvardan ne kadar disarida (x, z; m)", Vector) = (0, 0, 0, 0)
        _Renk ("Cam rengi", Color) = (0.92, 0.96, 1, 1)
        _Parlaklik ("Parlaklik", Float) = 1.12
        _Pus ("Camin hafif pusu", Range(0, 0.3)) = 0.05
        _KenarParlama ("Kenar parlamasi", Range(0, 1)) = 0.25
    }
    SubShader
    {
        Tags { "RenderType" = "Opaque" "RenderPipeline" = "UniversalPipeline" "Queue" = "Geometry" }

        HLSLINCLUDE
        #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"

        CBUFFER_START(UnityPerMaterial)
            half4 _Renk;
            float4 _DisPay;
            float _Donus;
            float _CekimYuksekligi;
            float _Kayma;
            half _Pus;
            half _Parlaklik;
            half _KenarParlama;
        CBUFFER_END
        ENDHLSL

        // Gorunus
        Pass
        {
            Name "Forward"
            Tags { "LightMode" = "UniversalForward" }
            Cull Off

            HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #pragma multi_compile_instancing

            TEXTURECUBE(_KupHarita);
            SAMPLER(sampler_KupHarita);
            TEXTURECUBE(_Uzaklik);
            float _StorkyGece;          // GunSaati: 0 gunduz, 1 gece (goruntu gunduz cekildi, gece karartilir)
            float3 _StorkyIcKonum;      // ic sahnenin dunyadaki yeri (IcMekanGecisi verir; editorde 0)

            #define ADIM 56

            // Cekim noktasina gore p, goruntudeki yuzeyin ne kadar arkasinda (m); eksi: onunde
            // Komsu noktalar karistirilmaz: citle arkasindaki zeminin arasinda olmayan bir yuzey olusmasin
            float Arkada(float3 p)
            {
                float ters = SAMPLE_TEXTURECUBE_LOD(_Uzaklik, sampler_PointClamp, p, 0).r;
                return length(p) - 1.0 / max(ters, 1e-5);
            }

            // o noktasindan d yonune giden isinin degdigi yerin cekim noktasina gore yonu.
            // Adimlar goruntude esit aciyla ilerler: ince seyler atlanmaz, uzaga gereksiz adim harcanmaz.
            float3 GorulenYon(float3 o, float3 d)
            {
                float uzunluk = max(length(o), 1e-3);
                float toplam = acos(clamp(dot(o / uzunluk, d), -0.9999, 0.9999));
                float oncekiT = 0.0, onceki = Arkada(o);
                float adayT = 0.0, adayFark = 1e6;           // bir seyin arkasinda kalan isin icin yuzeye en yakin yer
                [loop] for (int i = 1; i < ADIM; i++)
                {
                    float aci = toplam * i / ADIM;
                    float t = uzunluk * sin(aci) / sin(toplam - aci);
                    float simdi = Arkada(o + d * t);
                    // yuzeye degdi; fark adimdan buyukse isin yakindaki bir seyin arkasindan geciyordur, yurumeye devam
                    if (simdi > 0.0 && simdi < t - oncekiT + 0.5)
                    {
                        if (onceki > 0.0) return o + d * t;
                        float a = oncekiT, b = t;
                        [loop] for (int j = 0; j < 6; j++)
                        {
                            float m = 0.5 * (a + b);
                            if (Arkada(o + d * m) > 0.0) b = m; else a = m;
                        }
                        return o + d * b;
                    }
                    if (simdi <= 0.0) adayFark = 1e6;
                    else if (simdi < adayFark) { adayFark = simdi; adayT = t; }
                    onceki = simdi;
                    oncekiT = t;
                }
                return o + d * (adayFark < 1e5 ? adayT : 3000.0);
            }

            struct Girdi
            {
                float4 konum : POSITION;
                float3 normal : NORMAL;
                UNITY_VERTEX_INPUT_INSTANCE_ID
            };

            struct Cikti
            {
                float4 konum : SV_POSITION;
                float3 dunya : TEXCOORD0;
                float3 normal : TEXCOORD1;
                UNITY_VERTEX_OUTPUT_STEREO
            };

            Cikti vert(Girdi g)
            {
                Cikti c;
                UNITY_SETUP_INSTANCE_ID(g);
                UNITY_INITIALIZE_VERTEX_OUTPUT_STEREO(c);
                c.dunya = TransformObjectToWorld(g.konum.xyz);
                c.konum = TransformWorldToHClip(c.dunya);
                c.normal = TransformObjectToWorldNormal(g.normal);
                return c;
            }

            half4 frag(Cikti c) : SV_Target
            {
                float3 yon = normalize(c.dunya - _WorldSpaceCameraPos);
                float3 n = normalize(c.normal);
                n *= dot(n, yon) < 0.0 ? -1.0 : 1.0;                       // disari bakan
                // ic duvardaki nokta dis duvarin yuzune tasinir (icle dis farkli buyuklukte)
                float2 kare = n.xz * n.xz;
                float pay = dot(kare, _DisPay.xy) / max(kare.x + kare.y, 1e-4);
                float3 cikis = c.dunya - _StorkyIcKonum;
                cikis.xz += normalize(n.xz + 1e-5) * pay;
                cikis.y -= _CekimYuksekligi;
                cikis -= (1.0 - _Kayma) * (_WorldSpaceCameraPos - _StorkyIcKonum - float3(0, _CekimYuksekligi, 0));
                // ic sahnedeki yon distaki dunyaya cevrilir
                float a = radians(_Donus), s = sin(a), k = cos(a);
                float3 disYon = float3(k * yon.x + s * yon.z, yon.y, -s * yon.x + k * yon.z);
                float3 disYer = float3(k * cikis.x + s * cikis.z, cikis.y, -s * cikis.x + k * cikis.z);
                float3 gorulen = GorulenYon(disYer, disYon);
                // uzaktan bakinca titremesin: ornek boyu piksel acisindan
                float en, boy;
                _KupHarita.GetDimensions(en, boy);
                float lod = max(0.0, log2(max(length(fwidth(yon)) * en * 0.5, 1e-4)));
                half3 renk = SAMPLE_TEXTURECUBE_LOD(_KupHarita, sampler_KupHarita, gorulen, lod).rgb * _Renk.rgb * _Parlaklik;
                half acik = dot(renk, half3(0.3, 0.59, 0.11));
                renk = lerp(renk, half3(0.045, 0.085, 0.22) * (0.25 + 1.1 * acik * acik), saturate(_StorkyGece));
                renk = lerp(renk, half3(0.86, 0.93, 1.0), _Pus * (1.0 - 0.9 * saturate(_StorkyGece)));
                // camin kenara dogru hafif parlamasi
                half f = pow(1.0h - saturate(abs(dot(n, yon))), 3.0h) * _KenarParlama;
                return half4(lerp(renk, half3(1, 1, 1), f), 1);
            }
            ENDHLSL
        }

        // Derinlik (SSAO ve derinlik dokusu icin)
        Pass
        {
            Name "DepthOnly"
            Tags { "LightMode" = "DepthOnly" }
            ZWrite On
            ColorMask R
            Cull Off

            HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #pragma multi_compile_instancing

            struct Girdi { float4 konum : POSITION; UNITY_VERTEX_INPUT_INSTANCE_ID };
            struct Cikti { float4 konum : SV_POSITION; UNITY_VERTEX_OUTPUT_STEREO };

            Cikti vert(Girdi g)
            {
                Cikti c;
                UNITY_SETUP_INSTANCE_ID(g);
                UNITY_INITIALIZE_VERTEX_OUTPUT_STEREO(c);
                c.konum = TransformObjectToHClip(g.konum.xyz);
                return c;
            }

            half frag(Cikti c) : SV_Target { return 0; }
            ENDHLSL
        }
    }
}
