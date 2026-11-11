Shader "SciFi/HologramScreen"
{
    Properties
    {
        [Header(Render Texture)]
        _MainTex ("Render Texture", 2D) = "black" {}
        [HDR] _Tint ("Color holograma", Color) = (0.1, 0.8, 1, 1)
        _Intensity ("Intensidad", Range(0, 4)) = 1.5
        _Desaturate ("Mezcla con color holograma", Range(0, 1)) = 0.7
        _Pixelate ("Pixelado (0 = off, resolucion)", Float) = 0

        [Header(Transparencia)]
        _Alpha ("Alpha global", Range(0, 1)) = 0.9
        _BaseAlpha ("Alpha minimo", Range(0, 1)) = 0.25
        _Vignette ("Vineta / fade de bordes", Range(0, 2)) = 0.8

        [Header(Scanlines)]
        _ScanlineCount ("Numero de lineas", Float) = 180
        _ScanlineStrength ("Fuerza", Range(0, 1)) = 0.5
        _ScanSpeed ("Velocidad", Float) = 2

        [Header(Barra de escaneo)]
        _BarSpeed ("Velocidad", Float) = 0.25
        _BarWidth ("Anchura", Range(0.01, 0.5)) = 0.12
        _BarStrength ("Fuerza", Range(0, 2)) = 0.6

        [Header(Rejilla)]
        _GridDensity ("Densidad", Float) = 60
        _GridStrength ("Fuerza", Range(0, 1)) = 0.08

        [Header(Glitch y ruido)]
        _ChromaticAberration ("Aberracion cromatica", Range(0, 0.03)) = 0.004
        _GlitchStrength ("Fuerza glitch", Range(0, 0.3)) = 0.05
        _GlitchChance ("Probabilidad glitch", Range(0, 1)) = 0.08
        _GlitchBands ("Bandas glitch", Float) = 30
        _GlitchSpeed ("Velocidad glitch", Float) = 8
        _NoiseStrength ("Ruido", Range(0, 0.5)) = 0.08
        _FlickerStrength ("Parpadeo", Range(0, 1)) = 0.12
        _FlickerSpeed ("Velocidad parpadeo", Float) = 20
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
            Name "Hologram"
            Tags { "LightMode" = "UniversalForward" }

            // Aditivo: queda mas "luminoso". Para alpha normal usa: Blend SrcAlpha OneMinusSrcAlpha
            Blend SrcAlpha One
            ZWrite Off
            Cull Off

            HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #pragma multi_compile_instancing

            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"

            TEXTURE2D(_MainTex);
            SAMPLER(sampler_MainTex);

            CBUFFER_START(UnityPerMaterial)
                float4 _MainTex_ST;
                float4 _Tint;
                float _Intensity;
                float _Desaturate;
                float _Pixelate;
                float _Alpha;
                float _BaseAlpha;
                float _Vignette;
                float _ScanlineCount;
                float _ScanlineStrength;
                float _ScanSpeed;
                float _BarSpeed;
                float _BarWidth;
                float _BarStrength;
                float _GridDensity;
                float _GridStrength;
                float _ChromaticAberration;
                float _GlitchStrength;
                float _GlitchChance;
                float _GlitchBands;
                float _GlitchSpeed;
                float _NoiseStrength;
                float _FlickerStrength;
                float _FlickerSpeed;
            CBUFFER_END

            struct Attributes
            {
                float4 positionOS : POSITION;
                float2 uv : TEXCOORD0;
                UNITY_VERTEX_INPUT_INSTANCE_ID
            };

            struct Varyings
            {
                float4 positionCS : SV_POSITION;
                float2 uv : TEXCOORD0;
                UNITY_VERTEX_INPUT_INSTANCE_ID
                UNITY_VERTEX_OUTPUT_STEREO
            };

            float hash11(float n)
            {
                return frac(sin(n * 127.1) * 43758.5453);
            }

            float hash21(float2 p)
            {
                return frac(sin(dot(p, float2(127.1, 311.7))) * 43758.5453);
            }

            Varyings vert(Attributes v)
            {
                Varyings o;
                UNITY_SETUP_INSTANCE_ID(v);
                UNITY_TRANSFER_INSTANCE_ID(v, o);
                UNITY_INITIALIZE_VERTEX_OUTPUT_STEREO(o);
                o.positionCS = TransformObjectToHClip(v.positionOS.xyz);
                o.uv = TRANSFORM_TEX(v.uv, _MainTex);
                return o;
            }

            half4 frag(Varyings i) : SV_Target
            {
                UNITY_SETUP_INSTANCE_ID(i);
                UNITY_SETUP_STEREO_EYE_INDEX_POST_VERTEX(i);

                float t = _Time.y;
                float2 baseUV = i.uv;
                float2 uv = baseUV;

                // Pixelado opcional
                if (_Pixelate > 0.5)
                    uv = (floor(uv * _Pixelate) + 0.5) / _Pixelate;

                // Glitch: bandas horizontales que se desplazan aleatoriamente
                float gTime = floor(t * _GlitchSpeed);
                float band = floor(uv.y * _GlitchBands);
                float chance = hash21(float2(band, gTime));
                float glitchOn = step(1.0 - _GlitchChance, chance);
                float offset = (hash21(float2(band + 7.3, gTime)) - 0.5) * _GlitchStrength;
                uv.x += offset * glitchOn;

                // Pequena ondulacion constante
                uv.x += sin(uv.y * 40.0 + t * 3.0) * 0.0008;

                // Aberracion cromatica
                float ca = _ChromaticAberration * (1.0 + glitchOn * 3.0);
                float r = SAMPLE_TEXTURE2D(_MainTex, sampler_MainTex, uv + float2(ca, 0)).r;
                float g = SAMPLE_TEXTURE2D(_MainTex, sampler_MainTex, uv).g;
                float b = SAMPLE_TEXTURE2D(_MainTex, sampler_MainTex, uv - float2(ca, 0)).b;
                float3 col = float3(r, g, b);

                // Look holografico: mezcla hacia el color del tinte segun luminancia
                float lum = dot(col, float3(0.299, 0.587, 0.114));
                float3 holo = lum * _Tint.rgb;
                col = lerp(col * _Tint.rgb, holo, _Desaturate);

                // Scanlines animadas
                float sl = 0.5 + 0.5 * sin((baseUV.y * _ScanlineCount + t * _ScanSpeed) * 6.28318);
                col *= lerp(1.0, sl, _ScanlineStrength);

                // Barra de escaneo que sube
                float d = frac(baseUV.y - t * _BarSpeed);
                float bar = pow(saturate(1.0 - d / _BarWidth), 3.0);
                col += bar * _BarStrength * _Tint.rgb;

                // Rejilla fina
                float2 gr = abs(frac(baseUV * _GridDensity) - 0.5);
                float gridLine = step(0.47, max(gr.x, gr.y));
                col += gridLine * _GridStrength * _Tint.rgb;

                // Ruido
                float n = hash21(baseUV * 600.0 + frac(t) * 50.0);
                col += (n - 0.5) * _NoiseStrength * _Tint.rgb;

                // Parpadeo
                float flicker = 1.0 - _FlickerStrength * hash11(floor(t * _FlickerSpeed));
                flicker *= 1.0 - 0.03 * sin(t * 60.0);
                col *= flicker * _Intensity;

                // Vineta / fade de bordes
                float2 c = baseUV - 0.5;
                float vig = saturate(1.0 - dot(c, c) * _Vignette * 3.0);
                col *= vig;

                // Alpha
                float alpha = _Alpha * saturate(_BaseAlpha + lum) * vig;
                alpha = saturate(alpha + bar * 0.3);

                return half4(max(col, 0), alpha);
            }
            ENDHLSL
        }
    }
}
