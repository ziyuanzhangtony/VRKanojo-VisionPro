using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;

// Reuse the UV atlas table that ships on Map00. Only the room's runtime
// materials are replaced. Other prefabs may share the exported shader assets.
[DisallowMultipleComponent, RequireComponent(typeof(LightmapPrefab))]
public sealed class VisionRoomLighting : MonoBehaviour
{
    public LightMapDataObject lighting;
    public Shader roomShader;
    public Shader dustShader;

    readonly Dictionary<Material, Material> materials = new Dictionary<Material, Material>();

    void Awake()
    {
        if (!lighting || !roomShader || !roomShader.isSupported || !dustShader || !dustShader.isSupported ||
            lighting.light == null ||
            lighting.light.Length == 0 || Array.Exists(lighting.light, t => !t))
            throw new InvalidOperationException("Missing room shader or lightmap");

        lighting.Change();
        GetComponent<LightmapPrefab>().Resetup();

        int baked = 0;
        var block = new MaterialPropertyBlock();
        foreach (var renderer in GetComponentsInChildren<MeshRenderer>(true))
        {
            int index = renderer.lightmapIndex;
            if (index >= lighting.light.Length)
                throw new InvalidOperationException($"Bad lightmap index {index} on {renderer.name}");
            if (index >= 0)
            {
                renderer.GetPropertyBlock(block);
                block.SetTexture("_RoomLightmap", lighting.light[index]);
                block.SetVector("_RoomAtlas", renderer.lightmapScaleOffset);
                block.SetFloat("_HasLightmap", 1);
                var mesh = renderer.GetComponent<MeshFilter>().sharedMesh;
                block.SetFloat("_UsePrimaryUV", mesh.HasVertexAttribute(VertexAttribute.TexCoord1) ? 0 : 1);
                renderer.SetPropertyBlock(block);
                baked++;
            }
            var slots = renderer.sharedMaterials;
            for (int i = 0; i < slots.Length; i++)
            {
                Material src = slots[i];
                if (!src || !src.HasProperty("_MainTex")) continue;
                if (!materials.TryGetValue(src, out var copy))
                {
                    copy = new Material(src) { shader = roomShader };
                    int mode = src.HasProperty("_Mode") ? (int)src.GetFloat("_Mode") : 0;
                    // The exported leaf shader omits _Mode and _Cull even though
                    // its material carries alpha-test and two-sided foliage.
                    bool foliage = src.shader.name == "Shader Forge/PBRsp_alpha_culloff";
                    if (foliage) mode = 1;
                    bool transparent = mode >= 2;
                    copy.SetInt("_Cull", (int)(foliage || src.shader.name.Contains("culloff") ? CullMode.Off : CullMode.Back));
                    copy.SetInt("_SrcBlend", (int)(transparent ? BlendMode.SrcAlpha : BlendMode.One));
                    copy.SetInt("_DstBlend", (int)(transparent ? BlendMode.OneMinusSrcAlpha : BlendMode.Zero));
                    copy.SetInt("_ZWrite", transparent ? 0 : 1);
                    copy.SetFloat("_Clip", foliage ? 0.5f : mode == 1 ? src.GetFloat("_Cutoff") : -1);
                    if (foliage)
                    {
                        copy.SetTexture("_EmissionMap", src.mainTexture);
                        copy.SetColor("_EmissionColor", Color.white);
                    }
                    copy.SetFloat("_Transparent", transparent ? 1 : 0);
                    copy.renderQueue = (int)(transparent ? RenderQueue.Transparent :
                        mode == 1 ? RenderQueue.AlphaTest : RenderQueue.Geometry);
                    materials.Add(src, copy);
                }
                slots[i] = copy;
            }
            renderer.sharedMaterials = slots;
        }
        int dust = 0;
        foreach (var particles in GetComponentsInChildren<ParticleSystemRenderer>(true))
        {
            var source = particles.sharedMaterial;
            if (!source || source.name != "dust_particle") continue;
            if (!materials.TryGetValue(source, out var additive))
            {
                additive = new Material(dustShader) { mainTexture = source.mainTexture };
                materials.Add(source, additive);
            }
            particles.sharedMaterial = additive;
            dust++;
        }
        Debug.Log($"ROOM_LIGHTING dust={dust} maps={lighting.light.Length} baked={baked} materials={materials.Count} format={lighting.light[0].format} cube={lighting.cubemap != null}");
    }

    void OnDestroy()
    {
        foreach (var m in materials.Values) Destroy(m);
        materials.Clear();
    }
}
