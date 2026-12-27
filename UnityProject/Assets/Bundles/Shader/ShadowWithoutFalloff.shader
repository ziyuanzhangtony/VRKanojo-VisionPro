Shader "DynamicShadowProjector/Projector/Shadow Without Falloff" {
Properties {
 _ShadowTex ("Cookie", 2D) = "gray" { }
 _ClipScale ("Near Clip Sharpness", Float) = 100.000000
 _Alpha ("Shadow Darkness", Range(0.000000,1.000000)) = 1.000000
 _Ambient ("Ambient", Range(0.000000,1.000000)) = 0.300000
 _Offset ("Offset", Range(-1.000000,-10.000000)) = -1.000000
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