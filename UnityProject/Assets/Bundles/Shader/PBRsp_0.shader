Shader "Shader Forge/PBRsp" {
Properties {
 _Color ("Color", Color) = (1.000000,1.000000,1.000000,1.000000)
 _MainTex ("Base Color", 2D) = "white" { }
 _SpecColor ("SpecColor", Color) = (1.000000,1.000000,1.000000,1.000000)
 _SpecGlossMap ("SpecGlossMap", 2D) = "white" { }
 _Metallic ("Metallic", Range(0.000000,1.000000)) = 0.500000
 _Smoothness ("Smoothness", Range(0.000000,1.000000)) = 0.500000
[Normal]  _BumpMap ("Normal Map", 2D) = "bump" { }
 _OcclusionStrength ("OcclusionStrength", Range(0.000000,1.000000)) = 1.000000
 _OcclusionMap ("OcclusionMap", 2D) = "white" { }
 _BlendNormalMapScale ("BlendNormalMapScale", Range(0.000000,1.000000)) = 1.000000
[Normal]  _BlendNormalMap ("BlendNormalMap", 2D) = "bump" { }
 _DetailNormalMapScale ("DetailNormalMapScale", Range(0.000000,1.000000)) = 1.000000
[Normal]  _DetailNormalMap ("DetailNormalMap", 2D) = "bump" { }
 _DetailMask ("DetailMask", 2D) = "white" { }
[MaterialToggle]  _HairEffect ("HairEffect", Float) = 0.000000
[MaterialToggle]  _skin_effect ("skin_effect", Float) = 0.000000
[MaterialToggle]  _rimlight ("rimlight", Float) = 0.000000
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