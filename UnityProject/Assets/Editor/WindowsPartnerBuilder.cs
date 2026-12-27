using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text.RegularExpressions;
using UnityEditor;
using UnityEditor.Build;
using UnityEngine;
using Object = UnityEngine.Object;

public static class WindowsPartnerBuilder
{
    const string Base = "Assets/Bundles/assetbundle/prefabs/chara/male/";
    static T Asset<T>(string path) where T : Object
    {
        var obj = AssetDatabase.LoadAssetAtPath<T>(path);
        if (!obj) throw new BuildFailedException("PC_PARTNER missing " + path);
        return obj;
    }

    // p_cm_anim contains two duplicate Transform file IDs. Reconstruct only its
    // transform hierarchy, resolving each parent by both directions of the link.
    sealed class Bone
    {
        public string id, parent, text;
        public Transform node;
        public float[] Values(string field)
        {
            string values = Regex.Match(text, "m_Local"+field+@": \{([^}]+)\}").Groups[1].Value;
            return values.Split(',').Select(v=>float.Parse(v.Split(':')[1],CultureInfo.InvariantCulture)).ToArray();
        }
    }

    static Dictionary<string, Transform> ReadBones(Transform root)
    {
        var text = File.ReadAllText(Base+"cm_base/p_cm_anim.prefab").Replace("\r","");
        var blocks = Regex.Split(text,@"(?m)^--- !u!");
        var names = new Dictionary<string,string>();
        var bones = new List<Bone>();
        foreach (var b in blocks)
        {
            var match = Regex.Match(b,@"^([14]) &(\d+)\n");
            if (!match.Success) continue;
            string id = match.Groups[2].Value;
            if (b[0]=='1') names.Add(id, Regex.Match(b,@"m_Name: (\w+)").Groups[1].Value);
            else bones.Add(new Bone { id=id, text=b, parent=Regex.Match(b,@"m_Father: \{fileID: (\d+)\}").Groups[1].Value });
        }
        if (bones.Count != 409 || names.Count != bones.Count)
            throw new BuildFailedException("PC_PARTNER invalid p_cm_anim");
        foreach (var b in bones)
        {
            string name = names[Regex.Match(b.text,@"m_GameObject: \{fileID: (\d+)\}").Groups[1].Value];
            b.node = new GameObject(name) {layer=10}.transform;
            b.node.SetParent(root,false);
        }
        foreach (var b in bones)
        {
            if (b.parent!="0")
            {
                var parent = bones.Single(x=>x.id==b.parent && x.text.Contains("- {fileID: "+b.id+"}"));
                b.node.SetParent(parent.node,false);
            }
            var p=b.Values("Position"); var q=b.Values("Rotation"); var s=b.Values("Scale");
            b.node.SetLocalPositionAndRotation(new Vector3(p[0],p[1],p[2]),new Quaternion(q[0],q[1],q[2],q[3]));
            b.node.localScale = new Vector3(s[0],s[1],s[2]);
        }
        return bones.ToDictionary(b=>b.node.name,b=>b.node);
    }

    public static WindowsPartner Attach(LessonPlayer female,int id)
    {
        if (id!=15 && id!=16 && id!=19)
        {
            Debug.Log("PC_PARTNER no paired controller for scene "+id);
            return null;
        }
        var root = new GameObject("PC Partner BodyTop");
        var p = root.AddComponent<WindowsPartner>();
        p.eye = female.eye;
        p.sceneId = id;
        var bones = ReadBones(root.transform);
        p.rig = bones["p_cm_anim"].gameObject;
        // Standalone Unity requires an Animator on the exact object given to
        // SampleAnimation for non-legacy clips. The sibling controller only
        // resolves blend weights and cannot satisfy this requirement.
        var sampler = p.rig.AddComponent<Animator>();
        sampler.applyRootMotion = false;
        sampler.cullingMode = AnimatorCullingMode.AlwaysAnimate;
        sampler.enabled = false;
        p.bones = bones.Values.Where(t=>t!=p.rig.transform).ToArray();
        p.head = bones["cm_J_Head"];
        p.left = bones["cm_J_Hand_L"];
        p.right = bones["cm_J_Hand_R"];
        var source = Asset<GameObject>(Base+"cm_base/p_cm_body_"+(id==19?"01":"00")+".prefab");
        var parts = new List<SkinnedMeshRenderer>();
        // CharMaleBody.Load reparents the body to BodyTop and remaps it by name.
        // Retain only the active PC body passes; no optional anatomy or effects.
        foreach (var original in source.GetComponentsInChildren<SkinnedMeshRenderer>(true))
        {
            if (original.name!="O_body" && original.name!="O_body_ura") continue;
            var part = Object.Instantiate(original, root.transform, false);
            part.name = original.name;
            part.bones = original.bones.Select(t=>bones[t.name]).ToArray();
            part.rootBone = bones["cm_J_Hips"];
            part.updateWhenOffscreen = true;
            if (!part.sharedMesh || !part.sharedMaterial || part.bones.Length!=part.sharedMesh.bindposes.Length)
                throw new BuildFailedException("PC_PARTNER incomplete "+part.name);
            parts.Add(part);
        }
        if (parts.Count!=(id==19?1:2)) throw new BuildFailedException("PC_PARTNER missing body passes");
        p.parts=parts.ToArray();
        p.surface=Asset<Shader>("Assets/Shader/VisionRoom.shader");
        if (id==19)
        {
            p.thirdHead=Object.Instantiate(Asset<GameObject>(Base+"cm_head_00/p_cm_head_01.prefab"),bones["cm_J_Head_s"],false);
            foreach (var script in p.thirdHead.GetComponentsInChildren<MonoBehaviour>(true).Reverse())
                if (script) Object.DestroyImmediate(script);
            foreach (var r in p.thirdHead.GetComponentsInChildren<Renderer>(true))
            {
                if (!r.sharedMaterial) r.enabled=false;
                if (r is SkinnedMeshRenderer skin) skin.updateWhenOffscreen=true;
            }
        }
        p.machine=new GameObject("PC partner state machine").AddComponent<Animator>();
        p.machine.transform.SetParent(root.transform,false);
        p.machine.applyRootMotion=false;
        p.machine.cullingMode=AnimatorCullingMode.AlwaysAnimate;
        foreach (var r in p.parts) r.enabled=false;
        if (p.thirdHead) p.thirdHead.SetActive(false);
        Debug.Log($"PC_PARTNER scene={id} bones={bones.Count} model={source.name} passes={parts.Count} thirdHead={id==19}");
        return p;
    }
}
