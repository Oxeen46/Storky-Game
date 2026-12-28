// Havadaki halkalar ve yol okları (MatematikParkuru.cs, HalkaYolu.cs): kendi renginde parlayan, köşeli gölgeli; _Solma noktalı saydamlıktır
Shader "Storky/ParkurHalkasi"
{
    Properties { [HDR] _Renk ("Renk", Color) = (1, 0.78, 0.2, 1) _Solma ("Solma (1 dolu)", Range(0, 1)) = 1 }

    SubShader
    {
        Tags { "RenderType" = "Opaque" "Queue" = "Geometry" "RenderPipeline" = "UniversalPipeline" }

        Pass
        {
            Tags { "LightMode" = "UniversalForward" }

            HLSLPROGRAM
            #pragma vertex Kose
            #pragma fragment Parca
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Lighting.hlsl"
            #include "StorkyAtmosfer.hlsl"

            CBUFFER_START(UnityPerMaterial)
                half4 _Renk;
                half _Solma;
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

            half4 Parca(Cikti c) : SV_Target
            {
                // Dizilimli eleme: soluk halka arkasını gösterir, saydam çizim gerekmez
                const float dizi[16] = { 0, 8, 2, 10, 12, 4, 14, 6, 3, 11, 1, 9, 15, 7, 13, 5 };
                uint2 e = uint2(c.ekran.xy) % 4;
                clip(_Solma - (dizi[e.y * 4 + e.x] + 0.5) / 16.0);
                float3 n = normalize(cross(ddy(c.dunya), ddx(c.dunya)));
                half isik = saturate(dot(n, GetMainLight().direction) * 0.5 + 0.5);
                half serit = step(0.5, frac(c.uv.x * 12.0));
                half3 renk = lerp(_Renk.rgb, half3(1, 0.98, 0.92), serit) * lerp(0.62, 1.1, isik);
                return half4(StorkySisUygula(renk, c.dunya), 1);
            }
            ENDHLSL
        }
    }
}
