using System;
using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

// Test deserialization separately from a cold launch with real Start/Update/rendering.
[DefaultExecutionOrder(-32000)]
public sealed class WindowsProbe : MonoBehaviour
{
    static int expected;
    int errors;
    string first="";
    void Record(string msg,string trace,LogType kind)
    {
        if(kind!=LogType.Error && kind!=LogType.Exception && kind!=LogType.Assert) return;
        if(errors++==0) first=msg.Split('\n')[0]+" "+trace.Split('\n')[0];
    }
    void OnDestroy() { Application.logMessageReceived-=Record; }

    void Awake()
    {
        var scene=gameObject.scene;
        string mode=Environment.GetEnvironmentVariable("VRK_PC_CHECK");
        if(mode!=null && mode.StartsWith("boot-") && int.TryParse(mode.Substring(5),out int id) && WindowsOverview.Contains(id))
        {
            if(scene.buildIndex==id)
            {
                Application.logMessageReceived+=Record;
                StartCoroutine(Cold(id));
            }
            return;
        }
        if(mode!="scan") return;
        var roots=scene.GetRootGameObjects();
        int count=0, missing=0;
        foreach(var root in roots)
        {
            if(root==gameObject) continue;
            root.SetActive(false);
            foreach(var c in root.GetComponentsInChildren<Component>(true)) { count++; if(!c) missing++; }
        }
        if(expected!=scene.buildIndex || count==0 || missing>0)
            UnityEngine.Debug.LogError($"PC_PROBE_ERROR index={scene.buildIndex} expected={expected} components={count} missing={missing}");
        UnityEngine.Debug.Log($"PC_PROBE index={scene.buildIndex} scene={scene.name} roots={roots.Length-1} components={count} missing={missing}");
        expected=scene.buildIndex+1;
        StartCoroutine(Next());
    }
    IEnumerator Cold(int id)
    {
        for(int i=0;i<12;i++) yield return null;
        var shell=UnityEngine.Object.FindFirstObjectByType<WindowsShell>();
        if(!shell || !shell.eye || !shell.eye.isActiveAndEnabled || !shell.Ready)
            UnityEngine.Debug.LogError("PC active camera/scene components missing");
        string result=errors==0?"started":"error";
        UnityEngine.Debug.Log($"PC_BOOT index={id} scene={gameObject.scene.name} status={result} errors={errors} {first}");
    }
    IEnumerator Next()
    {
        yield return null;
        if(expected<SceneManager.sceneCountInBuildSettings) SceneManager.LoadSceneAsync(expected,LoadSceneMode.Single);
        else UnityEngine.Debug.Log("PC_PROBE_DONE count="+expected);
    }
}
