Shader "OvrTouch/HandGlow" {
Properties {
 _ColorPrimary ("Color Primary", Color) = (0.000000,0.513725,1.000000,1.000000)
 _ColorSecondary ("Color Secondary", Color) = (0.000000,0.788240,1.000000,1.000000)
 _DepthFade ("Depth Fade", Float) = 0.050000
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