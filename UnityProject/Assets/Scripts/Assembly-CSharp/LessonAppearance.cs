using System.Collections.Generic;
using UnityEngine;

// Only this scene's renderer instances receive the compatibility passes. The
// PC face mesh, base skin, eyes, UVs, texture files and source materials stay intact.
// Prepare before the original SetRenderQueue.Awake applies per-card queues.
[DefaultExecutionOrder(-50)]
public sealed class LessonAppearance : MonoBehaviour
{
    public Shader strands, overlay;
    readonly Dictionary<Material, Material> copies = new Dictionary<Material, Material>();

    void Awake()
    {
        int cards = 0, overlays = 0, hidden = 0;
        foreach (var skin in GetComponentsInChildren<Renderer>(true))
        {
            if (skin is SkinnedMeshRenderer mesh) mesh.updateWhenOffscreen = true;
            var slots = skin.sharedMaterials;
            bool changed = false;
            for (int i = 0; i < slots.Length; i++)
            {
                var src = slots[i];
                if (!src) continue;
                string name = src.name;
                bool hair = name.StartsWith("sakura_m_hair_0");
                // CharFileInfoStatusFemale starts at zero tears and blush.
                bool off = name.StartsWith("sakura_m_face_hohoaka") || name.StartsWith("sakura_m_face_namida");
                bool layer = off || name.StartsWith("sakura_m_face_matuge") || name.StartsWith("sakura_m_face_mayuge")
                    || name.StartsWith("sakura_m_face_eye_hi") || name.StartsWith("sakura_m_face_eye_shadow");
                if (!hair && !layer) continue;
                if (!copies.TryGetValue(src, out var mat))
                {
                    // Keep the PC material's saved properties, including texture
                    // scale/offset, emission, eyelash opacity and alpha threshold.
                    mat = new Material(src) { shader = hair ? strands : overlay };
                    mat.renderQueue = hair ? 2450 : 3000;
                    // The original overlay and hair opacity are authored separately.
                    // The cutout underlay writes depth, the fine fringe blends above it.
                    if (hair)
                    {
                        bool fringe = name == "sakura_m_hair_00";
                        mat.SetFloat("_Cull", name.StartsWith("sakura_m_hair_00_u") ? 2f : 0f);
                        mat.SetFloat("_Fringe", fringe ? 1 : 0);
                        if (fringe) mat.renderQueue = 3000;
                        UnityEngine.Debug.Log($"LESSON_HAIR_MAT {name} clip={mat.GetFloat("_Cutoff"):F3}");
                    }
                    if (off) mat.color = Color.clear;
                    if (name.Contains("matuge")) UnityEngine.Debug.Log($"LESSON_LASH {name} alpha={mat.color.a:F3}");
                    copies.Add(src, mat);
                }
                if (hair) cards++;
                if (layer) overlays++;
                if (off) hidden++;
                slots[i] = mat;
                changed = true;
            }
            if (changed) skin.sharedMaterials = slots;
        }
        if (overlays != 9 || hidden != 3) UnityEngine.Debug.LogWarning($"Check study overlays {overlays} hidden {hidden}");
        UnityEngine.Debug.Log($"LESSON_APPEARANCE cards={cards} overlays={overlays} off={hidden} shaders={strands.isSupported && overlay.isSupported}");
    }

    void OnDestroy()
    {
        foreach (var mat in copies.Values) Destroy(mat);
    }
}
