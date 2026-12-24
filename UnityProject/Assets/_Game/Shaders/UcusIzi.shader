// Uçarken kanat uçlarında kalan hava izi (LeylekEfektleri; Safa, Oturum 45): kenarları yumuşak, kuyruğu tel tel dağılan saydam şerit.
// Güç (_Guc) hızla artar; kameraya çok yakın yeri söner ki ekranı kapatmasın.
Shader "Storky/UcusIzi"
{
    Properties
    {
        _Guc ("Güç", Range(0, 1)) = 1
    }

    SubShader
    {
        Tags { "RenderType" = "Transparent" "Queue" = "Transparent+10" "RenderPipeline" = "UniversalPipeline" }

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
                half _Guc;
            CBUFFER_END

            struct Girdi { float4 yer : POSITION; half4 renk : COLOR; float2 uv : TEXCOORD0; };
            struct Cikti { float4 ekran : SV_POSITION; half4 renk : COLOR; float2 uv : TEXCOORD0; float3 dunya : TEXCOORD1; };

            Cikti Kose(Girdi g)
            {
                Cikti c;
                c.dunya = TransformObjectToWorld(g.yer.xyz);
                c.ekran = TransformWorldToHClip(c.dunya);
                c.renk = g.renk;
                c.uv = g.uv;
                return c;
            }

            half4 Parca(Cikti c) : SV_Target
            {
                half yan = abs(c.uv.y * 2.0 - 1.0);
                half yumusak = 1.0 - yan * yan;
                yumusak *= yumusak;
                // yaşlandıkça enine ince tellere ayrılır
                half tel = 0.62 + 0.38 * sin(c.uv.y * 19.0 + sin(dot(c.dunya, float3(0.31, 0.47, 0.27))) * 2.2);
                yumusak *= lerp(1.0, tel, saturate(c.uv.x * 1.6));
                half yakin = saturate((distance(c.dunya, _WorldSpaceCameraPos) - 1.0) / 2.5);
                return half4(c.renk.rgb, c.renk.a * yumusak * yakin * _Guc);
            }
            ENDHLSL
        }
    }
}
