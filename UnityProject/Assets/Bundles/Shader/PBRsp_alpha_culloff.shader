Shader "Shader Forge/PBRsp_alpha_culloff" {
Properties {
 _Color ("Color", Color) = (1.000000,1.000000,1.000000,1.000000)
 _MainTex ("Base Color", 2D) = "white" { }
 _SpecColor ("SpecColor", Color) = (1.000000,1.000000,1.000000,1.000000)
 _SpecGlossMap ("SpecGlossMap", 2D) = "white" { }
 _Metallic ("Metallic", Range(0.000000,1.000000)) = 0.000000
 _Smoothness ("Smoothness", Range(0.000000,1.000000)) = 0.500000
[Normal]  _BumpMap ("Normal Map", 2D) = "bump" { }
 _OcclusionStrength ("OcclusionStrength", Range(0.000000,1.000000)) = 1.000000
 _OcclusionMap ("OcclusionMap", 2D) = "white" { }
 _BlendNormalMapScale ("BlendNormalMapScale", Range(0.000000,1.000000)) = 1.000000
[Normal]  _BlendNormalMap ("BlendNormalMap", 2D) = "bump" { }
 _DetailNormalMapScale ("DetailNormalMapScale", Range(0.000000,4.000000)) = 1.000000
[Normal]  _DetailNormalMap ("DetailNormalMap", 2D) = "bump" { }
 _DetailMask ("DetailMask", 2D) = "white" { }
 _Cutoff ("Alpha cutoff", Range(0.000000,1.000000)) = 0.500000
[MaterialToggle]  _HairEffect ("HairEffect", Float) = 0.000000
[HideInInspector]  _Cutoff ("Alpha cutoff", Range(0.000000,1.000000)) = 0.500000
}
	//DummyShaderTextExporter
	
	SubShader{
		Tags { "RenderType" = "Opaque" }
		LOD 200
		CGPROGRAM
#pragma surface surf Lambert
#pragma target 3.0
		sampler2D _MainTex;
		struct Input
		{
			float2 uv_MainTex;
		};
		void surf(Input IN, inout SurfaceOutput o)
		{
			float4 c = tex2D(_MainTex, IN.uv_MainTex);
			o.Albedo = c.rgb;
		}
		ENDCG
	}
}