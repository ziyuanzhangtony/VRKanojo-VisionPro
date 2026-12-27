Shader "Alloy/Human/Hair/HighQuality OneSided" {
Properties {
[LM_TransparencyCutOff]  _Cutoff ("'Alpha Cutoff' {Min:0, Max:1}", Float) = 0.500000
 _Lightmapping ("'GI' {LightmapEmissionProperty:{}}", Float) = 1.000000
 _MainTextures ("'Hair Textures' {Section:{126, 41, 41}}", Float) = 0.000000
[LM_Albedo] [LM_Transparency]  _Color ("'Tint' {}", Color) = (1.000000,1.000000,1.000000,1.000000)
[LM_MasterTilingOffset] [LM_Albedo]  _MainTex ("'Base Color(RGB) Opacity(A)' {Visualize:{RGB, A}}", 2D) = "white" { }
 _MainTexVelocity ("Scroll", Vector) = (0.000000,0.000000,0.000000,0.000000)
 _MainTexUV ("UV Set", Float) = 0.000000
[LM_Metallic]  _SpecTex ("'Shift(R) AO(G) Noise(B) Rough(A)' {Visualize:{R, G, B, A}, Parent:_MainTex}", 2D) = "white" { }
[LM_NormalMap]  _BumpMap ("'Normals' {Visualize:{NRM}, Parent:_MainTex}", 2D) = "bump" { }
 _BaseColorVertexTint ("'Vertex Color Tint' {Min:0, Max:1}", Float) = 0.000000
 _HairProperties ("'Hair Properties' {Section:{126, 67, 41}}", Float) = 0.000000
 _HairDiffuseWrapAmount ("'Diffuse Wrap' {Min:0, Max:1}", Float) = 0.250000
 _HairSpecularity ("'Specularity' {Min:0, Max:1}", Float) = 0.590000
 _AnisoAngle ("'Highlight Rotation' {Min:0, Max:180}", Float) = 90.000000
 _Occlusion ("'Occlusion Strength' {Min:0, Max:1}", Float) = 1.000000
 _BumpScale ("'Normal Strength' {}", Float) = 1.000000
 _PrimaryAnisoProperties ("'Primary Highlight' {Section:{126, 92, 41}}", Float) = 0.000000
 _HighlightTint0 ("'Tint' {}", Color) = (1.000000,1.000000,1.000000,1.000000)
 _HighlightWidth0 ("'Width' {Min:0, Max:1}", Float) = 0.250000
 _HighlightShift0 ("'Shift' {}", Float) = 0.000000
 _SecondaryAnisoProperties ("'Secondary Highlight' {Section:{126, 118, 41}}", Float) = 0.000000
 _HighlightTint1 ("'Tint' {}", Color) = (1.000000,1.000000,1.000000,1.000000)
 _HighlightWidth1 ("'Width' {Min:0, Max:1}", Float) = 0.250000
 _HighlightShift1 ("'Shift' {}", Float) = 0.000000
[Toggle(_DECAL_ON)]  _Decal ("'Decal' {Feature:{41, 126, 75}}", Float) = 0.000000
 _DecalColor ("'Tint' {}", Color) = (1.000000,1.000000,1.000000,1.000000)
 _DecalTex ("'Base Color(RGB) Opacity(A)' {Visualize:{RGB, A}}", 2D) = "black" { }
 _DecalTexUV ("UV Set", Float) = 0.000000
 _DecalWeight ("'Weight' {Min:0, Max:1}", Float) = 1.000000
 _DecalSpecularity ("'Specularity' {Min:0, Max:1}", Float) = 0.500000
 _DecalAlphaVertexTint ("'Vertex Alpha Tint' {Min:0, Max:1}", Float) = 0.000000
[Toggle(_EMISSION)]  _Emission ("'Emission' {Feature:{41, 126, 101}}", Float) = 0.000000
[HDR] [LM_Emission]  _EmissionColor ("'Tint' {}", Color) = (1.000000,1.000000,1.000000,1.000000)
[LM_Emission]  _EmissionMap ("'Mask(RGB)' {Visualize:{RGB}, Parent:_MainTex}", 2D) = "white" { }
 _IncandescenceMap ("'Effect(RGB)' {Visualize:{RGB}}", 2D) = "white" { }
 _IncandescenceMapVelocity ("Scroll", Vector) = (0.000000,0.000000,0.000000,0.000000)
 _IncandescenceMapUV ("UV Set", Float) = 0.000000
[Gamma]  _EmissionWeight ("'Weight' {Min:0, Max:1}", Float) = 1.000000
[Toggle(_RIM_ON)]  _Rim ("'Rim Emission' {Feature:{41, 125, 126}}", Float) = 0.000000
[HDR]  _RimColor ("'Tint' {}", Color) = (1.000000,1.000000,1.000000,1.000000)
 _RimTex ("'Effect(RGB)' {Visualize:{RGB}}", 2D) = "white" { }
 _RimTexVelocity ("Scroll", Vector) = (0.000000,0.000000,0.000000,0.000000)
 _RimTexUV ("UV Set", Float) = 0.000000
[Gamma]  _RimWeight ("'Weight' {Min:0, Max:1}", Float) = 1.000000
[Gamma]  _RimBias ("'Fill' {Min:0, Max:1}", Float) = 0.000000
 _RimPower ("'Falloff' {Min:0.01}", Float) = 4.000000
[Toggle(_DISSOLVE_ON)]  _Dissolve ("'Dissolve' {Feature:{41, 100, 126}}", Float) = 0.000000
[HDR]  _DissolveGlowColor ("'Glow Tint' {}", Color) = (1.000000,1.000000,1.000000,1.000000)
 _DissolveTex ("'Glow Color(RGB) Opacity(A)' {Visualize:{RGB, A}}", 2D) = "white" { }
 _DissolveTexUV ("UV Set", Float) = 0.000000
 _DissolveCutoff ("'Cutoff' {Min:0, Max:1}", Float) = 0.000000
[Gamma]  _DissolveGlowWeight ("'Glow Weight' {Min:0, Max:1}", Float) = 1.000000
 _DissolveEdgeWidth ("'Glow Width' {Min:0, Max:1}", Float) = 0.010000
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