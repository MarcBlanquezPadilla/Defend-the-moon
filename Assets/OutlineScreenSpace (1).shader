Shader "SciFi/OutlineScreenSpace"
{
    // Silueta con grosor CONSTANTE EN PIXELES.
    // Usa stencil: primero marca los pixeles del propio objeto (Pass 0) y luego dibuja
    // solo el contorno FUERA de esa marca (Pass 1). Asi nunca se rellena el objeto,
    // ni siquiera con ZTest = Always.
    Properties
    {
        [HDR] _OutlineColor ("Color", Color) = (0, 1, 1, 1)
        _Intensity ("Intensidad emisiva", Range(0, 10)) = 2
        _Width ("Grosor (pixeles)", Range(0, 20)) = 3

        [Toggle] _UseSmoothNormals ("Usar normales suavizadas (UV4)", Float) = 0
        [Enum(UnityEngine.Rendering.CompareFunction)] _ZTest ("ZTest (8 = ver a traves de paredes)", Float) = 4
        [IntRange] _StencilRef ("Stencil Ref", Range(1, 255)) = 1
    }

    SubShader
    {
        Tags
        {
            "RenderType" = "Opaque"
            "Queue" = "Geometry+1"
            "RenderPipeline" = "UniversalPipeline"
        }

        HLSLINCLUDE
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"

            CBUFFER_START(UnityPerMaterial)
                float4 _OutlineColor;
                float _Intensity;
                float _Width;
                float _UseSmoothNormals;
            CBUFFER_END

            struct Attributes
            {
                float4 positionOS : POSITION;
                float3 normalOS : NORMAL;
                float3 smoothNormalOS : TEXCOORD3;
                UNITY_VERTEX_INPUT_INSTANCE_ID
            };

            struct Varyings
            {
                float4 positionCS : SV_POSITION;
                UNITY_VERTEX_OUTPUT_STEREO
            };

            Varyings vertMask(Attributes v)
            {
                Varyings o;
                UNITY_SETUP_INSTANCE_ID(v);
                UNITY_INITIALIZE_VERTEX_OUTPUT_STEREO(o);
                o.positionCS = TransformObjectToHClip(v.positionOS.xyz);
                return o;
            }

            Varyings vertOutline(Attributes v)
            {
                Varyings o;
                UNITY_SETUP_INSTANCE_ID(v);
                UNITY_INITIALIZE_VERTEX_OUTPUT_STEREO(o);

                float3 nOS = (_UseSmoothNormals > 0.5) ? v.smoothNormalOS : v.normalOS;
                float3 nWS = TransformObjectToWorldNormal(nOS);
                float4 posCS = TransformObjectToHClip(v.positionOS.xyz);

                // Direccion de la normal en pantalla, en espacio de pixeles
                float2 dirNDC = mul(UNITY_MATRIX_VP, float4(nWS, 0.0)).xy;
                float2 dirPx = dirNDC * _ScreenParams.xy;
                float len = length(dirPx);
                dirPx = (len > 1e-5) ? dirPx / len : float2(0, 0);

                // Desplazamiento en NDC (2 unidades = ancho de pantalla) * w para compensar la perspectiva
                float2 offsetNDC = dirPx / _ScreenParams.xy * 2.0 * _Width;
                posCS.xy += offsetNDC * posCS.w;

                o.positionCS = posCS;
                return o;
            }

            half4 fragMask(Varyings i) : SV_Target
            {
                return 0;
            }

            half4 fragOutline(Varyings i) : SV_Target
            {
                UNITY_SETUP_STEREO_EYE_INDEX_POST_VERTEX(i);
                return half4(_OutlineColor.rgb * _Intensity, 1.0);
            }
        ENDHLSL

        // Pass 0: marca en el stencil donde esta el propio objeto (no pinta color)
        Pass
        {
            Name "OutlineMask"

            Cull Back
            ZWrite Off
            ZTest [_ZTest]
            ColorMask 0

            Stencil
            {
                Ref [_StencilRef]
                Comp Always
                Pass Replace
            }

            HLSLPROGRAM
            #pragma vertex vertMask
            #pragma fragment fragMask
            #pragma multi_compile_instancing
            ENDHLSL
        }

        // Pass 1: contorno, solo donde NO esta marcado el objeto
        Pass
        {
            Name "OutlineFill"

            Cull Front
            ZWrite Off
            ZTest [_ZTest]

            Stencil
            {
                Ref [_StencilRef]
                Comp NotEqual
            }

            HLSLPROGRAM
            #pragma vertex vertOutline
            #pragma fragment fragOutline
            #pragma multi_compile_instancing
            ENDHLSL
        }
    }
}
