// Ic mekan pencere cami: arkasinda binanin oyundaki gercek yerinden cekilmis 360 derece goruntu (kup harita).
// Bakis yonune gore orneklenir; uzak manzara gibi davranir (KARARLAR "Pencereden disarisi", Oturum 34).
// _Donus: ic sahne ile distaki bina arasindaki Y donusu (derece); goruntuyu cekerken KupHaritaCekici yazar.
Shader "Storky/PencereKupHarita"
{
    Properties
    {
        _KupHarita ("Kup harita", Cube) = "" {}
        _Donus ("Y donusu (derece)", Float) = 0
        _Renk ("Cam rengi", Color) = (0.92, 0.96, 1, 1)
        _Parlaklik ("Parlaklik", Float) = 1
        _KenarParlama ("Kenar parlamasi", Range(0, 1)) = 0.25
    }
    SubShader
    {
        Tags { "RenderType" = "Opaque" "RenderPipeline" = "UniversalPipeline" "Queue" = "Geometry" }

        HLSLINCLUDE
        #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"

        CBUFFER_START(UnityPerMaterial)
            half4 _Renk;
            float _Donus;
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
                // ic sahnedeki yon distaki dunyaya cevrilir
                float a = radians(_Donus), s = sin(a), k = cos(a);
                float3 disYon = float3(k * yon.x + s * yon.z, yon.y, -s * yon.x + k * yon.z);
                half3 renk = SAMPLE_TEXTURECUBE(_KupHarita, sampler_KupHarita, disYon).rgb * _Renk.rgb * _Parlaklik;
                // camin kenara dogru hafif parlamasi
                half f = pow(1.0h - saturate(abs(dot(normalize(c.normal), -yon))), 3.0h) * _KenarParlama;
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
