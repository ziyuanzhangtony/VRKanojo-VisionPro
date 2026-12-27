Shader "VRK/Character"
{
    Properties { _MainTex("PC color", 2D) = "white" {} }
    SubShader
    {
        Tags { "RenderType"="Opaque" }
        Pass
        {
            CGPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #pragma multi_compile_instancing
            #include "UnityCG.cginc"
            sampler2D _MainTex;
            struct v2f { float4 pos:SV_POSITION; float2 uv:TEXCOORD0; half3 normal:TEXCOORD1; UNITY_VERTEX_OUTPUT_STEREO };
            v2f vert(appdata_base v)
            {
                v2f o;
                UNITY_SETUP_INSTANCE_ID(v);
                UNITY_INITIALIZE_OUTPUT(v2f,o);
                UNITY_INITIALIZE_VERTEX_OUTPUT_STEREO(o);
                o.pos=UnityObjectToClipPos(v.vertex);
                o.uv=v.texcoord.xy;
                o.normal=UnityObjectToWorldNormal(v.normal);
                return o;
            }
            half4 frag(v2f v):SV_Target
            {
                half3 albedo=tex2D(_MainTex,v.uv).rgb;
                half d=dot(normalize(v.normal),normalize(half3(-.22,.78,-.57)));
                half key=.63+.19*smoothstep(-.28,-.24,d)+.14*smoothstep(.30,.36,d);
                half3 tone=lerp(half3(.85,.56,.44),albedo,.78);
                return half4(tone*key*half3(1.05,.97,.92),1);
            }
            ENDCG
        }
    }
}
