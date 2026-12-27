using UnityEditor;
using UnityEditor.Build;
using UnityEngine;
using UnityEngine.Rendering;

public static class LessonIconsBuilder
{
    const string RigPath = "Assets/Resources/prefabs/VRKanojo_CameraRig.prefab";
    const string RootPath = "VRKanojo_Canvas/YesNo Root/Root/";

    static T Asset<T>(string path) where T : Object
    {
        var value = AssetDatabase.LoadAssetAtPath<T>(path);
        if (!value) throw new BuildFailedException("Cannot load " + path);
        return value;
    }

    public static LessonIcons Attach(Transform anchor)
    {
        var rig = Asset<GameObject>(RigPath);
        var icons = new GameObject("Lesson choices").AddComponent<LessonIcons>();
        icons.transform.SetParent(anchor, false);
        icons.unlit = Asset<Shader>("Assets/Shader/VisionRoom.shader");
        icons.lit = AssetDatabase.GetBuiltinExtraResource<Material>("Default-Material.mat");
        icons.affirmative = BuildIcon(rig.transform, icons.transform, "YES", "Yes", -.15f);
        icons.negative = BuildIcon(rig.transform, icons.transform, "NO", "No", .15f);
        icons.Hide();
        return icons;
    }

    static LessonIcons.Icon BuildIcon(Transform rig, Transform parent, string name, string prefix, float x)
    {
        var source = rig.Find(RootPath + name);
        if (!source) throw new BuildFailedException("Missing " + RootPath + name + " in " + RigPath);
        var holder = new GameObject(name + " pivot").transform;
        holder.SetParent(parent, false);
        holder.localPosition = Vector3.right * x;
        // The original scale clips grow the model from 0 to 10. Its mesh spans
        // -0.0686 to +0.1351 local Y including the raised lettering.
        holder.localScale = Vector3.one * (.207f / (10f * .2037f));
        var model = Object.Instantiate(source.gameObject, holder, false);
        model.name = name;
        model.transform.localPosition = Vector3.down * .077f;
        // Preserve the original inward-facing rotation and the complete bone
        // hierarchy. Neither the old animator nor DistansScale may drive it.
        foreach (var behaviour in model.GetComponentsInChildren<Behaviour>(true))
            Object.DestroyImmediate(behaviour);
        // Native clips require an Animator even for manual sampling in IL2CPP.
        model.AddComponent<Animator>().enabled = false;
        foreach (var t in model.GetComponentsInChildren<Transform>(true))
        {
            t.gameObject.layer = 0;
            GameObjectUtility.RemoveMonoBehavioursWithMissingScript(t.gameObject);
        }
        var skins = model.GetComponentsInChildren<SkinnedMeshRenderer>(true);
        if (skins.Length != 3) throw new BuildFailedException("Incomplete choice meshes on " + name);
        foreach (var skin in skins)
        {
            if (!skin.sharedMesh) throw new BuildFailedException("Missing mesh on " + skin.name);
            foreach (var mat in skin.sharedMaterials)
                if (!mat || !mat.mainTexture) throw new BuildFailedException("Missing choice material on " + skin.name);
            skin.updateWhenOffscreen = true;
            skin.shadowCastingMode = ShadowCastingMode.Off;
            skin.receiveShadows = false;
        }
        return new LessonIcons.Icon
        {
            model = model,
            enter = Asset<AnimationClip>("Assets/AnimationClip/" + prefix + " On.anim"),
            loop = Asset<AnimationClip>("Assets/AnimationClip/" + name + ".anim"),
            exit = Asset<AnimationClip>("Assets/AnimationClip/" + prefix + " Off.anim")
        };
    }
}
