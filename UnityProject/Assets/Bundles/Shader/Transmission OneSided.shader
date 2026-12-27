Shader "Alloy/Transmission/OneSided" {
Properties {
 _Mode ("'Rendering Mode' {RenderingMode:{Opaque:{_Cutoff}, Cutout:{}, Fade:{_Cutoff}, Transparent:{_Cutoff}}}", Float) = 0.000000
 _SrcBlend ("__src", Float) = 0.000000
 _DstBlend ("__dst", Float) = 0.000000
 _ZWrite ("__zw", Float) = 1.000000
[LM_TransparencyCutOff]  _Cutoff ("'Alpha Cutoff' {Min:0, Max:1}", Float) = 0.500000
 _Lightmapping ("'GI' {LightmapEmissionProperty:{}}", Float) = 1.000000
[Enum(Front, 1, Back, 2)]  _ShadowCullMode ("'Shadow Cull Mode' {Dropdown:{Off:{}, Front:{}, Back:{}}}", Float) = 2.000000
 _MainTextures ("'Main Textures' {Section:{126, 41, 41}}", Float) = 0.000000
[KeywordEnum(PackedMapAlpha, BaseColorAlpha)]  _MainRoughnessSource ("'Roughness Source' {Dropdown:{PackedMapAlpha:{}, BaseColorAlpha:{_SpecTex,_Occlusion}}}", Float) = 0.000000
[LM_Albedo] [LM_Transparency]  _Color ("'Tint' {}", Color) = (1.000000,1.000000,1.000000,1.000000)
[LM_MasterTilingOffset] [LM_Albedo]  _MainTex ("'Base Color(RGB) Opacity(A)' {Visualize:{RGB, A}}", 2D) = "white" { }
 _MainTexVelocity ("Scroll", Vector) = (0.000000,0.000000,0.000000,0.000000)
 _MainTexUV ("UV Set", Float) = 0.000000
[LM_Metallic]  _SpecTex ("'Metal(R) AO(G) Spec(B) Rough(A)' {Visualize:{R, G, B, A}, Parent:_MainTex}", 2D) = "white" { }
[LM_NormalMap]  _BumpMap ("'Normals' {Visualize:{NRM}, Parent:_MainTex}", 2D) = "bump" { }
 _BaseColorVertexTint ("'Vertex Color Tint' {Min:0, Max:1}", Float) = 0.000000
 _MainPhysicalProperties ("'Main Physical Properties' {Section:{126, 66, 41}}", Float) = 0.000000
[LM_Metallic]  _Metal ("'Metallic' {Min:0, Max:1}", Float) = 1.000000
 _Specularity ("'Specularity' {Min:0, Max:1}", Float) = 1.000000
 _Roughness ("'Roughness' {Min:0, Max:1}", Float) = 1.000000
 _Occlusion ("'Occlusion Strength' {Min:0, Max:1}", Float) = 1.000000
 _BumpScale ("'Normal Strength' {}", Float) = 1.000000
 _TransmissionProperties ("'Transmission' {Section:{126, 118, 41}}", Float) = 0.000000
 _TransTex ("'Transmission(G)' {Visualize:{RGB}, Parent:_MainTex}", 2D) = "white" { }
[Gamma]  _TransScale ("'Weight' {Min:0, Max:1}", Float) = 1.000000
[Toggle(_PARALLAX_ON)]  _ParallaxT ("'Parallax' {Feature:{109, 126, 41}}", Float) = 0.000000
[KeywordEnum(Parallax, POM)]  _BumpMode ("'Mode' {Dropdown:{Parallax:{_MinSamples, _MaxSamples}, POM:{}}}", Float) = 0.000000
 _ParallaxMap ("'Heightmap(G)' {Visualize:{G}, Parent:_MainTex}", 2D) = "black" { }
 _Parallax ("'Height' {Min:0, Max:0.08}", Float) = 0.020000
 _MinSamples ("'Min Samples' {Min:1}", Float) = 4.000000
 _MaxSamples ("'Max Samples' {Min:1}", Float) = 20.000000
[Toggle(_AO2_ON)]  _AO2 ("'AO2' {Feature:{83, 126, 41}}", Float) = 0.000000
 _Ao2Map ("'AO2(G)' {Visualize:{RGB}}", 2D) = "white" { }
 _Ao2MapUV ("UV Set", Float) = 1.000000
 _Ao2Occlusion ("'Occlusion Strength' {Min:0, Max:1}", Float) = 1.000000
[Toggle(_DETAIL_ON)]  _DetailT ("'Detail' {Feature:{57, 126, 41}}", Float) = 0.000000
 _DetailMask ("'Mask(A)' {Visualize:{A}, Parent:_MainTex}", 2D) = "white" { }
[Enum(Mul, 0, MulX2, 1)]  _DetailMode ("'Color Mode' {Dropdown:{Mul:{}, MulX2:{}}}", Float) = 0.000000
 _DetailAlbedoMap ("'Color(RGB)' {Visualize:{RGB}}", 2D) = "white" { }
 _DetailAlbedoMapVelocity ("Scroll", Vector) = (0.000000,0.000000,0.000000,0.000000)
 _DetailAlbedoMapUV ("UV Set", Float) = 0.000000
 _DetailMaterialMap ("'AO(G) Variance(A)' {Visualize:{G, A}, Parent:_DetailAlbedoMap}", 2D) = "white" { }
 _DetailNormalMap ("'Normals' {Visualize:{NRM}, Parent:_DetailAlbedoMap}", 2D) = "bump" { }
 _DetailWeight ("'Weight' {Min:0, Max:1}", Float) = 1.000000
 _DetailOcclusion ("'Occlusion Strength' {Min:0, Max:1}", Float) = 1.000000
 _DetailNormalMapScale ("'Normal Strength' {}", Float) = 1.000000
[Toggle(_TEAMCOLOR_ON)]  _TeamColor ("'Team Color' {Feature:{41, 126, 50}}", Float) = 0.000000
 _TeamColorMaskMap ("'Masks(RGBA)' {Visualize:{R, G, B, A}, Parent:_MainTex}", 2D) = "black" { }
 _TeamColorMasksAsTint ("'Masks as Tint?' {Toggle:{On:{_TeamColorMasks, _TeamColor0, _TeamColor1, _TeamColor2, _TeamColor3}, Off:{}}}", Float) = 0.000000
 _TeamColorMasks ("'Mask' {Vector:Mask}", Vector) = (1.000000,1.000000,1.000000,0.000000)
 _TeamColor0 ("'Tint R' {}", Color) = (1.000000,0.000000,0.000000,1.000000)
 _TeamColor1 ("'Tint G' {}", Color) = (0.000000,1.000000,0.000000,1.000000)
 _TeamColor2 ("'Tint B' {}", Color) = (0.000000,0.000000,1.000000,1.000000)
 _TeamColor3 ("'Tint A' {}", Color) = (0.500000,0.500000,0.500000,1.000000)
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