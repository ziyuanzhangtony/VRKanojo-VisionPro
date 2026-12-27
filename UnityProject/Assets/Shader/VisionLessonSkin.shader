Shader "VRK/Study Skin"
{
    Properties
    {
        _MainTex ("Skin RGB, transmission A", 2D) = "white" {}
        _Color ("Base tint", Color) = (1,1,1,1)
        _BumpMap ("Normal", 2D) = "bump" {}
        _BumpScale ("Normal strength", Float) = 1
        _SpecTex ("AO G, specular B, roughness A", 2D) = "white" {}
        _Specularity ("Specular strength", Float) = 1
        _Roughness ("Roughness", Float) = .438
        _SssBrdfTex ("Diffuse scattering on ring", 2D) = "white" {}
        _SssScale ("Scattering", Float) = 1
        _SssMaskCutoff ("Scattering threshold", Float) = .33
        _SssBumpBlur ("Diffuse normal blur", Float) = .7
        _SssColorBleedAoWeights ("Ambient scatter", Vector) = (.4,.15,.13,0)
        // Scene-specific linear gains calibrated against the PC player with
        // Setting_2. Do not apply its full-frame grade to the room or clothing.
        _StudyBalance ("Skin light balance", Vector) = (1.57,1.33,1.1,1)
    }
    SubShader
    {
        Tags { "Queue"="Geometry" "RenderType"="Opaque" }
        CGINCLUDE
        #include "UnityCG.cginc"
        #include "Lighting.cginc"
        #include "AutoLight.cginc"
        sampler2D _MainTex, _BumpMap, _SpecTex, _SssBrdfTex;
        float4 _MainTex_ST;
        half4 _Color, _StudyBalance, _SssColorBleedAoWeights;
        half _BumpScale, _Specularity, _Roughness, _SssBumpBlur, _SssScale, _SssMaskCutoff;
        struct v2f
        {
            float4 pos : SV_POSITION;
            float2 uv : TEXCOORD0;
            float3 world : TEXCOORD1;
            half3 normal : TEXCOORD2;
            half3 tangent : TEXCOORD3;
            half3 bitangent : TEXCOORD4;
            UNITY_LIGHTING_COORDS(5,6)
            UNITY_VERTEX_OUTPUT_STEREO
        };
        v2f vert(appdata_full v)
        {
            v2f o;
            UNITY_SETUP_INSTANCE_ID(v);
            UNITY_INITIALIZE_OUTPUT(v2f, o);
            UNITY_INITIALIZE_VERTEX_OUTPUT_STEREO(o);
            o.pos = UnityObjectToClipPos(v.vertex);
            o.world = mul(unity_ObjectToWorld, v.vertex).xyz;
            o.uv = TRANSFORM_TEX(v.texcoord, _MainTex);
            o.normal = UnityObjectToWorldNormal(v.normal);
            o.tangent = UnityObjectToWorldDir(v.tangent.xyz);
            o.bitangent = cross(o.normal, o.tangent) * (v.tangent.w * unity_WorldTransformParams.w);
            UNITY_TRANSFER_LIGHTING(o, v.texcoord1.xy);
            return o;
        }

        // AssetRipper imported packed data and the LUT as sRGB sprites. Undo
        // the hardware decode only for these channels, never for skin albedo.
        half4 packedData(half4 v)
        {
            #ifndef UNITY_COLORSPACE_GAMMA
                v.rgb = LinearToGammaSpace(v.rgb);
            #endif
            return v;
        }

        half4 frag(v2f i) : SV_Target
        {
            UNITY_SETUP_STEREO_EYE_INDEX_POST_VERTEX(i);
            half4 base = tex2D(_MainTex, i.uv) * _Color;
            half4 surface = packedData(tex2D(_SpecTex, i.uv));
            half2 slope = (packedData(tex2D(_BumpMap, i.uv)).rg * 2 - 1) * _BumpScale;
            half3 n = normalize(i.normal);
            half3 detail = normalize(n * sqrt(saturate(1 - dot(slope,slope))) +
                                     i.tangent * slope.x + i.bitangent * slope.y);
            half3 diffuseN = normalize(lerp(detail, n, _SssBumpBlur));
            half3 L = normalize(UnityWorldSpaceLightDir(i.world));
            half3 V = normalize(UnityWorldSpaceViewDir(i.world));
            half nl = dot(diffuseN, L);
            half transmit = saturate(base.a / max(.01h, _SssMaskCutoff));
            // Estimate curvature in world units so the sampling radius is
            // independent of the camera distance and the render resolution.
            float curvature = length(fwidth(n)) / max(.00001, length(fwidth(i.world)));
            half2 lutUV = half2(nl * .498h + .5h, clamp(.012 * curvature, .02, .94));
            half3 wrap = packedData(tex2D(_SssBrdfTex, lutUV)).rgb;
            half3 diffuse = lerp(saturate(nl).xxx, wrap, transmit * _SssScale);
            half3 ao = lerp(surface.ggg, half3(1,1,1), _SssColorBleedAoWeights.rgb);
            half3 direct = _LightColor0.rgb;
            UNITY_LIGHT_ATTENUATION(atten, i, i.world);
            direct *= atten;
            // Warm scatter in the penumbra, closer to neutral under the key.
            // Keep this response light-relative when the head turns.
            half key = smoothstep(.52h,.98h,nl);
            half3 balance = lerp(half3(1,.845,.735), half3(1,1.105,1.18), key);
            half3 irradiance = direct * diffuse * balance;
            #if defined(UNITY_PASS_FORWARDBASE)
                half3 ambient = max(0, ShadeSH9(half4(diffuseN,1)));
                irradiance += ambient * ao * half3(1,.885,.75);
            #endif
            half3 skin = base.rgb * irradiance * _StudyBalance.rgb;

            // GGX with the authored specular and roughness masks. Narrow
            // highlights stay on the lip and nose regions painted in the mask.
            float3 h = (float3)L + V;
            float nh = saturate(dot(detail,h) * rsqrt(max(1e-6, dot(h,h))));
            float rough = max(.21, surface.a * _Roughness);
            float a2 = rough * rough * rough * rough;
            float d = (nh * nh) * (a2 - 1) + 1;
            float distribution = a2 / max(.000001, UNITY_PI * d * d);
            // Unity's forward lights include the diffuse 1/pi normalization.
            // Compensate the specular lobe and use joint Smith visibility.
            float NoL = saturate(dot(detail,L));
            float NoV = max(.08, saturate(dot(detail,V)));
            float a = rough * rough;
            float visibility = .5 / max(.01, NoL * lerp(NoV,1,a) + NoV * lerp(NoL,1,a));
            half glint = .035h * _Specularity * surface.b * UNITY_PI *
                         distribution * visibility * NoL;
            return half4(skin + direct * glint, 1);
        }
        ENDCG
        Pass
        {
            Tags { "LightMode"="ForwardBase" }
            CGPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #pragma target 3.0
            #pragma multi_compile_fwdbase nolightmap nodirlightmap nodynlightmap novertexlight
            #pragma multi_compile_instancing
            ENDCG
        }
        Pass
        {
            Tags { "LightMode"="ForwardAdd" }
            ZWrite Off
            Blend One One
            CGPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #pragma target 3.0
            #pragma multi_compile_fwdadd
            #pragma multi_compile_instancing
            ENDCG
        }
        UsePass "Legacy Shaders/VertexLit/SHADOWCASTER"
    }
    Fallback "Diffuse"
}
