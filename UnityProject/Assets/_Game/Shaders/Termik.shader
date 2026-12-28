// Termiğin duvarı (Termik.cs; Safa, Oturum 51): sınırı belli olsun diye saydam bir hava sütunu çizilir.
// Kenara doğru hafifçe belirir ve tam kenarda yumuşakça söner (keskin çizgi yoktur), ortada neredeyse saydamdır; üzerinde sarmal çizerek
// yukarı akan silik rüzgâr telleri vardır. Canberk, Oturum 51: manzarayı kapatmasın, parlak ve keskin durmasın.
// Nesnenin ölçeği sütunun ölçüsüdür: x ve z yarıçap, y yükseklik (m). uv.x çevredeki yer (0-1).
Shader "Storky/Termik"
{
    Properties
    {
        _TabanRenk ("Taban rengi", Color) = (1, 0.86, 0.55, 1)
        _TepeRenk ("Tepe rengi", Color) = (1, 1, 1, 1)
        _Duvar ("Duvarın dolgunluğu", Range(0, 0.5)) = 0.02
        _Kenar ("Siluet gücü", Range(0, 1)) = 0.3
        _Tel ("Rüzgâr teli gücü", Range(0, 1)) = 0.2
        _Taban ("Taban ışığı", Range(0, 1)) = 0.1
        _Hiz ("Yükselme hızı (m/s)", Float) = 18
        _Egim ("Sarmal eğimi (tel/m)", Float) = 0.045
    }

    SubShader
    {
        Tags { "RenderType" = "Transparent" "Queue" = "Transparent+5" "RenderPipeline" = "UniversalPipeline" }

        Pass
        {
            Tags { "LightMode" = "UniversalForward" }
            Blend SrcAlpha OneMinusSrcAlpha
            ZWrite Off
            Cull Off

            HLSLPROGRAM
            #pragma target 3.5
            #pragma vertex Kose
            #pragma fragment Parca
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            #include "StorkyAtmosfer.hlsl"

            CBUFFER_START(UnityPerMaterial)
                half4 _TabanRenk;
                half4 _TepeRenk;
                half _Duvar;
                half _Kenar;
                half _Tel;
                half _Taban;
                float _Hiz;
                float _Egim;
            CBUFFER_END

            struct Girdi { float4 yer : POSITION; float3 normal : NORMAL; float2 uv : TEXCOORD0; };
            struct Cikti { float4 ekran : SV_POSITION; float3 dunya : TEXCOORD0; float3 normal : TEXCOORD1; float2 uv : TEXCOORD2; float2 olcu : TEXCOORD3; };

            Cikti Kose(Girdi g)
            {
                Cikti c;
                c.dunya = TransformObjectToWorld(g.yer.xyz);
                c.ekran = TransformWorldToHClip(c.dunya);
                c.normal = TransformObjectToWorldDir(g.normal);
                c.uv = g.uv;
                c.olcu = float2(length(unity_ObjectToWorld._m00_m10_m20), length(unity_ObjectToWorld._m01_m11_m21));
                return c;
            }

            float Karma(float2 p)
            {
                p = frac(p * float2(123.34, 456.21));
                p += dot(p, p + 45.32);
                return frac(p.x * p.y);
            }

            // Çevrede n hücre: ek yeri görünmesin diye hücreler başa döner
            float Gurultu(float2 p, float n)
            {
                float2 h = floor(p), f = p - h;
                f = f * f * (3.0 - 2.0 * f);
                float a = h.x - n * floor(h.x / n), b = h.x + 1.0 - n * floor((h.x + 1.0) / n);
                return lerp(lerp(Karma(float2(a, h.y)), Karma(float2(b, h.y)), f.x), lerp(Karma(float2(a, h.y + 1.0)), Karma(float2(b, h.y + 1.0)), f.x), f.y);
            }

            half4 Parca(Cikti c) : SV_Target
            {
                float cevre = 6.2832 * c.olcu.x, y = c.uv.y * c.olcu.y;
                float3 fark = c.dunya - _WorldSpaceCameraPos;
                float uzak = length(fark);
                float3 yon = fark / max(uzak, 0.001);

                // Siluet: yatay bakış duvara teğete yaklaştıkça belirir, tam teğette sıfıra iner. Kamera içerideyken kenar yoktur, duvar düz görünür
                float2 bakis = normalize(yon.xz + 1e-5);
                half dik = abs(dot(bakis, normalize(c.normal.xz)));
                half kenar = (1.0 - dik) * (1.0 - dik), yumusak = smoothstep(0.04, 0.78, dik);

                // Teller: geniş ve ince iki kat, farklı hızda; sarmal çizer
                float genis = max(floor(cevre / 5.0), 4.0), ince = max(floor(cevre / 1.9), 8.0);
                float z = _Time.y * _Hiz;
                half tel1 = smoothstep(0.55, 0.92, Gurultu(float2(c.uv.x * genis + y * _Egim, (y - z) / 42.0), genis));
                half tel2 = smoothstep(0.66, 0.96, Gurultu(float2(c.uv.x * ince + y * _Egim * 2.6, (y - z * 1.5) / 30.0), ince));
                tel2 *= saturate(1.2 - uzak / 600.0);
                half tel = saturate(tel1 * 0.6 + tel2 * 0.75);

                half taban = exp(-y / 7.0) + 0.35 * exp(-y / 30.0);
                half guc = _Duvar + _Kenar * kenar + _Tel * tel * (0.5 + 0.5 * kenar) + _Taban * taban;
                // Tabanda zemine, tepede havaya karışır; kenarda ve kameranın dibinde söner
                guc *= yumusak * saturate(y / 5.0 + 0.1) * (1.0 - smoothstep(0.62, 1.0, c.uv.y)) * saturate((uzak - 1.5) / 8.0);

                half3 renk = lerp(_TabanRenk.rgb, _TepeRenk.rgb, saturate(y / 70.0));
                renk = lerp(renk, renk * half3(0.42, 0.54, 0.86), _StorkyGece);
                float sis = StorkySisMiktari(c.dunya);
                renk = lerp(renk, StorkySisRengi(yon), sis * 0.8);
                return half4(renk, saturate(guc) * (1.0 - 0.55 * sis) * lerp(1.0, 0.7, _StorkyGece));
            }
            ENDHLSL
        }
    }
}
