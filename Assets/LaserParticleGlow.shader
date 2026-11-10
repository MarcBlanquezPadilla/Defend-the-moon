Shader "SciFi/LaserParticleGlow"
{
    Properties
    {
        [Header(Forma)]
        _Ring ("0 = Glow, 1 = Anillo", Range(0, 1)) = 0
        _Falloff ("Caida del glow", Range(0.5, 6)) = 2.5
        _RingRadius ("Radio del anillo", Range(0.3, 0.95)) = 0.75
        _RingWidth ("Grosor del anillo", Range(0.02, 0.5)) = 0.18
        _CoreHeat ("Nucleo blanco", Range(0, 1)) = 0.5
    }

    SubShader
    {
        Tags
        {
            "RenderType" = "Transparent"
            "Queue" = "Transparent"
            "RenderPipeline" = "UniversalPipeline"
        }

        Pass
        {
            Name "LaserParticle"
            Tags { "LightMode" = "UniversalForward" }

            Blend SrcAlpha One
            ZWrite Off
            Cull Off

            HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment frag

            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"

            CBUFFER_START(UnityPerMaterial)
                float _Ring;
                float _Falloff;
                float _RingRadius;
                float _RingWidth;
                float _CoreHeat;
            CBUFFER_END

            struct Attributes
            {
                float4 positionOS : POSITION;
                float2 uv : TEXCOORD0;
                float4 color : COLOR;
            };

            struct Varyings
            {
                float4 positionCS : SV_POSITION;
                float2 uv : TEXCOORD0;
                float4 color : COLOR;
            };

            Varyings vert(Attributes v)
            {
                Varyings o;
                o.positionCS = TransformObjectToHClip(v.positionOS.xyz);
                o.uv = v.uv;
                o.color = v.color;
                return o;
            }

            half4 frag(Varyings i) : SV_Target
            {
                float2 p = i.uv * 2.0 - 1.0;
                float d = length(p);

                // Glow radial suave
                float glow = pow(saturate(1.0 - d), _Falloff);

                // Anillo
                float ring = saturate(1.0 - abs(d - _RingRadius) / _RingWidth);
                ring = ring * ring;

                float shape = lerp(glow, ring, _Ring);

                // Fade en el borde del quad para evitar cortes
                shape *= 1.0 - smoothstep(0.85, 1.0, d);

                // Nucleo mas "caliente" hacia blanco
                float heat = pow(glow, 4.0) * _CoreHeat * (1.0 - _Ring);
                float3 col = lerp(i.color.rgb, float3(1, 1, 1) * max(1.0, max(i.color.r, max(i.color.g, i.color.b))), heat);

                return half4(col, i.color.a * shape);
            }
            ENDHLSL
        }
    }
}
