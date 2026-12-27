using UnityEditor;
using UnityEngine;
public static class CheckAsset
{
    public static void Log()
    {
        string path = "Assets/Bundles/assetbundle/prefabs/chara/female/cf_base/p_cf_body_00.prefab";
        Debug.Log("exists=" + System.IO.File.Exists(path));
        Debug.Log("type=" + AssetDatabase.GetMainAssetTypeAtPath(path));
        var obj = AssetDatabase.LoadMainAssetAtPath(path);
        Debug.Log("obj=" + (obj != null) + " type=" + (obj != null ? obj.GetType().FullName : "null"));
        var guids = AssetDatabase.FindAssets("p_cf_body_00");
        Debug.Log("guids=" + guids.Length + " " + string.Join(",", guids));
        foreach (var g in guids) Debug.Log("path:" + AssetDatabase.GUIDToAssetPath(g));
    }
}
