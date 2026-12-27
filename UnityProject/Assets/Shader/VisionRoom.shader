Shader "VRK/VisionRoom"
{
    Properties
    {
        _MainTex ("Albedo", 2D) = "white" {}
        _DayBalance ("Daylight balance", Vector) = (1.29,1.27,1.32,1)
        _Color ("Tint", Color) = (1,1,1,1)
        _EmissionMap ("Emission", 2D) = "white" {}
        _EmissionColor ("Emission color", Color) = (0,0,0,1)
        [PerRendererData] _RoomLightmap ("Legacy RGBM", 2D) = "black" {}
        [PerRendererData] _RoomAtlas ("Atlas", Vector) = (1,1,0,0)
        [PerRendererData] _UsePrimaryUV ("Use UV0", Float) = 0
        [PerRendererData] _HasLightmap ("Baked", Float) = 0
        [HideInInspector] _Clip ("Cutout", Float) = -1
        [HideInInspector] _Transparent ("Transparent", Float) = 0
        [HideInInspector] _SrcBlend ("Source", Float) = 1
        [HideInInspector] _DstBlend ("Destination", Float) = 0
        [HideInInspector] _Cull ("Cull", Float) = 2
        [HideInInspector] _ZWrite ("Depth", Float) = 1
    }
    SubShader
    {
        Tags { "RenderType"="Opaque" }
        Pass
        {
            Blend [_SrcBlend] [_DstBlend], One OneMinusSrcAlpha
            ZWrite [_ZWrite]
            Cull [_Cull]
            CGPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #pragma target 3.0
            #pragma multi_compile_instancing
            #include "UnityCG.cginc"

            sampler2D _MainTex, _EmissionMap, _RoomLightmap;
            float4 _MainTex_ST, _RoomAtlas;
            half4 _Color, _EmissionColor, _DayBalance;
            half _Clip, _Transparent, _HasLightmap, _UsePrimaryUV;
            struct Attributes
            {
                float4 vertex : POSITION;
                float2 uv : TEXCOORD0;
                float2 uv2 : TEXCOORD1;
                UNITY_VERTEX_INPUT_INSTANCE_ID
            };
            struct Varyings
            {
                float4 vertex : SV_POSITION;
                float4 uv : TEXCOORD0;
                UNITY_VERTEX_OUTPUT_STEREO
            };
            Varyings vert(Attributes v)
            {
                Varyings o;
                UNITY_SETUP_INSTANCE_ID(v);
                UNITY_INITIALIZE_OUTPUT(Varyings, o);
                UNITY_INITIALIZE_VERTEX_OUTPUT_STEREO(o);
                o.vertex = UnityObjectToClipPos(v.vertex);
                o.uv.xy = TRANSFORM_TEX(v.uv, _MainTex);
                o.uv.zw = lerp(v.uv2, v.uv, _UsePrimaryUV) * _RoomAtlas.xy + _RoomAtlas.zw;
                return o;
            }
            half4 frag(Varyings i) : SV_Target
            {
                UNITY_SETUP_STEREO_EYE_INDEX_POST_VERTEX(i);
                half4 albedo = tex2D(_MainTex, i.uv.xy) * _Color;
                clip(albedo.a - _Clip);
                // The exported Unity 5 PC atlases encode the RGBM multiplier
                // in alpha. Decoding them as visionOS native HDR loses shadows.
                half4 rgbm = tex2D(_RoomLightmap, i.uv.zw);
                #if defined(UNITY_COLORSPACE_GAMMA)
                    half3 baked = DecodeLightmapRGBM(rgbm, half4(5,1,0,0));
                #else
                    half3 baked = DecodeLightmapRGBM(rgbm, half4(34.49324,2.2,0,0));
                #endif
                half3 emission = tex2D(_EmissionMap, i.uv.xy).rgb * _EmissionColor.rgb;
                half3 light = lerp(half3(0.35,0.35,0.35), baked, _HasLightmap);
                // Match the PC daylight reference in linear space. Exclude
                // unbaked UI, particles and props that share this shader.
                half3 rgb = albedo.rgb * light + emission;
                rgb *= lerp(half3(1,1,1), _DayBalance.rgb, _HasLightmap);
                return half4(rgb, lerp(1,albedo.a,_Transparent));
            }
            ENDCG
        }
    }
}
