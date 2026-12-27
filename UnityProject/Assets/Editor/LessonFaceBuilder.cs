using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Text;
using System.Text.RegularExpressions;
using UnityEditor;
using UnityEditor.Build;
using UnityEngine;

public static class LessonFaceBuilder
{
    const string Source = "Assets/Bundles/AnimationClip/";
    const string Folder = "Assets/VisionLessonFaces";

    public static AnimationClip[] Resolve(GameObject faceMof)
    {
        if (!faceMof || !faceMof.GetComponent<Animator>())
            throw new BuildFailedException("Missing face_mof Animator required by SampleAnimation");
        if (!AssetDatabase.IsValidFolder(Folder))
            AssetDatabase.CreateFolder("Assets", "VisionLessonFaces");

        var shapes = new Dictionary<string, Dictionary<uint, string>>();
        foreach (var renderer in faceMof.GetComponentsInChildren<SkinnedMeshRenderer>(true))
        {
            var mesh = renderer.sharedMesh;
            if (!mesh || mesh.blendShapeCount == 0) continue;
            var names = new Dictionary<uint, string>();
            for (int i = 0; i < mesh.blendShapeCount; i++)
            {
                string name = mesh.GetBlendShapeName(i);
                names.Add(unchecked((uint)Animator.StringToHash(name)), name);
            }
            shapes.Add(AnimationUtility.CalculateTransformPath(renderer.transform, faceMof.transform), names);
        }

        // FaceAnimeName entries for ADV 014..018. End_7 reuses the study idle from 002.
        var ids = new[] { "014_10", "015_00", "016_00", "017_00", "002_00" };
        var clips = new AnimationClip[ids.Length];
        for (int i = 0; i < clips.Length; i++)
        {
            string file = "vk_face_00_" + ids[i] + ".anim";
            string yaml = File.ReadAllText(Source + file);
            int count = 0;
            // Only repair the named mesh properties. The native binding hashes,
            // jaw and eyebrow transform paths and authored tangents are intact.
            string resolved = Regex.Replace(yaml,
                @"blendShape\.path_0x([0-9a-fA-F]{1,8})_\w+(?=\r?\n    path: ([^\r\n]+))", match =>
                {
                    string path = match.Groups[2].Value;
                    uint hash = uint.Parse(match.Groups[1].Value, NumberStyles.HexNumber, CultureInfo.InvariantCulture);
                    if (!shapes.TryGetValue(path, out var names) || !names.TryGetValue(hash, out string name))
                        throw new BuildFailedException($"Unresolved {file}: {path} {match.Value}");
                    count++;
                    return "blendShape." + name;
                });
            if (count != (i == 1 ? 53 : 49) || resolved.Contains("blendShape.path_0x"))
                throw new BuildFailedException($"Incomplete blend shape bindings in {file}: {count}");
            foreach (Match m in Regex.Matches(resolved, @"(?m)^    path: ([^\r\n]+)"))
                if (!faceMof.transform.Find(m.Groups[1].Value))
                    throw new BuildFailedException($"Missing face path {m.Groups[1].Value} for {file}");

            string target = Folder + "/" + file;
            if (!File.Exists(target) || File.ReadAllText(target) != resolved)
            {
                File.WriteAllText(target, resolved, new UTF8Encoding(false));
                AssetDatabase.ImportAsset(target, ImportAssetOptions.ForceSynchronousImport | ImportAssetOptions.ForceUpdate);
            }
            clips[i] = AssetDatabase.LoadAssetAtPath<AnimationClip>(target);
            if (!clips[i] || clips[i].length <= 0f)
                throw new BuildFailedException("Cannot load " + target);
            UnityEngine.Debug.Log($"LESSON_FACE clip={file} shapes={count} duration={clips[i].length:F3}");
        }
        return clips;
    }
}
