// Çarpışma vitrini: yarı saydam, yüzleri türevden aydınlatılan (normal istemeyen) gösterim
Shader "Storky/CarpismaGoster"
{
    Properties { _Renk ("Renk", Color) = (1,0.35,0.1,0.5) }
    SubShader
    {
        Tags { "RenderType"="Transparent" "Queue"="Transparent" "RenderPipeline"="UniversalPipeline" }
        Pass
        {
            Blend SrcAlpha OneMinusSrcAlpha
            ZWrite On
            Offset -1, -1
            Cull Back
            HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            CBUFFER_START(UnityPerMaterial)
            half4 _Renk;
            CBUFFER_END
            struct Giris { float4 p : POSITION; };
            struct Ara { float4 cs : SV_POSITION; float3 ws : TEXCOORD0; };
            Ara vert(Giris g) { Ara o; o.ws = TransformObjectToWorld(g.p.xyz); o.cs = TransformWorldToHClip(o.ws); return o; }
            half4 frag(Ara a) : SV_Target
            {
                float3 n = normalize(cross(ddy(a.ws), ddx(a.ws)));
                half isik = 0.55 + 0.45 * abs(dot(n, normalize(float3(0.4, 0.8, 0.3))));
                return half4(_Renk.rgb * isik, _Renk.a);
            }
            ENDHLSL
        }
    }
}
