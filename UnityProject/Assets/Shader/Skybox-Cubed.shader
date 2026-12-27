Shader "Skybox/Cubemap" {
Properties {
 _Tint ("Tint Color", Color) = (0.500000,0.500000,0.500000,0.500000)
[Gamma]  _Exposure ("Exposure", Range(0.000000,8.000000)) = 1.000000
 _Rotation ("Rotation", Range(0.000000,360.000000)) = 0.000000
[NoScaleOffset]  _Tex ("Cubemap   (HDR)", CUBE) = "grey" { }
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