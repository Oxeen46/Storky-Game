// Çizgi roman görünüşü (CizgiRomanMurekkep): derinlikten siyah kontur, renk kademesi, gölgede 45 derecelik nokta desen.
Shader "Storky/CizgiRoman"
{
    Properties
    {
        _Guc ("Güç (0 oyun, 1 çizgi roman)", Range(0, 1)) = 1
        _Murekkep ("Kontur rengi", Color) = (0.05, 0.06, 0.11, 1)
        _Kalinlik ("Kontur kalınlığı (1080 satırda piksel)", Range(0.5, 5)) = 2.4
        _Esik ("Kontur eşiği", Range(0.001, 0.2)) = 0.03
        _Kademe ("Renk kademesi", Range(2, 16)) = 7
        _Nokta ("Nokta aralığı (1080 satırda piksel)", Range(3, 20)) = 7
        _NoktaGucu ("Nokta koyuluğu", Range(0, 1)) = 0.28
        _Doygunluk ("Doygunluk", Range(0.5, 2)) = 1.18
    }

    SubShader
    {
        Tags { "RenderPipeline" = "UniversalPipeline" }
        ZWrite Off ZTest Always Cull Off Blend Off

        Pass
        {
            Name "Murekkep"

            HLSLPROGRAM
            #pragma vertex Vert
            #pragma fragment Parca
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            #include "Packages/com.unity.render-pipelines.core/Runtime/Utilities/Blit.hlsl"
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/DeclareDepthTexture.hlsl"

            half4 _Murekkep;
            float _Guc, _Kalinlik, _Esik, _Kademe, _Nokta, _NoktaGucu, _Doygunluk;

            // Ham derinlik düz yüzeyde ekranda doğrusaldır; ikinci fark yalnızca kenarda ve kıvrımda büyür.
            // Çizgi yakındaki yüzeyin içine çizilir. İki yanı da boş olan ince şeyler (çim teli) çizilmez, yoksa çayır simsiyah olur.
            float Yon(float2 uv, float2 adim, float orta)
            {
                float fark = (2 * orta - SampleSceneDepth(uv + adim) - SampleSceneDepth(uv - adim)) / max(orta, 1e-6);
                if (fark < 0) return fark > -0.12 ? -fark : 0;
                float ince = orta - max(SampleSceneDepth(uv + adim * 5), SampleSceneDepth(uv - adim * 5));
                return ince > 0.02 * orta ? 0 : fark;
            }

            float Kenar(float2 uv, float2 adim)
            {
                float orta = SampleSceneDepth(uv);
                return max(Yon(uv, float2(adim.x, 0), orta), Yon(uv, float2(0, adim.y), orta));
            }

            half4 Parca(Varyings g) : SV_Target
            {
                float2 uv = g.texcoord;
                half4 renk = SAMPLE_TEXTURE2D_X_LOD(_BlitTexture, sampler_LinearClamp, uv, 0);
                float boy = _BlitTexture_TexelSize.w / 1080.0;
                half3 c = sqrt(saturate(renk.rgb));

                // Renk: doygunluk ve yumuşak kademe
                half parlak = dot(c, half3(0.3, 0.59, 0.11));
                c = saturate(lerp(parlak.xxx, c, _Doygunluk));
                half kademeli = parlak * _Kademe;
                kademeli = (floor(kademeli) + smoothstep(0.35, 0.65, frac(kademeli))) / _Kademe;
                c *= lerp(1, kademeli / max(parlak, 0.02), 0.6);

                // Gölgede nokta desen
                float2 p = uv * _BlitTexture_TexelSize.zw / (_Nokta * boy);
                p = frac(float2(p.x + p.y, p.x - p.y) * 0.7071) - 0.5;
                half yaricap = 0.52 * saturate((0.62 - parlak) * 1.7);
                c *= 1 - _NoktaGucu * smoothstep(yaricap + 0.08, yaricap - 0.08, length(p)) * step(0.04, yaricap);

                // Kontur
                half cizgi = smoothstep(_Esik, _Esik * 2.5, Kenar(uv, _BlitTexture_TexelSize.xy * _Kalinlik * boy));
                // Yeşillikte çizgi hafiftir: çim ve yaprak kararmasın
                half yesil = saturate((c.g - max(c.r, c.b)) * 6);
                c = lerp(c, _Murekkep.rgb, cizgi * lerp(0.92, 0.3, yesil));

                return half4(lerp(renk.rgb, c * c, _Guc), renk.a);
            }
            ENDHLSL
        }
    }
}
