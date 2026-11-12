Shader "SciFi/ScreenBorder"
{
    // Marco rectangular emisivo. Usalo en un QUAD colocado sobre la pantalla.
    // Grosor en PIXELES (constante en pantalla) o en METROS (espacio fisico real).
    Properties
    {
        [HDR] _Color ("Color", Color) = (0, 1, 1, 1)
        _Intensity ("Intensidad emisiva", Range(0, 10)) = 2

        [Header(Grosor)]
        [Toggle] _WorldUnits ("Usar metros en vez de pixeles", Float) = 0
        _Width ("Grosor (pixeles)", Range(0.5, 30)) = 4
        _WidthMeters ("Grosor (metros)", Range(0.001, 0.5)) = 0.02
        _MeshSize ("Tamano de la malla en local (Quad = 1,1)", Vector) = (1, 1, 0, 0)

        [Header(Render)]
        [Enum(UnityEngine.Rendering.CompareFunction)] _ZTest ("ZTest (8 = ver a traves de todo)", Float) = 4
    }

    SubShader
    {
        Tags
        {
            "RenderType" = "Transparent"
            // Se dibuja DESPUES de los cristales (cola 3000) para que no lo oscurezcan
            "Queue" = "Transparent+10"
            "RenderPipeline" = "UniversalPipeline"
        }

        Pass
        {
            Name "Border"
            Tags { "LightMode" = "UniversalForward" }

            Blend SrcAlpha OneMinusSrcAlpha
            ZWrite Off
            ZTest [_ZTest]
            Cull Off
            Offset -1, -1

            HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #pragma multi_compile_instancing

            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"

            CBUFFER_START(UnityPerMaterial)
                float4 _Color;
                float _Intensity;
                float _WorldUnits;
                float _Width;
                float _WidthMeters;
                float4 _MeshSize;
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
                UNITY_VERTEX_OUTPUT_STEREO
            };

            Varyings vert(Attributes v)
            {
                Varyings o;
                UNITY_SETUP_INSTANCE_ID(v);
                UNITY_INITIALIZE_VERTEX_OUTPUT_STEREO(o);
                o.positionCS = TransformObjectToHClip(v.positionOS.xyz);
                o.uv = v.uv;
                return o;
            }

            half4 frag(Varyings i) : SV_Target
            {
                UNITY_SETUP_STEREO_EYE_INDEX_POST_VERTEX(i);

                float2 uvEdge = min(i.uv, 1.0 - i.uv); // distancia a cada borde en UV
                float dist;
                float width;
                float aa;

                if (_WorldUnits > 0.5)
                {
                    // Tamano real del quad en metros = escala del objeto * tamano de la malla
                    float4x4 m = GetObjectToWorldMatrix();
                    float2 sizeM = float2(length(m._m00_m10_m20), length(m._m01_m11_m21)) * _MeshSize.xy;

                    float2 edgeM = uvEdge * sizeM;
                    dist = min(edgeM.x, edgeM.y);
                    width = _WidthMeters;
                    aa = max(fwidth(dist), 1e-6);
                }
                else
                {
                    float2 px = max(fwidth(i.uv), 1e-6);
                    float2 edgePx = uvEdge / px;
                    dist = min(edgePx.x, edgePx.y);
                    width = _Width;
                    aa = 1.0;
                }

                float a = saturate((width - dist) / aa);
                return half4(_Color.rgb * _Intensity, a * _Color.a);
            }
            ENDHLSL
        }
    }
}
