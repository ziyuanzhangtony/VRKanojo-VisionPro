using System.IO;
using UnityEditor;
using UnityEditor.Build.Reporting;
using UnityEditor.SceneManagement;
using UnityEngine;

public static class BuildHScene
{
    [MenuItem("VRKanojo/Create HScene")]
    public static void CreateScene()
    {
        var scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
        var prefab = AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Bundles/assetbundle/prefabs/chara/female/cf_base/p_cf_body_00.prefab");
        Debug.Log("prefab=" + (prefab != null));
        if (prefab == null) return;
        var go = Object.Instantiate(prefab) as GameObject;
        Debug.Log("go=" + (go != null));
        go.transform.position = Vector3.zero;
        go.transform.rotation = Quaternion.Euler(0f, 180f, 0f);

        Transform bodyHead = FindDeep(go.transform, "cf_J_Head");
        var headPrefab = AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Bundles/assetbundle/prefabs/chara/female/cf_base/p_cf_head_bone.prefab");
        Debug.Log("headPrefab=" + (headPrefab != null) + " bodyHead=" + (bodyHead != null));
        if (headPrefab != null && bodyHead != null)
        {
            var head = Object.Instantiate(headPrefab) as GameObject;
            head.transform.SetParent(bodyHead, false);
            head.transform.localPosition = Vector3.zero;
            head.transform.localRotation = Quaternion.identity;
            head.transform.localScale = Vector3.one;
        }
        var mapPrefab = AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Bundles/assetbundle/prefabs/map/00/Map00.prefab");
        Debug.Log("mapPrefab=" + (mapPrefab != null));
        if (mapPrefab != null)
        {
            var map = Object.Instantiate(mapPrefab) as GameObject;
            map.transform.position = Vector3.zero;
            map.transform.rotation = Quaternion.identity;
        }

        var camGo = new GameObject("Main Camera");
        camGo.tag = "MainCamera";
        var cam = camGo.AddComponent<Camera>();
        camGo.transform.position = new Vector3(0f, 1.2f, -2.0f);
        camGo.transform.LookAt(new Vector3(0f, 0.9f, 0f));
        cam.clearFlags = CameraClearFlags.SolidColor;
        cam.backgroundColor = new Color(0.05f, 0.05f, 0.08f, 1f);
        cam.nearClipPlane = 0.05f;
        cam.farClipPlane = 100f;

        var lightGo = new GameObject("Directional Light");
        var light = lightGo.AddComponent<Light>();
        light.type = LightType.Directional;
        light.intensity = 1.2f;
        lightGo.transform.rotation = Quaternion.Euler(35f, -30f, 0f);

        var player = go.AddComponent<HScenePlayer>();
        player.target = go;
        player.clip = AssetDatabase.LoadAssetAtPath<AnimationClip>("Assets/Bundles/AnimationClip/SLoop1_00.anim");
        var clipNames = new[] { "SLoop1_00", "SLoop1Fast_00", "SLoop1Fast_01", "OrgasmF_IN_00", "Orgasm_OUT_00", "SLoop2_00" };
        var clipList = new System.Collections.Generic.List<AnimationClip>();
        foreach (var n in clipNames)
        {
            var c = AssetDatabase.LoadAssetAtPath<AnimationClip>("Assets/Bundles/AnimationClip/" + n + ".anim");
            if (c != null) clipList.Add(c);
        }
        player.clips = clipList.ToArray();

        Directory.CreateDirectory("Assets/Scene");
        EditorSceneManager.SaveScene(scene, "Assets/Scene/HScene.unity");
        AssetDatabase.SaveAssets();
        Debug.Log("HScene created with prefab=" + (prefab != null) + " clip=" + (player.clip != null));
    }
    private static Transform FindDeep(Transform root, string name)
    {
        foreach (Transform t in root.GetComponentsInChildren<Transform>(true))
            if (t.name == name) return t;
        return null;
    }
}
