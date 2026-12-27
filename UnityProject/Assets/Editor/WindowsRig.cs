using System;
using System.Collections.Generic;
using System.Globalization;
using UnityEditor;
using UnityEditor.Build;
using UnityEngine;

// Editor-only. Bake the Windows ADV proportions into the assembled scene
// instance before sampling the first motion, just like VK_AdvScene.Start.
public static class WindowsRig
{
    const string Table = "Assets/Bundles/assetbundle/scale/00/vk_scale_00.asset";

    public static void Apply(GameObject body)
    {
        if (!body || EditorUtility.IsPersistent(body) || !body.scene.IsValid())
            throw new BuildFailedException("WindowsRig requires a scene instance");
        ValidateBodyBones(body);
        var data = AssetDatabase.LoadAssetAtPath<ExcelData>(Table);
        if (!data || data.list == null || data.list.Count < 2 || data[0, 0] != "Transform")
            throw new BuildFailedException("Missing or invalid PC scale table: " + Table);

        // CharFemale.LoadScale skips the animation root and uses the first
        // active descendant of each name. Row order matters for repeated keys.
        var bones = new Dictionary<string, Transform>(StringComparer.Ordinal);
        foreach (var bone in body.GetComponentsInChildren<Transform>())
            if (bone != body.transform && !bones.ContainsKey(bone.name))
                bones.Add(bone.name, bone);

        int applied = 0, changed = 0, absent = 0;
        for (int i = 1; i < data.list.Count; i++)
        {
            var row = data.list[i]?.list;
            if (row == null || row.Count == 0 || string.IsNullOrEmpty(row[0])) continue;
            // The PC table also lists optional accessory and physics nodes.
            if (!bones.TryGetValue(row[0], out var bone)) { absent++; continue; }
            if (row.Count < 4)
                throw new BuildFailedException($"Incomplete {Table} row {i + 1} ({row[0]})");
            var scale = new Vector3();
            for (int axis = 0; axis < 3; axis++)
            {
                if (!float.TryParse(row[axis + 1], NumberStyles.Float, CultureInfo.InvariantCulture,
                                    out float value) || float.IsNaN(value) || float.IsInfinity(value))
                    throw new BuildFailedException($"Invalid {Table} row {i + 1} ({row[0]}) axis {axis}");
                scale[axis] = value;
            }
            applied++;
            if (bone.localScale.Equals(scale)) continue;
            bone.localScale = scale;
            changed++;
        }

        // The comparison capture measured both P_face and the head socket at
        // 0.9888, with the authored -2 mm attachment to the socket intact.
        if (!bones.TryGetValue("cf_N_height", out var height) ||
            !bones.TryGetValue("cf_J_Head_s", out var socket) ||
            !bones.TryGetValue("p_cf_head_bone", out var head) ||
            !bones.TryGetValue("P_face", out var face) ||
            head.parent != socket || !face.IsChildOf(head) ||
            Mathf.Abs(head.localPosition.y + .002f) > .00001f)
            throw new BuildFailedException("Missing or displaced Windows ADV head attachment");
        CheckScale(height.name, height.localScale, .96f);
        CheckScale(socket.name, socket.localScale, 1.03f);
        CheckScale("world socket", socket.lossyScale, .9888f);
        CheckScale("world face", face.lossyScale, .9888f);
        UnityEngine.Debug.Log($"WINDOWS_RIG applied={applied} changed={changed} absent={absent} " +
            $"height={height.localScale:F5} socket={socket.localScale:F5} faceWorld={face.lossyScale:F5}");
    }

    // Two different transforms shared a file ID in the original extraction.
    // Check the renderer tables against each mesh, including the left elbow.
    static void ValidateBodyBones(GameObject body)
    {
        foreach(var skin in body.GetComponentsInChildren<SkinnedMeshRenderer>(true))
        {
            if(skin.name!="cf_O_body_00" && skin.name!="cf_O_body_01") continue;
            var joints=skin.bones;
            var mesh=skin.sharedMesh;
            string path=AssetDatabase.GetAssetPath(mesh);
            const string key="  m_BoneNameHashes:";
            string table=null;
            foreach(var line in System.IO.File.ReadLines(path))
                if(line.StartsWith(key,StringComparison.Ordinal)) { table=line.Substring(key.Length).Trim(); break; }
            if(string.IsNullOrEmpty(table) || table.Length!=8*joints.Length || mesh.bindposes.Length!=joints.Length)
                throw new BuildFailedException("Incomplete body joint table " + path);
            for(int i=0;i<joints.Length;i++)
            {
                uint expected=0;
                for(int j=0;j<4;j++) expected|=(uint)Convert.ToByte(table.Substring(i*8+j*2,2),16)<<(8*j);
                var joint=joints[i];
                if(!joint || unchecked((uint)Animator.StringToHash(AnimationUtility.CalculateTransformPath(joint,body.transform)))!=expected)
                    throw new BuildFailedException($"Invalid body joint {skin.name} index={i} expected={expected:x8}");
            }
        }
    }

    static void CheckScale(string name, Vector3 actual, float expected)
    {
        if (Vector3.Distance(actual, Vector3.one * expected) > .00002f)
            throw new BuildFailedException($"PC scale mismatch on {name}: {actual:F6}, expected {expected:F6}");
    }
}
