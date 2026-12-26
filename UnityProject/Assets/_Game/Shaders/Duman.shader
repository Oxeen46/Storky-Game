// Baca dumanı (BacaDumani): Bulut shader'ının aynısı; ek olarak köşe renginin saydamlığı azaldıkça göğün rengine karışır.
// Gölge düşürmez, gölge almaz. Storky atmosfer sisi uygulanır.
Shader "Storky/Duman"
{
    Properties
    {
        _AydinlikRenk ("Aydınlık yüz", Color) = (1, 0.98, 0.94, 1)
        _GolgeRenk ("Gölgeli yüz", Color) = (0.74, 0.82, 0.93, 1)
        _AltRenk ("Alt yüz", Color) = (0.80, 0.86, 0.95, 1)
        _Sarma ("Işık sarması", Range(0, 1)) = 0.35
        _SisAzaltma ("Sisi azalt", Range(0, 1)) = 0.35
    }

    SubShader
    {
        Tags { "RenderType" = "Opaque" "Queue" = "Geometry+10" "RenderPipeline" = "UniversalPipeline" }

        HLSLINCLUDE
        #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"

        CBUFFER_START(UnityPerMaterial)
            half4 _AydinlikRenk;
            half4 _GolgeRenk;
            half4 _AltRenk;
            half _Sarma;
            half _SisAzaltma;
        CBUFFER_END
        ENDHLSL

        Pass
        {
            Name "ForwardLit"
            Tags { "LightMode" = "UniversalForward" }

            HLSLPROGRAM
            #pragma target 4.5
            #pragma vertex Kose
            #pragma fragment Parca
            #pragma multi_compile_instancing
            #include_with_pragmas "Packages/com.unity.render-pipelines.universal/ShaderLibrary/DOTS.hlsl"
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Lighting.hlsl"
            #include "StorkyAtmosfer.hlsl"

            struct Girdi
            {
                float4 positionOS : POSITION;
                half4 renk : COLOR;
                UNITY_VERTEX_INPUT_INSTANCE_ID
            };

            struct Cikti
            {
                float4 positionCS : SV_POSITION;
                float3 positionWS : TEXCOORD0;
                half yogunluk : TEXCOORD1;
                UNITY_VERTEX_INPUT_INSTANCE_ID
                UNITY_VERTEX_OUTPUT_STEREO
            };

            Cikti Kose(Girdi g)
            {
                Cikti c = (Cikti)0;
                UNITY_SETUP_INSTANCE_ID(g);
                UNITY_TRANSFER_INSTANCE_ID(g, c);
                UNITY_INITIALIZE_VERTEX_OUTPUT_STEREO(c);
                c.positionWS = TransformObjectToWorld(g.positionOS.xyz);
                c.positionCS = TransformWorldToHClip(c.positionWS);
                c.yogunluk = g.renk.a;
                return c;
            }

            half4 Parca(Cikti c) : SV_Target
            {
                UNITY_SETUP_INSTANCE_ID(c);
                float3 n = normalize(cross(ddy(c.positionWS), ddx(c.positionWS)));
                Light gunes = GetMainLight();
                half isik = saturate((dot(n, gunes.direction) + _Sarma) / (1.0 + _Sarma));
                half3 renk = lerp(_GolgeRenk.rgb, _AydinlikRenk.rgb, isik);
                renk = lerp(renk, _AltRenk.rgb, saturate(-n.y) * 0.6);
                renk *= lerp(1.0, gunes.color, 0.3);
                renk = lerp(renk, renk * half3(0.26, 0.36, 0.60), _StorkyGece);     // gece: ay ışığında

                // dağılma, sonra sis; bulutlar uzakta da okunsun: sis biraz azaltılır
                float3 yon = normalize(c.positionWS - _WorldSpaceCameraPos);
                renk = lerp(StorkyGokRengi(yon), renk, c.yogunluk);
                float sis = StorkySisMiktari(c.positionWS) * (1.0 - _SisAzaltma);
                renk = lerp(renk, StorkySisRengi(yon), sis);
                return half4(renk, 1);
            }
            ENDHLSL
        }

        Pass
        {
            Name "DepthOnly"
            Tags { "LightMode" = "DepthOnly" }
            ZWrite On
            ColorMask R

            HLSLPROGRAM
            #pragma target 4.5
            #pragma vertex Kose
            #pragma fragment Parca
            #pragma multi_compile_instancing
            #include_with_pragmas "Packages/com.unity.render-pipelines.universal/ShaderLibrary/DOTS.hlsl"

            struct Girdi
            {
                float4 positionOS : POSITION;
                UNITY_VERTEX_INPUT_INSTANCE_ID
            };

            float4 Kose(Girdi g) : SV_POSITION
            {
                UNITY_SETUP_INSTANCE_ID(g);
                return TransformObjectToHClip(g.positionOS.xyz);
            }

            half Parca(float4 p : SV_POSITION) : SV_Target { return p.z; }
            ENDHLSL
        }
    }
}
