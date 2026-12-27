Shader "Unlit/OVRMRCameraFrame" {
Properties {
 _Color ("Main Color", Color) = (1.000000,1.000000,1.000000,1.000000)
 _MainTex ("Main Texture", 2D) = "white" { }
 _Visible ("Visible", Range(0.000000,1.000000)) = 1.000000
 _ChromaAlphaCutoff ("ChromaAlphaCutoff", Range(0.000000,1.000000)) = 0.010000
 _ChromaToleranceA ("ChromaToleranceA", Range(0.000000,50.000000)) = 5.000000
 _ChromaToleranceB ("ChromaToleranceB", Range(0.000000,50.000000)) = 5.000000
 _ChromaShadows ("ChromaShadows", Range(0.000000,1.000000)) = 0.020000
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