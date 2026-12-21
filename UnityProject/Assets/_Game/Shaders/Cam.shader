// Saydam cam (ofisin salona bakan cami gibi arkasi gorunen camlar). Ortasi neredeyse saydam,
// kenara dogru bakinca daha gorunur ve parlak (Oturum 34).
Shader "Storky/Cam"
{
    Properties
    {
        _Renk ("Renk", Color) = (0.78, 0.9, 0.96, 1)
        _Saydamlik ("Dik bakista gorunurluk", Range(0, 1)) = 0.08
        _KenarGorunurluk ("Kenarda gorunurluk", Range(0, 1)) = 0.4
    }
    SubShader
    {
        Tags { "RenderType" = "Transparent" "RenderPipeline" = "UniversalPipeline" "Queue" = "Transparent" }

        Pass
        {
            Name "Forward"
            Tags { "LightMode" = "UniversalForward" }
            Blend SrcAlpha OneMinusSrcAlpha
            ZWrite Off
            Cull Off

            HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #pragma multi_compile_instancing
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"

            CBUFFER_START(UnityPerMaterial)
                half4 _Renk;
                half _Saydamlik;
                half _KenarGorunurluk;
            CBUFFER_END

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
                float3 yon = normalize(_WorldSpaceCameraPos - c.dunya);
                half f = pow(1.0h - saturate(abs(dot(normalize(c.normal), yon))), 3.0h);
                half a = lerp(_Saydamlik, _KenarGorunurluk, f);
                return half4(lerp(_Renk.rgb, half3(1, 1, 1), f * 0.5h), a);
            }
            ENDHLSL
        }
    }
}
