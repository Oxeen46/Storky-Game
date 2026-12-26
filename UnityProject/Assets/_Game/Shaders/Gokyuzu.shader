// Storky gökyüzü (skybox): ufuktan tepeye renk geçişi, güneş tarafında sıcak parıltı ve yumuşak güneş diski.
// Renkler sahnedeki Atmosfer bileşeninden gelir; sis aynı renkleri kullandığı için adalar göğe karışır.
Shader "Storky/Gokyuzu"
{
    Properties
    {
        _GunesBoyu ("Güneş diski boyu", Range(0.001, 0.1)) = 0.028
        _GunesHalesi ("Güneş halesi", Range(0, 2)) = 0.6
        _GunesRengi ("Güneş rengi", Color) = (1, 0.96, 0.85, 1)
    }

    SubShader
    {
        Tags { "Queue" = "Background" "RenderType" = "Background" "PreviewType" = "Skybox" "RenderPipeline" = "UniversalPipeline" }
        Cull Off
        ZWrite Off

        Pass
        {
            HLSLPROGRAM
            #pragma vertex Kose
            #pragma fragment Parca
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            #include "StorkyAtmosfer.hlsl"

            CBUFFER_START(UnityPerMaterial)
                half _GunesBoyu;
                half _GunesHalesi;
                half4 _GunesRengi;
            CBUFFER_END

            struct Girdi
            {
                float4 positionOS : POSITION;
                UNITY_VERTEX_INPUT_INSTANCE_ID
            };

            struct Cikti
            {
                float4 positionCS : SV_POSITION;
                float3 yon : TEXCOORD0;
                UNITY_VERTEX_OUTPUT_STEREO
            };

            Cikti Kose(Girdi g)
            {
                Cikti c;
                UNITY_SETUP_INSTANCE_ID(g);
                UNITY_INITIALIZE_VERTEX_OUTPUT_STEREO(c);
                c.positionCS = TransformObjectToHClip(g.positionOS.xyz);
                c.yon = g.positionOS.xyz;
                return c;
            }

            half4 Parca(Cikti c) : SV_Target
            {
                float3 yon = normalize(c.yon);
                half3 renk = StorkyGokRengi(yon);

                // güneş diski ve halesi
                float3 gunesYonu = normalize(_StorkyGunesYonu.xyz);
                float aci = saturate(dot(yon, gunesYonu));
                float disk = smoothstep(1.0 - _GunesBoyu * _GunesBoyu * 0.5, 1.0 - _GunesBoyu * _GunesBoyu * 0.3, aci);
                float hale = pow(aci, 600.0) * _GunesHalesi + pow(aci, 60.0) * _GunesHalesi * 0.25;
                // Gece güneşin yerinde ay durur; şafakta yıldız yoktur
                renk += _GunesRengi.rgb * (disk * 3.0 + hale) * saturate(1.0 - _StorkyGece * 1.6);
                if (_StorkyGece > 0.5) renk += StorkyGeceGogu(yon, gunesYonu) * _StorkyGece;

                return half4(renk, 1);
            }
            ENDHLSL
        }
    }
}
