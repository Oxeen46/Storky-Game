// Denizden kabaran dalga (DalgaTehlikesi.cs): köşeli yüzler, dipte deniz rengi, tepede köpük. uv.y: dalganın boyundaki yer (0 dip, 1 tepe).
Shader "Storky/Dalga"
{
    Properties
    {
        _DipRengi ("Dip", Color) = (0.05, 0.34, 0.52, 1)
        _GovdeRengi ("Gövde", Color) = (0.13, 0.62, 0.72, 1)
        _KopukRengi ("Köpük", Color) = (0.95, 0.99, 1, 1)
        _Kopuk ("Köpüğün başladığı yer", Range(0, 1)) = 0.72
    }

    SubShader
    {
        Tags { "RenderType" = "Opaque" "Queue" = "Geometry+10" "RenderPipeline" = "UniversalPipeline" }

        Pass
        {
            Tags { "LightMode" = "UniversalForward" }
            Cull Off

            HLSLPROGRAM
            #pragma vertex Kose
            #pragma fragment Parca
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Lighting.hlsl"
            #include "StorkyAtmosfer.hlsl"

            CBUFFER_START(UnityPerMaterial)
                half4 _DipRengi, _GovdeRengi, _KopukRengi;
                half _Kopuk;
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

            half4 Parca(Cikti c, bool on : SV_IsFrontFace) : SV_Target
            {
                float3 n = normalize(cross(ddy(c.dunya), ddx(c.dunya)));
                Light gunes = GetMainLight();
                half3 renk = lerp(_DipRengi.rgb, _GovdeRengi.rgb, saturate(c.uv.y * 1.3));
                renk *= lerp(0.72, 1.12, saturate(dot(n, gunes.direction) * 0.5 + 0.5)) * lerp(1.0, gunes.color, 0.25);
                float dis = 0.06 * sin(c.uv.x * 41.0 + _Time.y * 3.0) + 0.05 * sin(c.uv.x * 97.0 - _Time.y * 5.0);
                // tepede köpük, yüzünden aşağı süzülen çizgiler, denizle birleştiği yerde ince köpük
                float cizgi = sin(c.uv.x * 63.0 + 2.0 * sin(c.uv.x * 19.0)) * 0.5 + 0.5;
                half kopuk = step(_Kopuk + dis - 0.22 * step(0.80, cizgi), c.uv.y);
                kopuk = max(kopuk, step(c.dunya.y, 0.28 + dis * 3.0));
                half3 kopukRengi = _KopukRengi.rgb * lerp(half3(1, 1, 1), half3(0.55, 0.66, 0.95), _StorkyGece);
                renk = lerp(renk, renk * half3(0.20, 0.32, 0.55), _StorkyGece);
                renk = lerp(renk, kopukRengi, kopuk);
                return half4(StorkySisUygula(renk, c.dunya), 1);
            }
            ENDHLSL
        }
    }
}
