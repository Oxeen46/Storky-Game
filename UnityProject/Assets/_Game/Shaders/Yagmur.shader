// Fırtınanın yağmuru (Firtina.cs): kameranın çevresinde ince çizgiler. Köşeler damlanın ortasındadır; uv.x yana, uv.y uzunluğa açar.
Shader "Storky/Yagmur"
{
    Properties
    {
        _Renk ("Renk", Color) = (0.72, 0.80, 0.95, 0.30)
        _Hiz ("Düşüş hızı (m/s)", Float) = 34
        _Boy ("Çizgi boyu (m)", Float) = 1.1
        _En ("Çizgi eni (m)", Float) = 0.012
        _Egim ("Rüzgârın eğimi", Vector) = (0.22, 0, 0.08, 0)
    }

    SubShader
    {
        Tags { "RenderType" = "Transparent" "Queue" = "Transparent+20" "RenderPipeline" = "UniversalPipeline" }

        Pass
        {
            Tags { "LightMode" = "UniversalForward" }
            Blend SrcAlpha OneMinusSrcAlpha
            ZWrite Off
            Cull Off

            HLSLPROGRAM
            #pragma vertex Kose
            #pragma fragment Parca
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"

            CBUFFER_START(UnityPerMaterial)
                half4 _Renk;
                float _Hiz, _Boy, _En;
                float4 _Egim;
            CBUFFER_END

            struct Girdi { float4 yer : POSITION; float2 uv : TEXCOORD0; };
            struct Cikti { float4 ekran : SV_POSITION; half a : TEXCOORD0; };

            Cikti Kose(Girdi g)
            {
                Cikti c;
                // Kutu kamerayla taşınır ama damlalar dünyada durur: yer, kutu boyunca sarılır
                float3 kutu = float3(44, 28, 44), yon = normalize(float3(_Egim.x, -1, _Egim.z));
                float3 dunya = g.yer.xyz + yon * (_Time.y * _Hiz);
                float3 p = frac((dunya - _WorldSpaceCameraPos) / kutu + 0.5) * kutu - kutu * 0.5;
                float3 yan = normalize(cross(yon, p + float3(0, 0, 0.001)));
                float uzak = length(p);
                p += yan * (g.uv.x * _En * (1 + uzak * 0.06)) - yon * (g.uv.y * _Boy);
                c.ekran = TransformWorldToHClip(p + _WorldSpaceCameraPos);
                c.a = saturate((uzak - 1.2) / 2.0) * saturate((22 - uzak) / 8.0) * (1 - g.uv.y * 0.8);
                return c;
            }

            half4 Parca(Cikti c) : SV_Target { return half4(_Renk.rgb, _Renk.a * c.a); }
            ENDHLSL
        }
    }
}
