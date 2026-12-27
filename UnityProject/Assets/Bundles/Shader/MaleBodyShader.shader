Shader "Shader Forge/MaleBodySahder" {
Properties {
 _BumpMap ("Normal Map", 2D) = "bump" { }
 _Color ("Color", Color) = (0.501961,0.501961,0.501961,1.000000)
 _MainTex ("Base Color", 2D) = "white" { }
 _Metallic ("Metallic", Range(0.000000,1.000000)) = 1.000000
 _Gloss ("Gloss", Range(0.000000,1.000000)) = 0.000000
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