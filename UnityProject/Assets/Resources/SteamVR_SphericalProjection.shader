Shader "Custom/SteamVR_SphericalProjection" {
Properties {
 _MainTex ("Base (RGB)", 2D) = "white" { }
 _N ("N (normal of plane)", Vector) = (0.000000,0.000000,0.000000,0.000000)
 _Phi0 ("Phi0", Float) = 0.000000
 _Phi1 ("Phi1", Float) = 1.000000
 _Theta0 ("Theta0", Float) = 0.000000
 _Theta1 ("Theta1", Float) = 1.000000
 _UAxis ("uAxis", Vector) = (0.000000,0.000000,0.000000,0.000000)
 _VAxis ("vAxis", Vector) = (0.000000,0.000000,0.000000,0.000000)
 _UOrigin ("uOrigin", Vector) = (0.000000,0.000000,0.000000,0.000000)
 _VOrigin ("vOrigin", Vector) = (0.000000,0.000000,0.000000,0.000000)
 _UScale ("uScale", Float) = 1.000000
 _VScale ("vScale", Float) = 1.000000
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