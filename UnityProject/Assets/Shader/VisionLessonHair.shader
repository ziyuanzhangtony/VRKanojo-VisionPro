Shader "VRK/Study Hair"
{
    Properties
    {
        _MainTex ("Strands and coverage", 2D) = "white" {}
        [Enum(UnityEngine.Rendering.CullMode)] _Cull ("Cull", Float) = 0
        _Cutoff ("Cutout", Range(0,1)) = .32
        _Fringe ("Outer strands", Float) = 0
    }
    SubShader
    {
        Tags { "Queue"="AlphaTest" "RenderType"="TransparentCutout" }
        Cull [_Cull]
        ZWrite On
        Blend SrcAlpha OneMinusSrcAlpha
        CGPROGRAM
        #pragma surface surf Lambert keepalpha noforwardadd
        #pragma target 3.0
        sampler2D _MainTex;
        half _Cutoff, _Fringe;
        struct Input { float2 uv_MainTex; float facing : VFACE; };
        void surf(Input IN, inout SurfaceOutput o)
        {
            half4 strand = tex2D(_MainTex, IN.uv_MainTex);
            clip(strand.a - max(_Cutoff, .001));
            o.Normal = half3(0, 0, IN.facing >= 0 ? 1 : -1);
            // The PC hair cards have a warm ambient lobe. Keep the authored
            // alpha test and all strand coordinates, including the fringe.
            o.Albedo = strand.rgb * half3(1.04,.80,.68);
            o.Emission = strand.rgb * half3(.19,.095,.065);
            o.Alpha = lerp(1, strand.a, _Fringe);
        }
        ENDCG
    }
}
