// Storky arazi shader’ı: Dunya shader’ı + zemin dokusu (Oturum 28). Palet rengi kalır, üstüne türüne göre sade doku çarpılır.
// Arazi ve yollar kullanır. Dunya shader'ı: palet dokusu, düz gölgeli (faset) çevre, hafif kademeli güneş ışığı,
// gölge, SSAO ve Storky atmosfer sisi. Arazi, bina, ağaç ve kaya bunu kullanır.
Shader "Storky/Arazi"
{
    Properties
    {
        [MainTexture] _BaseMap ("Palet", 2D) = "white" {}
        [MainColor] _BaseColor ("Renk çarpanı", Color) = (1, 1, 1, 1)
        _Zemin ("Zemin dokuları (6 katman)", 2DArray) = "gray" {}
        _DokuBoyu ("Doku boyu (m)", Range(1, 16)) = 5
        _DokuGucu ("Doku gücü", Range(0, 1.5)) = 0.8
        _LekeGucu ("Büyük leke gücü", Range(0, 0.3)) = 0.10
        _Kademe ("Işık kademeleri", Range(2, 8)) = 4
        _KademeKarisim ("Kademe karışımı", Range(0, 1)) = 0.35
        _GolgeRengi ("Gölge rengi", Color) = (0.60, 0.64, 0.78, 1)
        _FasetGucu ("Faset belirginliği", Range(1, 5)) = 2.5
        _OrtamGucu ("Ortam ışığı gücü", Range(0, 2)) = 1
    }

    SubShader
    {
        Tags { "RenderType" = "Opaque" "RenderPipeline" = "UniversalPipeline" "Queue" = "Geometry" }

        HLSLINCLUDE
        #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"

        // Materyal değerleri (SRP Batcher için tek blok)
        CBUFFER_START(UnityPerMaterial)
            float4 _BaseMap_ST;
            half4 _BaseColor;
            half _Kademe;
            half _KademeKarisim;
            half4 _GolgeRengi;
            half _OrtamGucu;
            half _FasetGucu;
            float _DokuBoyu;
            half _DokuGucu;
            half _LekeGucu;
        CBUFFER_END

        TEXTURE2D(_BaseMap);
        SAMPLER(sampler_BaseMap);
        TEXTURE2D_ARRAY(_Zemin);
        SAMPLER(sampler_Zemin);

        // Zemin dokusu: palet satırı türü söyler (0-1 ve 12 çim, 4 toprak, 5 kum, 6 kaya ve yol)
        half3 ZeminDokusu(float2 paletUV, float3 konum, float3 n)
        {
            int satir = (int)floor((1.0 - paletUV.y) * 16.0);
            int sutun = (int)floor(paletUV.x * 16.0);
            bool dik = n.y < 0.80;
            int katman = -1;
            if (satir <= 1 || satir == 12) katman = 0;
            else if (satir == 4) katman = 1;
            else if (satir == 5) katman = 2;
            else if (satir == 6) katman = dik ? 3 : (sutun >= 6 && sutun <= 10 ? 5 : 4);

            // dik yüzde doku yandan giydirilir, uzamaz
            float3 an = abs(n);
            float2 p = konum.xz;
            if (an.y < 0.6) p = an.x > an.z ? konum.zy : konum.xy;
            float2 uv = p / _DokuBoyu * (katman == 5 ? 2.0 : 1.0);   // döşeme taşları küçük

            // türevler dallanmadan önce alınır
            float2 dx = ddx(uv), dy = ddy(uv);
            // büyük ölçekli leke: aynı doku çok büyük ve dönük okunur, tekrar göze batmaz
            float2 uvL = float2(uv.x * 0.8 - uv.y * 0.6, uv.x * 0.6 + uv.y * 0.8) * 0.043;
            float2 dxL = ddx(uvL), dyL = ddy(uvL);
            if (katman < 0) return 1.0;
            half3 d = SAMPLE_TEXTURE2D_ARRAY_GRAD(_Zemin, sampler_Zemin, uv, katman, dx, dy).rgb * 2.0 - 1.0;
            half leke = SAMPLE_TEXTURE2D_ARRAY_GRAD(_Zemin, sampler_Zemin, uvL, 3, dxL, dyL).g * 2.0 - 1.0;
            return 1.0 + d * _DokuGucu + leke * _LekeGucu * (katman == 0 ? 3.0 : 1.0);
        }
        ENDHLSL

        // Ana çizim
        Pass
        {
            Name "ForwardLit"
            Tags { "LightMode" = "UniversalForward" }

            HLSLPROGRAM
            #pragma target 4.5
            #pragma vertex Kose
            #pragma fragment Parca

            #pragma multi_compile _ _MAIN_LIGHT_SHADOWS _MAIN_LIGHT_SHADOWS_CASCADE _MAIN_LIGHT_SHADOWS_SCREEN
            #pragma multi_compile_fragment _ _SHADOWS_SOFT _SHADOWS_SOFT_LOW _SHADOWS_SOFT_MEDIUM _SHADOWS_SOFT_HIGH
            #pragma multi_compile_fragment _ _SCREEN_SPACE_OCCLUSION
            #pragma multi_compile_instancing
            #include_with_pragmas "Packages/com.unity.render-pipelines.universal/ShaderLibrary/DOTS.hlsl"
            // uzakta sadeleşme ve gizlenme noktalanarak yumuşak geçer (Oturum 41)
            #pragma multi_compile_fragment _ LOD_FADE_CROSSFADE

            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Lighting.hlsl"
            #include "StorkyAtmosfer.hlsl"
            #if defined(LOD_FADE_CROSSFADE)
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/LODCrossFade.hlsl"
            #endif

            struct Girdi
            {
                float4 positionOS : POSITION;
                float3 normalOS : NORMAL;
                float2 uv : TEXCOORD0;
                UNITY_VERTEX_INPUT_INSTANCE_ID
            };

            struct Cikti
            {
                float4 positionCS : SV_POSITION;
                // palet: üçgen rengini tek köşeden alır; uzakta sadeleşen (Mesh LOD) üçgenlerde renk boş hücreye kaymaz
                nointerpolation float2 uv : TEXCOORD0;
                float3 positionWS : TEXCOORD1;
                float3 normalWS : TEXCOORD2;
                UNITY_VERTEX_INPUT_INSTANCE_ID
                UNITY_VERTEX_OUTPUT_STEREO
            };

            Cikti Kose(Girdi g)
            {
                Cikti c = (Cikti)0;
                UNITY_SETUP_INSTANCE_ID(g);
                UNITY_TRANSFER_INSTANCE_ID(g, c);
                UNITY_INITIALIZE_VERTEX_OUTPUT_STEREO(c);
                VertexPositionInputs p = GetVertexPositionInputs(g.positionOS.xyz);
                c.positionCS = p.positionCS;
                c.positionWS = p.positionWS;
                c.normalWS = TransformObjectToWorldNormal(g.normalOS);
                c.uv = TRANSFORM_TEX(g.uv, _BaseMap);
                return c;
            }

            half4 Parca(Cikti c) : SV_Target
            {
                UNITY_SETUP_INSTANCE_ID(c);
                #if defined(LOD_FADE_CROSSFADE)
                    LODFadeCrossFade(c.positionCS);
                #endif
                half3 albedo = SAMPLE_TEXTURE2D(_BaseMap, sampler_BaseMap, c.uv).rgb * _BaseColor.rgb;
                float3 n = normalize(c.normalWS);
                albedo *= ZeminDokusu(c.uv, c.positionWS, n);

                // güneş ve gölge
                float4 golgeKoord = TransformWorldToShadowCoord(c.positionWS);
                Light gunes = GetMainLight(golgeKoord);
                // faset: yüzün yataydan sapması büyütülür; neredeyse düz arazide de üçgenler ışıkla seçilir
                // dik yüzlerde (şev, uçurum) güçlendirme söner; gölgede kalan dik yüzler kararmaz
                half fasetK = lerp(_FasetGucu, 1.0, saturate((1.0 - n.y) * 5.0));
                float3 nFaset = normalize(float3(n.x * fasetK, n.y, n.z * fasetK));
                half ndl = saturate(dot(nFaset, gunes.direction));
                // hafif kademeli geçiş: yumuşak ışık ile basamaklı ışığın karışımı
                half basamak = floor(ndl * _Kademe + 0.5) / _Kademe;
                half isik = lerp(ndl, basamak, _KademeKarisim);
                half golge = gunes.shadowAttenuation;
                half direkt = isik * golge;

                // ortam ışığı (gök rengi) ve SSAO
                half3 ortam = SampleSH(n) * _OrtamGucu;
                half ao = 1.0;
                half dogrudanAo = 1.0;
                #if defined(_SCREEN_SPACE_OCCLUSION)
                    AmbientOcclusionFactor aoFaktor = GetScreenSpaceAmbientOcclusion(GetNormalizedScreenSpaceUV(c.positionCS));
                    ao = aoFaktor.indirectAmbientOcclusion;
                    dogrudanAo = aoFaktor.directAmbientOcclusion;
                #endif

                // gölgede kalan yüzler soğuk tona kayar (sıcak ışık / soğuk gölge)
                half3 golgeTonu = lerp(_GolgeRengi.rgb, 1.0, direkt);
                half3 renk = albedo * (gunes.color * direkt * dogrudanAo + ortam * ao * golgeTonu);

                renk = StorkySisUygula(renk, c.positionWS);
                return half4(renk, 1);
            }
            ENDHLSL
        }

        // Gölge düşürme
        Pass
        {
            Name "ShadowCaster"
            Tags { "LightMode" = "ShadowCaster" }
            ZWrite On
            ZTest LEqual
            ColorMask 0

            HLSLPROGRAM
            #pragma target 4.5
            #pragma vertex Kose
            #pragma fragment Parca
            #pragma multi_compile_instancing
            #include_with_pragmas "Packages/com.unity.render-pipelines.universal/ShaderLibrary/DOTS.hlsl"
            // uzakta sadeleşme ve gizlenme noktalanarak yumuşak geçer (Oturum 41)
            #pragma multi_compile_fragment _ LOD_FADE_CROSSFADE
            #pragma multi_compile_vertex _ _CASTING_PUNCTUAL_LIGHT_SHADOW

            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Shadows.hlsl"
            #if defined(LOD_FADE_CROSSFADE)
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/LODCrossFade.hlsl"
            #endif

            float3 _LightDirection;
            float3 _LightPosition;

            struct Girdi
            {
                float4 positionOS : POSITION;
                float3 normalOS : NORMAL;
                UNITY_VERTEX_INPUT_INSTANCE_ID
            };

            struct Cikti
            {
                float4 positionCS : SV_POSITION;
                UNITY_VERTEX_INPUT_INSTANCE_ID
            };

            Cikti Kose(Girdi g)
            {
                Cikti c;
                UNITY_SETUP_INSTANCE_ID(g);
                UNITY_TRANSFER_INSTANCE_ID(g, c);
                float3 konum = TransformObjectToWorld(g.positionOS.xyz);
                float3 normal = TransformObjectToWorldNormal(g.normalOS);
                #if defined(_CASTING_PUNCTUAL_LIGHT_SHADOW)
                    float3 isikYonu = normalize(_LightPosition - konum);
                #else
                    float3 isikYonu = _LightDirection;
                #endif
                float4 cs = TransformWorldToHClip(ApplyShadowBias(konum, normal, isikYonu));
                c.positionCS = ApplyShadowClamping(cs);
                return c;
            }

            half4 Parca(Cikti c) : SV_Target
            {
                UNITY_SETUP_INSTANCE_ID(c);
                #if defined(LOD_FADE_CROSSFADE)
                    LODFadeCrossFade(c.positionCS);
                #endif
                return 0;
            }
            ENDHLSL
        }

        // Derinlik (kamera derinlik dokusu)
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
            // uzakta sadeleşme ve gizlenme noktalanarak yumuşak geçer (Oturum 41)
            #pragma multi_compile_fragment _ LOD_FADE_CROSSFADE
            #if defined(LOD_FADE_CROSSFADE)
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/LODCrossFade.hlsl"
            #endif

            struct Girdi
            {
                float4 positionOS : POSITION;
                UNITY_VERTEX_INPUT_INSTANCE_ID
            };

            struct Cikti
            {
                float4 positionCS : SV_POSITION;
                UNITY_VERTEX_INPUT_INSTANCE_ID
            };

            Cikti Kose(Girdi g)
            {
                Cikti c;
                UNITY_SETUP_INSTANCE_ID(g);
                UNITY_TRANSFER_INSTANCE_ID(g, c);
                c.positionCS = TransformObjectToHClip(g.positionOS.xyz);
                return c;
            }

            half Parca(Cikti c) : SV_Target
            {
                UNITY_SETUP_INSTANCE_ID(c);
                #if defined(LOD_FADE_CROSSFADE)
                    LODFadeCrossFade(c.positionCS);
                #endif
                return c.positionCS.z;
            }
            ENDHLSL
        }

        // Derinlik ve normal (SSAO için)
        Pass
        {
            Name "DepthNormals"
            Tags { "LightMode" = "DepthNormals" }
            ZWrite On

            HLSLPROGRAM
            #pragma target 4.5
            #pragma vertex Kose
            #pragma fragment Parca
            #pragma multi_compile_instancing
            #include_with_pragmas "Packages/com.unity.render-pipelines.universal/ShaderLibrary/DOTS.hlsl"
            // uzakta sadeleşme ve gizlenme noktalanarak yumuşak geçer (Oturum 41)
            #pragma multi_compile_fragment _ LOD_FADE_CROSSFADE
            #if defined(LOD_FADE_CROSSFADE)
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/LODCrossFade.hlsl"
            #endif

            struct Girdi
            {
                float4 positionOS : POSITION;
                float3 normalOS : NORMAL;
                UNITY_VERTEX_INPUT_INSTANCE_ID
            };

            struct Cikti
            {
                float4 positionCS : SV_POSITION;
                float3 normalWS : TEXCOORD0;
                UNITY_VERTEX_INPUT_INSTANCE_ID
            };

            Cikti Kose(Girdi g)
            {
                Cikti c;
                UNITY_SETUP_INSTANCE_ID(g);
                UNITY_TRANSFER_INSTANCE_ID(g, c);
                c.positionCS = TransformObjectToHClip(g.positionOS.xyz);
                c.normalWS = TransformObjectToWorldNormal(g.normalOS);
                return c;
            }

            half4 Parca(Cikti c) : SV_Target
            {
                UNITY_SETUP_INSTANCE_ID(c);
                #if defined(LOD_FADE_CROSSFADE)
                    LODFadeCrossFade(c.positionCS);
                #endif
                return half4(NormalizeNormalPerPixel(c.normalWS), 0);
            }
            ENDHLSL
        }
    }
}
