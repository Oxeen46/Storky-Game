// Suyun hemen üstünde uçarken arkada kalan köpük izi (LeylekEfektleri; Safa, Oturum 45). Şerit suya yatıktır, yaşlandıkça açılır:
// iki kenarında kırık köpük çizgisi, ortasında önce sık sonra seyrek köpük. Suyun kıpırtısında kaybolmasın diye derinlikte biraz öne alınır.
Shader "Storky/SuIzi"
{
    SubShader
    {
        Tags { "RenderType" = "Transparent" "Queue" = "Transparent-5" "RenderPipeline" = "UniversalPipeline" }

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
            #include "StorkyAtmosfer.hlsl"

            struct Girdi { float4 yer : POSITION; half4 renk : COLOR; float2 uv : TEXCOORD0; };
            struct Cikti { float4 ekran : SV_POSITION; half4 renk : COLOR; float2 uv : TEXCOORD0; float3 dunya : TEXCOORD1; };

            float Karistir(float2 p) { return frac(sin(dot(p, float2(127.1, 311.7))) * 43758.5453); }
            float Gurultu(float2 p)
            {
                float2 i = floor(p), f = frac(p);
                f = f * f * (3.0 - 2.0 * f);
                return lerp(lerp(Karistir(i), Karistir(i + float2(1, 0)), f.x), lerp(Karistir(i + float2(0, 1)), Karistir(i + 1), f.x), f.y);
            }

            Cikti Kose(Girdi g)
            {
                Cikti c;
                c.dunya = TransformObjectToWorld(g.yer.xyz);
                c.ekran = TransformWorldToHClip(c.dunya);
                float4 one = TransformWorldToHClip(c.dunya + normalize(_WorldSpaceCameraPos - c.dunya) * 0.9);
                c.ekran.z = one.z / max(one.w, 1e-4) * c.ekran.w;
                c.renk = g.renk;
                c.uv = g.uv;
                return c;
            }

            half4 Parca(Cikti c) : SV_Target
            {
                half yan = abs(c.uv.y * 2.0 - 1.0);
                float ince = Gurultu(c.dunya.xz * 2.3), kaba = Gurultu(c.dunya.xz * 0.8 + 17.0);
                half kenar = smoothstep(0.66, 0.78, yan) * (1.0 - smoothstep(0.9, 1.0, yan)) * step(0.3, ince * 0.6 + kaba * 0.4);
                half orta = (1.0 - smoothstep(0.35, 0.7, yan)) * step(0.42 + 0.4 * saturate(c.uv.x * 1.5), ince);
                half alfa = saturate(max(kenar, orta * 0.75)) * c.renk.a;
                return half4(StorkySisUygula(c.renk.rgb, c.dunya), alfa);
            }
            ENDHLSL
        }
    }
}
