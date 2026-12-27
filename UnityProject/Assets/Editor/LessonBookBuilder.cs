using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using Object = UnityEngine.Object;

public static class LessonBookBuilder
{
    const string OriginalScene = "Assets/Scene/VK_Adv.unity";
    const string ClipFolder = "Assets/Bundles/AnimationClip/";
    const string OutputFolder = "Assets/VisionLessonBooks";
    const string Hips = "cf_J_Root/cf_N_height/cf_J_Hips/";
    const string Chest = Hips + "cf_J_Spine01/cf_J_Spine02/cf_J_Spine03/";

    static string Hand(string side) =>
        Chest + $"cf_J_ShoulderIK_{side}/cf_J_Shoulder_{side}/cf_J_ArmUp00_{side}/" +
        $"cf_J_ArmLow01_{side}/cf_J_Hand_{side}/cf_J_Hand_s_{side}";

    public static LessonBooks Attach(GameObject body)
    {
        var books = body.GetComponent<LessonBooks>();
        if (books) return books;
        if (!AssetDatabase.IsValidFolder(OutputFolder))
            AssetDatabase.CreateFolder("Assets", "VisionLessonBooks");

        Scene source = SceneManager.GetSceneByPath(OriginalScene);
        bool openedHere = !source.isLoaded;
        if (openedHere) source = EditorSceneManager.OpenScene(OriginalScene, OpenSceneMode.Additive);
        try
        {
            var objects = source.GetRootGameObjects()
                .SelectMany(go => go.GetComponentsInChildren<Transform>(true))
                .Where(t => t.name.StartsWith("im_book_", StringComparison.Ordinal))
                .ToDictionary(t => t.name, t => t.gameObject);
            // The suffix is the command track, not a fixed attachment index.
            var bindings = new[]
            {
                CopyRig(objects["im_book_handR"], body, Hand("R"), 13, 13, 13, 13, 13),
                CopyRig(objects["im_book_handL"], body, Hand("L"), 14, 0, 15, 15, 0),
                CopyRig(objects["im_book_LagL"], body, Hips + "cf_J_Kosi01/cf_J_Kosi02/cf_J_LegUp00_L",
                        0, 0, 14, 14, 0)
            };
            books = body.AddComponent<LessonBooks>();
            books.bindings = bindings;
            books.Sample(15, 0f);
            Vector3 actual = bindings[0].book.parent.localPosition;
            if (Vector3.Distance(actual, new Vector3(.0943f, -.2575f, .0613f)) > .001f)
                throw new InvalidOperationException($"Lesson book 015 did not bind to book_top, sampled {actual}");
            UnityEngine.Debug.Log($"LESSON_BOOKS rigs=3 clips=10 pathsPerClip=44 book_top={actual}");
            return books;
        }
        finally
        {
            if (openedHere) EditorSceneManager.CloseScene(source, true);
        }
    }

    static LessonBooks.Binding CopyRig(GameObject original, GameObject body, string path, params int[] tracks)
    {
        Transform parent = body.transform.Find(path);
        if (!parent) throw new InvalidOperationException($"Missing lesson book attachment {path}");
        GameObject root = Object.Instantiate(original, parent, false);
        root.name = original.name;
        var animator = root.GetComponent<Animator>() ?? root.AddComponent<Animator>();
        animator.runtimeAnimatorController = null;
        animator.enabled = false;

        var binding = new LessonBooks.Binding
        {
            root = root,
            book = root.transform.Find("book_top/book_top_00"),
            renderers = root.GetComponentsInChildren<SkinnedMeshRenderer>(true)
        };
        if (!binding.book || binding.renderers.Length != 6)
            throw new InvalidOperationException($"Incomplete lesson book rig {root.name}");
        foreach (var renderer in binding.renderers)
        {
            if (!renderer.sharedMesh || !renderer.sharedMaterial || !renderer.rootBone)
                throw new InvalidOperationException($"Missing mesh, material or bone on {renderer.name}");
            // Both camera lights exclude Map (11). A held book needs the same light as the hands.
            renderer.gameObject.layer = body.layer;
            renderer.updateWhenOffscreen = true;
        }

        var paths = root.GetComponentsInChildren<Transform>(true)
            .Select(t => AnimationUtility.CalculateTransformPath(t, root.transform))
            .ToDictionary(p => unchecked((uint)Animator.StringToHash(p)));
        for (int i = 0; i < tracks.Length; ++i)
            if (tracks[i] != 0)
                binding.clips[i] = ResolveClip($"im_book_00_{14 + i:D3}_{tracks[i]}.anim", paths);
        return binding;
    }

    static AnimationClip ResolveClip(string file, Dictionary<uint, string> paths)
    {
        // The exported clips store native transform curves with no editor curves.
        // Restore their paths in a separate copy so all original keys and tangents survive.
        string yaml = File.ReadAllText(ClipFolder + file);
        var used = new HashSet<uint>();
        string resolved = Regex.Replace(yaml, @"path_0x([0-9A-Fa-f]{1,8})_\w+", match =>
        {
            uint hash = uint.Parse(match.Groups[1].Value, NumberStyles.HexNumber, CultureInfo.InvariantCulture);
            if (!paths.TryGetValue(hash, out string path))
                throw new InvalidOperationException($"Unresolved book binding {match.Value} in {file}");
            used.Add(hash);
            return path;
        });
        if (used.Count != 44)
            throw new InvalidOperationException($"Expected 44 transforms in {file}, found {used.Count}");

        string target = OutputFolder + "/" + file;
        if (!File.Exists(target) || File.ReadAllText(target) != resolved)
        {
            File.WriteAllText(target, resolved, new UTF8Encoding(false));
            AssetDatabase.ImportAsset(target, ImportAssetOptions.ForceSynchronousImport | ImportAssetOptions.ForceUpdate);
        }
        AnimationClip clip = AssetDatabase.LoadAssetAtPath<AnimationClip>(target);
        if (!clip || clip.length <= 0f)
            throw new InvalidOperationException($"Could not import lesson book animation {target}");
        return clip;
    }
}
