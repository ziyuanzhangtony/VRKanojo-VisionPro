Shader "DynamicShadowProjector/Projector/Dynamic/Shadow Without Falloff" {
Properties {
 _ClipScale ("Near Clip Sharpness", Float) = 100
 _Alpha ("Shadow Darkness", Range(0,1)) = 1
 _Ambient ("Ambient", Range(0,1)) = 0.3
 _Offset ("Offset", Range(-10,-1)) = -1
 _ShadowTex ("Projected texture", 2D) = "white" {}
}
SubShader {
 Tags { "Queue"="Transparent-1" }
 Pass {
  Name "PASS"
  ZWrite Off
  ColorMask RGB
  Blend DstColor Zero
  Offset [_Offset], [_Offset]
  CGPROGRAM
  #pragma vertex vert
  #pragma fragment frag
  #pragma multi_compile_instancing
  #include "UnityCG.cginc"
  float4x4 unity_Projector;
  sampler2D _ShadowTex;
  half _ClipScale, _Ambient, _Alpha;
  struct Vertex { float4 position:POSITION; UNITY_VERTEX_INPUT_INSTANCE_ID };
  struct Varyings {
    float4 position:SV_POSITION;
    float4 uv:TEXCOORD0;
    UNITY_VERTEX_OUTPUT_STEREO
  };
  Varyings vert(Vertex v) {
    Varyings o;
    UNITY_SETUP_INSTANCE_ID(v);
    UNITY_INITIALIZE_OUTPUT(Varyings,o);
    UNITY_INITIALIZE_VERTEX_OUTPUT_STEREO(o);
    o.position=UnityObjectToClipPos(v.position);
    o.uv=mul(unity_Projector,v.position);
    return o;
  }
  half4 frag(Varyings i):SV_Target {
    UNITY_SETUP_STEREO_EYE_INDEX_POST_VERTEX(i);
    float2 uv=i.uv.xy/max(1.e-5,i.uv.w);
    half3 cookie=tex2D(_ShadowTex,uv).rgb;
    float inside=step(0.0,min(uv.x,uv.y))*step(max(uv.x,uv.y),1.0);
    float weight=inside*saturate(_Alpha)*saturate(i.uv.z*_ClipScale)*step(1.e-5,i.uv.w);
    return half4(lerp(half3(1,1,1),max(cookie,_Ambient),weight),1);
  }
  ENDCG
 }
}
}
