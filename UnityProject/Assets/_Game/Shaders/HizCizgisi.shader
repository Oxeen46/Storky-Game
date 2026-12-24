// Çok hızlıyken (35 m/s ve üstü) ekranın kenarlarında yanıp sönerek dışarı akan hız çizgileri (LeylekEfektleri; Safa, Oturum 45).
// Köşeler doğrudan ekran konumudur; ortası boş bir çerçeve çizilir, oyun alanı açık kalır.
Shader "Storky/HizCizgisi"
{
    Properties
    {
        _Guc ("Güç", Range(0, 1)) = 0
        _Merkez ("Merkez (ekran, 0-1)", Vector) = (0.5, 0.5, 0, 0)
        _Renk ("Renk", Color) = (1, 1, 1, 0.5)
    }

    SubShader
    {
        Tags { "RenderType" = "Transparent" "Queue" = "Transparent+400" "RenderPipeline" = "UniversalPipeline" }

        Pass
        {
            Tags { "LightMode" = "UniversalForward" }
            Blend SrcAlpha OneMinusSrcAlpha
            ZWrite Off
            ZTest Always
            Cull Off

            HLSLPROGRAM
            #pragma vertex Kose
            #pragma fragment Parca
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"

            CBUFFER_START(UnityPerMaterial)
                half _Guc;
                float4 _Merkez;
                half4 _Renk;
            CBUFFER_END

            float4 Kose(float4 yer : POSITION) : SV_POSITION { return float4(yer.xy, 0.5, 1.0); }

            float Karistir(float2 p) { return frac(sin(dot(p, float2(127.1, 311.7))) * 43758.5453); }

            // Bir çizgi katmanı: çember dilimlere bölünür, her dilimde ara sıra bir çizgi içten dışa geçer
            half Katman(float aci, float uzak, float adet, float hiz, float tohum)
            {
                float dilim = aci * adet, sira = floor(dilim);
                float r = Karistir(float2(sira, tohum));
                float zaman = _Time.y * hiz * (0.7 + 0.6 * r) + r * 17.0;
                float tur = floor(zaman), evre = frac(zaman);
                float sans = Karistir(float2(sira + tur * 7.3, tohum + 3.1));
                if (sans > 0.22 + 0.3 * _Guc) return 0.0;
                float yan = abs(frac(dilim) - 0.5) * 2.0;
                float bas = lerp(0.62, 1.9, evre), boy = 0.35 + 0.35 * r;
                half uzun = smoothstep(bas - boy, bas - boy * 0.3, uzak) * (1.0 - smoothstep(bas - boy * 0.12, bas, uzak));
                half kalin = 1.0 - smoothstep(0.1, 0.55, yan);
                return uzun * kalin * (0.55 + 0.45 * r);
            }

            half4 Parca(float4 ekran : SV_POSITION) : SV_Target
            {
                float2 p = GetNormalizedScreenSpaceUV(ekran) - _Merkez.xy;
                float2 oranli = float2(p.x * _ScreenParams.x / _ScreenParams.y, p.y);
                float aci = atan2(oranli.y, oranli.x) / 6.2831853 + 0.5;
                // uzaklık ekranın dikdörtgenine uyar: kenarın her yerinde 1
                float2 k = abs(p) / max(max(_Merkez.xy, 1.0 - _Merkez.xy), 0.01);
                float uzak = lerp(max(k.x, k.y), length(k), 0.45);
                half ak = Katman(aci, uzak, 110.0, 2.6, 1.0), mavi = Katman(aci, uzak, 170.0, 3.7, 9.0) * 0.75;
                half cizgi = max(ak, mavi);
                // ikinci katman gök mavisidir: beyaz çizgi açık gökte kaybolur
                half3 renk = lerp(_Renk.rgb, half3(0.42, 0.66, 0.90), mavi > ak ? 1.0 : 0.0);
                half kenar = smoothstep(0.55, 1.05, uzak);
                return half4(renk, _Renk.a * _Guc * cizgi * kenar);
            }
            ENDHLSL
        }
    }
}
