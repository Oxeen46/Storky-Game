// Konma işareti (KonmaIsareti.cs): ışık sütunu, yerdeki halka ve yükselen tüyler tek çizimde. Türü uv2.x verir: 0 sütun, 1 halka, 2 tüy.
Shader "Storky/KonmaIsareti"
{
    Properties
    {
        [HDR] _Renk ("Renk", Color) = (1, 0.82, 0.36, 1)
        [HDR] _TuyRengi ("Tüy rengi", Color) = (1, 0.97, 0.9, 1)
        _Gorunum ("Görünüm", Range(0, 1)) = 1
        _Sutun ("Sütun", Range(0, 1)) = 1
        _Parlama ("Parlama", Range(0, 1)) = 0
        _Yaricap ("Yarıçap", Float) = 6
    }

    SubShader
    {
        Tags { "RenderType" = "Transparent" "Queue" = "Transparent+20" "RenderPipeline" = "UniversalPipeline" }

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
                half4 _Renk, _TuyRengi;
                half _Gorunum, _Sutun, _Parlama;
                float _Yaricap;
            CBUFFER_END

            struct Girdi { float4 yer : POSITION; float2 uv : TEXCOORD0; float2 tur : TEXCOORD1; };
            struct Cikti { float4 ekran : SV_POSITION; float2 uv : TEXCOORD0; float2 tur : TEXCOORD1; float3 dunya : TEXCOORD2; float ek : TEXCOORD3; };

            Cikti Kose(Girdi g)
            {
                Cikti c;
                c.uv = g.uv;
                c.tur = g.tur;
                c.ek = 0;
                float3 p = TransformObjectToWorld(g.yer.xyz);
                if (g.tur.x > 1.5)
                {
                    // Tüy: halkanın içinde rastgele yerden salınarak yükselir, kameraya döner
                    float s = g.tur.y, t = frac(_Time.y * (0.09 + 0.05 * frac(s * 7.31)) + frac(s * 3.77));
                    float aci = s * 40.0 + t * 1.6, uzak = _Yaricap * (0.25 + 0.65 * frac(s * 5.13));
                    p = TransformObjectToWorld(float3(cos(aci) * uzak, 0.3 + t * 7.0, sin(aci) * uzak));
                    p.xz += sin(_Time.y * 1.3 + s * 50.0) * 0.35;
                    float d = sin(_Time.y * 0.9 + s * 30.0) * 0.9 + s * 6.0;
                    float2 k = g.uv * float2(0.10, 0.26);
                    k = float2(k.x * cos(d) - k.y * sin(d), k.x * sin(d) + k.y * cos(d));
                    p += UNITY_MATRIX_V[0].xyz * k.x + UNITY_MATRIX_V[1].xyz * k.y;
                    c.ek = sin(t * 3.14159);
                }
                c.dunya = p;
                c.ekran = TransformWorldToHClip(p);
                return c;
            }

            half4 Parca(Cikti c) : SV_Target
            {
                half yakin = saturate((distance(c.dunya, _WorldSpaceCameraPos) - 1.0) / 3.0);
                half3 renk = _Renk.rgb;
                half a;
                if (c.tur.x < 0.5)
                {
                    // Sütun: yukarı doğru söner, kenarları yumuşaktır, içinde yavaş ışık telleri döner
                    float3 bakis = normalize(_WorldSpaceCameraPos - c.dunya);
                    float3 disari = normalize(float3(cos(c.uv.x * 6.28319), 0, sin(c.uv.x * 6.28319)));
                    half yuz = abs(dot(disari, normalize(float3(bakis.x, 0, bakis.z) + 1e-4)));
                    half tel = 0.75 + 0.25 * sin(c.uv.x * 6.28319 * 5.0 + _Time.y * 0.5);
                    a = pow(1.0 - c.uv.y, 1.6) * smoothstep(0.0, 0.9, yuz) * tel * 0.34 * _Sutun;
                }
                else if (c.tur.x < 1.5)
                {
                    // Halka: yavaşça büyüyüp küçülür; konunca dışa doğru parlar
                    float r = length(c.uv) * 1.3, nabiz = 0.88 + 0.08 * sin(_Time.y * 1.8);
                    float en = lerp(0.055, 0.03, _Parlama);
                    half halka = smoothstep(en, en * 0.35, abs(r - nabiz));
                    half ic = smoothstep(nabiz, 0.0, r) * 0.16 + smoothstep(0.35, 0.0, abs(r - nabiz)) * 0.28;
                    half dalga = smoothstep(0.12, 0.0, abs(r - lerp(1.25, 0.5, _Parlama))) * _Parlama;
                    a = saturate(halka * 0.95 + ic + dalga);
                    a *= smoothstep(1.3, 1.2, r);
                    renk = lerp(renk, _TuyRengi.rgb, saturate(halka * 0.45 + dalga));
                }
                else
                {
                    // Tüy: iki ucu sivri yaprak, ortasında ince damar
                    float eni = 1.0 - c.uv.y * c.uv.y;
                    half sekil = smoothstep(0.0, 0.12, eni - abs(c.uv.x));
                    renk = lerp(_TuyRengi.rgb, _Renk.rgb, smoothstep(0.18, 0.0, abs(c.uv.x)) * 0.6);
                    a = sekil * c.ek * 0.9;
                }
                return half4(renk, a * _Gorunum * yakin);
            }
            ENDHLSL
        }
    }
}
