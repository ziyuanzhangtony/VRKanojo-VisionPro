Shader "VRK/Study Overlay"
{
    Properties
    {
        _MainTex ("Base", 2D) = "white" {}
        _Color ("Tint and opacity", Color) = (1,1,1,1)
        _EmissionMap ("Emission", 2D) = "white" {}
        _EmissionColor ("Emission color", Color) = (0,0,0,0)
    }
    SubShader
    {
        Tags { "Queue"="Transparent" "RenderType"="Transparent" }
        Blend SrcAlpha OneMinusSrcAlpha
        ZWrite Off
        Cull Off
        Pass
        {
            Tags { "LightMode"="ForwardBase" }
            CGPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #pragma multi_compile_instancing
            #include "UnityCG.cginc"
            #include "Lighting.cginc"
            sampler2D _MainTex, _EmissionMap;
            float4 _MainTex_ST;
            half4 _Color, _EmissionColor;
            struct Attributes
            {
                float4 vertex : POSITION;
                float3 normal : NORMAL;
                float2 uv : TEXCOORD0;
                UNITY_VERTEX_INPUT_INSTANCE_ID
            };
            struct Varyings
            {
                float4 pos : SV_POSITION;
                float2 uv : TEXCOORD0;
                half3 light : TEXCOORD1;
                UNITY_VERTEX_OUTPUT_STEREO
            };
            Varyings vert(Attributes v)
            {
                Varyings o;
                UNITY_SETUP_INSTANCE_ID(v);
                UNITY_INITIALIZE_OUTPUT(Varyings, o);
                UNITY_INITIALIZE_VERTEX_OUTPUT_STEREO(o);
                o.pos = UnityObjectToClipPos(v.vertex);
                o.uv = TRANSFORM_TEX(v.uv, _MainTex);
                half3 n = UnityObjectToWorldNormal(v.normal);
                o.light = ShadeSH9(half4(n,1)) + _LightColor0.rgb * saturate(dot(n, _WorldSpaceLightPos0.xyz));
                return o;
            }
            half4 frag(Varyings i) : SV_Target
            {
                UNITY_SETUP_STEREO_EYE_INDEX_POST_VERTEX(i);
                half4 layer = tex2D(_MainTex, i.uv) * _Color;
                layer.rgb *= i.light;
                layer.rgb += tex2D(_EmissionMap, i.uv).rgb * _EmissionColor.rgb;
                return layer;
            }
            ENDCG
        }
    }
}
