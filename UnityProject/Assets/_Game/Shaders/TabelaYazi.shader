// Dünyadaki tabela yazısı (TextMesh). Unity'nin hazır yazı shader'ı duvarların arkasından da görünüyor;
// bu shader derinliğe uyar ve yalnızca önden çizilir.
Shader "Storky/TabelaYazi"
{
    Properties
    {
        _MainTex ("Yazı atlası", 2D) = "white" {}
    }
    SubShader
    {
        Tags { "RenderPipeline" = "UniversalPipeline" "Queue" = "Transparent" "RenderType" = "Transparent" "IgnoreProjector" = "True" }
        Pass
        {
            Tags { "LightMode" = "UniversalForward" }
            Blend SrcAlpha OneMinusSrcAlpha
            ZWrite Off
            ZTest LEqual
            Cull Back

            HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"

            TEXTURE2D(_MainTex);
            SAMPLER(sampler_MainTex);

            struct Giris { float4 konum : POSITION; float2 uv : TEXCOORD0; half4 renk : COLOR; };
            struct Ara { float4 konum : SV_POSITION; float2 uv : TEXCOORD0; half4 renk : COLOR; };

            Ara vert(Giris g)
            {
                Ara a;
                a.konum = TransformObjectToHClip(g.konum.xyz);
                a.uv = g.uv;
                a.renk = g.renk;
                return a;
            }

            half4 frag(Ara a) : SV_Target
            {
                return half4(a.renk.rgb, a.renk.a * SAMPLE_TEXTURE2D(_MainTex, sampler_MainTex, a.uv).a);
            }
            ENDHLSL
        }
    }
}
