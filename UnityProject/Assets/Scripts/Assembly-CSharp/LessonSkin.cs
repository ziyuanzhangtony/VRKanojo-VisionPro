using UnityEngine;

// Run before the hair and eyelid passes. Keep the PC textures on each
// surface and use a common light response for the face and exposed skin.
[DefaultExecutionOrder(-60)]
public sealed class LessonSkin : MonoBehaviour
{
    public Shader skinShader;
    public SkinnedMeshRenderer face, neckAndHands;
    public SkinnedMeshRenderer[] outfitParts;
    readonly System.Collections.Generic.Dictionary<Material,Material> instances =
        new System.Collections.Generic.Dictionary<Material,Material>();
    public static bool IsBodySlot(string name) =>
        name=="sakura_m_body_bace" || name=="sakura_m_body_nip";

    void Awake()
    {
        if (!skinShader || !skinShader.isSupported)
        {
            UnityEngine.Debug.LogError("Study skin shader unavailable");
            return;
        }
        int faceCount=Install(face,true);
        int bodyCount=neckAndHands ? Install(neckAndHands,false) : 0;
        if(outfitParts!=null)
            foreach(var renderer in outfitParts) bodyCount+=Install(renderer,false);
        UnityEngine.Debug.Log($"LESSON_SKIN face={faceCount>0} body={bodyCount>0} colorSpace={QualitySettings.activeColorSpace} bodySlots={bodyCount} instances={instances.Count} shader={skinShader.name}");
    }

    int Install(SkinnedMeshRenderer target, bool isFace)
    {
        int count=0;
        var materials = target.sharedMaterials;
        for (int i = 0; i < materials.Length; ++i)
        {
            var source = materials[i];
            if (!source || !(isFace ? source.name=="sakura_m_face" : IsBodySlot(source.name))) continue;
            if(!instances.TryGetValue(source,out var copy))
            {
                copy = new Material(source) { shader = skinShader };
                // The study skybox uses a different PC reflection probe.
                if(gameObject.scene.name=="VK_Adv" || gameObject.scene.name=="Interactive")
                    copy.SetVector("_StudyBalance",new Vector4(1.347f,1.273f,1.151f,1f));
                copy.renderQueue = (int)UnityEngine.Rendering.RenderQueue.Geometry;
                instances.Add(source,copy);
            }
            materials[i] = copy;
            count++;
        }
        if(count==0) UnityEngine.Debug.LogError("Missing skin slot on " + target.name);
        else target.sharedMaterials = materials;
        return count;
    }

    void OnDestroy()
    {
        foreach(var copy in instances.Values) if(copy) Destroy(copy);
        instances.Clear();
    }
}
