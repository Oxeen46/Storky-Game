// Storky dünya shader'ı: palet dokusu, düz gölgeli (faset) çevre, hafif kademeli güneş ışığı,
// gölge, SSAO ve Storky atmosfer sisi. Arazi, bina, ağaç ve kaya bunu kullanır.
Shader "Storky/Dunya"
{
    Properties
    {
        [MainTexture] _BaseMap ("Palet", 2D) = "white" {}
        [MainColor] _BaseColor ("Renk çarpanı", Color) = (1, 1, 1, 1)
        _Kademe ("Işık kademeleri", Range(2, 8)) = 4
        _KademeKarisim ("Kademe karışımı", Range(0, 1)) = 0.35
        _GolgeRengi ("Gölge rengi", Color) = (0.60, 0.64, 0.78, 1)
        _FasetGucu ("Faset belirginliği", Range(1, 5)) = 2.5
        _OrtamGucu ("Ortam ışığı gücü", Range(0, 2)) = 1
        [Toggle(_IC_MEKAN)] _IcMekan ("İç mekân (lamba ışığı, sis yok)", Float) = 0
        [Toggle(_DALGA)] _Dalga ("Bez: rüzgârda dalgalanır", Float) = 0
        [Toggle(_ASILI)] _Asili ("İpe asılı bez: aşağı kısmı sallanır", Float) = 0
        [Toggle(_BITKI)] _Bitki ("Bitki: rüzgârda çok hafif sallanır", Float) = 0
        [Toggle(_AKAN_SU)] _AkanSu ("Çeşme suyu: ortadan dışa ve aşağı akar", Float) = 0
        _SuSiklik ("Çeşme suyu çizgi sıklığı (küçük kurnada büyük)", Float) = 1
        [Toggle(_BANT)] _Bant ("Taşıma bandı: çizgiler UV (metre) boyunca kayar", Float) = 0
        _BantRenk1 ("Bant rengi 1", Color) = (0.13, 0.14, 0.16, 1)
        _BantRenk2 ("Bant rengi 2", Color) = (0.22, 0.23, 0.27, 1)
        _BantHiz ("Bant hızı (m/sn)", Float) = 0.45
        _BantBoy ("İki çizginin boyu (m)", Float) = 0.5
        [Toggle(_SOLMA)] _SolmaAcik ("Solan karakter (yalnız KarakterSolan)", Float) = 0
        _Solma ("Solma (0 görünür, 1 yok)", Range(0, 1)) = 0
        _Parlama ("Beyaz parlama (projektörde Storky)", Range(0, 1)) = 0
        _GeceIsigi ("Gece pencere ve lamba ışığı (karakterde 0)", Range(0, 1)) = 1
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
            half _IcMekan;
            half _Dalga;
            half _Asili;
            half _Bitki;
            half _AkanSu;
            half _SuSiklik;
            half _Bant;
            half _BantHiz;
            half _BantBoy;
            half4 _BantRenk1;
            half4 _BantRenk2;
            half _SolmaAcik;
            half _Solma;
            half _GeceIsigi;
            half _Parlama;
        CBUFFER_END

        TEXTURE2D(_BaseMap);
        SAMPLER(sampler_BaseMap);

        // _SOLMA (Oturum 46): kapıya giren kişi nokta nokta kaybolur. Ayrı materyaldedir; öbür çizimlere yük bindirmez
        void Sol(float4 ekran)
        {
            #if defined(_SOLMA)
                clip(InterleavedGradientNoise(ekran.xy, 0) - _Solma);
            #endif
        }

        // Rüzgâr: nesnenin yerine göre faz değişir, yan yana duranlar aynı anda sallanmaz.
        // _DALGA (Oturum 37): bayrak. Kumaş parçasının pivotu direktedir; uzaklaştıkça genlik büyür, dalga direkten uca yürür.
        // _ASILI (Oturum 44): ipe asılı çamaşır ve süs. İpten uzaklık (0-0,8 m) palet hücresinin içindeki dikey yerdedir (MakineParca.py).
        // _BITKI (Oturum 44): ağaç, çalı, çiçek. Kökü durur, yükseldikçe birkaç santim sallanır; 75 m'den uzakta durur.
        float3 Ruzgar(float3 os, float2 uv)
        {
            #if defined(_DALGA) || defined(_ASILI) || defined(_BITKI)
                float3 k = TransformObjectToWorld(float3(0, 0, 0));
            #endif
            #if defined(_DALGA)
                float t = _Time.y * 4.2 + (k.x + k.z) * 0.7;
                float u = abs(os.x);
                os.z += u * (0.105 * sin(u * 4.4 - t) + 0.045 * sin(u * 7.1 - t * 1.63 + os.y * 1.7) + 0.05 * sin(t * 0.21));
                os.y -= u * u * 0.03;
            #elif defined(_ASILI)
                float u = saturate((frac((1.0 - uv.y) * 16.0) - 0.1) / 0.8) * 0.8;
                float t = _Time.y * 2.3 + (k.x + k.z) * 0.7 + os.x * 0.9;
                float sapma = u * (0.16 + 0.17 * sin(t - u * 1.6) + 0.07 * sin(t * 2.3 - u * 5.0 + os.x * 4.0));
                os.z += sapma;
                os.y += sapma * sapma * 0.6;
            #elif defined(_BITKI)
                float guc = saturate((75.0 - distance(k, _WorldSpaceCameraPos)) / 30.0) * max(0.0, os.y);
                float t = _Time.y * 1.15 + k.x * 0.11 + k.z * 0.17;
                float egilme = 0.014 * guc / (1.0 + 0.06 * guc);
                os.x += egilme * (sin(t) + 0.35 * sin(t * 2.7 + os.z * 1.3 + os.y));
                os.z += egilme * (0.7 * sin(t * 0.83 + 1.3) + 0.35 * sin(t * 2.3 + os.x * 1.5 - os.y));
            #endif
            return os;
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
            // iç mekân: nokta ışıklar yalnızca IcMekan materyalinde hesaplanır (Oturum 32)
            #pragma shader_feature_local_fragment _IC_MEKAN
            #pragma shader_feature_local_fragment _ _AKAN_SU _BANT
            #pragma multi_compile_fragment _ _CLUSTER_LIGHT_LOOP
            #pragma multi_compile_instancing
            #pragma shader_feature_local_fragment _SOLMA
            #pragma shader_feature_local_vertex _ _DALGA _ASILI _BITKI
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
                // aynı uv, yüzey boyunca akar: cam hücrelerinde panelin içindeki yeri verir (CamUv.cs)
                float2 uvYuzey : TEXCOORD3;
                UNITY_VERTEX_INPUT_INSTANCE_ID
                UNITY_VERTEX_OUTPUT_STEREO
            };

            // Cam (palet satır 11, sütun 13-15): üstü koyu, altı açık; çapraz iki hafif parıltı ve yandan bakınca
            // ufuk rengine yaklaşma. Gerçek yansıma ve saydamlık yok. Yalnızca dış mekânda (Oturum 37).
            half3 CamRengi(half3 albedo, float2 uv, float2 uvYuzey, float3 n, float3 konumWS)
            {
                float2 hucre = floor(float2(uv.x, 1.0 - uv.y) * 16.0);
                if (hucre.y != 11.0 || hucre.x < 13.0) return albedo;
                float2 yer = saturate((frac(uvYuzey * 16.0) - 0.1) / 0.8);   // x: sol-sağ, y: alt-üst (0..1)
                half3 cam = lerp(half3(0.30, 0.46, 0.54), half3(0.055, 0.105, 0.165), smoothstep(0.0, 1.0, yer.y));
                half capraz = yer.x * 0.62 + yer.y;
                half parilti = smoothstep(0.80, 0.86, capraz) * smoothstep(1.06, 1.00, capraz)
                             + 0.55 * smoothstep(1.13, 1.16, capraz) * smoothstep(1.25, 1.22, capraz);
                cam += parilti * half3(0.05, 0.065, 0.075);
                half yan = 1.0 - saturate(dot(n, normalize(_WorldSpaceCameraPos - konumWS)));
                return lerp(cam, half3(0.50, 0.64, 0.72), 0.55 * yan * yan * yan);
            }

            // Gece ışığı (GunSaati): cam hücresi evden eve değişen sıcak ışıkla yanar, "Parlayan ışık" satırı (14) kendi rengiyle parlar.
            // Dönen değer: rgb ışık, a yüzeyin renginin yerini ne kadar aldığı.
            half4 GeceIsigi(half3 albedo, float2 uv, float2 uvYuzey, float3 kok)
            {
                float2 hucre = floor(float2(uv.x, 1.0 - uv.y) * 16.0);
                half guc = _StorkyGece * _GeceIsigi;
                if (hucre.y == 14.0 && hucre.x < 12.0) return half4(albedo * 1.9, guc);
                if (hucre.y != 11.0 || hucre.x < 13.0) return 0;
                float ev = frac(sin(dot(floor(kok.xz), float2(12.9898, 78.233))) * 43758.5453);
                if (ev < 0.30) return 0;
                half2 yer = saturate((frac(uvYuzey * 16.0) - 0.1) / 0.8);
                half ic = 1.0 - 0.45 * smoothstep(0.2, 0.75, length((yer - half2(0.5, 0.55)) * half2(1.0, 0.8)));
                return half4(lerp(half3(1.0, 0.52, 0.18), half3(1.0, 0.74, 0.36), frac(ev * 7.7)) * 1.35 * ic, guc);
            }

            // Çeşme suyu (KARARLAR "Meydan çeşmesi"): parçanın pivotu çeşmenin ortasıdır. Açık renkli çizgiler havuzda
            // ortadan dışa halka halka, dökülen suda aşağı doğru akar.
            half3 AkanSuRengi(half3 albedo, float3 os, float3 n)
            {
                float r = length(os.xz), aci = atan2(os.x, os.z);
                half dik = smoothstep(0.75, 0.45, n.y);
                float yol = (r * 5.0 - os.y * 5.5) * _SuSiklik - _Time.y * 5.0;
                float dalgali = yol + 0.7 * sin(aci * 5.0 + _Time.y * 0.6) + 0.4 * sin(aci * 11.0 - _Time.y * 0.9);
                half serit = smoothstep(0.55, 0.95, sin(dalgali));
                half parca = saturate(0.6 + 0.7 * sin(aci * 7.0 + floor(dalgali / 6.2832) * 2.4));   // halka kesik kesik
                half beyazlik = serit * parca * lerp(0.38, 0.8, dik);
                return lerp(albedo, half3(0.80, 0.95, 0.97), beyazlik);
            }

            Cikti Kose(Girdi g)
            {
                Cikti c = (Cikti)0;
                UNITY_SETUP_INSTANCE_ID(g);
                UNITY_TRANSFER_INSTANCE_ID(g, c);
                UNITY_INITIALIZE_VERTEX_OUTPUT_STEREO(c);
                VertexPositionInputs p = GetVertexPositionInputs(Ruzgar(g.positionOS.xyz, g.uv));
                c.positionCS = p.positionCS;
                c.positionWS = p.positionWS;
                c.normalWS = TransformObjectToWorldNormal(g.normalOS);
                c.uv = TRANSFORM_TEX(g.uv, _BaseMap);
                c.uvYuzey = g.uv;
                return c;
            }

            half4 Parca(Cikti c) : SV_Target
            {
                UNITY_SETUP_INSTANCE_ID(c);
                #if defined(LOD_FADE_CROSSFADE)
                    LODFadeCrossFade(c.positionCS);
                #endif
                Sol(c.positionCS);
                half3 albedo = SAMPLE_TEXTURE2D(_BaseMap, sampler_BaseMap, c.uv).rgb * _BaseColor.rgb;
                float3 n = normalize(c.normalWS);
                #if !defined(_IC_MEKAN)
                    albedo = CamRengi(albedo, c.uv, c.uvYuzey, n, c.positionWS);
                #endif
                #if defined(_AKAN_SU)
                    albedo = AkanSuRengi(albedo, TransformWorldToObject(c.positionWS), n);
                #endif
                // Taşıma bandı (Oturum 44): uv.x bant boyunca metredir; BantYuku aynı hızla taşır
                #if defined(_BANT)
                    albedo = frac((c.uvYuzey.x - _Time.y * _BantHiz) / _BantBoy) < 0.5 ? _BantRenk1.rgb : _BantRenk2.rgb;
                #endif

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

                #if defined(_IC_MEKAN)
                    half3 lamba = 0;
                    InputData inputData = (InputData)0;
                    inputData.positionWS = c.positionWS;
                    inputData.normalizedScreenSpaceUV = GetNormalizedScreenSpaceUV(c.positionCS);
                    uint isikSayisi = GetAdditionalLightsCount();
                    LIGHT_LOOP_BEGIN(isikSayisi)
                        Light ek = GetAdditionalLight(lightIndex, c.positionWS);
                        lamba += ek.color * (ek.distanceAttenuation * saturate(dot(n, ek.direction)));
                    LIGHT_LOOP_END
                    renk += albedo * lamba * ao;
                #else
                    if (_StorkyGece > 0.0)
                    {
                        half4 gece = GeceIsigi(albedo, c.uv, c.uvYuzey, TransformObjectToWorld(float3(0, 0, 0)));
                        renk += albedo * StorkyLambalar(c.positionWS, n) * _StorkyGece;
                        renk = lerp(renk, gece.rgb, gece.a);
                    }
                    renk = lerp(renk, half3(1.35, 1.35, 1.25), _Parlama);
                    renk = StorkySisUygula(renk, c.positionWS);
                #endif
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
            #pragma shader_feature_local_fragment _SOLMA
            #pragma shader_feature_local_vertex _ _DALGA _ASILI _BITKI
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
                float2 uv : TEXCOORD0;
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
                float3 konum = TransformObjectToWorld(Ruzgar(g.positionOS.xyz, g.uv));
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
                Sol(c.positionCS);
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
            #pragma shader_feature_local_fragment _SOLMA
            #pragma shader_feature_local_vertex _ _DALGA _ASILI _BITKI
            #include_with_pragmas "Packages/com.unity.render-pipelines.universal/ShaderLibrary/DOTS.hlsl"
            // uzakta sadeleşme ve gizlenme noktalanarak yumuşak geçer (Oturum 41)
            #pragma multi_compile_fragment _ LOD_FADE_CROSSFADE
            #if defined(LOD_FADE_CROSSFADE)
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/LODCrossFade.hlsl"
            #endif

            struct Girdi
            {
                float4 positionOS : POSITION;
                float2 uv : TEXCOORD0;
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
                c.positionCS = TransformObjectToHClip(Ruzgar(g.positionOS.xyz, g.uv));
                return c;
            }

            half Parca(Cikti c) : SV_Target
            {
                UNITY_SETUP_INSTANCE_ID(c);
                #if defined(LOD_FADE_CROSSFADE)
                    LODFadeCrossFade(c.positionCS);
                #endif
                Sol(c.positionCS);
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
            #pragma shader_feature_local_fragment _SOLMA
            #pragma shader_feature_local_vertex _ _DALGA _ASILI _BITKI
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
                float2 uv : TEXCOORD0;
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
                c.positionCS = TransformObjectToHClip(Ruzgar(g.positionOS.xyz, g.uv));
                c.normalWS = TransformObjectToWorldNormal(g.normalOS);
                return c;
            }

            half4 Parca(Cikti c) : SV_Target
            {
                UNITY_SETUP_INSTANCE_ID(c);
                #if defined(LOD_FADE_CROSSFADE)
                    LODFadeCrossFade(c.positionCS);
                #endif
                Sol(c.positionCS);
                return half4(NormalizeNormalPerPixel(c.normalWS), 0);
            }
            ENDHLSL
        }
    }
}
