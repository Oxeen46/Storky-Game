// Avcı projektörünün ışık hüzmesi (AvciHatti.cs): yarı saydam koni. uv.y: tekneden uzaklık (0 lamba, 1 uç).
Shader "Storky/Projektor"
{
    Properties
    {
        [HDR] _Renk ("Renk", Color) = (1, 0.93, 0.66, 1)
        _Guc ("Güç", Range(0, 1)) = 0.5
        _Uyari ("Uyarı (0 sakin, 1 yakaladı)", Range(0, 1)) = 0
    }

    SubShader
    {
        Tags { "RenderType" = "Transparent" "Queue" = "Transparent+10" "RenderPipeline" = "UniversalPipeline" }

        Pass
        {
            Tags { "LightMode" = "UniversalForward" }
            Blend One One
            ZWrite Off
            Cull Off

            HLSLPROGRAM
            #pragma vertex Kose
            #pragma fragment Parca
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"

            CBUFFER_START(UnityPerMaterial)
                half4 _Renk;
                half _Guc, _Uyari;
            CBUFFER_END

            struct Girdi { float4 yer : POSITION; float3 normal : NORMAL; float2 uv : TEXCOORD0; };
            struct Cikti { float4 ekran : SV_POSITION; float3 dunya : TEXCOORD0; float3 normal : TEXCOORD1; float2 uv : TEXCOORD2; };

            Cikti Kose(Girdi g)
            {
                Cikti c;
                c.dunya = TransformObjectToWorld(g.yer.xyz);
                c.ekran = TransformWorldToHClip(c.dunya);
                c.normal = TransformObjectToWorldNormal(g.normal);
                c.uv = g.uv;
                return c;
            }

            half4 Parca(Cikti c) : SV_Target
            {
                // Kenarları yumuşak, dibi parlak, ucu sönük; içinde toz gibi yavaş çizgiler
                half yuz = abs(dot(normalize(c.normal), normalize(_WorldSpaceCameraPos - c.dunya)));
                half boyu = pow(saturate(1.0 - c.uv.y), 0.8) * 0.85 + 0.15 * step(c.uv.y, 0.98);
                half toz = 0.86 + 0.14 * sin(c.uv.y * 34.0 - _Time.y * 1.4 + sin(c.uv.x * 12.566) * 2.0);
                half yakin = saturate((distance(c.dunya, _WorldSpaceCameraPos) - 2.0) / 10.0);
                half3 renk = lerp(_Renk.rgb, half3(1.6, 0.32, 0.16), _Uyari);
                return half4(renk * pow(yuz, 1.6) * boyu * toz * yakin * _Guc * lerp(0.55, 1.0, _Uyari), 1);
            }
            ENDHLSL
        }
    }
}
