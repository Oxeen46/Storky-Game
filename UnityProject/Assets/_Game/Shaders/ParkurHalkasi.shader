// Görev 8'in cevap halkaları (MatematikParkuru.cs): kendi renginde parlayan, köşeli gölgeli halka
Shader "Storky/ParkurHalkasi"
{
    Properties { [HDR] _Renk ("Renk", Color) = (1, 0.78, 0.2, 1) }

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
