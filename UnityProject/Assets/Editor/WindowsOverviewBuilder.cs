using System;
using System.Linq;
using UnityEditor;
using UnityEditor.Build;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using Object=UnityEngine.Object;

// Resolve the PC lightmaps in the Editor. No legacy AssetBundleManager at runtime.
public static class WindowsOverviewBuilder
{
    const string Prefabs="Assets/Bundles/assetbundle/prefabs/";
    static T Load<T>(string path) where T:Object =>
        AssetDatabase.LoadAssetAtPath<T>(path) ?? throw new BuildFailedException(path);

    static void Clean(GameObject root)
    {
        foreach(var t in root.GetComponentsInChildren<Transform>(true))
        {
            GameObjectUtility.RemoveMonoBehavioursWithMissingScript(t.gameObject);
            if(t.name=="BathRoomWater" || t.name=="BathRoom_hose") t.gameObject.SetActive(false);
        }
        foreach(var script in root.GetComponentsInChildren<MonoBehaviour>(true).Reverse())
        {
            if(!script || script is LightmapPrefab || script is UnityEngine.EventSystems.UIBehaviour &&
                script.GetType().Assembly==typeof(Button).Assembly) continue;
            Object.DestroyImmediate(script);
        }
        foreach(var src in root.GetComponentsInChildren<AudioSource>(true)) src.enabled=false;
        foreach(var a in root.GetComponentsInChildren<Animator>(true)) a.enabled=false;
        foreach(var body in root.GetComponentsInChildren<Rigidbody>(true)) body.isKinematic=true;
        foreach(var camera in root.GetComponentsInChildren<Camera>(true)) camera.enabled=false;
        foreach(var light in root.GetComponentsInChildren<Light>(true)) light.enabled=false;
    }

    public static GameObject Room(string map)
    {
        if(map=="00") return BuildRoomPreview.AddMap(false);
        var prefab=Load<GameObject>(map=="01" ? "Assets/WindowsScenes/Map01.prefab" : $"{Prefabs}map/{map}/Map{map}.prefab");
        var room=Object.Instantiate(prefab);
        Clean(room);
        var lighting=room.AddComponent<VisionRoomLighting>();
        lighting.lighting=Load<LightMapDataObject>($"{Prefabs}lightmap/{map}/Map{map}_LightMapData.asset");
        lighting.roomShader=Load<Shader>("Assets/Shader/VisionRoom.shader");
        lighting.dustShader=Load<Shader>("Assets/Shader/VisionDust.shader");
        return room;
    }
}
